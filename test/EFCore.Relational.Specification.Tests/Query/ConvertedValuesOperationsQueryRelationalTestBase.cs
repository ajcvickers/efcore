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

    protected OperationsContext CreateContext()
        => Fixture.CreateContext();

    [Fact]
    public virtual async Task Where_sum_of_TimeSpans_as_ticks_adds_provider_values()
    {
        await AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.TimeSpanAsTicks + e.TimeSpanAsTicks > new TimeSpan(30, 0, 0)).Select(e => e.Id));

        // The sum of the numbers of ticks is the number of ticks of the sum.
        Assert.DoesNotContain(Fixture.ListLoggerFactory.Log, l => l.Id == CoreEventId.ProviderValueUsedInQueryWarning);
    }

    // The text has no days where there are none, and starts with a minus for a negative value, so it does not sort like the value.
    [Fact]
    public virtual Task Where_TimeSpan_as_string_less_than_parameter()
    {
        var value = TimeSpan.FromHours(23);

        return AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.TimeSpanAsString < value).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_TimeSpan_as_string_greater_than_or_equal_to_constant()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.TimeSpanAsString >= new TimeSpan(1, 0, 0, 0)).Select(e => e.Id));

    [Fact]
    public virtual Task OrderBy_TimeSpan_as_string()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().OrderBy(e => e.TimeSpanAsString).Select(e => e.Id), assertOrder: true);

    [Fact]
    public virtual Task Max_TimeSpan_as_string()
        => AssertMax(async: true, ss => ss.Set<OperationsEntity>().Select(e => e.TimeSpanAsString));

    [Fact]
    public virtual async Task Where_TimeSpan_as_string_equal_to_parameter_compares_provider_values()
    {
        var value = TimeSpan.FromDays(1);

        await AssertQueryScalar(ss => ss.Set<OperationsEntity>().Where(e => e.TimeSpanAsString == value).Select(e => e.Id));

        Assert.DoesNotContain(
            Fixture.ListLoggerFactory.Log,
            l => l.Id == CoreEventId.ProviderValueConvertedInQuery || l.Id == CoreEventId.ProviderValueUsedInQueryWarning);
    }

    [Fact]
    public virtual Task Where_conditional_of_bools_as_string()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.Id > 3 ? e.BoolAsString : e.OtherBoolAsString).Select(e => e.Id));

    [Fact]
    public virtual Task Where_coalesce_of_bools_as_string()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>().Where(e => e.NullableBoolAsString ?? e.OtherBoolAsString).Select(e => e.Id));

    [Fact]
    public virtual Task Where_subquery_for_bool_as_string()
        => AssertQueryScalar(
            ss => ss.Set<OperationsEntity>()
                .Where(e => ss.Set<OperationsEntity>().Where(o => o.Id == e.Id).Select(o => o.BoolAsString).First()).Select(e => e.Id));

    [Fact]
    public virtual async Task ExecuteUpdate_sets_enum_stored_as_number_to_enum_as_string()
    {
        using var context = Fixture.CreateContext();

        // The transaction is not committed, so the row stays as it was for the other tests.
        await context.Database.CreateExecutionStrategy().ExecuteAsync(
            async () =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync();

                await context.Set<OperationsEntity>().Where(e => e.Id == 2)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.EnumAsNumber, e => e.EnumAsString));

                Assert.Equal(OperationsEnum.Alpha, await context.Set<OperationsEntity>().Where(e => e.Id == 2).Select(e => e.EnumAsNumber).SingleAsync());
            });
    }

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
                    b.Property(e => e.TimeSpanAsString).HasConversion<string>();
                    b.Property(e => e.TimeOnlyAsTicks).HasConversion<TimeOnlyToTicksConverter>();
                    b.Property(e => e.BoolAsString).HasConversion(new BoolToStringConverter("No", "Yes"));
                    b.Property(e => e.NullableBoolAsString).HasConversion(new BoolToStringConverter("No", "Yes"));
                    b.Property(e => e.OtherBoolAsString).HasConversion(new BoolToStringConverter("No", "Yes"));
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
        public TimeSpan TimeSpanAsString { get; set; }
        public TimeOnly TimeOnlyAsTicks { get; set; }
        public bool BoolAsString { get; set; }
        public bool OtherBoolAsString { get; set; }
        public bool? NullableBoolAsString { get; set; }
        public OperationsEnum EnumAsNumber { get; set; }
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
                TimeSpanAsString = TimeSpan.FromHours(id switch { 1 => 22.5, 2 => 24, 3 => -1, 4 => -30, 5 => 240, _ => 2 }),
                TimeOnlyAsTicks = new TimeOnly(id * 2, 30, 15).Add(TimeSpan.FromTicks(id * 7)),
                BoolAsString = id % 2 == 0,
                OtherBoolAsString = id < 3,
                NullableBoolAsString = id < 3 ? null : id % 2 == 0
            };
    }
}
