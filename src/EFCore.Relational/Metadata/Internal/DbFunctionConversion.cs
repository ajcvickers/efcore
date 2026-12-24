// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Diagnostics.CodeAnalysis;

namespace Microsoft.EntityFrameworkCore.Metadata.Internal;

/// <summary>
///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
///     the same compatibility standards as public APIs. It may be changed or removed without notice in
///     any release. You should only use it directly in your code with extreme caution and knowing that
///     doing so can result in application failures when updating to a new Entity Framework Core release.
/// </summary>
public class DbFunctionConversion
{
    private ConfigurationSource? _providerClrTypeConfigurationSource;
    private ConfigurationSource? _valueConverterConfigurationSource;

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual Type? ProviderClrType { get; private set; }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual ValueConverter? ValueConverter { get; private set; }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual Type? ValueConverterType { get; private set; }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual ConfigurationSource? GetProviderClrTypeConfigurationSource()
        => _providerClrTypeConfigurationSource;

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual ConfigurationSource? GetValueConverterConfigurationSource()
        => _valueConverterConfigurationSource;

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual void SetProviderClrType(Type? providerClrType, ConfigurationSource configurationSource)
    {
        ProviderClrType = providerClrType;
        _providerClrTypeConfigurationSource = configurationSource.Max(_providerClrTypeConfigurationSource);
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual void SetValueConverter(
        ValueConverter? converter,
        Type? converterType,
        ConfigurationSource configurationSource)
    {
        ValueConverter = converter;
        ValueConverterType = converterType;
        _valueConverterConfigurationSource = configurationSource.Max(_valueConverterConfigurationSource);
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual bool CanSetConversion(
        ValueConverter? converter,
        string? converterError,
        ConfigurationSource configurationSource)
        => (configurationSource == ConfigurationSource.Explicit
                || (configurationSource.Overrides(_valueConverterConfigurationSource)
                    && converterError == null)
                || (ValueConverterType == null
                    && ValueConverter == converter))
            && configurationSource.Overrides(_providerClrTypeConfigurationSource);

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual bool CanSetConversion(Type? providerClrType, ConfigurationSource configurationSource)
        => (configurationSource.Overrides(_providerClrTypeConfigurationSource)
                || ProviderClrType == providerClrType)
            && configurationSource.Overrides(_valueConverterConfigurationSource);

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public virtual bool CanSetConverter(Type? converterType, ConfigurationSource configurationSource)
        => (configurationSource.Overrides(_valueConverterConfigurationSource)
                || (converterType != null
                    && ValueConverterType == converterType))
            && configurationSource.Overrides(_providerClrTypeConfigurationSource);

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public static ValueConverter? CreateValueConverter(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
        Type? converterType)
    {
        if (converterType == null)
        {
            return null;
        }

        if (!typeof(ValueConverter).IsAssignableFrom(converterType))
        {
            throw new InvalidOperationException(
                CoreStrings.BadValueConverterType(converterType.ShortDisplayName(), typeof(ValueConverter).ShortDisplayName()));
        }

        try
        {
            return (ValueConverter?)Activator.CreateInstance(converterType);
        }
        catch (Exception e) when (!e.IsCritical())
        {
            throw new InvalidOperationException(
                CoreStrings.CannotCreateValueConverter(
                    converterType.ShortDisplayName(), nameof(DbFunctionBuilder.HasConversion)), e);
        }
    }

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public static RelationalTypeMapping? FindTypeMapping(
        IModel model,
        Type type,
        string? storeType,
        Type? providerClrType,
        ValueConverter? converter)
        => ((IRelationalTypeMappingSource)model.GetModelDependencies().TypeMappingSource)
            .FindMapping(type, model, string.IsNullOrEmpty(storeType) ? null : storeType, providerClrType, converter);

    /// <summary>
    ///     This is an internal API that supports the Entity Framework Core infrastructure and not subject to
    ///     the same compatibility standards as public APIs. It may be changed or removed without notice in
    ///     any release. You should only use it directly in your code with extreme caution and knowing that
    ///     doing so can result in application failures when updating to a new Entity Framework Core release.
    /// </summary>
    public static RelationalTypeMapping? FindParameterTypeMapping(
        IModel model,
        Type type,
        string? storeType,
        Type? providerClrType,
        ValueConverter? converter)
        => FindTypeMapping(model, type, storeType, providerClrType, converter)
            // The function can take a type that cannot be mapped, such as 'object', as long as its arguments can be mapped.
            ?? (string.IsNullOrEmpty(storeType) || providerClrType != null || converter != null
                ? null
                : ((IRelationalTypeMappingSource)model.GetModelDependencies().TypeMappingSource).FindMapping(storeType));
}
