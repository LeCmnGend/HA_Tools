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
using kcs_common;
using kcs_common_wpf;
using mRqfZPMoFYh0ljNfF1m;
using rPMJH5sDbvGuO94AGZy;

namespace kcs_project_manager;

[DesignerGenerated]
public partial class vPM_Project_Add : Window, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<string, string> _0024I4_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I4_002D1;

		internal static _Closure_0024__ lmZD00wXms4eAnIMudRP;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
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

		static _Closure_0024__()
		{
			int num = 2;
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
								goto case 2;
							}
							return;
						case 0:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 7;
							}
							continue;
						case 1:
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 1;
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
				_0024I = new _Closure_0024__();
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
				{
					num = 10;
				}
			}
		}

		[SpecialName]
		internal string _Lambda_0024__4_002D0(string x)
		{
			int num = 2;
			string result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 0:
					case 1:
						return result;
					case 2:
						break;
					}
					goto IL_005f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_005f;
					IL_005f:
					result = yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(x, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
					{
						num2 = 1;
					}
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__4_002D1(molFunc_PM.cSTR_ProjectFolder x)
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
						result = (x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectGroup) & (x.Get_SubGroup_List().Count == 0);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num2 = 3;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		internal static bool WxvyD4wXtKZ2Y1eeCK26()
		{
			return lmZD00wXms4eAnIMudRP == null;
		}

		internal static _Closure_0024__ kMk7lBwXq7ga91uCaohy()
		{
			return lmZD00wXms4eAnIMudRP;
		}
	}

	public string templete_path;

	public string project_name;

	public string project_folder;

	public string project_path;

	[AccessedThroughProperty("borMain")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border _borMain;

	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock _lblForm_Title;

	[AccessedThroughProperty("mainGrid")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Grid _mainGrid;

	[AccessedThroughProperty("cboTemplete")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ComboBox _cboTemplete;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtProjectName")]
	private TextBox _txtProjectName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtProjectFolder")]
	private TextBox _txtProjectFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkIsMakeSlug")]
	private CheckBox _chkIsMakeSlug;

	[AccessedThroughProperty("chkIsWithDate")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private CheckBox _chkIsWithDate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblProjectGroup")]
	private TextBlock _lblProjectGroup;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("butOk")]
	private Button _butOk;

	internal static vPM_Project_Add O51obewUkN5qhpwLg1G2;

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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
					{
						num2 = 0;
					}
				}
			}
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
					_lblForm_Title = value;
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual Grid mainGrid
	{
		[CompilerGenerated]
		get
		{
			return _mainGrid;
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
						_mainGrid = value;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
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

	internal virtual ComboBox cboTemplete
	{
		[CompilerGenerated]
		get
		{
			return _cboTemplete;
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
						_cboTemplete = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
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

	internal virtual TextBox txtProjectName
	{
		[CompilerGenerated]
		get
		{
			return _txtProjectName;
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
						_txtProjectName = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num2 = 1;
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

	internal virtual TextBox txtProjectFolder
	{
		[CompilerGenerated]
		get
		{
			return _txtProjectFolder;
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
						_txtProjectFolder = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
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
			while (num == 989);
		}
	}

	internal virtual CheckBox chkIsMakeSlug
	{
		[CompilerGenerated]
		get
		{
			return _chkIsMakeSlug;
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
						_chkIsMakeSlug = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num2 = 3;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual CheckBox chkIsWithDate
	{
		[CompilerGenerated]
		get
		{
			return _chkIsWithDate;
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
					_chkIsWithDate = value;
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblProjectGroup
	{
		[CompilerGenerated]
		get
		{
			return _lblProjectGroup;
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
						_lblProjectGroup = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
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

	internal virtual Button butOk
	{
		[CompilerGenerated]
		get
		{
			return _butOk;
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
						_butOk = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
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

	public vPM_Project_Add()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 14;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
		{
			num = 1;
		}
		int num3 = default;
		bool flag2 = default;
		bool flag = default;
		List<string> source = default;
		List<string> xList = default;
		molFunc_PM.cSTR_ProjectFolder cSTR_ProjectFolder = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			default:
				if (num3 != 26)
				{
					if (num3 == 1006)
					{
						goto IL_004f;
					}
					goto case 15;
				}
				goto case 12;
			case 1:
				return;
			case 10:
				flag2 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_LastProjectGroup, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) & FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_LastProjectGroup, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep) & hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.lEMMvYuUYr(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_LastProjectGroup);
				num = 17;
				break;
			case 18:
				if (flag)
				{
					num = 15;
					break;
				}
				goto case 4;
			case 0:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblProjectGroup, hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_LastProjectGroup, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num = 12;
				break;
			case 16:
				source = Helper_Func.Get_SubFolder_in_Folder(molFunc_PM.SYS_Path_PM_TempleteFolder);
				num = 5;
				break;
			case 14:
				kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
				num = 7;
				break;
			case 8:
				kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
				num = 16;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
				{
					num = 1;
				}
				break;
			case 6:
				XPLTYPTnBXugyQar5ycR.DwUTAOlWLtI(chkIsWithDate, hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_NewProject_NameWithDate, XPLTYPTnBXugyQar5ycR.osmTnbDheRI);
				num = 8;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
				{
					num = 22;
				}
				break;
			case 4:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblProjectGroup, hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num2 = 26;
				goto IL_004b;
			case 7:
				InitializeComponent();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
				{
					num = 16;
				}
				break;
			case 3:
				kcs_common_wpf.clsFunc.WPF_Relist_Array_to_Combo(cboTemplete, xList, yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_LastProjectTemplete, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o));
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
				{
					num = 10;
				}
				break;
			case 15:
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblProjectGroup, cSTR_ProjectFolder.local_path, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num = 17;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
				{
					num = 13;
				}
				break;
			case 12:
			case 13:
				XPLTYPTnBXugyQar5ycR.DwUTAOlWLtI(chkIsMakeSlug, hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_NewProject_NameIsSlug, XPLTYPTnBXugyQar5ycR.osmTnbDheRI);
				num = 18;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
				{
					num = 6;
				}
				break;
			case 17:
				if (!flag2)
				{
					num = 11;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
					{
						num = 5;
					}
					break;
				}
				goto case 0;
			case 2:
				flag = cSTR_ProjectFolder != null;
				num2 = 18;
				goto IL_004b;
			case 5:
				xList = source.Select((_Closure_0024__._0024I4_002D0 == null) ? (_Closure_0024__._0024I4_002D0 = [SpecialName] (string x) =>
				{
					int num4 = 2;
					string result = default;
					while (true)
					{
						int num5 = num4;
						while (true)
						{
							switch (num5)
							{
							default:
								goto IL_0025;
							case 0:
							case 1:
								return result;
							case 2:
								break;
							}
							goto IL_005f;
							IL_0025:
							if (num4 == 990)
							{
								break;
							}
							goto IL_005f;
							IL_005f:
							result = yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(x, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o);
							num5 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
							{
								num5 = 1;
							}
						}
					}
				}) : _Closure_0024__._0024I4_002D0).ToList();
				num = 3;
				break;
			case 9:
			case 11:
				{
					cSTR_ProjectFolder = molFunc_PM.Data_ProjectFolders.Where([SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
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
									result = (x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectGroup) & (x.Get_SubGroup_List().Count == 0);
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
									{
										num5 = 3;
									}
									break;
								}
								continue;
								end_IL_0014:
								break;
							}
						}
					}).FirstOrDefault();
					num = 2;
					break;
				}
				IL_004b:
				num3 = num2;
				goto IL_004f;
				IL_004f:
				num = num3;
				break;
			}
		}
	}

	private void n2csaTWI2O(object P_0, MouseButtonEventArgs P_1)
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 3:
						return;
					case 0:
						if (!flag)
						{
							goto end_IL_0010;
						}
						goto case 2;
					case 2:
						LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num3 = 2;
						}
						break;
					case 1:
						flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
						{
							num3 = 8;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 10;
		}
	}

	private void kyQse2dZPI(object P_0, RoutedEventArgs P_1)
	{
		int num = 4;
		string templete_name = default;
		vPM_TempleteSetting vPM_TempleteSetting2 = default;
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
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						templete_name = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(NPna23TVa6fa4F07KVtc.DwUTAOlWLtI(cboTemplete, NPna23TVa6fa4F07KVtc.TWuTVeiLlkm), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						templete_name = "";
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						vPM_TempleteSetting2 = new vPM_TempleteSetting(templete_name);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vPM_TempleteSetting2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 5;
						continue;
					case 3:
						flag = cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(cboTemplete, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) > 0;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						if (flag)
						{
							break;
						}
						goto case 0;
					case 5:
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
			num = 12;
		}
	}

	private void mFhsMrb8cc(object P_0, TextChangedEventArgs P_1)
	{
		int num = 1;
		bool sYS_Load_File_Status = default;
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
						if (num2 != 11 && num2 == 992)
						{
							goto end_IL_0014;
						}
						goto case 4;
					case 4:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtProjectFolder, L4nsdtP2aK(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtProjectName, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM)), x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						break;
					case 1:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						return;
					case 3:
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
			if (!sYS_Load_File_Status)
			{
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
				{
					num = 11;
				}
				continue;
			}
			break;
		}
	}

	private void BglsvTOo2j(object P_0, RoutedEventArgs P_1)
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
					x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtProjectFolder, L4nsdtP2aK(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtProjectName, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM)), x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
					{
						num2 = 6;
					}
					continue;
				}
				break;
			}
		}
		while (num == 989);
	}

	private void PcVsgTuNV6(object P_0, RoutedEventArgs P_1)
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
				x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtProjectFolder, L4nsdtP2aK(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtProjectName, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM)), x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private string L4nsdtP2aK(string P_0)
	{
		int num = 11;
		bool? flag = default;
		string result = default;
		string text = default;
		bool valueOrDefault = default;
		bool valueOrDefault2 = default;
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
							goto case 3;
						}
						flag = UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkIsWithDate, UOHJyaTIiPNygleL0U16.OwETIrsE1xw);
						num3 = 2;
						continue;
					case 5:
						flag = UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkIsMakeSlug, UOHJyaTIiPNygleL0U16.OwETIrsE1xw);
						num3 = 7;
						continue;
					case 1:
					case 12:
						result = text;
						num3 = 10;
						continue;
					case 7:
						valueOrDefault = flag == true;
						num3 = 6;
						continue;
					case 4:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, P_0, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 12;
						continue;
					case 2:
						valueOrDefault2 = flag == true;
						num3 = 3;
						continue;
					case 9:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, mrn3cLMwoZs6EyQUDKB.bFhMrhet7X(P_0, false, true), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 1;
						}
						continue;
					case 11:
						break;
					case 3:
						if (valueOrDefault2)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 5;
					case 0:
					case 10:
						return result;
					case 6:
						if (valueOrDefault)
						{
							num3 = 9;
							continue;
						}
						goto case 4;
					case 8:
						text = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x3EC18B7D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), molKCS_Ext_Datetime.KCS_VersionDate(H9YqLqTxLHdI6Ki3hlV3.DwUTAOlWLtI(H9YqLqTxLHdI6Ki3hlV3.XlFTxXxGS9H)), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 14;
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
			text = "";
			num = 14;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
			{
				num = 19;
			}
		}
	}

	private void zOPs8IaZEq(object P_0, RoutedEventArgs P_1)
	{
		int num = 8;
		bool valueOrDefault = default;
		bool? flag3 = default;
		vPM_Project_SetProjectGroup vPM_Project_SetProjectGroup2 = default;
		string text = default;
		bool? flag2 = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					bool? flag4;
					switch (num3)
					{
					default:
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						return;
					case 4:
						if (valueOrDefault)
						{
							break;
						}
						goto case 2;
					case 1:
						if (!flag3.HasValue)
						{
							num3 = 10;
							continue;
						}
						flag4 = flag3 != true;
						goto IL_0252;
					case 0:
					case 3:
						vPM_Project_SetProjectGroup2 = new vPM_Project_SetProjectGroup(text);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 11;
						}
						continue;
					case 5:
						flag4 = flag2;
						goto IL_0252;
					case 11:
						flag3 = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vPM_Project_SetProjectGroup2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						text = FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblProjectGroup, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 12;
						}
						continue;
					case 7:
						flag = text == null;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num3 = 11;
						}
						continue;
					case 13:
						return;
					case 8:
						text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblProjectGroup, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io), soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 7;
						continue;
					case 6:
						valueOrDefault = flag3 == true;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
						{
							num3 = 14;
						}
						continue;
					case 10:
						flag2 = null;
						num3 = 5;
						continue;
					case 12:
						if (!flag)
						{
							num3 = 3;
							continue;
						}
						goto case 9;
					case 2:
						{
							RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblProjectGroup, vPM_Project_SetProjectGroup2.project_group, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
							num3 = 13;
							continue;
						}
						IL_0252:
						flag3 = flag4;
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
			num = 8;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
			{
				num = 20;
			}
		}
	}

	private void DLwsUKv5wF(object P_0, RoutedEventArgs P_1)
	{
		int num = 22;
		int num4 = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag = default;
		bool flag4 = default;
		bool flag5 = default;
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
						if (num2 != 37)
						{
							if (num2 == 1018)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						goto case 1;
					case 19:
						return;
					case 8:
					{
						ref string reference = ref project_folder;
						reference = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(reference, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA4169 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(num4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 2;
						break;
					}
					case 26:
						project_path = FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(lblProjectGroup, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io);
						num3 = 11;
						continue;
					case 30:
						if (!flag2)
						{
							num3 = 28;
							continue;
						}
						goto case 25;
					case 4:
					case 6:
						flag3 = FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(sjskgdToLoyr8K2SOfWb.DwUTAOlWLtI(new string[5]
						{
							project_path,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BDA8F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15),
							project_folder,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301E46A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0),
							HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(num4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)
						}, sjskgdToLoyr8K2SOfWb.c6ZToXQW6T8), FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 23;
						continue;
					case 23:
						if (!flag3)
						{
							num3 = 8;
							continue;
						}
						goto case 3;
					case 7:
						if (!flag)
						{
							num = 37;
							break;
						}
						goto case 14;
					case 9:
						num4 = 1;
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 4;
						}
						continue;
					case 25:
						flag4 = kcs_common_wpf.clsFunc.WPF_MsgBox_Confirm(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5FA797 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638)) == kcs_common_wpf.clsFunc.ENUM_Dialog_Result.Cancel;
						num3 = 17;
						continue;
					case 21:
						if (!flag5)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num3 = 13;
							}
							continue;
						}
						goto case 24;
					case 22:
						flag5 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtProjectFolder, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
						{
							num3 = 33;
						}
						continue;
					case 16:
						project_name = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtProjectName, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
						num3 = 29;
						continue;
					case 27:
						OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
					case 28:
						hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_LastProjectTemplete = templete_path;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 24;
						}
						continue;
					case 17:
						if (flag4)
						{
							num3 = 20;
							continue;
						}
						goto case 9;
					case 11:
						flag2 = FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(project_path, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7653E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), project_folder, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 30;
						}
						continue;
					case 0:
					case 13:
						templete_path = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(molFunc_PM.SYS_Path_PM_TempleteFolder, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211867D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), NPna23TVa6fa4F07KVtc.DwUTAOlWLtI(cboTemplete, NPna23TVa6fa4F07KVtc.TWuTVeiLlkm), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 16;
						}
						continue;
					case 12:
						hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_NewProject_NameWithDate = UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkIsWithDate, UOHJyaTIiPNygleL0U16.OwETIrsE1xw).Value;
						num = 18;
						break;
					case 18:
						hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.Save();
						num3 = 27;
						continue;
					case 14:
						project_name = "";
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						num4 = checked(num4 + 1);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 15;
						}
						continue;
					case 24:
						kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31331ED5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c));
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 19;
						}
						continue;
					case 5:
						hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_NewProject_NameIsSlug = UOHJyaTIiPNygleL0U16.DwUTAOlWLtI(chkIsMakeSlug, UOHJyaTIiPNygleL0U16.OwETIrsE1xw).Value;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 12;
						}
						continue;
					case 10:
						hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_LastProjectGroup = project_path;
						num = 5;
						break;
					case 15:
						return;
					case 20:
						return;
					case 29:
						flag = project_name == null;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						project_folder = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtProjectFolder, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 26;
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
		}
	}

	static vPM_Project_Add()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool ssujKuwU3hn8PSMvEIge()
	{
		return O51obewUkN5qhpwLg1G2 == null;
	}

	internal static vPM_Project_Add MhBYKCwUugQI6MVAQPUL()
	{
		return O51obewUkN5qhpwLg1G2;
	}
}
