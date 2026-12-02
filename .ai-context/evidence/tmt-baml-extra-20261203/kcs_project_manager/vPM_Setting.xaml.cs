using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using iL76KksKE95g9jfGVVA;
using kcs_common;
using kcs_common_wpf;
using rPMJH5sDbvGuO94AGZy;
using ryl3avapOHJy058DEFG;

namespace kcs_project_manager;

[DesignerGenerated]
public partial class vPM_Setting : Window, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I4_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, string> _0024I5_002D2;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I9_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I10_002D0;

		private static _Closure_0024__ YeoJKewXULV1C6Qyl8vM;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
			{
				num = 1;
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

		static _Closure_0024__()
		{
			int num = 3;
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
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							return;
						case 2:
							break;
						case 3:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 2;
							continue;
						case 0:
							_0024I = new _Closure_0024__();
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num3 = 1;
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
				DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
				{
					num = 10;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__4_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 2;
			bool result = default;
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
							break;
						}
						goto case 2;
					case 2:
						result = x.xdata.type == molFunc_PM.ENUM_FolderType.Root;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num2 = 7;
						}
						continue;
					case 0:
					case 1:
						return result;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal string _Lambda_0024__5_002D2(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 2;
			string local_path = default;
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
						return local_path;
					case 2:
						local_path = x.local_path;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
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

		[SpecialName]
		internal bool _Lambda_0024__9_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 1;
			bool result = default;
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
					case 2:
						return result;
					case 1:
						result = x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectGroup;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num2 = 7;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__10_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 1;
			bool result = default;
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
						result = x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectGroup;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_008c;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_008c;
					IL_008c:
					return result;
				}
			}
		}

		internal static bool HYGUTOwXLqAqxUPpqdku()
		{
			return YeoJKewXULV1C6Qyl8vM == null;
		}

		internal static _Closure_0024__ wUw8IUwXXDicvm3O6BGI()
		{
			return YeoJKewXULV1C6Qyl8vM;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__5_002D0
	{
		public int _0024VB_0024Local_folder_id;

		public Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I0;

		internal static _Closure_0024__5_002D0 mI2DdowX6860k6TxIjJ5;

		public _Closure_0024__5_002D0(_Closure_0024__5_002D0 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
			{
				num = 3;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 991)
					{
						num = num2;
						break;
					}
					goto case 1;
				case 2:
					return;
				case 1:
					_0024VB_0024Local_folder_id = arg0._0024VB_0024Local_folder_id;
					num = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
					{
						num = 0;
					}
					break;
				case 3:
					if (arg0 == null)
					{
						num = 2;
						break;
					}
					goto case 1;
				case 0:
					return;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 2;
			bool result = default;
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
							break;
						}
						goto case 2;
					case 2:
						result = (x.parent_id == _0024VB_0024Local_folder_id) & (x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectGroup);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num2 = 6;
						}
						continue;
					case 0:
					case 1:
						return result;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__1(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 1;
			bool result = default;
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
						result = (x.parent_id == _0024VB_0024Local_folder_id) & (x.xdata.type != molFunc_PM.ENUM_FolderType.ProjectGroup);
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_007a;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_007a;
					IL_007a:
					return result;
				}
			}
		}

		static _Closure_0024__5_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool jRvAquwXOEVTDe5jCuTY()
		{
			return mI2DdowX6860k6TxIjJ5 == null;
		}

		internal static _Closure_0024__5_002D0 Y8R5BAwXQN3Sx2v0TjQ6()
		{
			return mI2DdowX6860k6TxIjJ5;
		}
	}

	[AccessedThroughProperty("borMain")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border _borMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	private TextBlock _lblForm_Title;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblWorkingFolder")]
	private TextBlock _lblWorkingFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("scrMain")]
	private ScrollViewer _scrMain;

	[AccessedThroughProperty("gridMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Grid _gridMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("butHelp_Big")]
	private Button _butHelp_Big;

	private static vPM_Setting V4XL8owU2QZKejaUxY2E;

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
						_borMain = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num2 = 0;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual TextBlock lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return _lblForm_Title;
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
						_lblForm_Title = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num2 = 0;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual TextBlock lblWorkingFolder
	{
		[CompilerGenerated]
		get
		{
			return _lblWorkingFolder;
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
						_lblWorkingFolder = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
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

	internal virtual ScrollViewer scrMain
	{
		[CompilerGenerated]
		get
		{
			return _scrMain;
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
						_scrMain = value;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num2 = 0;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual Grid gridMain
	{
		[CompilerGenerated]
		get
		{
			return _gridMain;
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
					_gridMain = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual Button butHelp_Big
	{
		[CompilerGenerated]
		get
		{
			return _butHelp_Big;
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
					_butHelp_Big = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
					{
						num2 = 1;
					}
				}
			}
		}
	}

	public vPM_Setting()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 8;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
		{
			num = 0;
		}
		int num2 = default;
		bool flag = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 14)
				{
					if (num2 == 994)
					{
						goto IL_004f;
					}
					goto case 1;
				}
				return;
			case 0:
				InitializeComponent();
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
				{
					num = 3;
				}
				break;
			case 3:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblWorkingFolder, hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num = 2;
				break;
			case 2:
				flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
				num = 4;
				break;
			case 5:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(butHelp_Big, Visibility.Collapsed, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num2 = 14;
				goto IL_004f;
			case 1:
				molFunc_PM.Get_ProjectGroup_List();
				num = 6;
				break;
			case 4:
				if (!flag)
				{
					return;
				}
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
				{
					num = 1;
				}
				break;
			case 6:
				{
					Relist_ProjectFolder();
					num = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
					{
						num = 6;
					}
					break;
				}
				IL_004f:
				num = num2;
				break;
			}
		}
	}

	private void SrPsOrpBiu(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 1;
		bool flag = default;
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
						if (num2 == 9)
						{
							return;
						}
						goto IL_0033;
					case 1:
						flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						break;
					case 2:
						goto end_IL_0010;
					}
					goto IL_007a;
					IL_0033:
					if (num2 == 990)
					{
						break;
					}
					goto IL_007a;
					IL_007a:
					if (!flag)
					{
						return;
					}
					num3 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
					{
						num3 = 2;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
			num = 9;
		}
	}

	private void IsAsQcYq7A(object P_0, RoutedEventArgs P_1)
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
					Helper_Func.Process_GoLink(hSe58ZsEnpEA2NYeDPw.SYS_Link_Help_PM);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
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

	private void bxbsGoSkkB(object P_0, RoutedEventArgs P_1)
	{
		int num = 7;
		bool flag = default;
		string select_Path = default;
		while (true)
		{
			int num2 = num;
			int num4;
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
							goto case 0;
						}
						if (flag)
						{
							return;
						}
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 7:
						select_Path = kcs_common.clsFunc.Get_Select_Path();
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 6;
						}
						continue;
					case 4:
						hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder = select_Path;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 2;
						}
						continue;
					case 10:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(select_Path, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						break;
					case 8:
						Relist_ProjectFolder();
						num3 = 4;
						continue;
					case 11:
						hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.Save();
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						molFunc_PM.Get_ProjectGroup_List(select_Path);
						num3 = 8;
						continue;
					case 0:
					case 2:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblWorkingFolder, select_Path, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						return;
					case 6:
						if (select_Path == null)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 10;
					case 9:
						return;
					case 1:
						num4 = 1;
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
			flag = (byte)num4 != 0;
			num = 18;
		}
	}

	public void Relist_ProjectFolder()
	{
		int num = 1;
		molFunc_PM.cSTR_ProjectFolder cSTR_ProjectFolder = default;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 0:
						jVjGloThkqe1E9ATyZlx.DwUTAOlWLtI(F7LSocThigm7LgplUvnC.DwUTAOlWLtI(gridMain, F7LSocThigm7LgplUvnC.HipThrELmyJ), jVjGloThkqe1E9ATyZlx.xC2Th3Acw6V);
						num3 = 3;
						continue;
					case 2:
						break;
					case 1:
						zABfisTKDPP1fMDttOWb.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridMain, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), zABfisTKDPP1fMDttOWb.dS8TKRLMuFf);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						cSTR_ProjectFolder = molFunc_PM.Data_ProjectFolders.FirstOrDefault([SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
						{
							int num4 = 2;
							bool result = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										if (num4 == 990)
										{
											break;
										}
										goto case 2;
									case 2:
										result = x.xdata.type == molFunc_PM.ENUM_FolderType.Root;
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
										{
											num5 = 7;
										}
										continue;
									case 0:
									case 1:
										return result;
									}
									break;
								}
							}
						});
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 8;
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
			Show_ProjectFolder_Ex(cSTR_ProjectFolder.id, 0);
			num = 10;
		}
	}

	public void Show_ProjectFolder_Ex(int folder_id, int level)
	{
		int num = 9;
		checked
		{
			ctrPM_ProjectGroup ctrPM_ProjectGroup2 = default;
			bool flag3 = default;
			ctrPM_Folders ctrPM_Folders2 = default;
			bool is_root = default;
			molFunc_PM.cSTR_ProjectFolder cSTR_ProjectFolder = default;
			_Closure_0024__5_002D0 obj = default;
			List<string> list = default;
			IEnumerator<molFunc_PM.cSTR_ProjectFolder> enumerator = default;
			int num5 = default;
			molFunc_PM.cSTR_ProjectFolder current = default;
			bool flag2 = default;
			int num7 = default;
			bool flag = default;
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
							if (num2 != 31)
							{
								if (num2 == 1012)
								{
									goto end_IL_0014;
								}
								goto case 20;
							}
							voF0psThgT6qEwdq5Iov.DwUTAOlWLtI(ctrPM_ProjectGroup2, wM2bQgTVtIUTv8ORNyyV.DwUTAOlWLtI(F7LSocThigm7LgplUvnC.DwUTAOlWLtI(gridMain, F7LSocThigm7LgplUvnC.HipThrELmyJ), wM2bQgTVtIUTv8ORNyyV.RGFTVqynT4K) - 1, voF0psThgT6qEwdq5Iov.FdWThd8pAgk);
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
							{
								num3 = 10;
							}
							continue;
						case 4:
							kQwXdJThM87HuaAnbtTG.DwUTAOlWLtI(ctrPM_ProjectGroup2, new Thickness((double)(level * 20) + U8GUpRTjfu2KsgB0DyGS.DwUTAOlWLtI(level, 3.0, U8GUpRTjfu2KsgB0DyGS.RahTjsE2lwJ), 5.0, 0.0, 5.0), kQwXdJThM87HuaAnbtTG.TX0Thv8nlGs);
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
							{
								num3 = 17;
							}
							continue;
						case 24:
							if (flag3)
							{
								num = 20;
								break;
							}
							return;
						case 18:
							pInsJlKF8Y();
							num3 = 3;
							continue;
						case 12:
							ctrPM_ProjectGroup2.Create_ProjectGroup += Create_ProjectGroup;
							num3 = 13;
							continue;
						case 14:
							pInsJlKF8Y();
							num3 = 15;
							continue;
						case 21:
							voF0psThgT6qEwdq5Iov.DwUTAOlWLtI(ctrPM_Folders2, wM2bQgTVtIUTv8ORNyyV.DwUTAOlWLtI(F7LSocThigm7LgplUvnC.DwUTAOlWLtI(gridMain, F7LSocThigm7LgplUvnC.HipThrELmyJ), wM2bQgTVtIUTv8ORNyyV.RGFTVqynT4K) - 1, voF0psThgT6qEwdq5Iov.FdWThd8pAgk);
							num3 = 16;
							continue;
						case 10:
							num3 = 5;
							continue;
						case 19:
							is_root = true;
							num3 = 17;
							continue;
						case 2:
							ctrPM_Folders2.Convert_List += Object_Convert_List;
							num3 = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num3 = 18;
							}
							continue;
						case 1:
						case 17:
							ctrPM_ProjectGroup2 = new ctrPM_ProjectGroup(cSTR_ProjectFolder.local_path, is_root);
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 4;
							}
							continue;
						case 16:
							return;
						case 8:
							obj._0024VB_0024Local_folder_id = folder_id;
							num3 = 22;
							continue;
						case 23:
							flag3 = list.Count > 0;
							num = 24;
							break;
						case 13:
							IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridMain, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ctrPM_ProjectGroup2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
							num = 31;
							break;
						case 7:
							kQwXdJThM87HuaAnbtTG.DwUTAOlWLtI(ctrPM_Folders2, new Thickness((double)((level + 1) * 20) + U8GUpRTjfu2KsgB0DyGS.DwUTAOlWLtI(level + 1, 3.0, U8GUpRTjfu2KsgB0DyGS.RahTjsE2lwJ), 5.0, 0.0, 5.0), kQwXdJThM87HuaAnbtTG.TX0Thv8nlGs);
							num = 2;
							break;
						case 3:
							IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(gridMain, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ctrPM_Folders2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
							num3 = 21;
							continue;
						case 20:
							ctrPM_Folders2 = new ctrPM_Folders(list);
							num3 = 7;
							continue;
						case 22:
							cSTR_ProjectFolder = molFunc_PM.Data_ProjectFolders.Select_by_ID(obj._0024VB_0024Local_folder_id);
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 14;
							}
							continue;
						case 5:
							try
							{
								enumerator = molFunc_PM.Data_ProjectFolders.Where(obj._Lambda_0024__0).GetEnumerator();
								int num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
								{
									num4 = 11;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 != 12)
										{
											if (num5 != 992)
											{
												break;
											}
											goto IL_03d2;
										}
										Show_ProjectFolder_Ex(current.id, level + 1);
										num4 = 3;
										continue;
									case 4:
										current = enumerator.Current;
										num5 = 12;
										goto IL_03d2;
									case 2:
										if (!flag2)
										{
											num4 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
											{
												num4 = 6;
											}
											continue;
										}
										goto case 4;
									case 1:
									case 3:
										break;
									case 0:
										goto end_IL_03d6;
										IL_03d2:
										num4 = num5;
										continue;
									}
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
									{
										num4 = 2;
									}
									continue;
									end_IL_03d6:
									break;
								}
							}
							finally
							{
								int num6;
								if (enumerator == null)
								{
									num6 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
									{
										num6 = 1;
									}
									goto IL_04de;
								}
								goto IL_0526;
								IL_04de:
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 990)
										{
											goto IL_04da;
										}
										break;
									case 1:
										goto end_IL_04de;
									case 0:
										break;
									case 2:
										goto end_IL_04de;
									}
									goto IL_0526;
									IL_04da:
									num6 = num7;
									continue;
									end_IL_04de:
									break;
								}
								goto end_IL_04a6;
								IL_0526:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num6 = 2;
								goto IL_04de;
								end_IL_04a6:;
							}
							goto case 6;
						case 0:
							if (!flag)
							{
								num3 = 24;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 19;
						case 9:
							obj = new _Closure_0024__5_002D0(obj);
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 8;
							}
							continue;
						case 11:
							flag = cSTR_ProjectFolder.xdata.type == molFunc_PM.ENUM_FolderType.Root;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num3 = 13;
							}
							continue;
						case 15:
							is_root = false;
							num3 = 30;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 11;
							}
							continue;
						case 6:
							list = molFunc_PM.Data_ProjectFolders.Where(obj._Lambda_0024__1).Select((_Closure_0024__._0024I5_002D2 == null) ? (_Closure_0024__._0024I5_002D2 = [SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
							{
								int num8 = 2;
								string local_path = default;
								while (true)
								{
									int num9 = num8;
									while (true)
									{
										switch (num9)
										{
										default:
											if (num8 == 990)
											{
												goto end_IL_0014;
											}
											goto case 0;
										case 0:
										case 1:
											return local_path;
										case 2:
											local_path = x.local_path;
											num9 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
											{
												num9 = 1;
											}
											break;
										}
										continue;
										end_IL_0014:
										break;
									}
								}
							}) : _Closure_0024__._0024I5_002D2).ToList();
							num3 = 23;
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
			}
		}
	}

	public void Object_Convert_List(List<string> xlist)
	{
		int num = 1;
		bool flag2 = default;
		List<string>.Enumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		molFunc_PM.cSTR_FolderData cSTR_FolderData = default;
		string current = default;
		int num8 = default;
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
						if (num2 != 14)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 1:
						flag2 = xlist.Count == 0;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						molFunc_PM.Get_ProjectGroup_List(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder);
						num3 = 6;
						continue;
					case 4:
						return;
					case 5:
						return;
					case 6:
						Relist_ProjectFolder();
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						num3 = 7;
						continue;
					case 0:
						break;
					case 7:
						try
						{
							enumerator = xlist.GetEnumerator();
							int num4 = 1;
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num5 != 13)
									{
										if (num5 == 993)
										{
											goto IL_0127;
										}
										goto case 1;
									}
									if (flag)
									{
										break;
									}
									num6 = 5;
									goto IL_0123;
								case 1:
								case 4:
									flag = enumerator.MoveNext();
									num6 = 11;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
									{
										num6 = 13;
									}
									goto IL_0123;
								case 0:
									cSTR_FolderData = new molFunc_PM.cSTR_FolderData
									{
										type = molFunc_PM.ENUM_FolderType.ProjectGroup
									};
									num4 = 3;
									continue;
								case 3:
									fKt3MBs2ZIvlfArt9AD.C2CspMqZXb(current, cSTR_FolderData);
									num4 = 4;
									continue;
								case 2:
									break;
								case 5:
									goto end_IL_012b;
									IL_0123:
									num5 = num6;
									goto IL_0127;
									IL_0127:
									num4 = num5;
									continue;
								}
								current = enumerator.Current;
								num4 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
								{
									num4 = 0;
								}
								continue;
								end_IL_012b:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num7 = 3;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 988)
									{
										num7 = num8;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 3;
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
			while (num2 == 995);
			if (flag2)
			{
				break;
			}
			num = 14;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
			{
				num = 10;
			}
		}
	}

	public void Create_ProjectGroup(string new_path)
	{
		int num = 3;
		molFunc_PM.cSTR_FolderData cSTR_FolderData = default;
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
						molFunc_PM.Get_ProjectGroup_List(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						cSTR_FolderData = new molFunc_PM.cSTR_FolderData
						{
							type = molFunc_PM.ENUM_FolderType.ProjectGroup
						};
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						return;
					case 0:
						break;
					case 3:
						c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(new_path, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
						num3 = 2;
						continue;
					case 4:
						Relist_ProjectFolder();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 1;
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
			fKt3MBs2ZIvlfArt9AD.C2CspMqZXb(new_path, cSTR_FolderData);
			num = 11;
		}
	}

	private void pInsJlKF8Y()
	{
		int num = 2;
		RowDefinition rowDefinition = default;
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
						if (num2 == 9)
						{
							T1G4cfThuZCjjqcUcqgw.DwUTAOlWLtI(F7LSocThigm7LgplUvnC.DwUTAOlWLtI(gridMain, F7LSocThigm7LgplUvnC.HipThrELmyJ), rowDefinition, T1G4cfThuZCjjqcUcqgw.Si9ThCP8PON);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto end_IL_0014;
					case 0:
						return;
					case 1:
						break;
					case 2:
						rowDefinition = new RowDefinition();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 5;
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
			while (num2 == 990);
			nNoYXoTVYryRhRZhTS8G.DwUTAOlWLtI(rowDefinition, BeBHFFTtlgtprlv88oW4.DwUTAOlWLtI(BeBHFFTtlgtprlv88oW4.vwWTtWtlNvw), nNoYXoTVYryRhRZhTS8G.hg3TVmP7qQs);
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
			{
				num = 9;
			}
		}
	}

	private void psfsFdVRay(object P_0, RoutedEventArgs P_1)
	{
		int num = 3;
		bool flag = default;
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
							goto end_IL_0014;
						}
						if (!flag)
						{
							num3 = 2;
							continue;
						}
						goto case 4;
					case 0:
					case 2:
						OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						return;
					case 5:
						return;
					case 4:
						kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C78F55 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e));
						num3 = 5;
						continue;
					case 3:
						break;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 993)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = molFunc_PM.Data_ProjectFolders.FirstOrDefault((_Closure_0024__._0024I9_002D0 == null) ? (_Closure_0024__._0024I9_002D0 = [SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
			{
				int num4 = 1;
				bool result = default;
				while (true)
				{
					int num5 = num4;
					while (true)
					{
						switch (num5)
						{
						default:
							if (num4 == 990)
							{
								goto end_IL_0014;
							}
							goto case 0;
						case 0:
						case 2:
							return result;
						case 1:
							result = x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectGroup;
							num5 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num5 = 7;
							}
							break;
						}
						continue;
						end_IL_0014:
						break;
					}
				}
			}) : _Closure_0024__._0024I9_002D0) == null;
			num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
			{
				num = 12;
			}
		}
	}

	private void oG7slK4Cjf(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		bool flag2 = default;
		bool flag = default;
		string text = default;
		List<molFunc_PM.cSTR_ProjectFolder>.Enumerator enumerator = default;
		int num6 = default;
		bool flag4 = default;
		molFunc_PM.cSTR_ProjectFolder current = default;
		bool flag3 = default;
		List<string> list = default;
		int num8 = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						goto IL_02f6;
					case 5:
						if (flag2)
						{
							num3 = 6;
							continue;
						}
						goto IL_02f6;
					case 9:
						return;
					case 11:
						return;
					case 7:
						flag = kcs_common_wpf.clsFunc.WPF_MsgBox_Confirm(text) == kcs_common_wpf.clsFunc.ENUM_Dialog_Result.Cancel;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 3;
						}
						continue;
					case 12:
						try
						{
							enumerator = molFunc_PM.Data_ProjectFolders.Where([SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
							{
								int num9 = 1;
								bool result = default;
								while (true)
								{
									int num10 = num9;
									while (true)
									{
										switch (num10)
										{
										default:
											goto IL_0025;
										case 1:
											result = x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectGroup;
											num10 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
											{
												num10 = 0;
											}
											continue;
										case 0:
										case 2:
											break;
										}
										goto IL_008c;
										IL_0025:
										if (num9 == 990)
										{
											break;
										}
										goto IL_008c;
										IL_008c:
										return result;
									}
								}
							}).ToList().GetEnumerator();
							int num4 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num4 = 2;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 != 15)
									{
										if (num6 == 995)
										{
											goto IL_011b;
										}
										goto case 1;
									}
									goto case 2;
								case 6:
									flag4 = wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(fKt3MBs2ZIvlfArt9AD.J4Us03SjLo(current.local_path), false, false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
									{
										num4 = 13;
									}
									continue;
								case 2:
								case 3:
									flag3 = enumerator.MoveNext();
									num4 = 4;
									continue;
								case 5:
									list.Add(current.local_path);
									num4 = 2;
									continue;
								case 7:
									current = enumerator.Current;
									num4 = 6;
									continue;
								case 4:
									if (!flag3)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
										{
											num4 = 7;
										}
										continue;
									}
									goto case 7;
								case 1:
									if (!flag4)
									{
										int num5 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
										{
											num5 = 14;
										}
										num6 = num5;
										goto IL_011b;
									}
									goto case 5;
								case 0:
									break;
									IL_011b:
									num4 = num6;
									continue;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num7 = 0;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 988)
									{
										num7 = num8;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 2;
					case 2:
						flag2 = list.Count > 0;
						num = 5;
						break;
					case 8:
					case 10:
						list = new List<string>();
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 12;
						}
						continue;
					case 4:
						Relist_ProjectFolder();
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 9;
						}
						continue;
					case 6:
						kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F67EDD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), jpYetxaKWbnqD0ITwKo.Ff0a0OIiO7(list, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABB46F7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449)), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5));
						num = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num = 19;
						}
						break;
					case 0:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359D6A0B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 7;
						continue;
					case 1:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEB53A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
						{
							num3 = 15;
						}
						continue;
					case 3:
						{
							if (flag)
							{
								return;
							}
							num3 = 8;
							continue;
						}
						IL_02f6:
						molFunc_PM.Get_ProjectGroup_List(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder);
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
		}
	}

	static vPM_Setting()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool pUFwWLwUKKHjXamcYQuk()
	{
		return V4XL8owU2QZKejaUxY2E == null;
	}

	internal static vPM_Setting HvQ7g2wUp5IWrbuJd5ly()
	{
		return V4XL8owU2QZKejaUxY2E;
	}
}
