// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Net;
using Docker.DotNet;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

// ReSharper disable InconsistentNaming
namespace Microsoft.EntityFrameworkCore.TestUtilities;

public class SqlServerTestContainerTest
{
    private static readonly Dictionary<string, string> ProcessOwned = new()
    {
        [SqlServerTestContainer.OwnerLabel] = "process", [SqlServerTestContainer.PidLabel] = "123"
    };

    private static readonly Dictionary<string, string> ScriptOwned = new()
    {
        [SqlServerTestContainer.OwnerLabel] = "external", [SqlServerTestContainer.PidLabel] = "456"
    };

    private static readonly Dictionary<string, string> StartedByHand = new()
    {
        [SqlServerTestContainer.OwnerLabel] = "external"
    };

    [Theory]
    [InlineData("created")]
    [InlineData("running")]
    [InlineData("exited")]
    public void Container_of_a_live_test_process_is_not_shared(string state)
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Throwaway,
            SqlServerTestContainer.ClassifyExisting(state, ProcessOwned, ownerAlive: true));

    [Theory]
    [InlineData("created")]
    [InlineData("running")]
    public void Container_of_a_live_script_is_attached_to_even_while_starting(string state)
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Attach,
            SqlServerTestContainer.ClassifyExisting(state, ScriptOwned, ownerAlive: true));

    [Fact]
    public void Running_container_started_by_hand_is_attached_to()
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Attach,
            SqlServerTestContainer.ClassifyExisting("running", StartedByHand, ownerAlive: true));

    [Fact]
    public void Stopped_container_started_by_hand_is_stale()
        => Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Stale,
            SqlServerTestContainer.ClassifyExisting("exited", StartedByHand, ownerAlive: true));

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

    [Theory]
    [InlineData("running")]
    [InlineData("exited")]
    public void Container_whose_owner_is_gone_is_stale(string state)
    {
        Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Stale,
            SqlServerTestContainer.ClassifyExisting(state, ProcessOwned, ownerAlive: false));
        Assert.Equal(
            SqlServerTestContainer.ExistingContainerUse.Stale,
            SqlServerTestContainer.ClassifyExisting(state, ScriptOwned, ownerAlive: false));
    }
}
