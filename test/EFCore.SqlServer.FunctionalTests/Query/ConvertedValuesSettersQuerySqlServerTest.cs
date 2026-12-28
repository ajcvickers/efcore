// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class ConvertedValuesSettersQuerySqlServerTest : ConvertedValuesSettersQueryRelationalTestBase<ConvertedValuesSettersQuerySqlServerTest.ConvertedValuesSettersQuerySqlServerFixture>
{
    public ConvertedValuesSettersQuerySqlServerTest(ConvertedValuesSettersQuerySqlServerFixture fixture, ITestOutputHelper testOutputHelper)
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
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[Balance] = [s].[Balance] + 10.0
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_wrapper_made_from_unconverted_column()
    {
        await base.Set_wrapper_made_from_unconverted_column();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[Balance] = CAST([s].[Count] AS decimal(18,2))
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_wrapper_made_from_column_stored_as_text()
    {
        await base.Set_wrapper_made_from_column_stored_as_text();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[Balance] = CAST(TRY_CONVERT(int, [s].[CountAsText]) AS decimal(18,2))
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_wrapper_made_from_subquery()
    {
        await base.Set_wrapper_made_from_subquery();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[Balance] = CAST((
    SELECT ISNULL(SUM([s0].[Count]), 0)
    FROM [SettersEntity] AS [s0]
    WHERE [s0].[Id] <= [s].[Id]) AS decimal(18,2))
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_nullable_wrapper()
    {
        await base.Set_nullable_wrapper();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[NullableBalance] = [s].[Balance] * 2.0
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_nullable_wrapper_made_from_its_own_member_keeps_null()
    {
        await base.Set_nullable_wrapper_made_from_its_own_member_keeps_null();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[NullableBalance] = [s].[NullableBalance] * 2.0
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_reference_type_wrapper()
    {
        await base.Set_reference_type_wrapper();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[Title] = COALESCE([s].[Title], N'') + N'!'
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_DateTimeOffset_stored_as_DateTime()
    {
        await base.Set_DateTimeOffset_stored_as_DateTime();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[When] = DATEADD(hour, CAST(1.0E0 AS int), [s].[When])
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_wrapper_in_complex_type()
    {
        await base.Set_wrapper_in_complex_type();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[Details_Balance] = [s].[Details_Balance] + CAST([s].[Count] AS decimal(18,2))
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_prefixed_text_to_expression_that_is_also_its_conversion()
    {
        await base.Set_prefixed_text_to_expression_that_is_also_its_conversion();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[Code] = N'x:' + COALESCE(SUBSTRING([s].[Name], 2 + 1, LEN([s].[Name])), N'')
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT TOP(2) [s].[Id]
FROM [SettersEntity] AS [s]
WHERE [s].[Code] = N'x:me2'
""");
    }

    public override async Task Set_amount_stored_as_cents_to_its_conversion_of_a_column()
    {
        await base.Set_amount_stored_as_cents_to_its_conversion_of_a_column();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[AmountAsCents] = [s].[Count]
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT [s].[Id], [s].[AmountAsCents], [s].[Balance], [s].[Code], [s].[Count], [s].[CountAsText], [s].[Name], [s].[NullableBalance], [s].[Title], [s].[UndeclaredBalance], [s].[When], [s].[Details_Balance], [s].[JsonDetails]
FROM [SettersEntity] AS [s]
ORDER BY [s].[Id]
""");
    }

    public override async Task Set_wrapper_is_found_by_its_new_value()
    {
        await base.Set_wrapper_is_found_by_its_new_value();

        AssertSql(
            """
SET NOCOUNT OFF;
UPDATE [s]
SET [s].[Balance] = [s].[Balance] + 10.0
FROM [SettersEntity] AS [s]
""",
            //
            """
SELECT TOP(2) [s].[Id]
FROM [SettersEntity] AS [s]
WHERE [s].[Balance] = 30.5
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

    public class ConvertedValuesSettersQuerySqlServerFixture : ConvertedValuesSettersQueryFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory
            => SqlServerTestStoreFactory.Instance;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => SqlServerTestEnvironment.SetCompatibilityLevelFromEnvironment(base.AddOptions(builder));
    }
}
