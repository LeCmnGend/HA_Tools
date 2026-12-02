using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class TaskStatusDangChoPhanHoiTuBoPhanKhac_ToVisible : IValueConverter
{
	private static TaskStatusDangChoPhanHoiTuBoPhanKhac_ToVisible XBnQX6wirCw5J1RJni95;

	public TaskStatusDangChoPhanHoiTuBoPhanKhac_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
		{
			num = 0;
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
		bool flag = default;
		object result = default;
		Visibility visibility = default;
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
							goto case 2;
						}
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto case 5;
					case 5:
						result = visibility;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						visibility = Visibility.Hidden;
						num3 = 5;
						continue;
					case 3:
					case 4:
						return result;
					case 0:
						break;
					case 1:
						visibility = Visibility.Visible;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 7;
						}
						continue;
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
			flag = iCGVg8Tij1cFGP2NyT6m.DwUTAOlWLtI(value, clsSYS_TYPE.ENUM_Task_Status.DangChoPhanHoiTuBoPhanKhac, false, iCGVg8Tij1cFGP2NyT6m.dNOTi5tct3m);
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
			{
				num = 3;
			}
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

	static TaskStatusDangChoPhanHoiTuBoPhanKhac_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool asx61cwikoKkZx54IOEn()
	{
		return XBnQX6wirCw5J1RJni95 == null;
	}

	internal static TaskStatusDangChoPhanHoiTuBoPhanKhac_ToVisible nKqRSYwi30xXhLBkfGIb()
	{
		return XBnQX6wirCw5J1RJni95;
	}
}
