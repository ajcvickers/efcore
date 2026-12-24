// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public class DbFunctionTypeMappingQuerySqlServerTest
    : DbFunctionTypeMappingQueryTestBase<DbFunctionTypeMappingQuerySqlServerTest.DbFunctionTypeMappingQuerySqlServerFixture>
{
    public DbFunctionTypeMappingQuerySqlServerTest(DbFunctionTypeMappingQuerySqlServerFixture fixture, ITestOutputHelper testOutputHelper)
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
SELECT UPPER([i].[Color])
FROM [Item] AS [i]
ORDER BY [i].[Id]
""");
    }

    public override async Task Parameter_has_the_type_mapping_of_the_function_parameter()
    {
        await base.Parameter_has_the_type_mapping_of_the_function_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 5)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(@color) OR (UPPER([i].[Color]) IS NULL AND UPPER(@color) IS NULL)
""");
    }

    public override async Task Constant_has_the_type_mapping_of_the_function_parameter()
    {
        await base.Constant_has_the_type_mapping_of_the_function_parameter();

        AssertSql(
            """
SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER('Green') OR (UPPER([i].[Color]) IS NULL AND UPPER('Green') IS NULL)
""");
    }

    public override async Task Parameter_of_function_with_translation_has_the_type_mapping_of_the_function_parameter()
    {
        await base.Parameter_of_function_with_translation_has_the_type_mapping_of_the_function_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 5)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(@color)
""");
    }

    public override async Task Parameter_of_another_type_than_the_type_mapping_has_the_default_type_mapping()
    {
        await base.Parameter_of_another_type_than_the_type_mapping_has_the_default_type_mapping();

        AssertSql(
            """
@number='2'

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER(@number) = N'2' AND [i].[Id] = @number
""");
    }

    [Fact]
    public virtual async Task Parameter_is_converted_to_the_store_type_of_the_function_parameter()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [1],
            await context.Set<Item>()
                .Where(e => Functions.UpperMapped(e.Color) == SqlServerFunctions.UpperColorStoreType(color))
                .Select(e => e.Id).ToListAsync());

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 20)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(@color) OR (UPPER([i].[Color]) IS NULL AND UPPER(@color) IS NULL)
""");
    }

    [Fact]
    public virtual async Task Constant_is_converted_to_the_store_type_of_the_function_parameter()
    {
        using var context = CreateContext();

        Assert.Equal(
            [1],
            await context.Set<Item>()
                .Where(e => Functions.UpperMapped(e.Color) == SqlServerFunctions.UpperColorStoreType(Color.Green))
                .Select(e => e.Id).ToListAsync());

        AssertSql(
            """
SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(N'Green') OR (UPPER([i].[Color]) IS NULL AND UPPER(N'Green') IS NULL)
""");
    }

    [Fact]
    public virtual async Task Parameter_with_store_type_of_the_same_kind()
    {
        using var context = CreateContext();
        var text = "green";

        Assert.Equal(
            [1],
            await context.Set<Item>().Where(e => Functions.UpperMapped(e.Color) == SqlServerFunctions.UpperVarchar(text))
                .Select(e => e.Id).ToListAsync());

        AssertSql(
            """
@text='green' (Size = 20) (DbType = AnsiString)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(@text) OR (UPPER([i].[Color]) IS NULL AND UPPER(@text) IS NULL)
""");
    }

    [Fact]
    public virtual async Task Parameter_of_table_valued_function_is_converted_to_the_store_type_of_the_function_parameter()
    {
        using var context = (SqlServerContext)CreateContext();
        var color = Color.Green;

        Assert.Equal([1], await context.ItemsWithColorStoreType(color).Select(e => e.Id).ToListAsync());

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 20)

