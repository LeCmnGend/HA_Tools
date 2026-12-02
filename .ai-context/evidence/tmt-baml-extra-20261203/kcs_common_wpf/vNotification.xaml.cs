using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using bx8t4gkFg3mSXkxusnX;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vNotification : Window, IComponentConnector
{
	private DispatcherTimer objTimer;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	[CompilerGenerated]
	private Border _borMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblApp_title")]
	private TextBlock _lblApp_title;

	[AccessedThroughProperty("txtMessage_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock _txtMessage_Title;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtMessage_Content")]
	[CompilerGenerated]
	private TextBlock _txtMessage_Content;

	internal static vNotification lfnhCcwrsMPm7d1DYHAH;

	internal virtual Border borMain
	{
		[CompilerGenerated]
		get
		{
			return _borMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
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
					_borMain = value;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblApp_title
	{
		[CompilerGenerated]
		get
		{
			return _lblApp_title;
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
						_lblApp_title = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num2 = 6;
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

	internal virtual TextBlock txtMessage_Title
	{
		[CompilerGenerated]
		get
		{
			return _txtMessage_Title;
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
					case 0:
						return;
					case 1:
						_txtMessage_Title = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num2 = 2;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual TextBlock txtMessage_Content
	{
		[CompilerGenerated]
		get
		{
			return _txtMessage_Content;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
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
					case 0:
						return;
					case 1:
						break;
					}
					goto IL_0035;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0035;
					IL_0035:
					_txtMessage_Content = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
					{
						num2 = 3;
					}
				}
			}
		}
	}

	public vNotification(string app_title, string message_title, string message_content)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 7;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
		{
			num = 2;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 17)
				{
					if (num2 == 997)
					{
						goto IL_004f;
					}
					goto case 8;
				}
				QoZX1RTnlliM0c91JfnK.DwUTAOlWLtI(objTimer, objTimer_Tick, QoZX1RTnlliM0c91JfnK.k89TnWtcvKB);
				num = 9;
				break;
			case 5:
				return;
			case 7:
				ItkmB4TcYkUnce3TX6RX.DwUTAOlWLtI(objTimer, ItkmB4TcYkUnce3TX6RX.BJGTcmgixDP);
				num2 = 17;
				goto IL_004f;
			case 8:
				objTimer = new DispatcherTimer();
				num = 6;
				break;
			case 9:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblApp_title, app_title, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num = 12;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
				{
					num = 0;
				}
				break;
			case 1:
				uRimRrTcDBcPRopcLxXI.DwUTAOlWLtI(this, false, uRimRrTcDBcPRopcLxXI.rt4TcRLtfPb);
				num = 8;
				break;
			case 3:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(txtMessage_Content, message_content, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num = 5;
				break;
			case 0:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(txtMessage_Title, message_title, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num = 3;
				break;
			case 4:
				SmT6BrThPINtOP0YLuIw.DwUTAOlWLtI(this, true, SmT6BrThPINtOP0YLuIw.IBIThSc9prh);
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
				{
					num = 9;
				}
				break;
			case 2:
				InitializeComponent();
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
				{
					num = 6;
				}
				break;
			case 6:
				{
					pUSaD3TnJT4jBEDBuOg7.DwUTAOlWLtI(objTimer, dFF1D6TnQ3PLUvXghspg.DwUTAOlWLtI(10.0, dFF1D6TnQ3PLUvXghspg.JnQTnGc2aXV), pUSaD3TnJT4jBEDBuOg7.PxhTnFdPVXZ);
					num = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
					{
						num = 7;
					}
					break;
				}
				IL_004f:
				num = num2;
				break;
			}
		}
	}

	private void KW23BwbFRx(object P_0, RoutedEventArgs P_1)
	{
		int num = 3;
		DoubleAnimation doubleAnimation = default;
		DoubleAnimation doubleAnimation3 = default;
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
					{
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						DoubleAnimation doubleAnimation6 = doubleAnimation;
						Rect rect = p6t7d4T2JfxPgoKFHluI.DwUTAOlWLtI(p6t7d4T2JfxPgoKFHluI.NMyT2Fd2qKb);
						qrGkFwTcfKRit2Aa2USg.DwUTAOlWLtI(doubleAnimation6, pM7kk9Tct0qPb317igNt.DwUTAOlWLtI(ref rect, pM7kk9Tct0qPb317igNt.dCeTcqv3GeY), qrGkFwTcfKRit2Aa2USg.nr9Tcseq63C);
						num3 = 6;
						continue;
					}
					case 6:
					{
						DoubleAnimation doubleAnimation4 = doubleAnimation;
						Rect rect = p6t7d4T2JfxPgoKFHluI.DwUTAOlWLtI(p6t7d4T2JfxPgoKFHluI.NMyT2Fd2qKb);
						na054gTcMblnugw82k9l.DwUTAOlWLtI(doubleAnimation4, pM7kk9Tct0qPb317igNt.DwUTAOlWLtI(ref rect, pM7kk9Tct0qPb317igNt.dCeTcqv3GeY) - geNLKMTcaxUA4rwqLTCo.DwUTAOlWLtI(this, geNLKMTcaxUA4rwqLTCo.spvTceOI9GA) - 5.0, na054gTcMblnugw82k9l.zhXTcvYtw6O);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
						{
							num3 = 5;
						}
						continue;
					}
					case 7:
						return;
					case 4:
						doubleAnimation3 = new DoubleAnimation();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						DqFe66TnP7fC9V6Q0ifE.DwUTAOlWLtI(objTimer, DqFe66TnP7fC9V6Q0ifE.UwPTnS98KLO);
						num3 = 7;
						continue;
					case 8:
						aX2HDHTn64GkyER2bJoa.DwUTAOlWLtI(this, Window.LeftProperty, doubleAnimation3, aX2HDHTn64GkyER2bJoa.li2TnOAP3U4);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						doubleAnimation = new DoubleAnimation();
						num = 17;
						break;
					case 5:
						HQnoMjTcgCuk2rBGJMoR.DwUTAOlWLtI(doubleAnimation, kgkMK5TnLaYNbRi1DQQU.DwUTAOlWLtI(dFF1D6TnQ3PLUvXghspg.DwUTAOlWLtI(0.5, dFF1D6TnQ3PLUvXghspg.JnQTnGc2aXV), kgkMK5TnLaYNbRi1DQQU.l3VTnXdIYtR), HQnoMjTcgCuk2rBGJMoR.kBZTcduyETB);
						num3 = 4;
						continue;
					case 10:
					{
						DoubleAnimation doubleAnimation5 = doubleAnimation3;
						Rect rect = p6t7d4T2JfxPgoKFHluI.DwUTAOlWLtI(p6t7d4T2JfxPgoKFHluI.NMyT2Fd2qKb);
						qrGkFwTcfKRit2Aa2USg.DwUTAOlWLtI(doubleAnimation5, DAoLVpT2llRtl3fYRgbu.DwUTAOlWLtI(ref rect, DAoLVpT2llRtl3fYRgbu.lOQT2WbgW5J) - GdOapSTc8qRM3NqKr7Ki.DwUTAOlWLtI(this, GdOapSTc8qRM3NqKr7Ki.ElfTcUQ81Ij) - 5.0, qrGkFwTcfKRit2Aa2USg.nr9Tcseq63C);
						num3 = 2;
						continue;
					}
					case 9:
						HQnoMjTcgCuk2rBGJMoR.DwUTAOlWLtI(doubleAnimation3, kgkMK5TnLaYNbRi1DQQU.DwUTAOlWLtI(dFF1D6TnQ3PLUvXghspg.DwUTAOlWLtI(0.5, dFF1D6TnQ3PLUvXghspg.JnQTnGc2aXV), kgkMK5TnLaYNbRi1DQQU.l3VTnXdIYtR), HQnoMjTcgCuk2rBGJMoR.kBZTcduyETB);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
					{
						DoubleAnimation doubleAnimation2 = doubleAnimation3;
						Rect rect = p6t7d4T2JfxPgoKFHluI.DwUTAOlWLtI(p6t7d4T2JfxPgoKFHluI.NMyT2Fd2qKb);
						na054gTcMblnugw82k9l.DwUTAOlWLtI(doubleAnimation2, DAoLVpT2llRtl3fYRgbu.DwUTAOlWLtI(ref rect, DAoLVpT2llRtl3fYRgbu.lOQT2WbgW5J) - GdOapSTc8qRM3NqKr7Ki.DwUTAOlWLtI(this, GdOapSTc8qRM3NqKr7Ki.ElfTcUQ81Ij) - 5.0, na054gTcMblnugw82k9l.zhXTcvYtw6O);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 15;
						}
						continue;
					}
					case 0:
						aX2HDHTn64GkyER2bJoa.DwUTAOlWLtI(this, Window.TopProperty, doubleAnimation, aX2HDHTn64GkyER2bJoa.li2TnOAP3U4);
						num = 8;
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

	private void Sjx3bvfWpL(object P_0, RoutedEventArgs P_1)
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
				case 0:
					return;
				case 1:
					break;
				}
				goto IL_0036;
				IL_0021:
				if (num == 989)
				{
					break;
				}
				goto IL_0036;
				IL_0036:
				I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public void objTimer_Tick(object sender, EventArgs e)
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
					I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
					{
						num2 = 5;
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

	private void S1Y32hHxa8(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 2;
		Window window2 = default;
		Window window = default;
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
							goto case 1;
						}
						window2 = null;
						num = 4;
						break;
					case 0:
						aPRc3RTchTG2ybjOpZL7.DwUTAOlWLtI(window2, WindowState.Normal, aPRc3RTchTG2ybjOpZL7.nejTc9RoMDI);
						num3 = 3;
						continue;
					case 3:
						jNwvbgTH2L4BWcc7MfLh.DwUTAOlWLtI(window2, jNwvbgTH2L4BWcc7MfLh.oDfTHKuRDW0);
						num = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num = 9;
						}
						break;
					case 1:
						window2 = window;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						window = GkbLcNkJwd7F03xarxj.WOlklvMsrl();
						num3 = 1;
						continue;
					case 4:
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

	static vNotification()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool tJxJT5wraMR6u6nfv0ar()
	{
		return lfnhCcwrsMPm7d1DYHAH == null;
	}

	internal static vNotification sJXWcowreor3mZWXekg6()
	{
		return lfnhCcwrsMPm7d1DYHAH;
	}
}
