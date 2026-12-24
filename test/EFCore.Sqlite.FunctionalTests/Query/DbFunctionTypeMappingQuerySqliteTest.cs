// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class DbFunctionTypeMappingQuerySqliteTest
    : DbFunctionTypeMappingQueryTestBase<DbFunctionTypeMappingQuerySqliteTest.DbFunctionTypeMappingQuerySqliteFixture>
{
    public DbFunctionTypeMappingQuerySqliteTest(DbFunctionTypeMappingQuerySqliteFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        fixture.TestSqlLoggerFactory.Clear();
        fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Column_is_passed_as_stored()
    {
        await base.Column_is_passed_as_stored();

        AssertSql(
            """
SELECT UPPER("i"."Color")
FROM "Item" AS "i"
ORDER BY "i"."Id"
""");
    }

    public override async Task Parameter_has_the_type_mapping_of_the_function_parameter()
    {
        await base.Parameter_has_the_type_mapping_of_the_function_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 5)

SELECT "i"."Id"
FROM "Item" AS "i"
WHERE UPPER("i"."Color") = UPPER(@color) OR (UPPER("i"."Color") IS NULL AND UPPER(@color) IS NULL)
""");
    }

    public override async Task Constant_has_the_type_mapping_of_the_function_parameter()
    {
        await base.Constant_has_the_type_mapping_of_the_function_parameter();

        AssertSql(
            """
SELECT "i"."Id"
FROM "Item" AS "i"
WHERE UPPER("i"."Color") = UPPER('Green') OR (UPPER("i"."Color") IS NULL AND UPPER('Green') IS NULL)
""");
    }

    public override async Task Parameter_of_function_with_translation_has_the_type_mapping_of_the_function_parameter()
    {
        await base.Parameter_of_function_with_translation_has_the_type_mapping_of_the_function_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 5)

SELECT "i"."Id"
FROM "Item" AS "i"
WHERE UPPER("i"."Color") = UPPER(@color)
""");
    }

    public override async Task Parameter_of_another_type_than_the_type_mapping_has_the_default_type_mapping()
    {
        await base.Parameter_of_another_type_than_the_type_mapping_has_the_default_type_mapping();

        AssertSql(
            """
@number='2'

SELECT "i"."Id"
FROM "Item" AS "i"
WHERE UPPER(@number) = '2' AND "i"."Id" = @number
""");
    }

    public override async Task Parameter_is_converted_as_configured_for_the_function_parameter()
    {
        await base.Parameter_is_converted_as_configured_for_the_function_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 5)

SELECT "i"."Id"
FROM "Item" AS "i"
WHERE UPPER("i"."Color") = UPPER(@color) OR (UPPER("i"."Color") IS NULL AND UPPER(@color) IS NULL)
""");
    }

    public override async Task Nullable_parameter_is_converted_as_configured_for_the_function_parameter()
    {
        await base.Nullable_parameter_is_converted_as_configured_for_the_function_parameter();

        AssertSql(
            """
@color='Green' (Size = 5)

SELECT "i"."Id"
FROM "Item" AS "i"
WHERE UPPER("i"."Color") = UPPER(@color) OR (UPPER("i"."Color") IS NULL AND UPPER(@color) IS NULL)
""");
    }

    public override async Task Constant_is_converted_as_configured_for_the_function_parameter()
    {
        await base.Constant_is_converted_as_configured_for_the_function_parameter();

        AssertSql(
            """
SELECT "i"."Id"
FROM "Item" AS "i"
WHERE UPPER("i"."Color") = UPPER('Green') OR (UPPER("i"."Color") IS NULL AND UPPER('Green') IS NULL)
""");
    }

    public override async Task Parameter_of_function_with_translation_is_converted_as_configured_for_the_function_parameter()
    {
        await base.Parameter_of_function_with_translation_is_converted_as_configured_for_the_function_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 5)

SELECT "i"."Id"
FROM "Item" AS "i"
WHERE UPPER("i"."Color") = UPPER(@color)
""");
    }

    public override async Task Value_returned_by_function_with_translation_is_read_as_configured_for_the_function()
    {
        await base.Value_returned_by_function_with_translation_is_read_as_configured_for_the_function();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 5)

SELECT LTRIM("i"."Color")
FROM "Item" AS "i"
WHERE LTRIM("i"."Color") = @color
""");
    }

    public override async Task Parameter_of_unconfigured_function_has_the_default_type_mapping()
    {
        await base.Parameter_of_unconfigured_function_has_the_default_type_mapping();

        AssertSql(
            """
@color='1'

SELECT "i"."Id"
FROM "Item" AS "i"
WHERE "i"."Id" = ABS(@color) + 1
""");
    }

    public override async Task Returned_value_is_read_as_configured_for_the_function()
    {
        await base.Returned_value_is_read_as_configured_for_the_function();

        AssertSql(
            """
SELECT LTRIM("i"."Color")
FROM "Item" AS "i"
ORDER BY "i"."Id"
""");
    }

    public override async Task Returned_value_compared_with_parameter()
    {
        await base.Returned_value_compared_with_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 5)

SELECT "i"."Id"
FROM "Item" AS "i"
WHERE LTRIM("i"."Color") = @color
""");
    }

    public override async Task Returned_value_compared_with_column()
    {
        await base.Returned_value_compared_with_column();

        AssertSql(
            """
SELECT "i"."Id"
FROM "Item" AS "i"
WHERE LTRIM("i"."Color") = "i"."Color"
ORDER BY "i"."Id"
""");
    }

    public override async Task Value_of_type_that_can_only_be_mapped_with_the_converter_of_the_function()
    {
        await base.Value_of_type_that_can_only_be_mapped_with_the_converter_of_the_function();

        AssertSql(
            """
@code='ab' (Nullable = false) (Size = 2)

SELECT LTRIM("i"."Code")
FROM "Item" AS "i"
WHERE LTRIM("i"."Code") = LTRIM(@code) OR (LTRIM("i"."Code") IS NULL AND LTRIM(@code) IS NULL)
""");
    }

    public override async Task Value_with_converted_default_type_mapping_and_store_type_of_the_function()
    {
        await base.Value_with_converted_default_type_mapping_and_store_type_of_the_function();

        AssertSql(
            """
@label='x' (Nullable = false) (Size = 1)

SELECT LTRIM("i"."Label")
FROM "Item" AS "i"
WHERE LTRIM("i"."Label") = LTRIM(@label) OR (LTRIM("i"."Label") IS NULL AND LTRIM(@label) IS NULL)
""");
    }

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class DbFunctionTypeMappingQuerySqliteFixture : DbFunctionTypeMappingQueryFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory
            => SqliteTestStoreFactory.Instance;

        protected override string TextStoreType
            => "TEXT";
    }
}
