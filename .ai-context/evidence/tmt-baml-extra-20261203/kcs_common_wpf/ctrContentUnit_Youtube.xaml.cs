using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrContentUnit_Youtube : UserControl, IComponentConnector
{
	public delegate void Do_MoveUp_ClickEventHandler(clsFunc_Editor.cSTR_ContentUnit_Info xobject);

	public delegate void Do_Delete_ClickEventHandler(clsFunc_Editor.cSTR_ContentUnit_Info xobject);

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Do_MoveUp_ClickEventHandler Do_MoveUp_ClickEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Do_Delete_ClickEventHandler Do_Delete_ClickEvent;

	private clsFunc_Editor.cSTR_ContentUnit_Info xobject;

	[CompilerGenerated]
	[AccessedThroughProperty("borMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border _borMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("objCommandBar")]
	[CompilerGenerated]
	private ctrContent_CommandBar _objCommandBar;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("imgMain")]
	private Image _imgMain;

	internal static ctrContentUnit_Youtube mFHdlXwy5AZxPVNEsjLI;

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
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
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
						_objCommandBar = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
						{
							num2 = 2;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual Image imgMain
	{
		[CompilerGenerated]
		get
		{
			return _imgMain;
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
						_imgMain = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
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

	public event Do_MoveUp_ClickEventHandler Do_MoveUp_Click
	{
		[CompilerGenerated]
		add
		{
			int num = 3;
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
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							return;
						case 2:
							do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
							num = 4;
							break;
						case 0:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								num = 11;
								break;
							}
							goto case 2;
						case 3:
							do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
							num3 = 2;
							continue;
						case 4:
							value2 = (Do_MoveUp_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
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
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 4;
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
						case 0:
							return;
						case 4:
							do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
							num3 = 3;
							continue;
						case 3:
							goto end_IL_0010;
						case 2:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto end_IL_0010;
						case 1:
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
							{
								num3 = 2;
							}
							continue;
						}
						switch (num2)
						{
						case 992:
							break;
						default:
							return;
						case 11:
							value2 = (Do_MoveUp_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
							{
								num3 = 5;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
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
			int num = 1;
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
								goto case 4;
							}
							do_Delete_ClickEventHandler = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler2);
							num3 = 4;
							continue;
						case 1:
							do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
							{
								num3 = 2;
							}
							continue;
						case 3:
							return;
						case 2:
							break;
						case 0:
							do_Delete_ClickEventHandler2 = do_Delete_ClickEventHandler;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
							{
								num3 = 4;
							}
							continue;
						case 4:
							if ((object)do_Delete_ClickEventHandler == do_Delete_ClickEventHandler2)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
								{
									num3 = 3;
								}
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
				value2 = (Do_Delete_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_Delete_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 4;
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
								goto case 3;
							}
							do_Delete_ClickEventHandler = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler2);
							num3 = 2;
							continue;
						case 3:
							do_Delete_ClickEventHandler2 = do_Delete_ClickEventHandler;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 2;
							}
							continue;
						case 4:
							do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
							num3 = 3;
							continue;
						case 1:
							break;
						case 2:
							if ((object)do_Delete_ClickEventHandler == do_Delete_ClickEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto case 3;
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
				value2 = (Do_Delete_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_Delete_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
				num = 11;
			}
		}
	}

	public ctrContentUnit_Youtube(clsFunc_Editor.cSTR_ContentUnit_Info _xobject)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
		{
			num = 1;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				switch (num2)
				{
				case 991:
					break;
				default:
					return;
				case 11:
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num = 3;
					goto end_IL_0053;
				}
				goto IL_004f;
			case 0:
				return;
			case 2:
				Show_Image();
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
				{
					num = 0;
				}
				break;
			case 1:
				InitializeComponent();
				num2 = 11;
				goto IL_004f;
			case 3:
				{
					xobject = _xobject;
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
					{
						num = 5;
					}
					break;
				}
				IL_004f:
				num = num2;
				break;
				end_IL_0053:
				break;
			}
		}
	}

	public void Show_Image()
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
					XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(imgMain, new BitmapImage(new Uri(xobject.Get_YouTube_Image(), UriKind.Absolute)), XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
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

	private void bN0rBjvy3p(object P_0, MouseEventArgs P_1)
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
					goto IL_0025;
				case 2:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(1.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
					{
						num2 = 2;
					}
					continue;
				case 1:
					break;
				case 0:
					return;
				}
				goto IL_0076;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0076;
				IL_0076:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	private void H3Grb2l8LQ(object P_0, MouseEventArgs P_1)
	{
		int num = 1;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 2:
					return;
				case 0:
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
					{
						num2 = 2;
					}
					continue;
				case 1:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(0.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
					{
						num2 = 2;
					}
					continue;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void objCommandBar_Do_Edit_Click()
	{
		int num = 4;
		string text = default;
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
					case 5:
						return;
					case 7:
						return;
					case 1:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						goto IL_017c;
					case 6:
						goto end_IL_0010;
					case 2:
						if (flag)
						{
							num3 = 5;
							continue;
						}
						goto end_IL_0010;
					case 4:
						text = clsFunc.WPF_Get_Input_String(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -301761971 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AF069B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), xobject.content);
						num3 = 3;
						continue;
					case 3:
						if (text == null)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 0:
						{
							num4 = 1;
							goto IL_017c;
						}
						IL_017c:
						flag = (byte)num4 != 0;
						num3 = 2;
						continue;
					}
					switch (num2)
					{
					case 995:
						break;
					default:
						return;
					case 14:
						Show_Image();
						num3 = 7;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			xobject.content = text;
			num = 14;
		}
	}

	private void objCommandBar_Do_MoveUp_Click()
	{
		int num = 2;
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
							goto case 2;
						}
						do_MoveUp_ClickEventHandler(xobject);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						return;
					case 1:
						if (do_MoveUp_ClickEventHandler == null)
						{
							return;
						}
						break;
					case 2:
						do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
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
			num = 9;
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						do_Delete_ClickEventHandler(xobject);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						break;
					case 0:
						return;
					case 2:
						do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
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
			if (do_Delete_ClickEventHandler != null)
			{
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
				{
					num = 9;
				}
				continue;
			}
			break;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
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
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
					{
						num2 = 2;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	static ctrContentUnit_Youtube()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool mbFobuwyH5hVASS6P16s()
	{
		return mFHdlXwy5AZxPVNEsjLI == null;
	}

	internal static ctrContentUnit_Youtube LUEm3QwyNiGUtBy4dDNC()
	{
		return mFHdlXwy5AZxPVNEsjLI;
	}
}
