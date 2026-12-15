// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
///     A <see cref="ProviderValueFormat" /> that gives the model value as an expression of the provider value which the
///     database can evaluate. Implemented by <see cref="ProviderValueExpressionFormat{TModel,TProvider}" />.
/// </summary>
/// <remarks>
///     See <see href="https://aka.ms/efcore-docs-value-converters">EF Core value converters</see> for more information and
///     examples.
/// </remarks>
public interface IProviderValueExpressionFormat
{
    /// <summary>
    ///     An expression that the database can evaluate for the model value.
    /// </summary>
    LambdaExpression ConvertFromProviderExpression { get; }

    /// <summary>
    ///     An expression that the database can evaluate for the provider value, or <see langword="null" /> if there is none.
    /// </summary>
    LambdaExpression? ConvertToProviderExpression { get; }
}
