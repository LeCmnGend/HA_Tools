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
public partial class ctrContentUnit_Image : UserControl, IComponentConnector
{
	public delegate void Do_MoveUp_ClickEventHandler(clsFunc_Editor.cSTR_ContentUnit_Info xobject);

	public delegate void Do_Delete_ClickEventHandler(clsFunc_Editor.cSTR_ContentUnit_Info xobject);

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Do_MoveUp_ClickEventHandler Do_MoveUp_ClickEvent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Do_Delete_ClickEventHandler Do_Delete_ClickEvent;

	private clsFunc_Editor.cSTR_ContentUnit_Info xobject;

	[CompilerGenerated]
	[AccessedThroughProperty("borMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border _borMain;

	[AccessedThroughProperty("objCommandBar")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ctrContent_CommandBar _objCommandBar;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("imgMain")]
	private Image _imgMain;

	private static ctrContentUnit_Image ctmJhpw7zsNb38Nua7X2;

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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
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
					_objCommandBar = value;
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
					{
						num2 = 0;
					}
				}
			}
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
					_imgMain = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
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
			int num = 4;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler2 = default;
			Do_MoveUp_ClickEventHandler value2 = default;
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
							return;
						case 1:
							do_MoveUp_ClickEventHandler2 = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler);
							num = 2;
							break;
						case 4:
							do_MoveUp_ClickEventHandler2 = Do_MoveUp_ClickEvent;
							num3 = 3;
							continue;
						case 2:
							if ((object)do_MoveUp_ClickEventHandler2 == do_MoveUp_ClickEventHandler)
							{
								num = 11;
								break;
							}
							goto case 3;
						case 3:
							do_MoveUp_ClickEventHandler = do_MoveUp_ClickEventHandler2;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							value2 = (Do_MoveUp_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_MoveUp_ClickEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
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
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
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
						case 2:
							goto end_IL_0010;
						case 0:
							return;
						case 3:
							do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
							num3 = 2;
							continue;
						case 4:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto end_IL_0010;
						case 1:
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
							num3 = 4;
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
							{
								num3 = 3;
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
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
				{
					num = 10;
				}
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
			Do_Delete_ClickEventHandler value2 = default;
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
								goto case 0;
							}
							return;
						case 0:
							do_Delete_ClickEventHandler2 = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler);
							num3 = 2;
							continue;
						case 4:
							do_Delete_ClickEventHandler2 = Do_Delete_ClickEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							do_Delete_ClickEventHandler = do_Delete_ClickEventHandler2;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
							{
								num3 = 9;
							}
							continue;
						case 2:
							if ((object)do_Delete_ClickEventHandler2 == do_Delete_ClickEventHandler)
							{
								break;
							}
							goto case 3;
						case 1:
							value2 = (Do_Delete_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_Delete_ClickEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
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
				num = 8;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Do_Delete_ClickEventHandler do_Delete_ClickEventHandler = default;
			Do_Delete_ClickEventHandler do_Delete_ClickEventHandler2 = default;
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
								goto case 3;
							}
							return;
						case 0:
							if ((object)do_Delete_ClickEventHandler == do_Delete_ClickEventHandler2)
							{
								break;
							}
							goto case 2;
						case 3:
							do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 10;
							}
							continue;
						case 4:
							value2 = (Do_Delete_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_Delete_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							do_Delete_ClickEventHandler = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler2);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							do_Delete_ClickEventHandler2 = do_Delete_ClickEventHandler;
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
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
				{
					num = 9;
				}
			}
		}
	}

	public ctrContentUnit_Image(clsFunc_Editor.cSTR_ContentUnit_Info _xobject)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
		{
			num = 10;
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
					goto case 2;
				}
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 3;
				break;
			case 0:
				return;
			case 2:
				Show_Image();
				num = 7;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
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
					break;
				}
				IL_004f:
				num = num2;
				break;
			}
		}
	}

	public void Show_Image()
	{
		int num = 3;
		string uriString = default;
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
						if (num2 != 14)
						{
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						uriString = xobject.local_path;
						num3 = 6;
						continue;
					case 4:
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(imgMain, xobject.Get_Height(), VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
						uriString = xobject.content;
						num3 = 7;
						continue;
					case 3:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(xobject.content, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 2;
						continue;
					case 6:
					case 7:
						XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(imgMain, new BitmapImage(new Uri(uriString, UriKind.Absolute)), XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
						{
							num3 = 1;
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
					case 1:
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(imgMain, xobject.Get_Width(), i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 4;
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
			num = 14;
		}
	}

	private void adWr7ZigmJ(object P_0, MouseEventArgs P_1)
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
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
					{
						num2 = 2;
					}
					continue;
				case 1:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(1.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
					{
						num2 = 0;
					}
					continue;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void mHQryiNGcd(object P_0, MouseEventArgs P_1)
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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
					{
						num2 = 0;
					}
					break;
				case 1:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(0.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
					{
						num2 = 0;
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

	private void objCommandBar_Do_Edit_Click()
	{
		int num = 4;
		bool? flag2 = default;
		bool? flag3 = default;
		vImage_editor vImage_editor2 = default;
		bool valueOrDefault = default;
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
					default:
						if (num2 == 16)
						{
							return;
						}
						goto end_IL_0014;
					case 8:
						Show_Image();
						num = 5;
						break;
					case 2:
						if (flag2.HasValue)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 9;
					case 9:
						flag3 = null;
						num3 = 6;
						continue;
					case 3:
						flag2 = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vImage_editor2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 2;
						continue;
					case 6:
						flag = flag3;
						goto IL_017d;
					case 1:
						valueOrDefault = flag2 == true;
						num3 = 7;
						continue;
					case 5:
						return;
					case 7:
						if (valueOrDefault)
						{
							num = 16;
							break;
						}
						goto case 8;
					case 4:
						vImage_editor2 = new vImage_editor(xobject);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						{
							flag = flag2 != true;
							goto IL_017d;
						}
						IL_017d:
						flag2 = flag;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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
				if (num2 != 997)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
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
						if (num2 == 10)
						{
							return;
						}
						goto end_IL_0014;
					case 2:
						do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						if (do_MoveUp_ClickEventHandler == null)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num3 = 5;
							}
							continue;
						}
						break;
					case 3:
						break;
					case 0:
						return;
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
			do_MoveUp_ClickEventHandler(xobject);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						do_Delete_ClickEventHandler(xobject);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
						num3 = 1;
						continue;
					case 1:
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
			if (do_Delete_ClickEventHandler != null)
			{
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
				{
					num = 7;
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = fJ9GtCTpgTZSOACO7gRQ.DwUTAOlWLtI(delegateType, this, handler, fJ9GtCTpgTZSOACO7gRQ.VUSTpduJDYU);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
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

	static ctrContentUnit_Image()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool fjUAFxwyAfPiYGURx1Ot()
	{
		return ctmJhpw7zsNb38Nua7X2 == null;
	}

	internal static ctrContentUnit_Image ajawZ8wyT6xasaE3kAHM()
	{
		return ctmJhpw7zsNb38Nua7X2;
	}
}
