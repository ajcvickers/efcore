// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Microsoft.EntityFrameworkCore.Query;

public partial class RelationalSqlTranslatingExpressionVisitor
{
    // An expression that is the value converter's own conversion to the provider, applied to a value-converted value, is the
    // provider value itself: the Ticks of a DateTime that is stored as its ticks, or the member of a wrapper type that is stored
    // as what it wraps. It needs no translation of the member or method, and it is the column as it is stored. A conversion
    // that uses the context is never matched, since no expression in a query contains the parameter that stands for it.
    //
    // The operand has to be the stored value itself, a column, and not something that the database computes from one: the
    // computation is the translator's, and a function that gives its result the type mapping of its operand would otherwise be
    // dropped. A conversion that does not change the type of the value (a trim, a case change, a time zone) is not matched either:
    // the member or method is translated as it was, since what is stored is a normalized value, and what is read back can be
    // more than the inverse of what is written, such as the kind of a date.
    //
    // Where the provider type is itself converted, which composes the two converters, the first of them can be the conversion.
    // The value is then the column as the rest of the converters read it: a value of the provider type of the first one.
    private bool TryBindToProviderValue(
        Expression node,
        Expression? operand,
        Expression? translatedOperand,
        [NotNullWhen(true)] out SqlExpression? providerValue)
    {
        if (operand is not null
            && translatedOperand is SqlExpression { TypeMapping: { Converter: { } converter } typeMapping } sqlOperand
            && sqlOperand is ColumnExpression or JsonScalarExpression or ScalarSubqueryExpression
            && operand.Type.UnwrapNullableType() != node.Type.UnwrapNullableType()
            && TryMatchConversion(converter, node, operand, out var remainder)
            && remainder?.ConvertsNulls != true
            && FindProviderTypeMapping(typeMapping) is { } providerTypeMapping)
        {
            providerValue = new ClrTypeChangeExpression(
                sqlOperand,
                node.Type.UnwrapNullableType(),
                remainder is null ? providerTypeMapping : (RelationalTypeMapping)providerTypeMapping.WithComposedConverter(remainder));
            return true;
        }

        providerValue = null;
        return false;
    }

    // The reverse, for a value that is compared with a value-converted one and is not translated itself: where it is that
    // converter's own conversion from the provider, applied to something that the database computes, it is a value whose
    // provider value is what the conversion is applied to. A custom type made from the current time is such a value.
    // What the conversion is applied to need not be a value that the converter writes, and a conversion can read two provider
    // values as one model value. So this is done only where the converter says that its provider values compare as the model
    // values do, which a converter that says nothing has not said.
    private SqlExpression? TryBindFromProviderValue(
        Expression node,
        Expression? translatedNode,
        Expression? translatedOther,
        bool ordering)
    {
        if (translatedNode is SqlExpression
            || translatedOther is not SqlExpression
            {
                TypeMapping: { Converter: { ConvertsNulls: false } converter, ProviderValueSemantics: { } semantics } typeMapping
            }
            || !(ordering ? semantics.PreservesOrder : semantics.PreservesEquality)
            || converter.ConvertFromProviderExpression is not { Parameters: [var parameter, var context], Body: var body }
            || UsesContext(body, context)
            || body.Type != node.Type
            || FindProviderTypeMapping(typeMapping) is not { } providerTypeMapping)
        {
            return null;
        }

        var finder = new ProviderValueOperandFinder(parameter, body, node);
        finder.Visit(node);

        if (finder.Operand is not { } operand
            || Visit(operand) is not SqlExpression providerValue)
        {
            return null;
        }

        // What the conversion is applied to can itself be value-converted to another kind of value. Its model value is the
        // provider value here, so where the provider cannot convert it, nothing is bound.
        if (providerValue.TypeMapping is { Converter: { } operandConverter }
            && !IsDefaultConversion(operandConverter))
        {
            if (TranslateFromProviderValue(providerValue) is not { } unconvertedOperand)
            {
                return null;
            }

            providerValue = unconvertedOperand;
        }

        return new ClrTypeChangeExpression(
            _sqlExpressionFactory.ApplyTypeMapping(providerValue, providerTypeMapping), node.Type, typeMapping);
    }

    // A conversion that uses the context is not one that an expression in a query can be.
    private static bool UsesContext(Expression conversion, ParameterExpression context)
        => ReplacingExpressionVisitor.Replace(context, Expression.Constant(null, context.Type), conversion) != conversion;

