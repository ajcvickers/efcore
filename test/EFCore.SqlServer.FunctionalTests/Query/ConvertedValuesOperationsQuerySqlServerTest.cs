// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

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

    public override async Task Where_DateTime_as_ticks_Ticks_is_the_provider_value()
    {
        await base.Where_DateTime_as_ticks_Ticks_is_the_provider_value();

        AssertSql(
            """
@value='637765920000000000'

SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[DateTimeAsTicks] > @value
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

    public override async Task Where_TimeSpan_as_ticks_Ticks_greater_than_constant()
    {
        await base.Where_TimeSpan_as_ticks_Ticks_greater_than_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[TimeSpanAsTicks] > CAST(864000000000 AS bigint)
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

    public override async Task Where_wrapper_member_is_the_provider_value()
    {
        await base.Where_wrapper_member_is_the_provider_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[Wrapped] > 300
""");
    }

    public override async Task OrderBy_wrapper_member()
    {
        await base.OrderBy_wrapper_member();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
ORDER BY [o].[Wrapped] DESC
""");
    }

    public override async Task Select_wrapper_member_plus_constant()
    {
        await base.Select_wrapper_member_plus_constant();

        AssertSql(
            """
SELECT [o].[Wrapped] + 1
FROM [OperationsEntity] AS [o]
ORDER BY [o].[Id]
""");
    }

    public override async Task Where_nullable_wrapper_member()
    {
        await base.Where_nullable_wrapper_member();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[NullableWrapped] > 300
""");
    }

    public override async Task Where_wrapper_method_is_the_provider_value()
    {
        await base.Where_wrapper_method_is_the_provider_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[WrappedText] LIKE N'N3%'
""");
    }

    public override async Task Sum_price_stored_as_cents()
    {
        await base.Sum_price_stored_as_cents();

        AssertSql(
            """
SELECT ISNULL(SUM(CAST([o].[PriceAsCents] AS decimal(18,2)) / 100.0), 0.0)
FROM [OperationsEntity] AS [o]
""");
    }

    public override async Task Where_price_stored_as_cents_times_two_greater_than_constant()
    {
        await base.Where_price_stored_as_cents_times_two_greater_than_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE (CAST([o].[PriceAsCents] AS decimal(18,2)) / 100.0) * 2.0 > 5.0
""");
    }

    public override async Task Where_price_stored_as_cents_greater_than_parameter_compares_provider_values()
    {
        await base.Where_price_stored_as_cents_greater_than_parameter_compares_provider_values();

        AssertSql(
            """
@value='250'

SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[PriceAsCents] > @value
""");
    }

    public override async Task Where_price_stored_as_cents_greater_than_computed_value()
    {
        await base.Where_price_stored_as_cents_greater_than_computed_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[PriceAsCents] > CAST(CAST([o].[Id] * [o].[Id] AS decimal(18,2)) * 0.5 * 100.0 AS bigint)
""");
    }

    public override async Task Where_price_stored_as_cents_equal_to_nullable_unconverted_column()
    {
        await base.Where_price_stored_as_cents_equal_to_nullable_unconverted_column();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[PriceAsCents] = CAST([o].[UnconvertedNullableDecimal] * 100.0 AS bigint)
""");
    }

    public override async Task Where_coalesce_of_price_stored_as_cents_and_computed_price()
    {
        await base.Where_coalesce_of_price_stored_as_cents_and_computed_price();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE COALESCE([o].[NullablePriceAsCents], CAST((CAST([o].[PriceAsCents] AS decimal(18,2)) / 100.0 + CAST([o].[PriceAsCents] AS decimal(18,2)) / 100.0) * 100.0 AS bigint)) > CAST(500 AS bigint)
""");
    }

    public override async Task Where_conditional_of_price_stored_as_cents_and_computed_price()
    {
        await base.Where_conditional_of_price_stored_as_cents_and_computed_price();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE CASE
    WHEN [o].[Id] > 3 THEN [o].[PriceAsCents]
    ELSE CAST((CAST([o].[PriceAsCents] AS decimal(18,2)) / 100.0) * 2.0 * 100.0 AS bigint)
END > CAST(600 AS bigint)
""");
    }

    public override async Task ExecuteUpdate_sets_price_stored_as_cents_to_computed_price()
    {
        await base.ExecuteUpdate_sets_price_stored_as_cents_to_computed_price();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [o]
SET [o].[PriceAsCents] = CAST((CAST([o].[PriceAsCents] AS decimal(18,2)) / 100.0 + CAST([o].[PriceAsCents] AS decimal(18,2)) / 100.0) * 100.0 AS bigint)
FROM [OperationsEntity] AS [o]
WHERE [o].[Id] = 1
""",
            //
            """
SELECT TOP(2) [o].[PriceAsCents]
FROM [OperationsEntity] AS [o]
WHERE [o].[Id] = 1
""");
    }

    public override async Task Where_code_stored_in_lower_case_StartsWith()
    {
        await base.Where_code_stored_in_lower_case_StartsWith();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE UPPER([o].[CodeAsLowerCase]) LIKE N'N2%' OR UPPER([o].[CodeAsLowerCase]) LIKE N'%N3%'
""");
    }

    public override async Task Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values()
    {
        await base.Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[CodeAsLowerCase] = N'n300'
""");
    }

    public override async Task Select_wrapper_member()
    {
        await base.Select_wrapper_member();

        AssertSql(
            """
SELECT [o].[Wrapped]
FROM [OperationsEntity] AS [o]
ORDER BY [o].[Id]
""");
    }

    public override async Task Where_wrapper_member_in_list()
    {
        await base.Where_wrapper_member_in_list();

        AssertSql(
            """
@values1='200'
@values2='500'
@values3='700'

SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[Wrapped] IN (@values1, @values2, @values3)
""");
    }

    public override async Task Where_wrapper_member_equal_to_member_of_parameter()
    {
        await base.Where_wrapper_member_equal_to_member_of_parameter();

        AssertSql(
            """
@value_Value='300'

SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[Wrapped] = @value_Value
""");
    }

    public override async Task Where_wrapper_member_equal_to_member_of_other_wrapper()
    {
        await base.Where_wrapper_member_equal_to_member_of_other_wrapper();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[Wrapped] = [o].[NullableWrapped]
""");
    }

    public override async Task Max_wrapper_member()
    {
        await base.Max_wrapper_member();

        AssertSql(
            """
SELECT MAX([o].[Wrapped])
FROM [OperationsEntity] AS [o]
""");
    }

    public override async Task GroupBy_static_method_Max_wrapper_member()
    {
        await base.GroupBy_static_method_Max_wrapper_member();

        AssertSql(
            """
SELECT [o0].[Key], MAX([o0].[Wrapped]) AS [Max]
FROM (
    SELECT [o].[Wrapped], [o].[WrappedByMethod] AS [Key]
    FROM [OperationsEntity] AS [o]
) AS [o0]
GROUP BY [o0].[Key]
""");
    }

    public override async Task Join_on_wrapper_member()
    {
        await base.Join_on_wrapper_member();

        AssertSql(
            """
SELECT [o].[Id], [o0].[Id] AS [Other]
FROM [OperationsEntity] AS [o]
INNER JOIN [OperationsEntity] AS [o0] ON [o].[Wrapped] = [o0].[Id] * 200
""");
    }

    public override async Task Where_static_method_is_the_provider_value()
    {
        await base.Where_static_method_is_the_provider_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[WrappedByMethod] > 10
""");
    }

    public override async Task Where_method_of_wrapper_method_result()
    {
        await base.Where_method_of_wrapper_method_result();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE SUBSTRING([o].[WrappedText], 1 + 1, LEN([o].[WrappedText])) = N'300'
""");
    }

    public override async Task Where_nullable_wrapper_method_is_null()
    {
        await base.Where_nullable_wrapper_method_is_null();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[NullableWrappedText] IS NULL
""");
    }

    public override async Task Where_wrapper_member_in_complex_type_as_json()
    {
        await base.Where_wrapper_member_in_complex_type_as_json();

        if (SqlServerTestEnvironment.IsJsonTypeSupported)
        {
            AssertSql(
                """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE JSON_VALUE([o].[Details], '$.Wrapped' RETURNING int) > 300
""");
        }
        else
        {
            AssertSql(
                """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE CAST(JSON_VALUE([o].[Details], '$.Wrapped') AS int) > 300
""");
        }
    }

    public override async Task Where_wrapper_member_in_primitive_collection()
    {
        await base.Where_wrapper_member_in_primitive_collection();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE EXISTS (
    SELECT 1
    FROM OPENJSON([o].[WrappedList]) WITH ([value] int '$') AS [w]
    WHERE [w].[value] > 300)
""");
    }

    public override async Task Where_ToString_of_enum_that_is_its_own_text_conversion()
    {
        await base.Where_ToString_of_enum_that_is_its_own_text_conversion();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OperationsEntity] AS [o]
WHERE [o].[EnumAsItsText] = N'Mike'
""");
    }

    public override async Task Where_wrapper_member_that_is_not_the_conversion()
    {
        await base.Where_wrapper_member_that_is_not_the_conversion();

        AssertSql();
    }

    public override async Task ExecuteUpdate_sets_unconverted_column_to_wrapper_member()
    {
        await base.ExecuteUpdate_sets_unconverted_column_to_wrapper_member();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [o]
SET [o].[Group] = [o].[Wrapped]
FROM [OperationsEntity] AS [o]
WHERE [o].[Id] = 3
""",
            //
            """
SELECT TOP(2) [o].[Group]
FROM [OperationsEntity] AS [o]
WHERE [o].[Id] = 3
""");
    }

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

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
