// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;

namespace Microsoft.EntityFrameworkCore.Metadata;

/// <summary>
///     Represents a function parameter.
/// </summary>
/// <remarks>
///     See <see href="https://aka.ms/efcore-docs-database-functions">Database functions</see> for more information and examples.
/// </remarks>
public interface IMutableDbFunctionParameter : IReadOnlyDbFunctionParameter, IMutableAnnotatable
{
    /// <summary>
    ///     Gets the function to which this parameter belongs.
    /// </summary>
    new IMutableDbFunction Function { get; }

    /// <summary>
    ///     Gets or sets the store type of this parameter.
    /// </summary>
    new string? StoreType { get; set; }

    /// <summary>
    ///     Gets or sets the <see cref="RelationalTypeMapping" /> for this parameter.
    /// </summary>
    new RelationalTypeMapping? TypeMapping { get; set; }

    /// <summary>
    ///     Sets the custom <see cref="ValueConverter" /> for the function parameter.
    /// </summary>
    /// <param name="converter">The converter, or <see langword="null" /> to remove any previously set converter.</param>
    void SetValueConverter(ValueConverter? converter);

    /// <summary>
    ///     Sets the custom <see cref="ValueConverter" /> for the function parameter.
    /// </summary>
    /// <param name="converterType">
    ///     A type that inherits from <see cref="ValueConverter" />, or <see langword="null" /> to remove any previously set converter.
    /// </param>
    void SetValueConverter([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type? converterType);

    /// <summary>
    ///     Sets the type that the function parameter is converted to before being sent to the database provider.
    /// </summary>
    /// <param name="providerClrType">The type to use, or <see langword="null" /> to remove any previously set type.</param>
    void SetProviderClrType(Type? providerClrType);
}
