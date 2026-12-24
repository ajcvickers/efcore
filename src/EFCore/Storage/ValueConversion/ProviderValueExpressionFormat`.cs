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
public class ProviderValueExpressionFormat<TModel, TProvider> : ProviderValueExpressionFormat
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
    ///     it, <c>ExecuteUpdate</c> can store a value that the database computes, and such a value can be compared with the provider
    ///     value where the database provider cannot translate <paramref name="convertFromProviderExpression" />.
    /// </param>
    public ProviderValueExpressionFormat(
        Expression<Func<TProvider, TModel>> convertFromProviderExpression,
        Expression<Func<TModel, TProvider>>? convertToProviderExpression = null)
        : base(convertFromProviderExpression, convertToProviderExpression)
    {
    }

    /// <summary>
    ///     An expression that the database can evaluate for the model value.
    /// </summary>
    public new virtual Expression<Func<TProvider, TModel>> ConvertFromProviderExpression
        => (Expression<Func<TProvider, TModel>>)base.ConvertFromProviderExpression;

    /// <summary>
    ///     An expression that the database can evaluate for the provider value, or <see langword="null" /> if there is none.
    /// </summary>
    public new virtual Expression<Func<TModel, TProvider>>? ConvertToProviderExpression
        => (Expression<Func<TModel, TProvider>>?)base.ConvertToProviderExpression;

    /// <inheritdoc />
    [Experimental(EFDiagnostics.PrecompiledQueryExperimental)]
    public override Expression ConstructorExpression
        => Expression.New(
            Constructor,
            ConvertFromProviderExpression,
            ConvertToProviderExpression ?? (Expression)Expression.Default(typeof(Expression<Func<TModel, TProvider>>)));
}
