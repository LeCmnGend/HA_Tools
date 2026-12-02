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
public class vHieuChinhTuong : Window, IComponentConnector
{
	public vmHieuChinhTuong DcHieuChinhTuong;

	public vmMain DcMain;

	public int CurrentFunction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnEdit")]
	private Button _btnEdit;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnDeleteStory")]
	private Button _btnDeleteStory;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnMoveUp")]
	[CompilerGenerated]
	private Button _btnMoveUp;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnMoveDown")]
	private Button _btnMoveDown;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("dtViewMaterial")]
	private DataGrid _dtViewMaterial;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	private bool _contentLoaded;

	internal static vHieuChinhTuong GqBUGgTM0DdH5Dwmr8yH;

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
						num2 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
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
			int num = 2;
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
								goto case 5;
							}
							button = _btnAdd;
							num3 = 9;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 6;
							}
							continue;
						case 0:
							return;
						case 2:
							routedEventHandler = mLmTsZVh7Z;
							num3 = 5;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num3 = 1;
							}
							continue;
						case 8:
							if (button != null)
							{
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
								{
									num3 = 3;
								}
								continue;
							}
							break;
						case 4:
							return;
						case 7:
							break;
						case 1:
							button = _btnAdd;
							num3 = 8;
							continue;
						case 5:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 12;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
							{
								num3 = 4;
							}
							continue;
						case 6:
							if (button == null)
							{
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
								{
									num3 = 14;
								}
								continue;
							}
							goto case 5;
						case 3:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 7;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
							{
								num3 = 15;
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
				_btnAdd = value;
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
								goto case 4;
							}
							button = _btnEdit;
							num3 = 2;
							continue;
						case 2:
							if (button != null)
							{
								num3 = 7;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
								{
									num3 = 7;
								}
								continue;
							}
							return;
						case 6:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 15;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
							{
								num3 = 1;
							}
							continue;
						case 8:
							return;
						case 7:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 8;
							continue;
						case 3:
							if (button == null)
							{
								num3 = 10;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 6;
						case 0:
						case 1:
							break;
						case 5:
							routedEventHandler = DkITeRYurm;
							num3 = 4;
							continue;
						case 4:
							button = _btnEdit;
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
				_btnEdit = value;
				num = 13;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
				{
					num = 15;
				}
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
			int num = 2;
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
								goto end_IL_0014;
							}
							if (button != null)
							{
								num3 = 7;
								continue;
							}
							goto case 0;
						case 1:
							button = _btnDeleteStory;
							num = 11;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num = 15;
							}
							break;
						case 4:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num = 5;
							break;
						case 5:
							return;
						case 8:
							return;
						case 2:
							routedEventHandler = UwMTMJWNZp;
							num3 = 1;
							continue;
						case 3:
							button = _btnDeleteStory;
							num3 = 6;
							continue;
						case 0:
							_btnDeleteStory = value;
							num3 = 11;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num3 = 3;
							}
							continue;
						case 6:
							if (button == null)
							{
								num3 = 8;
								continue;
							}
							goto case 4;
						case 7:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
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
					if (num2 != 996)
					{
						return;
					}
					continue;
					end_IL_0010:
					break;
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
			int num = 3;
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
							switch (num2)
							{
							case 997:
								goto end_IL_0014;
							case 16:
								return;
							}
							goto end_IL_0010;
						case 3:
							routedEventHandler = bXJTvGRB9C;
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num3 = 15;
							}
							continue;
						case 6:
							if (button == null)
							{
								num3 = 5;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
								{
									num3 = 7;
								}
								continue;
							}
							goto case 5;
						case 1:
						case 7:
							_btnMoveUp = value;
							num3 = 8;
							continue;
						case 9:
							goto end_IL_0010;
						case 0:
							return;
						case 2:
							button = _btnMoveUp;
							num3 = 6;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
							{
								num3 = 0;
							}
							continue;
						case 4:
							if (button == null)
							{
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto end_IL_0010;
						case 8:
							button = _btnMoveUp;
							num3 = 4;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num3 = 9;
							}
							continue;
						case 5:
							{
								XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
								num3 = 6;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							end_IL_0014:
							break;
						}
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
			int num = 2;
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
							if (num2 == 16)
							{
								return;
							}
							goto end_IL_0014;
						case 3:
							if (button == null)
							{
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
								{
									num3 = 3;
								}
								continue;
							}
							break;
						case 0:
							return;
						case 5:
							break;
						case 4:
						case 8:
							_btnMoveDown = value;
							num3 = 6;
							continue;
						case 7:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 7;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 4;
							}
							continue;
						case 6:
							button = _btnMoveDown;
							num3 = 3;
							continue;
						case 1:
							button = _btnMoveDown;
							num3 = 9;
							continue;
						case 9:
							if (button == null)
							{
								num3 = 8;
								continue;
							}
							goto case 7;
						case 2:
							routedEventHandler = vCNTgoUk2T;
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 9;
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
				itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
				num = 16;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
				{
					num = 13;
				}
			}
		}
	}

	internal virtual DataGrid dtViewMaterial
	{
		[CompilerGenerated]
		get
		{
			return _dtViewMaterial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 2;
			DataGrid dataGrid = default;
			KeyEventHandler keyEventHandler = default;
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
							if (num2 != 19)
							{
								if (num2 == 1000)
								{
									goto end_IL_0014;
								}
								goto case 9;
							}
							JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI(dataGrid, keyEventHandler, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
							num3 = 6;
							continue;
						case 0:
							return;
						case 9:
							bro5heTogGLns9SnegSt.DwUTAOlWLtI(dataGrid, keyEventHandler, bro5heTogGLns9SnegSt.J5WTodHBZlU);
							num3 = 7;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
							{
								num3 = 6;
							}
							continue;
						case 6:
							return;
						case 4:
							ai2pv8ToYnIHNucP9Ws4.DwUTAOlWLtI(dataGrid, mouseButtonEventHandler, ai2pv8ToYnIHNucP9Ws4.vPPTomwpaPa);
							num3 = 9;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
							{
								num3 = 11;
							}
							continue;
						case 1:
							keyEventHandler = oSJT8bfOUr;
							num3 = 10;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 16;
							}
							continue;
						case 10:
							dataGrid = _dtViewMaterial;
							num3 = 8;
							continue;
						case 12:
							if (dataGrid == null)
							{
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
								{
									num3 = 10;
								}
								continue;
							}
							break;
						case 11:
							break;
						case 8:
							if (dataGrid == null)
							{
								num3 = 3;
								continue;
							}
							goto case 4;
						case 3:
						case 7:
							_dtViewMaterial = value;
							num3 = 5;
							continue;
						case 2:
							mouseButtonEventHandler = xO8TdOBq47;
							num3 = 1;
							continue;
						case 5:
							dataGrid = _dtViewMaterial;
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
							{
								num3 = 12;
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
				VugYylTotuQ9EClXl9xJ.DwUTAOlWLtI(dataGrid, mouseButtonEventHandler, VugYylTotuQ9EClXl9xJ.lcuToqHYN4M);
				num = 1;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
				{
					num = 19;
				}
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
					case 1:
						_btnOK = value;
						num2 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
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
					_btnCancel = value;
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public vHieuChinhTuong()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 2;
		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
		{
			num = 2;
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
						goto IL_004e;
					}
					goto case 2;
				}
				return;
			case 1:
			{
				InitializeComponent();
				int num2 = 9;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
				{
					num2 = 10;
				}
				num3 = num2;
				goto IL_004e;
			}
			case 2:
				DcHieuChinhTuong = vmHieuChinhTuong.DcHieuChinhTuong;
				num = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
				{
					num = 7;
				}
				break;
			case 0:
				{
					DcMain = vmMain.DcMain;
					num = 1;
					break;
				}
				IL_004e:
				num = num3;
				break;
			}
		}
	}

	private void fBZTtImpWw(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		mol_SYS_Type.Wall wall2 = default;
		int indWallSelected = default;
		int currentFunction = default;
		mol_SYS_Type.Wall wall = default;
		int indWallSelected2 = default;
		IEnumerator<mol_SYS_Type.VatLieuCauTaoTuong> enumerator = default;
		int num5 = default;
		mol_SYS_Type.VatLieuCauTaoTuong current = default;
		bool flag = default;
		int num7 = default;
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
							goto case 12;
						}
						return;
					case 10:
						wall2 = DcMain.ListWall[indWallSelected];
						num = 16;
						break;
					case 1:
						switch (currentFunction)
						{
						case 1:
							goto IL_00ed;
						case 2:
							goto IL_01a3;
						case 0:
							goto IL_01f1;
						}
						num3 = 15;
						continue;
					case 3:
						DcHieuChinhTuong.ListVatLieuCauTao = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoTuong>();
						num3 = 11;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 24;
						}
						continue;
					case 0:
						goto IL_00ed;
					case 16:
						DcHieuChinhTuong.Name = wall2.Name;
						num = 6;
						break;
					case 4:
						wall = DcMain.ListWall[indWallSelected2];
						num3 = 14;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 12;
						}
						continue;
					case 14:
						DcHieuChinhTuong.ListVatLieuCauTao = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoTuong>();
						num3 = 9;
						continue;
					case 15:
						return;
					case 17:
						goto IL_01a3;
					case 2:
						currentFunction = CurrentFunction;
						num3 = 19;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						return;
					case 11:
						return;
					case 13:
						return;
					case 9:
						num3 = 5;
						continue;
					case 8:
						goto IL_01f1;
					case 12:
						DcHieuChinhTuong.Name = wall.Name;
						num3 = 14;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						DcHieuChinhTuong.ListVatLieuCauTao = wall2.ListVatLieuCauTao;
						num = 24;
						break;
					case 5:
						{
							try
							{
								enumerator = wall.ListVatLieuCauTao.GetEnumerator();
								int num4 = 4;
								while (true)
								{
									switch (num4)
									{
									case 2:
										return;
									default:
										switch (num5)
										{
										default:
											return;
										case 992:
											break;
										case 12:
											DcHieuChinhTuong.ListVatLieuCauTao.Add((mol_SYS_Type.VatLieuCauTaoTuong)current.Copy());
											num4 = 3;
											goto end_IL_02da;
										}
										goto IL_02d6;
									case 3:
									case 4:
										flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num4 = 6;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
										{
											num4 = 0;
										}
										break;
									case 1:
										current = enumerator.Current;
										num5 = 12;
										goto IL_02d6;
									case 0:
										{
											if (!flag)
											{
												num4 = 10;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
												{
													num4 = 2;
												}
												break;
											}
											goto case 1;
										}
										IL_02d6:
										num4 = num5;
										break;
										end_IL_02da:
										break;
									}
								}
							}
							finally
							{
								int num6;
								if (enumerator == null)
								{
									num6 = 2;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
									{
										num6 = 2;
									}
									goto IL_0403;
								}
								goto IL_044b;
								IL_0403:
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 990)
										{
											goto IL_03ff;
										}
										goto end_IL_0403;
									case 2:
										goto end_IL_0403;
									case 1:
										break;
									case 0:
										goto end_IL_0403;
									}
									goto IL_044b;
									IL_03ff:
									num6 = num7;
									continue;
									end_IL_0403:
									break;
								}
								goto end_IL_03cb;
								IL_044b:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num6 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
								{
									num6 = 0;
								}
								goto IL_0403;
								end_IL_03cb:;
							}
						}
						IL_00ed:
						indWallSelected = DcMain.IndWallSelected;
						num3 = 10;
						continue;
						IL_01f1:
						DcHieuChinhTuong.Name = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE5055 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808);
						num3 = 15;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 3;
						}
						continue;
						IL_01a3:
						indWallSelected2 = DcMain.IndWallSelected;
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

	private void gWRTqd2JOM(object P_0, RoutedEventArgs P_1)
	{
		int num = 21;
		int currentFunction = default;
		bool flag = default;
		bool flag2 = default;
		mol_SYS_Type.Wall wall = default;
		bool flag5 = default;
		IEnumerator<mol_SYS_Type.Wall> enumerator = default;
		int num6 = default;
		bool flag4 = default;
		mol_SYS_Type.Wall current = default;
		bool flag3 = default;
		int num8 = default;
		int indWallSelected = default;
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
						if (num2 != 33)
						{
							if (num2 == 1014)
							{
								goto end_IL_0014;
							}
							goto case 15;
						}
						return;
					case 8:
						return;
					case 11:
						return;
					case 13:
					case 24:
						currentFunction = CurrentFunction;
						num3 = 6;
						continue;
					case 0:
						flag = DcMain.ListWall != null;
						num3 = 10;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 6;
						}
						continue;
					case 1:
						BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x29970BE7 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc));
						num3 = 33;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num3 = 9;
						}
						continue;
					case 9:
						iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtName, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
						num = 33;
						break;
					case 12:
						BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EEEAF ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c));
						num3 = 8;
						continue;
					case 21:
						flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(DcHieuChinhTuong.Name, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 20;
						continue;
					case 3:
						wall.ListVatLieuCauTao = DcHieuChinhTuong.ListVatLieuCauTao;
						num3 = 18;
						continue;
					case 15:
					case 19:
						flag5 = DcHieuChinhTuong.ListVatLieuCauTao.Count == 0;
						num3 = 22;
						continue;
					case 22:
						if (!flag5)
						{
							num3 = 13;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
							{
								num3 = 17;
							}
							continue;
						}
						goto case 12;
					case 25:
						DcMain.ListWall = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.Wall>();
						num3 = 23;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 32;
						}
						continue;
					case 14:
						wall.Name = DcHieuChinhTuong.Name;
						num3 = 3;
						continue;
					case 6:
						switch (currentFunction)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_02cc;
						case 1:
							goto IL_0559;
						}
						goto case 0;
					case 17:
						try
						{
							enumerator = DcMain.ListWall.GetEnumerator();
							int num4 = 3;
							while (true)
							{
								switch (num4)
								{
								case 1:
									goto end_IL_0305;
								default:
									if (num6 == 17)
									{
										return;
									}
									if (num6 == 997)
									{
										goto IL_0301;
									}
									goto case 2;
								case 3:
								case 4:
								case 9:
									flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 9;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
									{
										num4 = 2;
									}
									continue;
								case 7:
									current = enumerator.Current;
									num4 = 8;
									continue;
								case 8:
									flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(current.Name, DcHieuChinhTuong.Name, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 5;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
									{
										num4 = 7;
									}
									continue;
								case 0:
								{
									iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtName, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
									int num5 = 17;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
									{
										num5 = 3;
									}
									num6 = num5;
									goto IL_0301;
								}
								case 2:
									if (!flag4)
									{
										num4 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
										{
											num4 = 3;
										}
										continue;
									}
									goto case 7;
								case 5:
									if (!flag3)
									{
										num4 = 4;
										continue;
									}
									break;
								case 6:
									break;
									IL_0301:
									num4 = num6;
									continue;
								}
								BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0E675 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379));
								num4 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
								{
									num4 = 1;
								}
								continue;
								end_IL_0305:
								break;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								int num7 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
								{
									num7 = 0;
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
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num7 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
										{
											num7 = 0;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 5;
					case 4:
						goto IL_0559;
					case 20:
						if (!flag2)
						{
							num3 = 19;
							continue;
						}
						goto case 1;
					case 10:
						if (flag)
						{
							num3 = 17;
							continue;
						}
						goto case 25;
					case 5:
					case 23:
						DcMain.ListWall.Add(new mol_SYS_Type.Wall(DcHieuChinhTuong.Name, DcHieuChinhTuong.ListVatLieuCauTao));
						num3 = 26;
						continue;
					case 2:
					case 7:
					case 18:
					case 26:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 11;
						continue;
					case 16:
						{
							wall = DcMain.ListWall[indWallSelected];
							num3 = 33;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
							{
								num3 = 14;
							}
							continue;
						}
						IL_0559:
						indWallSelected = DcMain.IndWallSelected;
						num3 = 16;
						continue;
						IL_02cc:
						num = 2;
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

	private void iJ7TfHboNM(object P_0, RoutedEventArgs P_1)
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
					I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
					{
						num2 = 3;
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

	private void mLmTsZVh7Z(object P_0, RoutedEventArgs P_1)
	{
		int num = 4;
		vLopCauTaoTuong vLopCauTaoTuong2 = default;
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
						UA5WxCToBWDJVPhFsPdj.DwUTAOlWLtI(vLopCauTaoTuong2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B99A46 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), UA5WxCToBWDJVPhFsPdj.Kq9TobDTqJV);
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						return;
					case 4:
						break;
					case 2:
						tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(vLopCauTaoTuong2.btnOK, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755BB538 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 7;
						}
						continue;
					case 0:
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vLopCauTaoTuong2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 3;
						continue;
					case 1:
						vLopCauTaoTuong2.CurrentFunction = 0;
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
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
			vLopCauTaoTuong2 = new vLopCauTaoTuong();
			num = 11;
		}
	}

	private void OrnTawTwbo(object P_0, KeyEventArgs P_1)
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
							goto case 1;
						}
						return;
					case 1:
						iJ7TfHboNM(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
						num = 10;
						break;
					case 0:
						return;
					case 3:
						flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
						num = 2;
						break;
					case 2:
						if (!flag)
						{
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 2;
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
		}
	}

	private void DkITeRYurm(object P_0, RoutedEventArgs P_1)
	{
		int num = 7;
		vLopCauTaoTuong vLopCauTaoTuong2 = default;
		bool flag = default;
		bool flag2 = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 12;
						}
						num4 = 1;
						goto IL_023c;
					case 2:
						UA5WxCToBWDJVPhFsPdj.DwUTAOlWLtI(vLopCauTaoTuong2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBCDE0 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), UA5WxCToBWDJVPhFsPdj.Kq9TobDTqJV);
						num3 = 15;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 8;
						}
						continue;
					case 6:
						vLopCauTaoTuong2 = new vLopCauTaoTuong();
						num = 2;
						break;
					case 11:
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vLopCauTaoTuong2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 4;
						continue;
					case 12:
						tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(vLopCauTaoTuong2.btnOK, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1798440319 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
						num3 = 11;
						continue;
					case 1:
						return;
					case 0:
					case 9:
						flag = DcHieuChinhTuong.IndSelectedVatLieu > -1;
						num3 = 10;
						continue;
					case 3:
						num4 = ((DcHieuChinhTuong.ListVatLieuCauTao.Count == 0) ? 1 : 0);
						goto IL_023c;
					case 5:
						if (flag2)
						{
							return;
						}
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 9;
						}
						continue;
					case 8:
						vLopCauTaoTuong2.CurrentFunction = 1;
						num3 = 12;
						continue;
					case 10:
						if (flag)
						{
							num3 = 6;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
							{
								num3 = 9;
							}
							continue;
						}
						return;
					case 4:
						return;
					case 7:
						{
							if (DcHieuChinhTuong.ListVatLieuCauTao == null)
							{
								num = 19;
								break;
							}
							goto case 3;
						}
						IL_023c:
						flag2 = (byte)num4 != 0;
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
						{
							num3 = 5;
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

	private void UwMTMJWNZp(object P_0, RoutedEventArgs P_1)
	{
		int num = 4;
		bool flag4 = default;
		MessageBoxResult messageBoxResult = default;
		bool flag = default;
		IEnumerator enumerator2 = default;
		int num11 = default;
		bool flag3 = default;
		List<mol_SYS_Type.VatLieuCauTaoTuong> list = default;
		object obj = default;
		int num13 = default;
		List<mol_SYS_Type.VatLieuCauTaoTuong>.Enumerator enumerator = default;
		int num6 = default;
		bool flag2 = default;
		mol_SYS_Type.VatLieuCauTaoTuong current = default;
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
							goto case 6;
						}
						if (!flag4)
						{
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 9;
					case 6:
						messageBoxResult = BqkURAMo8JWFFFqJQH.ghaUS24Oh(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31372E22 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b));
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						if (flag)
						{
							num3 = 10;
							continue;
						}
						goto case 6;
					case 7:
						try
						{
							enumerator2 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(dtViewMaterial, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num9 = 3;
							while (true)
							{
								int num10;
								switch (num9)
								{
								default:
									if (num11 != 12)
									{
										if (num11 == 992)
										{
											goto IL_00ee;
										}
										goto case 2;
									}
									if (!flag3)
									{
										num9 = 7;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
										{
											num9 = 1;
										}
										continue;
									}
									break;
								case 3:
								case 4:
									flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num10 = 12;
									goto IL_00ea;
								case 0:
									break;
								case 2:
									list.Add((mol_SYS_Type.VatLieuCauTaoTuong)obj);
									num10 = 4;
									goto IL_00ea;
								case 1:
									goto end_IL_00f2;
									IL_00ee:
									num9 = num11;
									continue;
									IL_00ea:
									num11 = num10;
									goto IL_00ee;
								}
								obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								num9 = 2;
								continue;
								end_IL_00f2:
								break;
							}
						}
						finally
						{
							if (enumerator2 is IDisposable)
							{
								int num12 = 5;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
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
										break;
									case 1:
										goto end_IL_020c;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num12 = 1;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
									{
										num12 = 3;
									}
									continue;
									end_IL_020c:
									break;
								}
							}
						}
						goto case 5;
					case 2:
						try
						{
							enumerator = list.GetEnumerator();
							int num4 = 4;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
							{
								num4 = 11;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 != 12)
									{
										if (num6 == 992)
										{
											goto IL_02b4;
										}
										goto case 0;
									}
									if (!flag2)
									{
										num4 = 3;
										break;
									}
									goto case 1;
								case 2:
								case 4:
								{
									flag2 = enumerator.MoveNext();
									int num5 = 12;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
									{
										num5 = 4;
									}
									num6 = num5;
									goto IL_02b4;
								}
								case 0:
									DcHieuChinhTuong.ListVatLieuCauTao.Remove(current);
									num4 = 0;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
									{
										num4 = 2;
									}
									break;
								case 1:
									current = enumerator.Current;
									num4 = 7;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
									{
										num4 = 0;
									}
									break;
								case 3:
									return;
									IL_02b4:
									num4 = num6;
									break;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 6;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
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
					case 0:
						return;
					case 8:
						return;
					case 10:
						return;
					case 9:
						list = new List<mol_SYS_Type.VatLieuCauTaoTuong>();
						num3 = 9;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
						{
							num3 = 7;
						}
						continue;
					case 5:
						num3 = 2;
						continue;
					case 4:
						flag = cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(dtViewMaterial, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) < 0;
						num3 = 3;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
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
			flag4 = messageBoxResult == MessageBoxResult.Yes;
			num = 17;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
			{
				num = 9;
			}
		}
	}

	private void bXJTvGRB9C(object P_0, RoutedEventArgs P_1)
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
							goto case 3;
						}
						return;
					case 0:
						return;
					case 1:
						break;
					case 3:
						flag = cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(dtViewMaterial, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) > 0;
						num3 = 2;
						continue;
					case 2:
						if (!flag)
						{
							num3 = 5;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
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
				continue;
				end_IL_0010:
				break;
			}
			DcHieuChinhTuong.ListVatLieuCauTao.Move(DcHieuChinhTuong.IndSelectedVatLieu, checked(DcHieuChinhTuong.IndSelectedVatLieu - 1));
			num = 10;
		}
	}

	private void vCNTgoUk2T(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		checked
		{
			bool flag = default;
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
							if (num2 != 9)
							{
								goto end_IL_0014;
							}
							if (flag)
							{
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
								{
									num3 = 3;
								}
								continue;
							}
							return;
						case 1:
							break;
						case 0:
							DcHieuChinhTuong.ListVatLieuCauTao.Move(DcHieuChinhTuong.IndSelectedVatLieu, DcHieuChinhTuong.IndSelectedVatLieu + 1);
							num3 = 2;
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
				while (num2 == 990);
				flag = (cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(dtViewMaterial, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) > -1) & (cObrTsTocZ8ZW99r8Qhj.DwUTAOlWLtI(dtViewMaterial, cObrTsTocZ8ZW99r8Qhj.RHJToEUBeKg) < DcHieuChinhTuong.ListVatLieuCauTao.Count - 1);
				num = 7;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
				{
					num = 9;
				}
			}
		}
	}

	private void xO8TdOBq47(object P_0, MouseButtonEventArgs P_1)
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
				DkITeRYurm(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
				num2 = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
				{
					num2 = 5;
				}
			}
		}
	}

	private void oSJT8bfOUr(object P_0, KeyEventArgs P_1)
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
							goto case 2;
						}
						return;
					case 3:
						flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Delete;
						num3 = 2;
						continue;
					case 0:
						UwMTMJWNZp(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
						return;
					case 2:
						if (!flag)
						{
							break;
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
			num = 10;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
			{
				num = 4;
			}
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		int num = 4;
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
							goto case 0;
						}
						if (contentLoaded)
						{
							return;
						}
						num3 = 5;
						continue;
					case 1:
						return;
					case 6:
						return;
					case 3:
						uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E9D5F ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), UriKind.Relative);
						num3 = 2;
						continue;
					case 2:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 6;
						continue;
					case 4:
						break;
					case 0:
					case 5:
						_contentLoaded = true;
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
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
			contentLoaded = _contentLoaded;
			num = 2;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
			{
				num = 13;
			}
		}
	}

	void IComponentConnector.InitializeComponent()
	{
		//ILSpy generated this explicit interface implementation from .override directive in InitializeComponent
		this.InitializeComponent();
	}

	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void System_Windows_Markup_IComponentConnector_Connect(int connectionId, object target)
	{
		int num = 46;
		bool flag8 = default;
		bool flag9 = default;
		bool flag10 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag7 = default;
		bool flag = default;
		bool flag6 = default;
		bool flag4 = default;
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
						if (num2 != 57)
						{
							if (num2 == 1038)
							{
								goto end_IL_0014;
							}
							goto case 22;
						}
						return;
					case 31:
						return;
					case 8:
						return;
					case 19:
					case 34:
						flag8 = connectionId == 7;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
					case 10:
						flag9 = connectionId == 8;
						num3 = 43;
						continue;
					case 12:
						return;
					case 29:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnCancel, iJ7TfHboNM, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 38;
						continue;
					case 30:
						if (!flag10)
						{
							num3 = 36;
							continue;
						}
						goto case 33;
					case 45:
						if (flag5)
						{
							num3 = 25;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num3 = 42;
							}
							continue;
						}
						goto case 6;
					case 9:
					case 32:
						flag3 = connectionId == 9;
						num3 = 14;
						continue;
					case 41:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, gWRTqd2JOM, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 31;
						continue;
					case 28:
						btnAdd = (Button)target;
						num = 48;
						break;
					case 48:
						return;
					case 6:
						flag7 = connectionId == 2;
						num3 = 22;
						continue;
					case 46:
						flag5 = connectionId == 1;
						num3 = 45;
						continue;
					case 25:
						JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI((vHieuChinhTuong)target, OrnTawTwbo, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
						num3 = 8;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 42;
						}
						continue;
					case 42:
						pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI((vHieuChinhTuong)target, fBZTtImpWw, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
						num3 = 47;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 18;
						}
						continue;
					case 26:
						btnMoveDown = (Button)target;
						num3 = 8;
						continue;
					case 50:
						if (!flag)
						{
							num3 = 4;
							continue;
						}
						goto case 28;
					case 49:
						return;
					case 11:
						return;
					case 16:
						return;
					case 24:
						return;
					case 38:
						return;
					case 47:
						return;
					case 35:
					case 36:
						_contentLoaded = true;
						num = 24;
						break;
					case 37:
					case 44:
						flag6 = connectionId == 5;
						num3 = 40;
						continue;
					case 14:
						if (flag3)
						{
							num3 = 13;
							continue;
						}
						goto case 3;
					case 13:
						btnOK = (Button)target;
						num3 = 41;
						continue;
					case 21:
						btnMoveUp = (Button)target;
						num = 57;
						break;
					case 43:
						if (!flag9)
						{
							num3 = 47;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto case 39;
					case 27:
						btnEdit = (Button)target;
						num3 = 12;
						continue;
					case 20:
						txtName = (TextBox)target;
						num = 49;
						break;
					case 0:
						if (!flag8)
						{
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
							{
								num3 = 19;
							}
							continue;
						}
						goto case 26;
					case 18:
						btnDeleteStory = (Button)target;
						num = 11;
						break;
					case 40:
						if (flag6)
						{
							num3 = 18;
							continue;
						}
						goto case 1;
					case 39:
						dtViewMaterial = (DataGrid)target;
						num3 = 16;
						continue;
					case 22:
						if (!flag7)
						{
							num3 = 15;
							continue;
						}
						goto case 20;
					case 33:
						btnCancel = (Button)target;
						num = 29;
						break;
					case 7:
						if (!flag4)
						{
							num = 34;
							break;
						}
						goto case 21;
					case 4:
					case 17:
						flag2 = connectionId == 4;
						num3 = 23;
						continue;
					case 23:
						if (!flag2)
						{
							num3 = 44;
							continue;
						}
						goto case 27;
					case 3:
						flag10 = connectionId == 10;
						num = 30;
						break;
					case 1:
						flag4 = connectionId == 6;
						num3 = 7;
						continue;
					case 5:
					case 15:
						flag = connectionId == 3;
						num3 = 50;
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

	static vHieuChinhTuong()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool S36GShTMcwiDgM9NhRU9()
	{
		return GqBUGgTM0DdH5Dwmr8yH == null;
	}

	internal static vHieuChinhTuong ECPXlcTME00KGNUSNRWT()
	{
		return GqBUGgTM0DdH5Dwmr8yH;
	}
}
