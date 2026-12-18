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
