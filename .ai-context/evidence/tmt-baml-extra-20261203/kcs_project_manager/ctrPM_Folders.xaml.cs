using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common_wpf;

namespace kcs_project_manager;

[DesignerGenerated]
public partial class ctrPM_Folders : UserControl, IComponentConnector
{
	public delegate void Convert_ListEventHandler(List<string> xlist);

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<string, string> _0024I7_002D0;

		internal static _Closure_0024__ QhtvGrwL859Y2VJCB6mk;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
			{
				num = 6;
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
			int num = 1;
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
						case 1:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num3 = 8;
							}
							continue;
						case 0:
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 3;
							continue;
						case 2:
							break;
						case 3:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num3 = 0;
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
				_0024I = new _Closure_0024__();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
				{
					num = 6;
				}
			}
		}

		[SpecialName]
		internal string _Lambda_0024__7_002D0(string x)
		{
			int num = 1;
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
					case 1:
						result = yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(x, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_0089;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0089;
					IL_0089:
					return result;
				}
			}
		}

		internal static bool BHbxDQwLUk00ZiXjlGon()
		{
			return QhtvGrwL859Y2VJCB6mk == null;
		}

		internal static _Closure_0024__ YIk7jJwLLCbSwwQ5gTfg()
		{
			return QhtvGrwL859Y2VJCB6mk;
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Convert_ListEventHandler Convert_ListEvent;

	private List<string> folder_list;

	[AccessedThroughProperty("lstFolderList")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ListView _lstFolderList;

	internal static ctrPM_Folders j9V4QIw8f8njYFBSCUfE;

	internal virtual ListView lstFolderList
	{
		[CompilerGenerated]
		get
		{
			return _lstFolderList;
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
					_lstFolderList = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
					{
						num2 = 1;
					}
				}
			}
		}
	}

	public event Convert_ListEventHandler Convert_List
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Convert_ListEventHandler convert_ListEventHandler = default;
			Convert_ListEventHandler value2 = default;
			Convert_ListEventHandler convert_ListEventHandler2 = default;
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
							convert_ListEventHandler = Interlocked.CompareExchange(ref Convert_ListEvent, value2, convert_ListEventHandler2);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num3 = 4;
							}
							continue;
						case 2:
							convert_ListEventHandler = Convert_ListEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							return;
						case 1:
							convert_ListEventHandler2 = convert_ListEventHandler;
							num3 = 3;
							continue;
						case 3:
							break;
						case 4:
							if ((object)convert_ListEventHandler == convert_ListEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 1;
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
				value2 = (Convert_ListEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(convert_ListEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 1;
			Convert_ListEventHandler convert_ListEventHandler2 = default;
			Convert_ListEventHandler value2 = default;
			Convert_ListEventHandler convert_ListEventHandler = default;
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
						case 2:
							convert_ListEventHandler2 = Interlocked.CompareExchange(ref Convert_ListEvent, value2, convert_ListEventHandler);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 3;
							}
							break;
						case 1:
							convert_ListEventHandler2 = Convert_ListEvent;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 0;
							}
							break;
						case 3:
							if ((object)convert_ListEventHandler2 == convert_ListEventHandler)
							{
								goto end_IL_0010;
							}
							goto case 0;
						case 0:
							convert_ListEventHandler = convert_ListEventHandler2;
							num3 = 4;
							break;
						case 4:
							value2 = (Convert_ListEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(convert_ListEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
							{
								num3 = 6;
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
				num = 11;
			}
		}
	}

	public ctrPM_Folders(List<string> _folder_list)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
		{
			num = 1;
		}
		int num6 = default;
		List<string>.Enumerator enumerator = default;
		int num3 = default;
		bool flag = default;
		string current = default;
		int num5 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num6 == 991)
				{
					num = num6;
					continue;
				}
				break;
			case 0:
				InitializeComponent();
				num = 3;
				continue;
			case 2:
				return;
			case 1:
				try
				{
					enumerator = folder_list.GetEnumerator();
					int num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
					{
						num2 = 5;
					}
					while (true)
					{
						switch (num2)
						{
						case 3:
							return;
						default:
							if (num3 != 12)
							{
								if (num3 != 992)
								{
									return;
								}
								goto IL_00c8;
							}
							if (!flag)
							{
								num2 = 3;
								break;
							}
							goto case 0;
						case 0:
							current = enumerator.Current;
							num2 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num2 = 2;
							}
							break;
						case 1:
						case 4:
							flag = enumerator.MoveNext();
							num3 = 12;
							goto IL_00c8;
						case 2:
							{
								hPhvDYT2tCVVQGUvRZYL.DwUTAOlWLtI(J4FguRT2naoAG7lim432.DwUTAOlWLtI(lstFolderList, J4FguRT2naoAG7lim432.ecFT20w2gpu), yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(current, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o), hPhvDYT2tCVVQGUvRZYL.diLT2qVZWbw);
								num2 = 4;
								break;
							}
							IL_00c8:
							num2 = num3;
							break;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					int num4 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
					{
						num4 = 0;
					}
					while (true)
					{
						switch (num4)
						{
						default:
							if (num5 == 988)
							{
								num4 = num5;
								continue;
							}
							break;
						case 0:
							break;
						}
						break;
					}
				}
			case 3:
				break;
			}
			folder_list = _folder_list;
			num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
			{
				num = 1;
			}
		}
	}

	private void BXqs92ETSP(object P_0, RoutedEventArgs P_1)
	{
		int num = 8;
		List<string> list2 = default;
		KCS_SelectFromCheckList kCS_SelectFromCheckList = default;
		bool flag = default;
		Convert_ListEventHandler convert_ListEventHandler = default;
		KCS_SelectFromCheckList kCS_SelectFromCheckList2 = default;
		List<string> list = default;
		List<string>.Enumerator enumerator = default;
		int num7 = default;
		string text = default;
		bool flag2 = default;
		string current = default;
		int num9 = default;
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
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						num4 = ((list2.Count == 0) ? 1 : 0);
						goto IL_0414;
					case 7:
						kCS_SelectFromCheckList = new KCS_SelectFromCheckList();
						num3 = 4;
						continue;
					case 5:
						if (flag)
						{
							num3 = 10;
							continue;
						}
						goto case 15;
					case 0:
						list2 = kCS_SelectFromCheckList.Do_Select();
						num3 = 11;
						continue;
					case 3:
						convert_ListEventHandler = Convert_ListEvent;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 11;
						}
						continue;
					case 13:
						kCS_SelectFromCheckList2 = null;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						kCS_SelectFromCheckList2 = kCS_SelectFromCheckList;
						num = 9;
						break;
					case 2:
						convert_ListEventHandler(list);
						num3 = 12;
						continue;
					case 10:
						return;
					case 14:
						try
						{
							enumerator = list2.GetEnumerator();
							int num5 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
							{
								num5 = 3;
							}
							while (true)
							{
								switch (num5)
								{
								default:
									if (num7 != 13)
									{
										if (num7 != 993)
										{
											break;
										}
										goto IL_0176;
									}
									text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(folder_list[0], soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
									num5 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
									{
										num5 = 1;
									}
									continue;
								case 5:
									if (!flag2)
									{
										num5 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
										{
											num5 = 4;
										}
										continue;
									}
									goto case 3;
								case 0:
								case 2:
									flag2 = enumerator.MoveNext();
									num5 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
									{
										num5 = 5;
									}
									continue;
								case 1:
									break;
								case 3:
								{
									current = enumerator.Current;
									int num6 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
									{
										num6 = 13;
									}
									num7 = num6;
									goto IL_0176;
								}
								case 4:
									goto end_IL_017a;
									IL_0176:
									num5 = num7;
									continue;
								}
								list.Add(FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8A001 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), current, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC));
								num5 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
								{
									num5 = 4;
								}
								continue;
								end_IL_017a:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num8 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
							{
								num8 = 1;
							}
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 988)
									{
										num8 = num9;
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
					case 11:
						if (list2 != null)
						{
							num = 22;
							break;
						}
						num4 = 1;
						goto IL_0414;
					case 15:
						list = new List<string>();
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
						{
							num3 = 21;
						}
						continue;
					case 9:
						kCS_SelectFromCheckList2.source_list = list;
						num3 = 13;
						continue;
					case 6:
						return;
					case 12:
						return;
					case 1:
						if (convert_ListEventHandler == null)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 2;
					case 8:
						{
							list = folder_list.Select((_Closure_0024__._0024I7_002D0 == null) ? (_Closure_0024__._0024I7_002D0 = [SpecialName] (string x) =>
							{
								int num10 = 1;
								string result = default;
								while (true)
								{
									int num11 = num10;
									while (true)
									{
										switch (num11)
										{
										default:
											goto IL_0025;
										case 1:
											result = yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(x, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o);
											num11 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
											{
												num11 = 0;
											}
											continue;
										case 0:
										case 2:
											break;
										}
										goto IL_0089;
										IL_0025:
										if (num10 == 990)
										{
											break;
										}
										goto IL_0089;
										IL_0089:
										return result;
									}
								}
							}) : _Closure_0024__._0024I7_002D0).ToList();
							num = 7;
							break;
						}
						IL_0414:
						flag = (byte)num4 != 0;
						num3 = 5;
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

	static ctrPM_Folders()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool pTMLl0w8smq4xNRvi9ox()
	{
		return j9V4QIw8f8njYFBSCUfE == null;
	}

	internal static ctrPM_Folders cXoqQxw8aMFoPSGxKnN5()
	{
		return j9V4QIw8f8njYFBSCUfE;
	}
}
