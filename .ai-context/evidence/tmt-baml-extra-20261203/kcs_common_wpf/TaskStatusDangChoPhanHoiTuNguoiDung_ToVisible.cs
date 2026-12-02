using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class TaskStatusDangChoPhanHoiTuNguoiDung_ToVisible : IValueConverter
{
	private static TaskStatusDangChoPhanHoiTuNguoiDung_ToVisible fKSqkTwiueFmCf22hnhT;

	public TaskStatusDangChoPhanHoiTuNguoiDung_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
		{
			num = 3;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						flag = iCGVg8Tij1cFGP2NyT6m.DwUTAOlWLtI(value, clsSYS_TYPE.ENUM_Task_Status.DangChoPhanHoiTuNguoiDung, false, iCGVg8Tij1cFGP2NyT6m.dNOTi5tct3m);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 5;
						}
						continue;
					case 1:
						if (!flag)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 2;
					case 0:
					case 6:
						return result;
					case 4:
					case 5:
						result = visibility;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 9;
						}
						continue;
					case 2:
						visibility = Visibility.Hidden;
						num3 = 4;
						continue;
					case 3:
						break;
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
			visibility = Visibility.Visible;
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

	static TaskStatusDangChoPhanHoiTuNguoiDung_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool rliJGiwiCfEupPDd1DFg()
	{
		return fKSqkTwiueFmCf22hnhT == null;
	}

	internal static TaskStatusDangChoPhanHoiTuNguoiDung_ToVisible tbKUZ6wiB9ZlNYXVdNE2()
	{
		return fKSqkTwiueFmCf22hnhT;
	}
}
