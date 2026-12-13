// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

/// <summary>
///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
///     the same compatibility standards as public APIs. It may be changed or removed without notice in
///     any release. You should only use it directly in your code with extreme caution and knowing that
///     doing so can result in application failures when updating to a new Entity Framework Core release.
/// </summary>
public class SqlServerSqlExpressionFactory : SqlExpressionFactory
{
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public SqlServerSqlExpressionFactory(
        SqlExpressionFactoryDependencies dependencies)
        : base(dependencies)
        => _typeMappingSource = dependencies.TypeMappingSource;

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    // SPIKE 3: DateTime to ticks, exactly:
    // DATEDIFF_BIG(microsecond, '0001-01-01', x) * 10 + DATEPART(nanosecond, x) % 1000 / 100
    public override SqlExpression? EncodeNativeValue(SqlExpression native, RelationalTypeMapping storedTypeMapping)
    {
        if (storedTypeMapping.Converter?.QueryFacts?.Format != ValueConverterStoredFormat.Ticks
            || native.Type.UnwrapNullableType() != typeof(DateTime))
        {
            return base.EncodeNativeValue(native, storedTypeMapping);
        }

        var longTypeMapping = _typeMappingSource.FindMapping(typeof(long))!;
        var intTypeMapping = _typeMappingSource.FindMapping(typeof(int))!;
        var microseconds = Function(
            "DATEDIFF_BIG",
            [Fragment("microsecond"), Fragment("CAST('0001-01-01' AS datetime2)"), native],
            nullable: true, argumentsPropagateNullability: [false, false, true], typeof(long), longTypeMapping);
        var nanoseconds = Function(
            "DATEPART",
            [Fragment("nanosecond"), native],
            nullable: true, argumentsPropagateNullability: [false, true], typeof(int), intTypeMapping);
        var ticks = Add(
            Multiply(microseconds, Constant(10L, longTypeMapping), longTypeMapping),
            Divide(Modulo(nanoseconds, Constant(1000, intTypeMapping), intTypeMapping), Constant(100, intTypeMapping), intTypeMapping),
            longTypeMapping);

        return new ClrTypeChangeExpression(ticks, native.Type, storedTypeMapping);
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    // SPIKE: a decimal cast needs precision and scale, and only the property can supply them.
    protected override RelationalTypeMapping? FindNativeTypeMapping(SqlExpression expression, Type modelClrType)
        => modelClrType != typeof(decimal)
            ? base.FindNativeTypeMapping(expression, modelClrType)
            : FindConvertedProperty(expression) is { } property && property.GetPrecision() is { } precision
                ? _typeMappingSource.FindMapping(typeof(decimal), storeTypeName: null, precision: precision, scale: property.GetScale() ?? 0)
                : throw new InvalidOperationException(
                    "SPIKE: a decimal stored as a string can only be compared by value on SQL Server when the property has a "
                    + "configured precision and scale. Call 'HasPrecision' on the property.");

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [return: NotNullIfNotNull(nameof(sqlExpression))]
    public override SqlExpression? ApplyTypeMapping(SqlExpression? sqlExpression, RelationalTypeMapping? typeMapping)
        => sqlExpression switch
        {
            null or { TypeMapping: not null } => sqlExpression,

            AtTimeZoneExpression e => ApplyTypeMappingOnAtTimeZone(e, typeMapping),

            _ => base.ApplyTypeMapping(sqlExpression, typeMapping)
        };

    private SqlExpression ApplyTypeMappingOnAtTimeZone(AtTimeZoneExpression atTimeZoneExpression, RelationalTypeMapping? typeMapping)
    {
        var operandTypeMapping = typeMapping is null
            ? null
            : atTimeZoneExpression.Operand.Type == typeof(DateTimeOffset)
                ? typeMapping
                : atTimeZoneExpression.Operand.Type == typeof(DateTime)
                    ? _typeMappingSource.FindMapping(typeof(DateTime), "datetime2", precision: typeMapping.Precision)
                    : null;

        return new AtTimeZoneExpression(
            operandTypeMapping is null ? atTimeZoneExpression.Operand : ApplyTypeMapping(atTimeZoneExpression.Operand, operandTypeMapping),
            atTimeZoneExpression.TimeZone,
            atTimeZoneExpression.Type,
            typeMapping);
    }
}
