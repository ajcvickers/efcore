// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesSettersQuerySqliteTest : ConvertedValuesSettersQueryRelationalTestBase<ConvertedValuesSettersQuerySqliteTest.ConvertedValuesSettersQuerySqliteFixture>
{
    public ConvertedValuesSettersQuerySqliteTest(ConvertedValuesSettersQuerySqliteFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Set_wrapper_made_from_its_own_member()
    {
        await base.Set_wrapper_made_from_its_own_member();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "Balance" = ef_add("s"."Balance", '10.0')
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_wrapper_made_from_unconverted_column()
    {
        await base.Set_wrapper_made_from_unconverted_column();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "Balance" = CAST("s"."Count" AS TEXT)
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_wrapper_made_from_column_stored_as_text()
    {
        await base.Set_wrapper_made_from_column_stored_as_text();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "Balance" = CAST(CAST("s"."CountAsText" AS INTEGER) AS TEXT)
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_wrapper_made_from_subquery()
    {
        await base.Set_wrapper_made_from_subquery();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "Balance" = CAST((
    SELECT COALESCE(SUM("s0"."Count"), 0)
    FROM "SettersEntity" AS "s0"
    WHERE "s0"."Id" <= "s"."Id") AS TEXT)
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_nullable_wrapper()
    {
        await base.Set_nullable_wrapper();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "NullableBalance" = ef_multiply("s"."Balance", '2.0')
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_nullable_wrapper_made_from_its_own_member_keeps_null()
    {
        await base.Set_nullable_wrapper_made_from_its_own_member_keeps_null();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "NullableBalance" = ef_multiply("s"."NullableBalance", '2.0')
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_reference_type_wrapper()
    {
        await base.Set_reference_type_wrapper();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "Title" = COALESCE("s"."Title", '') || '!'
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_DateTimeOffset_stored_as_DateTime()
    {
        await base.Set_DateTimeOffset_stored_as_DateTime();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "When" = rtrim(rtrim(strftime('%Y-%m-%d %H:%M:%f', "s"."When", CAST(1.0 AS TEXT) || ' hours'), '0'), '.')
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_wrapper_in_complex_type()
    {
        await base.Set_wrapper_in_complex_type();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "Details_Balance" = ef_add("s"."Details_Balance", CAST("s"."Count" AS TEXT))
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_prefixed_text_to_expression_that_is_also_its_conversion()
    {
        await base.Set_prefixed_text_to_expression_that_is_also_its_conversion();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "Code" = 'x:' || COALESCE(substr("s"."Name", 2 + 1), '')
""",
            //
            """
SELECT "s"."Id"
FROM "SettersEntity" AS "s"
WHERE "s"."Code" = 'x:me2'
LIMIT 2
""");
    }

    public override async Task Set_amount_stored_as_cents_to_its_conversion_of_a_column()
    {
        await base.Set_amount_stored_as_cents_to_its_conversion_of_a_column();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "AmountAsCents" = "s"."Count"
""",
            //
            """
SELECT "s"."Id", "s"."AmountAsCents", "s"."Balance", "s"."Code", "s"."Count", "s"."CountAsText", "s"."Name", "s"."NullableBalance", "s"."Title", "s"."UndeclaredBalance", "s"."When", "s"."Details_Balance", "s"."JsonDetails"
FROM "SettersEntity" AS "s"
ORDER BY "s"."Id"
""");
    }

    public override async Task Set_wrapper_is_found_by_its_new_value()
    {
        await base.Set_wrapper_is_found_by_its_new_value();

        AssertSql(
            """
UPDATE "SettersEntity" AS "s"
SET "Balance" = ef_add("s"."Balance", '10.0')
""",
            //
            """
SELECT "s"."Id"
FROM "SettersEntity" AS "s"
WHERE "s"."Balance" = '30.5'
LIMIT 2
""");
    }

    public override async Task Set_wrapper_with_undeclared_converter_is_not_translated()
    {
        await base.Set_wrapper_with_undeclared_converter_is_not_translated();

        AssertSql();
    }

    public override async Task Set_wrapper_to_another_conversion_is_not_translated()
    {
        await base.Set_wrapper_to_another_conversion_is_not_translated();

        AssertSql();
    }

    public override async Task Set_wrapper_in_json_is_not_translated()
    {
        await base.Set_wrapper_in_json_is_not_translated();

        AssertSql();
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class ConvertedValuesSettersQuerySqliteFixture : ConvertedValuesSettersQueryFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory
            => SqliteTestStoreFactory.Instance;
    }
}
