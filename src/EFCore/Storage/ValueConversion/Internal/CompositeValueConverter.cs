// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

/// <summary>
///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
///     the same compatibility standards as public APIs. It may be changed or removed without notice in
///     any release. You should only use it directly in your code with extreme caution and knowing that
///     doing so can result in application failures when updating to a new Entity Framework Core release.
/// </summary>
public class CompositeValueConverter<TModel, TMiddle, TProvider> : ValueConverter<TModel, TProvider>, ICompositeValueConverter
{
    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public CompositeValueConverter(
        ValueConverter firstConverter,
        ValueConverter secondConverter,
        ConverterMappingHints? mappingHints = null)
        : base(
            Compose(
                (Expression<Func<TModel, DbContext?, TMiddle>>)firstConverter.ConvertToProviderExpression,
                (Expression<Func<TMiddle, DbContext?, TProvider>>)secondConverter.ConvertToProviderExpression),
            Compose(
                (Expression<Func<TProvider, DbContext?, TMiddle>>)secondConverter.ConvertFromProviderExpression,
                (Expression<Func<TMiddle, DbContext?, TModel>>)firstConverter.ConvertFromProviderExpression),
            mappingHints,
            ProviderValueSemanticsFactory.Compose(firstConverter.ProviderValueSemantics, secondConverter.ProviderValueSemantics))
    {
        FirstConverter = firstConverter;
        SecondConverter = secondConverter;
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual ValueConverter FirstConverter { get; }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual ValueConverter SecondConverter { get; }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public override Expression ConstructorExpressionWithoutMappingHints
        => Expression.New(
            typeof(CompositeValueConverter<TModel, TMiddle, TProvider>).GetConstructors().Single(),
            FirstConverter.ConstructorExpressionWithoutMappingHints,
            SecondConverter.ConstructorExpressionWithoutMappingHints,
            Expression.Constant(null, typeof(ConverterMappingHints)));

    private static Expression<Func<TIn, DbContext?, TOut>> Compose<TIn, TOut>(
        Expression<Func<TIn, DbContext?, TMiddle>> upper,
        Expression<Func<TMiddle, DbContext?, TOut>> lower)
    {
        var context = Expression.Parameter(typeof(DbContext), "context");
        var upperBody = ReplacingExpressionVisitor.Replace(upper.Parameters[1], context, upper.Body);
        var lowerBody = ReplacingExpressionVisitor.Replace(lower.Parameters[1], context, lower.Body);

        return Expression.Lambda<Func<TIn, DbContext?, TOut>>(
            ReplacingExpressionVisitor.Replace(
                lower.Parameters[0],
                upperBody,
                lowerBody),
            upper.Parameters[0],
            context);
    }
}
