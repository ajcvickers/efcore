// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using ExpressionExtensions = Microsoft.EntityFrameworkCore.Query.ExpressionExtensions;

namespace Microsoft.EntityFrameworkCore.Sqlite.Query.Internal;

/// <summary>
///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
///     the same compatibility standards as public APIs. It may be changed or removed without notice in
///     any release. You should only use it directly in your code with extreme caution and knowing that
///     doing so can result in application failures when updating to a new Entity Framework Core release.
/// </summary>
public class SqliteSqlExpressionFactory : SqlExpressionFactory
{
    private readonly RelationalTypeMapping _boolTypeMapping;

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public SqliteSqlExpressionFactory(SqlExpressionFactoryDependencies dependencies)
        : base(dependencies)
        => _boolTypeMapping = dependencies.TypeMappingSource.FindMapping(typeof(bool), dependencies.Model)!;

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual SqlExpression Strftime(
        Type returnType,
        string format,
        SqlExpression timestring,
        IEnumerable<SqlExpression>? modifiers = null,
        RelationalTypeMapping? typeMapping = null)
    {
        modifiers ??= [];

        // If the inner call is another strftime then shortcut a double call
        if (timestring is SqlFunctionExpression { Name: "rtrim" } rtrimFunction
            && rtrimFunction.Arguments!.Count == 2
            && rtrimFunction.Arguments[0] is SqlFunctionExpression { Name: "rtrim" } rtrimFunction2
            && rtrimFunction2.Arguments!.Count == 2
            && rtrimFunction2.Arguments[0] is SqlFunctionExpression { Name: "strftime" } strftimeFunction
            && strftimeFunction.Arguments!.Count > 1)
        {
            // Use its timestring parameter directly in place of ours
            timestring = strftimeFunction.Arguments[1];

            // Prepend its modifier arguments (if any) to the current call
            modifiers = strftimeFunction.Arguments.Skip(2).Concat(modifiers);
        }

        if (timestring is SqlFunctionExpression { Name: "date" } dateFunction)
        {
            timestring = dateFunction.Arguments![0];
            modifiers = dateFunction.Arguments.Skip(1).Concat(modifiers);
        }

        var finalArguments = new[] { Constant(format), timestring }.Concat(modifiers);

        return Function(
            "strftime",
            finalArguments,
            nullable: true,
            argumentsPropagateNullability: finalArguments.Select(_ => true),
            returnType,
            typeMapping);
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual SqlExpression Date(
        Type returnType,
        SqlExpression timestring,
        IEnumerable<SqlExpression>? modifiers = null,
        RelationalTypeMapping? typeMapping = null)
    {
        modifiers ??= [];

        if (timestring is SqlFunctionExpression { Name: "date" } dateFunction)
        {
            timestring = dateFunction.Arguments![0];
            modifiers = dateFunction.Arguments.Skip(1).Concat(modifiers);
        }

        var finalArguments = new[] { timestring }.Concat(modifiers);

        return Function(
            "date",
            finalArguments,
            nullable: true,
            argumentsPropagateNullability: finalArguments.Select(_ => true),
            returnType,
            typeMapping);
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual GlobExpression Glob(SqlExpression match, SqlExpression pattern)
    {
        var inferredTypeMapping = ExpressionExtensions.InferTypeMapping(match, pattern)
            ?? Dependencies.TypeMappingSource.FindMapping(match.Type, Dependencies.Model);

        match = ApplyTypeMapping(match, inferredTypeMapping);
        pattern = ApplyTypeMapping(pattern, inferredTypeMapping);

        return new GlobExpression(match, pattern, _boolTypeMapping);
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual RegexpExpression Regexp(SqlExpression match, SqlExpression pattern)
    {
        var inferredTypeMapping = ExpressionExtensions.InferTypeMapping(match, pattern)
            ?? Dependencies.TypeMappingSource.FindMapping(match.Type, Dependencies.Model);

        match = ApplyTypeMapping(match, inferredTypeMapping);
        pattern = ApplyTypeMapping(pattern, inferredTypeMapping);

        return new RegexpExpression(match, pattern, _boolTypeMapping);
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    // SPIKE 3: DateTime (text 'yyyy-MM-dd HH:mm:ss[.fffffff]') to ticks:
    // (CAST(strftime('%s', x) AS INTEGER) + 62135596800) * 10000000 + CAST(substr(substr(x, 21) || '0000000', 1, 7) AS INTEGER)
    public override SqlExpression? EncodeNativeValue(SqlExpression native, RelationalTypeMapping storedTypeMapping)
    {
        if (storedTypeMapping.Converter?.QueryFacts?.Format != ValueConverterStoredFormat.Ticks
            || native.Type.UnwrapNullableType() != typeof(DateTime))
        {
            return base.EncodeNativeValue(native, storedTypeMapping);
        }

        var typeMappingSource = Dependencies.TypeMappingSource;
        var longTypeMapping = typeMappingSource.FindMapping(typeof(long))!;
        var intTypeMapping = typeMappingSource.FindMapping(typeof(int))!;
        var stringTypeMapping = typeMappingSource.FindMapping(typeof(string))!;
        var seconds = Convert(
            Function(
                "strftime", [Constant("%s", stringTypeMapping), native],
                nullable: true, argumentsPropagateNullability: [false, true], typeof(string), stringTypeMapping),
            typeof(long), longTypeMapping);
        var fractionText = Function(
            "substr",
            [
                Add(
                    Function(
                        "substr", [native, Constant(21, intTypeMapping)],
                        nullable: true, argumentsPropagateNullability: [true, false], typeof(string), stringTypeMapping),
                    Constant("0000000", stringTypeMapping), stringTypeMapping),
                Constant(1, intTypeMapping), Constant(7, intTypeMapping)
            ],
            nullable: true, argumentsPropagateNullability: [true, false, false], typeof(string), stringTypeMapping);
        var ticks = Add(
            Multiply(
                Add(seconds, Constant(62135596800L, longTypeMapping), longTypeMapping),
                Constant(10000000L, longTypeMapping), longTypeMapping),
            Convert(fractionText, typeof(long), longTypeMapping),
            longTypeMapping);

        return new ClrTypeChangeExpression(ticks, native.Type, storedTypeMapping);
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    // SPIKE: SQLite's own decimal is text, so a decimal stored as a string needs no cast. It does need the EF_DECIMAL collation,
    // because the converter's text is not the one spelling per value that the native mapping writes.
    protected override SqlExpression? DecodeInvariantText(
        SqlExpression stored,
        Type modelClrType,
        RelationalTypeMapping nativeTypeMapping)
        => modelClrType == typeof(decimal)
            ? new CollateExpression(new ClrTypeChangeExpression(stored, modelClrType, nativeTypeMapping), "EF_DECIMAL")
            : base.DecodeInvariantText(stored, modelClrType, nativeTypeMapping);

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [return: NotNullIfNotNull(nameof(sqlExpression))]
    public override SqlExpression? ApplyTypeMapping(SqlExpression? sqlExpression, RelationalTypeMapping? typeMapping)
        => sqlExpression is not { TypeMapping: null }
            ? sqlExpression
            : sqlExpression switch
            {
                GlobExpression globExpression => ApplyTypeMappingOnGlob(globExpression),
                RegexpExpression regexpExpression => ApplyTypeMappingOnRegexp(regexpExpression),
                _ => base.ApplyTypeMapping(sqlExpression, typeMapping)
            };

    private SqlExpression ApplyTypeMappingOnGlob(GlobExpression globExpression)
    {
        var inferredTypeMapping = ExpressionExtensions.InferTypeMapping(globExpression.Match, globExpression.Pattern)
            ?? Dependencies.TypeMappingSource.FindMapping(globExpression.Match.Type, Dependencies.Model);

        var match = ApplyTypeMapping(globExpression.Match, inferredTypeMapping);
        var pattern = ApplyTypeMapping(globExpression.Pattern, inferredTypeMapping);

        return match != globExpression.Match || pattern != globExpression.Pattern || globExpression.TypeMapping != _boolTypeMapping
            ? new GlobExpression(match, pattern, _boolTypeMapping)
            : globExpression;
    }

    private SqlExpression? ApplyTypeMappingOnRegexp(RegexpExpression regexpExpression)
    {
        var inferredTypeMapping = ExpressionExtensions.InferTypeMapping(regexpExpression.Match, regexpExpression.Pattern)
            ?? Dependencies.TypeMappingSource.FindMapping(regexpExpression.Match.Type, Dependencies.Model);

        var match = ApplyTypeMapping(regexpExpression.Match, inferredTypeMapping);
        var pattern = ApplyTypeMapping(regexpExpression.Pattern, inferredTypeMapping);

        return match != regexpExpression.Match || pattern != regexpExpression.Pattern || regexpExpression.TypeMapping != _boolTypeMapping
            ? new RegexpExpression(match, pattern, _boolTypeMapping)
            : regexpExpression;
    }
}
