// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Microsoft.EntityFrameworkCore.Storage.ValueConversion;

/// <summary>
///     SPIKE (throwaway): how a value converter's stored form relates to the value, in terms a provider can decode.
/// </summary>
public enum ValueConverterStoredFormat
{
    /// <summary>Nothing a provider can decode.</summary>
    None,

    /// <summary>A finite list of stored value and model value pairs.</summary>
    ValueTable,

    /// <summary>The stored string is the invariant text of the model type.</summary>
    InvariantText,

    /// <summary>A lambda turns a stored value into a natively mapped value.</summary>
    Custom,

    /// <summary>SPIKE 3: the stored number is the tick count of the date/time value.</summary>
    Ticks
}

/// <summary>
///     SPIKE (throwaway): facts about a value converter's stored form that query translation can act on.
/// </summary>
public class ValueConverterQueryFacts
{
    private static readonly MethodInfo NoneMethod = typeof(ValueConverterQueryFacts).GetMethod(nameof(None))!;
    private static readonly MethodInfo InvariantTextMethod = typeof(ValueConverterQueryFacts).GetMethod(nameof(InvariantText))!;
    private static readonly MethodInfo ValueTableMethod = typeof(ValueConverterQueryFacts).GetMethod(nameof(FromValueTable))!;
    private static readonly MethodInfo TicksMethod = typeof(ValueConverterQueryFacts).GetMethod(nameof(Ticks))!;
    private static readonly MethodInfo CustomMethod = typeof(ValueConverterQueryFacts).GetMethod(nameof(Custom))!;

    private ValueConverterQueryFacts(
        bool preservesEquality,
        bool preservesOrder,
        ValueConverterStoredFormat format,
        IReadOnlyList<KeyValuePair<object, object>>? valueTable = null,
        LambdaExpression? storedToNative = null)
    {
        PreservesEquality = preservesEquality;
        PreservesOrder = preservesOrder;
        Format = format;
        ValueTable = valueTable;
        StoredToNative = storedToNative;
    }

    /// <summary>The stored form cannot be decoded.</summary>
    public static ValueConverterQueryFacts None(bool preservesEquality, bool preservesOrder)
        => new(preservesEquality, preservesOrder, ValueConverterStoredFormat.None);

    /// <summary>The stored string is the invariant text of the model type.</summary>
    public static ValueConverterQueryFacts InvariantText(bool preservesEquality, bool preservesOrder)
        => new(preservesEquality, preservesOrder, ValueConverterStoredFormat.InvariantText);

    /// <summary>SPIKE 3: the stored number is the tick count of the value. Equal values are stored equal and sort alike.</summary>
    public static ValueConverterQueryFacts Ticks()
        => new(preservesEquality: true, preservesOrder: true, ValueConverterStoredFormat.Ticks);

    /// <summary>The stored values are listed: stored value, model value, stored value, model value, and so on.</summary>
    public static ValueConverterQueryFacts FromValueTable(bool preservesEquality, bool preservesOrder, params object[] storedAndModelValues)
    {
        var table = new List<KeyValuePair<object, object>>();
        for (var i = 0; i < storedAndModelValues.Length; i += 2)
        {
            table.Add(new KeyValuePair<object, object>(storedAndModelValues[i], storedAndModelValues[i + 1]));
        }

        return new ValueConverterQueryFacts(preservesEquality, preservesOrder, ValueConverterStoredFormat.ValueTable, table);
    }

    /// <summary>A lambda turns a stored value into a natively mapped value.</summary>
    public static ValueConverterQueryFacts Custom<TProvider, TNative>(
        bool preservesEquality,
        bool preservesOrder,
        Expression<Func<TProvider, TNative>> storedToNative)
        => new(preservesEquality, preservesOrder, ValueConverterStoredFormat.Custom, storedToNative: storedToNative);

    /// <summary>
    ///     Equal model values are stored equal, and different model values are stored differently.
    /// </summary>
    public virtual bool PreservesEquality { get; }

    /// <summary>
    ///     Stored values sort in the same order as model values, under ordinal comparison.
    /// </summary>
    public virtual bool PreservesOrder { get; }

    /// <summary>The stored format.</summary>
    public virtual ValueConverterStoredFormat Format { get; }

    /// <summary>The stored and model value pairs of a value table.</summary>
    public virtual IReadOnlyList<KeyValuePair<object, object>>? ValueTable { get; }

    /// <summary>The lambda of a custom format.</summary>
    public virtual LambdaExpression? StoredToNative { get; }

    internal Expression ToConstructionExpression()
    {
        var flags = new Expression[] { Expression.Constant(PreservesEquality), Expression.Constant(PreservesOrder) };
        return Format switch
        {
            ValueConverterStoredFormat.ValueTable => Expression.Call(
                ValueTableMethod,
                flags[0],
                flags[1],
                Expression.NewArrayInit(
                    typeof(object),
                    ValueTable!.SelectMany(
                        p => new Expression[]
                        {
                            Expression.Convert(Expression.Constant(p.Key), typeof(object)),
                            Expression.Convert(Expression.Constant(p.Value), typeof(object))
                        }))),
            ValueConverterStoredFormat.InvariantText => Expression.Call(InvariantTextMethod, flags),
            ValueConverterStoredFormat.Ticks => Expression.Call(TicksMethod),
            ValueConverterStoredFormat.Custom => Expression.Call(
                CustomMethod.MakeGenericMethod(StoredToNative!.Parameters[0].Type, StoredToNative.ReturnType),
                flags[0],
                flags[1],
                StoredToNative),
            _ => Expression.Call(NoneMethod, flags)
        };
    }
}
