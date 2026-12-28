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
        => translatedNode is not SqlExpression && translatedOther is SqlExpression { TypeMapping: { } typeMapping }
            ? TryBindFromProviderValue(node, typeMapping, ordering)
            : null;

    private SqlExpression? TryBindFromProviderValue(Expression node, RelationalTypeMapping typeMapping, bool ordering)
    {
        if (typeMapping is not { Converter: { ConvertsNulls: false } converter, ProviderValueSemantics: { } semantics }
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

    // The value that a column is set to, where it is the conversion from the provider of the column's own converter. What that is
    // applied to is then what is stored. It is read back as the value whatever it is, but a comparison only finds it where it is
    // also what the converter writes for the value. As for a comparison, a converter that says nothing about its provider values has
    // not said that it is. A conversion that does not change the type is an expression that is written for other reasons too, such
    // as a part of a text, so it is not matched.
    private SqlExpression? TryBindFromProviderValue(Expression value, ColumnExpression column)
    {
        while (value is UnaryExpression { NodeType: ExpressionType.Convert, Operand: var operand }
               && operand.Type.UnwrapNullableType() == value.Type.UnwrapNullableType())
        {
            value = operand;
        }

        if (column.TypeMapping is not { Converter: { } converter } typeMapping
            || converter.ModelClrType.UnwrapNullableType() == converter.ProviderClrType.UnwrapNullableType())
        {
            return null;
        }

        var translationErrorDetails = TranslationErrorDetails;
        PushTranslationScope(null);
        try
        {
            return TryBindFromProviderValue(value, typeMapping, ordering: false);
        }
        finally
        {
            PopTranslationScope();
            TranslationErrorDetails = translationErrorDetails;
        }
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
    // computes with the value is a member or a method, which the provider may yet decline to translate, the logging waits
    // until it has been translated.
    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [EntityFrameworkInternal]
    public virtual SqlExpression ConvertToComputable(SqlExpression expression)
        => ConvertToComputable(expression, operands: null);

    private SqlExpression ConvertToComputable(
        SqlExpression expression, List<(SqlExpression Expression, bool Converted)>? operands)
    {
        if (!HasDeclaredConversion(expression)
            || IsStoredAsItsNumber(expression))
        {
            return expression;
        }

        var unconverted = TranslateFromProviderValue(expression);
        if (operands is null)
        {
            LogOperand(expression, converted: unconverted is not null);
        }
        else
        {
            operands.Add((expression, Converted: unconverted is not null));
        }

        return unconverted ?? expression;
    }

    private void LogOperands(List<(SqlExpression Expression, bool Converted)> operands)
    {
        foreach (var (expression, converted) in operands)
        {
            LogOperand(expression, converted);
        }
    }

    private void LogOperand(SqlExpression expression, bool converted)
    {
        if (converted)
        {
            LogProviderValueConverted(expression);
        }
        else
        {
            LogProviderValueUsed(expression);
        }
    }

    // Time spans that are all stored as ticks are added and subtracted as the numbers that they are stored as. The result is a time
    // span stored the same way.
    private bool IsArithmeticOnTicks(ExpressionType operatorType, SqlExpression left, SqlExpression right)
    {
        return operatorType is ExpressionType.Add or ExpressionType.Subtract
            && (IsStoredAsTicks(left) && (IsStoredAsTicks(right) || IsParameterOrConstant(right))
                || IsStoredAsTicks(right) && IsParameterOrConstant(left));

        static bool IsStoredAsTicks(SqlExpression expression)
            => expression.Type.UnwrapNullableType() == typeof(TimeSpan)
                && expression.TypeMapping?.ProviderValueSemantics?.Format == ProviderValueFormat.Ticks;

        static bool IsParameterOrConstant(SqlExpression expression)
            => expression.Type.UnwrapNullableType() == typeof(TimeSpan)
                && expression is SqlParameterExpression { TypeMapping: null } or SqlConstantExpression { TypeMapping: null };
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [EntityFrameworkInternal]
    public virtual SqlExpression ConvertToCondition(SqlExpression expression)
    {
        // Makes a value-converted bool that is a condition by itself, with nothing to compare it with, something that the database
        // can test. Where equal model values can have different provider values that is the model value, if the provider can convert
        // the provider value.
        if (expression is not (ColumnExpression or JsonScalarExpression or SqlFunctionExpression or CaseExpression
                or ScalarSubqueryExpression)
            || expression.Type.UnwrapNullableType() != typeof(bool))
        {
            return expression;
        }

        var condition = ProviderValueCompares(expression, ordering: false) ? expression : ConvertFromProviderValue(expression);

        // Any other is compared with the provider value of true. A column is given that comparison later.
        return ReferenceEquals(condition, expression)
            && expression is SqlFunctionExpression or CaseExpression or ScalarSubqueryExpression
            && expression.TypeMapping is { Converter: { } converter } typeMapping
            && !IsDefaultConversion(converter)
                ? _sqlExpressionFactory.Equal(expression, _sqlExpressionFactory.Constant(true, typeMapping))
                : condition;
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [EntityFrameworkInternal]
    public virtual SqlExpression? ConvertToStorable(Expression source, SqlExpression? value, ColumnExpression column)
    {
        // Makes a value that is to be stored in a column what the column stores for it: a value that is stored in another form is
        // first made the value as the database would hold it with no value converter, and that is made the provider value of the
        // column's converter, if it has one. Where the provider cannot translate or convert it, but what it was translated from is
        // the converter's own conversion, what that is applied to is stored. Otherwise it is stored as it is, with the warning.
        if (value is null)
        {
            return TryBindFromProviderValue(source, column);
        }

        var mappedValue = value.Type.UnwrapNullableType() == column.Type.UnwrapNullableType()
            ? MapComputedValueAsUnconverted(value, column)
            : value;
        var unconvertedValue = mappedValue;

        if (HasDeclaredConversion(mappedValue)
            && !AreStoredAlike([mappedValue, column]))
        {
            // Nothing is known about what a converter that declares nothing stores.
            var storesUnknownForm = column.TypeMapping?.Converter is { } columnConverter
                && !IsDefaultConversion(columnConverter)
                && !HasDeclaredConversion(column);

            if (storesUnknownForm
                || TranslateFromProviderValue(mappedValue) is not { } translated)
            {
                LogProviderValueUsed(mappedValue);
                return value;
            }

            unconvertedValue = translated;
        }

        if (IsUnconvertedValueOf(unconvertedValue, column))
        {
            if (TryConvertToProviderValue(unconvertedValue, column) is not { } providerValue)
            {
                if (TryBindFromProviderValue(source, column) is { } boundValue)
                {
                    return boundValue;
                }

                LogProviderValueUsed(column);
                return value;
            }

            unconvertedValue = providerValue;
        }

        if (ReferenceEquals(unconvertedValue, mappedValue))
        {
            return value;
        }

        if (HasDeclaredConversion(mappedValue))
        {
            LogProviderValueConverted(mappedValue);
        }

        return unconvertedValue;
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [EntityFrameworkInternal]
    protected virtual bool IsMethodOverStoredValues(MethodInfo method)
        // Whether the method asks something about its operands as the database holds them, such as how many bytes they take. The
        // operands of such a method are not converted.
        => false;

    // The operands of a method that the method computes with. An operand that the method is declared to take as any type, as
    // EF.Functions.Collate does, is passed through to the database as it is. So are those of a function that the model maps,
    // which is declared in terms of what the database holds.
    private void ConvertToComputable(
        MethodInfo method, ref SqlExpression? instance, List<SqlExpression> arguments,
        List<(SqlExpression Expression, bool Converted)> operands)
    {
        // Equals is a comparison, which is made with the provider values where they compare as the model values do.
        if (_model.FindDbFunction(method) is not null
            || method.Name == nameof(Equals)
            || IsMethodOverStoredValues(method)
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
            instance = ConvertToComputable(instance, operands);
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
                arguments[i] = ConvertToComputable(arguments[i], operands);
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