    // Finds the outermost expression that the conversion is applied to, if the whole is the conversion of anything.
    private sealed class ProviderValueOperandFinder(ParameterExpression parameter, Expression conversion, Expression whole)
        : ExpressionVisitor
    {
        public Expression? Operand { get; private set; }

        [return: NotNullIfNotNull(nameof(node))]
        public override Expression? Visit(Expression? node)
        {
            if (Operand is not null
                || node is null)
            {
                return node;
            }

            if (node != whole
                && node.Type == parameter.Type
                && ExpressionEqualityComparer.Instance.Equals(ReplacingExpressionVisitor.Replace(parameter, node, conversion), whole))
            {
                Operand = node;
                return node;
            }

            return base.Visit(node);
        }
    }

    // Makes a value that a member, a method, a cast, arithmetic or a sum is to compute with the model value: where it is value-
    // converted to another kind of value, the result is the value as the database would hold it with no value converter. A
    // number that is stored as another type of number is computed with as it is. Where the provider cannot convert the
    // provider value it is returned as it is, which is what was computed with before converters said anything about their
    // provider values. The result can be wrong, hence the warning where the converter does say something. Where what
    // computes with the value is a member or a method, which the provider may yet decline to translate, the warning waits
    // until it has been translated.
    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [EntityFrameworkInternal]
    public virtual SqlExpression ConvertToComputable(SqlExpression expression)
        => ConvertToComputable(expression, usedAsStored: null);

    private SqlExpression ConvertToComputable(SqlExpression expression, List<SqlExpression>? usedAsStored)
    {
        if (expression.TypeMapping is not { ProviderValueSemantics: not null, Converter: { } converter }
            || IsStoredAsItsNumber(expression)
            || IsDefaultConversion(converter))
        {
            return expression;
        }

        if (TranslateFromProviderValue(expression) is { } unconverted)
        {
            return unconverted;
        }

        if (usedAsStored is null)
        {
            _queryCompilationContext.Logger.ProviderValueUsedInQueryWarning(converter, expression, FindConvertedProperty(expression));
        }
        else
        {
            usedAsStored.Add(expression);
        }

        return expression;
    }

    private void LogUsedAsStored(List<SqlExpression> usedAsStored)
    {
        foreach (var expression in usedAsStored)
        {
            _queryCompilationContext.Logger.ProviderValueUsedInQueryWarning(
                expression.TypeMapping!.Converter!, expression, FindConvertedProperty(expression));
        }
    }

    // Makes a value-converted bool that is used as a condition by itself, with nothing to compare it with, the model value.
    // Such a condition is otherwise tested as a comparison with the provider value of true, which is right only where the
    // provider values are equal as the model values are. Where they are not and the provider cannot convert the provider value,
    // it is returned as it is, with the warning.
    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [EntityFrameworkInternal]
    public virtual SqlExpression ConvertToCondition(SqlExpression expression)
        => expression is ColumnExpression or JsonScalarExpression or SqlFunctionExpression
            && expression.Type.UnwrapNullableType() == typeof(bool)
            && !ProviderValueCompares(expression, ordering: false)
                ? ConvertFromProviderValue(expression)
                : expression;

    // Makes two values that become one value, as the operands of COALESCE and the results of a conditional do, the same kind
    // of value: a value-converted one next to a value that the database computes would otherwise be given the type mapping of
    // the other by inference, as if both were stored alike.
    private (SqlExpression First, SqlExpression Second) AlignPassedThroughValues(SqlExpression first, SqlExpression second)
    {
        var unconvertedFirst = MapComputedValueAsUnconverted(first, second);
        var unconvertedSecond = MapComputedValueAsUnconverted(second, unconvertedFirst);

        return unconvertedFirst.TypeMapping is null
            || unconvertedSecond.TypeMapping is null
            || HasSameProviderForm(unconvertedFirst, unconvertedSecond)
            || (IsStoredAsItsNumber(unconvertedFirst) && IsStoredAsItsNumber(unconvertedSecond))
                ? (first, second)
                : AlignDifferentProviderForms(unconvertedFirst, unconvertedSecond);
    }

    // Makes a value that is to be stored in a value-converted column the provider value, where it is a value that the
    // database computes from model values. Where the provider cannot convert it, it is stored as it is, with the warning.
    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [EntityFrameworkInternal]
    public virtual SqlExpression ConvertToStorable(SqlExpression value, ColumnExpression column)
    {
        var unconvertedValue = value.Type.UnwrapNullableType() == column.Type.UnwrapNullableType()
            ? MapComputedValueAsUnconverted(value, column)
            : value;

        if (!IsUnconvertedValueOf(unconvertedValue, column))
        {
            return value;
        }

        value = unconvertedValue;
        if (TryConvertToProviderValue(value, column) is { } providerValue)
        {
            return providerValue;
        }

        _queryCompilationContext.Logger.ProviderValueUsedInQueryWarning(
            column.TypeMapping!.Converter!, column, FindConvertedProperty(column));

        return value;
    }

