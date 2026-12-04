// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// ReSharper disable InconsistentNaming
namespace Microsoft.EntityFrameworkCore.TestUtilities;

public class SqlServerTestServerSelectionTest
{
    [Fact]
    public void Connection_string_wins()
        => Assert.Equal(
            new SqlServerTestServer.ConnectionString("Server=x"),
            SqlServerTestServerSelection.Select("Server=x", useContainer: null, isCI: false));

    [Fact]
    public void Empty_data_source_is_still_configured()
        => Assert.Equal(
            new SqlServerTestServer.ConnectionString("Data Source="),
            SqlServerTestServerSelection.Select("Data Source=", useContainer: null, isCI: false));

    [Fact]
    public void Both_set_throws()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => SqlServerTestServerSelection.Select("Server=x", "a", isCI: false));

        Assert.Contains("Test__SqlServer__DefaultConnection", exception.Message);
        Assert.Contains("Test__SqlServer__UseContainer", exception.Message);
    }

    [Fact]
    public void Nothing_set_uses_default_slot()
        => Assert.Equal(
            new SqlServerTestServer.Container("default"),
            SqlServerTestServerSelection.Select(defaultConnection: null, useContainer: null, isCI: false));

    [Fact]
    public void Slot_name_is_used()
        => Assert.Equal(
            new SqlServerTestServer.Container("efcore2"),
            SqlServerTestServerSelection.Select(defaultConnection: null, "efcore2", isCI: false));

    [Fact]
    public void Nothing_set_on_CI_uses_LocalDB()
        => Assert.Equal(
            new SqlServerTestServer.ConnectionString(SqlServerTestServerSelection.LocalDbConnectionString),
            SqlServerTestServerSelection.Select(defaultConnection: null, useContainer: null, isCI: true));

    [Fact]
    public void Explicit_slot_on_CI_is_honored()
        => Assert.Equal(
            new SqlServerTestServer.Container("ci1"),
            SqlServerTestServerSelection.Select(defaultConnection: null, "ci1", isCI: true));

    [Theory]
    [InlineData("Bad Name")]
    [InlineData("-x")]
    [InlineData("a/b")]
    public void Invalid_slot_throws(string slot)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => SqlServerTestServerSelection.Select(defaultConnection: null, slot, isCI: false));

        Assert.Contains(slot, exception.Message);
    }

    [Theory]
    [InlineData("TF_BUILD")]
    [InlineData("GITHUB_ACTIONS")]
    [InlineData("PIPELINE_WORKSPACE")]
    [InlineData("HELIX_CORRELATION_PAYLOAD")]
    public void IsCI_detects(string variable)
        => Assert.True(SqlServerTestServerSelection.IsCI(name => name == variable ? "x" : null));

    [Fact]
    public void IsCI_is_false_without_CI_variables()
        => Assert.False(SqlServerTestServerSelection.IsCI(_ => null));
}