SELECT [i].[Id]
FROM [dbo].[ItemsWithColor](@color) AS [i]
""");
    }

    public override async Task Parameter_is_converted_as_configured_for_the_function_parameter()
    {
        await base.Parameter_is_converted_as_configured_for_the_function_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 4000)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(@color) OR (UPPER([i].[Color]) IS NULL AND UPPER(@color) IS NULL)
""");
    }

    public override async Task Nullable_parameter_is_converted_as_configured_for_the_function_parameter()
    {
        await base.Nullable_parameter_is_converted_as_configured_for_the_function_parameter();

        AssertSql(
            """
@color='Green' (Size = 4000)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(@color) OR (UPPER([i].[Color]) IS NULL AND UPPER(@color) IS NULL)
""");
    }

    public override async Task Constant_is_converted_as_configured_for_the_function_parameter()
    {
        await base.Constant_is_converted_as_configured_for_the_function_parameter();

        AssertSql(
            """
SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(N'Green') OR (UPPER([i].[Color]) IS NULL AND UPPER(N'Green') IS NULL)
""");
    }

    public override async Task Parameter_of_function_with_translation_is_converted_as_configured_for_the_function_parameter()
    {
        await base.Parameter_of_function_with_translation_is_converted_as_configured_for_the_function_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 4000)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(@color)
""");
    }

    public override async Task Value_returned_by_function_with_translation_is_read_as_configured_for_the_function()
    {
        await base.Value_returned_by_function_with_translation_is_read_as_configured_for_the_function();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 4000)

SELECT LTRIM([i].[Color])
FROM [Item] AS [i]
WHERE LTRIM([i].[Color]) = @color
""");
    }

    public override async Task Parameter_of_unconfigured_function_has_the_default_type_mapping()
    {
        await base.Parameter_of_unconfigured_function_has_the_default_type_mapping();

        AssertSql(
            """
@color='1'

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE [i].[Id] = ABS(@color) + 1
""");
    }

    public override async Task Returned_value_is_read_as_configured_for_the_function()
    {
        await base.Returned_value_is_read_as_configured_for_the_function();

        AssertSql(
            """
SELECT LTRIM([i].[Color])
FROM [Item] AS [i]
ORDER BY [i].[Id]
""");
    }

    public override async Task Returned_value_compared_with_parameter()
    {
        await base.Returned_value_compared_with_parameter();

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 4000)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE LTRIM([i].[Color]) = @color
""");
    }

    public override async Task Returned_value_compared_with_column()
    {
        await base.Returned_value_compared_with_column();

        AssertSql(
            """
SELECT [i].[Id]
FROM [Item] AS [i]
WHERE LTRIM([i].[Color]) = [i].[Color]
ORDER BY [i].[Id]
""");
    }

    public override async Task Value_of_type_that_can_only_be_mapped_with_the_converter_of_the_function()
    {
        await base.Value_of_type_that_can_only_be_mapped_with_the_converter_of_the_function();

        AssertSql(
            """
@code='ab' (Nullable = false) (Size = 20)

SELECT LTRIM([i].[Code])
FROM [Item] AS [i]
WHERE LTRIM([i].[Code]) = LTRIM(@code) OR (LTRIM([i].[Code]) IS NULL AND LTRIM(@code) IS NULL)
""");
    }

    public override async Task Value_with_converted_default_type_mapping_and_store_type_of_the_function()
    {
        await base.Value_with_converted_default_type_mapping_and_store_type_of_the_function();

        AssertSql(
            """
@label='x' (Nullable = false) (Size = 20)

