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

    public override async Task Where_sum_of_TimeSpans_as_ticks_adds_provider_values()
    {
        await base.Where_sum_of_TimeSpans_as_ticks_adds_provider_values();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."TimeSpanAsTicks" + "o"."TimeSpanAsTicks" > 1080000000000
""");
    }

    public override async Task Where_TimeSpan_as_string_less_than_parameter()
    {
        await base.Where_TimeSpan_as_string_less_than_parameter();

        AssertSql(
            """
@value='23:00:00'

SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE ef_ticks("o"."TimeSpanAsString") < ef_ticks(@value)
""");
    }

    public override async Task Where_TimeSpan_as_string_greater_than_or_equal_to_constant()
    {
        await base.Where_TimeSpan_as_string_greater_than_or_equal_to_constant();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE ef_ticks("o"."TimeSpanAsString") >= 864000000000
""");
    }

    public override async Task OrderBy_TimeSpan_as_string()
    {
        await base.OrderBy_TimeSpan_as_string();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
ORDER BY ef_ticks("o"."TimeSpanAsString")
""");
    }

    public override async Task Max_TimeSpan_as_string()
    {
        await base.Max_TimeSpan_as_string();

        AssertSql(
            """
SELECT ef_timespan(max(ef_ticks("o"."TimeSpanAsString")))
FROM "OperationsEntity" AS "o"
""");
    }

    public override async Task Where_TimeSpan_as_string_equal_to_parameter_compares_provider_values()
    {
        await base.Where_TimeSpan_as_string_equal_to_parameter_compares_provider_values();

        AssertSql(
            """
@value='1.00:00:00' (Nullable = false) (Size = 10)

SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE "o"."TimeSpanAsString" = @value
""");
    }

    public override async Task Where_conditional_of_bools_as_string()
    {
        await base.Where_conditional_of_bools_as_string();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE CASE
    WHEN "o"."Id" > 3 THEN "o"."BoolAsString"
    ELSE "o"."OtherBoolAsString"
END = 'Yes'
""");
    }

    public override async Task Where_subquery_for_bool_as_string()
    {
        await base.Where_subquery_for_bool_as_string();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE (
    SELECT "o0"."BoolAsString"
    FROM "OperationsEntity" AS "o0"
    WHERE "o0"."Id" = "o"."Id"
    LIMIT 1) = 'Yes'
""");
    }

    public override async Task Where_coalesce_of_bools_as_string()
    {
        await base.Where_coalesce_of_bools_as_string();

        AssertSql(
            """
SELECT "o"."Id"
FROM "OperationsEntity" AS "o"
WHERE COALESCE("o"."NullableBoolAsString", "o"."OtherBoolAsString") = 'Yes'
""");
    }

    public override async Task ExecuteUpdate_sets_enum_stored_as_number_to_enum_as_string()
    {
        await base.ExecuteUpdate_sets_enum_stored_as_number_to_enum_as_string();

        AssertSql(
            """
UPDATE "OperationsEntity" AS "o"
SET "EnumAsNumber" = CASE "o"."EnumAsString"
    WHEN 'Zulu' THEN 0
    WHEN 'Alpha' THEN 1
    WHEN 'Mike' THEN 2
    WHEN 'Bravo' THEN 10
    ELSE CAST("o"."EnumAsString" AS INTEGER)
END
WHERE "o"."Id" = 2
""",
            //
            """
SELECT "o"."EnumAsNumber"
FROM "OperationsEntity" AS "o"
WHERE "o"."Id" = 2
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
