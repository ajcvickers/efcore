// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

// Setters whose value is the conversion that the value converter of the property makes from the provider value, applied to something
// that the database computes.
public abstract class ConvertedValuesSettersQueryRelationalTestBase<TFixture>(TFixture fixture) : IClassFixture<TFixture>
    where TFixture : ConvertedValuesSettersQueryRelationalTestBase<TFixture>.ConvertedValuesSettersQueryFixtureBase, new()
{
    protected TFixture Fixture { get; } = fixture;

    [Fact]
    public virtual Task Set_wrapper_made_from_its_own_member()
        => AssertSet(
            s => s.SetProperty(e => e.Balance, e => new Money(e.Balance.Amount + 10)),
            e => e.Balance, e => new Money(e.Balance.Amount + 10));

    [Fact]
    public virtual Task Set_wrapper_made_from_unconverted_column()
        => AssertSet(
            s => s.SetProperty(e => e.Balance, e => new Money(e.Count)),
            e => e.Balance, e => new Money(e.Count));

    [Fact]
    public virtual Task Set_wrapper_made_from_column_stored_as_text()
        => AssertSet(
            s => s.SetProperty(e => e.Balance, e => new Money(e.CountAsText)),
            e => e.Balance, e => new Money(e.CountAsText));

    [Fact]
    public virtual Task Set_wrapper_made_from_subquery()
        => AssertSet(
            (context, s) => s.SetProperty(
                e => e.Balance, e => new Money(context.Set<SettersEntity>().Where(o => o.Id <= e.Id).Sum(o => o.Count))),
            e => e.Balance, e => new Money(SettersData.Create().Where(o => o.Id <= e.Id).Sum(o => o.Count)));

    [Fact]
    public virtual Task Set_nullable_wrapper()
        => AssertSet(
            s => s.SetProperty(e => e.NullableBalance, e => new Money(e.Balance.Amount * 2)),
            e => e.NullableBalance, e => new Money(e.Balance.Amount * 2));

    [Fact]
    public virtual Task Set_nullable_wrapper_made_from_its_own_member_keeps_null()
        => AssertSet(
            s => s.SetProperty(e => e.NullableBalance, e => new Money(e.NullableBalance.Value.Amount * 2)),
            e => e.NullableBalance, e => e.NullableBalance is { } balance ? new Money(balance.Amount * 2) : null);

    [Fact]
    public virtual Task Set_reference_type_wrapper()
        => AssertSet(
            s => s.SetProperty(e => e.Title, e => new Title(e.Title.Value + "!")),
            e => e.Title, e => new Title(e.Title.Value + "!"));

    [Fact]
    public virtual Task Set_DateTimeOffset_stored_as_DateTime()
        => AssertSet(
            s => s.SetProperty(e => e.When, e => new DateTimeOffset(e.When.DateTime.AddHours(1))),
            e => e.When.DateTime, e => e.When.DateTime.AddHours(1));

    [Fact]
    public virtual Task Set_wrapper_in_complex_type()
        => AssertSet(
            s => s.SetProperty(e => e.Details.Balance, e => new Money(e.Details.Balance.Amount + e.Count)),
            e => e.Details.Balance, e => new Money(e.Details.Balance.Amount + e.Count));

    // The value is an expression that anyone could write for the text, and not only for what is stored for it. Storing what it is
    // applied to would be read back as the right text, but a comparison with that text would not find it.
    [Fact]
    public virtual Task Set_prefixed_text_to_expression_that_is_also_its_conversion()
        => InTransaction(
            async context =>
            {
                await context.Set<SettersEntity>().ExecuteUpdateAsync(s => s.SetProperty(e => e.Code, e => e.Name.Substring(2)));

                Assert.Equal(2, await context.Set<SettersEntity>().Where(e => e.Code == "me2").Select(e => e.Id).SingleAsync());
            });

    [Fact]
    public virtual Task Set_amount_stored_as_cents_to_its_conversion_of_a_column()
        => AssertSet(
            s => s.SetProperty(e => e.AmountAsCents, e => e.Count / 100m),
            e => e.AmountAsCents, e => e.Count / 100m);

    // What is stored is what the converter writes for the value, so a comparison with that value finds the row.
    [Fact]
    public virtual Task Set_wrapper_is_found_by_its_new_value()
        => InTransaction(
            async context =>
            {
                await context.Set<SettersEntity>()
                    .ExecuteUpdateAsync(s => s.SetProperty(e => e.Balance, e => new Money(e.Balance.Amount + 10)));

                Assert.Equal(
                    2, await context.Set<SettersEntity>().Where(e => e.Balance == new Money(30.5m)).Select(e => e.Id).SingleAsync());
            });

    // The converter says nothing about its provider values, so what the conversion is applied to could be one that it never writes,
    // which a comparison would then not find.
    [Fact]
    public virtual Task Set_wrapper_with_undeclared_converter_is_not_translated()
        => AssertNotTranslated(s => s.SetProperty(e => e.UndeclaredBalance, e => new Money(e.UndeclaredBalance.Amount + 10)));

    [Fact]
    public virtual Task Set_wrapper_to_another_conversion_is_not_translated()
        => AssertNotTranslated(s => s.SetProperty(e => e.Balance, e => Money.FromCents(e.Count)));

    // The value would have to be written as JSON by the database.
    [Fact]
    public virtual Task Set_wrapper_in_json_is_not_translated()
        => AssertNotTranslated(s => s.SetProperty(e => e.JsonDetails.Balance, e => new Money(e.Count)));

    private Task AssertSet<TValue>(
        Action<UpdateSettersBuilder<SettersEntity>> setters,
        Func<SettersEntity, TValue> property,
        Func<SettersEntity, TValue> expected)
        => AssertSet((_, s) => setters(s), property, expected);

    private Task AssertSet<TValue>(
        Action<PoolableDbContext, UpdateSettersBuilder<SettersEntity>> setters,
        Func<SettersEntity, TValue> property,
        Func<SettersEntity, TValue> expected)
        => InTransaction(
            async context =>
            {
                await context.Set<SettersEntity>().ExecuteUpdateAsync(s => setters(context, s));

                var entities = await context.Set<SettersEntity>().AsNoTracking().OrderBy(e => e.Id).ToListAsync();

                Assert.Equal(SettersData.Create().Select(expected), entities.Select(property));
            });

    private Task AssertNotTranslated(Action<UpdateSettersBuilder<SettersEntity>> setters)
        => InTransaction(
            async context =>
            {
                var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                    () => context.Set<SettersEntity>().ExecuteUpdateAsync(setters));

                Assert.Contains("SetProperty", exception.InnerException!.Message);
            });

    private Task InTransaction(Func<PoolableDbContext, Task> operation)
        => TestHelpers.ExecuteWithStrategyInTransactionAsync(
            Fixture.CreateContext,
            (facade, transaction) => facade.UseTransaction(transaction.GetDbTransaction()),
            operation);

    public abstract class ConvertedValuesSettersQueryFixtureBase : SharedStoreFixtureBase<PoolableDbContext>
    {
        protected override string StoreName
            => "ConvertedValuesSettersQueryTest";

        public TestSqlLoggerFactory TestSqlLoggerFactory
            => (TestSqlLoggerFactory)ListLoggerFactory;

        protected override bool ShouldLogCategory(string logCategory)
            => logCategory == DbLoggerCategory.Query.Name;

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
        {
            var semantics = new ProviderValueSemantics(preservesEquality: true, preservesOrder: true);

            modelBuilder.Entity<SettersEntity>(
                b =>
                {
                    b.Property(e => e.Id).ValueGeneratedNever();
                    b.Property(e => e.Balance).HasConversion(v => v.Amount, v => new Money(v), semantics).HasPrecision(18, 2);
                    b.Property(e => e.NullableBalance)
                        .HasConversion(new ValueConverter<Money, decimal>(v => v.Amount, v => new Money(v), null, semantics))
                        .HasPrecision(18, 2);
                    b.Property(e => e.UndeclaredBalance).HasConversion(v => v.Amount, v => new Money(v)).HasPrecision(18, 2);
                    b.Property(e => e.Title).HasConversion(v => v.Value, v => new Title(v), semantics);
                    b.Property(e => e.When).HasConversion(v => v.DateTime, v => new DateTimeOffset(v), semantics);
                    b.Property(e => e.CountAsText).HasConversion<string>();
                    b.Property(e => e.AmountAsCents).HasConversion(v => (int)(v * 100), v => v / 100m, semantics);
                    b.Property(e => e.Code).HasConversion(
                        v => "x:" + v,
                        v => v.Substring(2),
                        new ProviderValueSemantics(
                            preservesEquality: true,
                            preservesOrder: true,
                            new ProviderValueExpressionFormat<string, string>(v => v.Substring(2), v => "x:" + v)));
                    b.ComplexProperty(
                        e => e.Details,
                        d => d.Property(e => e.Balance).HasConversion(v => v.Amount, v => new Money(v), semantics).HasPrecision(18, 2));
                    b.ComplexProperty(
                        e => e.JsonDetails,
                        d =>
                        {
                            d.ToJson();
                            d.Property(e => e.Balance).HasConversion(v => v.Amount, v => new Money(v), semantics).HasPrecision(18, 2);
                        });
                });
        }

        protected override Task SeedAsync(PoolableDbContext context)
        {
            context.AddRange(SettersData.Create());

            return context.SaveChangesAsync();
        }
    }

    public readonly record struct Money(decimal Amount)
    {
        public static Money FromCents(int cents)
            => new(cents / 100m);
    }

    public record Title(string Value);

    public class SettersDetails
    {
        public Money Balance { get; set; }
    }

    public class SettersEntity
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public int CountAsText { get; set; }
        public decimal AmountAsCents { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public Money Balance { get; set; }
        public Money? NullableBalance { get; set; }
        public Money UndeclaredBalance { get; set; }
        public Title Title { get; set; }
        public DateTimeOffset When { get; set; }
        public SettersDetails Details { get; set; }
        public SettersDetails JsonDetails { get; set; }
    }

    private static class SettersData
    {
        public static List<SettersEntity> Create()
            => [Create(1, 10.25m), Create(2, 20.5m), Create(3, -3m)];

        private static SettersEntity Create(int id, decimal amount)
            => new()
            {
                Id = id,
                Count = id * 7,
                CountAsText = id * 9,
                AmountAsCents = amount,
                Name = "Name" + id,
                Code = "C" + id,
                Balance = new Money(amount),
                NullableBalance = id == 2 ? null : new Money(amount + 1),
                UndeclaredBalance = new Money(amount),
                Title = new Title("T" + id),
                When = new DateTimeOffset(new DateTime(2023, 5, id, 23, 30, 0)),
                Details = new SettersDetails { Balance = new Money(amount * 3) },
                JsonDetails = new SettersDetails { Balance = new Money(amount * 4) }
            };
    }
}
