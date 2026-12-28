// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Query;

#nullable disable

// A combination of flags that is stored as text is stored as a list of the names of the flags in it, or as the text of its number
// where some of its bits have no name.
public abstract class ConvertedValuesFlagsQueryRelationalTestBase<TFixture>(TFixture fixture) : QueryTestBase<TFixture>(fixture)
    where TFixture : ConvertedValuesFlagsQueryRelationalTestBase<TFixture>.ConvertedValuesFlagsQueryFixtureBase, new()
{
    [Fact]
    public virtual async Task Where_HasFlag_constant()
    {
        await AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.Access.HasFlag(FileAccess.Read)).Select(e => e.Id));

        AssertConverted();
    }

    [Fact]
    public virtual Task Where_not_HasFlag_constant()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => !e.Access.HasFlag(FileAccess.Write)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_HasFlag_value_that_is_a_combination_with_a_name()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.Access.HasFlag(FileAccess.ReadWrite)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_HasFlag_value_that_is_a_combination_with_no_name()
        => AssertQueryScalar(
            ss => ss.Set<FlagsEntity>().Where(e => e.Access.HasFlag(FileAccess.Read | FileAccess.Delete)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_HasFlag_zero()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.Access.HasFlag(FileAccess.None)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_HasFlag_name_with_a_wildcard()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.Access.HasFlag(FileAccess.Read_All)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_HasFlag_parameter()
    {
        var flag = FileAccess.Delete;

        return AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.Access.HasFlag(flag)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_HasFlag_column_stored_as_number()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.Access.HasFlag(e.AccessAsNumber)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_parameter_HasFlag_column()
    {
        var value = FileAccess.ReadWrite;

        return AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => value.HasFlag(e.Access)).Select(e => e.Id));
    }

    [Fact]
    public virtual Task Where_nullable_HasFlag_constant()
        => AssertQueryScalar(
            ss => ss.Set<FlagsEntity>()
                .Where(e => e.NullableAccess != null && e.NullableAccess.Value.HasFlag(FileAccess.Read))
                .Select(e => e.Id));

    [Fact]
    public virtual Task Where_nullable_bitwise_and_not_equal_to_constant()
        => AssertQueryScalar(
            ss => ss.Set<FlagsEntity>().Where(e => (e.NullableAccess & FileAccess.Read) != FileAccess.Read).Select(e => e.Id));

    [Fact]
    public virtual Task Where_byte_enum_HasFlag_constant()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.ByteFlags.HasFlag(ByteFlags.High)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_long_enum_HasFlag_constant()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.LongFlags.HasFlag(LongFlags.High)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_enum_with_all_bits_set_HasFlag_constant()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.SignedFlags.HasFlag(SignedFlags.Second)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_fixed_length_HasFlag_constant()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.FixedLengthAccess.HasFlag(FileAccess.Delete)).Select(e => e.Id));

    [Fact]
    public virtual Task Where_bitwise_and_not_equal_to_zero()
        => AssertQueryScalar(
            ss => ss.Set<FlagsEntity>().Where(e => (e.Access & (FileAccess.Write | FileAccess.Delete)) != 0).Select(e => e.Id));

    [Fact]
    public virtual Task Select_cast_to_int()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().OrderBy(e => e.Id).Select(e => (int)e.Access), assertOrder: true);

    [Fact]
    public virtual Task Select_nullable_cast_to_int()
        => AssertQuery(
            ss => ss.Set<FlagsEntity>().Select(e => new { e.Id, Access = (int?)e.NullableAccess }), elementSorter: e => e.Id);

    [Fact]
    public virtual Task Select_bitwise_or()
        => AssertQueryScalar(
            ss => ss.Set<FlagsEntity>().OrderBy(e => e.Id).Select(e => e.Access | FileAccess.Delete), assertOrder: true);

    [Fact]
    public virtual Task OrderBy_flags()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().OrderBy(e => e.Access).Select(e => e.Id), assertOrder: true);

    [Fact]
    public virtual Task Where_greater_than_constant()
        => AssertQueryScalar(ss => ss.Set<FlagsEntity>().Where(e => e.Access > FileAccess.ReadWrite).Select(e => e.Id));

    [Fact]
    public virtual async Task Where_equal_to_constant_compares_provider_values()
    {
        await AssertQueryScalar(
            ss => ss.Set<FlagsEntity>().Where(e => e.Access == (FileAccess.Read | FileAccess.Delete)).Select(e => e.Id));

        Assert.DoesNotContain(
            Fixture.ListLoggerFactory.Log,
            l => l.Id == CoreEventId.ProviderValueConvertedInQuery || l.Id == CoreEventId.ProviderValueUsedInQueryWarning);
    }

    // No signed number holds every value of the enum, and the databases have no bitwise operators for anything else.
    [Fact]
    public virtual Task OrderBy_ulong_enum_orders_provider_values()
        => AssertOrdersProviderValues(ss => ss.OrderBy(e => e.ULongFlags).Select(e => e.Id));

    // The databases ignore the case of the names that they look for.
    [Fact]
    public virtual Task OrderBy_enum_with_names_that_differ_by_case_orders_provider_values()
        => AssertOrdersProviderValues(ss => ss.OrderBy(e => e.CaseFlags).Select(e => e.Id));

    private async Task AssertOrdersProviderValues(Func<IQueryable<FlagsEntity>, IQueryable<int>> query)
    {
        using var context = Fixture.CreateContext();

        await query(context.Set<FlagsEntity>()).ToListAsync();

        Assert.Single(Fixture.ListLoggerFactory.Log, l => l.Id == CoreEventId.ProviderValueUsedInQueryWarning);
    }

    private void AssertConverted()
    {
        Assert.Single(Fixture.ListLoggerFactory.Log, l => l.Id == CoreEventId.ProviderValueConvertedInQuery);
        Assert.DoesNotContain(Fixture.ListLoggerFactory.Log, l => l.Id == CoreEventId.ProviderValueUsedInQueryWarning);
    }

    public abstract class ConvertedValuesFlagsQueryFixtureBase : QueryFixtureBase<FlagsContext>
    {
        private FlagsData _expectedData;

        protected override string StoreName
            => "ConvertedValuesFlagsQueryTest";

        protected override void OnModelCreating(ModelBuilder modelBuilder, DbContext context)
            => modelBuilder.Entity<FlagsEntity>(
                b =>
                {
                    b.Property(e => e.Id).ValueGeneratedNever();
                    b.Property(e => e.Access).HasConversion<string>();
                    b.Property(e => e.NullableAccess).HasConversion<string>();
                    b.Property(e => e.FixedLengthAccess).HasConversion<string>().HasMaxLength(60).IsFixedLength();
                    b.Property(e => e.ByteFlags).HasConversion<string>();
                    b.Property(e => e.LongFlags).HasConversion<string>();
                    b.Property(e => e.SignedFlags).HasConversion<string>();
                    b.Property(e => e.ULongFlags).HasConversion<string>();
                    b.Property(e => e.CaseFlags).HasConversion<string>();
                });

        protected override bool ShouldLogCategory(string logCategory)
            => logCategory == DbLoggerCategory.Query.Name;

        public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
            => base.AddOptions(builder).ConfigureWarnings(
                w => w.Log(CoreEventId.ProviderValueUsedInQueryWarning));

        protected override Task SeedAsync(FlagsContext context)
        {
            context.AddRange(new FlagsData().Entities);
            return context.SaveChangesAsync();
        }

        public override ISetSource GetExpectedData()
            => _expectedData ??= new FlagsData();

        public override IReadOnlyDictionary<Type, object> EntitySorters { get; } = new Dictionary<Type, Func<object, object>>
        {
            { typeof(FlagsEntity), e => ((FlagsEntity)e)?.Id }
        }.ToDictionary(e => e.Key, e => (object)e.Value);

        public override IReadOnlyDictionary<Type, object> EntityAsserters { get; } = new Dictionary<Type, Action<object, object>>
        {
            { typeof(FlagsEntity), (e, a) => Assert.Equal(((FlagsEntity)e)?.Id, ((FlagsEntity)a)?.Id) }
        }.ToDictionary(e => e.Key, e => (object)e.Value);
    }

    public class FlagsContext(DbContextOptions options) : PoolableDbContext(options);

    // One name is part of another, one is that of two flags, and one has a character that is a wildcard, which matches another name.
    [Flags]
    public enum FileAccess
    {
        None = 0,
        Read = 1,
        Write = 2,
        ReadWrite = 3,
        Delete = 4,
        Read_All = 8,
        ReadXAll = 16
    }

    [Flags]
    public enum ByteFlags : byte
    {
        Low = 1,
        High = 128
    }

    [Flags]
    public enum LongFlags : long
    {
        Low = 1,
        High = 1L << 40
    }

    [Flags]
    public enum SignedFlags
    {
        First = 1,
        Second = 2,
        All = -1
    }

    [Flags]
    public enum ULongFlags : ulong
    {
        Low = 1,
        High = 1UL << 63
    }

    [Flags]
    public enum CaseFlags
    {
        Read = 1,
        READ = 2
    }

    public class FlagsEntity
    {
        public int Id { get; set; }
        public FileAccess Access { get; set; }
        public FileAccess? NullableAccess { get; set; }
        public FileAccess FixedLengthAccess { get; set; }
        public FileAccess AccessAsNumber { get; set; }
        public ByteFlags ByteFlags { get; set; }
        public LongFlags LongFlags { get; set; }
        public SignedFlags SignedFlags { get; set; }
        public ULongFlags ULongFlags { get; set; }
        public CaseFlags CaseFlags { get; set; }
    }

    public class FlagsData : ISetSource
    {
        // 64 is a flag with no name, so a value that has it is stored as the text of its number.
        public IReadOnlyList<FlagsEntity> Entities { get; } =
        [
            Create(1, FileAccess.None),
            Create(2, FileAccess.Read),
            Create(3, FileAccess.Read | FileAccess.Write),
            Create(4, FileAccess.Read | FileAccess.Delete),
            Create(5, FileAccess.ReadWrite | FileAccess.Delete),
            Create(6, FileAccess.Read_All),
            Create(7, FileAccess.ReadXAll),
            Create(8, (FileAccess)64),
            Create(9, (FileAccess)64 | FileAccess.Read),
            Create(10, FileAccess.Delete | FileAccess.Read_All | FileAccess.ReadXAll),
            Create(11, FileAccess.Write)
        ];

        public IQueryable<TEntity> Set<TEntity>()
            where TEntity : class
            => typeof(TEntity) == typeof(FlagsEntity)
                ? (IQueryable<TEntity>)Entities.AsQueryable()
                : throw new InvalidOperationException("Invalid entity type: " + typeof(TEntity));

        private static FlagsEntity Create(int id, FileAccess access)
            => new()
            {
                Id = id,
                Access = access,
                NullableAccess = id % 4 == 0 ? null : access,
                FixedLengthAccess = access,
                AccessAsNumber = id % 2 == 0 ? FileAccess.Read : FileAccess.Delete,
                ByteFlags = (ByteFlags)((id % 2) | (id % 3 == 0 ? 128 : 0)),
                LongFlags = (LongFlags)(id % 2) | (id % 3 == 0 ? LongFlags.High : 0),
                SignedFlags = id % 5 == 0 ? SignedFlags.All : id == 7 ? (SignedFlags)(-2) : (SignedFlags)(id % 4),
                ULongFlags = id % 2 == 0 ? ULongFlags.Low : ULongFlags.High,
                CaseFlags = (CaseFlags)(id % 4)
            };
    }
}
