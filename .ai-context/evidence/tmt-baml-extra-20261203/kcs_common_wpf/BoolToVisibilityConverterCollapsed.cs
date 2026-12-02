using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

public class BoolToVisibilityConverterCollapsed : IValueConverter
{
	private static BoolToVisibilityConverterCollapsed KSMlwjwiAxMWW7qD3gLi;

	public BoolToVisibilityConverterCollapsed()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
		{
			num = 2;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				return;
			}
			if (num2 == 988)
			{
				num = num2;
				continue;
			}
			return;
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 1;
		Visibility visibility = default;
		bool flag = default;
		object result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						break;
					case 1:
						visibility = Visibility.Visible;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						if (!flag)
						{
							goto end_IL_0010;
						}
						goto case 3;
					case 2:
					case 6:
						return result;
					case 3:
						visibility = Visibility.Collapsed;
						num3 = 5;
						continue;
					case 0:
						flag = wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(value, false, false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2);
						num3 = 4;
						continue;
					case 5:
						break;
					}
					result = visibility;
					num3 = 6;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 13;
		}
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
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool wU9GIowiTpkdNY35tHar()
	{
		return KSMlwjwiAxMWW7qD3gLi == null;
	}

	internal static BoolToVisibilityConverterCollapsed tdcfuHwiwlQUrXHelwKd()
	{
		return KSMlwjwiAxMWW7qD3gLi;
	}
}
