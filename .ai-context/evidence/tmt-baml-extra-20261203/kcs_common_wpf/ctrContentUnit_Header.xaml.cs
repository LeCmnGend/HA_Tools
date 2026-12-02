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
public partial class ctrContentUnit_Header : UserControl, IComponentConnector
{
	public delegate void Do_MoveUp_ClickEventHandler(clsFunc_Editor.cSTR_ContentUnit_Info xobject);

	public delegate void Do_Delete_ClickEventHandler(clsFunc_Editor.cSTR_ContentUnit_Info xobject);

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Do_MoveUp_ClickEventHandler Do_MoveUp_ClickEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Do_Delete_ClickEventHandler Do_Delete_ClickEvent;

	private clsFunc_Editor.cSTR_ContentUnit_Info xobject;

	[AccessedThroughProperty("borMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Border _borMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("objCommandBar")]
	[CompilerGenerated]
	private ctrContent_CommandBar _objCommandBar;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblShowText")]
	[CompilerGenerated]
	private TextBlock _lblShowText;

	private static ctrContentUnit_Header FXt3cGw7WZOP712sBhHc;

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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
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
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
					{
						num2 = 2;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblShowText
	{
		[CompilerGenerated]
		get
		{
			return _lblShowText;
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
						_lblShowText = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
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

	public event Do_MoveUp_ClickEventHandler Do_MoveUp_Click
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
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
								goto case 2;
							}
							value2 = (Do_MoveUp_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num = 1;
							break;
						case 2:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
								{
									num3 = 6;
								}
								continue;
							}
							goto case 3;
						case 4:
							do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 3;
							}
							continue;
						case 0:
							return;
						case 1:
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
							num3 = 2;
							continue;
						case 3:
							do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
							num = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num = 4;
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
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler2 = default;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler = default;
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
								goto end_IL_0014;
							}
							if ((object)do_MoveUp_ClickEventHandler2 == do_MoveUp_ClickEventHandler)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
								{
									num3 = 6;
								}
								continue;
							}
							break;
						case 3:
							goto end_IL_0010;
						case 2:
							do_MoveUp_ClickEventHandler2 = Do_MoveUp_ClickEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							value2 = (Do_MoveUp_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_MoveUp_ClickEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
							{
								num3 = 9;
							}
							continue;
						case 4:
							return;
						case 1:
							break;
						}
						do_MoveUp_ClickEventHandler = do_MoveUp_ClickEventHandler2;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 4;
						}
						continue;
						end_IL_0014:
						break;
					}
					if (num2 != 992)
					{
						return;
					}
					continue;
					end_IL_0010:
					break;
				}
				do_MoveUp_ClickEventHandler2 = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler);
				num = 11;
			}
		}
	}

	public event Do_Delete_ClickEventHandler Do_Delete_Click
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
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
								goto case 4;
							}
							return;
						case 0:
							if ((object)do_Delete_ClickEventHandler2 == do_Delete_ClickEventHandler)
							{
								break;
							}
							goto case 3;
						case 1:
							do_Delete_ClickEventHandler2 = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
							{
								num3 = 0;
							}
							continue;
						case 4:
							do_Delete_ClickEventHandler2 = Do_Delete_ClickEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 9;
							}
							continue;
						case 3:
							do_Delete_ClickEventHandler = do_Delete_ClickEventHandler2;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
							{
								num3 = 2;
							}
							continue;
						case 2:
							value2 = (Do_Delete_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_Delete_ClickEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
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
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
				{
					num = 1;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Do_Delete_ClickEventHandler value2 = default;
			Do_Delete_ClickEventHandler do_Delete_ClickEventHandler2 = default;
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
							if (num2 != 11)
							{
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							return;
						case 3:
							value2 = (Do_Delete_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_Delete_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num3 = 9;
							}
							continue;
						case 1:
							do_Delete_ClickEventHandler2 = do_Delete_ClickEventHandler;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num3 = 3;
							}
							continue;
						case 4:
							if ((object)do_Delete_ClickEventHandler == do_Delete_ClickEventHandler2)
							{
								break;
							}
							goto case 1;
						case 2:
							do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
							num3 = 1;
							continue;
						case 0:
							do_Delete_ClickEventHandler = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler2);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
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
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
				{
					num = 2;
				}
			}
		}
	}

	public ctrContentUnit_Header(clsFunc_Editor.cSTR_ContentUnit_Info _xobject)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
		{
			num = 9;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 11)
				{
					if (num2 == 991)
					{
						goto IL_004f;
					}
					goto case 0;
				}
				return;
			case 3:
				Show_Content();
				num2 = 11;
				goto IL_004f;
			case 1:
				xobject = _xobject;
				num = 3;
				break;
			case 0:
				InitializeComponent();
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
				{
					num = 2;
				}
				break;
			case 2:
				{
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
					{
						num = 1;
					}
					break;
				}
				IL_004f:
				num = num2;
				break;
			}
		}
	}

	public void Show_Content()
	{
		int num = 7;
		clsFunc_Editor.ENUM_HeaderLevel text_format = default;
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
						if (num2 == 18)
						{
							return;
						}
						goto end_IL_0014;
					case 8:
						Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(lblShowText, 16.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 0;
						}
						continue;
					case 7:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblShowText, xobject.content, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 6;
						continue;
					case 5:
						switch (text_format)
						{
						case clsFunc_Editor.ENUM_HeaderLevel.H1:
							break;
						default:
							goto end_IL_0010;
						case clsFunc_Editor.ENUM_HeaderLevel.H2:
							goto IL_0111;
						case clsFunc_Editor.ENUM_HeaderLevel.H4:
							goto IL_0173;
						case clsFunc_Editor.ENUM_HeaderLevel.H3:
							goto end_IL_0014_2;
						}
						goto case 8;
					case 11:
						return;
					case 4:
						goto IL_0111;
					case 1:
						return;
					case 6:
						text_format = xobject.text_format;
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						goto IL_0173;
					case 9:
						break;
					case 0:
						return;
					case 2:
						return;
					case 10:
						return;
						IL_0173:
						Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(lblShowText, 12.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
						num3 = 10;
						continue;
						IL_0111:
						Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(lblShowText, 14.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
						num3 = 11;
						continue;
						end_IL_0014_2:
						break;
					}
					Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(lblShowText, 13.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
					num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
					{
						num3 = 1;
					}
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 999)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 18;
		}
	}

	private void QSerxvgq4L(object P_0, MouseEventArgs P_1)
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
					goto case 1;
				case 1:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(1.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
					{
						num2 = 0;
					}
					break;
				case 0:
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
					{
						num2 = 2;
					}
					break;
				case 2:
					return;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void JBqr4gWhd4(object P_0, MouseEventArgs P_1)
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
					goto case 1;
				case 1:
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
					{
						num2 = 3;
					}
					break;
				case 2:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(0.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
					{
						num2 = 1;
					}
					break;
				case 0:
					return;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void objCommandBar_Do_Edit_Click()
	{
		int num = 5;
		bool? flag3 = default;
		vHeader_Editor vHeader_Editor2 = default;
		bool valueOrDefault = default;
		bool? flag2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					bool? flag;
					switch (num3)
					{
					case 11:
						flag3 = null;
						num3 = 12;
						continue;
					case 5:
						vHeader_Editor2 = new vHeader_Editor(xobject.content, clsFunc_Editor.ENUM_HeaderLevel.H2);
						num3 = 4;
						continue;
					case 1:
						Show_Content();
						num3 = 3;
						continue;
					case 9:
					case 10:
						goto end_IL_0010;
					case 8:
						valueOrDefault = flag2 == true;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						if (!valueOrDefault)
						{
							num3 = 10;
							continue;
						}
						return;
					case 0:
						if (flag2.HasValue)
						{
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 11;
					case 7:
						return;
					case 12:
						flag = flag3;
						goto IL_01ed;
					case 3:
						return;
					case 4:
						flag2 = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vHeader_Editor2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 18;
						}
						continue;
					case 2:
						{
							flag = flag2 != true;
							goto IL_01ed;
						}
						IL_01ed:
						flag2 = flag;
						num3 = 8;
						continue;
					}
					switch (num2)
					{
					case 1000:
						break;
					default:
						return;
					case 19:
						xobject.text_format = vHeader_Editor2.result_level;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 1;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			xobject.content = vHeader_Editor2.result_content;
			num = 19;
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 2:
						break;
					case 0:
						if (do_MoveUp_ClickEventHandler == null)
						{
							return;
						}
						num3 = 2;
						continue;
					case 1:
						do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 3;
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
			do_MoveUp_ClickEventHandler(xobject);
			num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
			{
				num = 9;
			}
		}
	}

	private void objCommandBar_Do_Delete_Click()
	{
		int num = 1;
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						do_Delete_ClickEventHandler(xobject);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						break;
					case 2:
						return;
					case 1:
						do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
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
			if (do_Delete_ClickEventHandler != null)
			{
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
				{
					num = 9;
				}
				continue;
			}
			break;
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		int num = 2;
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = fJ9GtCTpgTZSOACO7gRQ.DwUTAOlWLtI(delegateType, this, handler, fJ9GtCTpgTZSOACO7gRQ.VUSTpduJDYU);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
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

	static ctrContentUnit_Header()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool b77xFYw7PLJQfLuvKqEd()
	{
		return FXt3cGw7WZOP712sBhHc == null;
	}

	internal static ctrContentUnit_Header WwkE0Hw7Sy3SgHUWX8pL()
	{
		return FXt3cGw7WZOP712sBhHc;
	}
}
