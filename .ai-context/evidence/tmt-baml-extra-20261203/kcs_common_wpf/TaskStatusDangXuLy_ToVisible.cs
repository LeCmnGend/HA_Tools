using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class TaskStatusDangXuLy_ToVisible : IValueConverter
{
	internal static TaskStatusDangXuLy_ToVisible RJ9kUjwi7L4J17TUgodS;

	public TaskStatusDangXuLy_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
		{
			num = 4;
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
		int num = 4;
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
							goto case 0;
						}
						if (!flag)
						{
							num3 = 2;
							continue;
						}
						goto case 5;
					case 3:
						break;
					case 0:
					case 6:
						return result;
					case 5:
						visibility = Visibility.Hidden;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						visibility = Visibility.Visible;
						num3 = 3;
						continue;
					case 1:
					case 2:
						result = visibility;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 0;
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
			flag = iCGVg8Tij1cFGP2NyT6m.DwUTAOlWLtI(value, clsSYS_TYPE.ENUM_Task_Status.DangChoXuLy, false, iCGVg8Tij1cFGP2NyT6m.dNOTi5tct3m);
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

	static TaskStatusDangXuLy_ToVisible()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool TVDki7wiyaoKcSYgTR5a()
	{
		return RJ9kUjwi7L4J17TUgodS == null;
	}

	internal static TaskStatusDangXuLy_ToVisible EpBc17wiiyyXJRTwaB7b()
	{
		return RJ9kUjwi7L4J17TUgodS;
	}
}
