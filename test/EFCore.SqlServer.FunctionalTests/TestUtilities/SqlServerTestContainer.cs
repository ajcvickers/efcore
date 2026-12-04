// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Globalization;
using System.Net;
using System.Net.Sockets;
using Docker.DotNet;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;

namespace Microsoft.EntityFrameworkCore.TestUtilities;

/// <summary>
///     Provides the SQL Server container for a slot: a container named <c>efcore-sqlserver-{slot}</c> whose databases persist
///     in the Docker volume of the same name, so later runs reuse them. The container name acts as a lock on the volume.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item>
///             If the slot's container was started outside the tests (for example to share one server across a parallel
///             test run), tests attach to it and never stop it.
///         </item>
///         <item>
///             Otherwise this process creates it and removes it at exit; the volume is kept.
///         </item>
///         <item>
///             If another live test process owns the slot, this process uses a throwaway container instead.
///         </item>
///         <item>
///             A slot container whose owner is gone is never removed automatically: the error says how to remove it.
///         </item>
///     </list>
/// </remarks>
public static class SqlServerTestContainer
{
    public const string Image = "mcr.microsoft.com/mssql/server:2025-latest";

    // Fixed because SQL Server stores it in the master database on the persistent volume.
    public const string Password = "yourStrong(!)Password";

    public const string NamePrefix = "efcore-sqlserver-";
    public const string OwnerLabel = "efcore.sqlserver.owner";
    public const string PidLabel = "efcore.sqlserver.pid";
    public const string StartedLabel = "efcore.sqlserver.started";

    private const int SqlServerPort = 1433;
    private static readonly TimeSpan ReadinessTimeout = TimeSpan.FromMinutes(2);

    /// <summary>
    ///     Starts or attaches to the container for <paramref name="slot" /> and returns a connection string for its
    ///     <c>master</c> database, once SQL Server accepts logins. Call it once per process.
    /// </summary>
    public static string GetConnectionString(string slot)
    {
        try
        {
            return GetConnectionStringAsync(slot).GetAwaiter().GetResult();
        }
        catch (Exception exception) when (IsDockerUnavailable(exception))
        {
            throw new InvalidOperationException(
                "SQL Server tests use a Docker container by default, but Docker isn't available. Start Docker, or point "
                + "the tests at an existing server by setting 'Test__SqlServer__DefaultConnection'; for LocalDB use:"
                + Environment.NewLine
                + "Test__SqlServer__DefaultConnection=" + SqlServerTestServerSelection.LocalDbConnectionString,
                exception);
        }
    }

    private static async Task<string> GetConnectionStringAsync(string slot)
    {
        var name = NamePrefix + slot;

        var existing = await FindContainerAsync(name).ConfigureAwait(false);
        if (existing == null)
        {
            return await StartSlotContainerAsync(name).ConfigureAwait(false)
                ?? await StartThrowawayContainerAsync().ConfigureAwait(false);
        }

        if (existing.State != "running" || !IsOwnerAlive(existing.Labels))
        {
            throw new InvalidOperationException(
                $"The SQL Server test container '{name}' was left behind by a run that is no longer active. Remove it with "
                + $"'docker rm -f {name}' and run the tests again. The data volume '{name}' is kept, so no databases are lost.");
        }

        if (existing.Labels.TryGetValue(OwnerLabel, out var owner) && owner == "process")
        {
            // Another test process owns the slot and will remove its container when it exits, so don't share it.
            return await StartThrowawayContainerAsync().ConfigureAwait(false);
        }

        var port = existing.Ports.FirstOrDefault(p => p.PrivatePort == SqlServerPort && p.PublicPort != null)?.PublicPort
            ?? throw new InvalidOperationException($"The SQL Server test container '{name}' doesn't publish port {SqlServerPort}.");

        var connectionString = new SqlConnectionStringBuilder
        {
            DataSource = $"{GetDockerHostName()},{port}",
            InitialCatalog = "master",
            UserID = "sa",
            Password = Password,
            TrustServerCertificate = true,
            Encrypt = false
        }.ToString();

        await WaitUntilReadyAsync(connectionString).ConfigureAwait(false);
        return connectionString;
    }

    /// <summary>
    ///     Returns <see langword="null" /> if another process created the slot's container first.
    /// </summary>
    private static async Task<string?> StartSlotContainerAsync(string name)
    {
        var container = new MsSqlBuilder(Image)
            .WithName(name)
            .WithVolumeMount(name, "/var/opt/mssql")
            .WithPassword(Password)
            .WithLabel(OwnerLabel, "process")
            .WithLabel(PidLabel, Environment.ProcessId.ToString(CultureInfo.InvariantCulture))
            .WithLabel(StartedLabel, GetStartTime(Process.GetCurrentProcess()))
            .Build();

        try
        {
            await container.StartAsync().ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            await DisposeQuietlyAsync(container).ConfigureAwait(false);

            if (FindInChain<DockerApiException>(exception) is { StatusCode: HttpStatusCode.Conflict })
            {
                return null;
            }

            throw;
        }

        return await CompleteStartAsync(container).ConfigureAwait(false);
    }

