using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common_wpf;
using kcs_project_manager;

namespace kcs_assistant;

[DesignerGenerated]
public partial class ctrApp_Menu : UserControl, IComponentConnector
{
	public delegate void Menu_ClickedEventHandler();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Menu_ClickedEventHandler Menu_ClickedEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("mnuMain")]
	private Menu _mnuMain;

	internal static ctrApp_Menu i9g0N7wmjfbKvHJKOJOn;

	internal virtual Menu mnuMain
	{
		[CompilerGenerated]
		get
		{
			return _mnuMain;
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
						_mnuMain = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num2 = 4;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	public event Menu_ClickedEventHandler Menu_Clicked
	{
		[CompilerGenerated]
		add
		{
			int num = 1;
			Menu_ClickedEventHandler menu_ClickedEventHandler = default;
			Menu_ClickedEventHandler menu_ClickedEventHandler2 = default;
			Menu_ClickedEventHandler value2 = default;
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
						case 2:
							return;
						case 4:
							if ((object)menu_ClickedEventHandler == menu_ClickedEventHandler2)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
								{
									num3 = 8;
								}
								continue;
							}
							goto case 0;
						case 3:
							goto end_IL_0010;
						case 1:
							menu_ClickedEventHandler = Menu_ClickedEvent;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							menu_ClickedEventHandler2 = menu_ClickedEventHandler;
							num3 = 3;
							continue;
						}
						switch (num2)
						{
						case 992:
							break;
						default:
							return;
						case 11:
							menu_ClickedEventHandler = Interlocked.CompareExchange(ref Menu_ClickedEvent, value2, menu_ClickedEventHandler2);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
							{
								num3 = 9;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				value2 = (Menu_ClickedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(menu_ClickedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
				{
					num = 7;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Menu_ClickedEventHandler menu_ClickedEventHandler2 = default;
			Menu_ClickedEventHandler menu_ClickedEventHandler = default;
			Menu_ClickedEventHandler value2 = default;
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
							if (num2 == 11)
							{
								goto IL_004e;
							}
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 0;
						case 3:
							return;
						case 4:
							if ((object)menu_ClickedEventHandler2 == menu_ClickedEventHandler)
							{
								num3 = 3;
								continue;
							}
							goto IL_004e;
						case 2:
							break;
						case 0:
							menu_ClickedEventHandler2 = Interlocked.CompareExchange(ref Menu_ClickedEvent, value2, menu_ClickedEventHandler);
							num3 = 4;
							continue;
						case 1:
							{
								value2 = (Menu_ClickedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(menu_ClickedEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
								{
									num3 = 0;
								}
								continue;
							}
							IL_004e:
							menu_ClickedEventHandler = menu_ClickedEventHandler2;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 6;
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
				menu_ClickedEventHandler2 = Menu_ClickedEvent;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
				{
					num = 9;
				}
			}
		}
	}

	public ctrApp_Menu()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
		{
			num = 3;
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
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
				{
					num = 0;
				}
				break;
			}
		}
	}

	private void YsqDyU1S7d(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		Menu_ClickedEventHandler menu_ClickedEventHandler = default;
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
						if (menu_ClickedEventHandler == null)
						{
							num3 = 4;
							continue;
						}
						goto case 3;
					case 4:
						return;
					case 3:
						menu_ClickedEventHandler();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						KCS_WindowManager.Show<vProject_Manager>();
						num3 = 1;
						continue;
					case 1:
						break;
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
			menu_ClickedEventHandler = Menu_ClickedEvent;
			num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
			{
				num = 11;
			}
		}
	}

	private void MdZDi9dv9E(object P_0, RoutedEventArgs P_1)
	{
		int num = 4;
		Menu_ClickedEventHandler menu_ClickedEventHandler = default;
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
							goto case 3;
						}
						menu_ClickedEventHandler = Menu_ClickedEvent;
						num3 = 3;
						continue;
					case 1:
						return;
					case 2:
						return;
					case 4:
						break;
					case 0:
						menu_ClickedEventHandler();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						if (menu_ClickedEventHandler == null)
						{
							num3 = 2;
							continue;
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
			KCS_WindowManager.Show<vSearch_File>();
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
			{
				num = 10;
			}
		}
	}

	static ctrApp_Menu()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool H7h2X1wm5a2xxbKjxYQJ()
	{
		return i9g0N7wmjfbKvHJKOJOn == null;
	}

	internal static ctrApp_Menu oNx7bvwmHst64xMw4xAh()
	{
		return i9g0N7wmjfbKvHJKOJOn;
	}
}
