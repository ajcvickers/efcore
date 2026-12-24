// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesOwnConversionQuerySqlServerTest : ConvertedValuesOwnConversionQueryRelationalTestBase<ConvertedValuesOwnConversionQuerySqlServerTest.ConvertedValuesOwnConversionQuerySqlServerFixture>
{
    public ConvertedValuesOwnConversionQuerySqlServerTest(ConvertedValuesOwnConversionQuerySqlServerFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Where_DateTime_as_ticks_Ticks_is_the_provider_value()
    {
        await base.Where_DateTime_as_ticks_Ticks_is_the_provider_value();

        AssertSql(
            """
@value='637765920000000000'

SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[DateTimeAsTicks] > @value
""");
    }

    public override async Task Where_TimeSpan_as_ticks_Ticks_greater_than_constant()
    {
        await base.Where_TimeSpan_as_ticks_Ticks_greater_than_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[TimeSpanAsTicks] > CAST(864000000000 AS bigint)
""");
    }

    public override async Task Where_wrapper_member_is_the_provider_value()
    {
        await base.Where_wrapper_member_is_the_provider_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Wrapped] > 300
""");
    }

    public override async Task OrderBy_wrapper_member()
    {
        await base.OrderBy_wrapper_member();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
ORDER BY [o].[Wrapped] DESC
""");
    }

    public override async Task Select_wrapper_member_plus_constant()
    {
        await base.Select_wrapper_member_plus_constant();

        AssertSql(
            """
SELECT [o].[Wrapped] + 1
FROM [OwnConversionEntity] AS [o]
ORDER BY [o].[Id]
""");
    }

    public override async Task Where_nullable_wrapper_member()
    {
        await base.Where_nullable_wrapper_member();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[NullableWrapped] > 300
""");
    }

    public override async Task Where_wrapper_method_is_the_provider_value()
    {
        await base.Where_wrapper_method_is_the_provider_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[WrappedText] LIKE N'N3%'
""");
    }

    public override async Task Select_wrapper_member()
    {
        await base.Select_wrapper_member();

        AssertSql(
            """
SELECT [o].[Wrapped]
FROM [OwnConversionEntity] AS [o]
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
FROM [OwnConversionEntity] AS [o]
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
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Wrapped] = @value_Value
""");
    }

    public override async Task Where_wrapper_member_equal_to_member_of_other_wrapper()
    {
        await base.Where_wrapper_member_equal_to_member_of_other_wrapper();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Wrapped] = [o].[NullableWrapped]
""");
    }

    public override async Task Max_wrapper_member()
    {
        await base.Max_wrapper_member();

        AssertSql(
            """
SELECT MAX([o].[Wrapped])
FROM [OwnConversionEntity] AS [o]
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
    FROM [OwnConversionEntity] AS [o]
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
FROM [OwnConversionEntity] AS [o]
INNER JOIN [OwnConversionEntity] AS [o0] ON [o].[Wrapped] = [o0].[Id] * 200
""");
    }

    public override async Task Where_static_method_is_the_provider_value()
    {
        await base.Where_static_method_is_the_provider_value();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[WrappedByMethod] > 10
""");
    }

    public override async Task Where_method_of_wrapper_method_result()
    {
        await base.Where_method_of_wrapper_method_result();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE SUBSTRING([o].[WrappedText], 1 + 1, LEN([o].[WrappedText])) = N'300'
""");
    }

    public override async Task Where_nullable_wrapper_method_is_null()
    {
        await base.Where_nullable_wrapper_method_is_null();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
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
FROM [OwnConversionEntity] AS [o]
WHERE JSON_VALUE([o].[Details], '$.Wrapped' RETURNING int) > 300
""");
        }
        else
        {
            AssertSql(
                """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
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
FROM [OwnConversionEntity] AS [o]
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
FROM [OwnConversionEntity] AS [o]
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
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Id] = 3
""",
            //
            """
SELECT TOP(2) [o].[Group]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Id] = 3
""");
    }

    public override async Task Issue_27103_Sum_of_Ticks_of_TimeSpan_as_long()
    {
        await base.Issue_27103_Sum_of_Ticks_of_TimeSpan_as_long();

        AssertSql(
            """
