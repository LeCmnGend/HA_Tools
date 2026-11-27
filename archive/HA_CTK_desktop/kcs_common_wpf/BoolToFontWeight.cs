using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class BoolToFontWeight : IValueConverter
{
	private static BoolToFontWeight eRptcS6wMx4VINe1s6rM;

	public BoolToFontWeight()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		FontWeight fontWeight = FontWeights.Normal;
		if (Operators.ConditionalCompareObjectEqual(value, true, TextCompare: false))
		{
			fontWeight = FontWeights.Bold;
		}
		return fontWeight;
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

	static BoolToFontWeight()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool bw2E9j6wJnAkAMBOH9kD()
	{
		return eRptcS6wMx4VINe1s6rM == null;
	}

	internal static BoolToFontWeight EsYb446wrxjSMAjM2FQT()
	{
		return eRptcS6wMx4VINe1s6rM;
	}
}
