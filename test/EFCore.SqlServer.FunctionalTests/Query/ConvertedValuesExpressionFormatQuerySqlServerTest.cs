// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesExpressionFormatQuerySqlServerTest : ConvertedValuesExpressionFormatQueryRelationalTestBase<ConvertedValuesExpressionFormatQuerySqlServerTest.ConvertedValuesExpressionFormatQuerySqlServerFixture>
{
    public ConvertedValuesExpressionFormatQuerySqlServerTest(ConvertedValuesExpressionFormatQuerySqlServerFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Sum_price_stored_as_cents()
    {
        await base.Sum_price_stored_as_cents();

        AssertSql(
            """
SELECT ISNULL(SUM(CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0), 0.0)
FROM [ExpressionFormatEntity] AS [e]
""");
    }

    public override async Task Where_price_stored_as_cents_times_two_greater_than_constant()
    {
        await base.Where_price_stored_as_cents_times_two_greater_than_constant();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE (CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0) * 2.0 > 5.0
""");
    }

    public override async Task Where_price_stored_as_cents_greater_than_parameter_compares_provider_values()
    {
        await base.Where_price_stored_as_cents_greater_than_parameter_compares_provider_values();

        AssertSql(
            """
@value='250'

SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[PriceAsCents] > @value
""");
    }

    public override async Task Where_price_stored_as_cents_greater_than_computed_value()
    {
        await base.Where_price_stored_as_cents_greater_than_computed_value();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0 > CAST([e].[Id] * [e].[Id] AS decimal(18,2)) * 0.5
""");
    }

    public override async Task Where_price_stored_as_cents_equal_to_nullable_unconverted_column()
    {
        await base.Where_price_stored_as_cents_equal_to_nullable_unconverted_column();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0 = [e].[UnconvertedNullableDecimal]
""");
    }

    public override async Task Where_coalesce_of_price_stored_as_cents_and_computed_price()
    {
        await base.Where_coalesce_of_price_stored_as_cents_and_computed_price();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE ISNULL(CAST([e].[NullablePriceAsCents] AS decimal(18,2)) / 100.0, CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0 + CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0) > 5.0
""");
    }

    public override async Task Where_conditional_of_price_stored_as_cents_and_computed_price()
    {
        await base.Where_conditional_of_price_stored_as_cents_and_computed_price();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE CASE
    WHEN [e].[Id] > 3 THEN CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0
    ELSE (CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0) * 2.0
END > 6.0
""");
    }

    public override async Task ExecuteUpdate_sets_price_stored_as_cents_to_computed_price()
    {
        await base.ExecuteUpdate_sets_price_stored_as_cents_to_computed_price();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [e]
SET [e].[PriceAsCents] = CAST((CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0 + CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0) * 100.0 AS bigint)
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""",
            //
            """
SELECT TOP(2) [e].[PriceAsCents]
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""");
    }

    public override async Task Where_code_stored_in_lower_case_StartsWith()
    {
        await base.Where_code_stored_in_lower_case_StartsWith();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE UPPER([e].[CodeAsLowerCase]) LIKE N'N2%' OR UPPER([e].[CodeAsLowerCase]) LIKE N'%N3%'
""");
    }

    public override async Task Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values()
    {
        await base.Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[CodeAsLowerCase] = N'n300'
""");
    }

    public override async Task Where_price_stored_as_cents_less_than_computed_value_with_part_of_a_cent()
    {
        await base.Where_price_stored_as_cents_less_than_computed_value_with_part_of_a_cent();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0 < CAST([e].[Id] AS decimal(18,2)) * 1.255
""");
    }

    public override async Task Where_price_stored_as_cents_not_equal_to_computed_value_with_part_of_a_cent()
    {
        await base.Where_price_stored_as_cents_not_equal_to_computed_value_with_part_of_a_cent();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE CAST([e].[PriceAsCents] AS decimal(18,2)) / 100.0 <> CAST([e].[Id] AS decimal(18,2)) * 1.255
""");
    }

    public override async Task Where_expression_format_with_captured_variable()
    {
        await base.Where_expression_format_with_captured_variable();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE (CAST([e].[PriceAsTenths] AS decimal(18,2)) / 10.0) * 2.0 > 5.0
""");
    }

    public override async Task Where_nullable_bool_with_comparison_as_expression_format_equal_to_false()
    {
        await base.Where_nullable_bool_with_comparison_as_expression_format_equal_to_false();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE CASE
    WHEN [e].[NullableActiveAsText] IS NOT NULL THEN CASE
        WHEN [e].[NullableActiveAsText] = N'Y' AND [e].[NullableActiveAsText] IS NOT NULL THEN CAST(1 AS bit)
        ELSE CAST(0 AS bit)
    END
END = CAST(0 AS bit)
""");
    }

    public override async Task Where_nullable_bool_with_comparison_as_expression_format_equal_to_null()
    {
        await base.Where_nullable_bool_with_comparison_as_expression_format_equal_to_null();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[NullableActiveAsText] IS NULL
""");
    }

    public override async Task Where_conditional_of_bools_with_expression_format()
    {
        await base.Where_conditional_of_bools_with_expression_format();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE CASE
    WHEN [e].[Id] > 3 THEN [e].[ActiveAsText]
    ELSE [e].[OtherActiveAsText]
END = N'Y'
""");
    }

    public override async Task Where_subquery_for_bool_with_expression_format()
    {
        await base.Where_subquery_for_bool_with_expression_format();

        AssertSql(
            """
SELECT [e].[Id]
FROM [ExpressionFormatEntity] AS [e]
WHERE (
    SELECT TOP(1) [e0].[ActiveAsText]
    FROM [ExpressionFormatEntity] AS [e0]
    WHERE [e0].[Id] = [e].[Id]) = N'Y'
""");
    }

    public override async Task ExecuteUpdate_sets_price_stored_as_cents_to_unconverted_column()
    {
        await base.ExecuteUpdate_sets_price_stored_as_cents_to_unconverted_column();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [e]
SET [e].[PriceAsCents] = CAST(ISNULL([e].[UnconvertedNullableDecimal] * 2.0, 0.0) * 100.0 AS bigint)
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""",
            //
            """
SELECT TOP(2) [e].[PriceAsCents]
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""");
    }

    public override async Task ExecuteUpdate_sets_unconverted_column_to_price_stored_as_cents()
    {
        await base.ExecuteUpdate_sets_unconverted_column_to_price_stored_as_cents();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [e]
SET [e].[UnconvertedNullableDecimal] = CAST([e].[Box_PriceAsCents] AS decimal(18,2)) / 100.0
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""",
            //
            """
SELECT TOP(2) [e].[UnconvertedNullableDecimal]
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""");
    }

    public override async Task ExecuteUpdate_sets_complex_type_with_price_stored_as_cents_to_unconverted_one()
    {
        await base.ExecuteUpdate_sets_complex_type_with_price_stored_as_cents_to_unconverted_one();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [e]
SET [e].[Box_PriceAsCents] = CAST([e].[UnconvertedBox_PriceAsCents] * 100.0 AS bigint)
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""",
            //
            """
SELECT TOP(2) [e].[Box_PriceAsCents]
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""");
    }

    public override async Task ExecuteUpdate_sets_unconverted_complex_type_to_one_with_price_stored_as_cents()
    {
        await base.ExecuteUpdate_sets_unconverted_complex_type_to_one_with_price_stored_as_cents();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [e]
SET [e].[UnconvertedBox_PriceAsCents] = CAST([e].[Box_PriceAsCents] AS decimal(18,2)) / 100.0
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""",
            //
            """
SELECT TOP(2) [e].[UnconvertedBox_PriceAsCents]
FROM [ExpressionFormatEntity] AS [e]
WHERE [e].[Id] = 1
""");
    }

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class ConvertedValuesExpressionFormatQuerySqlServerFixture : ConvertedValuesExpressionFormatQueryFixtureBase, ITestSqlLoggerFactory
    {
        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override ITestStoreFactory TestStoreFactory
            => SqlServerTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => SqlServerTestEnvironment.SetCompatibilityLevelFromEnvironment(base.AddOptions(builder));
    }
}
