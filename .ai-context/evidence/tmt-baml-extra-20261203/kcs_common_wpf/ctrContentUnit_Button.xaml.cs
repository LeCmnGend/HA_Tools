using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrContentUnit_Button : UserControl, IComponentConnector
{
	public delegate void Do_MoveUp_ClickEventHandler(clsFunc_Editor.cSTR_ContentUnit_Info xobject);

	public delegate void Do_Delete_ClickEventHandler(clsFunc_Editor.cSTR_ContentUnit_Info xobject);

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Do_MoveUp_ClickEventHandler Do_MoveUp_ClickEvent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Do_Delete_ClickEventHandler Do_Delete_ClickEvent;

	private clsFunc_Editor.cSTR_ContentUnit_Info xobject;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("borMain")]
	private Border _borMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("objCommandBar")]
	[CompilerGenerated]
	private ctrContent_CommandBar _objCommandBar;

	[AccessedThroughProperty("butMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _butMain;

	internal static ctrContentUnit_Button n6rbgtw7JU3fVp1xCT7P;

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
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual ctrContent_CommandBar objCommandBar
	{
		[CompilerGenerated]
		get
		{
			return _objCommandBar;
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
					_objCommandBar = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual Button butMain
	{
		[CompilerGenerated]
		get
		{
			return _butMain;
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
					_butMain = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public event Do_MoveUp_ClickEventHandler Do_MoveUp_Click
	{
		[CompilerGenerated]
		add
		{
			int num = 1;
			Do_MoveUp_ClickEventHandler value2 = default;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler2 = default;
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
							if (num2 != 11)
							{
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							value2 = (Do_MoveUp_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
							{
								num3 = 9;
							}
							continue;
						case 3:
							return;
						case 4:
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
							{
								num3 = 11;
							}
							continue;
						case 0:
							break;
						case 2:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
								{
									num3 = 6;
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
					continue;
					end_IL_0010:
					break;
				}
				do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
				num = 11;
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
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
							num3 = 3;
							continue;
						case 2:
							do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
							num3 = 1;
							continue;
						case 1:
							do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								num3 = 4;
								continue;
							}
							goto case 1;
						case 4:
							return;
						case 0:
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
				value2 = (Do_MoveUp_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
				{
					num = 5;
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
								goto case 0;
							}
							return;
						case 1:
							do_Delete_ClickEventHandler2 = do_Delete_ClickEventHandler;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							value2 = (Do_Delete_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_Delete_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num3 = 4;
							}
							continue;
						case 2:
							do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
							num = 1;
							break;
						case 4:
							do_Delete_ClickEventHandler = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler2);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							if ((object)do_Delete_ClickEventHandler == do_Delete_ClickEventHandler2)
							{
								num = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
								{
									num = 3;
								}
								break;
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
			}
		}
		[CompilerGenerated]
		remove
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
							if (num2 == 11)
							{
								goto IL_007f;
							}
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 3;
						case 4:
							return;
						case 1:
							do_Delete_ClickEventHandler = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler2);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							break;
						case 3:
							value2 = (Do_Delete_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_Delete_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							{
								if ((object)do_Delete_ClickEventHandler == do_Delete_ClickEventHandler2)
								{
									num3 = 4;
									continue;
								}
								goto IL_007f;
							}
							IL_007f:
							do_Delete_ClickEventHandler2 = do_Delete_ClickEventHandler;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
							{
								num3 = 7;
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
				do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
				{
					num = 11;
				}
			}
		}
	}

	public ctrContentUnit_Button(clsFunc_Editor.cSTR_ContentUnit_Info _xobject)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 2;
		int num3 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num3 != 11)
				{
					if (num3 == 991)
					{
						goto IL_003a;
					}
					goto case 1;
				}
				xobject = _xobject;
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
				{
					num = 1;
				}
				break;
			case 2:
				InitializeComponent();
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
				{
					num = 6;
				}
				break;
			case 1:
			{
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				int num2 = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
				{
					num2 = 11;
				}
				num3 = num2;
				goto IL_003a;
			}
			case 3:
				return;
			case 0:
				{
					Show_Content();
					num = 3;
					break;
				}
				IL_003a:
				num = num3;
				break;
			}
		}
	}

	private void QmkrN7ILfk(object P_0, MouseEventArgs P_1)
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
				case 2:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(1.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
					{
						num2 = 1;
					}
					break;
				case 0:
					return;
				case 1:
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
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

	private void HAGr10APYp(object P_0, MouseEventArgs P_1)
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
					{
						num2 = 2;
					}
					break;
				case 2:
					return;
				case 1:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(0.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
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

	public void Show_Content()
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
				tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(butMain, xobject.content, tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void objCommandBar_Do_Edit_Click()
	{
		int num = 10;
		bool valueOrDefault = default;
		bool? flag = default;
		vLink_Editor vLink_Editor2 = default;
		bool? flag2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					bool? flag3;
					switch (num3)
					{
					default:
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						if (valueOrDefault)
						{
							return;
						}
						num3 = 6;
						continue;
					case 0:
						return;
					case 7:
						return;
					case 3:
						goto end_IL_0010;
					case 1:
						flag3 = flag;
						break;
					case 2:
						xobject.link = vLink_Editor2.result_link;
						num3 = 7;
						continue;
					case 9:
						flag2 = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vLink_Editor2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 4;
						continue;
					case 4:
						if (!flag2.HasValue)
						{
							num3 = 5;
							continue;
						}
						flag3 = flag2 != true;
						break;
					case 6:
					case 8:
						xobject.content = vLink_Editor2.result_content;
						num3 = 2;
						continue;
					case 10:
						vLink_Editor2 = new vLink_Editor();
						num3 = 9;
						continue;
					case 5:
						flag = null;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num3 = 7;
						}
						continue;
					}
					flag2 = flag3;
					num3 = 3;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			valueOrDefault = flag2 == true;
			num = 17;
		}
	}

	private void objCommandBar_Do_MoveUp_Click()
	{
		int num = 1;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 3:
						return;
					case 1:
						do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						if (do_MoveUp_ClickEventHandler == null)
						{
							break;
						}
						goto case 2;
					case 2:
						do_MoveUp_ClickEventHandler(xobject);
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
			num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
			{
				num = 10;
			}
		}
	}

	private void objCommandBar_Do_Delete_Click()
	{
		int num = 2;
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
						if (num2 == 10)
						{
							return;
						}
						goto end_IL_0014;
					case 3:
						return;
					case 2:
						do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
						if (do_Delete_ClickEventHandler == null)
						{
							num = 3;
							break;
						}
						goto case 0;
					case 0:
						do_Delete_ClickEventHandler(xobject);
						num = 10;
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
		}
	}

	private void GC1rZKlvk0(object P_0, RoutedEventArgs P_1)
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
					goto IL_0025;
				case 2:
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					break;
				case 0:
					return;
				}
				goto IL_0059;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0059;
				IL_0059:
				try
				{
					D9VP4aTooJB5IGCwnpfE.DwUTAOlWLtI(xobject.link, D9VP4aTooJB5IGCwnpfE.tNgToIIi62J);
					int num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
					{
						num3 = 5;
					}
					while (true)
					{
						switch (num3)
						{
						case 0:
							return;
						}
						if (num4 == 988)
						{
							num3 = num4;
							continue;
						}
						return;
					}
				}
				catch (Exception ex)
				{
					Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
					Exception ex2 = ex;
					int num5 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
					{
						num5 = 7;
					}
					while (true)
					{
						switch (num5)
						{
						default:
							if (num6 == 989)
							{
								num5 = num6;
								break;
							}
							return;
						case 1:
							OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
							num5 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num5 = 0;
							}
							break;
						case 0:
							return;
						}
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		int num = 1;
		Delegate result = default;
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
					goto case 1;
				case 1:
					result = fJ9GtCTpgTZSOACO7gRQ.DwUTAOlWLtI(delegateType, this, handler, fJ9GtCTpgTZSOACO7gRQ.VUSTpduJDYU);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
					{
						num2 = 3;
					}
					continue;
				case 0:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	static ctrContentUnit_Button()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool Ysi5Auw7Fou7ElUXZk2M()
	{
		return n6rbgtw7JU3fVp1xCT7P == null;
	}

	internal static ctrContentUnit_Button vjBJDGw7lJ0s5x5ScIp7()
	{
		return n6rbgtw7JU3fVp1xCT7P;
	}
}
