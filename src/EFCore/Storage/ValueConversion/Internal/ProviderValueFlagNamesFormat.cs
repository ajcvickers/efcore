// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

/// <summary>
///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
///     the same compatibility standards as public APIs. It may be changed or removed without notice in
///     any release. You should only use it directly in your code with extreme caution and knowing that
///     doing so can result in application failures when updating to a new Entity Framework Core release.
/// </summary>
// The text that Enum.ToString gives for a combination of flags: the names of the flags in it with ", " between them, or the invariant
// text of its number where some of its bits have no name.
public class ProviderValueFlagNamesFormat : ProviderValueFormat
{
    private static readonly ConstructorInfo Constructor
        = typeof(ProviderValueFlagNamesFormat).GetConstructor([typeof(IEnumerable<KeyValuePair<string, object>>)])!;

    private static readonly ConstructorInfo FlagConstructor
        = typeof(KeyValuePair<string, object>).GetConstructor([typeof(string), typeof(object)])!;

    /// <summary>
    ///     What is between two names.
    /// </summary>
    public const string Separator = ", ";

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public ProviderValueFlagNamesFormat(IEnumerable<KeyValuePair<string, object>> flags)
        => Flags = flags.ToList();

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual IReadOnlyList<KeyValuePair<string, object>> Flags { get; }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    // The format with only the names that say anything about the given bits. What it reads is right for those bits only.
    public virtual ProviderValueFlagNamesFormat WithOnly(object bits)
    {
        var mask = ToBits(bits);

        return new ProviderValueFlagNamesFormat(Flags.Where(f => (ToBits(f.Value) & mask) != 0));

        static ulong ToBits(object value)
            => value.GetType().GetEnumUnderlyingType() == typeof(ulong)
                ? Convert.ToUInt64(value, CultureInfo.InvariantCulture)
                : unchecked((ulong)Convert.ToInt64(value, CultureInfo.InvariantCulture));
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    [Experimental(EFDiagnostics.PrecompiledQueryExperimental)]
    public override Expression ConstructorExpression
        => Expression.New(
            Constructor,
            Expression.NewArrayInit(
                typeof(KeyValuePair<string, object>),
                Flags.Select(
                    f => Expression.New(
                        FlagConstructor, Expression.Constant(f.Key), Expression.Convert(Expression.Constant(f.Value), typeof(object))))));
}