SELECT ISNULL(SUM([o].[Duration]), CAST(0 AS bigint))
FROM [OwnConversionEntity] AS [o]
""");
    }

    public override async Task Issue_21279_value_object_member_Contains()
    {
        await base.Issue_21279_value_object_member_Contains();

        AssertSql(
            """
@search_contains='%30%' (Size = 4000)

SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Title] LIKE @search_contains ESCAPE N'\'
""");
    }

    public override async Task Issue_24232_Like_on_value_object_member()
    {
        await base.Issue_24232_Like_on_value_object_member();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Title] LIKE N'T3%'
""");
    }

    public override async Task Issue_30197_value_object_member_equal_to_parameter_of_underlying_type()
    {
        await base.Issue_30197_value_object_member_equal_to_parameter_of_underlying_type();

        AssertSql(
            """
@title='T200' (Size = 4000)

SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Title] = @title
""");
    }

    public override async Task Issue_31172_struct_member_equal_to_constant()
    {
        await base.Issue_31172_struct_member_equal_to_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Sku] = N'N300'
""");
    }

    public override async Task Issue_31445_struct_member_StartsWith()
    {
        await base.Issue_31445_struct_member_StartsWith();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Sku] LIKE N'N3%'
""");
    }

    public override async Task Issue_31994_value_object_member_Contains_member_of_parameter()
    {
        await base.Issue_31994_value_object_member_Contains_member_of_parameter();

        AssertSql(
            """
@search_Value_contains='%20%' (Size = 4000)

SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Title] LIKE @search_Value_contains ESCAPE N'\'
""");
    }

    public override async Task Issue_33827_ToString_of_struct_as_string_Contains()
    {
        await base.Issue_33827_ToString_of_struct_as_string_Contains();

        AssertSql(
            """
@search_contains='%r3@%' (Size = 4000)

SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Email] LIKE @search_contains ESCAPE N'\'
""");
    }

    public override async Task Issue_37202_ToString_of_Version_as_string_Contains()
    {
        await base.Issue_37202_ToString_of_Version_as_string_Contains();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Version] LIKE N'%1.0%'
""");
    }

    public override async Task Where_composed_converter_member_equal_to_constant()
    {
        await base.Where_composed_converter_member_equal_to_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Composed] = 2
""");
    }

    public override async Task Where_composed_converter_member_greater_than_constant()
    {
        await base.Where_composed_converter_member_greater_than_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Composed] > 1
""");
    }

    public override async Task Where_composed_converter_member_equal_to_parameter()
    {
        await base.Where_composed_converter_member_equal_to_parameter();

        AssertSql(
            """
@kind='1'

SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Composed] = @kind
""");
    }

    public override async Task Select_composed_converter_member()
    {
        await base.Select_composed_converter_member();

        AssertSql(
            """
SELECT [o].[Id], [o].[Composed] AS [Kind]
FROM [OwnConversionEntity] AS [o]
""");
    }

    public override async Task OrderBy_composed_converter_member()
    {
        await base.OrderBy_composed_converter_member();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
ORDER BY [o].[Composed], [o].[Id]
""");
    }

    public override async Task Like_on_value_object_with_implicit_operator()
    {
        await base.Like_on_value_object_with_implicit_operator();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Title] LIKE N'T3%'
""");
    }

    public override async Task Value_object_with_implicit_operator_equal_to_parameter_of_underlying_type()
    {
        await base.Value_object_with_implicit_operator_equal_to_parameter_of_underlying_type();

        AssertSql(
            """
@title='T200' (Size = 4000)

SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Title] = @title
""");
    }

    public override async Task Struct_with_explicit_operator_StartsWith()
    {
        await base.Struct_with_explicit_operator_StartsWith();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[Sku] LIKE N'N3%'
""");
    }

    public override async Task Where_composed_nullable_converter_member_equal_to_constant()
    {
        await base.Where_composed_nullable_converter_member_equal_to_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[ComposedNullable] = 1
""");
    }

    public override async Task Where_composed_nullable_converter_member_greater_than_constant()
    {
        await base.Where_composed_nullable_converter_member_greater_than_constant();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[ComposedNullable] > 1
""");
    }

    public override async Task Where_enum_as_text_ToString_StartsWith()
    {
        await base.Where_enum_as_text_ToString_StartsWith();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[EnumAsText] LIKE N'A%'
""");
    }

    public override async Task Where_member_of_computed_value_of_converted_column_is_not_the_conversion()
    {
        await base.Where_member_of_computed_value_of_converted_column_is_not_the_conversion();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE LTRIM(RTRIM(SUBSTRING([o].[Trimmed], 1 + 1, LEN([o].[Trimmed])))) = N'bc'
""");
    }

    public override async Task Select_member_of_computed_value_of_converted_column_is_not_the_conversion()
    {
        await base.Select_member_of_computed_value_of_converted_column_is_not_the_conversion();

        AssertSql(
            """
SELECT LTRIM(RTRIM(SUBSTRING([o].[Trimmed], 1 + 1, LEN([o].[Trimmed]))))
FROM [OwnConversionEntity] AS [o]
""");
    }

    public override async Task Select_conversion_that_keeps_the_type_reads_the_value_as_the_converter_does()
    {
        await base.Select_conversion_that_keeps_the_type_reads_the_value_as_the_converter_does();

        AssertSql(
            """
SELECT [o].[Utc]
FROM [OwnConversionEntity] AS [o]
""");
    }

    public override async Task Where_conversion_that_keeps_the_type_is_translated()
    {
        await base.Where_conversion_that_keeps_the_type_is_translated();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE LTRIM(RTRIM([o].[Trimmed])) = N'a bc'
""");
    }

    public override async Task Where_wrapper_member_of_converter_that_ignores_the_context()
    {
        await base.Where_wrapper_member_of_converter_that_ignores_the_context();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[WrappedIgnoringContext] > 300
""");
    }

    public override async Task Where_wrapper_member_of_converter_that_uses_the_context()
    {
        await base.Where_wrapper_member_of_converter_that_uses_the_context();

        AssertSql();
    }

    public override async Task Where_composed_converter_member_greater_than_constant_when_stored_as_text()
    {
        await base.Where_composed_converter_member_greater_than_constant_when_stored_as_text();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
WHERE [o].[ComposedText] IN (N'Mike', N'Bravo')
""");
    }

    public override async Task OrderBy_composed_converter_member_when_stored_as_text()
    {
        await base.OrderBy_composed_converter_member_when_stored_as_text();

        AssertSql(
            """
SELECT [o].[Id]
FROM [OwnConversionEntity] AS [o]
ORDER BY CASE [o].[ComposedText]
    WHEN N'Zulu' THEN 0
    WHEN N'Alpha' THEN 1
    WHEN N'Mike' THEN 2
    WHEN N'Bravo' THEN 10
    ELSE TRY_CONVERT(int, [o].[ComposedText])
END, [o].[Id]
""");
    }

    public override async Task Where_member_of_composed_converter_that_converts_nulls()
    {
        await base.Where_member_of_composed_converter_that_converts_nulls();

        AssertSql();
    }

    public override async Task Where_member_of_conditional_of_wrappers_with_different_conversions()
    {
        await base.Where_member_of_conditional_of_wrappers_with_different_conversions();

        AssertSql();
    }

    public override async Task Select_composed_converter_member_twice()
    {
        await base.Select_composed_converter_member_twice();

        AssertSql(
            """
SELECT [o].[Id], [o].[Composed] AS [First], [o].[Composed] AS [Second]
FROM [OwnConversionEntity] AS [o]
""");
    }

    public override async Task GroupBy_composed_converter_member()
    {
        await base.GroupBy_composed_converter_member();

        AssertSql(
            """
SELECT [o0].[Key], COUNT(*) AS [Count]
FROM (
    SELECT [o].[Composed] AS [Key]
    FROM [OwnConversionEntity] AS [o]
) AS [o0]
GROUP BY [o0].[Key]
""");
    }

    public override async Task Distinct_composed_converter_member()
    {
        await base.Distinct_composed_converter_member();

        AssertSql(
            """
SELECT DISTINCT [o].[Composed]
FROM [OwnConversionEntity] AS [o]
""");
    }

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class ConvertedValuesOwnConversionQuerySqlServerFixture : ConvertedValuesOwnConversionQueryFixtureBase, ITestSqlLoggerFactory
    {
        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override ITestStoreFactory TestStoreFactory
            => SqlServerTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => SqlServerTestEnvironment.SetCompatibilityLevelFromEnvironment(base.AddOptions(builder));
    }
}
