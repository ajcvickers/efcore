// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public abstract class ConvertedValuesOperationsQueryRelationalTestBase<TFixture>(TFixture fixture) : QueryTestBase<TFixture>(fixture)
    where TFixture : ConvertedValuesOperationsQueryRelationalTestBase<TFixture>.ConvertedValuesOperationsQueryFixtureBase, new()
{
    [Fact]
    public virtual Task Select_enum_as_string_cast_to_int()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().OrderBy(e => e.Id).Select(e => (int)e.EnumAsString), assertOrder: true);

    [Fact]
    public virtual Task Where_enum_as_string_cast_to_long_plus_constant()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => (long)e.EnumAsString + 1 > 2).Select(e => e.Id));

    [Fact]
    public virtual Task Where_enum_as_string_ToString_is_the_provider_value()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.EnumAsString.ToString().StartsWith("A")).Select(e => e.Id));

    [Fact]
    public virtual Task Where_enum_as_string_cast_to_object_is_the_provider_value()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => ((string)(object)e.EnumAsString).StartsWith("M")).Select(e => e.Id),
            ss => ss.Set<OperationsEntity>().Where(e => e.EnumAsString.ToString().StartsWith("M")).Select(e => e.Id));

    [Fact]
    public virtual Task Where_int_as_string_plus_constant()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.IntAsString + 1 > 10).Select(e => e.Id));

    [Fact]
    public virtual Task Select_int_as_string_times_column()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().OrderBy(e => e.Id).Select(e => e.IntAsString * e.Id), assertOrder: true);

    [Fact]
    public virtual Task Where_negated_int_as_string()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => -e.IntAsString > 0).Select(e => e.Id));

    [Fact]
    public virtual Task Where_Math_Abs_of_int_as_string()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => Math.Abs(e.IntAsString) == 5).Select(e => e.Id));

    [Fact]
    public virtual Task Sum_int_as_string()
        => AssertSum(async: true, ss => ss.Set<OperationsEntity>().Select(e => e.IntAsString));

    [Fact]
    public virtual Task Sum_decimal_as_string_with_selector()
        => AssertSum(async: true, ss => ss.Set<OperationsEntity>(), ss => ss.Set<OperationsEntity>(), e => e.DecimalAsString, e => e.DecimalAsString);

    [Fact]
    public virtual Task Average_int_as_string()
        => AssertAverage(async: true, ss => ss.Set<OperationsEntity>().Select(e => e.IntAsString));

    [Fact]
    public virtual Task GroupBy_Sum_int_as_string()
        => AssertQuery(
            ss => ss.Set<OperationsEntity>().GroupBy(e => e.Group).Select(g => new { g.Key, Sum = g.Sum(e => e.IntAsString) }),
            elementSorter: e => e.Key);

    [Fact]
    public virtual Task Where_DateTime_as_ticks_Year()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.DateTimeAsTicks.Year > 2021).Select(e => e.Id));

    [Fact]
    public virtual Task Select_DateTime_as_ticks_Month_and_Second()
        => AssertQuery(
            ss => ss.Set<OperationsEntity>().Select(e => new { e.Id, e.DateTimeAsTicks.Month, e.DateTimeAsTicks.Second }),
            elementSorter: e => e.Id);

    [Fact]
    public virtual Task Where_DateTime_as_ticks_AddDays_greater_than_parameter()
    {
        var value = new DateTime(2022, 3, 5, 0, 0, 0);

        return AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.DateTimeAsTicks.AddDays(1) > value).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_DateTime_as_ticks_Ticks_is_the_provider_value()
    {
        var value = new DateTime(2022, 1, 1).Ticks;

        return AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.DateTimeAsTicks.Ticks > value).Select(e => e.Id));
    }

    [Fact]
    public virtual async Task Where_DateTime_as_string_Year()
    {
        await AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.DateTimeAsString.Year > 2021).Select(e => e.Id));

        // The text is read as the date and time that it is, so the year is not taken from a value as it is stored.
        Assert.DoesNotContain(Fixture.ListLoggerFactory.Log, l => l.Id == CoreEventId.ProviderValueUsedInQueryWarning);
    }

    [Fact]
    public virtual Task Sum_TimeSpan_as_ticks_Ticks()
        => AssertSum(async: true, ss => ss.Set<OperationsEntity>().Select(e => e.TimeSpanAsTicks.Ticks));

    [Fact]
    public virtual Task Where_TimeSpan_as_ticks_Ticks_greater_than_constant()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.TimeSpanAsTicks.Ticks > TimeSpan.TicksPerDay).Select(e => e.Id));

    [Fact]
    public virtual Task Where_TimeOnly_as_ticks_Hour()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.TimeOnlyAsTicks.Hour > 5).Select(e => e.Id));

    // The ticks are in the order of the times, so they are compared as they are stored.
    [Fact]
    public virtual Task Where_TimeOnly_as_ticks_is_between_parameters()
    {
        var start = new TimeOnly(5, 0);
        var end = new TimeOnly(9, 0);

        return AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.TimeOnlyAsTicks.IsBetween(start, end)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_wrapper_member_is_the_provider_value()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.Wrapped.Value > 300).Select(e => e.Id));

    [Fact]
    public virtual Task OrderBy_wrapper_member()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().OrderByDescending(e => e.Wrapped.Value).Select(e => e.Id), assertOrder: true);

    [Fact]
    public virtual Task Select_wrapper_member_plus_constant()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().OrderBy(e => e.Id).Select(e => e.Wrapped.Value + 1), assertOrder: true);

    [Fact]
    public virtual Task Where_nullable_wrapper_member()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.NullableWrapped.Value.Value > 300).Select(e => e.Id),
            ss => ss.Set<OperationsEntity>().Where(e => e.NullableWrapped != null && e.NullableWrapped.Value.Value > 300).Select(e => e.Id));

    [Fact]
    public virtual Task Where_wrapper_method_is_the_provider_value()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.WrappedText.AsText().StartsWith("N3")).Select(e => e.Id));

    [Fact]
    public virtual async Task Select_wrapper_member()
    {
        await AssertQueryScalar(ss => ss.Set<OperationsEntity>().OrderBy(e => e.Id).Select(e => e.Wrapped.Value), assertOrder: true);

        // The provider value is what the query asks for, so nothing is converted and nothing is used as stored in place of
        // something else.
        Assert.DoesNotContain(
            Fixture.ListLoggerFactory.Log,
            l => l.Id == CoreEventId.ProviderValueUsedInQueryWarning || l.Id == CoreEventId.ProviderValueConvertedInQuery);
    }

    [Fact]
    public virtual Task Where_wrapper_member_in_list()
    {
        var values = new[] { 200, 500, 700 };

        return AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => values.Contains(e.Wrapped.Value)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_wrapper_member_equal_to_member_of_parameter()
    {
        var value = new WrappedNumber(300);

        return AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.Wrapped.Value == value.Value).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_wrapper_member_equal_to_member_of_other_wrapper()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.Wrapped.Value == e.NullableWrapped.Value.Value).Select(e => e.Id),
            ss => ss.Set<OperationsEntity>()
                .Where(e => e.NullableWrapped != null && e.Wrapped.Value == e.NullableWrapped.Value.Value).Select(e => e.Id));

    [Fact]
    public virtual Task Max_wrapper_member()
        => AssertMax(async: true, ss => ss.Set<OperationsEntity>().Select(e => e.Wrapped.Value));

    [Fact]
    public virtual Task GroupBy_static_method_Max_wrapper_member()
        => AssertQuery(
            ss => ss.Set<OperationsEntity>()
                .GroupBy(e => WrappedNumber.ToNumber(e.WrappedByMethod))
                .Select(g => new { g.Key, Max = g.Max(e => e.Wrapped.Value) }),
            elementSorter: e => e.Key);

    [Fact]
    public virtual Task Join_on_wrapper_member()
        => AssertQuery(
            ss => from e in ss.Set<OperationsEntity>()
                  join o in ss.Set<OperationsEntity>() on e.Wrapped.Value equals o.Id * 200
                  select new { e.Id, Other = o.Id },
            elementSorter: e => e.Id);

    [Fact]
    public virtual Task Where_static_method_is_the_provider_value()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => WrappedNumber.ToNumber(e.WrappedByMethod) > 10).Select(e => e.Id));

    [Fact]
    public virtual Task Where_method_of_wrapper_method_result()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.WrappedText.AsText().Substring(1) == "300").Select(e => e.Id));

    [Fact]
    public virtual Task Where_nullable_wrapper_method_is_null()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.NullableWrappedText.AsText() == null).Select(e => e.Id),
            ss => ss.Set<OperationsEntity>().Where(e => e.NullableWrappedText == null).Select(e => e.Id));

    [Fact]
    public virtual Task Where_wrapper_member_in_complex_type_as_json()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.Details.Wrapped.Value > 300).Select(e => e.Id));

    [Fact]
    public virtual Task Where_wrapper_member_in_primitive_collection()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.WrappedList.Any(w => w.Value > 300)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_ToString_of_enum_that_is_its_own_text_conversion()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.EnumAsItsText.ToString() == "Mike").Select(e => e.Id));

    // Only the conversion itself is the provider value: another member of the wrapper is not something the database holds.
    [Fact]
    public virtual Task Where_wrapper_member_that_is_not_the_conversion()
        => AssertTranslationFailed(
            () => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.Wrapped.Half > 100).Select(e => e.Id)));

    [Fact]
    public virtual async Task ExecuteUpdate_sets_unconverted_column_to_wrapper_member()
    {
        using var context = Fixture.CreateContext();

        // The transaction is not committed, so the row stays as it was for the other tests.
        await context.Database.CreateExecutionStrategy().ExecuteAsync(
            async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();

                await context.Set<OperationsEntity>().Where(e => e.Id == 3)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.Group, e => e.Wrapped.Value));

                Assert.Equal(300, await context.Set<OperationsEntity>().Where(e => e.Id == 3).Select(e => e.Group).SingleAsync());
            });
    }

    protected OperationsContext CreateContext()
        => Fixture.CreateContext();

    [Fact]
    public virtual Task Sum_price_stored_as_cents()
        => AssertSum(async: true, ss => ss.Set<OperationsEntity>().Select(e => e.PriceAsCents));

    [Fact]
    public virtual Task Where_price_stored_as_cents_times_two_greater_than_constant()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.PriceAsCents * 2 > 5m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_price_stored_as_cents_greater_than_parameter_compares_provider_values()
    {
        var value = 2.5m;

        return AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.PriceAsCents > value).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_price_stored_as_cents_greater_than_computed_value()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.PriceAsCents > e.Id * e.Id * 0.5m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_price_stored_as_cents_equal_to_nullable_unconverted_column()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.PriceAsCents == e.UnconvertedNullableDecimal).Select(e => e.Id));

    [Fact]
    public virtual Task Where_coalesce_of_price_stored_as_cents_and_computed_price()
        // The sum is a price and not a number of cents, which the stored price that it stands in for is.
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>()
                .Where(e => (e.NullablePriceAsCents ?? (e.PriceAsCents + e.PriceAsCents)) > 5m).Select(e => e.Id));

    [Fact]
    public virtual Task Where_conditional_of_price_stored_as_cents_and_computed_price()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>()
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

                await context.Set<OperationsEntity>().Where(e => e.Id == 1)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.PriceAsCents, e => e.PriceAsCents + e.PriceAsCents));

                Assert.Equal(2.5m, await context.Set<OperationsEntity>().Where(e => e.Id == 1).Select(e => e.PriceAsCents).SingleAsync());
            });
    }

    [Fact]
    public virtual Task Where_code_stored_in_lower_case_StartsWith()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.CodeAsLowerCase.StartsWith("N2") || e.CodeAsLowerCase.Contains("N3")).Select(e => e.Id));

    [Fact]
    public virtual Task Where_code_stored_in_lower_case_equal_to_constant_compares_provider_values()
        => AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.CodeAsLowerCase == "N300").Select(e => e.Id));

    public abstract class ConvertedValuesOperationsQueryFixtureBase : QueryFixtureBase<OperationsContext>
    {
        private OperationsData _expectedData;

        protected override string StoreName
            => "ConvertedValuesOperationsQueryTest";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
            => modelBuilder.Entity<OperationsEntity>(
                b =>
                {
                    b.Property(e => e.Id).ValueGeneratedNever();
                    b.Property(e => e.EnumAsString).HasConversion<string>();
                    b.Property(e => e.IntAsString).HasConversion<string>();
                    b.Property(e => e.DecimalAsString).HasConversion<string>().HasPrecision(30, 5);
                    b.Property(e => e.DateTimeAsTicks).HasConversion<DateTimeToTicksConverter>();
                    b.Property(e => e.DateTimeAsString).HasConversion<string>();
                    b.Property(e => e.TimeSpanAsTicks).HasConversion<TimeSpanToTicksConverter>();
                    b.Property(e => e.TimeOnlyAsTicks).HasConversion<TimeOnlyToTicksConverter>();
                    b.Property(e => e.Wrapped).HasConversion(v => v.Value, v => new WrappedNumber(v));
                    b.Property(e => e.NullableWrapped).HasConversion(new ValueConverter<WrappedNumber, int>(v => v.Value, v => new WrappedNumber(v)));
                    b.Property(e => e.WrappedText).HasConversion(v => v.AsText(), v => new WrappedText(v));
                    b.Property(e => e.NullableWrappedText).HasConversion(v => v.AsText(), v => new WrappedText(v));
                    b.Property(e => e.WrappedByMethod).HasConversion(v => WrappedNumber.ToNumber(v), v => new WrappedNumber(v));
                    b.Property(e => e.EnumAsItsText).HasConversion(v => v.ToString(), v => Enum.Parse<OperationsEnum>(v));
                    b.PrimitiveCollection(e => e.WrappedList).ElementType().HasConversion<WrappedNumberConverter>();
                    b.ComplexProperty(
                        e => e.Details, d =>
                        {
                            d.ToJson();
                            d.Property(e => e.Wrapped).HasConversion(v => v.Value, v => new WrappedNumber(v));
                        });
                    b.Property(e => e.PriceAsCents).HasConversion(
                        new ValueConverter<decimal, long>(
                            v => (long)(v * 100m),
                            v => v / 100m,
                            mappingHints: null,
                            providerValueSemantics: new ProviderValueSemantics(
                                preservesEquality: true,
                                preservesOrder: true,
                                new ProviderValueExpressionFormat<decimal, long>(v => v / 100m, v => (long)(v * 100m)))));
                    b.Property(e => e.NullablePriceAsCents).HasConversion(
                        new ValueConverter<decimal, long>(
                            v => (long)(v * 100m),
                            v => v / 100m,
                            mappingHints: null,
                            providerValueSemantics: new ProviderValueSemantics(
                                preservesEquality: true,
                                preservesOrder: true,
                                new ProviderValueExpressionFormat<decimal, long>(v => v / 100m, v => (long)(v * 100m)))));
                    b.Property(e => e.UnconvertedNullableDecimal).HasPrecision(18, 2);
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

        protected override bool ShouldLogCategory(string logCategory)
            => logCategory == DbLoggerCategory.Query.Name;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => base.AddOptions(builder).ConfigureWarnings(
                w => w.Log(CoreEventId.ProviderValueUsedInQueryWarning));

        protected override Task SeedAsync(OperationsContext context)
        {
            context.AddRange(new OperationsData().Entities);
            return context.SaveChangesAsync();
        }

        public override ISetSource GetExpectedData()
            => _expectedData ??= new OperationsData();

        public override IReadOnlyDictionary<Type, object> EntitySorters { get; } = new Dictionary<Type, Func<object, object>>
        {
            { typeof(OperationsEntity), e => ((OperationsEntity)e)?.Id }
        }.ToDictionary(e => e.Key, e => (object)e.Value);

        public override IReadOnlyDictionary<Type, object> EntityAsserters { get; } = new Dictionary<Type, Action<object, object>>
        {
            { typeof(OperationsEntity), (e, a) => Assert.Equal(((OperationsEntity)e)?.Id, ((OperationsEntity)a)?.Id) }
        }.ToDictionary(e => e.Key, e => (object)e.Value);
    }

    public class OperationsContext(DbContextOptions options) : PoolableDbContext(options);

    // The names are deliberately not in the order of the values.
    public enum OperationsEnum
    {
        Zulu = 0,
        Alpha = 1,
        Mike = 2,
        Bravo = 10
    }

    public readonly record struct WrappedNumber(int Value)
    {
        public int Half
            => Value / 2;

        public static int ToNumber(WrappedNumber wrapped)
            => wrapped.Value;
    }

    public class WrappedNumberConverter() : ValueConverter<WrappedNumber, int>(v => v.Value, v => new WrappedNumber(v));

    public class OperationsDetails
    {
        public WrappedNumber Wrapped { get; set; }
    }

    public class WrappedText(string text)
    {
        private readonly string _text = text;

        public string AsText()
            => _text;
    }

    public class OperationsEntity
    {
        public int Id { get; set; }
        public int Group { get; set; }
        public OperationsEnum EnumAsString { get; set; }
        public int IntAsString { get; set; }
        public decimal DecimalAsString { get; set; }
        public DateTime DateTimeAsTicks { get; set; }
        public DateTime DateTimeAsString { get; set; }
        public TimeSpan TimeSpanAsTicks { get; set; }
        public TimeOnly TimeOnlyAsTicks { get; set; }
        public WrappedNumber Wrapped { get; set; }
        public WrappedNumber? NullableWrapped { get; set; }
        public WrappedText WrappedText { get; set; }
        public WrappedText NullableWrappedText { get; set; }
        public WrappedNumber WrappedByMethod { get; set; }
        public OperationsEnum EnumAsItsText { get; set; }
        public List<WrappedNumber> WrappedList { get; set; }
        public OperationsDetails Details { get; set; }
        public decimal PriceAsCents { get; set; }
        public decimal? NullablePriceAsCents { get; set; }
        public decimal? UnconvertedNullableDecimal { get; set; }
        public string CodeAsLowerCase { get; set; }
    }

    public class OperationsData : ISetSource
    {
        public IReadOnlyList<OperationsEntity> Entities { get; } =
        [
            Create(1, 1, OperationsEnum.Zulu, 9, 10.00m, 2021),
            Create(2, 1, OperationsEnum.Alpha, 10, 9m, 2022),
            Create(3, 1, OperationsEnum.Mike, 100, 2.125m, 2023),
            Create(4, 2, OperationsEnum.Bravo, -5, 1234567890.5m, 1999),
            Create(5, 2, OperationsEnum.Alpha, 256, -3m, 2090),
            Create(6, 2, OperationsEnum.Mike, 7, 10.0m, 987)
        ];

        public IQueryable<TEntity> Set<TEntity>()
            where TEntity : class
            => typeof(TEntity) == typeof(OperationsEntity)
                ? (IQueryable<TEntity>)Entities.AsQueryable()
                : throw new InvalidOperationException("Invalid entity type: " + typeof(TEntity));

        private static OperationsEntity Create(int id, int group, OperationsEnum enumValue, int intValue, decimal decimalValue, int year)
            => new()
            {
                Id = id,
                Group = group,
                EnumAsString = enumValue,
                IntAsString = intValue,
                DecimalAsString = decimalValue,
                DateTimeAsTicks = new DateTime(year, id + 2, 4, 5, 6, 7 * id).AddTicks(id * 1234567),
                DateTimeAsString = new DateTime(year, id + 2, 4, 5, 6, 7 * id),
                TimeSpanAsTicks = new TimeSpan(id % 3, id, 30, 15).Add(TimeSpan.FromTicks(id)),
                TimeOnlyAsTicks = new TimeOnly(id * 2, 30, 15).Add(TimeSpan.FromTicks(id * 7)),
                Wrapped = new WrappedNumber(id * 100),
                NullableWrapped = id % 2 == 0 ? null : new WrappedNumber(id * 100),
                WrappedText = new WrappedText("N" + id * 100),
                NullableWrappedText = id % 2 == 0 ? null : new WrappedText("N" + id * 100),
                WrappedByMethod = new WrappedNumber(id % 3 * 10),
                EnumAsItsText = enumValue,
                WrappedList = [new WrappedNumber(id), new WrappedNumber(1000 - id * 200)],
                Details = new OperationsDetails { Wrapped = new WrappedNumber(700 - id * 100) },
                PriceAsCents = id * 1.25m,
                NullablePriceAsCents = id % 2 == 0 ? null : id * 1.25m,
                UnconvertedNullableDecimal = id % 3 == 0 ? null : id == 1 ? 1.25m : 99m,
                CodeAsLowerCase = "N" + id * 100
            };
    }
}
