using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using lmDxh9uRjQGwMgUkd1S;
using xsvxeWC82UNhqt1CuKQ;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vSelect_User : Window, IComponentConnector
{
	public ArrayList result_selected_ids;

	public string result_name;

	public bool isWithName;

	private clsKCS_Database Data_User;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border _borMain;

	[CompilerGenerated]
	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock _lblForm_Title;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("gridName")]
	private Grid _gridName;

	[CompilerGenerated]
	[AccessedThroughProperty("txtName")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBox _txtName;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lblTextHint")]
	private TextBlock _lblTextHint;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtSearch")]
	[CompilerGenerated]
	private TextBox _txtSearch;

	[AccessedThroughProperty("lstSearchList")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ListView _lstSearchList;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lstSelectedList")]
	private ListView _lstSelectedList;

	private static vSelect_User nXfXaUwrz9Sv0gXMg9Te;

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
					_borMain = value;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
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
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
					{
						num2 = 3;
					}
				}
			}
		}
	}

	internal virtual Grid gridName
	{
		[CompilerGenerated]
		get
		{
			return _gridName;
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
					_gridName = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
					{
						num2 = 3;
					}
				}
			}
		}
	}

	internal virtual TextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 6;
			TextBox textBox = default;
			TextChangedEventHandler textChangedEventHandler = default;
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
							if (num2 != 16)
							{
								if (num2 == 997)
								{
									goto end_IL_0014;
								}
								goto case 6;
							}
							textBox = _txtName;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 6;
							}
							continue;
						case 1:
							return;
						case 9:
							return;
						case 4:
						case 7:
							_txtName = value;
							num = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num = 10;
							}
							break;
						case 6:
							textChangedEventHandler = m7t3U2cN0l;
							num3 = 5;
							continue;
						case 3:
							if (textBox == null)
							{
								num3 = 4;
								continue;
							}
							goto case 8;
						case 8:
							Tqb7n0TczvbHojxYlMjd.DwUTAOlWLtI(textBox, textChangedEventHandler, Tqb7n0TczvbHojxYlMjd.HT8TEAAn5dO);
							num3 = 7;
							continue;
						case 2:
							i184K2TpD6SnKXGSAdei.DwUTAOlWLtI(textBox, textChangedEventHandler, i184K2TpD6SnKXGSAdei.UlcTpRFC4sj);
							num3 = 9;
							continue;
						case 5:
							textBox = _txtName;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 8;
							}
							continue;
						case 0:
							if (textBox == null)
							{
								num = 1;
								break;
							}
							goto case 2;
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

	internal virtual TextBlock lblTextHint
	{
		[CompilerGenerated]
		get
		{
			return _lblTextHint;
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
						_lblTextHint = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual TextBox txtSearch
	{
		[CompilerGenerated]
		get
		{
			return _txtSearch;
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
						_txtSearch = value;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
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

	internal virtual ListView lstSearchList
	{
		[CompilerGenerated]
		get
		{
			return _lstSearchList;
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
					_lstSearchList = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
					{
						num2 = 1;
					}
				}
			}
		}
	}

	internal virtual ListView lstSelectedList
	{
		[CompilerGenerated]
		get
		{
			return _lstSelectedList;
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
						_lstSelectedList = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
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

	public vSelect_User(clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array user_array, ArrayList selected_id)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
		{
			num = 2;
		}
		int num2 = default;
		IEnumerator enumerator = default;
		int num4 = default;
		string image = default;
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		bool flag = default;
		mdUserList xvalue = default;
		int id = default;
		string name = default;
		int num7 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 16)
				{
					if (num2 == 996)
					{
						goto IL_004f;
					}
					goto case 8;
				}
				try
				{
					enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(user_array.object_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
					int num3 = 7;
					while (true)
					{
						int num5;
						switch (num3)
						{
						default:
							if (num4 != 16)
							{
								if (num4 == 996)
								{
									goto IL_0147;
								}
								goto case 1;
							}
							image = kCS_DATA_Tag_Object.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B7845A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30));
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
							{
								num3 = 14;
							}
							continue;
						case 8:
							if (!flag)
							{
								num3 = 6;
								continue;
							}
							goto case 3;
						case 3:
							kCS_DATA_Tag_Object = (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
							num3 = 5;
							continue;
						case 0:
							Data_User.Add_Row(xvalue);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 8;
							}
							continue;
						case 5:
							id = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(kCS_DATA_Tag_Object.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE493B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808)), Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 2;
							continue;
						case 2:
							name = kCS_DATA_Tag_Object.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9204D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911));
							num5 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
							{
								num5 = 9;
							}
							goto IL_0143;
						case 4:
							xvalue = new mdUserList(id, name, image);
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
						case 7:
							flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
							num5 = 8;
							goto IL_0143;
						case 6:
							break;
							IL_0147:
							num3 = num4;
							continue;
							IL_0143:
							num4 = num5;
							goto IL_0147;
						}
						break;
					}
				}
				finally
				{
					int num6;
					if (!(enumerator is IDisposable))
					{
						num6 = 2;
						goto IL_0335;
					}
					goto IL_0359;
					IL_0359:
					cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
					num6 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
					{
						num6 = 1;
					}
					goto IL_0335;
					IL_0335:
					while (true)
					{
						switch (num6)
						{
						default:
							if (num7 == 990)
							{
								goto IL_0331;
							}
							goto end_IL_0335;
						case 0:
							break;
						case 2:
							goto end_IL_0335;
						case 1:
							goto end_IL_0335;
						}
						goto IL_0359;
						IL_0331:
						num6 = num7;
						continue;
						end_IL_0335:
						break;
					}
				}
				goto case 4;
			case 7:
				Relist_Search_List("");
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
				{
					num = 5;
				}
				break;
			case 2:
				result_selected_ids = new ArrayList();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
				{
					num = 16;
				}
				break;
			case 0:
				Data_User = new clsKCS_Database(kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(mdUserList).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln));
				num = 3;
				break;
			case 6:
				return;
			case 4:
				AwvuNYT5uaMhgdiJpf47.DwUTAOlWLtI(result_selected_ids, selected_id, AwvuNYT5uaMhgdiJpf47.rN1T5CoQn14);
				num = 7;
				break;
			case 3:
				InitializeComponent();
				num = 16;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
				{
					num = 1;
				}
				break;
			case 5:
				Relist_Selected_List();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
				{
					num = 6;
				}
				break;
			case 1:
				Data_User.Clear();
				num = 8;
				break;
			case 8:
				{
					num2 = 16;
					goto IL_004f;
				}
				IL_004f:
				num = num2;
				break;
			}
		}
	}

	private void nSG3eDmZIs(object P_0, MouseButtonEventArgs P_1)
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 2:
						if (!flag)
						{
							break;
						}
						goto case 0;
					case 3:
						flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
						num3 = 2;
						continue;
					case 1:
						return;
					case 0:
						LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 2;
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
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
			{
				num = 2;
			}
		}
	}

	public bool Check_Input()
	{
		int num = 6;
		bool flag = default;
		bool result = default;
		bool flag2 = default;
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
							goto case 6;
						}
						clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21035E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
						flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtName, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) & isWithName;
						num3 = 5;
						continue;
					case 1:
					case 9:
					case 10:
					case 11:
						return result;
					case 4:
						result = true;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 15;
						}
						continue;
					case 5:
						if (flag)
						{
							break;
						}
						goto case 8;
					case 2:
						if (flag2)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
							{
								num3 = 18;
							}
							continue;
						}
						goto case 4;
					case 8:
						flag2 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(result_selected_ids, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 2;
						continue;
					case 7:
						clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165CEA8D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc));
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						result = false;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 11;
						}
						continue;
					case 0:
						result = false;
						num3 = 9;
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
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
			{
				num = 18;
			}
		}
	}

	private void Odt3MEL3Sc(object P_0, RoutedEventArgs P_1)
	{
		int num = 4;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						if (flag)
						{
							num3 = 3;
							continue;
						}
						break;
					case 1:
						OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						return;
					case 3:
						return;
					case 2:
						break;
					case 4:
						goto end_IL_0010;
					}
					result_name = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtName, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
					num3 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
					{
						num3 = 1;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = !Check_Input();
			num = 11;
		}
	}

	private void w2J3vnd1nB(object P_0, SelectionChangedEventArgs P_1)
	{
		int num = 1;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag3 = default;
		int id = default;
		bool flag2 = default;
		object obj = default;
		bool flag4 = default;
		bool flag = default;
		mdUserList mdUserList2 = default;
		int num8 = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
						}
						else
						{
							try
							{
								enumerator = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(J4FguRT2naoAG7lim432.DwUTAOlWLtI(lstSearchList, J4FguRT2naoAG7lim432.ecFT20w2gpu), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
								int num4 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
								{
									num4 = 4;
								}
								while (true)
								{
									int num6;
									switch (num4)
									{
									default:
										if (num5 != 22)
										{
											if (num5 == 1002)
											{
												goto IL_0132;
											}
											goto case 4;
										}
										if (!flag3)
										{
											num4 = 13;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
											{
												num4 = 22;
											}
											continue;
										}
										goto case 9;
									case 14:
										AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(result_selected_ids, id, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
										num4 = 4;
										continue;
									case 1:
										flag2 = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(result_selected_ids, id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
										num4 = 6;
										continue;
									case 6:
										if (flag2)
										{
											num6 = 14;
											goto IL_012e;
										}
										goto case 4;
									case 5:
										kqoPh3Tpxr0PuscMa0Qb.DwUTAOlWLtI(result_selected_ids, id, kqoPh3Tpxr0PuscMa0Qb.fl4Tp4EJxyN);
										num4 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
										{
											num4 = 8;
										}
										continue;
									case 9:
										obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
										num4 = 2;
										continue;
									case 11:
										if (flag4)
										{
											num4 = 5;
											continue;
										}
										goto case 4;
									case 8:
										flag4 = z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(result_selected_ids, id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
										num4 = 11;
										continue;
									case 0:
										flag = xJrQs5TclhNALBog7WU2.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(lstSearchList, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), xJrQs5TclhNALBog7WU2.op8TcWZOUNm);
										num4 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
										{
											num4 = 7;
										}
										continue;
									case 4:
									case 10:
									case 12:
										flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num6 = 22;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
										{
											num6 = 19;
										}
										goto IL_012e;
									case 2:
										mdUserList2 = (mdUserList)obj;
										num4 = 3;
										continue;
									case 3:
										id = mdUserList2.id;
										num4 = 20;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
										{
											num4 = 0;
										}
										continue;
									case 7:
										if (flag)
										{
											num4 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
											{
												num4 = 1;
											}
											continue;
										}
										goto case 8;
									case 13:
										break;
										IL_0132:
										num4 = num5;
										continue;
										IL_012e:
										num5 = num6;
										goto IL_0132;
									}
									break;
								}
							}
							finally
							{
								int num7;
								if (!(enumerator is IDisposable))
								{
									num7 = 2;
									goto IL_03c8;
								}
								goto IL_03ec;
								IL_03ec:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
								{
									num7 = 4;
								}
								goto IL_03c8;
								IL_03c8:
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 990)
										{
											goto IL_03c4;
										}
										goto end_IL_03c8;
									case 0:
										break;
									case 2:
										goto end_IL_03c8;
									case 1:
										goto end_IL_03c8;
									}
									goto IL_03ec;
									IL_03c4:
									num7 = num8;
									continue;
									end_IL_03c8:
									break;
								}
							}
						}
						goto case 5;
					case 1:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
						return;
					case 4:
						return;
					case 5:
						Relist_Selected_List();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						if (sYS_Load_File_Status)
						{
							return;
						}
						num3 = 6;
						continue;
					case 3:
					case 6:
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
			num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
			{
				num = 13;
			}
		}
	}

	private void HIS3gkwePs(object P_0, SelectionChangedEventArgs P_1)
	{
		int num = 4;
		IEnumerator enumerator2 = default;
		int num14 = default;
		int id = default;
		bool flag4 = default;
		bool flag3 = default;
		object obj2 = default;
		mdUserList mdUserList3 = default;
		int num17 = default;
		bool sYS_Load_File_Status = default;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag2 = default;
		object obj = default;
		int num8 = default;
		int num10 = default;
		bool flag = default;
		mdUserList mdUserList2 = default;
		int num12 = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						return;
					case 5:
						Relist_Selected_List();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						try
						{
							enumerator2 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(lstSelectedList, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num13 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num13 = 0;
							}
							while (true)
							{
								switch (num13)
								{
								default:
									if (num14 != 16)
									{
										if (num14 == 996)
										{
											goto IL_00cd;
										}
										goto case 4;
									}
									kqoPh3Tpxr0PuscMa0Qb.DwUTAOlWLtI(result_selected_ids, id, kqoPh3Tpxr0PuscMa0Qb.fl4Tp4EJxyN);
									num13 = 2;
									continue;
								case 1:
									if (flag4)
									{
										int num15 = 16;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
										{
											num15 = 14;
										}
										num14 = num15;
										goto IL_00cd;
									}
									goto case 0;
								case 4:
									if (!flag3)
									{
										num13 = 7;
										continue;
									}
									goto case 6;
								case 3:
									flag4 = z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(result_selected_ids, id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
									num13 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num13 = 12;
									}
									continue;
								case 0:
								case 2:
									flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num13 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
									{
										num13 = 6;
									}
									continue;
								case 6:
									obj2 = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num13 = 5;
									continue;
								case 5:
									mdUserList3 = (mdUserList)obj2;
									num13 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
									{
										num13 = 8;
									}
									continue;
								case 8:
									id = mdUserList3.id;
									num13 = 3;
									continue;
								case 7:
									break;
									IL_00cd:
									num13 = num14;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num16;
							if (!(enumerator2 is IDisposable))
							{
								num16 = 2;
								goto IL_0273;
							}
							goto IL_0297;
							IL_0297:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num16 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
							{
								num16 = 2;
							}
							goto IL_0273;
							IL_0273:
							while (true)
							{
								switch (num16)
								{
								default:
									if (num17 == 990)
									{
										goto IL_026f;
									}
									break;
								case 0:
									break;
								case 2:
									goto end_IL_0273;
								case 1:
									goto end_IL_0273;
								}
								goto IL_0297;
								IL_026f:
								num16 = num17;
								continue;
								end_IL_0273:
								break;
							}
						}
						goto case 5;
					case 3:
						if (sYS_Load_File_Status)
						{
							num3 = 8;
							continue;
						}
						goto case 2;
					case 8:
						return;
					case 0:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						try
						{
							enumerator = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(J4FguRT2naoAG7lim432.DwUTAOlWLtI(lstSearchList, J4FguRT2naoAG7lim432.ecFT20w2gpu), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num4 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num4 = 1;
							}
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num5 != 19)
									{
										if (num5 == 999)
										{
											goto IL_03a8;
										}
										goto case 9;
									}
									goto case 11;
								case 0:
									if (!flag2)
									{
										num6 = 3;
										goto IL_03a4;
									}
									goto case 9;
								case 7:
									try
									{
										eSGFDuTcPmBcjpkodffZ.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(lstSearchList, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), eSGFDuTcPmBcjpkodffZ.cabTcStfYWa);
										int num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
										{
											num7 = 4;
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
									catch (Exception ex)
									{
										Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
										Exception ex2 = ex;
										int num9 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
										{
											num9 = 2;
										}
										while (true)
										{
											switch (num9)
											{
											default:
												if (num10 == 989)
												{
													num9 = num10;
													continue;
												}
												break;
											case 0:
												OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
												num9 = 5;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
												{
													num9 = 1;
												}
												continue;
											case 1:
												break;
											}
											break;
										}
									}
									goto case 1;
								case 1:
								case 2:
								case 10:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
									{
										num4 = 13;
									}
									continue;
								case 4:
									yTBAY7T2fEobrlHCfde6.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(lstSearchList, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), yTBAY7T2fEobrlHCfde6.I6sT2skiKKv);
									num4 = 10;
									continue;
								case 5:
									if (!flag)
									{
										num6 = 19;
										goto IL_03a4;
									}
									goto case 4;
								case 6:
									flag = z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(result_selected_ids, mdUserList2.id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
									num4 = 5;
									continue;
								case 9:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num4 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
									{
										num4 = 8;
									}
									continue;
								case 11:
									num4 = 7;
									continue;
								case 8:
									mdUserList2 = (mdUserList)obj;
									num4 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
									{
										num4 = 2;
									}
									continue;
								case 3:
									break;
									IL_03a8:
									num4 = num5;
									continue;
									IL_03a4:
									num5 = num6;
									goto IL_03a8;
								}
								break;
							}
						}
						finally
						{
							int num11;
							if (!(enumerator is IDisposable))
							{
								num11 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
								{
									num11 = 1;
								}
								goto IL_06ae;
							}
							goto IL_06f6;
							IL_06ae:
							while (true)
							{
								switch (num11)
								{
								default:
									if (num12 == 990)
									{
										goto IL_06aa;
									}
									break;
								case 1:
									goto end_IL_06ae;
								case 0:
									break;
								case 2:
									goto end_IL_06ae;
								}
								goto IL_06f6;
								IL_06aa:
								num11 = num12;
								continue;
								end_IL_06ae:
								break;
							}
							goto end_IL_0671;
							IL_06f6:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num11 = 2;
							goto IL_06ae;
							end_IL_0671:;
						}
						break;
					case 4:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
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
			kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
			num = 15;
		}
	}

	private void oTd3dgDvl9(object P_0, TextChangedEventArgs P_1)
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
					Relist_Search_List(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtSearch, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM));
					num2 = 0;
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

	private void PP838PdaJt(object P_0, RoutedEventArgs P_1)
	{
	}

	public void Relist_Search_List(string search_string)
	{
		int num = 5;
		IEnumerator enumerator2 = default;
		int num10 = default;
		bool flag3 = default;
		object obj = default;
		mdUserList mdUserList2 = default;
		int id = default;
		bool flag2 = default;
		int num13 = default;
		ArrayList arrayList = default;
		string condition = default;
		IEnumerator enumerator = default;
		int num6 = default;
		mdUserList item = default;
		bool flag = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						try
						{
							enumerator2 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(J4FguRT2naoAG7lim432.DwUTAOlWLtI(lstSearchList, J4FguRT2naoAG7lim432.ecFT20w2gpu), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num9 = 7;
							while (true)
							{
								int num11;
								switch (num9)
								{
								default:
									if (num10 != 17)
									{
										if (num10 != 997)
										{
											break;
										}
										goto IL_011c;
									}
									if (!flag3)
									{
										num9 = 3;
										continue;
									}
									goto case 4;
								case 4:
									yTBAY7T2fEobrlHCfde6.DwUTAOlWLtI(A3JnXuTo7V7m94jh2TVu.DwUTAOlWLtI(lstSearchList, A3JnXuTo7V7m94jh2TVu.TeWToyYRQid), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), yTBAY7T2fEobrlHCfde6.I6sT2skiKKv);
									num9 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
									{
										num9 = 5;
									}
									continue;
								case 8:
									mdUserList2 = (mdUserList)obj;
									num9 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
									{
										num9 = 6;
									}
									continue;
								case 6:
									id = mdUserList2.id;
									num9 = 2;
									continue;
								case 0:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num11 = 8;
									goto IL_0118;
								case 2:
									flag3 = z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(result_selected_ids, id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
									num11 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
									{
										num11 = 11;
									}
									goto IL_0118;
								case 9:
									if (!flag2)
									{
										num9 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
										{
											num9 = 11;
										}
										continue;
									}
									goto case 0;
								case 3:
								case 5:
								case 7:
									break;
								case 1:
									goto end_IL_0120;
									IL_011c:
									num9 = num10;
									continue;
									IL_0118:
									num10 = num11;
									goto IL_011c;
								}
								flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num9 = 9;
								continue;
								end_IL_0120:
								break;
							}
						}
						finally
						{
							int num12;
							if (!(enumerator2 is IDisposable))
							{
								num12 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
								{
									num12 = 1;
								}
								goto IL_030e;
							}
							goto IL_0341;
							IL_030e:
							while (true)
							{
								switch (num12)
								{
								default:
									if (num13 == 990)
									{
										goto IL_030a;
									}
									goto end_IL_030e;
								case 0:
									goto end_IL_030e;
								case 2:
									break;
								case 1:
									goto end_IL_030e;
								}
								goto IL_0341;
								IL_030a:
								num12 = num13;
								continue;
								end_IL_030e:
								break;
							}
							goto end_IL_02d1;
							IL_0341:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num12 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
							{
								num12 = 7;
							}
							goto IL_030e;
							end_IL_02d1:;
						}
						goto case 8;
					case 1:
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 7;
						}
						continue;
					case 8:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
						num3 = 2;
						continue;
					case 4:
						arrayList = Data_User.Select_Row(condition, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AF2ED1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808));
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 15;
						}
						continue;
					case 0:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
						num3 = 3;
						continue;
					case 2:
						return;
					case 6:
						num = 15;
						break;
					case 3:
						MainViewModel.vmMain.User_SearchList.Clear();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 15;
						}
						continue;
					case 7:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 == 12)
									{
										break;
									}
									if (num6 != 992)
									{
										goto end_IL_040c;
									}
									goto IL_0408;
								case 4:
								{
									MainViewModel.vmMain.User_SearchList.Add(item);
									int num5 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
									{
										num5 = 12;
									}
									num6 = num5;
									goto IL_0408;
								}
								case 2:
									if (!flag)
									{
										num4 = 9;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
										{
											num4 = 1;
										}
										continue;
									}
									goto case 3;
								case 3:
									item = (mdUserList)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
									{
										num4 = 3;
									}
									continue;
								case 0:
									break;
								case 1:
									goto end_IL_040c;
									IL_0408:
									num4 = num6;
									continue;
								}
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num4 = 2;
								continue;
								end_IL_040c:
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
								{
									num7 = 5;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 989)
										{
											num7 = num8;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_054e;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
									{
										num7 = 0;
									}
									continue;
									end_IL_054e:
									break;
								}
							}
						}
						goto case 6;
					case 5:
						condition = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AF2F3D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), HMu1bwCdyMD7fucJO0b.DcmBApI1AD(search_string), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE1C34E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 4;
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

	public void Relist_Selected_List()
	{
		int num = 6;
		bool flag2 = default;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		bool flag = default;
		mdUserList mdUserList2 = default;
		int num8 = default;
		string condition = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						goto case 3;
					case 8:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						return;
					case 6:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
						num3 = 5;
						continue;
					case 2:
						flag2 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(result_selected_ids, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 9;
						}
						continue;
					case 9:
						if (!flag2)
						{
							goto end_IL_0010;
						}
						goto case 8;
					case 5:
						MainViewModel.vmMain.User_SelectedList.Clear();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 14;
						}
						continue;
					case 1:
						return;
					case 10:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 4;
							while (true)
							{
								IL_0152:
								int num5 = num4;
								while (true)
								{
									IL_0156:
									int num6 = num5;
									while (true)
									{
										switch (num6)
										{
										default:
											if (num5 != 13)
											{
												if (num5 == 993)
												{
													goto IL_0156;
												}
												goto case 1;
											}
											if (!flag)
											{
												num6 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
												{
													num6 = 11;
												}
												continue;
											}
											goto case 3;
										case 1:
										case 4:
											flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											num4 = 13;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
											{
												num4 = 9;
											}
											break;
										case 2:
										{
											int id = mdUserList2.id;
											num6 = 5;
											continue;
										}
										case 3:
											mdUserList2 = (mdUserList)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
											num6 = 2;
											continue;
										case 5:
											MainViewModel.vmMain.User_SelectedList.Add(mdUserList2);
											num6 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
											{
												num6 = 9;
											}
											continue;
										case 0:
											goto end_IL_015a;
										}
										goto IL_0152;
										continue;
										end_IL_015a:
										break;
									}
									break;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num7 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
								{
									num7 = 1;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 989)
										{
											num7 = num8;
											continue;
										}
										break;
									case 1:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
										{
											num7 = 3;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						break;
					case 3:
						condition = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47211D4E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), RCPiN8uDSEYRG9OBvss.CA7uquVr6Q(result_selected_ids), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 4;
						continue;
					case 4:
						arrayList = Data_User.Select_Row(condition);
						num3 = 10;
						continue;
					case 7:
						break;
					}
					kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
					num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
					{
						num3 = 1;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 17;
		}
	}

	private void m7t3U2cN0l(object P_0, TextChangedEventArgs P_1)
	{
	}

	static vSelect_User()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool mJoayIwkAGRY8keAxKZT()
	{
		return nXfXaUwrz9Sv0gXMg9Te == null;
	}

	internal static vSelect_User al83JBwkT1D2RDXIlTdI()
	{
		return nXfXaUwrz9Sv0gXMg9Te;
	}
}
