// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

/// <summary>
///     Queries over values that are stored as null, and over nulls that are stored as values.
/// </summary>
public abstract class NullConvertedValuesQueryRelationalTestBase<TFixture>(TFixture fixture) : QueryTestBase<TFixture>(fixture)
    where TFixture : NullConvertedValuesQueryRelationalTestBase<TFixture>.NullConvertedValuesQueryFixtureBase, new()
{
    [Fact]
    public virtual Task Value_stored_as_null_equal_constant()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Breed == Breed.Unknown).Select(e => e.Id));

    [Fact]
    public virtual Task Value_stored_as_null_not_equal_constant()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Breed != Breed.Unknown).Select(e => e.Id));

    [Fact]
    public virtual Task Value_stored_as_null_not_equal_other_constant()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Breed != Breed.Burmese).Select(e => e.Id));

    [Fact]
    public virtual Task Negated_value_stored_as_null_equal_other_constant()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => !(e.Breed == Breed.Burmese)).Select(e => e.Id));

    [Fact]
    public virtual Task Value_stored_as_null_equal_column()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Breed == e.OtherBreed).Select(e => e.Id));

    [Fact]
    public virtual Task Value_stored_as_null_not_equal_column()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Breed != e.OtherBreed).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_equal_null()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.OwnerId == null).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_not_equal_null()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.OwnerId != null).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_HasValue()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.OwnerId.HasValue).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_not_HasValue()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => !e.OwnerId.HasValue).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_equal_column()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.OwnerId == e.OtherOwnerId).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_not_equal_column()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.OwnerId != e.OtherOwnerId).Select(e => e.Id));

    [Fact]
    public virtual Task Null_text_stored_as_text_equal_null()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Name == null).Select(e => e.Id));

    [Fact]
    public virtual Task Null_text_stored_as_text_not_equal_null()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Name != null).Select(e => e.Id));

    [Fact]
    public virtual Task Null_text_stored_as_text_not_equal_constant()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Name != "Tom").Select(e => e.Id));

    [Fact]
    public virtual Task Value_stored_as_null_in_parameter_collection()
    {
        Breed[] breeds = [Breed.Unknown, Breed.Burmese];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => breeds.Contains(e.Breed)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Value_stored_as_null_not_in_parameter_collection()
    {
        Breed[] breeds = [Breed.Unknown, Breed.Burmese];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => !breeds.Contains(e.Breed)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Value_stored_as_null_in_inline_collection()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => new[] { Breed.Unknown, Breed.Burmese }.Contains(e.Breed)).Select(e => e.Id));

    [Fact]
    public virtual Task Value_stored_as_null_not_in_collection_without_it()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => !new[] { Breed.Tonkinese, Breed.Burmese }.Contains(e.Breed)).Select(e => e.Id));

    [Fact]
    public virtual Task Value_stored_as_null_in_single_value_collection()
    {
        Breed[] breeds = [Breed.Unknown];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => breeds.Contains(e.Breed)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Value_stored_as_null_in_constant_collection()
    {
        Breed[] breeds = [Breed.Unknown, Breed.Burmese];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => EF.Constant(breeds).Contains(e.Breed)).Select(e => e.Id),
            ss => ss.Set<Cat>().Where(e => breeds.Contains(e.Breed)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Value_stored_as_null_in_single_parameter_collection()
    {
        Breed[] breeds = [Breed.Unknown, Breed.Burmese];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => EF.Parameter(breeds).Contains(e.Breed)).Select(e => e.Id),
            ss => ss.Set<Cat>().Where(e => breeds.Contains(e.Breed)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Value_stored_as_null_not_in_single_parameter_collection()
    {
        Breed[] breeds = [Breed.Unknown, Breed.Burmese];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => !EF.Parameter(breeds).Contains(e.Breed)).Select(e => e.Id),
            ss => ss.Set<Cat>().Where(e => !breeds.Contains(e.Breed)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Null_stored_as_value_in_parameter_collection()
    {
        int?[] ownerIds = [null, 5];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => ownerIds.Contains(e.OwnerId)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Null_stored_as_value_not_in_parameter_collection()
    {
        int?[] ownerIds = [null, 5];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => !ownerIds.Contains(e.OwnerId)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Null_stored_as_value_in_single_parameter_collection()
    {
        int?[] ownerIds = [null, 5];

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => EF.Parameter(ownerIds).Contains(e.OwnerId)).Select(e => e.Id),
            ss => ss.Set<Cat>().Where(e => ownerIds.Contains(e.OwnerId)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Value_stored_as_null_in_subquery()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => ss.Set<Cat>().Where(i => i.Id == 1).Select(i => i.Breed).Contains(e.Breed)).Select(e => e.Id));

    [Fact]
    public virtual Task Value_stored_as_null_not_in_subquery()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => !ss.Set<Cat>().Where(i => i.Id == 2).Select(i => i.Breed).Contains(e.Breed)).Select(e => e.Id));

    // The same query is run with values that are stored as null and as text: the SQL depends on which it is.
    [Fact]
    public virtual async Task Value_stored_as_null_equal_parameter()
    {
        foreach (var breed in new[] { Breed.Burmese, Breed.Unknown, Breed.Burmese })
        {
            await AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.Breed == breed).Select(e => e.Id));
        }
    }

    [Fact]
    public virtual async Task Value_stored_as_null_not_equal_parameter()
    {
        foreach (var breed in new[] { Breed.Burmese, Breed.Unknown, Breed.Burmese })
        {
            await AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.Breed != breed).Select(e => e.Id));
        }
    }

    [Fact]
    public virtual async Task Null_stored_as_value_equal_parameter()
    {
        foreach (var ownerId in new int?[] { 5, null, 5 })
        {
            await AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.OwnerId == ownerId).Select(e => e.Id));
        }
    }

    [Fact]
    public virtual async Task Null_stored_as_value_not_equal_parameter()
    {
        foreach (var ownerId in new int?[] { 5, null, 5 })
        {
            await AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.OwnerId != ownerId).Select(e => e.Id));
        }
    }

    [Fact]
    public virtual Task Value_stored_as_null_with_forced_constant()
    {
        var breed = Breed.Unknown;

        return AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => e.Breed == EF.Constant(breed)).Select(e => e.Id),
            ss => ss.Set<Cat>().Where(e => e.Breed == breed).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Join_on_value_stored_as_null()
        => AssertQuery(
            ss => ss.Set<Cat>().Join(ss.Set<Cat>(), o => o.Breed, i => i.Breed, (o, i) => new { Outer = o.Id, Inner = i.Id }),
            elementSorter: e => (e.Outer, e.Inner));

    // Cats without an owner don't have the same owner, whatever is stored for them.
    [Fact]
    public virtual Task Join_on_null_stored_as_value()
        => AssertQuery(
            ss => ss.Set<Cat>().Join(ss.Set<Cat>(), o => o.OwnerId, i => i.OtherOwnerId, (o, i) => new { Outer = o.Id, Inner = i.Id }),
            elementSorter: e => (e.Outer, e.Inner));

    [Fact]
    public virtual Task Join_on_null_text_stored_as_text()
        => AssertQuery(
            ss => ss.Set<Cat>().Join(ss.Set<Cat>(), o => o.Name, i => i.Name, (o, i) => new { Outer = o.Id, Inner = i.Id }),
            elementSorter: e => (e.Outer, e.Inner));

    [Fact]
    public virtual Task Value_stored_as_null_equal_element_of_parameter_collection()
    {
        Breed[] breeds = [Breed.Unknown, Breed.Burmese];

        return AssertQueryScalar(ss => ss.Set<Cat>().Where(e => breeds.Count(b => b == e.Breed) == 1).Select(e => e.Id));
    }

    // A cat without a next one has no owner id either, whatever is stored for a cat that has none.
    [Fact]
    public virtual Task Null_stored_as_value_of_optional_entity_equal_null()
        => AssertQueryScalar(
            ss => from e in ss.Set<Cat>()
                  join n in ss.Set<Cat>() on e.Id + 1 equals n.Id into next
                  from n in next.DefaultIfEmpty()
                  where n.OwnerId == null
                  select e.Id,
            ss => from e in ss.Set<Cat>()
                  join n in ss.Set<Cat>() on e.Id + 1 equals n.Id into next
                  from n in next.DefaultIfEmpty()
                  where n == null || n.OwnerId == null
                  select e.Id);

    [Fact]
    public virtual Task Null_stored_as_value_of_optional_entity_not_equal_null()
        => AssertQueryScalar(
            ss => from e in ss.Set<Cat>()
                  join n in ss.Set<Cat>() on e.Id + 1 equals n.Id into next
                  from n in next.DefaultIfEmpty()
                  where n.OwnerId != null
                  select e.Id,
            ss => from e in ss.Set<Cat>()
                  join n in ss.Set<Cat>() on e.Id + 1 equals n.Id into next
                  from n in next.DefaultIfEmpty()
                  where n != null && n.OwnerId != null
                  select e.Id);

    [Fact]
    public virtual Task Null_stored_as_value_of_optional_entity_in_collection()
    {
        int?[] ownerIds = [null, 5];

        return AssertQueryScalar(
            ss => from e in ss.Set<Cat>()
                  join n in ss.Set<Cat>() on e.Id + 1 equals n.Id into next
                  from n in next.DefaultIfEmpty()
                  where ownerIds.Contains(n.OwnerId)
                  select e.Id,
            ss => from e in ss.Set<Cat>()
                  join n in ss.Set<Cat>() on e.Id + 1 equals n.Id into next
                  from n in next.DefaultIfEmpty()
                  where ownerIds.Contains(n == null ? null : n.OwnerId)
                  select e.Id);
    }

    // No owner is stored as -1, which is not the default value of the type.
    [Fact]
    public virtual Task Select_null_stored_as_value_of_optional_entity()
        => AssertQuery(
            ss => from e in ss.Set<Cat>()
                  join n in ss.Set<Cat>() on e.Id + 1 equals n.Id into next
                  from n in next.DefaultIfEmpty()
                  orderby e.Id
                  select new { e.Id, n.VetId },
            ss => from e in ss.Set<Cat>()
                  join n in ss.Set<Cat>() on e.Id + 1 equals n.Id into next
                  from n in next.DefaultIfEmpty()
                  orderby e.Id
                  select new { e.Id, VetId = n == null ? null : n.VetId },
            assertOrder: true);

    [Fact]
    public virtual Task Select_value_stored_as_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.Breed), assertOrder: true);

    [Fact]
    public virtual Task Select_null_stored_as_value()
        => AssertQuery(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => new { e.OwnerId }), assertOrder: true);

    [Fact]
    public virtual Task Select_comparison_with_null_stored_as_value()
        => AssertQueryScalar(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.OwnerId == null), assertOrder: true);

    [Fact]
    public virtual Task Select_comparison_with_value_stored_as_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.Breed == Breed.Unknown), assertOrder: true);

    [Fact]
    public virtual Task Select_entity()
        => AssertQuery(ss => ss.Set<Cat>());

    [Fact]
    public virtual Task GroupBy_value_stored_as_null()
        => AssertQuery(
            ss => ss.Set<Cat>().GroupBy(e => e.Breed).Select(g => new { g.Key, Count = g.Count() }),
            elementSorter: e => e.Key);

    [Fact]
    public virtual Task Null_stored_as_value_less_than_constant()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.OwnerId < 6).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_greater_than_or_equal_negative_constant()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.OwnerId >= -1).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_not_less_than_constant()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => !(e.OwnerId < 6)).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_less_than_column()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.OwnerId <= e.OtherOwnerId).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_equal_unconverted_column()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.OwnerId == e.PlainId).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_not_equal_unconverted_column()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.OwnerId != e.PlainId).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_coalesced_equal_constant()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => (e.OwnerId ?? 9) == 9).Select(e => e.Id));

    [Fact]
    public virtual Task Null_stored_as_value_added_to_constant_equal_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => (e.OwnerId + 1) == null).Select(e => e.Id));

    [Fact]
    public virtual async Task Null_stored_as_value_less_than_parameter()
    {
        foreach (var ownerId in new int?[] { 6, null })
        {
            await AssertQueryScalar(
                ss => ss.Set<Cat>().Where(e => e.OwnerId < ownerId).Select(e => e.Id), assertEmpty: ownerId == null);
        }
    }

    [Fact]
    public virtual Task Select_coalesced_null_stored_as_value()
        => AssertQueryScalar(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.OwnerId ?? 9), assertOrder: true);

    [Fact]
    public virtual Task Aggregates_over_null_stored_as_value()
        => AssertQuery(
            ss => ss.Set<Cat>().GroupBy(e => e.Id > 0).Select(
                g => new
                {
                    Min = g.Min(e => e.VetId),
                    Max = g.Max(e => e.VetId),
                    Sum = g.Sum(e => e.VetId),
                    Average = g.Average(e => e.VetId),
                    Count = g.Count(e => e.VetId != null)
                }));

    [Fact]
    public virtual Task Min_over_null_stored_as_value()
        => AssertMin(async: true, ss => ss.Set<Cat>(), e => e.VetId);

    [Fact]
    public virtual Task Arithmetic_giving_the_value_that_null_is_stored_as_equal_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => (e.VetId - 1) == null).Select(e => e.Id));

    [Fact]
    public virtual Task Arithmetic_giving_the_value_that_null_is_stored_as_not_equal_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => (e.VetId - 1) != null).Select(e => e.Id));

    [Fact]
    public virtual Task Select_arithmetic_giving_the_value_that_null_is_stored_as()
        => AssertQuery(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.VetId - 1), assertOrder: true);

    [Fact]
    public virtual Task Coalesce_of_values_that_store_null_differently_equal_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => (e.OwnerId ?? e.VetId) == null).Select(e => e.Id));

    [Fact]
    public virtual Task Select_coalesce_of_values_that_store_null_differently()
        => AssertQuery(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.OwnerId ?? e.VetId), assertOrder: true);

    [Fact]
    public virtual Task Coalesce_of_null_stored_as_value_and_unconverted_column_equal_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => (e.VetId ?? e.PlainId) == null).Select(e => e.Id));

    [Fact]
    public virtual Task Select_null_stored_as_value_coalesced_to_that_value()
        => AssertQueryScalar(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.OwnerId ?? 0), assertOrder: true);

    [Fact]
    public virtual Task Select_null_text_stored_as_text_coalesced_to_that_text()
        => AssertQuery(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.Name ?? "<none>"), assertOrder: true);

    // The sum of nothing but nulls is zero, not null.
    [Fact]
    public virtual Task Sum_of_nulls_stored_as_zero()
        => AssertQuery(
            ss => ss.Set<Cat>().GroupBy(e => e.Breed).Select(g => new { g.Key, Sum = g.Sum(e => e.OwnerId) }),
            elementSorter: e => e.Key);

    // Null sorts before every value, and not where the value that it is stored as does.
    [Fact]
    public virtual Task OrderBy_null_stored_as_value()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().OrderBy(e => e.Score).ThenBy(e => e.Id).Select(e => e.Id), assertOrder: true);

    [Fact]
    public virtual Task OrderByDescending_null_stored_as_value()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().OrderByDescending(e => e.Score).ThenBy(e => e.Id).Select(e => e.Id), assertOrder: true);

    [Fact]
    public virtual Task Conditional_between_values_that_store_null_differently_equal_null()
        => AssertQueryScalar(
            ss => ss.Set<Cat>().Where(e => (e.Id < 3 ? e.OwnerId : e.VetId) == null).Select(e => e.Id));

    [Fact]
    public virtual Task Select_conditional_between_values_that_store_null_differently()
        => AssertQuery(
            ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.Id < 3 ? e.OwnerId : e.VetId), assertOrder: true);

    [Fact]
    public virtual Task Concat_of_values_that_store_null_differently()
        => AssertQuery(
            ss => ss.Set<Cat>().Select(e => e.OwnerId).Concat(ss.Set<Cat>().Select(e => e.VetId)));

    [Fact]
    public virtual Task Union_of_null_stored_as_value_and_unconverted_column()
        => AssertQuery(
            ss => ss.Set<Cat>().Select(e => e.VetId).Union(ss.Set<Cat>().Select(e => e.PlainId)));

    // The scores that are negative are greater than nothing, but not than what null is stored as.
    [Fact]
    public virtual Task Max_over_inline_collection_of_nulls_stored_as_value()
        => AssertQuery(
            ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => new[] { e.Score, e.OtherOwnerId }.Max()), assertOrder: true);

    // Null plus one is null, which the column stores as a value.
    [Fact]
    public virtual Task ExecuteUpdate_to_arithmetic_over_null_stored_as_value()
        => TestHelpers.ExecuteWithStrategyInTransactionAsync(
            Fixture.CreateContext, (facade, transaction) => facade.UseTransaction(transaction.GetDbTransaction()),
            async context =>
            {
                await context.Set<Cat>().ExecuteUpdateAsync(s => s.SetProperty(e => e.OwnerId, e => e.OwnerId + 1));

                Assert.Equal([null, 6, 8, null], await context.Set<Cat>().OrderBy(e => e.Id).Select(e => e.OwnerId).ToListAsync());
            });

    [Fact]
    public virtual Task ExecuteUpdate_to_value_that_stores_null_differently()
        => TestHelpers.ExecuteWithStrategyInTransactionAsync(
            Fixture.CreateContext, (facade, transaction) => facade.UseTransaction(transaction.GetDbTransaction()),
            async context =>
            {
                await context.Set<Cat>().ExecuteUpdateAsync(s => s.SetProperty(e => e.VetId, e => e.OwnerId));

                Assert.Equal([null, 5, 7, null], await context.Set<Cat>().OrderBy(e => e.Id).Select(e => e.VetId).ToListAsync());
            });

    [Fact]
    public virtual Task ExecuteUpdate_of_unconverted_column_to_null_stored_as_value()
        => TestHelpers.ExecuteWithStrategyInTransactionAsync(
            Fixture.CreateContext, (facade, transaction) => facade.UseTransaction(transaction.GetDbTransaction()),
            async context =>
            {
                await context.Set<Cat>().ExecuteUpdateAsync(s => s.SetProperty(e => e.PlainId, e => e.VetId));

                Assert.Equal([null, 0, 3, null], await context.Set<Cat>().OrderBy(e => e.Id).Select(e => e.PlainId).ToListAsync());
            });

    // The column isn't nullable.
    [Fact]
    public virtual Task ExecuteUpdate_to_conditional_null_stored_as_value()
        => TestHelpers.ExecuteWithStrategyInTransactionAsync(
            () => Fixture.CreateContext(),
            (facade, transaction) => facade.UseTransaction(transaction.GetDbTransaction()),
            async context =>
            {
                await context.Set<Cat>().ExecuteUpdateAsync(
                    s => s.SetProperty(e => e.OwnerId, e => e.Id == 3 ? e.OwnerId : null));

                Assert.Equal([null, null, 7, null], await context.Set<Cat>().OrderBy(e => e.Id).Select(e => e.OwnerId).ToListAsync());
            });

    [Fact]
    public virtual Task Json_value_stored_as_null_equal_constant()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.Details.Breed == Breed.Unknown).Select(e => e.Id));

    [Fact]
    public virtual Task Json_value_stored_as_null_not_equal_constant()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.Details.Breed != Breed.Burmese).Select(e => e.Id));

    [Fact]
    public virtual Task Json_null_stored_as_value_equal_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().Where(e => e.Details.OwnerId == null).Select(e => e.Id));

    [Fact]
    public virtual Task Select_json_value_stored_as_null()
        => AssertQueryScalar(ss => ss.Set<Cat>().OrderBy(e => e.Id).Select(e => e.Details.Breed), assertOrder: true);

    public abstract class NullConvertedValuesQueryFixtureBase : QueryFixtureBase<PoolableDbContext>
    {
        private CatData _expectedData;

        protected override string StoreName
            => "NullConvertedValuesQueryTest";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
            => modelBuilder.Entity<Cat>(
                b =>
                {
                    b.Property(e => e.Id).ValueGeneratedNever();
                    b.Property(e => e.Breed).HasConversion<UnknownBreedToNullConverter>();
                    b.Property(e => e.OtherBreed).HasConversion<UnknownBreedToNullConverter>();
                    b.Property(e => e.OwnerId).HasConversion<NullToZeroConverter>();
                    b.Property(e => e.OtherOwnerId).HasConversion<NullToZeroConverter>();
                    b.Property(e => e.VetId).HasConversion<NullToMinusOneConverter>();
                    b.Property(e => e.Score).HasConversion<NullToZeroConverter>();
                    b.Property(e => e.Name).HasConversion<NullToTextConverter>();
                    b.ComplexProperty(
                        e => e.Details, c =>
                        {
                            c.ToJson();
                            c.Property(d => d.Breed).HasConversion<UnknownBreedToNullConverter>();
                            c.Property(d => d.OwnerId).HasConversion<NullToZeroConverter>();
                        });
                });

        protected override Task SeedAsync(PoolableDbContext context)
        {
            context.AddRange(new CatData().Cats);
            return context.SaveChangesAsync();
        }

        public override ISetSource GetExpectedData()
            => _expectedData ??= new CatData();

        public override IReadOnlyDictionary<Type, object> EntitySorters { get; } = new Dictionary<Type, Func<object, object>>
        {
            { typeof(Cat), e => ((Cat)e)?.Id }
        }.ToDictionary(e => e.Key, e => (object)e.Value);

        public override IReadOnlyDictionary<Type, object> EntityAsserters { get; } = new Dictionary<Type, Action<object, object>>
        {
            {
                typeof(Cat), (e, a) =>
                {
                    var (expected, actual) = ((Cat)e, (Cat)a);
                    Assert.Equal(expected.Id, actual.Id);
                    Assert.Equal(expected.Breed, actual.Breed);
                    Assert.Equal(expected.OtherBreed, actual.OtherBreed);
                    Assert.Equal(expected.OwnerId, actual.OwnerId);
                    Assert.Equal(expected.OtherOwnerId, actual.OtherOwnerId);
                    Assert.Equal(expected.VetId, actual.VetId);
                    Assert.Equal(expected.PlainId, actual.PlainId);
                    Assert.Equal(expected.Score, actual.Score);
                    Assert.Equal(expected.Name, actual.Name);
                    Assert.Equal(expected.Details.Breed, actual.Details.Breed);
                    Assert.Equal(expected.Details.OwnerId, actual.Details.OwnerId);
                }
            }
        }.ToDictionary(e => e.Key, e => (object)e.Value);
    }

    public enum Breed
    {
        Unknown,
        Burmese,
        Tonkinese
    }

    public class Cat
    {
        public int Id { get; set; }
        public Breed Breed { get; set; }
        public Breed OtherBreed { get; set; }
        public int? OwnerId { get; set; }
        public int? OtherOwnerId { get; set; }
        public int? VetId { get; set; }
        public int? PlainId { get; set; }
        public int? Score { get; set; }
        public string Name { get; set; }
        public CatDetails Details { get; set; }
    }

    public class CatDetails
    {
        public Breed Breed { get; set; }
        public int? OwnerId { get; set; }
    }

