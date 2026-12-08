namespace Mocale.Extensions;

/// <summary>
/// Bindable Object Extension
/// </summary>
public static class BindableObjectExtension
{
	#region Void Methods

	/// <summary>
	/// Set Translation
	/// </summary>
	/// <param name="bindableObject">The bindable object to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="translationKey">The translation key</param>
	/// <param name="converter">An optional converter</param>
	public static void SetTranslation(this BindableObject bindableObject, BindableProperty property, string translationKey, IValueConverter? converter = null)
	{
		ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));

		var extension = new LocalizeExtension
		{
			Key = translationKey,
			Converter = converter,
		};

		var binding = extension.ProvideValue(EmptyServiceProvider.Instance);

		bindableObject.SetBinding(property, binding);
	}

	/// <summary>
	/// Set Translation With Single Binding
	/// </summary>
	/// <param name="bindableObject">The bindable object to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="source">The source binding</param>
	/// <param name="translationKey">The translation key</param>
	/// <param name="stringFormat">The string format to pass to the binding</param>
	public static void SetTranslationBinding(this BindableObject bindableObject, BindableProperty property, Binding source, string translationKey, string stringFormat = "{0}")
	{
		ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));
		ArgumentNullException.ThrowIfNull(source, nameof(source));

		var extension = new LocalizeBindingExtension
		{
			TranslationKey = translationKey,
			Path = source.Path,
			Source = source.Source,
			Mode = source.Mode,
			StringFormat = stringFormat,
			Converter = source.Converter,
			ConverterParameter = source.ConverterParameter,
		};

		var binding = extension.ProvideValue(EmptyServiceProvider.Instance);

		bindableObject.SetBinding(property, binding);
	}

	/// <summary>
	/// Set Translation With Single Binding, accepting any binding (e.g. one created with <c>BindingBase.Create</c>)
	/// so the call site avoids string based binding paths and is trimming safe.
	/// Configure the converter and mode on the binding itself.
	/// </summary>
	/// <param name="bindableObject">The bindable object to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="source">The source binding</param>
	/// <param name="translationKey">The translation key</param>
	/// <param name="stringFormat">The string format to pass to the binding</param>
	public static void SetTranslationBinding(this BindableObject bindableObject, BindableProperty property, BindingBase source, string translationKey, string stringFormat = "{0}")
	{
		ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));
		ArgumentNullException.ThrowIfNull(source, nameof(source));

		var extension = new LocalizeBindingExtension
		{
			TranslationKey = translationKey,
			ValueBinding = source,
			StringFormat = stringFormat,
		};

		bindableObject.SetBinding(property, extension.ProvideValue(EmptyServiceProvider.Instance));
	}

	/// <summary>
	/// Set Translation With Single Binding and a key converter, accepting any binding
	/// (e.g. one created with <c>BindingBase.Create</c>) so the call site is trimming safe.
	/// </summary>
	/// <param name="bindableObject">The bindable object to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="source">The source binding</param>
	/// <param name="keyConverter">The key converter</param>
	/// <param name="keyConverterParameter">The key converter parameter</param>
	/// <param name="stringFormat">The string format to pass to the binding</param>
	public static void SetTranslationBinding(this BindableObject bindableObject, BindableProperty property, BindingBase source, IKeyConverter keyConverter, object? keyConverterParameter = null, string stringFormat = "{0}")
	{
		ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));
		ArgumentNullException.ThrowIfNull(source, nameof(source));

		var extension = new LocalizeBindingExtension
		{
			KeyConverter = keyConverter,
			KeyConverterParameter = keyConverterParameter,
			ValueBinding = source,
			StringFormat = stringFormat,
		};

		bindableObject.SetBinding(property, extension.ProvideValue(EmptyServiceProvider.Instance));
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="bindableObject"></param>
	/// <param name="property"></param>
	/// <param name="source"></param>
	/// <param name="keyConverter"></param>
	/// <param name="keyConverterParameter"></param>
	/// <param name="converter"></param>
	/// <param name="converterParameter"></param>
	/// <param name="stringFormat"></param>
	public static void SetTranslationBinding(this BindableObject bindableObject, BindableProperty property, Binding source, IKeyConverter keyConverter, object? keyConverterParameter = null, IValueConverter? converter = null, object? converterParameter = null, string stringFormat = "{0}")
	{
		ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));
		ArgumentNullException.ThrowIfNull(source, nameof(source));

		var extension = new LocalizeBindingExtension
		{
			KeyConverter = keyConverter,
			KeyConverterParameter = keyConverterParameter,
			Path = source.Path,
			Source = source.Source,
			Mode = source.Mode,
			StringFormat = stringFormat,
			Converter = converter,
			ConverterParameter = converterParameter,
		};

		var binding = extension.ProvideValue(EmptyServiceProvider.Instance);

		bindableObject.SetBinding(property, binding);
	}

    /// <summary>
    /// Set Enum Translation
    /// </summary>
    /// <param name="bindableObject">The bindable object to apply a translation</param>
    /// <param name="property">The bindable property to target for translation</param>
    /// <param name="source">The binding you wish to localize, the type must be an enum</param>
    /// <param name="stringFormat">The string format to apply to the binding</param>
    /// <param name="converter">The converter to use to further transform the value, this will be applied after the enum is localized</param>
    /// <param name="converterParameter">The converter parameter to pass to the converter if it has been set</param>
    public static void SetEnumTranslation(this BindableObject bindableObject, BindableProperty property, BindingBase source, string stringFormat = "{0}", IValueConverter? converter = null, object? converterParameter = null)
    {
        ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));
        ArgumentNullException.ThrowIfNull(source, nameof(source));

        var extension = new LocalizeEnumExtension()
        {
            EnumBinding = source,
            StringFormat = stringFormat,
            Converter = converter,
            ConverterParameter = converterParameter,
        };

		bindableObject.SetBinding(property, extension.ProvideValue(EmptyServiceProvider.Instance));
	}

	/// <summary>
	/// Set Enum Value Translation
	/// </summary>
	/// <param name="bindableObject">The bindable object to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="enumValue">The enum value to localize</param>
	/// <param name="stringFormat">The string format to apply to the binding</param>
	/// <param name="converter">The converter to use to further transform the value, this will be applied after the enum is localized</param>
	/// <param name="converterParameter">The converter parameter to pass to the converter if it has been set</param>
	public static void SetEnumValueTranslation(this BindableObject bindableObject, BindableProperty property, Enum enumValue, string stringFormat = "{0}", IValueConverter? converter = null, object? converterParameter = null)
	{
		ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));

        var binding = BindingBase.Create<Enum, Enum>(
            static num => num,
            source: enumValue);

        var extension = new LocalizeEnumExtension()
        {
            EnumBinding = binding,
            StringFormat = stringFormat,
        };

		if (converter is not null)
		{
			extension.Converter = converter;
			extension.ConverterParameter = converterParameter;
		}

		bindableObject.SetBinding(property, extension.ProvideValue(EmptyServiceProvider.Instance));
	}

	/// <summary>
	/// Set Translation With Multiple Bindings
	/// </summary>
	/// <param name="bindableObject">The bindable object to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="translationKey"></param>
	/// <param name="sources">The bindings you wish to use as parameters to localize</param>
	/// <param name="stringFormat">The string format to apply to the binding</param>
	public static void SetTranslationMultiBinding(this BindableObject bindableObject, BindableProperty property, string translationKey, Binding[] sources, string stringFormat = "{0}")
	{
		ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));
		ArgumentNullException.ThrowIfNull(sources, nameof(sources));

		var extension = new LocalizeMultiBindingExtension
		{
			TranslationKey = translationKey,
			StringFormat = stringFormat,
		};

		foreach (var source in sources)
		{
			extension.Bindings.Add(source);
		}

		var binding = extension.ProvideValue(EmptyServiceProvider.Instance);

		bindableObject.SetBinding(property, binding);
	}

	/// <summary>
	/// Set Translation With Multiple Bindings, accepting any bindings (e.g. created with <c>BindingBase.Create</c>)
	/// </summary>
	/// <param name="bindableObject">The bindable object to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="translationKey">The translation key</param>
	/// <param name="sources">The bindings you wish to use as parameters to localize</param>
	/// <param name="stringFormat">The string format to apply to the binding</param>
	public static void SetTranslationMultiBinding(this BindableObject bindableObject, BindableProperty property, string translationKey, BindingBase[] sources, string stringFormat = "{0}")
	{
		ArgumentNullException.ThrowIfNull(bindableObject, nameof(bindableObject));
		ArgumentNullException.ThrowIfNull(sources, nameof(sources));

		var extension = new LocalizeMultiBindingExtension
		{
			TranslationKey = translationKey,
			StringFormat = stringFormat,
		};

		foreach (var source in sources)
		{
			extension.Bindings.Add(source);
		}

		bindableObject.SetBinding(property, extension.ProvideValue(EmptyServiceProvider.Instance));
	}

	#endregion

	#region Fluent Methods

	/// <summary>
	/// Set Translation
	/// </summary>
	/// <typeparam name="TView">The type of the view having the translation applied</typeparam>
	/// <param name="view">The view to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="translationKey">The translation key</param>
	/// <param name="converter">An optional converter</param>
	public static TView SetTranslation<TView>(this TView view, BindableProperty property, string translationKey, IValueConverter? converter = null)
		where TView : View
	{
		SetTranslation(view as BindableObject, property, translationKey, converter);
		return view;
	}

	/// <summary>
	/// Set Translation With Single Binding
	/// </summary>
	/// <typeparam name="TView">The type of the view having the translation applied</typeparam>
	/// <param name="view">The view to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="source">The source binding</param>
	/// <param name="translationKey">The translation key</param>
	public static TView SetTranslationBinding<TView>(this TView view, BindableProperty property, Binding source, string translationKey)
		where TView : View
	{
		SetTranslationBinding(view as BindableObject, property, source, translationKey);
		return view;
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="view"></param>
	/// <param name="property"></param>
	/// <param name="source"></param>
	/// <param name="keyConverter"></param>
	/// <param name="keyConverterParameter"></param>
	/// <param name="converter"></param>
	/// <param name="converterParameter"></param>
	/// <param name="stringFormat"></param>
	/// <typeparam name="TView"></typeparam>
	/// <returns></returns>
	public static TView SetTranslationBinding<TView>(this TView view, BindableProperty property, Binding source, IKeyConverter keyConverter, object? keyConverterParameter = null, IValueConverter? converter = null, object? converterParameter = null, string stringFormat = "{0}")
		where TView : View
	{
		SetTranslationBinding(view as BindableObject, property, source, keyConverter, keyConverterParameter, converter, converterParameter, stringFormat);
		return view;
	}

    /// <summary>
    /// Set Enum Translation
    /// </summary>
    /// <typeparam name="TView">The type of the view having the translation applied</typeparam>
    /// <param name="view">The view to apply a translation</param>
    /// <param name="property">The bindable property to target for translation</param>
    /// <param name="source">The binding you wish to localize, the type must be an enum</param>
    /// <param name="stringFormat">The string format to apply to the binding</param>
    /// <param name="converter">The converter to use to further transform the value, this will be applied after the enum is localized</param>
    /// <param name="converterParameter">The converter parameter to pass to the converter if it has been set</param>
    public static TView SetEnumTranslation<TView>(this TView view, BindableProperty property, BindingBase source, string stringFormat = "{0}", IValueConverter? converter = null, object? converterParameter = null)
        where TView : View
    {
        SetEnumTranslation(view as BindableObject, property, source, stringFormat, converter, converterParameter);
        return view;
    }

	/// <summary>
	/// Set Enum Value Translation
	/// </summary>
	/// <typeparam name="TView">The type of the view having the translation applied</typeparam>
	/// <param name="view">The view to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="enumValue">The enum value to localize</param>
	/// <param name="stringFormat">The string format to apply to the binding</param>
	/// <param name="converter">The converter to use to further transform the value, this will be applied after the enum is localized</param>
	/// <param name="converterParameter">The converter parameter to pass to the converter if it has been set</param>
	public static TView SetEnumValueTranslation<TView>(this TView view, BindableProperty property, Enum enumValue, string stringFormat = "{0}", IValueConverter? converter = null, object? converterParameter = null)
		where TView : View
	{
		SetEnumValueTranslation(view as BindableObject, property, enumValue, stringFormat, converter, converterParameter);
		return view;
	}

	/// <summary>
	/// Set Translation With Multiple Bindings
	/// </summary>
	/// <typeparam name="TView">The type of the view having the translation applied</typeparam>
	/// <param name="view">The view to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="translationKey"></param>
	/// <param name="sources">The bindings you wish to use as parameters to localize</param>
	/// <param name="stringFormat">The string format to apply to the binding</param>
	public static TView SetTranslationMultiBinding<TView>(this TView view, BindableProperty property, string translationKey, Binding[] sources, string stringFormat = "{0}")
		where TView : View
	{
		SetTranslationMultiBinding(view as BindableObject, property, translationKey, sources, stringFormat);
		return view;
	}

	/// <summary>
	/// Set Translation With Single Binding, accepting any binding (e.g. one created with <c>BindingBase.Create</c>)
	/// </summary>
	/// <typeparam name="TView">The type of the view having the translation applied</typeparam>
	/// <param name="view">The view to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="source">The source binding</param>
	/// <param name="translationKey">The translation key</param>
	public static TView SetTranslationBinding<TView>(this TView view, BindableProperty property, BindingBase source, string translationKey)
		where TView : View
	{
		SetTranslationBinding(view as BindableObject, property, source, translationKey);
		return view;
	}

	/// <summary>
	/// Set Translation With Multiple Bindings, accepting any bindings (e.g. created with <c>BindingBase.Create</c>)
	/// </summary>
	/// <typeparam name="TView">The type of the view having the translation applied</typeparam>
	/// <param name="view">The view to apply a translation</param>
	/// <param name="property">The bindable property to target for translation</param>
	/// <param name="translationKey">The translation key</param>
	/// <param name="sources">The bindings you wish to use as parameters to localize</param>
	/// <param name="stringFormat">The string format to apply to the binding</param>
	public static TView SetTranslationMultiBinding<TView>(this TView view, BindableProperty property, string translationKey, BindingBase[] sources, string stringFormat = "{0}")
		where TView : View
	{
		SetTranslationMultiBinding(view as BindableObject, property, translationKey, sources, stringFormat);
		return view;
	}

	#endregion
}

internal partial class EmptyServiceProvider : IServiceProvider
{
	public object? GetService(Type serviceType)
	{
		return null;
	}

	private static Lazy<IServiceProvider> EmptyLazy => new(() => new EmptyServiceProvider(), LazyThreadSafetyMode.ExecutionAndPublication);

	internal static IServiceProvider Instance => EmptyLazy.Value;
}
