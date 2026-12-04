// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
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
///             If the slot's container was started by hand (no owner process; for example to share one server across a
///             parallel test run), tests attach to it and never stop it.
///         </item>
///         <item>
///             Otherwise this process creates it and removes it at exit; the volume is kept.
///         </item>
///         <item>
///             If another live process owns the slot (another test process, or a script running tests against it), this
///             process uses a throwaway container instead.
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
    public const string HostLabel = "efcore.sqlserver.host";

    private const int SqlServerPort = 1433;
    private const int StartAttempts = 5;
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
            throw new InvalidOperationException(GetDockerUnavailableMessage(OperatingSystem.IsWindows()), exception);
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

        switch (ClassifyExisting(existing.State, existing.Labels, CurrentHost, IsOwnerAlive(existing.Labels)))
        {
            case ExistingContainerUse.Stale:
                throw new InvalidOperationException(
                    $"The SQL Server test container '{name}' was left behind by a run that is no longer active. Remove it with "
                    + $"'docker rm -f {name}' and run the tests again. The data volume '{name}' is kept, so no databases are lost.");

            case ExistingContainerUse.Throwaway:
                return await StartThrowawayContainerAsync().ConfigureAwait(false);
        }

        var port = existing.Ports.FirstOrDefault(p => p.PrivatePort == SqlServerPort && p.PublicPort != null)?.PublicPort
            ?? throw new InvalidOperationException(
                $"The SQL Server test container '{name}' doesn't publish port {SqlServerPort}. Start it with "
                + $"'-p 127.0.0.1::{SqlServerPort}'.");

        var connectionString = CreateConnectionString(GetDockerHostName(), port);

        await WaitUntilReadyAsync(connectionString).ConfigureAwait(false);
        return connectionString;
    }

    /// <summary>
    ///     Returns <see langword="null" /> if another process created the slot's container first.
    /// </summary>
    private static async Task<string?> StartSlotContainerAsync(string name)
    {
        MsSqlContainer container;
        try
        {
            container = await StartAsync(
                () => new MsSqlBuilder(Image)
                    .WithName(name)
                    .WithVolumeMount(name, "/var/opt/mssql")
                    .WithPassword(Password)
                    .WithLabel(OwnerLabel, "process")
                    .WithLabel(PidLabel, Environment.ProcessId.ToString(CultureInfo.InvariantCulture))
                    .WithLabel(StartedLabel, GetStartTime(Process.GetCurrentProcess()))
                    .WithLabel(HostLabel, CurrentHost)
                    .WithCreateParameterModifier(BindPortsToLoopbackIfLocal)
                    .Build()).ConfigureAwait(false);
        }
        catch (Exception exception) when (IsNameConflict(exception))
        {
            return null;
        }

        return await CompleteStartAsync(container).ConfigureAwait(false);
    }

    private static async Task<string> StartThrowawayContainerAsync()
        => await CompleteStartAsync(
                await StartAsync(
                    () => new MsSqlBuilder(Image)
                        .WithCreateParameterModifier(BindPortsToLoopbackIfLocal)
                        .Build()).ConfigureAwait(false))
            .ConfigureAwait(false);

    /// <summary>
    ///     SQL Server 2025 sometimes crashes while starting when several containers start at once (about 1 in 8 with 8 at
    ///     once; never seen alone), as when test projects run in parallel. A container that stops while starting is
    ///     recreated after a random delay, so that the retries don't start together again.
    /// </summary>
    public static bool ShouldRetryStart(Exception exception, int attempt)
        => attempt < StartAttempts && FindInChain<ContainerNotRunningException>(exception) != null;

    /// <summary>
    ///     Whether creating a container failed because another process already created one with the same name. Docker also
    ///     reports 409 Conflict when a container stops while starting, so that case is excluded.
    /// </summary>
    public static bool IsNameConflict(Exception exception)
        => FindInChain<DockerApiException>(exception) is { StatusCode: HttpStatusCode.Conflict }
            && FindInChain<ContainerNotRunningException>(exception) == null;

    private static async Task<MsSqlContainer> StartAsync(Func<MsSqlContainer> create)
    {
        for (var attempt = 1;; attempt++)
        {
            var container = create();
            try
            {
                await container.StartAsync().ConfigureAwait(false);
                return container;
            }
            catch (Exception exception)
            {
                await DisposeQuietlyAsync(container).ConfigureAwait(false);

                if (!ShouldRetryStart(exception, attempt))
                {
                    throw;
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(Random.Shared.Next(2, 10) * attempt)).ConfigureAwait(false);
        }
    }

    private static async Task<string> CompleteStartAsync(MsSqlContainer container)
    {
        AppDomain.CurrentDomain.ProcessExit += (_, _) => DisposeQuietlyAsync(container).GetAwaiter().GetResult();

        var connectionString = CreateConnectionString(container.Hostname, container.GetMappedPublicPort(SqlServerPort));

        await WaitUntilReadyAsync(connectionString).ConfigureAwait(false);
        return connectionString;
    }

    /// <summary>
    ///     The connection string for a container's <c>master</c> database, with the same timeout and retry settings as
    ///     the repo's other SQL Server test connection strings.
    /// </summary>
    public static string CreateConnectionString(string host, int port)
        => new SqlConnectionStringBuilder
        {
            DataSource = $"{host},{port}",
            InitialCatalog = "master",
            UserID = "sa",
            Password = Password,
            TrustServerCertificate = true,
            Encrypt = false,
            ConnectTimeout = 60,
            ConnectRetryCount = 0
        }.ToString();

    /// <summary>
    ///     Publishes the container's ports on the loopback interface only: the SA password is fixed and public, and the
    ///     databases persist.
    /// </summary>
    public static void BindPortsToLoopback(CreateContainerParameters parameters)
    {
        foreach (var binding in parameters.HostConfig?.PortBindings?.Values.SelectMany(b => b) ?? [])
        {
            binding.HostIP = "127.0.0.1";
        }
    }

    // With a remote Docker host (tcp), the ports must stay reachable from this machine.
    private static void BindPortsToLoopbackIfLocal(CreateContainerParameters parameters)
    {
        if (TestcontainersSettings.OS.DockerEndpointAuthConfig?.Endpoint is { Scheme: "npipe" or "unix" })
        {
            BindPortsToLoopback(parameters);
        }
    }

    public static string GetDockerUnavailableMessage(bool isWindows)
    {
        var localDb = ". ";
        if (isWindows)
        {
            localDb = "; for LocalDB use:" + Environment.NewLine
                + "Test__SqlServer__DefaultConnection=" + SqlServerTestServerSelection.LocalDbConnectionString
                + Environment.NewLine;
        }

        return "SQL Server tests use a Docker container by default, but Docker isn't available. Start Docker, or point the "
            + "tests at an existing server by setting 'Test__SqlServer__DefaultConnection'"
            + localDb
            + "To skip the SQL Server tests instead, use:"
            + Environment.NewLine
            + "Test__SqlServer__DefaultConnection=Data Source=";
    }

    /// <summary>
    ///     Testcontainers leaves the configuration null when it finds no Docker endpoint (as on Linux with no daemon
    ///     running); report that as Docker being unavailable rather than failing with a NullReferenceException.
    /// </summary>
    public static IDockerEndpointAuthenticationConfiguration GetDockerEndpoint(
        IDockerEndpointAuthenticationConfiguration? configured)
        => configured ?? throw new DockerUnavailableException("No Docker endpoint was found.");

    private static async Task<ContainerListResponse?> FindContainerAsync(string name)
    {
        using var client = GetDockerEndpoint(TestcontainersSettings.OS.DockerEndpointAuthConfig)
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
    /// <summary>
    ///     Returns 1 once SQL Server has finished recovering every database after starting. Until then, <c>master</c>
    ///     accepts logins but the databases kept in the volume can't be opened, and EF reports them as not existing (error
    ///     4060), so tests would try to create databases that exist.
    /// </summary>
    public const string RecoveryCompleteQuery =
        """
        DECLARE @log TABLE (LogDate datetime, ProcessInfo nvarchar(64), Text nvarchar(max));
        INSERT @log EXEC sys.sp_readerrorlog 0, 1, N'Recovery is complete';
        SELECT CASE WHEN EXISTS (SELECT * FROM @log) THEN 1 ELSE 0 END;
        """;

    // A real login, not the log line: SQL Server can refuse logins after "ready", e.g. while upgrading master. Then wait
    // for the databases in the volume to be recovered; one that takes longer than that only affects its own tests.
    private static async Task WaitUntilReadyAsync(string connectionString)
    {
        var probe = new SqlConnectionStringBuilder(connectionString) { Pooling = false, ConnectTimeout = 5 }.ToString();
        var deadline = DateTime.UtcNow + ReadinessTimeout;
        DateTime? recoveryDeadline = null;
        while (true)
        {
            try
            {
                await using var connection = new SqlConnection(probe);
                await connection.OpenAsync().ConfigureAwait(false);
                await using var command = new SqlCommand(RecoveryCompleteQuery, connection);
                var recovered = (int)(await command.ExecuteScalarAsync().ConfigureAwait(false))! == 1;

                recoveryDeadline ??= DateTime.UtcNow + ReadinessTimeout;
                if (recovered || DateTime.UtcNow >= recoveryDeadline)
                {
                    return;
                }
            }
            catch (SqlException) when (DateTime.UtcNow < deadline)
            {
            }

            await Task.Delay(TimeSpan.FromSeconds(1)).ConfigureAwait(false);
        }
    }

    public enum ExistingContainerUse
    {
        /// <summary>Use the container: it was started outside the tests and stays up for the whole run.</summary>
        Attach,

        /// <summary>Another live test process owns the container and removes it when it exits, so use a throwaway one.</summary>
        Throwaway,

        /// <summary>Nobody will use or remove the container: report it.</summary>
        Stale
    }

    /// <summary>
    ///     Decides how to use a slot container that already exists.
    ///     <list type="bullet">
    ///         <item>
    ///             No owner process (started by hand to share one server): attach while it runs, otherwise it's stale.
    ///         </item>
    ///         <item>
    ///             An owner process on another host (another PID namespace, such as WSL next to Windows): its liveness
    ///             can't be checked, so use a throwaway container.
    ///         </item>
    ///         <item>
    ///             A live owner process (another test process, or a script that gives its own command the connection
    ///             string): never share it, use a throwaway container. The container may be in any state while the owner
    ///             starts it. A dead owner makes it stale.
    ///         </item>
    ///     </list>
    /// </summary>
    public static ExistingContainerUse ClassifyExisting(
        string state,
        IDictionary<string, string> labels,
        string currentHost,
        bool ownerAlive)
    {
        if (!labels.ContainsKey(PidLabel))
        {
            return state == "running" ? ExistingContainerUse.Attach : ExistingContainerUse.Stale;
        }

        if (labels.TryGetValue(HostLabel, out var host) && host != currentHost)
        {
            return ExistingContainerUse.Throwaway;
        }

        return ownerAlive ? ExistingContainerUse.Throwaway : ExistingContainerUse.Stale;
    }

    /// <summary>
    ///     Identifies the process namespace this process runs in, so owner PIDs are only checked where they mean something:
    ///     the machine name, plus on Linux the PID namespace (WSL distributions and dev containers each have their own).
    /// </summary>
    public static string CurrentHost { get; } = GetCurrentHost();

    private static string GetCurrentHost()
    {
        if (OperatingSystem.IsWindows())
        {
            return "windows:" + Environment.MachineName;
        }

        if (OperatingSystem.IsLinux())
        {
            string? pidNamespace = null;
            try
            {
                pidNamespace = new FileInfo("/proc/self/ns/pid").LinkTarget;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
            }

            return "linux:" + Environment.MachineName + ":" + pidNamespace;
        }

        return RuntimeInformation.OSDescription.Split(' ')[0].ToLowerInvariant() + ":" + Environment.MachineName;
    }

    /// <summary>
    ///     Whether a process started at <paramref name="actualUtc" /> is the one whose start time was recorded in the label.
    ///     On Linux, the start time of the same process read from different processes differs by milliseconds, so this
    ///     allows a second. An unreadable label is taken as a match, so a live run is never reported as stale.
    /// </summary>
    public static bool IsSameStart(string label, DateTime actualUtc)
        => !DateTimeOffset.TryParse(label, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var recorded)
            || (recorded.UtcDateTime - actualUtc).Duration() < TimeSpan.FromSeconds(1);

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
            return !labels.TryGetValue(StartedLabel, out var started)
                || IsSameStart(started, process.StartTime.ToUniversalTime());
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
