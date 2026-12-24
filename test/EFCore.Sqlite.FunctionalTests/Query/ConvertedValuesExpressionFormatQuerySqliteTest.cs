// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesExpressionFormatQuerySqliteTest : ConvertedValuesExpressionFormatQueryRelationalTestBase<ConvertedValuesExpressionFormatQuerySqliteTest.ConvertedValuesExpressionFormatQuerySqliteFixture>
{
    public ConvertedValuesExpressionFormatQuerySqliteTest(ConvertedValuesExpressionFormatQuerySqliteFixture fixture, ITestOutputHelper testOutputHelper)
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
SELECT COALESCE(ef_sum(ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0')), '0.0')
FROM "ExpressionFormatEntity" AS "e"
""");
    }

    public override async Task Where_price_stored_as_cents_times_two_greater_than_constant()
    {
        await base.Where_price_stored_as_cents_times_two_greater_than_constant();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE ef_compare(ef_multiply(ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0'), '2.0'), '5.0') > 0
""");
    }

    public override async Task Where_price_stored_as_cents_greater_than_parameter_compares_provider_values()
    {
        await base.Where_price_stored_as_cents_greater_than_parameter_compares_provider_values();

        AssertSql(
            """
@value='250'

SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE "e"."PriceAsCents" > @value
""");
    }

    public override async Task Where_price_stored_as_cents_greater_than_computed_value()
    {
        await base.Where_price_stored_as_cents_greater_than_computed_value();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE ef_compare(ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0'), ef_multiply(CAST("e"."Id" * "e"."Id" AS TEXT), '0.5')) > 0
""");
    }

    public override async Task Where_price_stored_as_cents_equal_to_nullable_unconverted_column()
    {
        await base.Where_price_stored_as_cents_equal_to_nullable_unconverted_column();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0') = "e"."UnconvertedNullableDecimal" OR (ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0') IS NULL AND "e"."UnconvertedNullableDecimal" IS NULL)
""");
    }

    public override async Task Where_coalesce_of_price_stored_as_cents_and_computed_price()
    {
        await base.Where_coalesce_of_price_stored_as_cents_and_computed_price();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE ef_compare(COALESCE(ef_divide(CAST("e"."NullablePriceAsCents" AS TEXT), '100.0'), ef_add(ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0'), ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0'))), '5.0') > 0
""");
    }

    public override async Task Where_conditional_of_price_stored_as_cents_and_computed_price()
    {
        await base.Where_conditional_of_price_stored_as_cents_and_computed_price();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE ef_compare(CASE
    WHEN "e"."Id" > 3 THEN ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0')
    ELSE ef_multiply(ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0'), '2.0')
END, '6.0') > 0
""");
    }

    public override async Task ExecuteUpdate_sets_price_stored_as_cents_to_computed_price()
    {
        await base.ExecuteUpdate_sets_price_stored_as_cents_to_computed_price();

        AssertSql(
            """
UPDATE "ExpressionFormatEntity" AS "e"
SET "PriceAsCents" = CAST(ef_multiply(ef_add(ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0'), ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0')), '100.0') AS INTEGER)
WHERE "e"."Id" = 1
""",
            //
            """
SELECT "e"."PriceAsCents"
FROM "ExpressionFormatEntity" AS "e"
WHERE "e"."Id" = 1
LIMIT 2
""");
    }

    public override async Task Where_code_stored_in_lower_case_StartsWith()
    {
        await base.Where_code_stored_in_lower_case_StartsWith();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE upper("e"."CodeAsLowerCase") LIKE 'N2%' OR instr(upper("e"."CodeAsLowerCase"), 'N3') > 0
""");
    }

    public override async Task Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values()
    {
        await base.Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE "e"."CodeAsLowerCase" = 'n300'
""");
    }

    public override async Task Where_price_stored_as_cents_less_than_computed_value_with_part_of_a_cent()
    {
        await base.Where_price_stored_as_cents_less_than_computed_value_with_part_of_a_cent();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE ef_compare(ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0'), ef_multiply(CAST("e"."Id" AS TEXT), '1.255')) < 0
""");
    }

    public override async Task Where_price_stored_as_cents_not_equal_to_computed_value_with_part_of_a_cent()
    {
        await base.Where_price_stored_as_cents_not_equal_to_computed_value_with_part_of_a_cent();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0') <> ef_multiply(CAST("e"."Id" AS TEXT), '1.255') OR ef_divide(CAST("e"."PriceAsCents" AS TEXT), '100.0') IS NULL
""");
    }

    public override async Task Where_expression_format_with_captured_variable()
    {
        await base.Where_expression_format_with_captured_variable();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE ef_compare(ef_multiply(ef_divide(CAST("e"."PriceAsTenths" AS TEXT), '10.0'), '2.0'), '5.0') > 0
""");
    }

    public override async Task Where_nullable_bool_with_comparison_as_expression_format_equal_to_false()
    {
        await base.Where_nullable_bool_with_comparison_as_expression_format_equal_to_false();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE CASE
    WHEN "e"."NullableActiveAsText" IS NOT NULL THEN "e"."NullableActiveAsText" = 'Y' AND "e"."NullableActiveAsText" IS NOT NULL
END = 0
""");
    }

    public override async Task Where_nullable_bool_with_comparison_as_expression_format_equal_to_null()
    {
        await base.Where_nullable_bool_with_comparison_as_expression_format_equal_to_null();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE "e"."NullableActiveAsText" IS NULL
""");
    }

    public override async Task Where_conditional_of_bools_with_expression_format()
    {
        await base.Where_conditional_of_bools_with_expression_format();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE CASE
    WHEN "e"."Id" > 3 THEN "e"."ActiveAsText"
    ELSE "e"."OtherActiveAsText"
END = 'Y'
""");
    }

    public override async Task Where_subquery_for_bool_with_expression_format()
    {
        await base.Where_subquery_for_bool_with_expression_format();

        AssertSql(
            """
SELECT "e"."Id"
FROM "ExpressionFormatEntity" AS "e"
WHERE (
    SELECT "e0"."ActiveAsText"
    FROM "ExpressionFormatEntity" AS "e0"
    WHERE "e0"."Id" = "e"."Id"
    LIMIT 1) = 'Y'
""");
    }

    public override async Task ExecuteUpdate_sets_price_stored_as_cents_to_unconverted_column()
    {
        await base.ExecuteUpdate_sets_price_stored_as_cents_to_unconverted_column();

        AssertSql(
            """
UPDATE "ExpressionFormatEntity" AS "e"
SET "PriceAsCents" = CAST(ef_multiply(COALESCE(ef_multiply("e"."UnconvertedNullableDecimal", '2.0'), '0.0'), '100.0') AS INTEGER)
WHERE "e"."Id" = 1
""",
            //
            """
SELECT "e"."PriceAsCents"
FROM "ExpressionFormatEntity" AS "e"
WHERE "e"."Id" = 1
LIMIT 2
""");
    }

    public override async Task ExecuteUpdate_sets_unconverted_column_to_price_stored_as_cents()
    {
        await base.ExecuteUpdate_sets_unconverted_column_to_price_stored_as_cents();

        AssertSql(
            """
UPDATE "ExpressionFormatEntity" AS "e"
SET "UnconvertedNullableDecimal" = ef_divide(CAST("e"."Box_PriceAsCents" AS TEXT), '100.0')
WHERE "e"."Id" = 1
""",
            //
            """
SELECT "e"."UnconvertedNullableDecimal"
FROM "ExpressionFormatEntity" AS "e"
WHERE "e"."Id" = 1
LIMIT 2
""");
    }

    public override async Task ExecuteUpdate_sets_complex_type_with_price_stored_as_cents_to_unconverted_one()
    {
        await base.ExecuteUpdate_sets_complex_type_with_price_stored_as_cents_to_unconverted_one();

        AssertSql(
            """
UPDATE "ExpressionFormatEntity" AS "e"
SET "Box_PriceAsCents" = CAST(ef_multiply("e"."UnconvertedBox_PriceAsCents", '100.0') AS INTEGER)
WHERE "e"."Id" = 1
""",
            //
            """
SELECT "e"."Box_PriceAsCents"
FROM "ExpressionFormatEntity" AS "e"
WHERE "e"."Id" = 1
LIMIT 2
""");
    }

    public override async Task ExecuteUpdate_sets_unconverted_complex_type_to_one_with_price_stored_as_cents()
    {
        await base.ExecuteUpdate_sets_unconverted_complex_type_to_one_with_price_stored_as_cents();

        AssertSql(
            """
UPDATE "ExpressionFormatEntity" AS "e"
SET "UnconvertedBox_PriceAsCents" = ef_divide(CAST("e"."Box_PriceAsCents" AS TEXT), '100.0')
WHERE "e"."Id" = 1
""",
            //
            """
SELECT "e"."UnconvertedBox_PriceAsCents"
FROM "ExpressionFormatEntity" AS "e"
WHERE "e"."Id" = 1
LIMIT 2
""");
    }

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class ConvertedValuesExpressionFormatQuerySqliteFixture : ConvertedValuesExpressionFormatQueryFixtureBase, ITestSqlLoggerFactory
    {
        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override ITestStoreFactory TestStoreFactory
            => SqliteTestStoreFactory.Instance;
    }
}
