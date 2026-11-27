using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class BoolToVisibilityConverter : IValueConverter
{
	internal static BoolToVisibilityConverter pK7kmg6wXGiaWZKp0hOc;

	public BoolToVisibilityConverter()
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

	static BoolToVisibilityConverter()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool Ls6bid6wEHpQgC5ZKa8O()
	{
		return pK7kmg6wXGiaWZKp0hOc == null;
	}

	internal static BoolToVisibilityConverter U9eY9B6wicWKCtEqlT7W()
	{
		return pK7kmg6wXGiaWZKp0hOc;
	}
}
