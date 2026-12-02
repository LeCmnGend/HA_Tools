using System;
using System.CodeDom.Compiler;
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

namespace TMT_2023;

[DesignerGenerated]
public class vHieuChinhLiveLoad : Window, IComponentConnector
{
	private vmHieuChinhLiveLoad DcHieuChinhLiveLoad;

	public int CurrentFunction;

	[AccessedThroughProperty("btnOK")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	private bool _contentLoaded;

	internal static vHieuChinhLiveLoad f35a8ZTM7eK6OYZDoCkr;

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
						num2 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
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
					case 0:
						return;
					case 1:
						_btnCancel = value;
						num2 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num2 = 4;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	public vHieuChinhLiveLoad()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 0;
		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
		{
			num = 0;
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
				num = 4;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
				{
					num = 1;
				}
				continue;
			case 0:
				break;
			case 1:
				return;
			}
			DcHieuChinhLiveLoad = vmHieuChinhLiveLoad.DcHieuChinhLiveLoad;
			num = 2;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
			{
				num = 7;
			}
		}
	}

	private void N1OTNIbp4u(object P_0, RoutedEventArgs P_1)
	{
		int num = 8;
		mol_SYS_Type.LiveLoad liveLoad = default;
		bool flag = default;
		int indSelectedRow = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				IL_0010:
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 1:
						return;
					case 11:
						return;
					case 3:
						goto end_IL_0014;
					case 2:
						DcHieuChinhLiveLoad.HSDoTinCay = liveLoad.HSDoTinCay;
						num3 = 3;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 2;
						}
						continue;
					case 12:
						DcHieuChinhLiveLoad.TaiPhanBoTieuChuan = liveLoad.TaiPhanBoTieuChuan;
						num3 = 2;
						continue;
					case 5:
						DcHieuChinhLiveLoad.TaiPhanBoTinhToan = liveLoad.TaiPhanBoTinhToan;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 10;
						}
						continue;
					case 13:
						DcHieuChinhLiveLoad.TenKhuVuc = liveLoad.TenKhuVuc;
						num3 = 18;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						DcHieuChinhLiveLoad.ID = liveLoad.ID;
						num3 = 13;
						continue;
					case 14:
						flag = CurrentFunction == 1;
						num3 = 6;
						continue;
					case 6:
						if (flag)
						{
							num3 = 9;
							continue;
						}
						goto case 4;
					case 10:
						DcHieuChinhLiveLoad.PhanLoai = liveLoad.PhanLoai;
						num3 = 12;
						continue;
					case 4:
						DcHieuChinhLiveLoad.ID = 0;
						num3 = 19;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 11;
						}
						continue;
					case 7:
						DcHieuChinhLiveLoad.ListCategory.AddRange(vmLiveLoadManager.DcLiveLoadManager.ListCategory);
						num3 = 14;
						continue;
					case 9:
						goto IL_0252;
					case 8:
						DcHieuChinhLiveLoad.ListCategory = new PropertyChangedBase.ObservableRangeCollection<string>();
						num3 = 7;
						continue;
					}
					switch (num2)
					{
					case 1002:
						break;
					default:
						return;
					case 21:
						liveLoad = vmLiveLoadManager.DcLiveLoadManager.ListLiveLoadDisplay[indSelectedRow];
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 4;
						}
						continue;
					}
					goto IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				DcHieuChinhLiveLoad.PhanDaiHan = liveLoad.PhanDaiHan;
				num = 5;
				break;
				IL_0252:
				indSelectedRow = vmLiveLoadManager.DcLiveLoadManager.IndSelectedRow;
				num = 21;
				break;
			}
		}
	}

	private void at6T1E7k4m(object P_0, KeyEventArgs P_1)
	{
		int num = 2;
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
						if (num2 != 10)
						{
							goto end_IL_0014;
						}
						if (!flag)
						{
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 3;
					case 2:
						break;
					case 3:
						ojjTxbMqHU(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
						return;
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
			while (num2 == 991);
			flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
			num = 10;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
			{
				num = 2;
			}
		}
	}

	private void aZsTZVZvCk(object P_0, RoutedEventArgs P_1)
	{
		int num = 14;
		mol_SYS_Type.LiveLoad liveLoad = default;
		mol_SYS_Type.LiveLoad item = default;
		int indSelectedRow = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						vmLiveLoadManager.DcLiveLoadManager.IndSelectedCategory = vmLiveLoadManager.DcLiveLoadManager.IndSelectedCategory;
						num3 = 4;
						continue;
					case 4:
					case 7:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 11;
						continue;
					case 11:
						return;
					case 8:
						liveLoad.HSDoTinCay = DcHieuChinhLiveLoad.HSDoTinCay;
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						item = new mol_SYS_Type.LiveLoad
						{
							TenKhuVuc = DcHieuChinhLiveLoad.TenKhuVuc,
							PhanLoai = DcHieuChinhLiveLoad.PhanLoai,
							TaiPhanBoTieuChuan = DcHieuChinhLiveLoad.TaiPhanBoTieuChuan,
							HSDoTinCay = DcHieuChinhLiveLoad.HSDoTinCay,
							PhanDaiHan = DcHieuChinhLiveLoad.PhanDaiHan,
							TaiPhanBoTinhToan = DcHieuChinhLiveLoad.TaiPhanBoTinhToan
						};
						num3 = 3;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 10;
						}
						continue;
					case 9:
						liveLoad.PhanLoai = DcHieuChinhLiveLoad.PhanLoai;
						num3 = 16;
						continue;
					case 3:
						liveLoad.TaiPhanBoTinhToan = DcHieuChinhLiveLoad.TaiPhanBoTinhToan;
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						liveLoad.TenKhuVuc = DcHieuChinhLiveLoad.TenKhuVuc;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 9;
						}
						continue;
					case 1:
					case 6:
						indSelectedRow = vmLiveLoadManager.DcLiveLoadManager.IndSelectedRow;
						num3 = 12;
						continue;
					case 16:
						liveLoad.TaiPhanBoTieuChuan = DcHieuChinhLiveLoad.TaiPhanBoTieuChuan;
						num3 = 8;
						continue;
					case 5:
						liveLoad.PhanDaiHan = DcHieuChinhLiveLoad.PhanDaiHan;
						num3 = 3;
						continue;
					case 12:
						liveLoad = vmLiveLoadManager.DcLiveLoadManager.ListLiveLoadDisplay[indSelectedRow];
						num3 = 15;
						continue;
					case 13:
						if (!flag)
						{
							num3 = 17;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 0;
					case 14:
						flag = CurrentFunction == 0;
						num3 = 13;
						continue;
					case 15:
						liveLoad.ID = DcHieuChinhLiveLoad.ID;
						num3 = 2;
						continue;
					case 10:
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
			vmLiveLoadManager.DcLiveLoadManager.ListLiveLoad.Add(item);
			num = 23;
		}
	}

	private void ojjTxbMqHU(object P_0, RoutedEventArgs P_1)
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
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		int num = 2;
		Uri uri = default;
		bool contentLoaded = default;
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
							goto case 2;
						}
						uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D12F0 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), UriKind.Relative);
						num3 = 3;
						continue;
					case 2:
						contentLoaded = _contentLoaded;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						return;
					case 3:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num3 = 3;
						}
						continue;
					case 5:
						return;
					case 4:
						break;
					case 1:
						if (contentLoaded)
						{
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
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
			_contentLoaded = true;
			num = 12;
		}
	}

	void IComponentConnector.InitializeComponent()
	{
		//ILSpy generated this explicit interface implementation from .override directive in InitializeComponent
		this.InitializeComponent();
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void System_Windows_Markup_IComponentConnector_Connect(int connectionId, object target)
	{
		int num = 16;
		bool flag2 = default;
		bool flag3 = default;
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
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (flag2)
						{
							num3 = 10;
							continue;
						}
						goto case 11;
					case 9:
						return;
					case 6:
					case 7:
						_contentLoaded = true;
						num = 3;
						break;
					case 5:
						return;
					case 12:
						btnCancel = (Button)target;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
					case 8:
						flag2 = connectionId == 2;
						num = 24;
						break;
					case 0:
						if (!flag3)
						{
							num3 = 6;
							continue;
						}
						goto case 12;
					case 11:
						flag3 = connectionId == 3;
						num3 = 19;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
						{
							num3 = 0;
						}
						continue;
					case 14:
						pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI((vHieuChinhLiveLoad)target, N1OTNIbp4u, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
						num3 = 13;
						continue;
					case 10:
						btnOK = (Button)target;
						num3 = 17;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 23;
						}
						continue;
					case 13:
						JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI((vHieuChinhLiveLoad)target, at6T1E7k4m, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
						num3 = 9;
						continue;
					case 15:
						if (!flag)
						{
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 21;
							}
							continue;
						}
						goto case 14;
					case 3:
						return;
					case 4:
						return;
					case 1:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnCancel, ojjTxbMqHU, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
						{
							num3 = 1;
						}
						continue;
					case 16:
						flag = connectionId == 1;
						num3 = 15;
						continue;
					case 17:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, aZsTZVZvCk, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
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
		}
	}

	void IComponentConnector.Connect(int connectionId, object target)
	{
		//ILSpy generated this explicit interface implementation from .override directive in System_Windows_Markup_IComponentConnector_Connect
		this.System_Windows_Markup_IComponentConnector_Connect(connectionId, target);
	}

	static vHieuChinhLiveLoad()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool S4kwDCTMybO9vaZPEsQC()
	{
		return f35a8ZTM7eK6OYZDoCkr == null;
	}

	internal static vHieuChinhLiveLoad njIdOdTMi47aWIEjLBPB()
	{
		return f35a8ZTM7eK6OYZDoCkr;
	}
}
