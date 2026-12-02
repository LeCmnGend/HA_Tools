using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrTextblock : UserControl, IComponentConnector
{
	public delegate void Value_ChangedEventHandler(string xvalue);

	private string _ShowValue;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Value_ChangedEventHandler Value_ChangedEvent;

	[AccessedThroughProperty("lblTextShow")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock _lblTextShow;

	[AccessedThroughProperty("txtInput")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBox _txtInput;

	internal static ctrTextblock NlrQHTw7s9SwPHscqR9q;

	public string ShowValue
	{
		get
		{
			int num = 2;
			string showValue = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 2:
						showValue = _ShowValue;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0060;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0060;
					IL_0060:
					return showValue;
				}
			}
		}
		set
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
						goto case 2;
					case 0:
						return;
					case 2:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblTextShow, value, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num2 = 1;
						}
						break;
					case 1:
						_ShowValue = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num2 = 2;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}
	}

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
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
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

	internal virtual TextBox txtInput
	{
		[CompilerGenerated]
		get
		{
			return _txtInput;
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
						_txtInput = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num2 = 4;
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
			int num = 3;
			Value_ChangedEventHandler value_ChangedEventHandler = default;
			Value_ChangedEventHandler value_ChangedEventHandler2 = default;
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
						case 0:
							goto end_IL_0010;
						case 3:
							value_ChangedEventHandler = Value_ChangedEvent;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 2;
							}
							continue;
						case 2:
							value_ChangedEventHandler2 = value_ChangedEventHandler;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							if ((object)value_ChangedEventHandler == value_ChangedEventHandler2)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto case 2;
						case 4:
							return;
						}
						switch (num2)
						{
						case 992:
							break;
						default:
							return;
						case 11:
							value_ChangedEventHandler = Interlocked.CompareExchange(ref Value_ChangedEvent, value2, value_ChangedEventHandler2);
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
							{
								num3 = 1;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				value2 = (Value_ChangedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(value_ChangedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
				{
					num = 1;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 1;
			Value_ChangedEventHandler value_ChangedEventHandler = default;
			Value_ChangedEventHandler value2 = default;
			Value_ChangedEventHandler value_ChangedEventHandler2 = default;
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
							return;
						case 1:
							value_ChangedEventHandler = Value_ChangedEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							value2 = (Value_ChangedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(value_ChangedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							value_ChangedEventHandler2 = value_ChangedEventHandler;
							num3 = 3;
							continue;
						case 2:
							value_ChangedEventHandler = Interlocked.CompareExchange(ref Value_ChangedEvent, value2, value_ChangedEventHandler2);
							num3 = 4;
							continue;
						case 4:
							if ((object)value_ChangedEventHandler == value_ChangedEventHandler2)
							{
								break;
							}
							goto case 0;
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
				num = 8;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
				{
					num = 11;
				}
			}
		}
	}

	public ctrTextblock()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
		{
			num = 6;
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
					continue;
				}
				break;
			case 1:
				break;
			case 0:
				return;
			}
			InitializeComponent();
			num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
			{
				num = 0;
			}
		}
	}

	private void WHKiS902Pg(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 2;
		TextBox textBox = default;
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
							goto case 1;
						}
						DRMMbaTpYFKRH5kntXRL.DwUTAOlWLtI(Voq9YGTKcx5VcEdn9fI3.DwUTAOlWLtI(this, Voq9YGTKcx5VcEdn9fI3.YbtTKEVL2gV), (VB_0024AnonymousDelegate_0)([SpecialName] () =>
						{
							int num4 = 1;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										goto IL_0021;
									case 1:
										break;
									case 0:
										return;
									}
									goto IL_0034;
									IL_0021:
									if (num4 == 989)
									{
										break;
									}
									goto IL_0034;
									IL_0034:
									iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtInput, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
									{
										num5 = 3;
									}
								}
							}
						}), DispatcherPriority.ApplicationIdle, new object[0], DRMMbaTpYFKRH5kntXRL.znpTpm25mWR);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						textBox = txtInput;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 7;
						}
						continue;
					case 3:
						textBox = null;
						num = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num = 10;
						}
						break;
					case 4:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(textBox, FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblTextShow, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io), x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num3 = 6;
						continue;
					case 6:
						ghC5nXT2ikMEoe42F05C.DwUTAOlWLtI(textBox, ghC5nXT2ikMEoe42F05C.Nc5T2rRaeUn);
						num = 3;
						break;
					case 2:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(lblTextShow, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 11;
						}
						continue;
					case 5:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(textBox, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num3 = 11;
						}
						continue;
					case 0:
						return;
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

	private void Pkyiz2F7Gm(object P_0, KeyEventArgs P_1)
	{
		int num = 13;
		Key key = default;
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
						if (num2 != 21)
						{
							goto end_IL_0014;
						}
						if (key != Key.Return)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
							{
								num3 = 20;
							}
							continue;
						}
						goto case 8;
					case 2:
						value_ChangedEventHandler(FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblTextShow, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io));
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 12;
						}
						continue;
					case 12:
						return;
					case 6:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(txtInput, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 7;
						continue;
					case 7:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(lblTextShow, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 1;
						}
						continue;
					case 8:
						ShowValue = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtInput, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						value_ChangedEventHandler = Value_ChangedEvent;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 10;
						}
						continue;
					case 5:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(txtInput, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 4;
						}
						continue;
					case 10:
						if (value_ChangedEventHandler == null)
						{
							return;
						}
						num3 = 2;
						continue;
					case 3:
						return;
					case 0:
					case 11:
						if (key != Key.Escape)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						break;
					case 4:
						return;
					case 13:
						goto end_IL_0010;
					case 9:
						break;
					case 14:
						return;
					}
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(lblTextShow, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num3 = 5;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 1002)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			key = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH);
			num = 21;
		}
	}

	private void EQ7rA7pn7d(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0021;
				case 1:
					break;
				case 0:
					return;
				}
				goto IL_0034;
				IL_0021:
				if (num == 989)
				{
					break;
				}
				goto IL_0034;
				IL_0034:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblTextShow, ShowValue, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
				{
					num2 = 6;
				}
			}
		}
	}

	private void opWrT6IyJh(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0025;
				case 2:
					return;
				case 1:
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(lblTextShow, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					break;
				}
				goto IL_006b;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_006b;
				IL_006b:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(txtInput, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
				{
					num2 = 2;
				}
			}
		}
	}

	static ctrTextblock()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool CoUj66w7aDqkK1KTpIkW()
	{
		return NlrQHTw7s9SwPHscqR9q == null;
	}

	internal static ctrTextblock XAX3Zdw7edqRVhPQREsV()
	{
		return NlrQHTw7s9SwPHscqR9q;
	}
}
