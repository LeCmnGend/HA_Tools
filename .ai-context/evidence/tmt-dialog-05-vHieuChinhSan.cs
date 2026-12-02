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
public class vHieuChinhSan : Window, IComponentConnector
{
	public vmHieuChinhSan DcHieuChinhSan;

	public vmMain DcMain;

	public int CurrentFunction;

	[AccessedThroughProperty("txtName")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBox _txtName;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnAdd")]
	[CompilerGenerated]
	private Button _btnAdd;

	[AccessedThroughProperty("btnEdit")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _btnEdit;

	[AccessedThroughProperty("btnDeleteStory")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Button _btnDeleteStory;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnMoveUp")]
	[CompilerGenerated]
	private Button _btnMoveUp;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnMoveDown")]
	private Button _btnMoveDown;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("dtViewListSlab")]
	private DataGrid _dtViewListSlab;

	[AccessedThroughProperty("btnOK")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Button _btnOK;

	[AccessedThroughProperty("btnCancel")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _btnCancel;

	private bool _contentLoaded;

	private static vHieuChinhSan IS6YeZTMu9w9bb9KI3pu;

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
			int num = 1;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						_txtName = value;
						num2 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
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
			int num = 6;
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
						case 8:
							if (button == null)
							{
								num3 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
								{
									num3 = 15;
								}
								continue;
							}
							goto case 0;
						case 5:
							button = _btnAdd;
							num3 = 3;
							continue;
						case 2:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 4;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
							{
								num3 = 6;
							}
							continue;
						case 1:
							return;
						case 3:
							if (button == null)
							{
								num3 = 9;
								continue;
							}
							goto case 2;
						case 4:
						case 9:
							goto end_IL_0010;
						case 6:
							routedEventHandler = bsPTCaKomM;
							num3 = 5;
							continue;
						case 7:
							return;
						case 0:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 7;
							continue;
						}
						switch (num2)
						{
						case 997:
							break;
						default:
							return;
						case 16:
							button = _btnAdd;
							num3 = 8;
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				_btnAdd = value;
				num = 16;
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
			int num = 9;
			RoutedEventHandler routedEventHandler = default;
			Button button = default;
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
								goto case 0;
							}
							return;
						case 9:
							routedEventHandler = vPrTbxXhna;
							num3 = 13;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
							break;
						case 5:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 7;
							}
							continue;
						case 3:
							if (button == null)
							{
								num3 = 6;
								continue;
							}
							break;
						case 2:
							if (button == null)
							{
								num3 = 8;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 5;
						case 6:
							return;
						case 1:
							button = _btnEdit;
							num3 = 3;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
							{
								num3 = 16;
							}
							continue;
						case 0:
						case 7:
							_btnEdit = value;
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 2;
							}
							continue;
						case 8:
							button = _btnEdit;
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
				itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
				num = 16;
			}
		}
	}

	internal virtual Button btnDeleteStory
	{
		[CompilerGenerated]
		get
		{
			return _btnDeleteStory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 5;
			RoutedEventHandler routedEventHandler = default;
			Button button = default;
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
								goto case 0;
							}
							return;
						case 5:
							routedEventHandler = CHNTBgm4it;
							num3 = 4;
							continue;
						case 8:
							button = _btnDeleteStory;
							num3 = 6;
							continue;
						case 1:
							if (button == null)
							{
								num3 = 7;
								continue;
							}
							goto case 2;
						case 2:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num3 = 7;
							}
							continue;
						case 0:
						case 7:
							_btnDeleteStory = value;
							num3 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
							{
								num3 = 13;
							}
							continue;
						case 6:
							if (button == null)
							{
								return;
							}
							num3 = 3;
							continue;
						case 3:
							break;
						case 4:
							button = _btnDeleteStory;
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
				itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
				num = 4;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
				{
					num = 15;
				}
			}
		}
	}

	internal virtual Button btnMoveUp
	{
		[CompilerGenerated]
		get
		{
			return _btnMoveUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 7;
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
								goto case 1;
							}
							button = _btnMoveUp;
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
							{
								num3 = 8;
							}
							continue;
						case 2:
							_btnMoveUp = value;
							num3 = 5;
							continue;
						case 1:
							if (button != null)
							{
								num = 4;
								break;
							}
							goto case 2;
						case 0:
							if (button != null)
							{
								num3 = 4;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
								{
									num3 = 3;
								}
								continue;
							}
							return;
						case 4:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 2;
							continue;
						case 7:
							routedEventHandler = ASFTKnPhK3;
							num = 12;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
							{
								num = 14;
							}
							break;
						case 6:
							return;
						case 3:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 10;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num3 = 6;
							}
							continue;
						case 5:
							button = _btnMoveUp;
							num3 = 12;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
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
	}

	internal virtual Button btnMoveDown
	{
		[CompilerGenerated]
		get
		{
			return _btnMoveDown;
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
								goto case 7;
							}
							button = _btnMoveDown;
							num3 = 5;
							continue;
						case 0:
							button = _btnMoveDown;
							num3 = 6;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num3 = 7;
							}
							continue;
						case 2:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 6;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
							{
								num3 = 3;
							}
							continue;
						case 1:
							routedEventHandler = OP6TpYt9JQ;
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num3 = 7;
							}
							continue;
						case 3:
						case 4:
							_btnMoveDown = value;
							num = 15;
							break;
						case 7:
							if (button == null)
							{
								num = 4;
								break;
							}
							goto case 2;
						case 5:
							if (button != null)
							{
								num3 = 8;
								continue;
							}
							return;
						case 8:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 6;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
							{
								num3 = 15;
							}
							continue;
						case 6:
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

	internal virtual DataGrid dtViewListSlab
	{
		[CompilerGenerated]
		get
		{
			return _dtViewListSlab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 8;
			DataGrid dataGrid = default;
			MouseButtonEventHandler mouseButtonEventHandler = default;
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
								goto case 3;
							}
							dataGrid = _dtViewListSlab;
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
							{
								num3 = 9;
							}
							continue;
						case 5:
							if (dataGrid == null)
							{
								num3 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto case 6;
						case 1:
							return;
						case 2:
							return;
						case 8:
							break;
						case 3:
						case 4:
							_dtViewListSlab = value;
							num3 = 7;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 13;
							}
							continue;
						case 6:
							VugYylTotuQ9EClXl9xJ.DwUTAOlWLtI(dataGrid, mouseButtonEventHandler, VugYylTotuQ9EClXl9xJ.lcuToqHYN4M);
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
							{
								num3 = 6;
							}
							continue;
						case 0:
							ai2pv8ToYnIHNucP9Ws4.DwUTAOlWLtI(dataGrid, mouseButtonEventHandler, ai2pv8ToYnIHNucP9Ws4.vPPTomwpaPa);
							num3 = 3;
							continue;
						case 7:
							dataGrid = _dtViewListSlab;
							num3 = 5;
							continue;
						case 9:
							if (dataGrid == null)
							{
								num3 = 6;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
								{
									num3 = 4;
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
				mouseButtonEventHandler = LPwT2gWQNc;
				num = 16;
			}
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
						num2 = 3;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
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

	internal virtual Button btnCancel
	{
		[CompilerGenerated]
		get
		{
			return _btnCancel;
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
						_btnCancel = value;
						num2 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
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

	public vHieuChinhSan()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 0;
		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
		{
			num = 6;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 10)
				{
					if (num2 == 990)
					{
						goto IL_004e;
					}
					goto case 0;
				}
				DcMain = vmMain.DcMain;
				num = 1;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
				{
					num = 10;
				}
				break;
			case 2:
				return;
			case 0:
				DcHieuChinhSan = vmHieuChinhSan.DcHieuChinhSan;
				num2 = 10;
				goto IL_004e;
			case 1:
				{
					InitializeComponent();
					num = 2;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
					{
						num = 1;
					}
					break;
				}
				IL_004e:
				num = num2;
				break;
			}
		}
	}

	private void emXTroXPjQ(object P_0, RoutedEventArgs P_1)
	{
		int num = 9;
		mol_SYS_Type.Slab slab2 = default;
		int currentFunction = default;
		int indSlabSelected2 = default;
		IEnumerator<mol_SYS_Type.VatLieuCauTaoSan> enumerator = default;
		mol_SYS_Type.Slab slab = default;
		int num5 = default;
		bool flag = default;
		mol_SYS_Type.VatLieuCauTaoSan current = default;
		int num7 = default;
		int indSlabSelected = default;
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
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						DcHieuChinhSan.ListVatLieuCauTao = slab2.ListVatLieuCauTao;
						num3 = 14;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						return;
					case 8:
						switch (currentFunction)
						{
						case 2:
							goto IL_00e1;
						case 1:
							goto IL_014b;
						case 0:
							goto IL_0415;
						}
						num = 4;
						break;
					case 15:
						slab2 = DcMain.ListSlab[indSlabSelected2];
						num3 = 3;
						continue;
					case 17:
						goto IL_00e1;
					case 12:
						num3 = 7;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 16;
						}
						continue;
					case 5:
						goto IL_014b;
					case 7:
						try
						{
							enumerator = slab.ListVatLieuCauTao.GetEnumerator();
							int num4 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 == 12)
									{
										goto case 1;
									}
									if (num5 == 992)
									{
										goto IL_019f;
									}
									goto case 3;
								case 1:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 3;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
									{
										num4 = 3;
									}
									break;
								case 2:
									DcHieuChinhSan.ListVatLieuCauTao.Add((mol_SYS_Type.VatLieuCauTaoSan)current.Copy());
									num5 = 12;
									goto IL_019f;
								case 4:
									current = enumerator.Current;
									num4 = 9;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
									{
										num4 = 2;
									}
									break;
								case 3:
									if (!flag)
									{
										num4 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
										{
											num4 = 0;
										}
										break;
									}
									goto case 4;
								case 0:
									return;
									IL_019f:
									num4 = num5;
									break;
								}
							}
						}
						finally
						{
							if (enumerator != null)
							{
								int num6 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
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
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num6 = 0;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
										{
											num6 = 1;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
					case 0:
						return;
					case 11:
						return;
					case 13:
						return;
					case 14:
						return;
					case 9:
						currentFunction = CurrentFunction;
						num3 = 8;
						continue;
					case 16:
						DcHieuChinhSan.ListVatLieuCauTao = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoSan>();
						num3 = 9;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 12;
						}
						continue;
					case 6:
						DcHieuChinhSan.ListVatLieuCauTao = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoSan>();
						num3 = 9;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 13;
						}
						continue;
					case 10:
						slab = DcMain.ListSlab[indSlabSelected];
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num3 = 14;
						}
						continue;
					case 1:
						goto IL_0415;
					case 3:
						DcHieuChinhSan.Name = slab2.Name;
						num = 24;
						break;
					case 2:
						{
							DcHieuChinhSan.Name = slab.Name;
							num3 = 16;
							continue;
						}
						IL_014b:
						indSlabSelected2 = DcMain.IndSlabSelected;
						num3 = 15;
						continue;
						IL_00e1:
						indSlabSelected = DcMain.IndSlabSelected;
						num3 = 10;
						continue;
						IL_0415:
						DcHieuChinhSan.Name = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888CBEC ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 6;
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

	private void T7hTk1ckpV(object P_0, KeyEventArgs P_1)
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
							goto end_IL_0014;
						}
						if (!flag)
						{
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
							{
								num3 = 8;
							}
							continue;
						}
						break;
					case 0:
						return;
					case 2:
						return;
					case 1:
						break;
					case 3:
						goto end_IL_0010;
					}
					MThT3dr5qn(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
					num3 = 2;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
					{
						num3 = 1;
					}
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
			flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
			num = 10;
		}
	}

	private void MThT3dr5qn(object P_0, RoutedEventArgs P_1)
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
				I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
				num2 = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void MwETuonuUH(object P_0, RoutedEventArgs P_1)
	{
		int num = 15;
		int currentFunction = default;
		IEnumerator<mol_SYS_Type.VatLieuCauTaoSan> enumerator3 = default;
		int num15 = default;
		mol_SYS_Type.Slab slab = default;
		mol_SYS_Type.VatLieuCauTaoSan current3 = default;
		bool flag8 = default;
		int num18 = default;
		IEnumerator<mol_SYS_Type.Slab> enumerator2 = default;
		int num11 = default;
		bool flag6 = default;
		mol_SYS_Type.Slab current2 = default;
		bool flag7 = default;
		int num13 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag5 = default;
		int indSlabSelected = default;
		IEnumerator<mol_SYS_Type.TaiQuyDoi> enumerator = default;
		int num6 = default;
		mol_SYS_Type.TaiQuyDoi current = default;
		bool flag2 = default;
		int num9 = default;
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
						if (num2 != 38)
						{
							if (num2 == 1019)
							{
								goto end_IL_0014;
							}
							goto case 16;
						}
						return;
					case 0:
					case 3:
					case 4:
					case 13:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 30;
						continue;
					case 29:
						switch (currentFunction)
						{
						case 1:
							goto IL_0531;
						case 0:
						case 2:
							goto IL_05ea;
						}
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 4;
						}
						continue;
					case 23:
						try
						{
							enumerator3 = DcHieuChinhSan.ListVatLieuCauTao.GetEnumerator();
							int num14 = 2;
							while (true)
							{
								switch (num14)
								{
								default:
									if (num15 == 12)
									{
										goto case 2;
									}
									if (num15 == 992)
									{
										goto IL_012d;
									}
									goto case 1;
								case 0:
								{
									slab.ListVatLieuCauTao.Add((mol_SYS_Type.VatLieuCauTaoSan)current3.Copy());
									int num16 = 0;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
									{
										num16 = 12;
									}
									num15 = num16;
									goto IL_012d;
								}
								case 2:
									flag8 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator3, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num14 = 4;
									continue;
								case 1:
									current3 = enumerator3.Current;
									num14 = 8;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
									{
										num14 = 0;
									}
									continue;
								case 4:
									if (!flag8)
									{
										num14 = 3;
										continue;
									}
									goto case 1;
								case 3:
									break;
									IL_012d:
									num14 = num15;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num17;
							if (enumerator3 == null)
							{
								num17 = 8;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
								{
									num17 = 0;
								}
								goto IL_0241;
							}
							goto IL_0265;
							IL_0241:
							while (true)
							{
								switch (num17)
								{
								default:
									if (num18 == 990)
									{
										goto IL_023d;
									}
									goto end_IL_0241;
								case 1:
									break;
								case 0:
									goto end_IL_0241;
								case 2:
									goto end_IL_0241;
								}
								goto IL_0265;
								IL_023d:
								num17 = num18;
								continue;
								end_IL_0241:
								break;
							}
							goto end_IL_0209;
							IL_0265:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator3, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num17 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num17 = 3;
							}
							goto IL_0241;
							end_IL_0209:;
						}
						goto case 20;
					case 24:
						currentFunction = CurrentFunction;
						num3 = 29;
						continue;
					case 22:
						try
						{
							enumerator2 = DcMain.ListSlab.GetEnumerator();
							int num10 = 7;
							while (true)
							{
								switch (num10)
								{
								default:
									switch (num11)
									{
									case 996:
										break;
									default:
										return;
									case 16:
										flag6 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(current2.Name, DcHieuChinhSan.Name, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num10 = 6;
										continue;
									}
									goto IL_030f;
								case 0:
									if (!flag7)
									{
										num10 = 5;
										continue;
									}
									goto case 1;
								case 3:
									return;
								case 6:
									if (flag6)
									{
										num10 = 8;
										continue;
									}
									goto case 4;
								case 4:
								case 7:
									flag7 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num10 = 11;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
									{
										num10 = 0;
									}
									continue;
								case 8:
									BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA2FA1 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b));
									num10 = 2;
									continue;
								case 2:
									iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtName, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
									num10 = 3;
									continue;
								case 1:
									current2 = enumerator2.Current;
									num11 = 16;
									goto IL_030f;
								case 5:
									break;
									IL_030f:
									num10 = num11;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator2 != null)
							{
								int num12 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
								{
									num12 = 7;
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
										break;
									case 1:
										goto end_IL_04a9;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num12 = 4;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
									{
										num12 = 1;
									}
									continue;
									end_IL_04a9:
									break;
								}
							}
						}
						goto case 21;
					case 14:
						if (!flag4)
						{
							num3 = 28;
							continue;
						}
						goto case 16;
					case 8:
					case 28:
						flag3 = DcHieuChinhSan.ListVatLieuCauTao.Count == 0;
						num = 27;
						break;
					case 12:
						goto IL_0531;
					case 10:
						if (flag5)
						{
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 0;
					case 9:
						slab.ListVatLieuCauTao = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoSan>();
						num3 = 32;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 7;
						}
						continue;
					case 18:
						slab = DcMain.ListSlab[indSlabSelected];
						num = 25;
						break;
					case 26:
						iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtName, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
						num3 = 11;
						continue;
					case 17:
						goto IL_05ea;
					case 11:
						return;
					case 15:
						flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(DcHieuChinhSan.Name, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 14;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 19;
						}
						continue;
					case 19:
						BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E029CF ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105));
						num = 38;
						break;
					case 21:
					case 31:
						DcMain.ListSlab.Add(new mol_SYS_Type.Slab(DcHieuChinhSan.Name, DcHieuChinhSan.ListVatLieuCauTao));
						num3 = 13;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 21;
						}
						continue;
					case 7:
						num = 23;
						break;
					case 30:
						return;
					case 27:
						if (flag3)
						{
							num3 = 19;
							continue;
						}
						goto case 24;
					case 5:
						num4 = ((vmMain.DcMain.ListTaiQuyDoi.Count > 0) ? 1 : 0);
						goto IL_0a14;
					case 16:
						BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBCA1A ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27));
						num3 = 26;
						continue;
					case 2:
						try
						{
							enumerator = vmMain.DcMain.ListTaiQuyDoi.GetEnumerator();
							int num5 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
							{
								num5 = 1;
							}
							while (true)
							{
								switch (num5)
								{
								case 0:
									goto end_IL_07cc;
								default:
									if (num6 == 12 || num6 != 992)
									{
										break;
									}
									goto IL_07c8;
								case 3:
								{
									current.ReCalculate();
									int num7 = 7;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
									{
										num7 = 12;
									}
									num6 = num7;
									goto IL_07c8;
								}
								case 2:
									current = enumerator.Current;
									num5 = 3;
									continue;
								case 4:
									if (!flag2)
									{
										num5 = 0;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
										{
											num5 = 1;
										}
										continue;
									}
									goto case 2;
								case 1:
									break;
									IL_07c8:
									num5 = num6;
									continue;
								}
								flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num5 = 4;
								continue;
								end_IL_07cc:
								break;
							}
						}
						finally
						{
							int num8;
							if (enumerator == null)
							{
								num8 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
								{
									num8 = 8;
								}
								goto IL_08e0;
							}
							goto IL_0904;
							IL_08e0:
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 990)
									{
										goto IL_08dc;
									}
									goto end_IL_08e0;
								case 2:
									break;
								case 1:
									goto end_IL_08e0;
								case 0:
									goto end_IL_08e0;
								}
								goto IL_0904;
								IL_08dc:
								num8 = num9;
								continue;
								end_IL_08e0:
								break;
							}
							goto end_IL_08a8;
							IL_0904:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num8 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
							{
								num8 = 0;
							}
							goto IL_08e0;
							end_IL_08a8:;
						}
						goto case 0;
					case 6:
						if (flag)
						{
							num3 = 22;
							continue;
						}
						goto case 1;
					case 1:
						DcMain.ListSlab = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.Slab>();
						num3 = 31;
						continue;
					case 25:
						slab.Name = bkCItZToukML3dOVjax4.DwUTAOlWLtI(DcHieuChinhSan.Name, bkCItZToukML3dOVjax4.xQtToCFxBS8);
						num3 = 9;
						continue;
					case 20:
						{
							if (vmMain.DcMain.ListTaiQuyDoi != null)
							{
								num3 = 5;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
								{
									num3 = 34;
								}
								continue;
							}
							num4 = 0;
							goto IL_0a14;
						}
						IL_0531:
						indSlabSelected = DcMain.IndSlabSelected;
						num3 = 18;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 32;
						}
						continue;
						IL_0a14:
						flag5 = (byte)num4 != 0;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 10;
						}
						continue;
						IL_05ea:
						flag = DcMain.ListSlab != null;
						num3 = 6;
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

	private void bsPTCaKomM(object P_0, RoutedEventArgs P_1)
	{
		int num = 3;
		vLopCauTaoSan vLopCauTaoSan2 = default;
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
						tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(vLopCauTaoSan2.btnOK, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x271C94B ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						UA5WxCToBWDJVPhFsPdj.DwUTAOlWLtI(vLopCauTaoSan2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9B01B1 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), UA5WxCToBWDJVPhFsPdj.Kq9TobDTqJV);
						num3 = 4;
						continue;
					case 0:
						return;
					case 4:
						break;
					case 3:
						vLopCauTaoSan2 = new vLopCauTaoSan();
						num3 = 2;
						continue;
					case 1:
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vLopCauTaoSan2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 6;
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
			vLopCauTaoSan2.CurrentFunction = 0;
			num = 11;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
			{
				num = 6;
			}
		}
	}

	private void CHNTBgm4it(object P_0, RoutedEventArgs P_1)
	{
		int num = 8;
		IEnumerator enumerator2 = default;
		int num10 = default;
		List<mol_SYS_Type.VatLieuCauTaoSan> list = default;
		object obj = default;
		bool flag4 = default;
		int num12 = default;
		bool flag2 = default;
		bool flag = default;
		MessageBoxResult messageBoxResult = default;
		List<mol_SYS_Type.VatLieuCauTaoSan>.Enumerator enumerator = default;
		int num6 = default;
		bool flag3 = default;
		mol_SYS_Type.VatLieuCauTaoSan current = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						try
						{
							enumerator2 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(dtViewListSlab, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num9 = 4;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num9 = 0;
							}
							while (true)
							{
								switch (num9)
								{
								default:
									if (num10 != 12)
									{
										if (num10 != 992)
										{
											break;
										}
										goto IL_00f5;
									}
									list.Add((mol_SYS_Type.VatLieuCauTaoSan)obj);
									num9 = 3;
									continue;
								case 1:
									if (!flag4)
									{
										num9 = 2;
										continue;
									}
									goto case 4;
								case 0:
								case 3:
									break;
								case 4:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num10 = 12;
									goto IL_00f5;
								case 2:
									goto end_IL_00f9;
									IL_00f5:
									num9 = num10;
									continue;
								}
								flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num9 = 4;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
								{
									num9 = 1;
								}
								continue;
								end_IL_00f9:
								break;
							}
						}
						finally
						{
							if (enumerator2 is IDisposable)
							{
								int num11 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
								{
									num11 = 7;
								}
								while (true)
								{
									switch (num11)
									{
									default:
										if (num12 == 989)
										{
											num11 = num12;
											continue;
										}
										break;
									case 0:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num11 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
										{
											num11 = 2;
										}
										continue;
									case 1:
										break;
									}
									break;
								}
							}
						}
						goto case 4;
					case 0:
						return;
					case 2:
						return;
					case 10:
						return;
					case 4:
						num = 3;
						break;
					case 5:
						list = new List<mol_SYS_Type.VatLieuCauTaoSan>();
						num = 17;
						break;
					case 7:
						if (flag2)
						{
							num3 = 9;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 8:
						flag2 = skoGuUToihe0fmpI8TeR.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(dtViewListSlab, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), skoGuUToihe0fmpI8TeR.qPVTorHmF2j) == 0;
						num3 = 7;
						continue;
					case 9:
						flag = messageBoxResult == MessageBoxResult.Yes;
						num3 = 6;
						continue;
					case 1:
						messageBoxResult = BqkURAMo8JWFFFqJQH.ghaUS24Oh(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EAE3F7 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb));
						num = 9;
						break;
					case 3:
						try
						{
							enumerator = list.GetEnumerator();
							int num4 = 2;
							while (true)
							{
								switch (num4)
								{
								case 1:
									return;
								default:
									if (num6 == 12)
									{
										goto case 2;
									}
									if (num6 == 992)
									{
										goto IL_02e4;
									}
									goto case 0;
								case 2:
									flag3 = enumerator.MoveNext();
									num4 = 3;
									break;
								case 4:
									current = enumerator.Current;
									num4 = 0;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
									{
										num4 = 4;
									}
									break;
								case 3:
									if (!flag3)
									{
										num4 = 1;
										break;
									}
									goto case 4;
								case 0:
									{
										DcHieuChinhSan.ListVatLieuCauTao.Remove(current);
										int num5 = 6;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
										{
											num5 = 12;
										}
										num6 = num5;
										goto IL_02e4;
									}
									IL_02e4:
									num4 = num6;
									break;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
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
					case 6:
						if (!flag)
						{
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 5;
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

	private void vPrTbxXhna(object P_0, RoutedEventArgs P_1)
	{
		int num = 8;
		vLopCauTaoSan vLopCauTaoSan2 = default;
		bool flag2 = default;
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
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						vLopCauTaoSan2.CurrentFunction = 1;
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
						flag2 = cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(dtViewListSlab, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) < 0;
						num3 = 7;
						continue;
					case 1:
						return;
					case 4:
						return;
					case 10:
						return;
					case 7:
						if (flag2)
						{
							return;
						}
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 12;
						}
						continue;
					case 3:
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vLopCauTaoSan2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 18;
						}
						continue;
					case 9:
						vLopCauTaoSan2 = new vLopCauTaoSan();
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
						tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(vLopCauTaoSan2.btnOK, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F4CE7 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
						num3 = 3;
						continue;
					case 6:
						break;
					case 0:
					case 5:
						flag = DcHieuChinhSan.IndSelectedVatLieu > -1;
						num3 = 15;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 11;
						}
						continue;
					case 11:
						if (!flag)
						{
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 9;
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
			UA5WxCToBWDJVPhFsPdj.DwUTAOlWLtI(vLopCauTaoSan2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B57502 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), UA5WxCToBWDJVPhFsPdj.Kq9TobDTqJV);
			num = 18;
		}
	}

	private void LPwT2gWQNc(object P_0, MouseButtonEventArgs P_1)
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
					vPrTbxXhna(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
					num2 = 3;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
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

	private void ASFTKnPhK3(object P_0, RoutedEventArgs P_1)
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
					default:
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						DcHieuChinhSan.ListVatLieuCauTao.Move(DcHieuChinhSan.IndSelectedVatLieu, checked(DcHieuChinhSan.IndSelectedVatLieu - 1));
						num3 = 2;
						continue;
					case 0:
						break;
					case 1:
						flag = cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(dtViewListSlab, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) > 0;
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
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
			if (flag)
			{
				num = 9;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
				{
					num = 1;
				}
				continue;
			}
			break;
		}
	}

	private void OP6TpYt9JQ(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		checked
		{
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
						case 2:
							return;
						case 0:
							if (!flag)
							{
								return;
							}
							goto end_IL_0010;
						case 1:
							flag = (cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(dtViewListSlab, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) > -1) & (cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(dtViewListSlab, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) < DcHieuChinhSan.ListVatLieuCauTao.Count - 1);
							num3 = 4;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						switch (num2)
						{
						case 990:
							break;
						default:
							return;
						case 9:
							DcHieuChinhSan.ListVatLieuCauTao.Move(DcHieuChinhSan.IndSelectedVatLieu, DcHieuChinhSan.IndSelectedVatLieu + 1);
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
							{
								num3 = 7;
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
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		int num = 1;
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
							goto IL_0043;
						}
						goto case 2;
					case 0:
						if (contentLoaded)
						{
							return;
						}
						goto end_IL_0010;
					case 4:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 5;
						continue;
					case 2:
						_contentLoaded = true;
						num3 = 3;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 13;
						}
						continue;
					case 6:
						return;
					case 3:
						uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE99776 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), UriKind.Relative);
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						break;
					case 5:
						return;
					}
					goto IL_011b;
					IL_0043:
					if (num2 == 994)
					{
						break;
					}
					goto IL_011b;
					IL_011b:
					contentLoaded = _contentLoaded;
					num3 = 12;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
					{
						num3 = 0;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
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
		int num = 26;
		bool flag7 = default;
		bool flag4 = default;
		bool flag9 = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag8 = default;
		bool flag10 = default;
		bool flag = default;
		bool flag5 = default;
		bool flag6 = default;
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
						if (num2 != 56)
						{
							if (num2 == 1037)
							{
								goto end_IL_0014;
							}
							goto case 35;
						}
						return;
					case 35:
					case 43:
						flag7 = connectionId == 2;
						num = 19;
						break;
					case 14:
						return;
					case 22:
						if (!flag4)
						{
							num3 = 36;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 37;
							}
							continue;
						}
						goto case 32;
					case 38:
						pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI((vHieuChinhSan)target, emXTroXPjQ, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
						num3 = 30;
						continue;
					case 2:
					case 41:
						flag9 = connectionId == 7;
						num3 = 5;
						continue;
					case 28:
						btnDeleteStory = (Button)target;
						num3 = 36;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 6;
						}
						continue;
					case 12:
					case 34:
						flag2 = connectionId == 3;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 26;
						}
						continue;
					case 16:
					case 36:
						flag3 = connectionId == 10;
						num = 44;
						break;
					case 6:
						return;
					case 10:
						return;
					case 11:
						return;
					case 13:
						return;
					case 24:
						return;
					case 27:
						return;
					case 30:
						return;
					case 45:
						return;
					case 46:
						return;
					case 47:
						flag8 = connectionId == 5;
						num3 = 4;
						continue;
					case 44:
						if (!flag3)
						{
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 40;
							}
							continue;
						}
						goto case 0;
					case 15:
						flag4 = connectionId == 9;
						num3 = 22;
						continue;
					case 33:
						flag10 = connectionId == 8;
						num3 = 49;
						continue;
					case 29:
						btnEdit = (Button)target;
						num = 27;
						break;
					case 25:
						if (!flag)
						{
							num3 = 43;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
							{
								num3 = 46;
							}
							continue;
						}
						goto case 42;
					case 18:
						btnMoveUp = (Button)target;
						num3 = 11;
						continue;
					case 48:
						btnAdd = (Button)target;
						num3 = 24;
						continue;
					case 32:
						btnOK = (Button)target;
						num3 = 8;
						continue;
					case 49:
						if (flag10)
						{
							num3 = 31;
							continue;
						}
						goto case 15;
					case 0:
						btnCancel = (Button)target;
						num = 9;
						break;
					case 3:
						txtName = (TextBox)target;
						num = 13;
						break;
					case 23:
						if (!flag5)
						{
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
							{
								num3 = 52;
							}
							continue;
						}
						goto case 18;
					case 5:
						if (flag9)
						{
							num3 = 21;
							continue;
						}
						goto case 33;
					case 8:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, MwETuonuUH, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num = 56;
						break;
					case 4:
						if (!flag8)
						{
							num = 17;
							break;
						}
						goto case 28;
					case 37:
					case 40:
						_contentLoaded = true;
						num3 = 46;
						continue;
					case 7:
						flag6 = connectionId == 4;
						num3 = 20;
						continue;
					case 9:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnCancel, MThT3dr5qn, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 45;
						continue;
					case 19:
						if (!flag7)
						{
							num3 = 12;
							continue;
						}
						goto case 3;
					case 20:
						if (flag6)
						{
							num3 = 29;
							continue;
						}
						goto case 47;
					case 42:
						JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI((vHieuChinhSan)target, T7hTk1ckpV, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
						num3 = 38;
						continue;
					case 17:
					case 39:
						flag5 = connectionId == 6;
						num3 = 23;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 8;
						}
						continue;
					case 1:
						if (flag2)
						{
							num3 = 32;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 48;
							}
							continue;
						}
						goto case 7;
					case 31:
						dtViewListSlab = (DataGrid)target;
						num3 = 14;
						continue;
					case 21:
						btnMoveDown = (Button)target;
						num3 = 10;
						continue;
					case 26:
						flag = connectionId == 1;
						num3 = 25;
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

	void IComponentConnector.Connect(int connectionId, object target)
	{
		//ILSpy generated this explicit interface implementation from .override directive in System_Windows_Markup_IComponentConnector_Connect
		this.System_Windows_Markup_IComponentConnector_Connect(connectionId, target);
	}

	static vHieuChinhSan()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool EU37gSTMCur7MthNUdLw()
	{
		return IS6YeZTMu9w9bb9KI3pu == null;
	}

	internal static vHieuChinhSan ymrOpHTMBfchdyAhT66v()
	{
		return IS6YeZTMu9w9bb9KI3pu;
	}
}