    private static async Task<string> StartThrowawayContainerAsync()
    {
        var container = new MsSqlBuilder(Image).Build();

        try
        {
            await container.StartAsync().ConfigureAwait(false);
        }
        catch
        {
            await DisposeQuietlyAsync(container).ConfigureAwait(false);
            throw;
        }

        return await CompleteStartAsync(container).ConfigureAwait(false);
    }

    private static async Task<string> CompleteStartAsync(MsSqlContainer container)
    {
        AppDomain.CurrentDomain.ProcessExit += (_, _) => DisposeQuietlyAsync(container).GetAwaiter().GetResult();

        var connectionString = new SqlConnectionStringBuilder(container.GetConnectionString())
        {
            TrustServerCertificate = true,
            Encrypt = false
        }.ToString();

        await WaitUntilReadyAsync(connectionString).ConfigureAwait(false);
        return connectionString;
    }

    private static async Task<ContainerListResponse?> FindContainerAsync(string name)
    {
        using var client = TestcontainersSettings.OS.DockerEndpointAuthConfig
            .GetDockerClientBuilder(ResourceReaper.DefaultSessionId)
            .Build();

        var containers = await client.Containers.ListContainersAsync(
            new ContainersListParameters
            {
                All = true,
                Filters = new Dictionary<string, IDictionary<string, bool>>
                {
                    ["name"] = new Dictionary<string, bool> { [$"^{name}$"] = true }
                }
            }).ConfigureAwait(false);

        return containers.SingleOrDefault();
    }

    // SQL Server can refuse logins for a while after the container reports it's ready, for example while it upgrades
    // the master database on a volume created by an older image.
    private static async Task WaitUntilReadyAsync(string connectionString)
    {
        var probe = new SqlConnectionStringBuilder(connectionString) { Pooling = false, ConnectTimeout = 5 }.ToString();
        var deadline = DateTime.UtcNow + ReadinessTimeout;
        while (true)
        {
            try
            {
                await using var connection = new SqlConnection(probe);
                await connection.OpenAsync().ConfigureAwait(false);
                await using var command = new SqlCommand("SELECT 1", connection);
                await command.ExecuteScalarAsync().ConfigureAwait(false);
                return;
            }
            catch (SqlException) when (DateTime.UtcNow < deadline)
            {
                await Task.Delay(TimeSpan.FromSeconds(1)).ConfigureAwait(false);
            }
        }
    }

    // A container without a pid label was started by hand, so treat it as live.
    private static bool IsOwnerAlive(IDictionary<string, string> labels)
    {
        if (!labels.TryGetValue(PidLabel, out var pidText)
            || !int.TryParse(pidText, NumberStyles.None, CultureInfo.InvariantCulture, out var pid))
        {
            return true;
        }

        try
        {
            using var process = Process.GetProcessById(pid);
            return !labels.TryGetValue(StartedLabel, out var started) || GetStartTime(process) == started;
        }
        catch (ArgumentException)
        {
            // No process with that id.
            return false;
        }
        catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            // The process exists but its start time can't be read; assume it's the owner.
            return true;
        }
    }

    private static string GetStartTime(Process process)
        => process.StartTime.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);

    private static string GetDockerHostName()
        => TestcontainersSettings.OS.DockerEndpointAuthConfig.Endpoint is { Scheme: "tcp" or "http" or "https" } endpoint
            ? endpoint.Host
            : "127.0.0.1";

    private static bool IsDockerUnavailable(Exception exception)
        => FindInChain<DockerUnavailableException>(exception) != null
            || FindInChain<HttpRequestException>(exception) != null
            || FindInChain<SocketException>(exception) != null
            || FindInChain<TimeoutException>(exception) != null;

    private static T? FindInChain<T>(Exception? exception)
        where T : Exception
    {
        for (; exception != null; exception = exception.InnerException)
        {
            if (exception is T found)
            {
                return found;
            }
        }

        return null;
    }

    private static async Task DisposeQuietlyAsync(IAsyncDisposable container)
    {
        try
        {
            await container.DisposeAsync().ConfigureAwait(false);
        }
        catch
        {
            // Best effort: Docker may already have stopped the container, or the daemon may have exited.
        }
    }
}
