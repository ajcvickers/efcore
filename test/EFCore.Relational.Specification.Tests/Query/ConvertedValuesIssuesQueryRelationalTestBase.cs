// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

// Each test is the query of an issue linked from https://github.com/dotnet/efcore/issues/15979, and asserts what that query does
// now. A test for a query that is still not translated, or that still returns the wrong rows, says what is missing.
public abstract class ConvertedValuesIssuesQueryRelationalTestBase<TFixture>(TFixture fixture) : QueryTestBase<TFixture>(fixture)
    where TFixture : ConvertedValuesIssuesQueryRelationalTestBase<TFixture>.ConvertedValuesIssuesQueryFixtureBase, new()
{
    #region A shipped converter, and the value in a cast, a member, a method or an aggregate

    [Fact]
    public virtual Task Issue_15211_enum_as_string_ToString_StartsWith_parameter()
    {
        var search = "A";

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Status.ToString().StartsWith(search)).Select(e => e.Id));
    }

    // Not fixed, and still wrong, with a warning: a combination of flags is stored as a list of names, which the converter gives no
    // format for, so the text is still what the bitwise AND is computed with.
    [Fact]
    public virtual async Task Issue_20094_flags_enum_as_string_HasFlag()
    {
        try
        {
            await AssertWrongResult(
                es => es.Where(e => e.Permissions.HasFlag(IssuePermissions.Write)).OrderBy(e => e.Id).Select(e => e.Id));
        }
        finally
        {
            AssertLogged(CoreEventId.ProviderValueUsedInQueryWarning);
        }
    }

    [Fact]
    public virtual Task Issue_21956_enum_as_string_cast_to_another_enum_in_projection()
        => AssertQuery(
            ss => ss.Set<IssuesEntity>().Select(e => new IssueDto { Id = e.Id, Status = (IssueStatusDto)e.Status }),
            elementSorter: e => e.Id,
            elementAsserter: (e, a) =>
            {
                Assert.Equal(e.Id, a.Id);
                Assert.Equal(e.Status, a.Status);
            });

    [Fact]
    public virtual Task Issue_27703_enum_as_string_cast_to_int_in_projection()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().OrderBy(e => e.Id).Select(e => (int)e.Status), assertOrder: true);

    [Fact]
    public virtual Task Issue_27103_Sum_of_Ticks_of_TimeSpan_as_long()
        => AssertSum(async: true, ss => ss.Set<IssuesEntity>().Select(e => e.Duration.Ticks));

    // Not fixed where the provider translates no Math.Abs of a decimal, whatever the decimal is stored as. A conversion from decimal
    // to double loses digits, so it has no format, and where the provider does translate it, it is the stored double that is used.
    [Fact]
    public virtual Task Issue_28461_Math_Abs_of_nullable_decimal_as_double()
    {
        var query = () => AssertQueryScalar(
            ss => ss.Set<IssuesEntity>().Where(e => Math.Abs(e.TotalNet ?? 0) > Math.Abs(e.TotalGross ?? 0)).Select(e => e.Id));

        return TranslatesMathAbsOfDecimal ? query() : AssertTranslationFailed(query);
    }

    protected virtual bool TranslatesMathAbsOfDecimal
        => false;

    [Fact]
    public virtual Task Issue_28461_Math_Abs_of_nullable_decimal_as_double_cast_to_double()
        => AssertQueryScalar(
            ss => ss.Set<IssuesEntity>()
                .Where(e => Math.Abs((double)(e.TotalNet ?? 0)) > Math.Abs((double)(e.TotalGross ?? 0))).Select(e => e.Id));

    #endregion

    #region A custom converter or a value object

    [Fact]
    public virtual Task Issue_11156_custom_type_as_DateTime_greater_than_parameter()
    {
        var instant = Instant.FromDateTimeUtc(new DateTime(2021, 1, 1));

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.SomeInstant > instant).Select(e => e.Id));
    }

    // The pattern is converted as the value would be. That is right for this converter, which puts text in front of the value.
    [Fact]
    public virtual Task Issue_11347_string_as_other_string_StartsWith_undeclared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.PrefixedUndeclared.StartsWith("x")).Select(e => e.Id));

    // Still wrong with no warning where the converter says nothing: the converted pattern is looked for in the stored text.
    [Fact]
    public virtual Task Issue_11347_string_as_other_string_Contains_undeclared()
        => AssertResultOfStoredValues(es => es.Where(e => e.PrefixedUndeclared.Contains("b1")).OrderBy(e => e.Id).Select(e => e.Id),
            IdsWithConvertedPatternInTheStoredText);

    // The rows where the database finds the converted pattern, "x:b1", in the stored text. The right row is 1.
    protected virtual int[] IdsWithConvertedPatternInTheStoredText
        => [];

    [Fact]
    public virtual Task Issue_11347_string_as_other_string_StartsWith_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.PrefixedDeclared.StartsWith("x")).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_11347_string_as_other_string_Contains_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.PrefixedDeclared.Contains("b1")).Select(e => e.Id));

    // A column with no converter is stored as text too, but not as the same text: it is converted to the form of the other.
    // Every row has the same value in both.
    [Fact]
    public virtual async Task Issue_11347_string_as_other_string_equal_to_unconverted_column_declared()
    {
        await AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.PrefixedDeclared == e.PlainText).Select(e => e.Id));

        AssertNotLogged(CoreEventId.ProviderValueUsedInQueryWarning);
    }

    [Fact]
    public virtual async Task Issue_11379_shadow_foreign_key_of_custom_type_equal_to_parameter()
    {
        var blogId = new BlogId(new Guid("00000000-0000-0000-0000-000000000002"));

        using var context = CreateContext();
        var posts = await context.Set<IssuePost>().Where(e => EF.Property<BlogId>(e, "BlogId") == blogId).ToListAsync();

        Assert.Equal([21, 22], posts.Select(e => e.Id).Order());
    }

    [Fact]
    public virtual async Task Issue_11379_load_collection_over_shadow_foreign_key_of_custom_type()
    {
        using var context = CreateContext();
        var blog = await context.Set<IssueBlog>().SingleAsync(e => e.Id == new BlogId(new Guid("00000000-0000-0000-0000-000000000001")));
        await context.Entry(blog).Collection(e => e.Posts).LoadAsync();

        Assert.Equal([11], blog.Posts.Select(e => e.Id));
    }

    [Fact]
    public virtual async Task Issue_12268_Like_on_set_as_json_cast_to_string()
    {
        using var context = CreateContext();
        var ids = await context.Set<IssuesEntity>()
            .Where(e => EF.Functions.Like((string)(object)e.AllowedTenants, "%\"b\"%")).Select(e => e.Id).ToListAsync();

        Assert.Equal([1, 3, 5], ids.Order());
    }

    // Not fixed: this is a query into a collection, which a primitive collection supports and a value converter does not.
    [Fact]
    public virtual Task Issue_12268_Contains_on_set_as_json()
        => AssertTranslationFailed(
            () => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.AllowedTenants.Contains("b")).Select(e => e.Id)));

    // The other side is the converter's own conversion from the provider, applied to a value that the database computes: that
    // value is what the column is compared with.
    [Fact]
    public virtual Task Issue_15646_custom_type_as_DateTime_greater_than_custom_type_made_from_database_value_declared()
        => AssertQueryScalar(
            ss => ss.Set<IssuesEntity>().Where(e => e.SomeInstantDeclared > Instant.FromDateTimeUtc(DateTime.UtcNow.AddDays(-2)))
                .Select(e => e.Id));

    [Fact]
    public virtual Task Issue_15646_custom_type_made_from_database_value_less_than_or_equal_to_custom_type_as_DateTime_declared()
        => AssertQueryScalar(
            ss => ss.Set<IssuesEntity>().Where(e => Instant.FromDateTimeUtc(DateTime.UtcNow.AddDays(-2)) <= e.SomeInstantDeclared)
                .Select(e => e.Id));

    // Not fixed where the converter says nothing: its conversion from the provider could read two values as one, and then
    // comparing what it is applied to with the column would be wrong.
    [Fact]
    public virtual Task Issue_15646_custom_type_as_DateTime_greater_than_custom_type_made_from_database_value_undeclared()
        => AssertTranslationFailed(
            () => AssertQueryScalar(
                ss => ss.Set<IssuesEntity>().Where(e => e.SomeInstant > Instant.FromDateTimeUtc(DateTime.UtcNow.AddDays(-2)))
                    .Select(e => e.Id)));

    // The conversion to the provider is the column, which is compared with what the database computes.
    [Fact]
    public virtual Task Issue_15646_custom_type_as_DateTime_converted_to_provider_greater_than_database_value()
        => AssertQueryScalar(
            ss => ss.Set<IssuesEntity>().Where(e => e.SomeInstant.ToDateTimeUtc() > DateTime.UtcNow.AddDays(-2)).Select(e => e.Id));

    // Not fixed: this is a query into a collection, which a primitive collection supports and a value converter does not.
    [Fact]
    public virtual Task Issue_17879_Contains_on_list_as_delimited_string()
        => AssertTranslationFailed(
            () => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Labels.Contains("b")).Select(e => e.Id)));

    [Fact]
    public virtual Task Issue_18817_custom_type_as_string_equal_to_parameter()
    {
        var period = new YearMonth(2023, 5);

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Period == period).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Issue_18817_custom_type_as_string_greater_than_parameter()
    {
        var period = new YearMonth(2021, 4);

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Period > period).Select(e => e.Id));
    }

    // Not fixed: the member is not what the converter stores, and a format gives the model value as a value that the database
    // holds, which a custom type is not. It would take a way to say what a member of the type is in terms of the provider value.
    [Fact]
    public virtual Task Issue_18817_member_of_custom_type_as_string()
        => AssertTranslationFailed(
            () => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Period.Year > 2021).Select(e => e.Id)));

    // The text is compared with the text of the current time. The rows are right for this format and this provider, which holds
    // a DateTime as text, and for no other reason.
    [Fact]
    public virtual Task Issue_19341_DateTime_as_custom_string_greater_than_Now_undeclared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.YearMonthUndeclared > DateTime.Now).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_19341_DateTime_as_custom_string_greater_than_Now_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.YearMonthDeclared > DateTime.Now).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_19341_DateTime_as_custom_string_Year_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.YearMonthDeclared.Year > 2021).Select(e => e.Id));

    // Not fixed: this is a query into a document, which a complex type mapped to JSON supports and a value converter does not.
    [Fact]
    public virtual Task Issue_20721_member_of_object_as_json()
        => AssertTranslationFailed(
            () => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Address.Street == "test").Select(e => e.Id)));

    [Fact]
    public virtual Task Issue_21279_value_object_member_Contains()
    {
        var search = "30";

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Title.Value.Contains(search)).Select(e => e.Id));
    }

    [Fact]
    public virtual async Task Issue_24232_Like_on_value_object_with_implicit_operator()
    {
        using var context = CreateContext();
        var ids = await context.Set<IssuesEntity>().Where(e => EF.Functions.Like(e.Title, "T3%")).Select(e => e.Id).ToListAsync();

        Assert.Equal([3], ids);
    }

    [Fact]
    public virtual async Task Issue_24232_Like_on_value_object_member()
    {
        using var context = CreateContext();
        var ids = await context.Set<IssuesEntity>().Where(e => EF.Functions.Like(e.Title.Value, "T3%")).Select(e => e.Id).ToListAsync();

        Assert.Equal([3], ids);
    }

    // Still wrong with no warning where the converter says nothing: the column is tested as the 0 or 1 that the converter writes.
    [Fact]
    public virtual Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_undeclared()
        => AssertWrongResult(es => es.Where(e => e.IsEligibleUndeclared).OrderBy(e => e.Id).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.IsEligibleDeclared).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_equal_to_true()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.IsEligibleDeclared == true).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_negated()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => !e.IsEligibleDeclared).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_conditions()
        => AssertQueryScalar(
            ss => ss.Set<IssuesEntity>()
                .Where(e => (e.IsEligibleDeclared && e.Id > 1) || (e.IsEligibleDeclared ? e.Id == 1 : e.Id == 2))
                .Select(e => e.Id));

    [Fact]
    public virtual Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_grouping_aggregates()
        => AssertQuery(
            ss => ss.Set<IssuesEntity>()
                .GroupBy(e => e.Id % 2)
                .Select(
                    g => new
                    {
                        g.Key,
                        Count = g.Count(e => e.IsEligibleDeclared),
                        Any = g.Any(e => e.IsEligibleDeclared),
                        All = g.All(e => e.IsEligibleDeclared)
                    }),
            elementSorter: e => e.Key);

    [Fact]
    public virtual async Task Issue_24727_bool_as_int_that_is_not_what_the_converter_writes_declared_in_All()
    {
        using var context = CreateContext();

        Assert.True(await context.Set<IssuesEntity>().Where(e => e.Id > 2).AllAsync(e => e.IsEligibleDeclared));
        Assert.False(await context.Set<IssuesEntity>().AllAsync(e => e.IsEligibleDeclared));
    }

    [Fact]
    public virtual Task Issue_30197_value_object_member_equal_to_parameter_of_underlying_type()
    {
        var title = "T200";

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Title.Value == title).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Issue_30197_value_object_with_implicit_operator_equal_to_parameter_of_underlying_type()
    {
        var title = "T200";

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Title == title).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Issue_31172_struct_member_equal_to_constant()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Sku.Value == "N300").Select(e => e.Id));

    [Fact]
    public virtual Task Issue_31445_struct_member_StartsWith()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Sku.Value.StartsWith("N3")).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_31445_struct_explicit_operator_StartsWith()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => ((string)e.Sku).StartsWith("N3")).Select(e => e.Id));

    // Still wrong with no warning where the converter says nothing: the date is taken of the number.
    [Fact]
    public virtual Task Issue_31817_Date_of_DateTime_as_custom_long_undeclared()
    {
        var from = new DateTime(2021, 4, 4);
        var to = new DateTime(2023, 5, 4);

        return AssertWrongResult(
            es => es.Where(e => e.PurchasedUndeclared.Date >= from && e.PurchasedUndeclared.Date <= to).OrderBy(e => e.Id).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Issue_31817_Date_of_DateTime_as_custom_long_declared()
    {
        var from = new DateTime(2021, 4, 4);
        var to = new DateTime(2023, 5, 4);

        return AssertQueryScalar(
            ss => ss.Set<IssuesEntity>().Where(e => e.PurchasedDeclared.Date >= from && e.PurchasedDeclared.Date <= to).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Issue_31994_value_object_member_Contains_member_of_parameter()
    {
        var search = new Title("20");

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Title.Value.Contains(search.Value)).Select(e => e.Id));
    }

    // Not fixed: the provider translates no AddHours of a DateTimeOffset, and the DateTimeOffset that the converter makes of a
    // DateTime that the database computes is the converter's conversion from the provider, which is not recognised.
    [Fact]
    public virtual async Task Issue_33190_ExecuteUpdate_DateTimeOffset_as_DateTime_AddHours()
    {
        using var context = CreateContext();
        await using var transaction = await context.Database.BeginTransactionAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => context.Set<IssuesEntity>().ExecuteUpdateAsync(s => s.SetProperty(e => e.When, e => e.When.AddHours(1))));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => context.Set<IssuesEntity>().ExecuteUpdateAsync(
                s => s.SetProperty(e => e.When, e => new DateTimeOffset(e.When.DateTime.AddHours(1)))));
    }

    [Fact]
    public virtual Task Issue_33190_DateTimeOffset_as_DateTime_member_AddHours()
    {
        var value = new DateTime(2023, 5, 4, 6, 0, 0);

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.When.DateTime.AddHours(1) > value).Select(e => e.Id));
    }

    // ToString is what the converter stores, so it is the column.
    [Fact]
    public virtual Task Issue_33827_ToString_of_struct_as_string_Contains()
    {
        var search = "r3@";

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Email.ToString().Contains(search)).Select(e => e.Id));
    }

    // A cast to object asks for the value as it is stored.
    [Fact]
    public virtual Task Issue_33827_struct_as_string_cast_to_object_Contains()
    {
        var search = "r3@";

        return AssertQueryScalar(
            ss => ss.Set<IssuesEntity>().Where(e => ((string)(object)e.Email).Contains(search)).Select(e => e.Id),
            ss => ss.Set<IssuesEntity>().Where(e => e.Email.ToString().Contains(search)).Select(e => e.Id));
    }

    // ToString is what the converter stores, so it is the column.
    [Fact]
    public virtual Task Issue_37202_ToString_of_Version_as_string_Contains()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.Version.ToString().Contains("1.0")).Select(e => e.Id));

    #endregion

    #region A custom converter that can say what its provider values are

    // Still wrong with no warning where the converter says nothing: the number is compared with the current time.
    [Fact]
    public virtual Task Issue_13910_DateTime_as_OADate_less_than_Now_undeclared()
        => AssertResultOfStoredValues(es => es.Where(e => e.OADateUndeclared < DateTime.Now).OrderBy(e => e.Id).Select(e => e.Id),
            IdsWithOADateLessThanNowInTheDatabase);

    // What the database makes of a number compared with the current time. The right rows are 1, 2, 3 and 6.
    protected virtual int[] IdsWithOADateLessThanNowInTheDatabase
        => [1, 2, 3, 4, 5, 6];

    [Fact]
    public virtual Task Issue_13910_DateTime_as_OADate_less_than_Now_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.OADateDeclared < DateTime.Now).Select(e => e.Id));

    // The text is compared with the text of the current time. The rows are right for this format and this provider, which holds
    // a DateTime as text, and for no other reason.
    [Fact]
    public virtual Task Issue_16639_DateTime_as_date_string_less_than_Now_undeclared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.DateTextUndeclared < DateTime.Now).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_16639_DateTime_as_date_string_less_than_Now_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.DateTextDeclared < DateTime.Now).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_16639_DateTime_as_ticks_less_than_Now()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.DateTimeAsTicks < DateTime.Now).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_33208_custom_ticks_converter_greater_than_parameter()
    {
        var value = new DateTime(2021, 1, 1);

        return AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.CustomTicks > value).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Issue_33208_custom_ticks_converter_less_than_UtcNow_and_Year()
        => AssertQueryScalar(
            ss => ss.Set<IssuesEntity>().Where(e => e.CustomTicks < DateTime.UtcNow && e.CustomTicks.Year > 2000).Select(e => e.Id));

    // Still wrong, with a warning: the converter says that its values do not sort like the dates, but the format that it gives
    // has `new DateTime(ticks)`, which no provider translates, so the stored numbers are compared.
    [Fact]
    public virtual async Task Issue_33208_negated_ticks_converter_greater_than_parameter()
    {
        var value = new DateTime(2021, 1, 1);

        await AssertWrongResult(es => es.Where(e => e.NegatedTicks > value).OrderBy(e => e.Id).Select(e => e.Id),
            1, 6);

        AssertLogged(CoreEventId.ProviderValueUsedInQueryWarning);
    }

    // Still wrong, with a warning, as for the comparison.
    [Fact]
    public virtual async Task Issue_33208_negated_ticks_converter_OrderBy()
    {
        await AssertWrongResult(es => es.OrderBy(e => e.NegatedTicks).Select(e => e.Id),
            5, 4, 3, 2, 1, 6);

        AssertLogged(CoreEventId.ProviderValueUsedInQueryWarning);
    }

    // Still wrong with no warning where the converters say nothing: the texts are compared.
    [Fact]
    public virtual Task Issue_35515_hex_string_equal_to_decimal_string_undeclared()
        => AssertWrongResult(es => es.Where(e => e.HexUndeclared == e.DecUndeclared).OrderBy(e => e.Id).Select(e => e.Id),
            1, 5, 6);

    // Still wrong, with a warning: the hexadecimal text has no format, so neither side is converted, and the texts are compared.
    [Fact]
    public virtual async Task Issue_35515_hex_string_equal_to_decimal_string_declared()
    {
        await AssertWrongResult(es => es.Where(e => e.HexDeclared == e.DecDeclared).OrderBy(e => e.Id).Select(e => e.Id),
            1, 5, 6);

        AssertLogged(CoreEventId.ProviderValueUsedInQueryWarning);
    }

    [Fact]
    public virtual Task Issue_35515_decimal_string_equal_to_int_column_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().Where(e => e.DecDeclared == e.Id + 9).Select(e => e.Id));

    [Fact]
    public virtual Task Issue_35515_decimal_string_minus_one_declared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().OrderBy(e => e.Id).Select(e => e.DecDeclared - 1), assertOrder: true);

    // The 1 is converted to text, and the rows are right only because this provider's database subtracts text as numbers.
    [Fact]
    public virtual Task Issue_35515_decimal_string_minus_one_undeclared()
        => AssertQueryScalar(ss => ss.Set<IssuesEntity>().OrderBy(e => e.Id).Select(e => e.DecUndeclared - 1), assertOrder: true);

    // Still wrong, with a warning: the converter has no format to give, and the text is what is added to.
    [Fact]
    public virtual async Task Issue_35515_hex_string_plus_zero_declared()
    {
        await AssertWrongResult(es => es.OrderBy(e => e.Id).Select(e => e.HexDeclared + 0),
            HexTextPlusZeroInTheDatabase);

        AssertLogged(CoreEventId.ProviderValueUsedInQueryWarning);
    }

    // Still wrong with no warning where the converter says nothing.
    [Fact]
    public virtual Task Issue_35515_hex_string_plus_zero_undeclared()
        => AssertWrongResult(es => es.OrderBy(e => e.Id).Select(e => e.HexUndeclared + 0),
            HexTextPlusZeroInTheDatabase);

    // What comes back where the database adds 0 to hexadecimal text.
    protected virtual int[] HexTextPlusZeroInTheDatabase
        => [10, 10, 0, 0, 9, 11];

    #endregion

    protected IssuesContext CreateContext()
        => Fixture.CreateContext();

    // For a query that still returns something else from the database than it does over the objects.
    protected async Task AssertWrongResult<TResult>(
        Func<IQueryable<IssuesEntity>, IQueryable<TResult>> query,
        params TResult[] fromDatabase)
    {
        using var context = CreateContext();
        var actual = await query(context.Set<IssuesEntity>()).ToListAsync();
        var expected = query(new IssuesData().Entities.AsQueryable()).ToList();

        Assert.Equal(fromDatabase, actual);
        Assert.NotEqual(expected, actual);
    }

    // For a query over stored values in the wrong form, whose rows depend on the database and can be the right ones by chance.
    protected async Task AssertResultOfStoredValues<TResult>(
        Func<IQueryable<IssuesEntity>, IQueryable<TResult>> query,
        params TResult[] fromDatabase)
    {
        using var context = CreateContext();

        Assert.Equal(fromDatabase, await query(context.Set<IssuesEntity>()).ToListAsync());
    }

    protected void AssertLogged(EventId eventId)
        => Assert.Contains(Fixture.ListLoggerFactory.Log, l => l.Id == eventId);

    protected void AssertNotLogged(EventId eventId)
        => Assert.DoesNotContain(Fixture.ListLoggerFactory.Log, l => l.Id == eventId);

    public abstract class ConvertedValuesIssuesQueryFixtureBase : QueryFixtureBase<IssuesContext>
    {
        private IssuesData _expectedData;

        protected override string StoreName
            => "ConvertedValuesIssuesQueryTest";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            modelBuilder.Entity<IssuesEntity>(b =>
            {
                b.Property(e => e.Id).ValueGeneratedNever();

                b.Property(e => e.Status).HasConversion<string>();
                b.Property(e => e.Permissions).HasConversion<string>();
                b.Property(e => e.Duration).HasConversion<long>();
                b.Property(e => e.TotalNet).HasConversion<double>();
                b.Property(e => e.TotalGross).HasConversion<double>();

                b.Property(e => e.SomeInstant).HasConversion(v => v.ToDateTimeUtc(), v => Instant.FromDateTimeUtc(v));
                b.Property(e => e.SomeInstantDeclared).HasConversion(
                    v => v.ToDateTimeUtc(),
                    v => Instant.FromDateTimeUtc(v),
                    new ProviderValueSemantics(preservesEquality: true, preservesOrder: true));
                b.Property(e => e.PrefixedUndeclared).HasConversion(v => "x:" + v, v => v.Substring(2));
                b.Property(e => e.PrefixedDeclared).HasConversion(
                    v => "x:" + v,
                    v => v.Substring(2),
                    new ProviderValueSemantics(
                        preservesEquality: true,
                        preservesOrder: true,
                        new ProviderValueExpressionFormat<string, string>(v => v.Substring(2), v => "x:" + v)));
                b.Property(e => e.AllowedTenants).HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<HashSet<string>>(v, (JsonSerializerOptions)null));
                b.Property(e => e.Labels).HasConversion(v => string.Join(';', v), v => v.Split(';', StringSplitOptions.None).ToList());
                b.Property(e => e.Period).HasConversion(v => v.ToString(), v => YearMonth.Parse(v));
                b.Property(e => e.YearMonthUndeclared).HasConversion(
                    v => v.ToString("yyyyMM"), v => DateTime.ParseExact(v, "yyyyMM", CultureInfo.InvariantCulture));

                // The text sorts like the dates of the first of each month that it is written for. The database has no function
                // for the DateTime of this text that a query can call, so the first expression is one that the provider casts.
                b.Property(e => e.YearMonthDeclared).HasConversion(
                    v => v.ToString("yyyyMM"),
                    v => DateTime.ParseExact(v, "yyyyMM", CultureInfo.InvariantCulture),
                    new ProviderValueSemantics(
                        preservesEquality: true,
                        preservesOrder: true,
                        new ProviderValueExpressionFormat<DateTime, string>(
                            v => (DateTime)(object)(v.Substring(0, 4) + "-" + v.Substring(4, 2) + "-01 00:00:00"),
                            v => (v.Year * 100 + v.Month).ToString())));
                b.Property(e => e.Address).HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<Address>(v, (JsonSerializerOptions)null));
                b.Property(e => e.Title).HasConversion(v => v.Value, v => new Title(v));

                // The column holds ages, which the converter never writes: it writes 0 and 1.
                b.Property(e => e.IsEligibleUndeclared).HasConversion(v => Convert.ToInt32(v), v => v >= 18);
                b.Property(e => e.IsEligibleDeclared).HasConversion(
                    v => Convert.ToInt32(v),
                    v => v >= 18,
                    new ProviderValueSemantics(
                        preservesEquality: false,
                        preservesOrder: false,
                        new ProviderValueExpressionFormat<bool, int>(v => v >= 18)));
                b.Property(e => e.Sku).HasConversion(v => v.Value, v => new Sku(v));
                b.Property(e => e.PurchasedUndeclared).HasConversion(
                    v => long.Parse(v.ToString("yyyyMMddHHmmss")),
                    v => DateTime.ParseExact(v.ToString(), "yyyyMMddHHmmss", CultureInfo.InvariantCulture));
                b.Property(e => e.PurchasedDeclared).HasConversion(
                    v => long.Parse(v.ToString("yyyyMMddHHmmss")),
                    v => DateTime.ParseExact(v.ToString(), "yyyyMMddHHmmss", CultureInfo.InvariantCulture),
                    new ProviderValueSemantics(
                        preservesEquality: true,
                        preservesOrder: true,
                        new ProviderValueExpressionFormat<DateTime, long>(
                            v => (DateTime)(object)(v.ToString().Substring(0, 4)
                                + "-"
                                + v.ToString().Substring(4, 2)
                                + "-"
                                + v.ToString().Substring(6, 2)
                                + " "
                                + v.ToString().Substring(8, 2)
                                + ":"
                                + v.ToString().Substring(10, 2)
                                + ":"
                                + v.ToString().Substring(12, 2)),
                            v => v.Year * 10000000000L + v.Month * 100000000L + v.Day * 1000000L + v.Hour * 10000L + v.Minute * 100L + v.Second)));
                b.Property(e => e.When).HasConversion(v => v.DateTime, v => new DateTimeOffset(v));
                b.Property(e => e.Email).HasConversion(v => v.ToString(), v => new Email(v));
                b.Property(e => e.Version).HasConversion(v => v.ToString(), v => Version.Parse(v));

                b.Property(e => e.OADateUndeclared).HasConversion(v => v.ToOADate(), v => DateTime.FromOADate(v));

                // The days since 1899-12-30. There is no expression for the DateTime of a number of days that the database can
                // evaluate, so the first expression is the converter's own, which is not translated.
                b.Property(e => e.OADateDeclared).HasConversion(
                    v => v.ToOADate(),
                    v => DateTime.FromOADate(v),
                    new ProviderValueSemantics(
                        preservesEquality: true,
                        preservesOrder: true,
                        new ProviderValueExpressionFormat<DateTime, double>(
                            v => DateTime.FromOADate(v),
                            v => (v.Ticks - 599264352000000000L) / 864000000000.0)));
                b.Property(e => e.DateTextUndeclared).HasConversion(
                    v => v.ToString("yyyy-MM-dd"), v => DateTime.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture));

                // The converter writes one text for every time of a day, so the text is neither equal nor ordered as the values are.
                b.Property(e => e.DateTextDeclared).HasConversion(
                    v => v.ToString("yyyy-MM-dd"),
                    v => DateTime.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    new ProviderValueSemantics(
                        preservesEquality: false,
                        preservesOrder: false,
                        new ProviderValueExpressionFormat<DateTime, string>(v => (DateTime)(object)(v + " 00:00:00"))));
                b.Property(e => e.DateTimeAsTicks).HasConversion<DateTimeToTicksConverter>();
                b.Property(e => e.CustomTicks).HasConversion(new CustomTicksConverter());
                b.Property(e => e.NegatedTicks).HasConversion(
                    v => -v.Ticks,
                    v => new DateTime(-v),
                    new ProviderValueSemantics(
                        preservesEquality: true,
                        preservesOrder: false,
                        new ProviderValueExpressionFormat<DateTime, long>(v => new DateTime(-v), v => -v.Ticks)));

                b.Property(e => e.HexUndeclared).HasConversion(v => v.ToString("x"), v => int.Parse(v, NumberStyles.HexNumber));
                b.Property(e => e.DecUndeclared).HasConversion(v => v.ToString(), v => int.Parse(v));

                // The database has no function for the number of hexadecimal text, so there is no format to declare.
                b.Property(e => e.HexDeclared).HasConversion(
                    v => v.ToString("x"),
                    v => int.Parse(v, NumberStyles.HexNumber),
                    new ProviderValueSemantics(preservesEquality: true, preservesOrder: false));
                b.Property(e => e.DecDeclared).HasConversion(
                    v => v.ToString(),
                    v => int.Parse(v),
                    new ProviderValueSemantics(preservesEquality: true, preservesOrder: false, ProviderValueFormat.InvariantText));
            });

            modelBuilder.Entity<IssueBlog>(b =>
            {
                b.Property(e => e.Id).HasConversion(v => v.Value, v => new BlogId(v)).ValueGeneratedNever();
                b.HasMany(e => e.Posts).WithOne().HasForeignKey("BlogId").IsRequired();
            });

            modelBuilder.Entity<IssuePost>(b =>
            {
                b.Property(e => e.Id).ValueGeneratedNever();
                b.Property<BlogId>("BlogId").HasConversion(v => v.Value, v => new BlogId(v));
            });
        }

        protected override bool ShouldLogCategory(string logCategory)
            => logCategory == DbLoggerCategory.Query.Name;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => base.AddOptions(builder).ConfigureWarnings(
                w => w.Log(CoreEventId.ProviderValueUsedInQueryWarning)
                    .Ignore(CoreEventId.CollectionWithoutComparer));

        protected override async Task SeedAsync(IssuesContext context)
        {
            context.AddRange(new IssuesData().Entities);

            var first = new IssueBlog { Id = new BlogId(new Guid("00000000-0000-0000-0000-000000000001")) };
            first.Posts.Add(new IssuePost { Id = 11 });
            var second = new IssueBlog { Id = new BlogId(new Guid("00000000-0000-0000-0000-000000000002")) };
            second.Posts.Add(new IssuePost { Id = 21 });
            second.Posts.Add(new IssuePost { Id = 22 });
            context.AddRange(first, second);

            await context.SaveChangesAsync();

            // The ages that are read as whether the row is eligible: 6, 12, 18, 24, 30 and 36.
            await context.Database.ExecuteSqlRawAsync(
                """UPDATE "IssuesEntity" SET "IsEligibleUndeclared" = "Id" * 6, "IsEligibleDeclared" = "Id" * 6""");
        }

        public override ISetSource GetExpectedData()
            => _expectedData ??= new IssuesData();

        public override IReadOnlyDictionary<Type, object> EntitySorters { get; } = new Dictionary<Type, Func<object, object>>
        {
            { typeof(IssuesEntity), e => ((IssuesEntity)e)?.Id }
        }.ToDictionary(e => e.Key, e => (object)e.Value);

        public override IReadOnlyDictionary<Type, object> EntityAsserters { get; } = new Dictionary<Type, Action<object, object>>
        {
            { typeof(IssuesEntity), (e, a) => Assert.Equal(((IssuesEntity)e)?.Id, ((IssuesEntity)a)?.Id) }
        }.ToDictionary(e => e.Key, e => (object)e.Value);
    }

    public class IssuesContext(DbContextOptions options) : PoolableDbContext(options);

    // A converter like DateTimeToTicksConverter that an application wrote, which says that it writes ticks.
    public class CustomTicksConverter() : ValueConverter<DateTime, long>(
        v => v.Ticks,
        v => new DateTime(v, DateTimeKind.Utc),
        mappingHints: null,
        providerValueSemantics: new ProviderValueSemantics(preservesEquality: true, preservesOrder: true, ProviderValueFormat.Ticks));

    // The names are deliberately not in the order of the values.
    public enum IssueStatus
    {
        Zulu = 0,
        Alpha = 1,
        Mike = 2
    }

    public enum IssueStatusDto
    {
        Zulu = 0,
        Alpha = 1,
        Mike = 2
    }

    [Flags]
    public enum IssuePermissions
    {
        None = 0,
        Read = 1,
        Write = 2,
        Delete = 4
    }

    public class IssueDto
    {
        public int Id { get; set; }
        public IssueStatusDto Status { get; set; }
    }

    public readonly record struct Instant(long Ticks) : IComparable<Instant>
    {
        public DateTime ToDateTimeUtc()
            => new(Ticks, DateTimeKind.Utc);

        public static Instant FromDateTimeUtc(DateTime dateTime)
            => new(dateTime.Ticks);

        public int CompareTo(Instant other)
            => Ticks.CompareTo(other.Ticks);

        public static bool operator <(Instant left, Instant right)
            => left.Ticks < right.Ticks;

        public static bool operator >(Instant left, Instant right)
            => left.Ticks > right.Ticks;

        public static bool operator <=(Instant left, Instant right)
            => left.Ticks <= right.Ticks;

        public static bool operator >=(Instant left, Instant right)
            => left.Ticks >= right.Ticks;
    }

    public readonly record struct YearMonth(int Year, int Month) : IComparable<YearMonth>
    {
        public override string ToString()
            => string.Create(CultureInfo.InvariantCulture, $"{Year:D4}-{Month:D2}");

        public static YearMonth Parse(string text)
            => new(int.Parse(text.AsSpan(0, 4), CultureInfo.InvariantCulture), int.Parse(text.AsSpan(5, 2), CultureInfo.InvariantCulture));

        public int CompareTo(YearMonth other)
            => (Year * 12 + Month).CompareTo(other.Year * 12 + other.Month);

        public static bool operator <(YearMonth left, YearMonth right)
            => left.CompareTo(right) < 0;

        public static bool operator >(YearMonth left, YearMonth right)
            => left.CompareTo(right) > 0;

        public static bool operator <=(YearMonth left, YearMonth right)
            => left.CompareTo(right) <= 0;

        public static bool operator >=(YearMonth left, YearMonth right)
            => left.CompareTo(right) >= 0;
    }

    public class Address
    {
        public string Street { get; set; }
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

    public readonly record struct BlogId(Guid Value);

    public class IssueBlog
    {
        public BlogId Id { get; set; }
        public List<IssuePost> Posts { get; } = [];
    }

    public class IssuePost
    {
        public int Id { get; set; }
    }

    public class IssuesEntity
    {
        public int Id { get; set; }

        public IssueStatus Status { get; set; }
        public IssuePermissions Permissions { get; set; }
        public TimeSpan Duration { get; set; }
        public decimal? TotalNet { get; set; }
        public decimal? TotalGross { get; set; }

        public Instant SomeInstant { get; set; }
        public Instant SomeInstantDeclared { get; set; }
        public string PrefixedUndeclared { get; set; }
        public string PrefixedDeclared { get; set; }
        public string PlainText { get; set; }
        public HashSet<string> AllowedTenants { get; set; }
        public List<string> Labels { get; set; }
        public YearMonth Period { get; set; }
        public DateTime YearMonthUndeclared { get; set; }
        public DateTime YearMonthDeclared { get; set; }
        public Address Address { get; set; }
        public Title Title { get; set; }
        public bool IsEligibleUndeclared { get; set; }
        public bool IsEligibleDeclared { get; set; }
        public Sku Sku { get; set; }
        public DateTime PurchasedUndeclared { get; set; }
        public DateTime PurchasedDeclared { get; set; }
        public DateTimeOffset When { get; set; }
        public Email Email { get; set; }
        public Version Version { get; set; }

        public DateTime OADateUndeclared { get; set; }
        public DateTime OADateDeclared { get; set; }
        public DateTime DateTextUndeclared { get; set; }
        public DateTime DateTextDeclared { get; set; }
        public DateTime DateTimeAsTicks { get; set; }
        public DateTime CustomTicks { get; set; }
        public DateTime NegatedTicks { get; set; }
        public int HexUndeclared { get; set; }
        public int DecUndeclared { get; set; }
        public int HexDeclared { get; set; }
        public int DecDeclared { get; set; }
    }

    public class IssuesData : ISetSource
    {
        // Two of the years are after any time at which the tests run.
        private static readonly int[] Years = [2019, 2021, 2023, 2090, 2091, 1999];

        private static readonly IssuePermissions[] Permissions =
        [
            IssuePermissions.Read,
            IssuePermissions.Write,
            IssuePermissions.Read | IssuePermissions.Write,
            IssuePermissions.Delete,
            IssuePermissions.Write | IssuePermissions.Delete,
            IssuePermissions.None
        ];

        // The same number as hexadecimal text and as decimal text is the same text only where it is below ten, and the text
        // "10" and "11" is both a hexadecimal and a decimal number.
        private static readonly (int Hex, int Dec)[] Numbers = [(16, 10), (16, 16), (10, 10), (255, 255), (9, 9), (17, 11)];

        public IReadOnlyList<IssuesEntity> Entities { get; } = Enumerable.Range(1, 6).Select(Create).ToList();

        public IQueryable<TEntity> Set<TEntity>()
            where TEntity : class
            => typeof(TEntity) == typeof(IssuesEntity)
                ? (IQueryable<TEntity>)Entities.AsQueryable()
                : throw new InvalidOperationException("Invalid entity type: " + typeof(TEntity));

        private static IssuesEntity Create(int id)
        {
            var year = Years[id - 1];
            var dateTime = new DateTime(year, id + 2, 4, 5, 6, 7);
            var date = new DateTime(year, id + 2, 4);
            var month = new DateTime(year, id + 2, 1);
            var text = id % 2 == 1 ? "ab" + id : "xab" + id;

            return new IssuesEntity
            {
                Id = id,
                Status = (IssueStatus)(id % 3),
                Permissions = Permissions[id - 1],
                Duration = TimeSpan.FromMinutes(id * 90),
                TotalNet = id % 2 == 0 ? null : id * -1.5m,
                TotalGross = id % 3 == 0 ? null : id - 3.25m,
                SomeInstant = Instant.FromDateTimeUtc(dateTime),
                SomeInstantDeclared = Instant.FromDateTimeUtc(dateTime),
                PrefixedUndeclared = text,
                PrefixedDeclared = text,
                PlainText = text,
                AllowedTenants = id % 2 == 1 ? ["t" + id, "b"] : ["t" + id],
                Labels = id % 2 == 1 ? ["l" + id, "b"] : ["l" + id],
                Period = new YearMonth(year, id + 2),
                YearMonthUndeclared = month,
                YearMonthDeclared = month,
                Address = new Address { Street = id == 2 ? "test" : "street" + id },
                Title = new Title("T" + id * 100),
                IsEligibleUndeclared = id * 6 >= 18,
                IsEligibleDeclared = id * 6 >= 18,
                Sku = new Sku("N" + id * 100),
                PurchasedUndeclared = dateTime,
                PurchasedDeclared = dateTime,
                When = new DateTimeOffset(dateTime, TimeSpan.Zero),
                Email = new Email($"user{id}@example.com"),
                Version = new Version(id % 2, 0, id),
                OADateUndeclared = dateTime,
                OADateDeclared = dateTime,
                DateTextUndeclared = date,
                DateTextDeclared = date,
                DateTimeAsTicks = dateTime,
                CustomTicks = dateTime,
                NegatedTicks = dateTime,
                HexUndeclared = Numbers[id - 1].Hex,
                DecUndeclared = Numbers[id - 1].Dec,
                HexDeclared = Numbers[id - 1].Hex,
                DecDeclared = Numbers[id - 1].Dec
            };
        }
    }
}
