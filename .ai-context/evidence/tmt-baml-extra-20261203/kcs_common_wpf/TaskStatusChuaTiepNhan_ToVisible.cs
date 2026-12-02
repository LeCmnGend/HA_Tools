using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class TaskStatusChuaTiepNhan_ToVisible : IValueConverter
{
	private static TaskStatusChuaTiepNhan_ToVisible prDtNqwiZhdwitg010LW;

	public TaskStatusChuaTiepNhan_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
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
		int num = 2;
		bool flag = default;
		Visibility visibility = default;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						flag = iCGVg8Tij1cFGP2NyT6m.DwUTAOlWLtI(value, clsSYS_TYPE.ENUM_Task_Status.ChuaTiepNhan, false, iCGVg8Tij1cFGP2NyT6m.dNOTi5tct3m);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						visibility = Visibility.Visible;
						num = 12;
						break;
					case 1:
					case 3:
						return result;
					case 0:
						if (flag)
						{
							num3 = 5;
							continue;
						}
						goto case 4;
					case 4:
						result = visibility;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						visibility = Visibility.Hidden;
						num = 4;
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

	static TaskStatusChuaTiepNhan_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool QZWpJOwixmiymxPjEHtZ()
	{
		return prDtNqwiZhdwitg010LW == null;
	}

	internal static TaskStatusChuaTiepNhan_ToVisible ECyFBdwi4UkvroshfnmL()
	{
		return prDtNqwiZhdwitg010LW;
	}
}