#pragma warning disable EF1001 // Internal EF Core API usage.
    public class UnknownBreedToNullConverter() : ValueConverter<Breed, string>(
        v => v == Breed.Unknown ? null : v.ToString(),
        v => v == null ? Breed.Unknown : Enum.Parse<Breed>(v),
        convertsNulls: true);

    public class NullToZeroConverter() : ValueConverter<int?, int>(v => v ?? 0, v => v == 0 ? null : v, convertsNulls: true);

    public class NullToMinusOneConverter() : ValueConverter<int?, int>(v => v ?? -1, v => v == -1 ? null : v, convertsNulls: true);

    public class NullToTextConverter() : ValueConverter<string, string>(
        v => v ?? "<none>", v => v == "<none>" ? null : v, convertsNulls: true);
#pragma warning restore EF1001

    public class CatData : ISetSource
    {
        public IReadOnlyList<Cat> Cats { get; } =
        [
            Create(1, Breed.Unknown, Breed.Unknown, null, null, null, null),
            Create(2, Breed.Burmese, Breed.Unknown, 5, null, 0, "Tom"),
            Create(3, Breed.Tonkinese, Breed.Tonkinese, 7, 7, 3, "Mia"),
            Create(4, Breed.Unknown, Breed.Burmese, null, 5, null, null)
        ];

        public IQueryable<TEntity> Set<TEntity>()
            where TEntity : class
            => typeof(TEntity) == typeof(Cat)
                ? (IQueryable<TEntity>)Cats.AsQueryable()
                : throw new InvalidOperationException("Invalid entity type: " + typeof(TEntity));

        private static Cat Create(int id, Breed breed, Breed otherBreed, int? ownerId, int? otherOwnerId, int? vetId, string name)
            => new()
            {
                Id = id,
                Breed = breed,
                OtherBreed = otherBreed,
                OwnerId = ownerId,
                OtherOwnerId = otherOwnerId,
                VetId = vetId,
                // The same as the owner, except that the fourth is the value that null is stored as.
                PlainId = id == 4 ? 0 : ownerId,
                // Zero, which null is stored as, sorts between these.
                Score = id switch { 2 => -5, 3 => 3, _ => null },
                Name = name,
                Details = new CatDetails { Breed = breed, OwnerId = ownerId }
            };
    }
}
