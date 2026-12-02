using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrContent_CommandBar : UserControl, IComponentConnector
{
	public delegate void Do_Edit_ClickEventHandler();

	public delegate void Do_MoveUp_ClickEventHandler();

	public delegate void Do_Delete_ClickEventHandler();

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Do_Edit_ClickEventHandler Do_Edit_ClickEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Do_MoveUp_ClickEventHandler Do_MoveUp_ClickEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Do_Delete_ClickEventHandler Do_Delete_ClickEvent;

	internal static ctrContent_CommandBar NPih7Gwy1U9iGtsnddoq;

	public event Do_Edit_ClickEventHandler Do_Edit_Click
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Do_Edit_ClickEventHandler do_Edit_ClickEventHandler2 = default;
			Do_Edit_ClickEventHandler value2 = default;
			Do_Edit_ClickEventHandler do_Edit_ClickEventHandler = default;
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
								break;
							}
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 1;
						case 1:
							do_Edit_ClickEventHandler2 = Interlocked.CompareExchange(ref Do_Edit_ClickEvent, value2, do_Edit_ClickEventHandler);
							num3 = 4;
							continue;
						case 2:
							goto end_IL_0010;
						case 4:
							if ((object)do_Edit_ClickEventHandler2 == do_Edit_ClickEventHandler)
							{
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
								{
									num3 = 3;
								}
								continue;
							}
							break;
						case 3:
							return;
						case 0:
							value2 = (Do_Edit_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_Edit_ClickEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
							{
								num3 = 1;
							}
							continue;
						}
						do_Edit_ClickEventHandler = do_Edit_ClickEventHandler2;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num3 = 0;
						}
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				do_Edit_ClickEventHandler2 = Do_Edit_ClickEvent;
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Do_Edit_ClickEventHandler value2 = default;
			Do_Edit_ClickEventHandler do_Edit_ClickEventHandler2 = default;
			Do_Edit_ClickEventHandler do_Edit_ClickEventHandler = default;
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
								value2 = (Do_Edit_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_Edit_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto end_IL_0014;
						case 4:
							if ((object)do_Edit_ClickEventHandler == do_Edit_ClickEventHandler2)
							{
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
								{
									num3 = 0;
								}
								continue;
							}
							break;
						case 1:
							do_Edit_ClickEventHandler = Interlocked.CompareExchange(ref Do_Edit_ClickEvent, value2, do_Edit_ClickEventHandler2);
							num3 = 4;
							continue;
						case 3:
							do_Edit_ClickEventHandler = Do_Edit_ClickEvent;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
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
				while (num2 == 992);
				do_Edit_ClickEventHandler2 = do_Edit_ClickEventHandler;
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
				{
					num = 11;
				}
			}
		}
	}

	public event Do_MoveUp_ClickEventHandler Do_MoveUp_Click
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler = default;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler2 = default;
			Do_MoveUp_ClickEventHandler value2 = default;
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
							return;
						case 2:
							do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							value2 = (Do_MoveUp_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
							{
								num3 = 3;
							}
							continue;
						case 3:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								break;
							}
							goto case 1;
						case 4:
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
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
				num = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler = default;
			Do_MoveUp_ClickEventHandler value2 = default;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler2 = default;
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
								do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
								num3 = 4;
								continue;
							}
							goto end_IL_0014;
						case 1:
							do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							break;
						case 3:
							return;
						case 4:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 1;
						case 2:
							do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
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
				while (num2 == 992);
				value2 = (Do_MoveUp_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
				{
					num = 11;
				}
			}
		}
	}

	public event Do_Delete_ClickEventHandler Do_Delete_Click
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Do_Delete_ClickEventHandler do_Delete_ClickEventHandler = default;
			Do_Delete_ClickEventHandler value2 = default;
			Do_Delete_ClickEventHandler do_Delete_ClickEventHandler2 = default;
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
							do_Delete_ClickEventHandler = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler2);
							num3 = 3;
							break;
						case 1:
							do_Delete_ClickEventHandler2 = do_Delete_ClickEventHandler;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num3 = 0;
							}
							break;
						case 3:
							if ((object)do_Delete_ClickEventHandler == do_Delete_ClickEventHandler2)
							{
								goto end_IL_0010;
							}
							goto case 1;
						case 0:
							value2 = (Do_Delete_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_Delete_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
							{
								num3 = 4;
							}
							break;
						case 2:
							do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 7;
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
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Do_Delete_ClickEventHandler do_Delete_ClickEventHandler2 = default;
			Do_Delete_ClickEventHandler do_Delete_ClickEventHandler = default;
			Do_Delete_ClickEventHandler value2 = default;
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
							}
							else if ((object)do_Delete_ClickEventHandler2 == do_Delete_ClickEventHandler)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 2;
						case 2:
							do_Delete_ClickEventHandler = do_Delete_ClickEventHandler2;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							return;
						case 3:
							do_Delete_ClickEventHandler2 = Do_Delete_ClickEvent;
							num3 = 2;
							continue;
						case 1:
							value2 = (Do_Delete_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_Delete_ClickEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 4;
							continue;
						case 4:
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
				do_Delete_ClickEventHandler2 = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler);
				num = 11;
			}
		}
	}

	public ctrContent_CommandBar()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 4;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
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
			case 1:
				InitializeComponent();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
				{
					num = 6;
				}
				break;
			case 0:
				return;
			}
		}
	}

	private void hSsr2H0qWT(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		Do_Edit_ClickEventHandler do_Edit_ClickEventHandler = default;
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
						goto end_IL_0010;
					case 1:
						do_Edit_ClickEventHandler();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						return;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						if (do_Edit_ClickEventHandler != null)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
							{
								num3 = 1;
							}
							continue;
						}
						return;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			do_Edit_ClickEventHandler = Do_Edit_ClickEvent;
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
			{
				num = 9;
			}
		}
	}

	private void mOYrKdCZTK(object P_0, RoutedEventArgs P_1)
	{
		int num = 3;
		Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler = default;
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
						if (num2 == 10)
						{
							return;
						}
						goto end_IL_0014;
					case 0:
						return;
					case 1:
						break;
					case 3:
						do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
						num3 = 2;
						continue;
					case 2:
						if (do_MoveUp_ClickEventHandler == null)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 991)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			do_MoveUp_ClickEventHandler();
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
			{
				num = 2;
			}
		}
	}

	private void VdgrpAplCC(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		bool flag = default;
		Do_Delete_ClickEventHandler do_Delete_ClickEventHandler = default;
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
							goto end_IL_0014;
						}
						if (flag)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 6;
					case 3:
						if (do_Delete_ClickEventHandler == null)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
							{
								num3 = 13;
							}
							continue;
						}
						break;
					case 2:
						goto end_IL_0010;
					case 6:
						do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 8;
						}
						continue;
					case 0:
						break;
					case 1:
						return;
					case 4:
						return;
					case 5:
						return;
					}
					do_Delete_ClickEventHandler();
					num3 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
					{
						num3 = 4;
					}
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 994)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = clsFunc.WPF_MsgBox_Confirm(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F2E715 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f)) == clsFunc.ENUM_Dialog_Result.Cancel;
			num = 13;
		}
	}

	static ctrContent_CommandBar()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool hkPqcAwyZEk22O3qow7x()
	{
		return NPih7Gwy1U9iGtsnddoq == null;
	}

	internal static ctrContent_CommandBar jxgPWZwyx7VfwASuQWwh()
	{
		return NPih7Gwy1U9iGtsnddoq;
	}
}
