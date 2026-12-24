// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
///     A <see cref="ProviderValueFormat" /> that gives the model value as an expression of the provider value which the
///     database can evaluate. Use <see cref="ProviderValueExpressionFormat{TModel,TProvider}" /> to create one.
/// </summary>
/// <remarks>
///     See <see href="https://aka.ms/efcore-docs-value-converters">EF Core value converters</see> for more information and
///     examples.
/// </remarks>
public abstract class ProviderValueExpressionFormat : ProviderValueFormat
{
    /// <summary>
    ///     Creates a new <see cref="ProviderValueExpressionFormat" /> instance.
    /// </summary>
    /// <param name="convertFromProviderExpression">An expression that the database can evaluate for the model value.</param>
    /// <param name="convertToProviderExpression">
    ///     An expression that the database can evaluate for the provider value, or <see langword="null" /> if there is none.
    /// </param>
    protected ProviderValueExpressionFormat(
        LambdaExpression convertFromProviderExpression,
        LambdaExpression? convertToProviderExpression)
    {
        Check.NotNull(convertFromProviderExpression);

        ConvertFromProviderExpression = convertFromProviderExpression;
        ConvertToProviderExpression = convertToProviderExpression;
    }

    /// <summary>
    ///     An expression that the database can evaluate for the model value.
    /// </summary>
    public virtual LambdaExpression ConvertFromProviderExpression { get; }

    /// <summary>
    ///     An expression that the database can evaluate for the provider value, or <see langword="null" /> if there is none.
    /// </summary>
    public virtual LambdaExpression? ConvertToProviderExpression { get; }
}
