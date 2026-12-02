using System;
using System.CodeDom.Compiler;
using System.Collections;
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

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vSelect_CheckList_wSearch : Window, IComponentConnector
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__10_002D0
	{
		public string _0024VB_0024Local_search_string;

		public vSelect_CheckList_wSearch _0024VB_0024Me;

		private static _Closure_0024__10_002D0 MrwoDAwBG0VjElVcvxMW;

		public _Closure_0024__10_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(string x)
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
						result = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(LuAUjPTujyPCIkHd3CuM.DwUTAOlWLtI(x, LuAUjPTujyPCIkHd3CuM.B2CTu5lWchi), LuAUjPTujyPCIkHd3CuM.DwUTAOlWLtI(_0024VB_0024Local_search_string, LuAUjPTujyPCIkHd3CuM.B2CTu5lWchi), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba) | (_0024VB_0024Me.selected_items != null && _0024VB_0024Me.selected_items.Contains(x));
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num2 = 0;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static _Closure_0024__10_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool S7Dg2DwBJ3COrsFBm0pI()
		{
			return MrwoDAwBG0VjElVcvxMW == null;
		}

		internal static _Closure_0024__10_002D0 c8wg7swBFQZM7XTPRe7f()
		{
			return MrwoDAwBG0VjElVcvxMW;
		}
	}

	public List<string> result;

	private List<string> source_list;

	private List<string> selected_items;

	private int min_numberOfSelect;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border _borMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	private TextBlock _lblForm_Title;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblContent")]
	private TextBlock _lblContent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("objSearchBox")]
	private ctrSearchBox _objSearchBox;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpMain")]
	private GroupBox _grpMain;

	[AccessedThroughProperty("ListCheckbox")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ListView _ListCheckbox;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("stpCommand")]
	private StackPanel _stpCommand;

	[CompilerGenerated]
	[AccessedThroughProperty("butSelect_All")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Button _butSelect_All;

	[AccessedThroughProperty("butSelect_Clear")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _butSelect_Clear;

	[AccessedThroughProperty("stpInputOption")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private StackPanel _stpInputOption;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblInputOption")]
	private TextBlock _lblInputOption;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtInputOption")]
	private TextBox _txtInputOption;

	internal static vSelect_CheckList_wSearch Tdbw2awrOO3dBCknHsel;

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
					case 1:
						_borMain = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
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
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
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

	internal virtual TextBlock lblContent
	{
		[CompilerGenerated]
		get
		{
			return _lblContent;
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
					_lblContent = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
					{
						num2 = 5;
					}
				}
			}
		}
	}

	internal virtual ctrSearchBox objSearchBox
	{
		[CompilerGenerated]
		get
		{
			return _objSearchBox;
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
						_objSearchBox = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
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

	internal virtual GroupBox grpMain
	{
		[CompilerGenerated]
		get
		{
			return _grpMain;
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
					_grpMain = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual ListView ListCheckbox
	{
		[CompilerGenerated]
		get
		{
			return _ListCheckbox;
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
						_ListCheckbox = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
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

	internal virtual StackPanel stpCommand
	{
		[CompilerGenerated]
		get
		{
			return _stpCommand;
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
					_stpCommand = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual Button butSelect_All
	{
		[CompilerGenerated]
		get
		{
			return _butSelect_All;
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
					_butSelect_All = value;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual Button butSelect_Clear
	{
		[CompilerGenerated]
		get
		{
			return _butSelect_Clear;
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
					_butSelect_Clear = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual StackPanel stpInputOption
	{
		[CompilerGenerated]
		get
		{
			return _stpInputOption;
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
					_stpInputOption = value;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblInputOption
	{
		[CompilerGenerated]
		get
		{
			return _lblInputOption;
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
					_lblInputOption = value;
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBox txtInputOption
	{
		[CompilerGenerated]
		get
		{
			return _txtInputOption;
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
						_txtInputOption = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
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

	public vSelect_CheckList_wSearch(List<string> _source_list, int _min_numberOfSelect = 1, List<string> _selected_items = null)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		int num2 = default;
		while (true)
		{
			int num3;
			switch (num)
			{
			default:
				if (num2 != 17)
				{
					if (num2 == 997)
					{
						goto IL_003a;
					}
					goto case 1;
				}
				kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
				{
					num = 5;
				}
				break;
			case 2:
				return;
			case 9:
				InitializeComponent();
				num = 8;
				break;
			case 3:
				Relist(_source_list);
				num = 4;
				break;
			case 5:
				source_list = new List<string>();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
				{
					num = 14;
				}
				break;
			case 8:
				source_list = _source_list;
				num = 7;
				break;
			case 1:
				selected_items = _selected_items;
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
				{
					num = 3;
				}
				break;
			case 0:
				selected_items = new List<string>();
				num3 = 17;
				goto IL_0036;
			case 6:
				result = new List<string>();
				num3 = 5;
				goto IL_0036;
			case 4:
				kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
				num3 = 2;
				goto IL_0036;
			case 7:
				{
					min_numberOfSelect = _min_numberOfSelect;
					num = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
					{
						num = 1;
					}
					break;
				}
				IL_003a:
				num = num2;
				break;
				IL_0036:
				num2 = num3;
				goto IL_003a;
			}
		}
	}

	public void Relist(List<string> xlist)
	{
		int num = 6;
		bool flag2 = default;
		List<string>.Enumerator enumerator2 = default;
		int num10 = default;
		string current2 = default;
		bool flag4 = default;
		int num12 = default;
		List<string>.Enumerator enumerator = default;
		int num6 = default;
		bool flag3 = default;
		string current = default;
		int num8 = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						if (flag2)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 13;
					case 11:
						if (selected_items == null)
						{
							num = 9;
							break;
						}
						goto case 0;
					case 12:
						num3 = 7;
						continue;
					case 13:
						gddgIMTcQADaNZegsMaP.DwUTAOlWLtI(ListCheckbox, selected_items[0], gddgIMTcQADaNZegsMaP.mmpTcGWoc9q);
						num = 3;
						break;
					case 7:
						try
						{
							enumerator2 = xlist.GetEnumerator();
							int num9 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
							{
								num9 = 1;
							}
							while (true)
							{
								switch (num9)
								{
								default:
									switch (num10)
									{
									case 992:
										break;
									default:
										goto end_IL_0166;
									case 12:
										MainViewModel.vmMain.List_Of_String.Add(current2);
										num9 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
										{
											num9 = 12;
										}
										continue;
									}
									goto IL_0162;
								case 3:
									if (!flag4)
									{
										num9 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
										{
											num9 = 2;
										}
										continue;
									}
									goto case 4;
								case 0:
								case 1:
									flag4 = enumerator2.MoveNext();
									num9 = 3;
									continue;
								case 4:
									current2 = enumerator2.Current;
									num10 = 12;
									goto IL_0162;
								case 2:
									break;
									IL_0162:
									num9 = num10;
									continue;
									end_IL_0166:
									break;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							int num11 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num11 = 0;
							}
							while (true)
							{
								switch (num11)
								{
								default:
									if (num12 == 988)
									{
										num11 = num12;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 11;
					case 8:
						try
						{
							enumerator = selected_items.GetEnumerator();
							int num5 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
							{
								num5 = 3;
							}
							while (true)
							{
								switch (num5)
								{
								case 2:
									goto end_IL_02ec;
								default:
									if (num6 != 12)
									{
										if (num6 != 992)
										{
											break;
										}
										goto IL_02e8;
									}
									goto case 0;
								case 4:
									if (!flag3)
									{
										num5 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
										{
											num5 = 5;
										}
										continue;
									}
									break;
								case 0:
									flag3 = enumerator.MoveNext();
									num5 = 4;
									continue;
								case 3:
									break;
								case 1:
									{
										yTBAY7T2fEobrlHCfde6.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(ListCheckbox, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), current, yTBAY7T2fEobrlHCfde6.I6sT2skiKKv);
										num6 = 12;
										goto IL_02e8;
									}
									IL_02e8:
									num5 = num6;
									continue;
								}
								current = enumerator.Current;
								num5 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
								{
									num5 = 11;
								}
								continue;
								end_IL_02ec:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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
						goto case 1;
					case 14:
						flag2 = Y4FB1YTc6MCe8T6g3aqE.DwUTAOlWLtI(ListCheckbox, Y4FB1YTc6MCe8T6g3aqE.V87TcOjbaBq) == SelectionMode.Multiple;
						num = 21;
						break;
					case 5:
						MainViewModel.vmMain.List_Of_String.Clear();
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 4;
						}
						continue;
					case 6:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
						num = 5;
						break;
					case 4:
						return;
					case 0:
						num4 = ((selected_items.Count > 0) ? 1 : 0);
						goto IL_04ea;
					case 1:
					case 3:
					case 10:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
						num3 = 4;
						continue;
					case 2:
						if (!flag)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 14;
					case 9:
						{
							num4 = 0;
							goto IL_04ea;
						}
						IL_04ea:
						flag = (byte)num4 != 0;
						num3 = 2;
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

	private void Do33Eqk6mc(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 2;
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
							goto case 2;
						}
						return;
					case 3:
						LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						return;
					case 1:
						if (!flag)
						{
							break;
						}
						goto case 3;
					case 2:
						flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
						num3 = 1;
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
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
			{
				num = 7;
			}
		}
	}

	private void lYS3DeKyvY(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		object obj = default;
		int num7 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					try
					{
						enumerator = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(J4FguRT2naoAG7lim432.DwUTAOlWLtI(ListCheckbox, J4FguRT2naoAG7lim432.ecFT20w2gpu), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
						int num3 = 3;
						while (true)
						{
							int num4;
							switch (num3)
							{
							default:
								if (num5 != 12)
								{
									if (num5 == 992)
									{
										goto IL_008d;
									}
									goto case 3;
								}
								if (!flag)
								{
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
									{
										num3 = 3;
									}
									break;
								}
								goto case 1;
							case 1:
								obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								num3 = 2;
								break;
							case 3:
							case 4:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num4 = 12;
								goto IL_0089;
							case 2:
								yTBAY7T2fEobrlHCfde6.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(ListCheckbox, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), yTBAY7T2fEobrlHCfde6.I6sT2skiKKv);
								num4 = 4;
								goto IL_0089;
							case 0:
								return;
								IL_0089:
								num5 = num4;
								goto IL_008d;
								IL_008d:
								num3 = num5;
								break;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num6 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
							{
								num6 = 1;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 989)
									{
										num6 = num7;
										continue;
									}
									break;
								case 0:
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
									{
										num6 = 1;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
					}
				case 2:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void sYx3Rda55e(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		int num4 = default;
		int num6 = default;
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
				case 0:
					return;
				case 1:
					try
					{
						K2DyiJT2LYv8muFmodVx.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(ListCheckbox, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), K2DyiJT2LYv8muFmodVx.cUET2XVevvf);
						int num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num3 = 2;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								return;
							}
							if (num4 != 988)
							{
								return;
							}
							num3 = num4;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num5 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
						{
							num5 = 0;
						}
						while (true)
						{
							switch (num5)
							{
							case 1:
								return;
							default:
								if (num6 == 989)
								{
									num5 = num6;
									continue;
								}
								break;
							case 0:
								break;
							}
							OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
							num5 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
							{
								num5 = 1;
							}
						}
					}
				case 2:
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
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

	private void ec03Y6vWjl(object P_0, RoutedEventArgs P_1)
	{
		int num = 15;
		bool flag4 = default;
		bool flag = default;
		bool flag2 = default;
		IEnumerator enumerator = default;
		int num5 = default;
		object obj = default;
		bool flag3 = default;
		int num7 = default;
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
						case 1003:
							goto end_IL_0014;
						case 22:
							return;
						}
						goto end_IL_0010;
					case 6:
						flag4 = min_numberOfSelect == 0;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 11;
						}
						continue;
					case 13:
						flag = (result.Count < min_numberOfSelect) & (V2qbxtT2cdSSGT7To8yl.DwUTAOlWLtI(J4FguRT2naoAG7lim432.DwUTAOlWLtI(ListCheckbox, J4FguRT2naoAG7lim432.ecFT20w2gpu), V2qbxtT2cdSSGT7To8yl.BaoT2EjTAKC) > 0);
						num3 = 10;
						continue;
					case 1:
						if (!flag2)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num3 = 8;
							}
							continue;
						}
						return;
					case 5:
						clsFunc.WPF_MsgBox_Thongbao(PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BB5695 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), min_numberOfSelect, PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX));
						num3 = 9;
						continue;
					case 7:
						return;
					case 9:
						return;
					case 14:
						num3 = 12;
						continue;
					case 8:
						flag2 = clsFunc.WPF_MsgBox_Confirm(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x313650E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b)) == clsFunc.ENUM_Dialog_Result.Cancel;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 11;
						}
						continue;
					case 0:
					case 3:
					case 4:
					case 11:
						goto end_IL_0010;
					case 2:
						if (flag4)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 5;
					case 15:
						result.Clear();
						num3 = 14;
						continue;
					case 12:
						try
						{
							enumerator = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(ListCheckbox, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num4 = 2;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_028f;
										}
										goto case 4;
									}
									result.Add(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
									num4 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
									{
										num4 = 0;
									}
									continue;
								case 1:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num5 = 12;
									goto IL_028f;
								case 4:
									if (!flag3)
									{
										num4 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
										{
											num4 = 3;
										}
										continue;
									}
									goto case 1;
								case 0:
								case 2:
									flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 4;
									continue;
								case 3:
									break;
									IL_028f:
									num4 = num5;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
								{
									num6 = 1;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_03cb;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
									{
										num6 = 6;
									}
									continue;
									end_IL_03cb:
									break;
								}
							}
						}
						goto case 13;
					case 10:
						{
							if (!flag)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
								{
									num3 = 13;
								}
								continue;
							}
							goto case 6;
						}
						end_IL_0014:
						break;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
			num = 22;
		}
	}

	private void objSearchBox_TextChanged(string search_string)
	{
		int num = 3;
		_Closure_0024__10_002D0 obj = default;
		List<string> xlist = default;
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
						if (num2 == 11)
						{
							obj._0024VB_0024Local_search_string = search_string;
							num3 = 4;
							continue;
						}
						goto end_IL_0014;
					case 4:
						xlist = source_list.Where(obj._Lambda_0024__0).ToList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
						Relist(xlist);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 11;
						}
						continue;
					case 3:
						obj = new _Closure_0024__10_002D0();
						num3 = 2;
						continue;
					case 1:
						return;
					case 2:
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
			while (num2 == 992);
			obj._0024VB_0024Me = this;
			num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
			{
				num = 11;
			}
		}
	}

	private void objSearchBox_TextClear()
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
				Relist(source_list);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
				{
					num2 = 4;
				}
			}
		}
	}

	private void B7g3mKwPGD(object P_0, SelectionChangedEventArgs P_1)
	{
		int num = 2;
		IEnumerator enumerator = default;
		int num5 = default;
		object obj = default;
		bool flag = default;
		int num7 = default;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 4:
						selected_items = new List<string>();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						try
						{
							enumerator = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(ListCheckbox, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num4 = 3;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_00ad;
										}
										goto case 3;
									}
									return;
								case 1:
									selected_items.Add(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
									num4 = 4;
									break;
								case 0:
									if (!flag)
									{
										num5 = 12;
										goto IL_00ad;
									}
									goto case 2;
								case 2:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
									{
										num4 = 1;
									}
									break;
								case 3:
								case 4:
									{
										flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
										{
											num4 = 12;
										}
										break;
									}
									IL_00ad:
									num4 = num5;
									break;
								}
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
								{
									num6 = 4;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 1:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
										{
											num6 = 4;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
					case 2:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						return;
					case 1:
						if (sYS_Load_File_Status)
						{
							break;
						}
						goto case 4;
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
			num = 11;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		int num = 2;
		Delegate obj = default;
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
					return obj;
				case 2:
					obj = fJ9GtCTpgTZSOACO7gRQ.DwUTAOlWLtI(delegateType, this, handler, fJ9GtCTpgTZSOACO7gRQ.VUSTpduJDYU);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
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

	static vSelect_CheckList_wSearch()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool TCeg6ewrQ5gWYuK3BXCt()
	{
		return Tdbw2awrOO3dBCknHsel == null;
	}

	internal static vSelect_CheckList_wSearch w9qeHLwrGymsyj7W6bS4()
	{
		return Tdbw2awrOO3dBCknHsel;
	}
}
