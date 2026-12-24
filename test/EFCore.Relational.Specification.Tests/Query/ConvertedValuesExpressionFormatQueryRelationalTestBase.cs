// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public abstract class ConvertedValuesExpressionFormatQueryRelationalTestBase<TFixture>(TFixture fixture) : QueryTestBase<TFixture>(fixture)
    where TFixture : ConvertedValuesExpressionFormatQueryRelationalTestBase<TFixture>.ConvertedValuesExpressionFormatQueryFixtureBase, new()
{
    [Fact]
    public virtual Task Sum_price_stored_as_cents()
        => AssertSum(async: true, ss => ss.Set<ExpressionFormatEntity>().Select(e => e.PriceAsCents));

    [Fact]
    public virtual Task Where_price_stored_as_cents_times_two_greater_than_constant()
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.PriceAsCents * 2 > 5m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_price_stored_as_cents_greater_than_parameter_compares_provider_values()
    {
        var value = 2.5m;

        return AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.PriceAsCents > value).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_price_stored_as_cents_greater_than_computed_value()
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.PriceAsCents > e.Id * e.Id * 0.5m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_price_stored_as_cents_equal_to_nullable_unconverted_column()
        => AssertQueryScalar(
            ss => ss.Set<ExpressionFormatEntity>().Where(e => e.PriceAsCents == e.UnconvertedNullableDecimal).Select(e => e.Id));

    [Fact]
    public virtual Task Where_coalesce_of_price_stored_as_cents_and_computed_price()
        // The sum is a price and not a number of cents, which the stored price that it stands in for is.
        => AssertQueryScalar(
            ss => ss.Set<ExpressionFormatEntity>()
                .Where(e => (e.NullablePriceAsCents ?? (e.PriceAsCents + e.PriceAsCents)) > 5m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_conditional_of_price_stored_as_cents_and_computed_price()
        => AssertQueryScalar(
            ss => ss.Set<ExpressionFormatEntity>()
                .Where(e => (e.Id > 3 ? e.PriceAsCents : e.PriceAsCents * 2) > 6m).Select(e => e.Id));

    [Fact]
    public virtual async Task ExecuteUpdate_sets_price_stored_as_cents_to_computed_price()
    {
        using var context = Fixture.CreateContext();

        // The transaction is not committed, so the row stays as it was for the other tests.
        await context.Database.CreateExecutionStrategy().ExecuteAsync(
            async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();

                await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.PriceAsCents, e => e.PriceAsCents + e.PriceAsCents));

                Assert.Equal(2.5m, await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1).Select(e => e.PriceAsCents).SingleAsync());
            });
    }

    [Fact]
    public virtual Task Where_code_stored_in_lower_case_StartsWith()
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.CodeAsLowerCase.StartsWith("N2") || e.CodeAsLowerCase.Contains("N3")).Select(e => e.Id));

    [Fact]
    public virtual Task Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values()
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.CodeAsLowerCase == "N300").Select(e => e.Id));

    [Fact]
    public virtual Task Where_price_stored_as_cents_less_than_computed_value_with_part_of_a_cent()
        // Made a number of cents, the computed price would lose the part of a cent that makes it the greater one.
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.PriceAsCents < e.Id * 1.255m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_price_stored_as_cents_not_equal_to_computed_value_with_part_of_a_cent()
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.PriceAsCents != e.Id * 1.255m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_expression_format_with_captured_variable()
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.PriceAsTenths * 2 > 5m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_nullable_bool_with_comparison_as_expression_format_equal_to_false()
        // The comparison that makes the value is not true for a null either, which does not make a null false.
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.NullableActiveAsText == false).Select(e => e.Id));

    [Fact]
    public virtual Task Where_nullable_bool_with_comparison_as_expression_format_equal_to_null()
        => AssertQueryScalar(ss => ss.Set<ExpressionFormatEntity>().Where(e => e.NullableActiveAsText == null).Select(e => e.Id));

    [Fact]
    public virtual Task Where_conditional_of_bools_with_expression_format()
        => AssertQueryScalar(
            ss => ss.Set<ExpressionFormatEntity>().Where(e => e.Id > 3 ? e.ActiveAsText : e.OtherActiveAsText).Select(e => e.Id));

    [Fact]
    public virtual Task Where_subquery_for_bool_with_expression_format()
        => AssertQueryScalar(
            ss => ss.Set<ExpressionFormatEntity>()
                .Where(e => ss.Set<ExpressionFormatEntity>().Where(o => o.Id == e.Id).Select(o => o.ActiveAsText).First()).Select(e => e.Id));

    [Fact]
    public virtual async Task ExecuteUpdate_sets_price_stored_as_cents_to_unconverted_column()
    {
        using var context = Fixture.CreateContext();

        // The transaction is not committed, so the row stays as it was for the other tests.
        await context.Database.CreateExecutionStrategy().ExecuteAsync(
            async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();

                await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.PriceAsCents, e => e.UnconvertedNullableDecimal * 2 ?? 0m));

                Assert.Equal(2.5m, await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1).Select(e => e.PriceAsCents).SingleAsync());
            });
    }

    [Fact]
    public virtual async Task ExecuteUpdate_sets_unconverted_column_to_price_stored_as_cents()
    {
        using var context = Fixture.CreateContext();

        // The transaction is not committed, so the row stays as it was for the other tests.
        await context.Database.CreateExecutionStrategy().ExecuteAsync(
            async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();

                await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.UnconvertedNullableDecimal, e => e.Box.PriceAsCents));

                Assert.Equal(0.75m, await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1).Select(e => e.UnconvertedNullableDecimal).SingleAsync());
            });
    }

    [Fact]
    public virtual async Task ExecuteUpdate_sets_complex_type_with_price_stored_as_cents_to_unconverted_one()
    {
        using var context = Fixture.CreateContext();

        // The transaction is not committed, so the row stays as it was for the other tests.
        await context.Database.CreateExecutionStrategy().ExecuteAsync(
            async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();

                await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.Box, e => e.UnconvertedBox));

                Assert.Equal(2.5m, await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1).Select(e => e.Box.PriceAsCents).SingleAsync());
            });
    }

    [Fact]
    public virtual async Task ExecuteUpdate_sets_unconverted_complex_type_to_one_with_price_stored_as_cents()
    {
        using var context = Fixture.CreateContext();

        // The transaction is not committed, so the row stays as it was for the other tests.
        await context.Database.CreateExecutionStrategy().ExecuteAsync(
            async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();

                await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.UnconvertedBox, e => e.Box));

                Assert.Equal(0.75m, await context.Set<ExpressionFormatEntity>().Where(e => e.Id == 1).Select(e => e.UnconvertedBox.PriceAsCents).SingleAsync());
            });
    }

    public abstract class ConvertedValuesExpressionFormatQueryFixtureBase : QueryFixtureBase<ExpressionFormatContext>
    {
        private ExpressionFormatData _expectedData;

        protected override string StoreName
            => "ConvertedValuesExpressionFormatQueryTest";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
            => modelBuilder.Entity<ExpressionFormatEntity>(
                b =>
                {
                    b.Property(e => e.Id).ValueGeneratedNever();
                    b.Property(e => e.PriceAsCents).HasConversion(CreatePriceConverter());
                    b.Property(e => e.NullablePriceAsCents).HasConversion(CreatePriceConverter());
                    b.Property(e => e.PriceAsTenths).HasConversion(CreateScaledConverter(10m));
                    b.Property(e => e.UnconvertedNullableDecimal).HasPrecision(18, 2);
                    b.ComplexProperty(e => e.Box).Property(e => e.PriceAsCents).HasConversion(CreatePriceConverter());
                    b.ComplexProperty(e => e.UnconvertedBox).Property(e => e.PriceAsCents).HasPrecision(18, 2);
                    b.Property(e => e.ActiveAsText).HasConversion(CreateActiveConverter());
                    b.Property(e => e.OtherActiveAsText).HasConversion(CreateActiveConverter());
                    b.Property(e => e.NullableActiveAsText).HasConversion(CreateActiveConverter());
                    b.Property(e => e.CodeAsLowerCase).HasConversion(
                        new ValueConverter<string, string>(
                            v => v.ToLowerInvariant(),
                            v => v.ToUpperInvariant(),
                            mappingHints: null,
                            providerValueSemantics: new ProviderValueSemantics(
                                preservesEquality: true,
                                preservesOrder: false,
                                new ProviderValueExpressionFormat<string, string>(v => v.ToUpper()))));
                });

        private static ValueConverter<decimal, long> CreatePriceConverter()
            => new(
                v => (long)(v * 100m),
                v => v / 100m,
                mappingHints: null,
                providerValueSemantics: new ProviderValueSemantics(
                    preservesEquality: true,
                    preservesOrder: true,
                    new ProviderValueExpressionFormat<decimal, long>(v => v / 100m, v => (long)(v * 100m))));

        private static ValueConverter<decimal, long> CreateScaledConverter(decimal scale)
            => new(
                v => (long)(v * scale),
                v => v / scale,
                mappingHints: null,
                providerValueSemantics: new ProviderValueSemantics(
                    preservesEquality: true,
                    preservesOrder: true,
                    new ProviderValueExpressionFormat<decimal, long>(v => v / scale)));

        private static ValueConverter<bool, string> CreateActiveConverter()
            => new(
                v => v ? "Y" : "N",
                v => v == "Y",
                mappingHints: null,
                providerValueSemantics: new ProviderValueSemantics(
                    preservesEquality: false,
                    preservesOrder: false,
                    new ProviderValueExpressionFormat<bool, string>(v => v == "Y")));

        protected override bool ShouldLogCategory(string logCategory)
            => logCategory == DbLoggerCategory.Query.Name;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => base.AddOptions(builder).ConfigureWarnings(
                w => w.Log(CoreEventId.ProviderValueUsedInQueryWarning));

        protected override Task SeedAsync(ExpressionFormatContext context)
        {
            context.AddRange(new ExpressionFormatData().Entities);
            return context.SaveChangesAsync();
        }

        public override ISetSource GetExpectedData()
            => _expectedData ??= new ExpressionFormatData();

        public override IReadOnlyDictionary<Type, object> EntitySorters { get; } = new Dictionary<Type, Func<object, object>>
        {
            { typeof(ExpressionFormatEntity), e => ((ExpressionFormatEntity)e)?.Id }
        }.ToDictionary(e => e.Key, e => (object)e.Value);

        public override IReadOnlyDictionary<Type, object> EntityAsserters { get; } = new Dictionary<Type, Action<object, object>>
        {
            { typeof(ExpressionFormatEntity), (e, a) => Assert.Equal(((ExpressionFormatEntity)e)?.Id, ((ExpressionFormatEntity)a)?.Id) }
        }.ToDictionary(e => e.Key, e => (object)e.Value);
    }

    public class ExpressionFormatContext(DbContextOptions options) : PoolableDbContext(options);

    public class ExpressionFormatBox
    {
        public decimal PriceAsCents { get; set; }
    }

    public class ExpressionFormatEntity
    {
        public int Id { get; set; }
        public decimal PriceAsCents { get; set; }
        public decimal? NullablePriceAsCents { get; set; }
        public decimal PriceAsTenths { get; set; }
        public decimal? UnconvertedNullableDecimal { get; set; }
        public ExpressionFormatBox Box { get; set; }
        public ExpressionFormatBox UnconvertedBox { get; set; }
        public bool ActiveAsText { get; set; }
        public bool OtherActiveAsText { get; set; }
        public bool? NullableActiveAsText { get; set; }
        public string CodeAsLowerCase { get; set; }
    }

    public class ExpressionFormatData : ISetSource
    {
        public IReadOnlyList<ExpressionFormatEntity> Entities { get; } = Enumerable.Range(1, 6).Select(Create).ToList();

        public IQueryable<TEntity> Set<TEntity>()
            where TEntity : class
            => typeof(TEntity) == typeof(ExpressionFormatEntity)
                ? (IQueryable<TEntity>)Entities.AsQueryable()
                : throw new InvalidOperationException("Invalid entity type: " + typeof(TEntity));

        private static ExpressionFormatEntity Create(int id)
            => new()
            {
                Id = id,
                PriceAsCents = id * 1.25m,
                NullablePriceAsCents = id % 2 == 0 ? null : id * 1.25m,
                PriceAsTenths = id * 0.5m,
                UnconvertedNullableDecimal = id % 3 == 0 ? null : id == 1 ? 1.25m : 99m,
                Box = new ExpressionFormatBox { PriceAsCents = id * 0.75m },
                UnconvertedBox = new ExpressionFormatBox { PriceAsCents = id * 2.5m },
                ActiveAsText = id % 2 == 0,
                OtherActiveAsText = id < 3,
                NullableActiveAsText = id % 3 == 0 ? null : id % 2 == 0,
                CodeAsLowerCase = "N" + id * 100
            };
    }
}
