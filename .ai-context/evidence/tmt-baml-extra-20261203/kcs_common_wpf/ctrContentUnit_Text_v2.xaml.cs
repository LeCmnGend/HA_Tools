using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrContentUnit_Text_v2 : UserControl, IComponentConnector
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

	[AccessedThroughProperty("borMain")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border _borMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("objCommandBar")]
	[CompilerGenerated]
	private ctrContent_CommandBar _objCommandBar;

	[AccessedThroughProperty("fdViewer")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private FlowDocumentScrollViewer _fdViewer;

	internal static ctrContentUnit_Text_v2 eqTmEIwyhovsB0tRuU3n;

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
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual FlowDocumentScrollViewer fdViewer
	{
		[CompilerGenerated]
		get
		{
			return _fdViewer;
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
						_fdViewer = value;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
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
							if (num2 == 11)
							{
								break;
							}
							goto end_IL_0014;
						case 0:
							return;
						case 1:
							value2 = (Do_MoveUp_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							continue;
						case 2:
							if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
								{
									num3 = 6;
								}
								continue;
							}
							break;
						case 4:
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num3 = 3;
							}
							continue;
						case 3:
							goto end_IL_0010;
						}
						do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 2;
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
				do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Do_MoveUp_ClickEventHandler value2 = default;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler2 = default;
			Do_MoveUp_ClickEventHandler do_MoveUp_ClickEventHandler = default;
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
							if (num2 != 11)
							{
								goto end_IL_0014;
							}
							goto IL_00a9;
						case 0:
							value2 = (Do_MoveUp_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_MoveUp_ClickEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							break;
						case 3:
							return;
						case 1:
							do_MoveUp_ClickEventHandler = Interlocked.CompareExchange(ref Do_MoveUp_ClickEvent, value2, do_MoveUp_ClickEventHandler2);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
							{
								num3 = 4;
							}
							continue;
						case 4:
							{
								if ((object)do_MoveUp_ClickEventHandler == do_MoveUp_ClickEventHandler2)
								{
									num3 = 3;
									continue;
								}
								goto IL_00a9;
							}
							IL_00a9:
							do_MoveUp_ClickEventHandler2 = do_MoveUp_ClickEventHandler;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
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
				do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
				num = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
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
						case 1:
							if ((object)do_Delete_ClickEventHandler == do_Delete_ClickEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto end_IL_0010;
						case 4:
							do_Delete_ClickEventHandler = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler2);
							num3 = 1;
							continue;
						case 3:
							do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
							num3 = 2;
							continue;
						case 2:
							goto end_IL_0010;
						case 0:
							return;
						}
						switch (num2)
						{
						case 992:
							break;
						default:
							return;
						case 11:
							value2 = (Do_Delete_ClickEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(do_Delete_ClickEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				do_Delete_ClickEventHandler2 = do_Delete_ClickEventHandler;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
				{
					num = 3;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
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
							if (num2 == 11)
							{
								goto IL_00c4;
							}
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 4;
						case 0:
							return;
						case 1:
							do_Delete_ClickEventHandler2 = Interlocked.CompareExchange(ref Do_Delete_ClickEvent, value2, do_Delete_ClickEventHandler);
							num3 = 4;
							continue;
						case 3:
							value2 = (Do_Delete_ClickEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(do_Delete_ClickEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							break;
						case 4:
							{
								if ((object)do_Delete_ClickEventHandler2 == do_Delete_ClickEventHandler)
								{
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
									{
										num3 = 0;
									}
									continue;
								}
								goto IL_00c4;
							}
							IL_00c4:
							do_Delete_ClickEventHandler = do_Delete_ClickEventHandler2;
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
				do_Delete_ClickEventHandler2 = Do_Delete_ClickEvent;
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
				{
					num = 11;
				}
			}
		}
	}

	public ctrContentUnit_Text_v2(clsFunc_Editor.cSTR_ContentUnit_Info _xobject)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 2;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
		{
			num = 10;
		}
		int num3 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num3 != 10)
				{
					if (num3 == 990)
					{
						goto IL_004f;
					}
					goto case 2;
				}
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
				{
					num = 0;
				}
				break;
			case 0:
				xobject = _xobject;
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
				{
					num = 1;
				}
				break;
			case 1:
				return;
			case 2:
				{
					InitializeComponent();
					int num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
					{
						num2 = 10;
					}
					num3 = num2;
					goto IL_004f;
				}
				IL_004f:
				num = num3;
				break;
			}
		}
	}

	private void OaKr3tXH34(object P_0, RoutedEventArgs P_1)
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
					Show_Data();
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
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

	public void Show_Data()
	{
		int num = 7;
		TextRange textRange = default;
		MemoryStream memoryStream = default;
		int num5 = default;
		int num7 = default;
		bool flag = default;
		FlowDocument flowDocument = default;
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
						if (num2 != 19)
						{
							goto end_IL_0014;
						}
						try
						{
							NCo3UATpl2o16cDaQPAG.DwUTAOlWLtI(textRange, memoryStream, DataFormats.Xaml, NCo3UATpl2o16cDaQPAG.DgLTpWg7Zeo);
							int num4 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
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
						finally
						{
							if (memoryStream != null)
							{
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
								{
									num6 = 6;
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
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(memoryStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
										{
											num6 = 3;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 0;
					case 11:
						if (!flag)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 3;
					case 3:
						FeTHeFTp6pkyFHDHwJWq.DwUTAOlWLtI(fdViewer, flowDocument, FeTHeFTp6pkyFHDHwJWq.nUYTpOOAcyD);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 10;
						}
						continue;
					case 6:
						flag = NuSrOaTI75W0kaGGQeND.DwUTAOlWLtI(xobject.content, NuSrOaTI75W0kaGGQeND.zcgTIyQ66Ng);
						num3 = 11;
						continue;
					case 5:
						FeTHeFTp6pkyFHDHwJWq.DwUTAOlWLtI(fdViewer, flowDocument, FeTHeFTp6pkyFHDHwJWq.nUYTpOOAcyD);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
						CMETrnTpPgODFJmyCdh1.DwUTAOlWLtI(flowDocument, new FontFamily(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A49D46 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c)), CMETrnTpPgODFJmyCdh1.yRNTpSCpplm);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						OWVF4tTVTPPv77Qhlrry.DwUTAOlWLtI(flowDocument, new Thickness(0.0, 0.0, 0.0, 0.0), OWVF4tTVTPPv77Qhlrry.vR6TVwjpQWW);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num3 = 18;
						}
						continue;
					case 7:
						flowDocument = new FlowDocument();
						num3 = 6;
						continue;
					case 4:
						break;
					case 10:
						return;
					case 12:
						return;
					case 1:
						FHARLtTpzeTEaX7vVUC5.DwUTAOlWLtI(flowDocument, 12.0, FHARLtTpzeTEaX7vVUC5.WZITVAcqdL5);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
					case 8:
						textRange = new TextRange(ojeuOcTpQtQlI0ZCI9E4.DwUTAOlWLtI(flowDocument, ojeuOcTpQtQlI0ZCI9E4.KVFTpG5RtJu), de9JcBTpJ3TCAXia9Dgi.DwUTAOlWLtI(flowDocument, de9JcBTpJ3TCAXia9Dgi.PQfTpFD9GqW));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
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
			while (num2 == 1000);
			memoryStream = new MemoryStream(TbPadyT5t7tc8uJHYFaa.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ), xobject.content, TbPadyT5t7tc8uJHYFaa.rReT5qtYElc));
			num = 19;
		}
	}

	private void gdmruCBhrS(object P_0, MouseEventArgs P_1)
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
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
					{
						num2 = 2;
					}
					continue;
				case 2:
					return;
				case 1:
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(1.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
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

	private void QG2rCkkscP(object P_0, MouseEventArgs P_1)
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
					fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(borMain, new Thickness(0.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
					{
						num2 = 0;
					}
					break;
				case 2:
					return;
				case 0:
					LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(objCommandBar, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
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

	private void objCommandBar_Do_Edit_Click()
	{
		int num = 1;
		bool valueOrDefault = default;
		bool? flag = default;
		vText_Editor vText_Editor2 = default;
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
							goto case 0;
						}
						if (!valueOrDefault)
						{
							num3 = 4;
							continue;
						}
						goto case 3;
					case 0:
						flag = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vText_Editor2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 5;
						continue;
					case 1:
						vText_Editor2 = new vText_Editor(xobject);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 11;
						}
						continue;
					case 2:
						return;
					case 4:
						return;
					case 5:
						break;
					case 3:
						Show_Data();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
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
			valueOrDefault = flag == true;
			num = 12;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 2:
						do_MoveUp_ClickEventHandler = Do_MoveUp_ClickEvent;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						return;
					case 1:
						if (do_MoveUp_ClickEventHandler == null)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
							{
								num3 = 8;
							}
							continue;
						}
						break;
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
			do_MoveUp_ClickEventHandler(xobject);
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
			{
				num = 1;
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
						goto IL_0037;
					case 1:
						if (do_Delete_ClickEventHandler == null)
						{
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto end_IL_0010;
					case 0:
						return;
					case 3:
						goto end_IL_0010;
					case 2:
						break;
					}
					goto IL_0098;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_0098;
					IL_0098:
					do_Delete_ClickEventHandler = Do_Delete_ClickEvent;
					num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
					{
						num3 = 6;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			do_Delete_ClickEventHandler(xobject);
			num = 10;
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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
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

	static ctrContentUnit_Text_v2()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool qXkQ1Cwy9YjQMbxDfSyJ()
	{
		return eqTmEIwyhovsB0tRuU3n == null;
	}

	internal static ctrContentUnit_Text_v2 t42nuSwyj1dWrGZKYIQv()
	{
		return eqTmEIwyhovsB0tRuU3n;
	}
}
