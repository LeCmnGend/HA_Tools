using System;
using System.CodeDom.Compiler;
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
public class vHieuChinhTang : Window, IComponentConnector
{
	private vmHieuChinhTang DcHieuChinhTang;

	private vmMain DcMain;

	public int CurrentFunction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	private bool _contentLoaded;

	private static vHieuChinhTang cBIdk9TMpqSiUOxI0FXn;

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
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
					{
						num2 = 2;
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
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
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

	public vHieuChinhTang()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 1;
		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
		{
			num = 9;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				switch (num2)
				{
				case 990:
					break;
				default:
					return;
				case 10:
					InitializeComponent();
					num = 2;
					goto end_IL_0052;
				}
				goto IL_004e;
			case 2:
				return;
			case 0:
				DcMain = vmMain.DcMain;
				num2 = 10;
				goto IL_004e;
			case 1:
				{
					DcHieuChinhTang = vmHieuChinhTang.DcHieuChinhTang;
					num = 3;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
					{
						num = 0;
					}
					break;
				}
				IL_004e:
				num = num2;
				break;
				end_IL_0052:
				break;
			}
		}
	}

	private void avATDjo7UI(object P_0, RoutedEventArgs P_1)
	{
		int num = 8;
		mol_SYS_Type.Story story = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						DcHieuChinhTang.HsLoMoCua = story.HSLoMoCua;
						num3 = 6;
						continue;
					case 1:
						goto end_IL_0010;
					case 8:
						flag = (CurrentFunction == 1) | (CurrentFunction == 2);
						num3 = 7;
						continue;
					case 6:
						return;
					case 7:
						if (!flag)
						{
							num3 = 5;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
							{
								num3 = 2;
							}
							continue;
						}
						break;
					case 3:
						return;
					case 0:
						DcHieuChinhTang.HsLoMoCua = 0.8;
						num3 = 3;
						continue;
					case 2:
					case 4:
						DcHieuChinhTang.ChieuCao = 3600.0;
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						break;
					}
					story = DcMain.ListStory[DcMain.IndStorySelected];
					num3 = 1;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
					{
						num3 = 4;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			DcHieuChinhTang.ChieuCao = story.Height;
			num = 15;
		}
	}

	private void N67TRx9piR(object P_0, KeyEventArgs P_1)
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
						if (num2 == 10)
						{
							return;
						}
						goto end_IL_0014;
					case 1:
						flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						return;
					case 3:
						break;
					case 0:
						if (!flag)
						{
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 4;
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
				if (num2 != 991)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			wKiTYu6qKG(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
			num = 9;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
			{
				num = 10;
			}
		}
	}

	private void wKiTYu6qKG(object P_0, RoutedEventArgs P_1)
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
				I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
				num2 = 2;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void oPVTmfp04s(object P_0, RoutedEventArgs P_1)
	{
		int num = 11;
		bool flag8 = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag7 = default;
		mol_SYS_Type.Story story = default;
		bool flag6 = default;
		bool flag4 = default;
		IEnumerator<mol_SYS_Type.Story> enumerator = default;
		int num5 = default;
		mol_SYS_Type.Story current = default;
		bool flag2 = default;
		bool flag = default;
		int num9 = default;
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
						if (num2 != 37)
						{
							if (num2 == 1018)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						return;
					case 7:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540B9C5 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566));
						num3 = 3;
						continue;
					case 17:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num = 37;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num = 31;
						}
						break;
					case 3:
						return;
					case 6:
						return;
					case 13:
						return;
					case 27:
						return;
					case 10:
						if (!flag8)
						{
							num3 = 25;
							continue;
						}
						goto case 29;
					case 5:
						if (flag5)
						{
							num3 = 19;
							continue;
						}
						goto case 0;
					case 26:
						if (flag3)
						{
							num3 = 8;
							continue;
						}
						goto case 20;
					case 2:
						flag7 = CurrentFunction == 2;
						num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num3 = 28;
						}
						continue;
					case 0:
						story = DcMain.ListStory[DcMain.IndStorySelected];
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 14;
						}
						continue;
					case 8:
						DcMain.ListStory = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.Story>();
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 1;
						}
						continue;
					case 23:
						story.HSLoMoCua = DcHieuChinhTang.HsLoMoCua;
						num3 = 17;
						continue;
					case 11:
						flag8 = DcHieuChinhTang.ChieuCao < 0.0;
						num3 = 10;
						continue;
					case 16:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num = 6;
						break;
					case 24:
					case 30:
						flag6 = DcHieuChinhTang.HsLoMoCua > 1.0;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 9;
						}
						continue;
					case 12:
						if (flag6)
						{
							num3 = 15;
							continue;
						}
						goto case 18;
					case 9:
						if (!flag4)
						{
							num3 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
							{
								num3 = 30;
							}
							continue;
						}
						goto case 7;
					case 20:
						num3 = 35;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 28;
						}
						continue;
					case 22:
					case 25:
						flag4 = DcHieuChinhTang.HsLoMoCua <= 0.0;
						num3 = 9;
						continue;
					case 15:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6CE16 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f));
						num3 = 27;
						continue;
					case 14:
						story.Height = DcHieuChinhTang.ChieuCao;
						num3 = 23;
						continue;
					case 19:
						flag3 = DcMain.ListStory == null;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 26;
						}
						continue;
					case 1:
					case 21:
						DcMain.ListStory.Add(new mol_SYS_Type.Story(DcHieuChinhTang.ChieuCao, DcHieuChinhTang.HsLoMoCua));
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 3;
						}
						continue;
					case 29:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DF208 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea));
						num3 = 13;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 20;
						}
						continue;
					case 28:
						try
						{
							enumerator = DcMain.ListStory.GetEnumerator();
							int num4 = 7;
							while (true)
							{
								int num7;
								int num6;
								switch (num4)
								{
								case 6:
									return;
								default:
									if (num5 != 17)
									{
										if (num5 == 997)
										{
											goto IL_04b4;
										}
										goto case 5;
									}
									num7 = ((current.HSLoMoCua == DcHieuChinhTang.HsLoMoCua) ? 1 : 0);
									break;
								case 0:
									if (!flag2)
									{
										num6 = 4;
										goto IL_04b0;
									}
									goto case 9;
								case 2:
								case 7:
								case 8:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 0;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
									{
										num4 = 5;
									}
									continue;
								case 5:
									if (current.Height == DcHieuChinhTang.ChieuCao)
									{
										num6 = 17;
										goto IL_04b0;
									}
									num7 = 0;
									break;
								case 1:
									BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F3B00D ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f));
									num6 = 6;
									goto IL_04b0;
								case 3:
									if (!flag)
									{
										num4 = 2;
										continue;
									}
									goto case 1;
								case 9:
									current = enumerator.Current;
									num6 = 5;
									goto IL_04b0;
								case 4:
									goto end_IL_04b8;
									IL_04b0:
									num5 = num6;
									goto IL_04b4;
									IL_04b4:
									num4 = num5;
									continue;
								}
								flag = (byte)num7 != 0;
								num4 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
								{
									num4 = 3;
								}
								continue;
								end_IL_04b8:
								break;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								int num8 = 6;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
								{
									num8 = 0;
								}
								while (true)
								{
									switch (num8)
									{
									default:
										if (num9 == 989)
										{
											num8 = num9;
											continue;
										}
										break;
									case 0:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num8 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
										{
											num8 = 1;
										}
										continue;
									case 1:
										break;
									}
									break;
								}
							}
						}
						goto case 1;
					case 18:
						flag5 = (CurrentFunction == 0) | (CurrentFunction == 2);
						num3 = 25;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
						{
							num3 = 5;
						}
						continue;
					case 4:
						if (!flag7)
						{
							return;
						}
						num = 16;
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

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						if (contentLoaded)
						{
							num3 = 4;
							continue;
						}
						goto case 5;
					case 3:
						break;
					case 4:
						return;
					case 2:
						uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855F896 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), UriKind.Relative);
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 6;
						}
						continue;
					case 5:
						_contentLoaded = true;
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 0;
						}
						continue;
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
			contentLoaded = _contentLoaded;
			num = 12;
		}
	}

	void IComponentConnector.InitializeComponent()
	{
		//ILSpy generated this explicit interface implementation from .override directive in InitializeComponent
		this.InitializeComponent();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void System_Windows_Markup_IComponentConnector_Connect(int connectionId, object target)
	{
		int num = 1;
		bool flag3 = default;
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
						if (num2 == 23)
						{
							return;
						}
						goto end_IL_0014;
					case 1:
						flag3 = connectionId == 1;
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
						{
							num3 = 0;
						}
						continue;
					case 14:
						btnOK = (Button)target;
						num3 = 16;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 21;
						}
						continue;
					case 3:
						if (flag2)
						{
							num3 = 14;
							continue;
						}
						goto case 6;
					case 8:
						return;
					case 11:
						return;
					case 13:
						return;
					case 6:
						flag = connectionId == 3;
						num3 = 4;
						continue;
					case 0:
						if (!flag3)
						{
							num3 = 22;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 10;
					case 2:
						btnCancel = (Button)target;
						num3 = 12;
						continue;
					case 12:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnCancel, wKiTYu6qKG, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 8;
						continue;
					case 10:
						pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI((vHieuChinhTang)target, avATDjo7UI, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
						num3 = 17;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 15;
						}
						continue;
					case 7:
					case 9:
						flag2 = connectionId == 2;
						num3 = 3;
						continue;
					case 5:
						_contentLoaded = true;
						num = 23;
						break;
					case 4:
						if (flag)
						{
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 5;
					case 15:
						JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI((vHieuChinhTang)target, N67TRx9piR, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
						num = 13;
						break;
					case 16:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, oPVTmfp04s, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 11;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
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
				if (num2 != 1004)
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

	static vHieuChinhTang()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool VnxK5ATMV2yBTQdVaSaH()
	{
		return cBIdk9TMpqSiUOxI0FXn == null;
	}

	internal static vHieuChinhTang H1MHpGTMn9S9T3JcuE7e()
	{
		return cBIdk9TMpqSiUOxI0FXn;
	}
}