    // The operands of a method that the method computes with. An operand that the method is declared to take as any type, as
    // EF.Functions.Collate does, is passed through to the database as it is. So are those of a function that the model maps,
    // which is declared in terms of what the database holds.
    private void ConvertToComputable(
        MethodInfo method, ref SqlExpression? instance, List<SqlExpression> arguments, List<SqlExpression> usedAsStored)
    {
        // Equals is a comparison, which is made with the provider values where they compare as the model values do.
        if (_model.FindDbFunction(method) is not null
            || method.Name == nameof(Equals)
            || IsBetweenStoredValues(method, instance, arguments))
        {
            return;
        }

        // The text of an enum is translated from either form by the translator, and the text of anything else that is stored
        // as text is that text.
        if (instance is not null
            && !(method.Name == nameof(ToString)
                && (instance.Type.UnwrapNullableType().IsEnum
                    || instance.TypeMapping?.Converter?.ProviderClrType.UnwrapNullableType() == typeof(string))))
        {
            instance = ConvertToComputable(instance, usedAsStored);
        }

        var parameters = (method.IsGenericMethod ? method.GetGenericMethodDefinition() : method).GetParameters();

        // Arguments that are not translated as scalars, such as the source of an aggregate, are not in the list.
        if (parameters.Length != arguments.Count)
        {
            return;
        }

        for (var i = 0; i < arguments.Count; i++)
        {
            var parameterType = parameters[i].ParameterType;
            if (!parameterType.IsGenericParameter
                && parameterType != typeof(object))
            {
                arguments[i] = ConvertToComputable(arguments[i], usedAsStored);
            }
        }
    }

    // TimeOnly.IsBetween does nothing but compare, so it is given the provider values where all of them are stored alike and sort
    // like the times, as the operands of a comparison are.
    private bool IsBetweenStoredValues(MethodInfo method, SqlExpression? instance, List<SqlExpression> arguments)
    {
        if (method.DeclaringType != typeof(TimeOnly)
            || method.Name != nameof(TimeOnly.IsBetween)
            || instance is null)
        {
            return false;
        }

        // A parameter or a constant has no type mapping yet. It is given that of the others.
        SqlExpression? first = null;
        foreach (var operand in arguments.Prepend(instance))
        {
            if (operand.TypeMapping is null)
            {
                continue;
            }

            first ??= operand;
            if (!ProviderValueCompares(operand, ordering: true)
                || !HasSameProviderForm(first, operand))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsArithmetic(ExpressionType operatorType, Type type)
        => operatorType is ExpressionType.Add or ExpressionType.Subtract or ExpressionType.Multiply or ExpressionType.Divide
                or ExpressionType.Modulo
            || operatorType is ExpressionType.And or ExpressionType.Or or ExpressionType.ExclusiveOr or ExpressionType.LeftShift
                or ExpressionType.RightShift
            && type.UnwrapNullableType() != typeof(bool);

    // The remainder is what converts the value that the conversion makes to what is stored, if the conversion is only the first
    // of the converters that a composed converter is made of.
    private static bool TryMatchConversion(ValueConverter converter, Expression node, Expression operand, out ValueConverter? remainder)
    {
        remainder = null;

        if (converter.ConvertsNulls)
        {
            return false;
        }

        if (converter.ConvertToProviderExpression is { Parameters: [var parameter, _], Body: var body }
            && body.NodeType == node.NodeType
            && body.Type == node.Type
            && parameter.Type == operand.Type
            && ExpressionEqualityComparer.Instance.Equals(ReplacingExpressionVisitor.Replace(parameter, operand, body), node))
        {
            return true;
        }

#pragma warning disable EF1001 // Internal EF Core API usage.
        if (converter is ICompositeValueConverter { FirstConverter: var first, SecondConverter: var second }
            && TryMatchConversion(first, node, operand, out var firstRemainder))
        {
            remainder = firstRemainder is null ? second : firstRemainder.ComposeWith(second);
            return true;
        }
#pragma warning restore EF1001 // Internal EF Core API usage.

        return false;
    }
}
