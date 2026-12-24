// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Data;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public abstract class DbFunctionTypeMappingQueryTestBase<TFixture>(TFixture fixture) : IClassFixture<TFixture>
    where TFixture : DbFunctionTypeMappingQueryTestBase<TFixture>.DbFunctionTypeMappingQueryFixtureBase, new()
{
    protected TFixture Fixture { get; } = fixture;

    protected PoolableDbContext CreateContext()
        => Fixture.CreateContext();

    [Fact]
    public virtual async Task Column_is_passed_as_stored()
    {
        using var context = CreateContext();

        Assert.Equal(
            ["GREEN", "RED"],
            await context.Set<Item>().OrderBy(e => e.Id).Select(e => Functions.UpperMapped(e.Color)).ToListAsync());
    }

    [Fact]
    public virtual async Task Parameter_has_the_type_mapping_of_the_function_parameter()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [1],
            await context.Set<Item>().Where(e => Functions.UpperMapped(e.Color) == Functions.UpperMapped(color))
                .Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Constant_has_the_type_mapping_of_the_function_parameter()
    {
        using var context = CreateContext();

        Assert.Equal(
            [1],
            await context.Set<Item>().Where(e => Functions.UpperMapped(e.Color) == Functions.UpperMapped(Color.Green))
                .Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Parameter_of_function_with_translation_has_the_type_mapping_of_the_function_parameter()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [1],
            await context.Set<Item>()
                .Where(e => Functions.UpperMapped(e.Color) == Functions.UpperMappedWithTranslation(color))
                .Select(e => e.Id).ToListAsync());
    }

    // The function takes any type, so its store type does not say how a value of another type is sent.
    [Fact]
    public virtual async Task Parameter_of_another_type_than_the_type_mapping_has_the_default_type_mapping()
    {
        using var context = CreateContext();
        var number = 2;

        Assert.Equal(
            [2],
            await context.Set<Item>().Where(e => Functions.UpperObject(number) == "2" && e.Id == number)
                .Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Parameter_is_converted_as_configured_for_the_function_parameter()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [1],
            await context.Set<Item>().Where(e => Functions.UpperColor(e.Color) == Functions.UpperColor(color))
                .Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Nullable_parameter_is_converted_as_configured_for_the_function_parameter()
    {
        using var context = CreateContext();
        Color? color = Color.Green;

        Assert.Equal(
            [1],
            await context.Set<Item>().Where(e => Functions.UpperColor(e.Color) == Functions.UpperNullable(color))
                .Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Constant_is_converted_as_configured_for_the_function_parameter()
    {
        using var context = CreateContext();

        Assert.Equal(
            [1],
            await context.Set<Item>().Where(e => Functions.UpperColor(e.Color) == Functions.UpperColor(Color.Green))
                .Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Parameter_of_function_with_translation_is_converted_as_configured_for_the_function_parameter()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [1],
            await context.Set<Item>().Where(e => Functions.UpperColor(e.Color) == Functions.UpperColorWithTranslation(color))
                .Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Value_returned_by_function_with_translation_is_read_as_configured_for_the_function()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [Color.Green],
            await context.Set<Item>().Where(e => Functions.TrimColorWithTranslation(e.Color) == color)
                .Select(e => Functions.TrimColorWithTranslation(e.Color)).ToListAsync());
    }

    // Nothing says that the function takes text, so the value is sent as it is by default.
    [Fact]
    public virtual async Task Parameter_of_unconfigured_function_has_the_default_type_mapping()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [2],
            await context.Set<Item>().Where(e => e.Id == Functions.Abs(color) + 1).Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Returned_value_is_read_as_configured_for_the_function()
    {
        using var context = CreateContext();

        Assert.Equal(
            [Color.Green, Color.Red],
            await context.Set<Item>().OrderBy(e => e.Id).Select(e => Functions.TrimColor(e.Color)).ToListAsync());
    }

    [Fact]
    public virtual async Task Returned_value_compared_with_parameter()
    {
        using var context = CreateContext();
        var color = Color.Green;

        Assert.Equal(
            [1], await context.Set<Item>().Where(e => Functions.TrimColor(e.Color) == color).Select(e => e.Id).ToListAsync());
    }

    [Fact]
    public virtual async Task Returned_value_compared_with_column()
    {
        using var context = CreateContext();

        Assert.Equal(
            [1, 2],
            await context.Set<Item>().Where(e => Functions.TrimColor(e.Color) == e.Color).OrderBy(e => e.Id).Select(e => e.Id)
                .ToListAsync());
    }

    [Fact]
    public virtual async Task Value_of_type_that_can_only_be_mapped_with_the_converter_of_the_function()
    {
        using var context = CreateContext();
        var code = new Code("ab");

        Assert.Equal(
            [new Code("ab")],
            await context.Set<Item>().Where(e => Functions.TrimCode(e.Code) == Functions.TrimCode(code))
                .Select(e => Functions.TrimCode(e.Code)).ToListAsync());
    }

    // The converter comes from the default type mapping of the type, and the store type from the function.
    [Fact]
    public virtual async Task Value_with_converted_default_type_mapping_and_store_type_of_the_function()
    {
        using var context = CreateContext();
        var label = new Label("x");

        Assert.Equal(
            [new Label("x")],
            await context.Set<Item>().Where(e => Functions.TrimLabel(e.Label) == Functions.TrimLabel(label))
                .Select(e => Functions.TrimLabel(e.Label)).ToListAsync());
    }

    public enum Color
    {
        Red,
        Green,
        Blue
    }

    public readonly record struct Code(string Value);

    public class CodeConverter() : ValueConverter<Code, string>(v => v.Value, v => new Code(v));

    public readonly record struct Label(string Value);

    public class LabelConverter() : ValueConverter<Label, string>(v => v.Value, v => new Label(v));

    public class Item
    {
        public int Id { get; set; }
        public Color Color { get; set; }
        public Code Code { get; set; }
        public Label Label { get; set; }
    }

    public static class Functions
    {
        public static string UpperMapped(Color color)
            => throw new NotSupportedException();

        public static string UpperMappedWithTranslation(Color color)
            => throw new NotSupportedException();

        public static string UpperColor(Color color)
            => throw new NotSupportedException();

        public static string UpperNullable(Color? color)
            => throw new NotSupportedException();

        public static string UpperColorWithTranslation(Color color)
            => throw new NotSupportedException();

        public static string UpperObject(object value)
            => throw new NotSupportedException();

        public static int Abs(Color color)
            => throw new NotSupportedException();

        public static Color TrimColor(Color color)
            => throw new NotSupportedException();

        public static Color TrimColorWithTranslation(Color color)
            => throw new NotSupportedException();

        public static Label TrimLabel(Label label)
            => throw new NotSupportedException();

        public static Code TrimCode(Code code)
            => throw new NotSupportedException();
    }

    public abstract class DbFunctionTypeMappingQueryFixtureBase : SharedStoreFixtureBase<PoolableDbContext>
    {
        protected override string StoreName
            => "DbFunctionTypeMappingQueryTest";

        protected abstract string TextStoreType { get; }

        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
            => configurationBuilder.DefaultTypeMapping<Label>().HasConversion<LabelConverter>();

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            modelBuilder.Entity<Item>(
                b =>
                {
                    b.Property(e => e.Id).ValueGeneratedNever();
                    b.Property(e => e.Color).HasConversion<string>().HasColumnType(TextStoreType);
                    b.Property(e => e.Code).HasConversion<CodeConverter>().HasColumnType(TextStoreType);
                    b.Property(e => e.Label).HasConversion<LabelConverter>().HasColumnType(TextStoreType);
                });

            var colorMapping = (RelationalTypeMapping)new StringTypeMapping(TextStoreType, DbType.String)
                .WithComposedConverter(new EnumToStringConverter<Color>());

            HasFunction(modelBuilder, nameof(Functions.UpperMapped), "UPPER").HasParameter("color").Metadata.TypeMapping = colorMapping;
            HasFunction(modelBuilder, nameof(Functions.UpperColor), "UPPER").HasParameter("color").HasConversion<string>();
            HasFunction(modelBuilder, nameof(Functions.UpperNullable), "UPPER").HasParameter("color")
                .HasConversion(new EnumToStringConverter<Color>());
            HasFunction(modelBuilder, nameof(Functions.UpperObject), "UPPER").HasParameter("value").HasStoreType(TextStoreType);
            HasFunction(modelBuilder, nameof(Functions.Abs), "ABS");
            HasFunction(modelBuilder, nameof(Functions.TrimColor), "LTRIM").HasConversion<string>()
                .HasParameter("color").HasConversion<string>();
            HasFunction(modelBuilder, nameof(Functions.TrimCode), "LTRIM").HasConversion<CodeConverter>()
                .HasParameter("code").HasConversion<CodeConverter>().HasStoreType(TextStoreType);
            HasFunction(modelBuilder, nameof(Functions.TrimLabel), "LTRIM").HasStoreType(TextStoreType)
                .HasParameter("label").HasStoreType(TextStoreType);

            modelBuilder.HasDbFunction(typeof(Functions).GetMethod(nameof(Functions.UpperMappedWithTranslation))!)
                .HasTranslation(
                    arguments => new SqlFunctionExpression(
                        "UPPER", arguments, nullable: true, argumentsPropagateNullability: [true], typeof(string), typeMapping: null))
                .HasParameter("color").Metadata.TypeMapping = colorMapping;

            modelBuilder.HasDbFunction(typeof(Functions).GetMethod(nameof(Functions.UpperColorWithTranslation))!)
                .HasTranslation(
                    arguments => new SqlFunctionExpression(
                        "UPPER", arguments, nullable: true, argumentsPropagateNullability: [true], typeof(string), typeMapping: null))
                .HasParameter("color").HasConversion<string>();

            modelBuilder.HasDbFunction(typeof(Functions).GetMethod(nameof(Functions.TrimColorWithTranslation))!)
                .HasTranslation(
                    arguments => new SqlFunctionExpression(
                        "LTRIM", arguments, nullable: true, argumentsPropagateNullability: [true], typeof(Color), typeMapping: null))
                .HasConversion<string>()
                .HasParameter("color").HasConversion<string>();
        }

        protected static DbFunctionBuilder HasFunction(ModelBuilder modelBuilder, string method, string name)
            => modelBuilder.HasDbFunction(typeof(Functions).GetMethod(method)!).HasName(name).IsBuiltIn();

        protected override Task SeedAsync(PoolableDbContext context)
        {
            context.AddRange(
                new Item { Id = 1, Color = Color.Green, Code = new Code("ab"), Label = new Label("x") },
                new Item { Id = 2, Color = Color.Red, Code = new Code("cd"), Label = new Label("y") });

            return context.SaveChangesAsync();
        }
    }
}
