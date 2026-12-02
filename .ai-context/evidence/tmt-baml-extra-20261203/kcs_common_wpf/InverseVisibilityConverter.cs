using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

public class InverseVisibilityConverter : IValueConverter
{
	internal static InverseVisibilityConverter OhCxiswioKt4undb8q70;

	public InverseVisibilityConverter()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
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
		bool flag2 = default;
		object result = default;
		bool flag = default;
		Visibility visibility = default;
		while (true)
		{
			int num2 = num;
			do
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 18)
						{
							goto end_IL_0014;
						}
						if (!flag2)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 5;
					case 0:
					case 4:
						result = Visibility.Visible;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 15;
						}
						continue;
					case 3:
						result = Visibility.Visible;
						num3 = 7;
						continue;
					case 6:
					case 7:
					case 10:
					case 11:
						return result;
					case 8:
						flag = visibility == Visibility.Visible;
						num3 = 9;
						continue;
					case 9:
						if (flag)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 3;
					case 5:
						visibility = (Visibility)e9MTcwT0ofRUjYH0582v.DwUTAOlWLtI(value, e9MTcwT0ofRUjYH0582v.zLMT0IruxFn);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 8;
						}
						continue;
					case 2:
						break;
					case 1:
						result = Visibility.Collapsed;
						num3 = 6;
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
			while (num2 == 999);
			flag2 = value is Visibility;
			num = 18;
		}
	}

	object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Convert
		return this.Convert(value, targetType, parameter, culture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 2;
		object doNothing = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return doNothing;
				case 2:
					doNothing = Binding.DoNothing;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
					{
						num2 = 5;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ConvertBack
		return this.ConvertBack(value, targetType, parameter, culture);
	}

	static InverseVisibilityConverter()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool XpsQTfwiIvE4qAXKhSeT()
	{
		return OhCxiswioKt4undb8q70 == null;
	}

	internal static InverseVisibilityConverter rOqQvqwihxIfEqI4Qnck()
	{
		return OhCxiswioKt4undb8q70;
	}
}
