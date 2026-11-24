using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class BoolToVisibilityConverterCollapsed : IValueConverter
{
	internal static BoolToVisibilityConverterCollapsed FImVk06w1la2Lc4H4gFt;

	public BoolToVisibilityConverterCollapsed()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Visibility visibility = Visibility.Visible;
		if (Operators.ConditionalCompareObjectEqual(value, false, TextCompare: false))
		{
			visibility = Visibility.Collapsed;
		}
		return visibility;
	}

	object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Convert
		return this.Convert(value, targetType, parameter, culture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ConvertBack
		return this.ConvertBack(value, targetType, parameter, culture);
	}

	static BoolToVisibilityConverterCollapsed()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool Lvegy26wq1ysXhhO7Vv2()
	{
		return FImVk06w1la2Lc4H4gFt == null;
	}

	internal static BoolToVisibilityConverterCollapsed q5YOMS6woeP4gBIZYded()
	{
		return FImVk06w1la2Lc4H4gFt;
	}
}
