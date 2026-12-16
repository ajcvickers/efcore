// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.Data.SqlClient;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesIssuesQuerySqlServerTest : ConvertedValuesIssuesQueryRelationalTestBase<ConvertedValuesIssuesQuerySqlServerTest.ConvertedValuesIssuesQuerySqlServerFixture>
{
    public ConvertedValuesIssuesQuerySqlServerTest(ConvertedValuesIssuesQuerySqlServerFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    public override async Task Issue_15211_enum_as_string_ToString_StartsWith_parameter()
    {
        await base.Issue_15211_enum_as_string_ToString_StartsWith_parameter();

        AssertSql(
            """
@search_startswith='A%' (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Status] LIKE @search_startswith ESCAPE N'\'
""");
    }

    public override async Task Issue_20094_flags_enum_as_string_HasFlag()
    {
        // SQL Server has no bitwise AND of text.
        await Assert.ThrowsAsync<SqlException>(() => base.Issue_20094_flags_enum_as_string_HasFlag());

        AssertSql();
    }

    public override async Task Issue_21956_enum_as_string_cast_to_another_enum_in_projection()
    {
        await base.Issue_21956_enum_as_string_cast_to_another_enum_in_projection();

        AssertSql(
            """
SELECT [i].[Id], CASE [i].[Status]
    WHEN N'Zulu' THEN 0
    WHEN N'Alpha' THEN 1
    WHEN N'Mike' THEN 2
    ELSE TRY_CONVERT(int, [i].[Status])
END AS [Status]
FROM [IssuesEntity] AS [i]
""");
    }

    public override async Task Issue_27703_enum_as_string_cast_to_int_in_projection()
    {
        await base.Issue_27703_enum_as_string_cast_to_int_in_projection();

        AssertSql(
            """
SELECT CASE [i].[Status]
    WHEN N'Zulu' THEN 0
    WHEN N'Alpha' THEN 1
    WHEN N'Mike' THEN 2
    ELSE TRY_CONVERT(int, [i].[Status])
END
FROM [IssuesEntity] AS [i]
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_27103_Sum_of_Ticks_of_TimeSpan_as_long()
    {
        await base.Issue_27103_Sum_of_Ticks_of_TimeSpan_as_long();

        AssertSql(
            """
SELECT ISNULL(SUM([i].[Duration]), CAST(0 AS bigint))
FROM [IssuesEntity] AS [i]
""");
    }

    public override async Task Issue_28461_Math_Abs_of_nullable_decimal_as_double()
    {
        await base.Issue_28461_Math_Abs_of_nullable_decimal_as_double();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE ABS(COALESCE([i].[TotalNet], 0.0E0)) > ABS(COALESCE([i].[TotalGross], 0.0E0))
""");
    }

    public override async Task Issue_28461_Math_Abs_of_nullable_decimal_as_double_cast_to_double()
    {
        await base.Issue_28461_Math_Abs_of_nullable_decimal_as_double_cast_to_double();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE ABS(COALESCE([i].[TotalNet], 0.0E0)) > ABS(COALESCE([i].[TotalGross], 0.0E0))
""");
    }

    public override async Task Issue_11156_custom_type_as_DateTime_greater_than_parameter()
    {
        await base.Issue_11156_custom_type_as_DateTime_greater_than_parameter();

        AssertSql(
            """
@instant='2021-01-01T00:00:00.0000000Z'

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[SomeInstant] > @instant
""");
    }

    public override async Task Issue_11347_string_as_other_string_StartsWith_undeclared()
    {
        await base.Issue_11347_string_as_other_string_StartsWith_undeclared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[PrefixedUndeclared] LIKE N'x:x%'
""");
    }

    public override async Task Issue_11347_string_as_other_string_Contains_undeclared()
    {
        await base.Issue_11347_string_as_other_string_Contains_undeclared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[PrefixedUndeclared] LIKE N'x:%b1%'
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_11347_string_as_other_string_StartsWith_declared()
    {
        await base.Issue_11347_string_as_other_string_StartsWith_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE SUBSTRING([i].[PrefixedDeclared], 2 + 1, LEN([i].[PrefixedDeclared])) LIKE N'x%'
""");
    }

    public override async Task Issue_11347_string_as_other_string_Contains_declared()
    {
        await base.Issue_11347_string_as_other_string_Contains_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE SUBSTRING([i].[PrefixedDeclared], 2 + 1, LEN([i].[PrefixedDeclared])) LIKE N'%b1%'
""");
    }

    public override async Task Issue_11347_string_as_other_string_equal_to_unconverted_column_declared()
    {
        await base.Issue_11347_string_as_other_string_equal_to_unconverted_column_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[PrefixedDeclared] = N'x:' + ISNULL([i].[PlainText], N'')
""");
    }

    public override async Task Issue_11379_shadow_foreign_key_of_custom_type_equal_to_parameter()
    {
        await base.Issue_11379_shadow_foreign_key_of_custom_type_equal_to_parameter();

        AssertSql(
            """
@blogId='00000000-0000-0000-0000-000000000002'

SELECT [i].[Id], [i].[BlogId]
FROM [IssuePost] AS [i]
WHERE [i].[BlogId] = @blogId
""");
    }

    public override async Task Issue_11379_load_collection_over_shadow_foreign_key_of_custom_type()
    {
        await base.Issue_11379_load_collection_over_shadow_foreign_key_of_custom_type();

        AssertSql(
            """
SELECT TOP(2) [i].[Id]
FROM [IssueBlog] AS [i]
WHERE [i].[Id] = '00000000-0000-0000-0000-000000000001'
""",
            //
            """
@p='00000000-0000-0000-0000-000000000001' (Nullable = true)

SELECT [i].[Id], [i].[BlogId]
FROM [IssuePost] AS [i]
WHERE [i].[BlogId] = @p
""");
    }

    public override async Task Issue_12268_Like_on_set_as_json_cast_to_string()
    {
        await base.Issue_12268_Like_on_set_as_json_cast_to_string();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[AllowedTenants] LIKE N'%"b"%'
""");
    }

    public override async Task Issue_12268_Contains_on_set_as_json()
    {
        await base.Issue_12268_Contains_on_set_as_json();

        AssertSql();
    }

    public override async Task Issue_15646_custom_type_as_DateTime_greater_than_custom_type_made_from_database_value_declared()
    {
        await base.Issue_15646_custom_type_as_DateTime_greater_than_custom_type_made_from_database_value_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[SomeInstantDeclared] > DATEADD(day, CAST(-2.0E0 AS int), GETUTCDATE())
""");
    }

    public override async Task Issue_15646_custom_type_made_from_database_value_less_than_or_equal_to_custom_type_as_DateTime_declared()
    {
        await base.Issue_15646_custom_type_made_from_database_value_less_than_or_equal_to_custom_type_as_DateTime_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE DATEADD(day, CAST(-2.0E0 AS int), GETUTCDATE()) <= [i].[SomeInstantDeclared]
""");
    }

    public override async Task Issue_15646_custom_type_as_DateTime_greater_than_custom_type_made_from_database_value_undeclared()
    {
        await base.Issue_15646_custom_type_as_DateTime_greater_than_custom_type_made_from_database_value_undeclared();

        AssertSql();
    }

    public override async Task Issue_15646_custom_type_as_DateTime_converted_to_provider_greater_than_database_value()
    {
        await base.Issue_15646_custom_type_as_DateTime_converted_to_provider_greater_than_database_value();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[SomeInstant] > DATEADD(day, CAST(-2.0E0 AS int), GETUTCDATE())
""");
    }

    public override async Task Issue_17879_Contains_on_list_as_delimited_string()
    {
        await base.Issue_17879_Contains_on_list_as_delimited_string();

        AssertSql();
    }

    public override async Task Issue_18817_custom_type_as_string_equal_to_parameter()
    {
        await base.Issue_18817_custom_type_as_string_equal_to_parameter();

        AssertSql(
            """
@period='2023-05' (Nullable = false) (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Period] = @period
""");
    }

    public override async Task Issue_18817_custom_type_as_string_greater_than_parameter()
    {
        await base.Issue_18817_custom_type_as_string_greater_than_parameter();

        AssertSql(
            """
@period='2021-04' (Nullable = false) (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Period] > @period
""");
    }

    public override async Task Issue_18817_member_of_custom_type_as_string()
    {
        await base.Issue_18817_member_of_custom_type_as_string();

        AssertSql();
    }

    public override async Task Issue_19341_DateTime_as_custom_string_greater_than_Now_undeclared()
    {
        // SQL Server converts the text to a time to compare it, and this text is none.
        await Assert.ThrowsAsync<SqlException>(() => base.Issue_19341_DateTime_as_custom_string_greater_than_Now_undeclared());

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[YearMonthUndeclared] > GETDATE()
""");
    }

    public override async Task Issue_19341_DateTime_as_custom_string_greater_than_Now_declared()
    {
        await base.Issue_19341_DateTime_as_custom_string_greater_than_Now_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[YearMonthDeclared] > CONVERT(varchar(11), DATEPART(year, GETDATE()) * 100 + DATEPART(month, GETDATE()))
""");
    }

    public override async Task Issue_19341_DateTime_as_custom_string_Year_declared()
    {
        await base.Issue_19341_DateTime_as_custom_string_Year_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE DATEPART(year, CAST(SUBSTRING([i].[YearMonthDeclared], 0 + 1, 4) + N'-' + SUBSTRING([i].[YearMonthDeclared], 4 + 1, 2) + N'-01 00:00:00' AS datetime2)) > 2021
""");
    }

    public override async Task Issue_20721_member_of_object_as_json()
    {
        await base.Issue_20721_member_of_object_as_json();

        AssertSql();
    }

    public override async Task Issue_21279_value_object_member_Contains()
    {
        await base.Issue_21279_value_object_member_Contains();

        AssertSql(
            """
@search_contains='%30%' (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Title] LIKE @search_contains ESCAPE N'\'
""");
    }

    public override async Task Issue_24232_Like_on_value_object_with_implicit_operator()
    {
        await base.Issue_24232_Like_on_value_object_with_implicit_operator();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Title] LIKE N'T3%'
