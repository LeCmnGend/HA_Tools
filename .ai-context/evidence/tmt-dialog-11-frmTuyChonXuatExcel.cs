using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;
using fry5tgvEWnUR6KCyP8;

namespace TMT_2023;

[DesignerGenerated]
public class frmTuyChonXuatExcel : Window, IComponentConnector
{
	private string folderMain;

	private vmTuyChonXuatExcel DcTuyChinhMauExcel;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOpenFolder")]
	[CompilerGenerated]
	private Button _btnOpenFolder;

	[AccessedThroughProperty("btnOK")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Button _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	private bool _contentLoaded;

	internal static frmTuyChonXuatExcel fcyPeSTM9JZ1NJZY8Ihk;

	internal virtual Button btnOpenFolder
	{
		[CompilerGenerated]
		get
		{
			return _btnOpenFolder;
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
						_btnOpenFolder = value;
						num2 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num2 = 6;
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
					_btnOK = value;
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
					{
						num2 = 6;
					}
				}
			}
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
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public frmTuyChonXuatExcel()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 2;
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
						goto IL_0039;
					}
					goto case 2;
				}
				return;
			case 2:
				folderMain = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Helper_Func.Return_App_Path(), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE58B3 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
				num = 1;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
				{
					num = 0;
				}
				break;
			case 1:
			{
				InitializeComponent();
				int num2 = 3;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
				{
					num2 = 10;
				}
				num3 = num2;
				goto IL_0039;
			}
			case 0:
				{
					DcTuyChinhMauExcel = vmTuyChonXuatExcel.DcTuyChonXuatExcel;
					num = 1;
					break;
				}
				IL_0039:
				num = num3;
				break;
			}
		}
	}

	private void UpHFhJNGu(object P_0, RoutedEventArgs P_1)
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
					I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
					num2 = 2;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
					{
						num2 = 2;
					}
					continue;
				case 2:
					return;
				case 1:
					OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
					num2 = 3;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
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

	private void IMql9meD9(object P_0, RoutedEventArgs P_1)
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
					I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
					num2 = 2;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
					{
						num2 = 6;
					}
					break;
				case 2:
					return;
				case 1:
					OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, false, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
					{
						num2 = 4;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void uLAW8gygR(object P_0, RoutedEventArgs P_1)
	{
		int num = 3;
		bool flag = default;
		string[] array2 = default;
		bool flag2 = default;
		int num4 = default;
		string[] array = default;
		string text = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						flag = array2.Length == 0;
						num3 = 2;
						continue;
					case 8:
					case 13:
						flag2 = num4 < array.Length;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num3 = 5;
						}
						continue;
					case 11:
						return;
					case 6:
						DcTuyChinhMauExcel.ListFolder.Add(h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { '\\' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu).Last());
						num3 = 5;
						continue;
					case 1:
					case 16:
						text = array[num4];
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 18;
						}
						continue;
					case 12:
						if (flag2)
						{
							num3 = 20;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 4;
					case 7:
					case 10:
						DcTuyChinhMauExcel.ListFolder = new PropertyChangedBase.ObservableRangeCollection<string>();
						num3 = 9;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 11;
						}
						continue;
					case 9:
						array = array2;
						num3 = 14;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 12;
						}
						continue;
					case 15:
						return;
					case 5:
						num4 = checked(num4 + 1);
						num3 = 8;
						continue;
					case 3:
						array2 = jniaXjToTa8Jqroj0ebZ.DwUTAOlWLtI(folderMain, jniaXjToTa8Jqroj0ebZ.a2mTowkD2Tw);
						num = 23;
						break;
					case 14:
						num4 = 0;
						num = 13;
						break;
					case 0:
						BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26FFD4 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321));
						num3 = 11;
						continue;
					case 4:
						DcTuyChinhMauExcel.SelectedIndex = 0;
						num3 = 15;
						continue;
					case 2:
						if (!flag)
						{
							num = 7;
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
		}
	}

	private void JWUP9Eqkl(object P_0, RoutedEventArgs P_1)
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
					D9VP4aTooJB5IGCwnpfE.DwUTAOlWLtI(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Helper_Func.Return_App_Path(), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9600E ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), D9VP4aTooJB5IGCwnpfE.tNgToIIi62J);
					num2 = 1;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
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
					case 2:
						return;
					case 4:
						contentLoaded = _contentLoaded;
						num3 = 3;
						continue;
					case 1:
					case 5:
						_contentLoaded = true;
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						if (contentLoaded)
						{
							return;
						}
						num3 = 7;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						return;
					case 0:
						goto end_IL_0010;
					}
					switch (num2)
					{
					case 994:
						break;
					default:
						return;
					case 13:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 6;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301DFA6 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), UriKind.Relative);
			num = 10;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void System_Windows_Markup_IComponentConnector_Connect(int connectionId, object target)
	{
		int num = 6;
		bool flag3 = default;
		bool flag4 = default;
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
						if (num2 != 28)
						{
							if (num2 == 1009)
							{
								goto end_IL_0014;
							}
							goto case 14;
						}
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnCancel, IMql9meD9, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 11;
						continue;
					case 12:
						btnOK = (Button)target;
						num3 = 20;
						continue;
					case 19:
						return;
					case 16:
					case 17:
						_contentLoaded = true;
						num = 3;
						break;
					case 7:
						btnCancel = (Button)target;
						num = 28;
						break;
					case 3:
						return;
					case 4:
						return;
					case 11:
						return;
					case 15:
						return;
					case 0:
						flag3 = connectionId == 2;
						num3 = 8;
						continue;
					case 14:
						flag4 = connectionId == 3;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
					case 10:
						flag2 = connectionId == 4;
						num3 = 21;
						continue;
					case 21:
						if (!flag2)
						{
							num3 = 16;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 7;
					case 18:
						pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI((frmTuyChonXuatExcel)target, uLAW8gygR, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
						num3 = 15;
						continue;
					case 1:
						if (!flag4)
						{
							num3 = 10;
							continue;
						}
						goto case 12;
					case 8:
						if (flag3)
						{
							num3 = 13;
							continue;
						}
						goto case 14;
					case 5:
						if (flag)
						{
							num3 = 22;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
							{
								num3 = 18;
							}
							continue;
						}
						goto case 0;
					case 2:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOpenFolder, JWUP9Eqkl, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num = 19;
						break;
					case 13:
						btnOpenFolder = (Button)target;
						num3 = 2;
						continue;
					case 20:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, UpHFhJNGu, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
						flag = connectionId == 1;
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

	void IComponentConnector.Connect(int connectionId, object target)
	{
		//ILSpy generated this explicit interface implementation from .override directive in System_Windows_Markup_IComponentConnector_Connect
		this.System_Windows_Markup_IComponentConnector_Connect(connectionId, target);
	}

	static frmTuyChonXuatExcel()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool DKa8cFTMj5ZOF9mDh5UJ()
	{
		return fcyPeSTM9JZ1NJZY8Ihk == null;
	}

	internal static frmTuyChonXuatExcel dGJ0goTM5JBItl1e49cp()
	{
		return fcyPeSTM9JZ1NJZY8Ihk;
	}
}
