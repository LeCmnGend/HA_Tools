using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class InverseVisibilityConverter : IValueConverter
{
	internal static InverseVisibilityConverter SSVEIh6wfD8Z2IWNcFpb;

	public InverseVisibilityConverter()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is Visibility))
		{
			return Visibility.Visible;
		}
		if (Conversions.ToByte(value) != 0)
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Convert
		return this.Convert(value, targetType, parameter, culture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}

	object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ConvertBack
		return this.ConvertBack(value, targetType, parameter, culture);
	}

	static InverseVisibilityConverter()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool AP4kLU6wup2RZJycYAmw()
	{
		return SSVEIh6wfD8Z2IWNcFpb == null;
	}

	internal static InverseVisibilityConverter jhldDA6wAl9tFpCUEbx5()
	{
		return SSVEIh6wfD8Z2IWNcFpb;
	}
}
