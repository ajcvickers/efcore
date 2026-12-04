// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Globalization;
using System.Net;
using Docker.DotNet;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.Data.SqlClient;

// ReSharper disable InconsistentNaming
namespace Microsoft.EntityFrameworkCore.TestUtilities;

public class SqlServerTestContainerTest
{
    private const string ThisHost = "windows:MACHINE";

    private static readonly Dictionary<string, string> ProcessOwned = new()
    {
        [SqlServerTestContainer.OwnerLabel] = "process",
        [SqlServerTestContainer.PidLabel] = "123",
        [SqlServerTestContainer.HostLabel] = ThisHost
    };

    private static readonly Dictionary<string, string> ScriptOwned = new()
    {
        [SqlServerTestContainer.OwnerLabel] = "external",
        [SqlServerTestContainer.PidLabel] = "456",
        [SqlServerTestContainer.HostLabel] = ThisHost
    };

    private static readonly Dictionary<string, string> StartedByHand = new() { [SqlServerTestContainer.OwnerLabel] = "external" };

    [Theory]
    [InlineData("created")]
    [InlineData("running")]
    [InlineData("exited")]
    public void Container_of_a_live_test_process_is_not_shared(string state)
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Throwaway,
            SqlServerTestContainer.ClassifyExisting(state, ProcessOwned, ThisHost, ownerAlive: true));

    // The script gives its own command the connection string, so any other test process must keep out of its server.
    [Theory]
    [InlineData("created")]
    [InlineData("running")]
    public void Container_of_a_live_script_is_not_shared(string state)
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Throwaway,
            SqlServerTestContainer.ClassifyExisting(state, ScriptOwned, ThisHost, ownerAlive: true));

    [Fact]
    public void Running_container_started_by_hand_is_attached_to()
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Attach,
            SqlServerTestContainer.ClassifyExisting("running", StartedByHand, ThisHost, ownerAlive: true));

    [Fact]
    public void Stopped_container_started_by_hand_is_stale()
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Stale,
            SqlServerTestContainer.ClassifyExisting("exited", StartedByHand, ThisHost, ownerAlive: true));

    [Theory]
    [InlineData("running")]
    [InlineData("exited")]
    public void Container_whose_owner_is_gone_is_stale(string state)
    {
        Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Stale,
            SqlServerTestContainer.ClassifyExisting(state, ProcessOwned, ThisHost, ownerAlive: false));
        Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Stale,
            SqlServerTestContainer.ClassifyExisting(state, ScriptOwned, ThisHost, ownerAlive: false));
    }

    // For example a Windows run and a WSL run sharing Docker Desktop: neither can see the other's processes.
    [Theory]
    [InlineData("running")]
    [InlineData("exited")]
    public void Container_owned_on_another_host_is_never_stale(string state)
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Throwaway,
            SqlServerTestContainer.ClassifyExisting(state, ProcessOwned, "linux:MACHINE:pid:[4026532263]", ownerAlive: false));

    [Fact]
    public void Container_without_a_host_label_is_treated_as_this_host()
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Stale,
            SqlServerTestContainer.ClassifyExisting(
                "running",
                new Dictionary<string, string> { [SqlServerTestContainer.PidLabel] = "123" },
                ThisHost,
                ownerAlive: false));

    [Fact]
    public void Current_host_names_this_machine()
        => Assert.Contains(Environment.MachineName, SqlServerTestContainer.CurrentHost);

    // On Linux, Process.StartTime of the same process differs by milliseconds between processes.
    [Theory]
    [InlineData("2026-12-04T12:30:01.1234567Z", "2026-12-04T12:30:01.1234567Z", true)]
    [InlineData("2026-12-04T12:30:01.1234567Z", "2026-12-04T12:30:01.1304567Z", true)]
    [InlineData("2026-12-04T12:30:01.1234567Z", "2026-12-04T12:30:06.1234567Z", false)]
    [InlineData("not a time", "2026-12-04T12:30:06.1234567Z", true)]
    public void Start_times_match_within_a_second(string label, string actual, bool expected)
        => Assert.Equal(
            expected,
            SqlServerTestContainer.IsSameStart(label, DateTimeOffset.Parse(actual, CultureInfo.InvariantCulture).UtcDateTime));

    [Fact]
    public void Published_ports_are_bound_to_loopback()
    {
        var parameters = new CreateContainerParameters
        {
            HostConfig = new HostConfig
            {
                PortBindings = new Dictionary<string, IList<PortBinding>>
                {
                    ["1433/tcp"] = new List<PortBinding> { new() { HostPort = "" } }
                }
            }
        };

        SqlServerTestContainer.BindPortsToLoopback(parameters);

        Assert.Equal("127.0.0.1", Assert.Single(parameters.HostConfig.PortBindings["1433/tcp"]).HostIP);
    }

    [Fact]
    public void Connection_string_matches_the_other_test_connection_strings()
    {
        var builder = new SqlConnectionStringBuilder(SqlServerTestContainer.CreateConnectionString("127.0.0.1", 1234));

        Assert.Equal("127.0.0.1,1234", builder.DataSource);
        Assert.Equal("master", builder.InitialCatalog);
        Assert.Equal("sa", builder.UserID);
        Assert.Equal(60, builder.ConnectTimeout);
        Assert.Equal(0, builder.ConnectRetryCount);
        Assert.True(builder.TrustServerCertificate);
    }

    [Fact]
    public void Docker_unavailable_message_offers_LocalDb_only_on_Windows()
    {
        var windows = SqlServerTestContainer.GetDockerUnavailableMessage(isWindows: true);
        var other = SqlServerTestContainer.GetDockerUnavailableMessage(isWindows: false);

        Assert.Contains(SqlServerTestServerSelection.LocalDbConnectionString, windows);
        Assert.DoesNotContain("localdb", other, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Test__SqlServer__DefaultConnection=Data Source=" + Environment.NewLine, other + Environment.NewLine);
        Assert.Contains("Test__SqlServer__DefaultConnection=Data Source=" + Environment.NewLine, windows + Environment.NewLine);
    }

    [Fact]
    public void Container_name_already_taken_is_a_name_conflict()
        => Assert.True(SqlServerTestContainer.IsNameConflict(NameTaken()));

    [Fact]
    public void Container_that_exited_while_starting_is_not_a_name_conflict()
        => Assert.False(SqlServerTestContainer.IsNameConflict(ExitedWhileStarting()));

    [Theory]
    [InlineData(1, true)]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void Container_that_exited_while_starting_is_retried_up_to_five_attempts(int attempt, bool expected)
        => Assert.Equal(expected, SqlServerTestContainer.ShouldRetryStart(ExitedWhileStarting(), attempt));

    [Fact]
    public void Other_start_failures_are_not_retried()
    {
        Assert.False(SqlServerTestContainer.ShouldRetryStart(NameTaken(), 1));
        Assert.False(SqlServerTestContainer.ShouldRetryStart(new TimeoutException(), 1));
    }

    // Testcontainers reports "no Docker endpoint found" (as on Linux with no daemon) as a null configuration.
    [Fact]
    public void No_Docker_endpoint_is_reported_as_Docker_unavailable()
        => Assert.Throws<DockerUnavailableException>(() => SqlServerTestContainer.GetDockerEndpoint(null));

    private static Exception NameTaken()
        => new InvalidOperationException(
            "Create failed.",
            new DockerApiException(HttpStatusCode.Conflict, """{"message":"Conflict. The container name is already in use"}"""));

    // As Testcontainers reports it: the readiness check's exec fails with 409 because the container has stopped.
    private static Exception ExitedWhileStarting()
        => new ContainerNotRunningException(
            "29140ea4f816", "", "", 139,
            new DockerApiException(HttpStatusCode.Conflict, """{"message":"container 29140ea4f816 is not running"}"""));
}