""");
    }

    public override async Task Issue_24232_Like_on_value_object_member()
    {
        await base.Issue_24232_Like_on_value_object_member();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Title] LIKE N'T3%'
""");
    }

    public override async Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_undeclared()
    {
        await base.Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_undeclared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[IsEligibleUndeclared] = 1
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared()
    {
        await base.Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[IsEligibleDeclared] >= 18
""");
    }

    public override async Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_equal_to_true()
    {
        await base.Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_equal_to_true();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[IsEligibleDeclared] >= 18
""");
    }

    public override async Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_negated()
    {
        await base.Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_negated();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[IsEligibleDeclared] < 18
""");
    }

    public override async Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_conditions()
    {
        await base.Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_conditions();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE ([i].[IsEligibleDeclared] >= 18 AND [i].[Id] > 1) OR CASE
    WHEN [i].[IsEligibleDeclared] >= 18 THEN ~CAST([i].[Id] ^ 1 AS bit)
    ELSE ~CAST([i].[Id] ^ 2 AS bit)
END = CAST(1 AS bit)
""");
    }

    public override async Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_grouping_aggregates()
    {
        await base.Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_grouping_aggregates();

        AssertSql(
            """
SELECT [i0].[Key], COUNT(CASE
    WHEN [i0].[IsEligibleDeclared] >= 18 THEN 1
END) AS [Count], CASE
    WHEN COUNT_BIG(CASE
        WHEN [i0].[IsEligibleDeclared] >= 18 THEN 1
    END) > CAST(0 AS bigint) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [Any], ~CAST(COUNT_BIG(CASE
    WHEN [i0].[IsEligibleDeclared] >= 18 THEN NULL
    ELSE 1
END) ^ CAST(0 AS bigint) AS bit) AS [All]
FROM (
    SELECT [i].[IsEligibleDeclared], [i].[Id] % 2 AS [Key]
    FROM [IssuesEntity] AS [i]
) AS [i0]
GROUP BY [i0].[Key]
""");
    }

    public override async Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_All()
    {
        await base.Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_All();

        AssertSql(
            """
SELECT CASE
    WHEN NOT EXISTS (
        SELECT 1
        FROM [IssuesEntity] AS [i]
        WHERE [i].[Id] > 2 AND [i].[IsEligibleDeclared] < 18) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
""",
            //
            """
SELECT CASE
    WHEN NOT EXISTS (
        SELECT 1
        FROM [IssuesEntity] AS [i]
        WHERE [i].[IsEligibleDeclared] < 18) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
""");
    }

    public override async Task Issue_30197_value_object_member_equal_to_parameter_of_underlying_type()
    {
        await base.Issue_30197_value_object_member_equal_to_parameter_of_underlying_type();

        AssertSql(
            """
@title='T200' (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Title] = @title
""");
    }

    public override async Task Issue_30197_value_object_with_implicit_operator_equal_to_parameter_of_underlying_type()
    {
        await base.Issue_30197_value_object_with_implicit_operator_equal_to_parameter_of_underlying_type();

        AssertSql(
            """
@title='T200' (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Title] = @title
""");
    }

    public override async Task Issue_31172_struct_member_equal_to_constant()
    {
        await base.Issue_31172_struct_member_equal_to_constant();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Sku] = N'N300'
