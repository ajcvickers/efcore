// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesFlagsQuerySqliteTest : ConvertedValuesFlagsQueryRelationalTestBase<ConvertedValuesFlagsQuerySqliteTest.ConvertedValuesFlagsQuerySqliteFixture>
{
    public ConvertedValuesFlagsQuerySqliteTest(ConvertedValuesFlagsQuerySqliteFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Where_HasFlag_constant()
    {
        await base.Where_HasFlag_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END) & 1 = 1
""");
    }

    public override async Task Where_not_HasFlag_constant()
    {
        await base.Where_not_HasFlag_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END) & 2 <> 2
""");
    }

    public override async Task Where_HasFlag_value_that_is_a_combination_with_a_name()
    {
        await base.Where_HasFlag_value_that_is_a_combination_with_a_name();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END) & 3 = 3
""");
    }

    public override async Task Where_HasFlag_value_that_is_a_combination_with_no_name()
    {
        await base.Where_HasFlag_value_that_is_a_combination_with_no_name();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END) & 5 = 5
""");
    }

    public override async Task Where_HasFlag_zero()
    {
        await base.Where_HasFlag_zero();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE CAST("f"."Access" AS INTEGER) & 0 = 0
""");
    }

    public override async Task Where_HasFlag_name_with_a_wildcard()
    {
        await base.Where_HasFlag_name_with_a_wildcard();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END) & 8 = 8
""");
    }

    public override async Task Where_HasFlag_parameter()
    {
        await base.Where_HasFlag_parameter();

        AssertSql(
            """
@flag='4'

SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END) & @flag = @flag
""");
    }

    public override async Task Where_HasFlag_column_stored_as_number()
    {
        await base.Where_HasFlag_column_stored_as_number();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END) & "f"."AccessAsNumber" = "f"."AccessAsNumber"
""");
    }

    public override async Task Where_parameter_HasFlag_column()
    {
        await base.Where_parameter_HasFlag_column();

        AssertSql(
            """
@value='3'

SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE @value & (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END) = CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END
""");
    }

    public override async Task Where_nullable_HasFlag_constant()
    {
        await base.Where_nullable_HasFlag_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE "f"."NullableAccess" IS NOT NULL AND (CAST("f"."NullableAccess" AS INTEGER) | CASE
    WHEN ', ' || "f"."NullableAccess" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."NullableAccess" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END) & 1 = 1
""");
    }

    public override async Task Where_nullable_bitwise_and_not_equal_to_constant()
    {
        await base.Where_nullable_bitwise_and_not_equal_to_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."NullableAccess" AS INTEGER) | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END) & 1 <> 1 OR "f"."NullableAccess" IS NULL OR CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END IS NULL OR CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END IS NULL OR CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END IS NULL OR CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END IS NULL OR CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END IS NULL OR CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END IS NULL
""");
    }

    public override async Task Where_byte_enum_HasFlag_constant()
    {
        await base.Where_byte_enum_HasFlag_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."ByteFlags" AS INTEGER) | CASE
    WHEN ', ' || "f"."ByteFlags" || ', ' LIKE '%, High, %' THEN 128
    ELSE 0
END) & 128 = 128
""");
    }

    public override async Task Where_long_enum_HasFlag_constant()
    {
        await base.Where_long_enum_HasFlag_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."LongFlags" AS INTEGER) | CASE
    WHEN ', ' || "f"."LongFlags" || ', ' LIKE '%, High, %' THEN 1099511627776
    ELSE 0
END) & 1099511627776 = 1099511627776
""");
    }

    public override async Task Where_enum_with_all_bits_set_HasFlag_constant()
    {
        await base.Where_enum_with_all_bits_set_HasFlag_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."SignedFlags" AS INTEGER) | CASE
    WHEN ', ' || "f"."SignedFlags" || ', ' LIKE '%, Second, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."SignedFlags" || ', ' LIKE '%, All, %' THEN -1
    ELSE 0
END) & 2 = 2
""");
    }

    public override async Task Where_fixed_length_HasFlag_constant()
    {
        await base.Where_fixed_length_HasFlag_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."FixedLengthAccess" AS INTEGER) | CASE
    WHEN ', ' || "f"."FixedLengthAccess" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END) & 4 = 4
""");
    }

    public override async Task Where_bitwise_and_not_equal_to_zero()
    {
        await base.Where_bitwise_and_not_equal_to_zero();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE (CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END) & 6 <> 0
""");
    }

    public override async Task Select_cast_to_int()
    {
        await base.Select_cast_to_int();

        AssertSql(
            """
SELECT CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END
FROM "FlagsEntity" AS "f"
ORDER BY "f"."Id"
""");
    }

    public override async Task Select_nullable_cast_to_int()
    {
        await base.Select_nullable_cast_to_int();

        AssertSql(
            """
SELECT "f"."Id", CAST("f"."NullableAccess" AS INTEGER) | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || COALESCE("f"."NullableAccess", '') || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END AS "Access"
FROM "FlagsEntity" AS "f"
""");
    }

    public override async Task Select_bitwise_or()
    {
        await base.Select_bitwise_or();

        AssertSql(
            """
SELECT CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END | 4
FROM "FlagsEntity" AS "f"
ORDER BY "f"."Id"
""");
    }

    public override async Task OrderBy_flags()
    {
        await base.OrderBy_flags();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
ORDER BY CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END
""");
    }

    public override async Task Where_greater_than_constant()
    {
        await base.Where_greater_than_constant();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE CAST("f"."Access" AS INTEGER) | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read, %' THEN 1
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Write, %' THEN 2
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadWrite, %' THEN 3
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Delete, %' THEN 4
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, Read\_All, %' ESCAPE '\' THEN 8
    ELSE 0
END | CASE
    WHEN ', ' || "f"."Access" || ', ' LIKE '%, ReadXAll, %' THEN 16
    ELSE 0
END > 3
""");
    }

    public override async Task Where_equal_to_constant_compares_provider_values()
    {
        await base.Where_equal_to_constant_compares_provider_values();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
WHERE "f"."Access" = 'Read, Delete'
""");
    }

    public override async Task OrderBy_ulong_enum_orders_provider_values()
    {
        await base.OrderBy_ulong_enum_orders_provider_values();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
ORDER BY "f"."ULongFlags"
""");
    }

    public override async Task OrderBy_enum_with_names_that_differ_by_case_orders_provider_values()
    {
        await base.OrderBy_enum_with_names_that_differ_by_case_orders_provider_values();

        AssertSql(
            """
SELECT "f"."Id"
FROM "FlagsEntity" AS "f"
ORDER BY "f"."CaseFlags"
""");
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class ConvertedValuesFlagsQuerySqliteFixture : ConvertedValuesFlagsQueryFixtureBase, ITestSqlLoggerFactory
    {
        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override ITestStoreFactory TestStoreFactory
            => SqliteTestStoreFactory.Instance;
    }
}
