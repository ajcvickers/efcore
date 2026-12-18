// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace Microsoft.EntityFrameworkCore.Query;

public partial class RelationalSqlTranslatingExpressionVisitor
{
    // An expression that is the value converter's own conversion to the provider, applied to a value-converted value, is the
    // provider value itself: the Ticks of a DateTime that is stored as its ticks, or the member of a wrapper type that is stored
    // as what it wraps. It needs no translation of the member or method, and it is the column as it is stored. A conversion
    // that uses the context is never matched, since no expression in a query contains the parameter that stands for it.
    private bool TryBindToProviderValue(
        Expression node,
        Expression? operand,
        Expression? translatedOperand,
        [NotNullWhen(true)] out SqlExpression? providerValue)
    {
        if (operand is not null
            && translatedOperand is SqlExpression { TypeMapping: { Converter: { ConvertsNulls: false } converter } typeMapping } sqlOperand
            && converter.ConvertToProviderExpression is { Parameters: [var parameter, _], Body: var body }
            && body.NodeType == node.NodeType
            && body.Type == node.Type
            && parameter.Type == operand.Type
            && ExpressionEqualityComparer.Instance.Equals(ReplacingExpressionVisitor.Replace(parameter, operand, body), node))
        {
            providerValue = new ClrTypeChangeExpression(sqlOperand, node.Type, FindProviderTypeMapping(typeMapping));
            return true;
        }

        providerValue = null;
        return false;
    }
}
