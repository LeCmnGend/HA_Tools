using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class TaskStatusHoanThanh_ToVisible : IValueConverter
{
	internal static TaskStatusHoanThanh_ToVisible TUpbTowibMGSoC1rjYRi;

	public TaskStatusHoanThanh_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
		{
			num = 6;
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
		int num = 3;
		Visibility visibility = default;
		object result = default;
		bool flag = default;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						visibility = Visibility.Hidden;
						num3 = 5;
						continue;
					case 3:
						visibility = Visibility.Visible;
						num3 = 2;
						continue;
					case 0:
					case 4:
						return result;
					case 5:
						result = visibility;
						num3 = 4;
						continue;
					case 2:
						flag = iCGVg8Tij1cFGP2NyT6m.DwUTAOlWLtI(value, clsSYS_TYPE.ENUM_Task_Status.HoanThanh, false, iCGVg8Tij1cFGP2NyT6m.dNOTi5tct3m);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
						{
							num3 = 8;
						}
						continue;
					case 1:
						if (flag)
						{
							break;
						}
						goto case 5;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 12;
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

	static TaskStatusHoanThanh_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool mRuA3Awi2bZBJKdgBRra()
	{
		return TUpbTowibMGSoC1rjYRi == null;
	}

	internal static TaskStatusHoanThanh_ToVisible lO5t32wiKV4JdX3oHZ7J()
	{
		return TUpbTowibMGSoC1rjYRi;
	}
}