""");
    }

    public override async Task Issue_31445_struct_member_StartsWith()
    {
        await base.Issue_31445_struct_member_StartsWith();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Sku] LIKE N'N3%'
""");
    }

    public override async Task Issue_31445_struct_explicit_operator_StartsWith()
    {
        await base.Issue_31445_struct_explicit_operator_StartsWith();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Sku] LIKE N'N3%'
""");
    }

    public override async Task Issue_31817_Date_of_DateTime_as_custom_long_undeclared()
    {
        // SQL Server does not convert a number to a date.
        await Assert.ThrowsAsync<SqlException>(() => base.Issue_31817_Date_of_DateTime_as_custom_long_undeclared());

        AssertSql();
    }

    public override async Task Issue_31817_Date_of_DateTime_as_custom_long_declared()
    {
        await base.Issue_31817_Date_of_DateTime_as_custom_long_declared();

        AssertSql(
            """
@from='2021-04-04T00:00:00.0000000'
@to='2023-05-04T00:00:00.0000000'

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE CONVERT(date, CAST(SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 0 + 1, 4) + N'-' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 4 + 1, 2) + N'-' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 6 + 1, 2) + N' ' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 8 + 1, 2) + N':' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 10 + 1, 2) + N':' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 12 + 1, 2) AS datetime2)) >= @from AND CONVERT(date, CAST(SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 0 + 1, 4) + N'-' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 4 + 1, 2) + N'-' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 6 + 1, 2) + N' ' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 8 + 1, 2) + N':' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 10 + 1, 2) + N':' + SUBSTRING(CONVERT(varchar(20), [i].[PurchasedDeclared]), 12 + 1, 2) AS datetime2)) <= @to
""");
    }

    public override async Task Issue_31994_value_object_member_Contains_member_of_parameter()
    {
        await base.Issue_31994_value_object_member_Contains_member_of_parameter();

        AssertSql(
            """
