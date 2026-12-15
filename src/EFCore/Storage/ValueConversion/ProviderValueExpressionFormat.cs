// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;

namespace Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
///     A <see cref="ProviderValueFormat" /> that gives the model value as an expression of the provider value which the
///     database can evaluate: the amount that is stored as a number of cents is that number divided by a hundred.
/// </summary>
/// <remarks>
///     <para>
///         The expressions are translated as the same expressions in a query would be, so they can use only what the database
///         provider translates. They are often not the expressions of the value converter itself, which run in the application
///         and can call any method. For the values that the converter writes they must give what the converter gives.
///     </para>
///     <para>
///         See <see href="https://aka.ms/efcore-docs-value-converters">EF Core value converters</see> for more information and
///         examples.
///     </para>
/// </remarks>
/// <typeparam name="TModel">The type of the value in the model.</typeparam>
/// <typeparam name="TProvider">The type of the provider value.</typeparam>
public class ProviderValueExpressionFormat<TModel, TProvider> : ProviderValueFormat, IProviderValueExpressionFormat
{
    private static readonly ConstructorInfo Constructor
        = typeof(ProviderValueExpressionFormat<TModel, TProvider>).GetConstructor(
            [typeof(Expression<Func<TProvider, TModel>>), typeof(Expression<Func<TModel, TProvider>>)])!;

    /// <summary>
    ///     Creates a new <see cref="ProviderValueExpressionFormat{TModel,TProvider}" />.
    /// </summary>
    /// <param name="convertFromProviderExpression">An expression that the database can evaluate for the model value.</param>
    /// <param name="convertToProviderExpression">
    ///     An expression that the database can evaluate for the provider value, or <see langword="null" /> if there is none. With
    ///     it, a value that the database computes can be compared with the provider value as it is stored.
    /// </param>
    public ProviderValueExpressionFormat(
        Expression<Func<TProvider, TModel>> convertFromProviderExpression,
        Expression<Func<TModel, TProvider>>? convertToProviderExpression = null)
    {
        Check.NotNull(convertFromProviderExpression);

        ConvertFromProviderExpression = convertFromProviderExpression;
        ConvertToProviderExpression = convertToProviderExpression;
    }

    /// <summary>
    ///     An expression that the database can evaluate for the model value.
    /// </summary>
    public virtual Expression<Func<TProvider, TModel>> ConvertFromProviderExpression { get; }

    /// <summary>
    ///     An expression that the database can evaluate for the provider value, or <see langword="null" /> if there is none.
    /// </summary>
    public virtual Expression<Func<TModel, TProvider>>? ConvertToProviderExpression { get; }

    LambdaExpression IProviderValueExpressionFormat.ConvertFromProviderExpression
        => ConvertFromProviderExpression;

    LambdaExpression? IProviderValueExpressionFormat.ConvertToProviderExpression
        => ConvertToProviderExpression;

    /// <inheritdoc />
    [Experimental(EFDiagnostics.PrecompiledQueryExperimental)]
    public override Expression ConstructorExpression
        => Expression.New(
            Constructor,
            ConvertFromProviderExpression,
            ConvertToProviderExpression ?? (Expression)Expression.Default(typeof(Expression<Func<TModel, TProvider>>)));
}
