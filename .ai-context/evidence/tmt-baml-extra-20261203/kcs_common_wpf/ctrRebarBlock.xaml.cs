using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrRebarBlock : UserControl, IComponentConnector
{
	public delegate void Value_ChangedEventHandler(clsSYS_TYPE.STR_BAR_INFO xvalue);

	private clsSYS_TYPE.STR_BAR_INFO xobject;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Value_ChangedEventHandler Value_ChangedEvent;

	[AccessedThroughProperty("lblTextShow")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock _lblTextShow;

	internal static ctrRebarBlock UvkaRCw7cvmZ7e99gCtk;

	internal virtual TextBlock lblTextShow
	{
		[CompilerGenerated]
		get
		{
			return _lblTextShow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 1;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						_lblTextShow = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	public event Value_ChangedEventHandler Value_Changed
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
			Value_ChangedEventHandler value2 = default;
			Value_ChangedEventHandler value_ChangedEventHandler2 = default;
			Value_ChangedEventHandler value_ChangedEventHandler = default;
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
							if (num2 != 11)
							{
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							value2 = (Value_ChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(value_ChangedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 2;
							continue;
						case 2:
							value_ChangedEventHandler = Interlocked.CompareExchange(ref Value_ChangedEvent, value2, value_ChangedEventHandler2);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							if ((object)value_ChangedEventHandler == value_ChangedEventHandler2)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
								{
									num3 = 1;
								}
								continue;
							}
							break;
						case 1:
							return;
						case 3:
							break;
						case 4:
							value_ChangedEventHandler = Value_ChangedEvent;
							num3 = 3;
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
				value_ChangedEventHandler2 = value_ChangedEventHandler;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
				{
					num = 9;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 4;
			Value_ChangedEventHandler value_ChangedEventHandler2 = default;
			Value_ChangedEventHandler value_ChangedEventHandler = default;
			Value_ChangedEventHandler value2 = default;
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
							if (num2 != 11)
							{
								goto end_IL_0014;
							}
							if ((object)value_ChangedEventHandler2 == value_ChangedEventHandler)
							{
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 3;
						case 3:
							value_ChangedEventHandler = value_ChangedEventHandler2;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 8;
							}
							continue;
						case 1:
							break;
						case 4:
							value_ChangedEventHandler2 = Value_ChangedEvent;
							num3 = 3;
							continue;
						case 2:
							value2 = (Value_ChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(value_ChangedEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 1;
							continue;
						case 0:
							return;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					if (num2 != 992)
					{
						return;
					}
					continue;
					end_IL_0010:
					break;
				}
				value_ChangedEventHandler2 = Interlocked.CompareExchange(ref Value_ChangedEvent, value2, value_ChangedEventHandler);
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
				{
					num = 11;
				}
			}
		}
	}

	public ctrRebarBlock()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
		{
			num = 1;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 == 989)
				{
					num = num2;
					break;
				}
				return;
			case 0:
				return;
			case 1:
				InitializeComponent();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
				{
					num = 1;
				}
				break;
			}
		}
	}

	public void Set_Value(clsSYS_TYPE.STR_BAR_INFO xvalue)
	{
		int num = 2;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 2:
					xobject = xvalue;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
					{
						num2 = 6;
					}
					continue;
				case 1:
					RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblTextShow, xvalue.Get_to_ShowText(), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
					{
						num2 = 3;
					}
					continue;
				case 0:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	public void Set_Value(clsSYS_TYPE.cSTR_BAR_INFO xvalue)
	{
		int num = 2;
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
					goto case 1;
				case 1:
					RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblTextShow, xvalue.Get_to_ShowText(), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
					{
						num2 = 0;
					}
					break;
				case 0:
					return;
				case 2:
					xobject = xvalue.Convert_to_STR_BAR_INFO();
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
					{
						num2 = 1;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public clsSYS_TYPE.STR_BAR_INFO Get_Value()
	{
		int num = 1;
		clsSYS_TYPE.STR_BAR_INFO result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0025;
				case 1:
					result = xobject;
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_0084;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0084;
				IL_0084:
				return result;
			}
		}
	}

	private void VoSiJH1Rrm(object P_0, RoutedEventArgs P_1)
	{
	}

	private void og0iFYKx5F(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 3;
		clsSYS_TYPE.STR_BAR_INFO sTR_BAR_INFO = default;
		clsSYS_TYPE.STR_BAR_INFO default_value = default;
		bool flag = default;
		Value_ChangedEventHandler value_ChangedEventHandler = default;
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
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						sTR_BAR_INFO = clsFunc.WPF_Get_Select_Bar(default_value);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						if (!flag)
						{
							num3 = 9;
							continue;
						}
						return;
					case 4:
						return;
					case 6:
						return;
					case 7:
						return;
					case 11:
						flag = sTR_BAR_INFO.isNull();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 12;
						}
						continue;
					case 1:
						value_ChangedEventHandler = Value_ChangedEvent;
						num3 = 8;
						continue;
					case 9:
					case 10:
						Set_Value(sTR_BAR_INFO);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						value_ChangedEventHandler(sTR_BAR_INFO);
						num3 = 7;
						continue;
					case 3:
						default_value = default;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 13;
						}
						continue;
					case 2:
						break;
					case 8:
						if (value_ChangedEventHandler == null)
						{
							num3 = 6;
							continue;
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
			default_value.Set_from_ShowText(FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblTextShow, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io));
			num = 18;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
			{
				num = 7;
			}
		}
	}

	static ctrRebarBlock()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool xVm0E7w7EdUlbMeyJJbh()
	{
		return UvkaRCw7cvmZ7e99gCtk == null;
	}

	internal static ctrRebarBlock e1Mg2jw7Dbrisu9buIZ7()
	{
		return UvkaRCw7cvmZ7e99gCtk;
	}
}
