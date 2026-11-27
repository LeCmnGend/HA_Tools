using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class BoolToVisibilityConverterFalse : IValueConverter
{
	internal static BoolToVisibilityConverterFalse sbV6xJ6wUwLmtocDC4m4;

	public BoolToVisibilityConverterFalse()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Visibility visibility = Visibility.Visible;
		if (Operators.ConditionalCompareObjectEqual(value, true, TextCompare: false))
		{
			visibility = Visibility.Hidden;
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

	static BoolToVisibilityConverterFalse()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool Xkn9Y96w9Jmdafh14WC8()
	{
		return sbV6xJ6wUwLmtocDC4m4 == null;
	}

	internal static BoolToVisibilityConverterFalse bXLvIq6wexBi0oooSvWw()
	{
		return sbV6xJ6wUwLmtocDC4m4;
	}
}
