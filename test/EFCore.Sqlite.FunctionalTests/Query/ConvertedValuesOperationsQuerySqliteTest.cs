// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesOperationsQuerySqliteTest : ConvertedValuesOperationsQueryRelationalTestBase<ConvertedValuesOperationsQuerySqliteTest.ConvertedValuesOperationsQuerySqliteFixture>
{
    public ConvertedValuesOperationsQuerySqliteTest(ConvertedValuesOperationsQuerySqliteFixture fixture, ITestOutputHelper testOutputHelper)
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
SELECT CASE "o"."EnumAsString"
    WHEN 'Zulu' THEN 0
    WHEN 'Alpha' THEN 1
    WHEN 'Mike' THEN 2
    WHEN 'Bravo' THEN 10
    ELSE CAST("o"."EnumAsString" AS INTEGER)
END
FROM "OperationsEntity" AS "o"
ORDER BY "o"."Id"
""");
    }

    public override async Task Where_enum_as_string_cast_to_long_plus_constant()
    {
        await base.Where_enum_as_string_cast_to_long_plus_constant();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE CASE "o"."EnumAsString"
    WHEN 'Zulu' THEN 0
    WHEN 'Alpha' THEN 1
    WHEN 'Mike' THEN 2
    WHEN 'Bravo' THEN 10
    ELSE CAST("o"."EnumAsString" AS INTEGER)
END + 1 > 2
""");
    }

    public override async Task Where_enum_as_string_ToString_is_the_provider_value()
    {
        await base.Where_enum_as_string_ToString_is_the_provider_value();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."EnumAsString" LIKE 'A%'
""");
    }

    public override async Task Where_enum_as_string_cast_to_object_is_the_provider_value()
    {
        await base.Where_enum_as_string_cast_to_object_is_the_provider_value();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."EnumAsString" LIKE 'M%'
""");
    }

    public override async Task Where_int_as_string_plus_constant()
    {
        await base.Where_int_as_string_plus_constant();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE CAST("o"."IntAsString" AS INTEGER) + 1 > 10
""");
    }

    public override async Task Select_int_as_string_times_column()
    {
        await base.Select_int_as_string_times_column();

        AssertSql(
            """
SELECT CAST("o"."IntAsString" AS INTEGER) * "o"."Id"
FROM "OperationsEntity" AS "o"
ORDER BY "o"."Id"
""");
    }

    public override async Task Where_negated_int_as_string()
    {
        await base.Where_negated_int_as_string();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE -CAST("o"."IntAsString" AS INTEGER) > 0
""");
    }

    public override async Task Where_Math_Abs_of_int_as_string()
    {
        await base.Where_Math_Abs_of_int_as_string();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE abs(CAST("o"."IntAsString" AS INTEGER)) = 5
""");
    }

    public override async Task Sum_int_as_string()
    {
        await base.Sum_int_as_string();

        AssertSql(
            """
SELECT COALESCE(SUM(CAST("o"."IntAsString" AS INTEGER)), 0)
FROM "OperationsEntity" AS "o"
""");
    }

    public override async Task Sum_decimal_as_string_with_selector()
    {
        await base.Sum_decimal_as_string_with_selector();

        AssertSql(
            """
SELECT COALESCE(ef_sum("o"."DecimalAsString" COLLATE "EF_DECIMAL"), '0.0')
FROM "OperationsEntity" AS "o"
""");
    }

    public override async Task Average_int_as_string()
    {
        await base.Average_int_as_string();

        AssertSql(
            """
SELECT AVG(CAST(CAST("o"."IntAsString" AS INTEGER) AS REAL))
FROM "OperationsEntity" AS "o"
""");
    }

    public override async Task GroupBy_Sum_int_as_string()
    {
        await base.GroupBy_Sum_int_as_string();

        AssertSql(
            """
SELECT "o"."Group" AS "Key", COALESCE(SUM(CAST("o"."IntAsString" AS INTEGER)), 0) AS "Sum"
FROM "OperationsEntity" AS "o"
GROUP BY "o"."Group"
""");
    }

    public override async Task Where_DateTime_as_ticks_Year()
    {
        await base.Where_DateTime_as_ticks_Year();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE CAST(strftime('%Y', rtrim(rtrim(strftime('%Y-%m-%d %H:%M:%S', "o"."DateTimeAsTicks" / 10000000 - 62135596800, 'unixepoch') || '.' || printf('%07d', "o"."DateTimeAsTicks" % 10000000), '0'), '.')) AS INTEGER) > 2021
""");
    }

    public override async Task Select_DateTime_as_ticks_Month_and_Second()
    {
        await base.Select_DateTime_as_ticks_Month_and_Second();

        AssertSql(
            """
SELECT "o"."Id", CAST(strftime('%m', rtrim(rtrim(strftime('%Y-%m-%d %H:%M:%S', "o"."DateTimeAsTicks" / 10000000 - 62135596800, 'unixepoch') || '.' || printf('%07d', "o"."DateTimeAsTicks" % 10000000), '0'), '.')) AS INTEGER) AS "Month", CAST(strftime('%S', rtrim(rtrim(strftime('%Y-%m-%d %H:%M:%S', "o"."DateTimeAsTicks" / 10000000 - 62135596800, 'unixepoch') || '.' || printf('%07d', "o"."DateTimeAsTicks" % 10000000), '0'), '.')) AS INTEGER) AS "Second"
FROM "OperationsEntity" AS "o"
""");
    }

    public override async Task Where_DateTime_as_ticks_AddDays_greater_than_parameter()
    {
        await base.Where_DateTime_as_ticks_AddDays_greater_than_parameter();

        AssertSql(
            """
@value='2022-03-05T00:00:00.0000000' (DbType = DateTime)

SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE rtrim(rtrim(strftime('%Y-%m-%d %H:%M:%f', rtrim(rtrim(strftime('%Y-%m-%d %H:%M:%S', "o"."DateTimeAsTicks" / 10000000 - 62135596800, 'unixepoch') || '.' || printf('%07d', "o"."DateTimeAsTicks" % 10000000), '0'), '.'), CAST(1.0 AS TEXT) || ' days'), '0'), '.') > @value
""");
    }

    public override async Task Where_DateTime_as_ticks_Ticks_is_the_provider_value()
    {
        await base.Where_DateTime_as_ticks_Ticks_is_the_provider_value();

        AssertSql(
            """
@value='637765920000000000'

SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."DateTimeAsTicks" > @value
""");
    }

    public override async Task Where_DateTime_as_string_Year()
    {
        await base.Where_DateTime_as_string_Year();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE CAST(strftime('%Y', "o"."DateTimeAsString") AS INTEGER) > 2021
""");
    }

    public override async Task Sum_TimeSpan_as_ticks_Ticks()
    {
        await base.Sum_TimeSpan_as_ticks_Ticks();

        AssertSql(
            """
SELECT COALESCE(SUM("o"."TimeSpanAsTicks"), 0)
FROM "OperationsEntity" AS "o"
""");
    }

    public override async Task Where_TimeSpan_as_ticks_Ticks_greater_than_constant()
    {
        await base.Where_TimeSpan_as_ticks_Ticks_greater_than_constant();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."TimeSpanAsTicks" > 864000000000
""");
    }

    public override async Task Where_TimeOnly_as_ticks_Hour()
    {
        await base.Where_TimeOnly_as_ticks_Hour();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE CAST(strftime('%H', strftime('%H:%M:%S', "o"."TimeOnlyAsTicks" / 10000000, 'unixepoch') || CASE
    WHEN "o"."TimeOnlyAsTicks" % 10000000 = 0 THEN ''
    ELSE '.' || printf('%07d', "o"."TimeOnlyAsTicks" % 10000000)
END) AS INTEGER) > 5
""");
    }

    public override async Task Where_TimeOnly_as_ticks_is_between_parameters()
    {
        await base.Where_TimeOnly_as_ticks_is_between_parameters();

        AssertSql(
            """
@start='180000000000'
@end='324000000000'

SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE (@start <= @end AND "o"."TimeOnlyAsTicks" >= @start AND "o"."TimeOnlyAsTicks" < @end) OR (@start > @end AND ("o"."TimeOnlyAsTicks" >= @start OR "o"."TimeOnlyAsTicks" < @end))
""");
    }

    public override async Task Where_wrapper_member_is_the_provider_value()
    {
        await base.Where_wrapper_member_is_the_provider_value();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."Wrapped" > 300
""");
    }

    public override async Task OrderBy_wrapper_member()
    {
        await base.OrderBy_wrapper_member();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
ORDER BY "o"."Wrapped" DESC
""");
    }

    public override async Task Select_wrapper_member_plus_constant()
    {
        await base.Select_wrapper_member_plus_constant();

        AssertSql(
            """
SELECT "o"."Wrapped" + 1
FROM "OperationsEntity" AS "o"
ORDER BY "o"."Id"
""");
    }

    public override async Task Where_nullable_wrapper_member()
    {
        await base.Where_nullable_wrapper_member();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."NullableWrapped" > 300
""");
    }

    public override async Task Where_wrapper_method_is_the_provider_value()
    {
        await base.Where_wrapper_method_is_the_provider_value();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."WrappedText" LIKE 'N3%'
""");
    }

    public override async Task Sum_price_stored_as_cents()
    {
        await base.Sum_price_stored_as_cents();

        AssertSql(
            """
SELECT COALESCE(ef_sum(ef_divide(CAST("o"."PriceAsCents" AS TEXT), '100.0')), '0.0')
FROM "OperationsEntity" AS "o"
""");
    }

    public override async Task Where_price_stored_as_cents_times_two_greater_than_constant()
    {
        await base.Where_price_stored_as_cents_times_two_greater_than_constant();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE ef_compare(ef_multiply(ef_divide(CAST("o"."PriceAsCents" AS TEXT), '100.0'), '2.0'), '5.0') > 0
""");
    }

    public override async Task Where_price_stored_as_cents_greater_than_parameter_compares_provider_values()
    {
        await base.Where_price_stored_as_cents_greater_than_parameter_compares_provider_values();

        AssertSql(
            """
@value='250'

SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."PriceAsCents" > @value
""");
    }

    public override async Task Where_price_stored_as_cents_greater_than_computed_value()
    {
        await base.Where_price_stored_as_cents_greater_than_computed_value();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."PriceAsCents" > CAST(ef_multiply(ef_multiply(CAST("o"."Id" * "o"."Id" AS TEXT), '0.5'), '100.0') AS INTEGER)
""");
    }

    public override async Task Where_price_stored_as_cents_equal_to_nullable_unconverted_column()
    {
        await base.Where_price_stored_as_cents_equal_to_nullable_unconverted_column();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."PriceAsCents" = CAST(ef_multiply("o"."UnconvertedNullableDecimal", '100.0') AS INTEGER)
""");
    }

    public override async Task Where_coalesce_of_price_stored_as_cents_and_computed_price()
    {
        await base.Where_coalesce_of_price_stored_as_cents_and_computed_price();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE COALESCE("o"."NullablePriceAsCents", CAST(ef_multiply(ef_add(ef_divide(CAST("o"."PriceAsCents" AS TEXT), '100.0'), ef_divide(CAST("o"."PriceAsCents" AS TEXT), '100.0')), '100.0') AS INTEGER)) > 500
""");
    }

    public override async Task Where_conditional_of_price_stored_as_cents_and_computed_price()
    {
        await base.Where_conditional_of_price_stored_as_cents_and_computed_price();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE CASE
    WHEN "o"."Id" > 3 THEN "o"."PriceAsCents"
    ELSE CAST(ef_multiply(ef_multiply(ef_divide(CAST("o"."PriceAsCents" AS TEXT), '100.0'), '2.0'), '100.0') AS INTEGER)
END > 600
""");
    }

    public override async Task ExecuteUpdate_sets_price_stored_as_cents_to_computed_price()
    {
        await base.ExecuteUpdate_sets_price_stored_as_cents_to_computed_price();

        AssertSql(
            """
UPDATE "OperationsEntity" AS "o"
SET "PriceAsCents" = CAST(ef_multiply(ef_add(ef_divide(CAST("o"."PriceAsCents" AS TEXT), '100.0'), ef_divide(CAST("o"."PriceAsCents" AS TEXT), '100.0')), '100.0') AS INTEGER)
WHERE "o"."Id" = 1
""",
            //
            """
SELECT "o"."PriceAsCents"
FROM "OperationsEntity" AS "o"
WHERE "o"."Id" = 1
LIMIT 2
""");
    }

    public override async Task Where_code_stored_in_lower_case_StartsWith()
    {
        await base.Where_code_stored_in_lower_case_StartsWith();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE upper("o"."CodeAsLowerCase") LIKE 'N2%' OR instr(upper("o"."CodeAsLowerCase"), 'N3') > 0
""");
    }

    public override async Task Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values()
    {
        await base.Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."CodeAsLowerCase" = 'n300'
""");
    }

    public override async Task Select_wrapper_member()
    {
        await base.Select_wrapper_member();

        AssertSql(
            """
SELECT "o"."Wrapped"
FROM "OperationsEntity" AS "o"
ORDER BY "o"."Id"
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

SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."Wrapped" IN (@values1, @values2, @values3)
""");
    }

    public override async Task Where_wrapper_member_equal_to_member_of_parameter()
    {
        await base.Where_wrapper_member_equal_to_member_of_parameter();

        AssertSql(
            """
@value_Value='300'

SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."Wrapped" = @value_Value
""");
    }

    public override async Task Where_wrapper_member_equal_to_member_of_other_wrapper()
    {
        await base.Where_wrapper_member_equal_to_member_of_other_wrapper();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."Wrapped" = "o"."NullableWrapped"
""");
    }

    public override async Task Max_wrapper_member()
    {
        await base.Max_wrapper_member();

        AssertSql(
            """
SELECT MAX("o"."Wrapped")
FROM "OperationsEntity" AS "o"
""");
    }

    public override async Task GroupBy_static_method_Max_wrapper_member()
    {
        await base.GroupBy_static_method_Max_wrapper_member();

        AssertSql(
            """
SELECT "o0"."Key", MAX("o0"."Wrapped") AS "Max"
FROM (
    SELECT "o"."Wrapped", "o"."WrappedByMethod" AS "Key"
    FROM "OperationsEntity" AS "o"
) AS "o0"
GROUP BY "o0"."Key"
""");
    }

    public override async Task Join_on_wrapper_member()
    {
        await base.Join_on_wrapper_member();

        AssertSql(
            """
SELECT "o"."Id", "o0"."Id" AS "Other"
FROM "OperationsEntity" AS "o"
INNER JOIN "OperationsEntity" AS "o0" ON "o"."Wrapped" = "o0"."Id" * 200
""");
    }

    public override async Task Where_static_method_is_the_provider_value()
    {
        await base.Where_static_method_is_the_provider_value();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."WrappedByMethod" > 10
""");
    }

    public override async Task Where_method_of_wrapper_method_result()
    {
        await base.Where_method_of_wrapper_method_result();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE substr("o"."WrappedText", 1 + 1) = '300'
""");
    }

    public override async Task Where_nullable_wrapper_method_is_null()
    {
        await base.Where_nullable_wrapper_method_is_null();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."NullableWrappedText" IS NULL
""");
    }

    public override async Task Where_wrapper_member_in_complex_type_as_json()
    {
        await base.Where_wrapper_member_in_complex_type_as_json();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."Details" ->> 'Wrapped' > 300
""");
    }

    public override async Task Where_wrapper_member_in_primitive_collection()
    {
        await base.Where_wrapper_member_in_primitive_collection();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE EXISTS (
    SELECT 1
    FROM json_each("o"."WrappedList") AS "w"
    WHERE "w"."value" > 300)
""");
    }

    public override async Task Where_ToString_of_enum_that_is_its_own_text_conversion()
    {
        await base.Where_ToString_of_enum_that_is_its_own_text_conversion();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."EnumAsItsText" = 'Mike'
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
UPDATE "OperationsEntity" AS "o"
SET "Group" = "o"."Wrapped"
WHERE "o"."Id" = 3
""",
            //
            """
SELECT "o"."Group"
FROM "OperationsEntity" AS "o"
WHERE "o"."Id" = 3
LIMIT 2
""");
    }

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class ConvertedValuesOperationsQuerySqliteFixture : ConvertedValuesOperationsQueryFixtureBase, ITestSqlLoggerFactory
    {
        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override ITestStoreFactory TestStoreFactory
            => SqliteTestStoreFactory.Instance;
    }
}
