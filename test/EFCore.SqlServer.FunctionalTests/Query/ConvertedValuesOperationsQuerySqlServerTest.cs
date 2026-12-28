// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Xunit.Sdk;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesOperationsQuerySqlServerTest : ConvertedValuesOperationsQueryRelationalTestBase<ConvertedValuesOperationsQuerySqlServerTest.ConvertedValuesOperationsQuerySqlServerFixture>
{
    public ConvertedValuesOperationsQuerySqlServerTest(ConvertedValuesOperationsQuerySqlServerFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Select_enum_as_string_cast_to_int()
    {
        await base.Select_enum_as_string_cast_to_int();

        AssertSql(
            """
SELECT CASE [o].[EnumAsString]
    WHEN N'Zulu' THEN 0
    WHEN N'Alpha' THEN 1
    WHEN N'Mike' THEN 2
    WHEN N'Bravo' THEN 10
    ELSE TRY_CONVERT(int, [o].[EnumAsString])
END
FROM [OperationsEntity] AS [o]
ORDER BY [o].[Id]
""");
    }

    public override async Task Where_enum_as_string_cast_to_long_plus_constant()
    {
        await base.Where_enum_as_string_cast_to_long_plus_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE CAST(CASE [o].[EnumAsString]
    WHEN N'Zulu' THEN 0
    WHEN N'Alpha' THEN 1
    WHEN N'Mike' THEN 2
    WHEN N'Bravo' THEN 10
    ELSE TRY_CONVERT(int, [o].[EnumAsString])
END AS bigint) + CAST(1 AS bigint) > CAST(2 AS bigint)
""");
    }

    public override async Task Where_enum_as_string_ToString_is_the_provider_value()
    {
        await base.Where_enum_as_string_ToString_is_the_provider_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[EnumAsString] LIKE N'A%'
""");
    }

    public override async Task Where_enum_as_string_cast_to_object_is_the_provider_value()
    {
        await base.Where_enum_as_string_cast_to_object_is_the_provider_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[EnumAsString] LIKE N'M%'
""");
    }

    public override async Task Where_int_as_string_plus_constant()
    {
        await base.Where_int_as_string_plus_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE TRY_CONVERT(int, [o].[IntAsString]) + 1 > 10
""");
    }

    public override async Task Select_int_as_string_times_column()
    {
        await base.Select_int_as_string_times_column();

        AssertSql(
            """
SELECT TRY_CONVERT(int, [o].[IntAsString]) * [o].[Id]
FROM [OperationsEntity] AS [o]
ORDER BY [o].[Id]
""");
    }

    public override async Task Where_negated_int_as_string()
    {
        await base.Where_negated_int_as_string();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE -TRY_CONVERT(int, [o].[IntAsString]) > 0
""");
    }

    public override async Task Where_Math_Abs_of_int_as_string()
    {
        await base.Where_Math_Abs_of_int_as_string();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE ABS(TRY_CONVERT(int, [o].[IntAsString])) = 5
""");
    }

    public override async Task Sum_int_as_string()
    {
        await base.Sum_int_as_string();

        AssertSql(
            """
SELECT ISNULL(SUM(TRY_CONVERT(int, [o].[IntAsString])), 0)
FROM [OperationsEntity] AS [o]
""");
    }

    public override async Task Sum_decimal_as_string_with_selector()
    {
        await base.Sum_decimal_as_string_with_selector();

        AssertSql(
            """
SELECT COALESCE(SUM(TRY_CONVERT(decimal(30,5), [o].[DecimalAsString])), 0.0)
FROM [OperationsEntity] AS [o]
""");
    }

    public override async Task Average_int_as_string()
    {
        await base.Average_int_as_string();

        AssertSql(
            """
SELECT AVG(CAST(TRY_CONVERT(int, [o].[IntAsString]) AS float))
FROM [OperationsEntity] AS [o]
""");
    }

    public override async Task GroupBy_Sum_int_as_string()
    {
        await base.GroupBy_Sum_int_as_string();

        AssertSql(
            """
SELECT [o].[Group] AS [Key], ISNULL(SUM(TRY_CONVERT(int, [o].[IntAsString])), 0) AS [Sum]
FROM [OperationsEntity] AS [o]
GROUP BY [o].[Group]
""");
    }

    public override async Task Where_DateTime_as_ticks_Year()
    {
        await base.Where_DateTime_as_ticks_Year();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE DATEPART(year, DATEADD(nanosecond, CAST([o].[DateTimeAsTicks] % CAST(10000000 AS bigint) AS int) * 100, DATEADD(second, CAST(([o].[DateTimeAsTicks] / CAST(10000000 AS bigint)) % CAST(86400 AS bigint) AS int), DATEADD(day, CAST([o].[DateTimeAsTicks] / CAST(864000000000 AS bigint) AS int), CAST('0001-01-01' AS datetime2))))) > 2021
""");
    }

    public override async Task Select_DateTime_as_ticks_Month_and_Second()
    {
        await base.Select_DateTime_as_ticks_Month_and_Second();

        AssertSql(
            """
SELECT [o].[Id], DATEPART(month, DATEADD(nanosecond, CAST([o].[DateTimeAsTicks] % CAST(10000000 AS bigint) AS int) * 100, DATEADD(second, CAST(([o].[DateTimeAsTicks] / CAST(10000000 AS bigint)) % CAST(86400 AS bigint) AS int), DATEADD(day, CAST([o].[DateTimeAsTicks] / CAST(864000000000 AS bigint) AS int), CAST('0001-01-01' AS datetime2))))) AS [Month], DATEPART(second, DATEADD(nanosecond, CAST([o].[DateTimeAsTicks] % CAST(10000000 AS bigint) AS int) * 100, DATEADD(second, CAST(([o].[DateTimeAsTicks] / CAST(10000000 AS bigint)) % CAST(86400 AS bigint) AS int), DATEADD(day, CAST([o].[DateTimeAsTicks] / CAST(864000000000 AS bigint) AS int), CAST('0001-01-01' AS datetime2))))) AS [Second]
FROM [OperationsEntity] AS [o]
""");
    }

    public override async Task Where_DateTime_as_ticks_AddDays_greater_than_parameter()
    {
        await base.Where_DateTime_as_ticks_AddDays_greater_than_parameter();

        AssertSql(
            """
@value='2022-03-05T00:00:00.0000000'

SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE DATEADD(day, CAST(1.0E0 AS int), DATEADD(nanosecond, CAST([o].[DateTimeAsTicks] % CAST(10000000 AS bigint) AS int) * 100, DATEADD(second, CAST(([o].[DateTimeAsTicks] / CAST(10000000 AS bigint)) % CAST(86400 AS bigint) AS int), DATEADD(day, CAST([o].[DateTimeAsTicks] / CAST(864000000000 AS bigint) AS int), CAST('0001-01-01' AS datetime2))))) > @value
""");
    }

    public override async Task Where_DateTime_as_string_Year()
    {
        await base.Where_DateTime_as_string_Year();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE DATEPART(year, TRY_CONVERT(datetime2, [o].[DateTimeAsString])) > 2021
""");
    }

    public override async Task Sum_TimeSpan_as_ticks_Ticks()
    {
        await base.Sum_TimeSpan_as_ticks_Ticks();

        AssertSql(
            """
SELECT ISNULL(SUM([o].[TimeSpanAsTicks]), CAST(0 AS bigint))
FROM [OperationsEntity] AS [o]
""");
    }

    public override async Task Where_TimeOnly_as_ticks_Hour()
    {
        await base.Where_TimeOnly_as_ticks_Hour();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE DATEPART(hour, CAST(DATEADD(nanosecond, CAST([o].[TimeOnlyAsTicks] % CAST(10000000 AS bigint) AS int) * 100, DATEADD(second, CAST(([o].[TimeOnlyAsTicks] / CAST(10000000 AS bigint)) % CAST(86400 AS bigint) AS int), DATEADD(day, CAST([o].[TimeOnlyAsTicks] / CAST(864000000000 AS bigint) AS int), CAST('0001-01-01' AS datetime2)))) AS time)) > 5
""");
    }

    public override async Task Where_TimeOnly_as_ticks_is_between_parameters()
    {
        await base.Where_TimeOnly_as_ticks_is_between_parameters();

        AssertSql(
            """
@start='180000000000'
@end='324000000000'

SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE (@start <= @end AND [o].[TimeOnlyAsTicks] >= @start AND [o].[TimeOnlyAsTicks] < @end) OR (@start > @end AND ([o].[TimeOnlyAsTicks] >= @start OR [o].[TimeOnlyAsTicks] < @end))
""");
    }

    public override async Task Where_sum_of_TimeSpans_as_ticks_adds_provider_values()
    {
        await base.Where_sum_of_TimeSpans_as_ticks_adds_provider_values();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[TimeSpanAsTicks] + [o].[TimeSpanAsTicks] > CAST(1080000000000 AS bigint)
""");
    }

    public override async Task Where_TimeSpan_as_string_less_than_parameter()
    {
        await AssertStoredTextIsUsed(() => base.Where_TimeSpan_as_string_less_than_parameter());

        AssertSql(
            """
@value='23:00:00' (Nullable = false) (Size = 48)

SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[TimeSpanAsString] < @value
""");
    }

    public override async Task Where_TimeSpan_as_string_greater_than_or_equal_to_constant()
    {
        await AssertStoredTextIsUsed(() => base.Where_TimeSpan_as_string_greater_than_or_equal_to_constant());

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[TimeSpanAsString] >= N'1.00:00:00'
""");
    }

    public override async Task OrderBy_TimeSpan_as_string()
    {
        await AssertStoredTextIsUsed(() => base.OrderBy_TimeSpan_as_string());

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
ORDER BY [o].[TimeSpanAsString]
""");
    }

    public override async Task Max_TimeSpan_as_string()
    {
        await AssertStoredTextIsUsed(() => base.Max_TimeSpan_as_string());

        AssertSql(
            """
SELECT MAX([o].[TimeSpanAsString])
FROM [OperationsEntity] AS [o]
""");
    }

    public override async Task Where_TimeSpan_as_string_equal_to_parameter_compares_provider_values()
    {
        await base.Where_TimeSpan_as_string_equal_to_parameter_compares_provider_values();

        AssertSql(
            """
@value='1.00:00:00' (Nullable = false) (Size = 48)

SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[TimeSpanAsString] = @value
""");
    }

    public override async Task Where_conditional_of_bools_as_string()
    {
        await base.Where_conditional_of_bools_as_string();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE CASE
    WHEN [o].[Id] > 3 THEN [o].[BoolAsString]
    ELSE [o].[OtherBoolAsString]
END = N'Yes'
""");
    }

    public override async Task Where_subquery_for_bool_as_string()
    {
        await base.Where_subquery_for_bool_as_string();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE (
    SELECT TOP(1) [o0].[BoolAsString]
    FROM [OperationsEntity] AS [o0]
    WHERE [o0].[Id] = [o].[Id]) = N'Yes'
""");
    }

    public override async Task Where_coalesce_of_bools_as_string()
    {
        await base.Where_coalesce_of_bools_as_string();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE COALESCE([o].[NullableBoolAsString], [o].[OtherBoolAsString]) = N'Yes'
""");
    }

    public override async Task ExecuteUpdate_sets_enum_stored_as_number_to_enum_as_string()
    {
        await base.ExecuteUpdate_sets_enum_stored_as_number_to_enum_as_string();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [o]
SET [o].[EnumAsNumber] = CASE [o].[EnumAsString]
    WHEN N'Zulu' THEN 0
    WHEN N'Alpha' THEN 1
    WHEN N'Mike' THEN 2
    WHEN N'Bravo' THEN 10
    ELSE TRY_CONVERT(int, [o].[EnumAsString])
END
FROM [OperationsEntity] AS [o]
WHERE [o].[Id] = 2
""",
            //
            """
SELECT TOP(2) [o].[EnumAsNumber]
FROM [OperationsEntity] AS [o]
WHERE [o].[Id] = 2
""");
    }

    [Fact]
    public virtual async Task DataLength_of_decimal_as_string_is_that_of_the_stored_value()
    {
        using var context = CreateContext();

        // '9' is stored in one character of two bytes, where a decimal takes nine bytes or more.
        Assert.Equal(
            [2],
            await context.Set<OperationsEntity>().Where(e => EF.Functions.DataLength(e.DecimalAsString) == 2 && e.Id == 2)
                .Select(e => e.Id).ToListAsync());

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE DATALENGTH([o].[DecimalAsString]) = 2 AND [o].[Id] = 2
""");
    }

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

    // SQL Server has no type for a time span of a day or more, so the text is compared, with a warning.
    private async Task AssertStoredTextIsUsed(Func<Task> query)
    {
        await Assert.ThrowsAnyAsync<XunitException>(query);

        Assert.Contains(Fixture.ListLoggerFactory.Log, l => l.Id == CoreEventId.ProviderValueUsedInQueryWarning);
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class ConvertedValuesOperationsQuerySqlServerFixture : ConvertedValuesOperationsQueryFixtureBase, ITestSqlLoggerFactory
    {
        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override ITestStoreFactory TestStoreFactory
            => SqlServerTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => SqlServerTestEnvironment.SetCompatibilityLevelFromEnvironment(base.AddOptions(builder));
    }
}
