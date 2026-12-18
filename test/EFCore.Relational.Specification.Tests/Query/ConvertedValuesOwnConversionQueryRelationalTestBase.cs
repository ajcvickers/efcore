// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

public abstract class ConvertedValuesOwnConversionQueryRelationalTestBase<TFixture>(TFixture fixture) : QueryTestBase<TFixture>(fixture)
    where TFixture : ConvertedValuesOwnConversionQueryRelationalTestBase<TFixture>.ConvertedValuesOwnConversionQueryFixtureBase, new()
{
    [Fact]
    public virtual Task Where_DateTime_as_ticks_Ticks_is_the_provider_value()
    {
        var value = new DateTime(2022, 1, 1).Ticks;

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.DateTimeAsTicks.Ticks > value).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_TimeSpan_as_ticks_Ticks_greater_than_constant()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => e.TimeSpanAsTicks.Ticks > TimeSpan.TicksPerDay).Select(e => e.Id));

    [Fact]
    public virtual Task Where_wrapper_member_is_the_provider_value()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Wrapped.Value > 300).Select(e => e.Id));

    [Fact]
    public virtual Task OrderBy_wrapper_member()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().OrderByDescending(e => e.Wrapped.Value).Select(e => e.Id), assertOrder: true);

    [Fact]
    public virtual Task Select_wrapper_member_plus_constant()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().OrderBy(e => e.Id).Select(e => e.Wrapped.Value + 1), assertOrder: true);

    [Fact]
    public virtual Task Where_nullable_wrapper_member()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => e.NullableWrapped.Value.Value > 300).Select(e => e.Id),
            ss => ss.Set<OwnConversionEntity>().Where(e => e.NullableWrapped != null && e.NullableWrapped.Value.Value > 300).Select(e => e.Id));

    [Fact]
    public virtual Task Where_wrapper_method_is_the_provider_value()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.WrappedText.AsText().StartsWith("N3")).Select(e => e.Id));

    [Fact]
    public virtual async Task Select_wrapper_member()
    {
        await AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().OrderBy(e => e.Id).Select(e => e.Wrapped.Value), assertOrder: true);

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

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => values.Contains(e.Wrapped.Value)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_wrapper_member_equal_to_member_of_parameter()
    {
        var value = new WrappedNumber(300);

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Wrapped.Value == value.Value).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_wrapper_member_equal_to_member_of_other_wrapper()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => e.Wrapped.Value == e.NullableWrapped.Value.Value).Select(e => e.Id),
            ss => ss.Set<OwnConversionEntity>()
                .Where(e => e.NullableWrapped != null && e.Wrapped.Value == e.NullableWrapped.Value.Value).Select(e => e.Id));

    [Fact]
    public virtual Task Max_wrapper_member()
        => AssertMax(async: true, ss => ss.Set<OwnConversionEntity>().Select(e => e.Wrapped.Value));

    [Fact]
    public virtual Task GroupBy_static_method_Max_wrapper_member()
        => AssertQuery(
            ss => ss.Set<OwnConversionEntity>()
                .GroupBy(e => WrappedNumber.ToNumber(e.WrappedByMethod))
                .Select(g => new { g.Key, Max = g.Max(e => e.Wrapped.Value) }),
            elementSorter: e => e.Key);

    [Fact]
    public virtual Task Join_on_wrapper_member()
        => AssertQuery(
            ss => from e in ss.Set<OwnConversionEntity>()
                  join o in ss.Set<OwnConversionEntity>() on e.Wrapped.Value equals o.Id * 200
                  select new { e.Id, Other = o.Id },
            elementSorter: e => e.Id);

    [Fact]
    public virtual Task Where_static_method_is_the_provider_value()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => WrappedNumber.ToNumber(e.WrappedByMethod) > 10).Select(e => e.Id));

    [Fact]
    public virtual Task Where_method_of_wrapper_method_result()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => e.WrappedText.AsText().Substring(1) == "300").Select(e => e.Id));

    [Fact]
    public virtual Task Where_nullable_wrapper_method_is_null()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => e.NullableWrappedText.AsText() == null).Select(e => e.Id),
            ss => ss.Set<OwnConversionEntity>().Where(e => e.NullableWrappedText == null).Select(e => e.Id));

    [Fact]
    public virtual Task Where_wrapper_member_in_complex_type_as_json()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Details.Wrapped.Value > 300).Select(e => e.Id));

    [Fact]
    public virtual Task Where_wrapper_member_in_primitive_collection()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.WrappedList.Any(w => w.Value > 300)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_ToString_of_enum_that_is_its_own_text_conversion()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.EnumAsItsText.ToString() == "Mike").Select(e => e.Id));

    // Only the conversion itself is the provider value: another member of the wrapper is not something the database holds.
    [Fact]
    public virtual Task Where_wrapper_member_that_is_not_the_conversion()
        => AssertTranslationFailed(
            () => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Wrapped.Half > 100).Select(e => e.Id)));

    [Fact]
    public virtual Task ExecuteUpdate_sets_unconverted_column_to_wrapper_member()
        => TestHelpers.ExecuteWithStrategyInTransactionAsync(
            Fixture.CreateContext,
            (facade, transaction) => facade.UseTransaction(transaction.GetDbTransaction()),
            async context =>
            {
                await context.Set<OwnConversionEntity>().Where(e => e.Id == 3)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.Group, e => e.Wrapped.Value));

                Assert.Equal(300, await context.Set<OwnConversionEntity>().Where(e => e.Id == 3).Select(e => e.Group).SingleAsync());
            });

    [Fact]
    public virtual Task Issue_27103_Sum_of_Ticks_of_TimeSpan_as_long()
        => AssertSum(async: true, ss => ss.Set<OwnConversionEntity>().Select(e => e.Duration.Ticks));

    [Fact]
    public virtual Task Issue_21279_value_object_member_Contains()
    {
        var search = "30";

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Title.Value.Contains(search)).Select(e => e.Id));
    }

    [Fact]
    public virtual async Task Issue_24232_Like_on_value_object_member()
    {
        using var context = CreateContext();
        var ids = await context.Set<OwnConversionEntity>().Where(e => EF.Functions.Like(e.Title.Value, "T3%")).Select(e => e.Id).ToListAsync();

        Assert.Equal([3], ids);
    }

    [Fact]
    public virtual Task Issue_30197_value_object_member_equal_to_parameter_of_underlying_type()
    {
        var title = "T200";

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Title.Value == title).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Issue_31172_struct_member_equal_to_constant()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Sku.Value == "N300").Select(e => e.Id));

    [Fact]
    public virtual Task Issue_31445_struct_member_StartsWith()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Sku.Value.StartsWith("N3")).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_31994_value_object_member_Contains_member_of_parameter()
    {
        var search = new Title("20");

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Title.Value.Contains(search.Value)).Select(e => e.Id));
    }

    // ToString is what the converter stores, so it is the column.
    [Fact]
    public virtual Task Issue_33827_ToString_of_struct_as_string_Contains()
    {
        var search = "r3@";

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Email.ToString().Contains(search)).Select(e => e.Id));
    }

    // ToString is what the converter stores, so it is the column.
    [Fact]
    public virtual Task Issue_37202_ToString_of_Version_as_string_Contains()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Version.ToString().Contains("1.0")).Select(e => e.Id));

    [Fact]
    public virtual Task Where_composed_converter_member_equal_to_constant()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Composed.Kind == OwnConversionEnum.Mike).Select(e => e.Id));

    // The member is the enum that the first converter makes, which is stored as the number that the second one makes of it.
    [Fact]
    public virtual Task Where_composed_converter_member_greater_than_constant()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Composed.Kind > OwnConversionEnum.Alpha).Select(e => e.Id));

    [Fact]
    public virtual Task Where_composed_converter_member_equal_to_parameter()
    {
        var kind = OwnConversionEnum.Alpha;

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Composed.Kind == kind).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Select_composed_converter_member()
        => AssertQuery(ss => ss.Set<OwnConversionEntity>().Select(e => new { e.Id, e.Composed.Kind }), elementSorter: e => e.Id);

    [Fact]
    public virtual Task OrderBy_composed_converter_member()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().OrderBy(e => e.Composed.Kind).ThenBy(e => e.Id).Select(e => e.Id), assertOrder: true);

    // A user-defined conversion operator is not the converter's conversion, whatever it does: EF cannot see into it, so it is a cast,
    // which the database drops where the two types are stored alike, as they are here.
    [Fact]
    public virtual async Task Like_on_value_object_with_implicit_operator()
    {
        using var context = CreateContext();
        var ids = await context.Set<OwnConversionEntity>().Where(e => EF.Functions.Like(e.Title, "T3%")).Select(e => e.Id).ToListAsync();

        Assert.Equal([3], ids);
    }

    [Fact]
    public virtual Task Value_object_with_implicit_operator_equal_to_parameter_of_underlying_type()
    {
        var title = "T200";

        return AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Title == title).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Struct_with_explicit_operator_StartsWith()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => ((string)e.Sku).StartsWith("N3")).Select(e => e.Id));

    [Fact]
    public virtual Task Where_composed_nullable_converter_member_equal_to_constant()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => e.ComposedNullable.Kind == OwnConversionEnum.Alpha).Select(e => e.Id));

    [Fact]
    public virtual Task Where_composed_nullable_converter_member_greater_than_constant()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => e.ComposedNullable.Kind > OwnConversionEnum.Alpha).Select(e => e.Id));

    // The text of an enum is what its own translator makes of it, and only where there is none is it the conversion.
    [Fact]
    public virtual Task Where_enum_as_text_ToString_StartsWith()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.EnumAsText.ToString().StartsWith("A")).Select(e => e.Id));

    // What the database computes from a column is not the column: the trim is the translator's, and is not dropped because the
    // converter's own conversion is a trim.
    [Fact]
    public virtual Task Where_member_of_computed_value_of_converted_column_is_not_the_conversion()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Trimmed.Substring(1).Trim() == "bc").Select(e => e.Id));

    [Fact]
    public virtual async Task Select_member_of_computed_value_of_converted_column_is_not_the_conversion()
    {
        using var context = Fixture.CreateContext();

        var values = await context.Set<OwnConversionEntity>().Select(e => e.Trimmed.Substring(1).Trim()).ToListAsync();

        Assert.All(values, v => Assert.Equal("bc", v));
    }

    // A conversion that keeps the type is translated as it was: what is read back can be more than the inverse of what is written.
    [Fact]
    public virtual async Task Select_conversion_that_keeps_the_type_reads_the_value_as_the_converter_does()
    {
        using var context = Fixture.CreateContext();

        var values = await context.Set<OwnConversionEntity>().Select(e => e.Utc.ToUniversalTime()).ToListAsync();

        Assert.All(values, v => Assert.Equal(DateTimeKind.Utc, v.Kind));
    }

    [Fact]
    public virtual Task Where_conversion_that_keeps_the_type_is_translated()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.Trimmed.Trim() == "a bc").Select(e => e.Id));

    [Fact]
    public virtual Task Where_wrapper_member_of_converter_that_ignores_the_context()
        => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.WrappedIgnoringContext.Value > 300).Select(e => e.Id));

    // A conversion that depends on the context is not the same as the member, which is what the query asks for.
    [Fact]
    public virtual Task Where_wrapper_member_of_converter_that_uses_the_context()
        => AssertTranslationFailed(
            () => AssertQueryScalar(ss => ss.Set<OwnConversionEntity>().Where(e => e.WrappedUsingContext.Value > 300).Select(e => e.Id)));

    // The enum is stored as its name, which does not order like the enum: the comparison is of the enums.
    [Fact]
    public virtual Task Where_composed_converter_member_greater_than_constant_when_stored_as_text()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().Where(e => e.ComposedText.Kind > OwnConversionEnum.Alpha).Select(e => e.Id));

    [Fact]
    public virtual Task OrderBy_composed_converter_member_when_stored_as_text()
        => AssertQueryScalar(
            ss => ss.Set<OwnConversionEntity>().OrderBy(e => e.ComposedText.Kind).ThenBy(e => e.Id).Select(e => e.Id),
            assertOrder: true);

    // The second converter turns a null into a value, so the member is not what the first makes of the stored value.
    [Fact]
    public virtual Task Where_member_of_composed_converter_that_converts_nulls()
        => AssertTranslationFailed(
            () => AssertQueryScalar(
                ss => ss.Set<OwnConversionEntity>().Where(e => e.ComposedNullsConverted.Name == null).Select(e => e.Id)));

    // The two have the same type and are stored differently, and the type mapping of a conditional is that of one of them.
    [Fact]
    public virtual Task Where_member_of_conditional_of_wrappers_with_different_conversions()
        => AssertTranslationFailed(
            () => AssertQueryScalar(
                ss => ss.Set<OwnConversionEntity>().Where(e => (e.Id > 3 ? e.Wrapped : e.WrappedTimesTen).Value > 1500)
                    .Select(e => e.Id)));

    [Fact]
    public virtual Task Select_composed_converter_member_twice()
        => AssertQuery(
            ss => ss.Set<OwnConversionEntity>().Select(e => new { e.Id, First = e.Composed.Kind, Second = e.Composed.Kind }),
            elementSorter: e => e.Id);

    [Fact]
    public virtual Task GroupBy_composed_converter_member()
        => AssertQuery(
            ss => ss.Set<OwnConversionEntity>().GroupBy(e => e.Composed.Kind).Select(g => new { g.Key, Count = g.Count() }),
            elementSorter: e => e.Key);

    [Fact]
    public virtual Task Distinct_composed_converter_member()
        => AssertQuery(ss => ss.Set<OwnConversionEntity>().Select(e => e.Composed.Kind).Distinct(), elementSorter: e => e);

    protected OwnConversionContext CreateContext()
        => Fixture.CreateContext();

    public abstract class ConvertedValuesOwnConversionQueryFixtureBase : QueryFixtureBase<OwnConversionContext>
    {
        private OwnConversionData _expectedData;

        protected override string StoreName
            => "ConvertedValuesOwnConversionQueryTest";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
            => modelBuilder.Entity<OwnConversionEntity>(
                b =>
                {
                    b.Property(e => e.Id).ValueGeneratedNever();
                    b.Property(e => e.DateTimeAsTicks).HasConversion<DateTimeToTicksConverter>();
                    b.Property(e => e.TimeSpanAsTicks).HasConversion<TimeSpanToTicksConverter>();
                    b.Property(e => e.Duration).HasConversion<long>();
                    b.Property(e => e.Composed).HasConversion(v => v.Kind, v => new WrappedKind(v));
                    b.Property(e => e.ComposedNullable).HasConversion(v => v.Kind, v => new WrappedNullableKind(v));
                    b.Property(e => e.EnumAsText).HasConversion<string>();
                    // What remains after the conversion of the first is one that does not keep the order of the enum, and one that
                    // converts nulls.
                    b.Property(e => e.ComposedText).HasConversion(
                        new ValueConverter<WrappedKind, OwnConversionEnum>(v => v.Kind, v => new WrappedKind(v))
                            .ComposeWith(new EnumToStringConverter<OwnConversionEnum>()));
                    b.Property(e => e.ComposedNullsConverted).HasConversion(
                        new ValueConverter<WrappedName, string>(v => v.Name, v => new WrappedName(v))
                            .ComposeWith(
                                new ValueConverter<string, string>(v => v ?? "<none>", v => v == "<none>" ? null : v, convertsNulls: true)));
                    b.Property(e => e.WrappedTimesTen).HasConversion(v => v.Value * 10, v => new WrappedNumber(v / 10));
                    b.Property(e => e.Trimmed).HasConversion(v => v.Trim(), v => v);
                    b.Property(e => e.Utc).HasConversion(v => v.ToUniversalTime(), v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
                    b.Property(e => e.WrappedIgnoringContext).HasConversion(
                        (v, context) => v.Value, (v, context) => new WrappedNumber(v));
                    b.Property(e => e.WrappedUsingContext).HasConversion(
                        (v, context) => context == null ? v.Value : -v.Value, (v, context) => new WrappedNumber(v));
                    b.Property(e => e.Title).HasConversion(v => v.Value, v => new Title(v));
                    b.Property(e => e.Sku).HasConversion(v => v.Value, v => new Sku(v));
                    b.Property(e => e.Email).HasConversion(v => v.ToString(), v => new Email(v));
                    b.Property(e => e.Version).HasConversion(v => v.ToString(), v => Version.Parse(v));
                    b.Property(e => e.Wrapped).HasConversion(v => v.Value, v => new WrappedNumber(v));
                    b.Property(e => e.NullableWrapped).HasConversion(new ValueConverter<WrappedNumber, int>(v => v.Value, v => new WrappedNumber(v)));
                    b.Property(e => e.WrappedText).HasConversion(v => v.AsText(), v => new WrappedText(v));
                    b.Property(e => e.NullableWrappedText).HasConversion(v => v.AsText(), v => new WrappedText(v));
                    b.Property(e => e.WrappedByMethod).HasConversion(v => WrappedNumber.ToNumber(v), v => new WrappedNumber(v));
                    b.Property(e => e.EnumAsItsText).HasConversion(v => v.ToString(), v => Enum.Parse<OwnConversionEnum>(v));
                    b.PrimitiveCollection(e => e.WrappedList).ElementType().HasConversion<WrappedNumberConverter>();
                    b.ComplexProperty(
                        e => e.Details, d =>
                        {
                            d.ToJson();
                            d.Property(e => e.Wrapped).HasConversion(v => v.Value, v => new WrappedNumber(v));
                        });
                });

        protected override bool ShouldLogCategory(string logCategory)
            => logCategory == DbLoggerCategory.Query.Name;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => base.AddOptions(builder).ConfigureWarnings(
                w => w.Log(CoreEventId.ProviderValueUsedInQueryWarning));

        protected override Task SeedAsync(OwnConversionContext context)
        {
            context.AddRange(new OwnConversionData().Entities);
            return context.SaveChangesAsync();
        }

        public override ISetSource GetExpectedData()
            => _expectedData ??= new OwnConversionData();

        public override IReadOnlyDictionary<Type, object> EntitySorters { get; } = new Dictionary<Type, Func<object, object>>
        {
            { typeof(OwnConversionEntity), e => ((OwnConversionEntity)e)?.Id }
        }.ToDictionary(e => e.Key, e => (object)e.Value);

        public override IReadOnlyDictionary<Type, object> EntityAsserters { get; } = new Dictionary<Type, Action<object, object>>
        {
            { typeof(OwnConversionEntity), (e, a) => Assert.Equal(((OwnConversionEntity)e)?.Id, ((OwnConversionEntity)a)?.Id) }
        }.ToDictionary(e => e.Key, e => (object)e.Value);
    }

    public class OwnConversionContext(DbContextOptions options) : PoolableDbContext(options);

    public enum OwnConversionEnum
    {
        Zulu = 0,
        Alpha = 1,
        Mike = 2,
        Bravo = 10
    }

    // The provider type is an enum, which is stored as a number: the two converters are composed.
    public readonly record struct WrappedKind(OwnConversionEnum Kind);

    public readonly record struct WrappedName(string Name);

    // The provider type is a nullable enum: a conversion to the enum is composed with the first, and then with the number.
    public readonly record struct WrappedNullableKind(OwnConversionEnum? Kind);

    public readonly record struct WrappedNumber(int Value)
    {
        public int Half
            => Value / 2;

        public static int ToNumber(WrappedNumber wrapped)
            => wrapped.Value;
    }

    public class WrappedNumberConverter() : ValueConverter<WrappedNumber, int>(v => v.Value, v => new WrappedNumber(v));

    public class OwnConversionDetails
    {
        public WrappedNumber Wrapped { get; set; }
    }

    public class WrappedText(string text)
    {
        private readonly string _text = text;

        public string AsText()
            => _text;
    }

    public record Title(string Value)
    {
        public static implicit operator string(Title title)
            => title.Value;
    }

    public readonly record struct Sku(string Value)
    {
        public static explicit operator string(Sku sku)
            => sku.Value;
    }

    public readonly record struct Email
    {
        private readonly string _email;

        public Email(string email)
            => _email = email;

        public override string ToString()
            => _email;
    }

    public class OwnConversionEntity
    {
        public int Id { get; set; }
        public int Group { get; set; }
        public DateTime DateTimeAsTicks { get; set; }
        public TimeSpan TimeSpanAsTicks { get; set; }
        public TimeSpan Duration { get; set; }
        public WrappedKind Composed { get; set; }
        public WrappedNullableKind ComposedNullable { get; set; }
        public OwnConversionEnum EnumAsText { get; set; }
        public WrappedKind ComposedText { get; set; }
        public WrappedName ComposedNullsConverted { get; set; }
        public WrappedNumber WrappedTimesTen { get; set; }
        public string Trimmed { get; set; }
        public DateTime Utc { get; set; }
        public WrappedNumber WrappedIgnoringContext { get; set; }
        public WrappedNumber WrappedUsingContext { get; set; }
        public Title Title { get; set; }
        public Sku Sku { get; set; }
        public Email Email { get; set; }
        public Version Version { get; set; }
        public WrappedNumber Wrapped { get; set; }
        public WrappedNumber? NullableWrapped { get; set; }
        public WrappedText WrappedText { get; set; }
        public WrappedText NullableWrappedText { get; set; }
        public WrappedNumber WrappedByMethod { get; set; }
        public OwnConversionEnum EnumAsItsText { get; set; }
        public List<WrappedNumber> WrappedList { get; set; }
        public OwnConversionDetails Details { get; set; }
    }

    public class OwnConversionData : ISetSource
    {
        public IReadOnlyList<OwnConversionEntity> Entities { get; } =
        [
            Create(1, 1, OwnConversionEnum.Zulu, 2021),
            Create(2, 1, OwnConversionEnum.Alpha, 2022),
            Create(3, 1, OwnConversionEnum.Mike, 2023),
            Create(4, 2, OwnConversionEnum.Bravo, 1999),
            Create(5, 2, OwnConversionEnum.Alpha, 2090),
            Create(6, 2, OwnConversionEnum.Mike, 987)
        ];

        public IQueryable<TEntity> Set<TEntity>()
            where TEntity : class
            => typeof(TEntity) == typeof(OwnConversionEntity)
                ? (IQueryable<TEntity>)Entities.AsQueryable()
                : throw new InvalidOperationException("Invalid entity type: " + typeof(TEntity));

        private static OwnConversionEntity Create(int id, int group, OwnConversionEnum enumValue, int year)
            => new()
            {
                Id = id,
                Group = group,
                DateTimeAsTicks = new DateTime(year, id + 2, 4, 5, 6, 7 * id).AddTicks(id * 1234567),
                TimeSpanAsTicks = new TimeSpan(id % 3, id, 30, 15).Add(TimeSpan.FromTicks(id)),
                Duration = TimeSpan.FromMinutes(id * 90),
                Composed = new WrappedKind(enumValue),
                ComposedNullable = new WrappedNullableKind(enumValue),
                EnumAsText = enumValue,
                ComposedText = new WrappedKind(enumValue),
                ComposedNullsConverted = new WrappedName(id % 2 == 0 ? null : "N" + id),
                WrappedTimesTen = new WrappedNumber(id * 1000),
                Trimmed = "a bc",
                Utc = new DateTime(2020, 1, 1, 10, 0, 0, DateTimeKind.Utc),
                WrappedIgnoringContext = new WrappedNumber(id * 100),
                WrappedUsingContext = new WrappedNumber(id * 100),
                Title = new Title("T" + id * 100),
                Sku = new Sku("N" + id * 100),
                Email = new Email($"user{id}@example.com"),
                Version = new Version(id % 2, 0, id),
                Wrapped = new WrappedNumber(id * 100),
                NullableWrapped = id % 2 == 0 ? null : new WrappedNumber(id * 100),
                WrappedText = new WrappedText("N" + id * 100),
                NullableWrappedText = id % 2 == 0 ? null : new WrappedText("N" + id * 100),
                WrappedByMethod = new WrappedNumber(id % 3 * 10),
                EnumAsItsText = enumValue,
                WrappedList = [new WrappedNumber(id), new WrappedNumber(1000 - id * 200)],
                Details = new OwnConversionDetails { Wrapped = new WrappedNumber(700 - id * 100) }
            };
    }
}