@search_Value_contains='%20%' (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Title] LIKE @search_Value_contains ESCAPE N'\'
""");
    }

    public override async Task Issue_33190_ExecuteUpdate_DateTimeOffset_as_DateTime_AddHours()
    {
        await base.Issue_33190_ExecuteUpdate_DateTimeOffset_as_DateTime_AddHours();

        AssertSql();
    }

    public override async Task Issue_33190_DateTimeOffset_as_DateTime_member_AddHours()
    {
        await base.Issue_33190_DateTimeOffset_as_DateTime_member_AddHours();

        AssertSql(
            """
@value='2023-05-04T06:00:00.0000000'

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE DATEADD(hour, CAST(1.0E0 AS int), [i].[When]) > @value
""");
    }

    public override async Task Issue_33827_ToString_of_struct_as_string_Contains()
    {
        await base.Issue_33827_ToString_of_struct_as_string_Contains();

        AssertSql(
            """
@search_contains='%r3@%' (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Email] LIKE @search_contains ESCAPE N'\'
""");
    }

    public override async Task Issue_33827_struct_as_string_cast_to_object_Contains()
    {
        await base.Issue_33827_struct_as_string_cast_to_object_Contains();

        AssertSql(
            """
@search_contains='%r3@%' (Size = 4000)

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Email] LIKE @search_contains ESCAPE N'\'
""");
    }

    public override async Task Issue_37202_ToString_of_Version_as_string_Contains()
    {
        await base.Issue_37202_ToString_of_Version_as_string_Contains();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[Version] LIKE N'%1.0%'
""");
    }

    public override async Task Issue_13910_DateTime_as_OADate_less_than_Now_undeclared()
    {
        await base.Issue_13910_DateTime_as_OADate_less_than_Now_undeclared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[OADateUndeclared] < GETDATE()
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_13910_DateTime_as_OADate_less_than_Now_declared()
    {
        await base.Issue_13910_DateTime_as_OADate_less_than_Now_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[OADateDeclared] < GETDATE()
""");
    }

    public override async Task Issue_16639_DateTime_as_date_string_less_than_Now_undeclared()
    {
        await base.Issue_16639_DateTime_as_date_string_less_than_Now_undeclared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[DateTextUndeclared] < GETDATE()
""");
    }

    public override async Task Issue_16639_DateTime_as_date_string_less_than_Now_declared()
    {
        await base.Issue_16639_DateTime_as_date_string_less_than_Now_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE CAST([i].[DateTextDeclared] + N' 00:00:00' AS datetime2) < GETDATE()
""");
    }

    public override async Task Issue_16639_DateTime_as_ticks_less_than_Now()
    {
        await base.Issue_16639_DateTime_as_ticks_less_than_Now();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[DateTimeAsTicks] < DATEDIFF_BIG(microsecond, CAST('0001-01-01' AS datetime2), GETDATE()) * CAST(10 AS bigint) + (DATEPART(nanosecond, GETDATE()) % 1000) / 100
""");
    }

    public override async Task Issue_33208_custom_ticks_converter_greater_than_parameter()
    {
        await base.Issue_33208_custom_ticks_converter_greater_than_parameter();

        AssertSql(
            """
@value='637450560000000000'

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[CustomTicks] > @value
""");
    }

    public override async Task Issue_33208_custom_ticks_converter_less_than_UtcNow_and_Year()
    {
        await base.Issue_33208_custom_ticks_converter_less_than_UtcNow_and_Year();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[CustomTicks] < DATEDIFF_BIG(microsecond, CAST('0001-01-01' AS datetime2), GETUTCDATE()) * CAST(10 AS bigint) + (DATEPART(nanosecond, GETUTCDATE()) % 1000) / 100 AND DATEPART(year, DATEADD(nanosecond, CAST([i].[CustomTicks] % CAST(10000000 AS bigint) AS int) * 100, DATEADD(second, CAST(([i].[CustomTicks] / CAST(10000000 AS bigint)) % CAST(86400 AS bigint) AS int), DATEADD(day, CAST([i].[CustomTicks] / CAST(864000000000 AS bigint) AS int), CAST('0001-01-01' AS datetime2))))) > 2000
""");
    }

    public override async Task Issue_33208_negated_ticks_converter_greater_than_parameter()
    {
        await base.Issue_33208_negated_ticks_converter_greater_than_parameter();

        AssertSql(
            """
@value='-637450560000000000'

SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[NegatedTicks] > @value
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_33208_negated_ticks_converter_OrderBy()
    {
        await base.Issue_33208_negated_ticks_converter_OrderBy();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
ORDER BY [i].[NegatedTicks]
""");
    }

    public override async Task Issue_35515_hex_string_equal_to_decimal_string_undeclared()
    {
        await base.Issue_35515_hex_string_equal_to_decimal_string_undeclared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[HexUndeclared] = [i].[DecUndeclared]
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_35515_hex_string_equal_to_decimal_string_declared()
    {
        await base.Issue_35515_hex_string_equal_to_decimal_string_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE [i].[HexDeclared] = [i].[DecDeclared]
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_35515_decimal_string_equal_to_int_column_declared()
    {
        await base.Issue_35515_decimal_string_equal_to_int_column_declared();

        AssertSql(
            """
SELECT [i].[Id]
FROM [IssuesEntity] AS [i]
WHERE TRY_CONVERT(int, [i].[DecDeclared]) = [i].[Id] + 9
""");
    }

    public override async Task Issue_35515_decimal_string_minus_one_declared()
    {
        await base.Issue_35515_decimal_string_minus_one_declared();

        AssertSql(
            """
SELECT TRY_CONVERT(int, [i].[DecDeclared]) - 1
FROM [IssuesEntity] AS [i]
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_35515_decimal_string_minus_one_undeclared()
    {
        // SQL Server does not subtract text.
        await Assert.ThrowsAsync<SqlException>(() => base.Issue_35515_decimal_string_minus_one_undeclared());

        AssertSql();
    }

    public override async Task Issue_35515_hex_string_plus_zero_declared()
    {
        await base.Issue_35515_hex_string_plus_zero_declared();

        AssertSql(
            """
SELECT [i].[HexDeclared] + N'0'
FROM [IssuesEntity] AS [i]
ORDER BY [i].[Id]
""");
    }

    public override async Task Issue_35515_hex_string_plus_zero_undeclared()
    {
        await base.Issue_35515_hex_string_plus_zero_undeclared();

        AssertSql(
            """
SELECT [i].[HexUndeclared] + N'0'
FROM [IssuesEntity] AS [i]
ORDER BY [i].[Id]
""");
    }

    // The right rows, for these dates: SQL Server compares a float with a time as a number of days since 1900, which is two days
    // from an OLE Automation date.
    protected override int[] IdsWithOADateLessThanNowInTheDatabase
        => [1, 2, 3, 6];

    // + joins text on SQL Server, so the 0 becomes another digit.
    protected override int[] HexTextPlusZeroInTheDatabase
        => [256, 256, 160, 4080, 144, 272];

    // The right row, by chance: the pattern is put into a LIKE, where the stored text of this row has it with something between.
    protected override int[] IdsWithConvertedPatternInTheStoredText
        => [1];

    protected override bool TranslatesMathAbsOfDecimal
        => true;

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class ConvertedValuesIssuesQuerySqlServerFixture : ConvertedValuesIssuesQueryFixtureBase, ITestSqlLoggerFactory
    {
        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override ITestStoreFactory TestStoreFactory
            => SqlServerTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => SqlServerTestEnvironment.SetCompatibilityLevelFromEnvironment(base.AddOptions(builder));
    }
}