SELECT LTRIM([i].[Label])
FROM [Item] AS [i]
WHERE LTRIM([i].[Label]) = LTRIM(@label) OR (LTRIM([i].[Label]) IS NULL AND LTRIM(@label) IS NULL)
""");
    }

    [Fact]
    public virtual async Task Enum_is_converted_to_text_when_only_the_store_type_is_configured()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [Color.Green],
            await context.Set<Item>()
                .Where(e => SqlServerFunctions.TrimColorStoreType(e.Color) == SqlServerFunctions.TrimColorStoreType(color))
                .Select(e => SqlServerFunctions.TrimColorStoreType(e.Color)).ToListAsync());

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 20)

SELECT LTRIM([i].[Color])
FROM [Item] AS [i]
WHERE LTRIM([i].[Color]) = LTRIM(@color) OR (LTRIM([i].[Color]) IS NULL AND LTRIM(@color) IS NULL)
""");
    }

    [Fact]
    public virtual async Task Parameter_has_the_store_type_of_the_function_parameter()
    {
        using var context = CreateContext();
        var text = "green";

        Assert.Equal(
            [1],
            await context.Set<Item>().Where(e => Functions.UpperColor(e.Color) == SqlServerFunctions.UpperVarchar(text))
                .Select(e => e.Id).ToListAsync());

        AssertSql(
            """
@text='green' (Size = 20) (DbType = AnsiString)

SELECT [i].[Id]
FROM [Item] AS [i]
WHERE UPPER([i].[Color]) = UPPER(@text) OR (UPPER([i].[Color]) IS NULL AND UPPER(@text) IS NULL)
""");
    }

    [Fact]
    public virtual async Task Argument_of_table_valued_function_is_converted_as_configured_for_the_function_parameter()
    {
        using var context = (SqlServerContext)CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [1], await context.ItemsWithColor(color).Select(e => e.Id).ToListAsync());

        AssertSql(
            """
@color='Green' (Nullable = false) (Size = 4000)

SELECT [i].[Id]
FROM [dbo].[ItemsWithColor](@color) AS [i]
""");
    }

    [Fact]
    public virtual async Task Column_as_argument_of_table_valued_function_is_passed_as_stored()
    {
        using var context = (SqlServerContext)CreateContext();

        Assert.Equal(
            [1, 2],
            await (from e in context.Set<Item>()
                   from i in context.ItemsWithColorStoreType(e.Color)
                   orderby e.Id
                   select i.Id).ToListAsync());

        AssertSql(
            """
SELECT [i0].[Id]
FROM [Item] AS [i]
CROSS APPLY [dbo].[ItemsWithColor]([i].[Color]) AS [i0]
ORDER BY [i].[Id]
""");
    }

    public class SqlServerContext(DbContextOptions options) : PoolableDbContext(options)
    {
        public IQueryable<ItemId> ItemsWithColorStoreType(Color color)
            => FromExpression(() => ItemsWithColorStoreType(color));

        public IQueryable<ItemId> ItemsWithColor(Color color)
            => FromExpression(() => ItemsWithColor(color));
    }

    public class ItemId
    {
        public int Id { get; set; }
    }

    public static class SqlServerFunctions
    {
        public static Color TrimColorStoreType(Color color)
            => throw new NotSupportedException();

        public static string UpperColorStoreType(Color color)
            => throw new NotSupportedException();

        public static string UpperVarchar(string text)
            => throw new NotSupportedException();
    }

    [Fact]
    public virtual void Check_all_tests_overridden()
        => TestHelpers.AssertAllMethodsOverridden(GetType());

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);

    public class DbFunctionTypeMappingQuerySqlServerFixture : DbFunctionTypeMappingQueryFixtureBase
    {
        protected override ITestStoreFactory TestStoreFactory
            => SqlServerTestStoreFactory.Instance;

        protected override string TextStoreType
            => "nvarchar(20)";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            base.OnModelCreating(modelBuilder, context);

            modelBuilder.Entity<ItemId>().HasNoKey().ToTable((string)null);

            modelBuilder.HasDbFunction(typeof(SqlServerFunctions).GetMethod(nameof(SqlServerFunctions.TrimColorStoreType))!)
                .HasName("LTRIM").IsBuiltIn().HasStoreType(TextStoreType)
                .HasParameter("color").HasStoreType(TextStoreType);
            modelBuilder.HasDbFunction(typeof(SqlServerFunctions).GetMethod(nameof(SqlServerFunctions.UpperColorStoreType))!)
                .HasName("UPPER").IsBuiltIn()
                .HasParameter("color").HasStoreType(TextStoreType);
            modelBuilder.HasDbFunction(typeof(SqlServerFunctions).GetMethod(nameof(SqlServerFunctions.UpperVarchar))!)
                .HasName("UPPER").IsBuiltIn()
                .HasParameter("text").HasStoreType("varchar(20)");
            modelBuilder.HasDbFunction(typeof(SqlServerContext).GetMethod(nameof(SqlServerContext.ItemsWithColorStoreType))!)
                .HasName("ItemsWithColor")
                .HasParameter("color").HasStoreType(TextStoreType);
            modelBuilder.HasDbFunction(typeof(SqlServerContext).GetMethod(nameof(SqlServerContext.ItemsWithColor))!)
                .HasParameter("color").HasConversion<string>();
        }

        protected override Type ContextType
            => typeof(SqlServerContext);

        protected override async Task SeedAsync(PoolableDbContext context)
        {
            await base.SeedAsync(context);

            await context.Database.ExecuteSqlRawAsync(
                """
CREATE FUNCTION [dbo].[ItemsWithColor](@color nvarchar(max)) RETURNS TABLE AS RETURN
    SELECT [Id] FROM [Item] WHERE [Color] = @color
""");
        }
    }
}
