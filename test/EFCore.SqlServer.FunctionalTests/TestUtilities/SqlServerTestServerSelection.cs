// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.RegularExpressions;

namespace Microsoft.EntityFrameworkCore.TestUtilities;

/// <summary>
///     The SQL Server that tests run against: either a configured connection string, or a container for a slot.
/// </summary>
public abstract record SqlServerTestServer
{
    private SqlServerTestServer()
    {
    }

    public sealed record ConnectionString(string Value) : SqlServerTestServer;

    /// <summary>
    ///     A container named <c>efcore-sqlserver-{Slot}</c> whose databases persist in the Docker volume of the same name.
    /// </summary>
    public sealed record Container(string Slot) : SqlServerTestServer;
}

public static partial class SqlServerTestServerSelection
{
    public const string LocalDbConnectionString
        = @"Data Source=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;Connect Timeout=60;ConnectRetryCount=0";

    public const string DefaultSlot = "default";

    /// <summary>
    ///     Picks the server from the <c>Test:SqlServer:DefaultConnection</c> and <c>Test:SqlServer:UseContainer</c> settings.
    ///     A configured connection string always wins. Otherwise tests use a container for the given slot, or the
    ///     <c>default</c> slot; on CI, where Docker may be unavailable, they keep the LocalDB fallback unless a slot is
    ///     requested explicitly.
    /// </summary>
    public static SqlServerTestServer Select(string? defaultConnection, string? useContainer, bool isCI)
    {
        var slot = string.IsNullOrEmpty(useContainer) ? null : useContainer;

        if (defaultConnection != null)
        {
            return slot == null
                ? new SqlServerTestServer.ConnectionString(defaultConnection)
                : throw new InvalidOperationException(
                    "Both 'Test__SqlServer__DefaultConnection' and 'Test__SqlServer__UseContainer' are set. Set "
                    + "'Test__SqlServer__DefaultConnection' to use an existing SQL Server, or 'Test__SqlServer__UseContainer' "
                    + "to use a container for that slot, but not both.");
        }

        if (slot == null)
        {
            return isCI
                ? new SqlServerTestServer.ConnectionString(LocalDbConnectionString)
                : new SqlServerTestServer.Container(DefaultSlot);
        }

        return SlotNameRegex().IsMatch(slot)
            ? new SqlServerTestServer.Container(slot)
            : throw new ArgumentException(
                $"'{slot}' is not a valid value for 'Test__SqlServer__UseContainer'. A slot name must start with a letter or digit "
                + "and contain only letters, digits, '_', '.' and '-'.",
                nameof(useContainer));
    }

    /// <summary>
    ///     Whether the tests run on CI. Keep the variables in sync with the <c>EFCoreIsCI</c> property in
    ///     <c>test/Directory.Build.props</c>.
    /// </summary>
    public static bool IsCI(Func<string, string?> getEnvironmentVariable)
        => getEnvironmentVariable("PIPELINE_WORKSPACE") != null
            || getEnvironmentVariable("HELIX_CORRELATION_PAYLOAD") != null
            || getEnvironmentVariable("TF_BUILD") != null
            || getEnvironmentVariable("GITHUB_ACTIONS") != null;

    // Docker's rule for container and volume names.
    [GeneratedRegex("^[a-zA-Z0-9][a-zA-Z0-9_.-]*$")]
    private static partial Regex SlotNameRegex();
}
