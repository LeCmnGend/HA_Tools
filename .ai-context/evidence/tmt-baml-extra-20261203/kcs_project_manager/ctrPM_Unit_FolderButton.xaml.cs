using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace kcs_project_manager;

[DesignerGenerated]
public partial class ctrPM_Unit_FolderButton : UserControl, IComponentConnector
{
	public delegate void folder_clickEventHandler(string local_path);

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private folder_clickEventHandler folder_clickEvent;

	public string local_path;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("butLink")]
	private Button _butLink;

	internal static ctrPM_Unit_FolderButton t8a5gYw8Urh2Al76ng2w;

	internal virtual Button butLink
	{
		[CompilerGenerated]
		get
		{
			return _butLink;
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
						_butLink = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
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
	}

	public event folder_clickEventHandler folder_click
	{
		[CompilerGenerated]
		add
		{
			int num = 3;
			folder_clickEventHandler folder_clickEventHandler2 = default;
			folder_clickEventHandler value2 = default;
			folder_clickEventHandler folder_clickEventHandler3 = default;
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
								goto case 4;
							}
							return;
						case 3:
							folder_clickEventHandler2 = folder_clickEvent;
							num3 = 2;
							continue;
						case 4:
							value2 = (folder_clickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(folder_clickEventHandler3, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							if ((object)folder_clickEventHandler2 == folder_clickEventHandler3)
							{
								break;
							}
							goto case 2;
						case 1:
							folder_clickEventHandler2 = Interlocked.CompareExchange(ref folder_clickEvent, value2, folder_clickEventHandler3);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							folder_clickEventHandler3 = folder_clickEventHandler2;
							num3 = 4;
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
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			folder_clickEventHandler folder_clickEventHandler2 = default;
			folder_clickEventHandler folder_clickEventHandler3 = default;
			folder_clickEventHandler value2 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					IL_0010:
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						case 1:
							goto end_IL_0014;
						case 4:
							if ((object)folder_clickEventHandler2 == folder_clickEventHandler3)
							{
								num3 = 3;
								continue;
							}
							goto end_IL_0014;
						case 3:
							return;
						case 0:
							folder_clickEventHandler2 = Interlocked.CompareExchange(ref folder_clickEvent, value2, folder_clickEventHandler3);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num3 = 9;
							}
							continue;
						case 2:
							goto IL_00e8;
						}
						switch (num2)
						{
						case 992:
							break;
						default:
							return;
						case 11:
							value2 = (folder_clickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(folder_clickEventHandler3, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
							{
								num3 = 11;
							}
							continue;
						}
						goto IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					folder_clickEventHandler3 = folder_clickEventHandler2;
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
					{
						num = 11;
					}
					break;
					IL_00e8:
					folder_clickEventHandler2 = folder_clickEvent;
					num = 1;
					break;
				}
			}
		}
	}

	public ctrPM_Unit_FolderButton(string _local_path)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 7;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
		{
			num = 1;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 == 990)
				{
					num = num2;
					continue;
				}
				break;
			case 1:
				InitializeComponent();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
				{
					num = 2;
				}
				continue;
			case 0:
				break;
			case 2:
				return;
			}
			local_path = _local_path;
			num = 2;
		}
	}

	private void yvVsZn35Yt(object P_0, RoutedEventArgs P_1)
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
				tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(butLink, yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(local_path, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o), tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void cjusxmK8Le(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		folder_clickEventHandler folder_clickEventHandler2 = default;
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
						switch (num2)
						{
						case 990:
							break;
						default:
							goto end_IL_0010;
						case 9:
							goto IL_0087;
						}
						break;
					case 2:
						goto end_IL_0010;
					case 1:
						return;
					case 0:
						{
							folder_clickEventHandler2(local_path);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num3 = 1;
							}
							continue;
						}
						IL_0087:
						if (folder_clickEventHandler2 == null)
						{
							return;
						}
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 2;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			folder_clickEventHandler2 = folder_clickEvent;
			num = 9;
		}
	}

	static ctrPM_Unit_FolderButton()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool on9Mnvw8LSfqL8PmYrGH()
	{
		return t8a5gYw8Urh2Al76ng2w == null;
	}

	internal static ctrPM_Unit_FolderButton pgaAkcw8XLqlCIwDkNJp()
	{
		return t8a5gYw8Urh2Al76ng2w;
	}
}
