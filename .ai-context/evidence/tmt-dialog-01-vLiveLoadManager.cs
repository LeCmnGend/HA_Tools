using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;
using fry5tgvEWnUR6KCyP8;

namespace TMT_2023;

[DesignerGenerated]
public class vLiveLoadManager : Window, IComponentConnector
{
	private vmLiveLoadManager DcLiveLoadMgr;

	public int CurrentFunction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnEdit")]
	private Button _btnEdit;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnLibrary")]
	private Button _btnLibrary;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lstLiveLoad")]
	private DataGrid _lstLiveLoad;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	private bool _contentLoaded;

	private static vLiveLoadManager EAB2FVTMfajo61DFnuyj;

	internal virtual Button btnAdd
	{
		[CompilerGenerated]
		get
		{
			return _btnAdd;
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
					_btnAdd = value;
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
					{
						num2 = 4;
					}
				}
			}
		}
	}

	internal virtual Button btnDelete
	{
		[CompilerGenerated]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 5;
			Button button = default;
			RoutedEventHandler routedEventHandler = default;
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
								goto case 8;
							}
							return;
						case 1:
							if (button != null)
							{
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
								{
									num3 = 3;
								}
								break;
							}
							goto case 3;
						case 6:
							return;
						case 3:
							_btnDelete = value;
							num3 = 8;
							break;
						case 7:
							if (button == null)
							{
								goto end_IL_0010;
							}
							goto case 2;
						case 2:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 6;
							break;
						case 5:
							routedEventHandler = YCRTz0hxsp;
							num3 = 4;
							break;
						case 8:
							button = _btnDelete;
							num3 = 7;
							break;
						case 0:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 3;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
							{
								num3 = 2;
							}
							break;
						case 4:
							button = _btnDelete;
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
							{
								num3 = 15;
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
				num = 15;
			}
		}
	}

	internal virtual Button btnEdit
	{
		[CompilerGenerated]
		get
		{
			return _btnEdit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 4;
			Button button = default;
			RoutedEventHandler routedEventHandler = default;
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
								goto case 7;
							}
							button = _btnEdit;
							num3 = 3;
							continue;
						case 5:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							button = _btnEdit;
							num3 = 6;
							continue;
						case 4:
							routedEventHandler = USoTStuSit;
							num = 14;
							break;
						case 0:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num = 7;
							break;
						case 7:
							_btnEdit = value;
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
							{
								num3 = 2;
							}
							continue;
						case 6:
							if (button != null)
							{
								num3 = 5;
								continue;
							}
							return;
						case 3:
							if (button != null)
							{
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
								{
									num3 = 9;
								}
								continue;
							}
							goto case 7;
						case 1:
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
			}
		}
	}

	internal virtual Button btnLibrary
	{
		[CompilerGenerated]
		get
		{
			return _btnLibrary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 1;
			Button button = default;
			RoutedEventHandler routedEventHandler = default;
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
							if (num2 != 16)
							{
								goto end_IL_0014;
							}
							if (button == null)
							{
								num3 = 6;
								continue;
							}
							goto case 2;
						case 0:
							break;
						case 5:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 7;
							continue;
						case 4:
							return;
						case 7:
							return;
						case 8:
							button = _btnLibrary;
							num3 = 3;
							continue;
						case 6:
						case 9:
							_btnLibrary = value;
							num3 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
							{
								num3 = 14;
							}
							continue;
						case 3:
							if (button == null)
							{
								num3 = 4;
								continue;
							}
							goto case 5;
						case 2:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 9;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num3 = 11;
							}
							continue;
						case 1:
							routedEventHandler = lXuwTACmrw;
							num3 = 11;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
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
				while (num2 == 997);
				button = _btnLibrary;
				num = 16;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
				{
					num = 0;
				}
			}
		}
	}

	internal virtual DataGrid lstLiveLoad
	{
		[CompilerGenerated]
		get
		{
			return _lstLiveLoad;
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
						_lstLiveLoad = value;
						num2 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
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
	}

	internal virtual Button btnOK
	{
		[CompilerGenerated]
		get
		{
			return _btnOK;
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
						_btnOK = value;
						num2 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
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

	public vLiveLoadManager()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 3;
		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
		{
			num = 1;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 == 990)
				{
					num = num2;
					continue;
				}
				break;
			case 2:
				InitializeComponent();
				num = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
				{
					num = 1;
				}
				continue;
			case 0:
				return;
			case 1:
				break;
			}
			DcLiveLoadMgr = vmLiveLoadManager.DcLiveLoadManager;
			num = 2;
		}
	}

	private void RMPTJqvxCq(object P_0, RoutedEventArgs P_1)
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
				DcLiveLoadMgr.IndSelectedCategory = 11;
				num2 = 4;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void oKITFgx2iK(object P_0, KeyEventArgs P_1)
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
					case 1:
						flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
						return;
					case 0:
						if (!flag)
						{
							return;
						}
						goto end_IL_0010;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 9;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num3 = 2;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 9;
		}
	}

	private void WFKTlZ4Y3C(object P_0, RoutedEventArgs P_1)
	{
		int num = 3;
		vHieuChinhLiveLoad vHieuChinhLiveLoad2 = default;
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
						vHieuChinhLiveLoad2.CurrentFunction = 0;
						num3 = 2;
						continue;
					case 3:
						goto end_IL_0010;
					case 0:
						return;
					case 2:
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vHieuChinhLiveLoad2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 7;
						}
						continue;
					}
					switch (num2)
					{
					case 991:
						break;
					default:
						return;
					case 10:
						UA5WxCToBWDJVPhFsPdj.DwUTAOlWLtI(vHieuChinhLiveLoad2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D24FC ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), UA5WxCToBWDJVPhFsPdj.Kq9TobDTqJV);
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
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
			vHieuChinhLiveLoad2 = new vHieuChinhLiveLoad();
			num = 10;
		}
	}

	private void c8pTW9iAwJ(object P_0, KeyEventArgs P_1)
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 1:
						if (flag)
						{
							num3 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 0;
							}
							continue;
						}
						return;
					case 2:
						flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Delete;
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 1;
						}
						continue;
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
			YCRTz0hxsp(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
			num = 9;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
			{
				num = 8;
			}
		}
	}

	private void GuOTP32yso(object P_0, MouseButtonEventArgs P_1)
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
				USoTStuSit(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
				num2 = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
				{
					num2 = 2;
				}
			}
		}
	}

	private void USoTStuSit(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		vHieuChinhLiveLoad vHieuChinhLiveLoad2 = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						UA5WxCToBWDJVPhFsPdj.DwUTAOlWLtI(vHieuChinhLiveLoad2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DCC32 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), UA5WxCToBWDJVPhFsPdj.Kq9TobDTqJV);
						num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						vHieuChinhLiveLoad2.CurrentFunction = 1;
						num3 = 3;
						continue;
					case 4:
						return;
					case 5:
						vHieuChinhLiveLoad2 = new vHieuChinhLiveLoad();
						num = 13;
						break;
					case 6:
						return;
					case 1:
						flag = DcLiveLoadMgr.IndSelectedRow < 0;
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						goto case 5;
					case 3:
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vHieuChinhLiveLoad2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num = 6;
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

	private void YCRTz0hxsp(object P_0, RoutedEventArgs P_1)
	{
		int num = 7;
		IEnumerator enumerator4 = default;
		int num21 = default;
		bool flag8 = default;
		List<mol_SYS_Type.LiveLoad> list = default;
		object obj = default;
		int num23 = default;
		bool flag5 = default;
		bool flag = default;
		bool flag7 = default;
		List<mol_SYS_Type.LiveLoad>.Enumerator enumerator3 = default;
		mol_SYS_Type.LiveLoad current2 = default;
		bool flag6 = default;
		int num18 = default;
		MessageBoxResult messageBoxResult = default;
		IEnumerator enumerator = default;
		int num11 = default;
		bool flag4 = default;
		IEnumerator<mol_SYS_Type.LiveLoad> enumerator2 = default;
		int num7 = default;
		bool flag3 = default;
		mol_SYS_Type.LiveLoad liveLoad = default;
		bool flag2 = default;
		mol_SYS_Type.LiveLoad current = default;
		int num10 = default;
		int num13 = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						try
						{
							enumerator4 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(lstLiveLoad, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num19 = 9;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num19 = 3;
							}
							while (true)
							{
								switch (num19)
								{
								default:
									if (num21 == 12 || num21 != 992)
									{
										break;
									}
									goto IL_0152;
								case 1:
									if (!flag8)
									{
										num19 = 2;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
										{
											num19 = 2;
										}
										continue;
									}
									goto case 4;
								case 0:
								{
									list.Add((mol_SYS_Type.LiveLoad)obj);
									int num20 = 12;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
									{
										num20 = 0;
									}
									num21 = num20;
									goto IL_0152;
								}
								case 4:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator4, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num19 = 10;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
									{
										num19 = 0;
									}
									continue;
								case 3:
									break;
								case 2:
									goto end_IL_0156;
									IL_0152:
									num19 = num21;
									continue;
								}
								flag8 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator4, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num19 = 1;
								continue;
								end_IL_0156:
								break;
							}
						}
						finally
						{
							if (enumerator4 is IDisposable)
							{
								int num22 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
								{
									num22 = 2;
								}
								while (true)
								{
									switch (num22)
									{
									default:
										if (num23 == 989)
										{
											num22 = num23;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_0285;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator4 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num22 = 2;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
									{
										num22 = 1;
									}
									continue;
									end_IL_0285:
									break;
								}
							}
						}
						goto case 8;
					case 7:
						flag5 = skoGuUToihe0fmpI8TeR.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(lstLiveLoad, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), skoGuUToihe0fmpI8TeR.qPVTorHmF2j) == 0;
						num3 = 14;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 6;
						}
						continue;
					case 8:
						num3 = 12;
						continue;
					case 9:
						DcLiveLoadMgr.IndSelectedCategory = DcLiveLoadMgr.IndSelectedCategory;
						num3 = 2;
						continue;
					case 4:
						list = new List<mol_SYS_Type.LiveLoad>();
						num = 23;
						break;
					case 2:
						return;
					case 3:
						return;
					case 5:
						num4 = ((vmMain.DcMain.ListLiveLoad.Count > 0) ? 1 : 0);
						goto IL_09b6;
					case 0:
						if (!flag)
						{
							return;
						}
						num3 = 4;
						continue;
					case 10:
						if (flag7)
						{
							num3 = 16;
							continue;
						}
						goto case 15;
					case 12:
						try
						{
							enumerator3 = list.GetEnumerator();
							int num14 = 3;
							while (true)
							{
								IL_0350:
								int num15 = num14;
								do
								{
									int num16 = num15;
									while (true)
									{
										switch (num16)
										{
										case 2:
											goto IL_0392;
										case 3:
										case 4:
											goto end_IL_0358;
										case 0:
											DcLiveLoadMgr.ListLiveLoad.Remove(current2);
											num16 = 5;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
											{
												num16 = 4;
											}
											continue;
										case 1:
											goto end_IL_0354;
										}
										if (num15 != 12)
										{
											goto IL_037f;
										}
										if (!flag6)
										{
											num16 = 1;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
											{
												num16 = 11;
											}
											continue;
										}
										goto IL_0392;
										IL_0392:
										current2 = enumerator3.Current;
										num16 = 0;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
										{
											num16 = 11;
										}
										continue;
										end_IL_0358:
										break;
									}
									flag6 = enumerator3.MoveNext();
									num14 = 1;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
									{
										num14 = 12;
									}
									goto IL_0350;
									continue;
									end_IL_0354:
									break;
									IL_037f:;
								}
								while (num15 == 992);
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							int num17 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
							{
								num17 = 2;
							}
							while (true)
							{
								switch (num17)
								{
								default:
									if (num18 == 988)
									{
										num17 = num18;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 9;
					case 15:
						messageBoxResult = BqkURAMo8JWFFFqJQH.ghaUS24Oh(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5080F922 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3));
						num = 14;
						break;
					case 1:
					case 11:
						if (vmMain.DcMain.ListLiveLoad == null)
						{
							num3 = 4;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num3 = 13;
							}
							continue;
						}
						goto case 5;
					case 16:
						try
						{
							enumerator = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(lstLiveLoad, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num5 = 10;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
							{
								num5 = 4;
							}
							while (true)
							{
								switch (num5)
								{
								default:
									if (num11 != 12)
									{
										if (num11 == 992)
										{
											goto IL_0595;
										}
										goto case 3;
									}
									if (!flag4)
									{
										num5 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
										{
											num5 = 3;
										}
										continue;
									}
									break;
								case 2:
									try
									{
										enumerator2 = vmMain.DcMain.ListLiveLoad.GetEnumerator();
										int num6 = 3;
										while (true)
										{
											int num8;
											switch (num6)
											{
											case 1:
												return;
											default:
												if (num7 != 15)
												{
													if (num7 == 995)
													{
														goto IL_05fd;
													}
													goto case 5;
												}
												if (!flag3)
												{
													num6 = 2;
													continue;
												}
												goto case 4;
											case 7:
												BqkURAMo8JWFFFqJQH.tW5XGBRZ9(sjskgdToLoyr8K2SOfWb.DwUTAOlWLtI(new string[5]
												{
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165DAA05 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc),
													liveLoad.TenKhuVuc,
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x29970D85 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc),
													liveLoad.PhanLoai,
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6994B3 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31)
												}, sjskgdToLoyr8K2SOfWb.c6ZToXQW6T8));
												num6 = 9;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
												{
													num6 = 1;
												}
												continue;
											case 5:
												flag2 = SxM5HgTo8KPMroPqxdfJ.DwUTAOlWLtI(liveLoad, current, SxM5HgTo8KPMroPqxdfJ.K05ToUkx9lo);
												num6 = 15;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
												{
													num6 = 6;
												}
												continue;
											case 6:
												if (flag2)
												{
													num6 = 7;
													continue;
												}
												goto case 0;
											case 4:
												current = enumerator2.Current;
												num8 = 5;
												goto IL_05f9;
											case 0:
											case 3:
												flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num8 = 15;
												goto IL_05f9;
											case 2:
												break;
												IL_05fd:
												num6 = num7;
												continue;
												IL_05f9:
												num7 = num8;
												goto IL_05fd;
											}
											break;
										}
									}
									finally
									{
										if (enumerator2 != null)
										{
											int num9 = 1;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
											{
												num9 = 4;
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
												case 1:
													break;
												case 0:
													goto end_IL_07df;
												}
												cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
												num9 = 0;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
												{
													num9 = 6;
												}
												continue;
												end_IL_07df:
												break;
											}
										}
									}
									goto case 3;
								case 3:
								case 4:
									flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num11 = 12;
									goto IL_0595;
								case 0:
									break;
								case 1:
									goto end_IL_0599;
									IL_0595:
									num5 = num11;
									continue;
								}
								liveLoad = (mol_SYS_Type.LiveLoad)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num5 = 2;
								continue;
								end_IL_0599:
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num12 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
								{
									num12 = 0;
								}
								while (true)
								{
									switch (num12)
									{
									default:
										if (num13 == 989)
										{
											num12 = num13;
											continue;
										}
										break;
									case 0:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num12 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
										{
											num12 = 2;
										}
										continue;
									case 1:
										break;
									}
									break;
								}
							}
						}
						goto case 15;
					case 6:
						if (flag5)
						{
							return;
						}
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 14;
						}
						continue;
					case 14:
						flag = messageBoxResult == MessageBoxResult.Yes;
						num3 = 16;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 0;
						}
						continue;
					case 13:
						{
							num4 = 0;
							goto IL_09b6;
						}
						IL_09b6:
						flag7 = (byte)num4 != 0;
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 10;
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

	private void kA1wAxT2Zi(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		bool flag3 = default;
		List<string> list = default;
		bool flag = default;
		bool flag6 = default;
		IEnumerator enumerator3 = default;
		int num16 = default;
		bool flag5 = default;
		object obj = default;
		int num18 = default;
		IEnumerator<mol_SYS_Type.TaiQuyDoi> enumerator2 = default;
		int num12 = default;
		mol_SYS_Type.TaiQuyDoi current2 = default;
		bool flag4 = default;
		int num14 = default;
		IEnumerator<mol_SYS_Type.LiveLoad> enumerator = default;
		string text = default;
		mol_SYS_Type.LiveLoad current = default;
		bool flag2 = default;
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
						if (num2 == 21)
						{
							goto IL_00fd;
						}
						if (num2 == 1002)
						{
							goto end_IL_0014;
						}
						goto case 6;
					case 11:
						return;
					case 10:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 11;
						continue;
					case 5:
						if (flag3)
						{
							num = 8;
							break;
						}
						goto case 2;
					case 9:
						vmMain.DcMain.ListLiveLoad = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.LiveLoad>();
						num = 21;
						break;
					case 14:
						eRkkkbTTPTbFIyBU2gML.DwUTAOlWLtI(mol_SYS_Var.SYS_LiveLoad_Custom_Path, list, eRkkkbTTPTbFIyBU2gML.LJyTTSTFNo6);
						num3 = 4;
						continue;
					case 1:
						list = new List<string>();
						num3 = 20;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
						{
							num3 = 0;
						}
						continue;
					case 13:
						if (flag)
						{
							num3 = 6;
							continue;
						}
						goto case 10;
					case 6:
						flag6 = vmMain.DcMain.ListLiveLoad == null;
						num3 = 3;
						continue;
					case 3:
						if (flag6)
						{
							num3 = 9;
							continue;
						}
						goto IL_00fd;
					case 7:
						try
						{
							enumerator3 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(lstLiveLoad, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num15 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num15 = 0;
							}
							while (true)
							{
								switch (num15)
								{
								default:
									if (num16 != 12)
									{
										if (num16 != 992)
										{
											break;
										}
										goto IL_01a2;
									}
									if (!flag5)
									{
										num15 = 2;
										continue;
									}
									goto case 1;
								case 0:
								case 3:
									flag5 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator3, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num16 = 12;
									goto IL_01a2;
								case 4:
									vmMain.DcMain.ListLiveLoad.Add((mol_SYS_Type.LiveLoad)obj);
									num15 = 11;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
									{
										num15 = 3;
									}
									continue;
								case 1:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator3, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num15 = 4;
									continue;
								case 2:
									break;
									IL_01a2:
									num15 = num16;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator3 is IDisposable)
							{
								int num17 = 4;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
								{
									num17 = 1;
								}
								while (true)
								{
									switch (num17)
									{
									default:
										if (num18 == 989)
										{
											num17 = num18;
											continue;
										}
										break;
									case 1:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator3 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num17 = 2;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
										{
											num17 = 0;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 10;
					case 8:
						try
						{
							enumerator2 = vmMain.DcMain.ListTaiQuyDoi.GetEnumerator();
							int num10 = 12;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
							{
								num10 = 1;
							}
							while (true)
							{
								int num11;
								switch (num10)
								{
								default:
									if (num12 != 12)
									{
										if (num12 == 992)
										{
											goto IL_0363;
										}
										goto case 1;
									}
									goto end_IL_0367;
								case 0:
									current2.ReCalculate();
									num11 = 3;
									goto IL_035f;
								case 1:
								case 3:
									flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num10 = 4;
									continue;
								case 2:
									break;
								case 4:
									{
										if (flag4)
										{
											break;
										}
										num11 = 12;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
										{
											num11 = 6;
										}
										goto IL_035f;
									}
									IL_0363:
									num10 = num12;
									continue;
									IL_035f:
									num12 = num11;
									goto IL_0363;
								}
								current2 = enumerator2.Current;
								num10 = 3;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
								{
									num10 = 0;
								}
								continue;
								end_IL_0367:
								break;
							}
						}
						finally
						{
							if (enumerator2 != null)
							{
								int num13 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
								{
									num13 = 1;
								}
								while (true)
								{
									switch (num13)
									{
									default:
										if (num14 == 989)
										{
											num13 = num14;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_0466;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num13 = 0;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
									{
										num13 = 6;
									}
									continue;
									end_IL_0466:
									break;
								}
							}
						}
						goto case 2;
					case 2:
						flag = CurrentFunction == 1;
						num3 = 13;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 13;
						}
						continue;
					case 12:
						num4 = ((vmMain.DcMain.ListTaiQuyDoi.Count > 0) ? 1 : 0);
						goto IL_0975;
					case 0:
						try
						{
							enumerator = DcLiveLoadMgr.ListLiveLoad.GetEnumerator();
							int num5 = 6;
							while (true)
							{
								IL_0541:
								int num6 = num5;
								while (true)
								{
									IL_0545:
									int num7 = num6;
									while (true)
									{
										switch (num7)
										{
										default:
											if (num6 != 21)
											{
												if (num6 == 1001)
												{
													goto IL_0545;
												}
												goto case 0;
											}
											text = "";
											num5 = 7;
											break;
										case 8:
											text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, current.TenKhuVuc, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6B3DC ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
											num7 = 3;
											continue;
										case 2:
											text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(current.HSDoTinCay, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31377110 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
											num7 = 0;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
											{
												num7 = 19;
											}
											continue;
										case 0:
											text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(current.PhanDaiHan, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A4B17 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
											num7 = 5;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
											{
												num7 = 12;
											}
											continue;
										case 3:
											text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, current.PhanLoai, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5961C ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
											num7 = 12;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
											{
												num7 = 0;
											}
											continue;
										case 5:
											text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(current.TaiPhanBoTinhToan, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
											num7 = 13;
											continue;
										case 4:
											current = enumerator.Current;
											num5 = 21;
											break;
										case 7:
											text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(current.ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB69366 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
											num7 = 7;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
											{
												num7 = 1;
											}
											continue;
										case 12:
											text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(current.TaiPhanBoTieuChuan, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B52EA6 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
											num7 = 12;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
											{
												num7 = 2;
											}
											continue;
										case 1:
											text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, current.KyHieuKhuVuc, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA3A78 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
											num7 = 8;
											continue;
										case 6:
										case 11:
											flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											num7 = 9;
											continue;
										case 13:
											list.Add(text);
											num7 = 11;
											continue;
										case 9:
											if (!flag2)
											{
												num7 = 10;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
												{
													num7 = 1;
												}
												continue;
											}
											goto case 4;
										case 10:
											goto end_IL_0549;
										}
										goto IL_0541;
										continue;
										end_IL_0549:
										break;
									}
									break;
								}
								break;
							}
						}
						finally
						{
							int num8;
							if (enumerator == null)
							{
								num8 = 2;
								goto IL_08c6;
							}
							goto IL_08ea;
							IL_08ea:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num8 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num8 = 0;
							}
							goto IL_08c6;
							IL_08c6:
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 990)
									{
										goto IL_08c2;
									}
									break;
								case 1:
									break;
								case 2:
									goto end_IL_08c6;
								case 0:
									goto end_IL_08c6;
								}
								goto IL_08ea;
								IL_08c2:
								num8 = num9;
								continue;
								end_IL_08c6:
								break;
							}
						}
						goto case 14;
					case 4:
						{
							if (vmMain.DcMain.ListTaiQuyDoi != null)
							{
								num3 = 12;
								continue;
							}
							num4 = 0;
							goto IL_0975;
						}
						IL_00fd:
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 7;
						}
						continue;
						IL_0975:
						flag3 = (byte)num4 != 0;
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

	private void lXuwTACmrw(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		vLiveLoadLibrary vLiveLoadLibrary2 = default;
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
					vLiveLoadLibrary2 = new vLiveLoadLibrary();
					num2 = 1;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
					{
						num2 = 4;
					}
					continue;
				case 1:
					break;
				case 0:
					return;
				}
				goto IL_005f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005f;
				IL_005f:
				jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vLiveLoadLibrary2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
				num2 = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
				{
					num2 = 4;
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		int num = 3;
		bool contentLoaded = default;
		Uri uri = default;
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
							goto case 1;
						}
						if (contentLoaded)
						{
							return;
						}
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 8;
						}
						continue;
					case 4:
						uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21944303 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), UriKind.Relative);
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						return;
					case 5:
						return;
					case 1:
					case 2:
						_contentLoaded = true;
						num3 = 4;
						continue;
					case 3:
						break;
					case 0:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 11;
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
			contentLoaded = _contentLoaded;
			num = 13;
		}
	}

	void IComponentConnector.InitializeComponent()
	{
		//ILSpy generated this explicit interface implementation from .override directive in InitializeComponent
		this.InitializeComponent();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void System_Windows_Markup_IComponentConnector_Connect(int connectionId, object target)
	{
		int num = 35;
		bool flag3 = default;
		bool flag7 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag = default;
		bool flag6 = default;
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
						if (num2 == 42)
						{
							return;
						}
						goto end_IL_0014;
					case 3:
						if (!flag3)
						{
							num3 = 2;
							continue;
						}
						goto case 27;
					case 32:
						AhAHJNToJdw4emOYto3o.DwUTAOlWLtI(lstLiveLoad, c8pTW9iAwJ, AhAHJNToJdw4emOYto3o.F1NToFnR0my);
						num = 42;
						break;
					case 27:
						btnLibrary = (Button)target;
						num3 = 25;
						continue;
					case 17:
						flag3 = connectionId == 5;
						num3 = 3;
						continue;
					case 1:
						if (!flag7)
						{
							num3 = 18;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 33;
							}
							continue;
						}
						goto case 15;
					case 20:
						_contentLoaded = true;
						num3 = 27;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 28;
						}
						continue;
					case 25:
						return;
					case 15:
						lstLiveLoad = (DataGrid)target;
						num3 = 21;
						continue;
					case 12:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnAdd, WFKTlZ4Y3C, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 4;
						continue;
					case 6:
						flag4 = connectionId == 2;
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
						{
							num3 = 39;
						}
						continue;
					case 22:
						btnOK = (Button)target;
						num3 = 5;
						continue;
					case 24:
						flag5 = connectionId == 3;
						num3 = 10;
						continue;
					case 7:
						btnAdd = (Button)target;
						num3 = 26;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
						{
							num3 = 12;
						}
						continue;
					case 8:
						JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI((vLiveLoadManager)target, oKITFgx2iK, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
						num3 = 13;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 11;
						}
						continue;
					case 18:
						return;
					case 13:
						pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI((vLiveLoadManager)target, RMPTJqvxCq, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
						num3 = 30;
						continue;
					case 11:
						btnDelete = (Button)target;
						num3 = 18;
						continue;
					case 30:
						return;
					case 16:
						return;
					case 4:
						return;
					case 2:
					case 23:
						flag7 = connectionId == 6;
						num3 = 11;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 26:
						if (flag)
						{
							num = 22;
							break;
						}
						goto case 20;
					case 34:
						if (flag6)
						{
							num3 = 8;
							continue;
						}
						goto case 6;
					case 10:
						if (flag5)
						{
							num3 = 25;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num3 = 11;
							}
							continue;
						}
						goto case 14;
					case 19:
						return;
					case 35:
						flag6 = connectionId == 1;
						num3 = 34;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 29;
						}
						continue;
					case 21:
						VugYylTotuQ9EClXl9xJ.DwUTAOlWLtI(lstLiveLoad, GuOTP32yso, VugYylTotuQ9EClXl9xJ.lcuToqHYN4M);
						num3 = 32;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 37;
						}
						continue;
					case 9:
						btnEdit = (Button)target;
						num3 = 13;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 19;
						}
						continue;
					case 0:
						if (flag4)
						{
							num3 = 7;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num3 = 33;
							}
							continue;
						}
						goto case 24;
					case 29:
						if (flag2)
						{
							num3 = 9;
							continue;
						}
						goto case 17;
					case 5:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, kA1wAxT2Zi, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 39;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 16;
						}
						continue;
					case 31:
					case 33:
						flag = connectionId == 7;
						num3 = 26;
						continue;
					case 28:
						return;
					case 14:
						flag2 = connectionId == 4;
						num3 = 29;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 1023)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	void IComponentConnector.Connect(int connectionId, object target)
	{
		//ILSpy generated this explicit interface implementation from .override directive in System_Windows_Markup_IComponentConnector_Connect
		this.System_Windows_Markup_IComponentConnector_Connect(connectionId, target);
	}

	static vLiveLoadManager()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool nnxeM1TMsNnSXrprRmYv()
	{
		return EAB2FVTMfajo61DFnuyj == null;
	}

	internal static vLiveLoadManager enE2GrTMaZxaop5GPTnc()
	{
		return EAB2FVTMfajo61DFnuyj;
	}
}
