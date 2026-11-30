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
using b3vSW1gwF4lElEDwdse;
using fry5tgvEWnUR6KCyP8;

namespace TMT_2023;

[DesignerGenerated]
public class vMaterialManager : Window, IComponentConnector
{
	private vmMaterialManager DcMaterialMgr;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnEdit")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _btnEdit;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("btnLibrary")]
	private Button _btnLibrary;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("dtViewMaterial")]
	private DataGrid _dtViewMaterial;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	private bool _contentLoaded;

	internal static vMaterialManager MK7DY7TMGJyg1NSEKPk0;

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
						_btnAdd = value;
						num2 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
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
							if (num2 != 15)
							{
								if (num2 == 996)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 6;
							continue;
						case 2:
							if (button != null)
							{
								num = 15;
								break;
							}
							goto case 6;
						case 7:
							return;
						case 8:
							return;
						case 1:
							if (button == null)
							{
								num3 = 7;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto case 0;
						case 5:
							button = _btnDelete;
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
							{
								num3 = 12;
							}
							continue;
						case 0:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num = 8;
							break;
						case 6:
							_btnDelete = value;
							num3 = 5;
							continue;
						case 4:
							routedEventHandler = AoEoM1ChsL;
							num3 = 6;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
							{
								num3 = 3;
							}
							continue;
						case 3:
							button = _btnDelete;
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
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
						default:
							if (num2 != 15)
							{
								goto end_IL_0014;
							}
							goto IL_0085;
						case 2:
							button = _btnEdit;
							num3 = 15;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num3 = 7;
							}
							continue;
						case 1:
							return;
						case 6:
							routedEventHandler = VSUoeEi7L7;
							num = 5;
							break;
						case 5:
							button = _btnEdit;
							num3 = 9;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 3;
							}
							continue;
						case 7:
							if (button == null)
							{
								num3 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
								{
									num3 = 7;
								}
								continue;
							}
							goto case 0;
						case 4:
							return;
						case 3:
							if (button != null)
							{
								num3 = 8;
								continue;
							}
							goto IL_0085;
						case 8:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num = 15;
							break;
						case 0:
							{
								itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
								num3 = 4;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
								{
									num3 = 2;
								}
								continue;
							}
							IL_0085:
							_btnEdit = value;
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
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
			int num = 3;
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
								goto IL_0047;
							}
							if (button != null)
							{
								num3 = 5;
								continue;
							}
							goto case 1;
						case 1:
							_btnLibrary = value;
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num3 = 7;
							}
							continue;
						case 2:
							goto end_IL_0010;
						case 0:
							return;
						case 7:
							button = _btnLibrary;
							num3 = 4;
							continue;
						case 5:
							XabS1uToDHFiI8D5YWFr.DwUTAOlWLtI(button, routedEventHandler, XabS1uToDHFiI8D5YWFr.RwOToRgXnRQ);
							num3 = 1;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 11;
							}
							continue;
						case 6:
							itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, routedEventHandler, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
							{
								num3 = 14;
							}
							continue;
						case 4:
							if (button == null)
							{
								return;
							}
							num3 = 6;
							continue;
						case 3:
							break;
						}
						goto IL_0121;
						IL_0047:
						if (num2 == 995)
						{
							break;
						}
						goto IL_0121;
						IL_0121:
						routedEventHandler = qh9odbHUi5;
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 6;
						}
					}
					continue;
					end_IL_0010:
					break;
				}
				button = _btnLibrary;
				num = 14;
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
			int num = 5;
			MouseButtonEventHandler mouseButtonEventHandler = default;
			DataGrid dataGrid = default;
			KeyEventHandler keyEventHandler = default;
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
								goto case 5;
							}
							return;
						case 5:
							mouseButtonEventHandler = hYwovBBcjo;
							num3 = 4;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num3 = 9;
							}
							continue;
						case 10:
							if (dataGrid == null)
							{
								num = 18;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
								{
									num = 12;
								}
								break;
							}
							goto case 7;
						case 11:
							return;
						case 6:
							if (dataGrid != null)
							{
								num3 = 8;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto case 9;
						case 8:
							ai2pv8ToYnIHNucP9Ws4.DwUTAOlWLtI(dataGrid, mouseButtonEventHandler, ai2pv8ToYnIHNucP9Ws4.vPPTomwpaPa);
							num3 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
							{
								num3 = 0;
							}
							continue;
						case 9:
							_dtViewMaterial = value;
							num3 = 2;
							continue;
						case 1:
							dataGrid = _dtViewMaterial;
							num = 6;
							break;
						case 2:
							dataGrid = _dtViewMaterial;
							num3 = 10;
							continue;
						case 7:
							VugYylTotuQ9EClXl9xJ.DwUTAOlWLtI(dataGrid, mouseButtonEventHandler, VugYylTotuQ9EClXl9xJ.lcuToqHYN4M);
							num3 = 3;
							continue;
						case 4:
							keyEventHandler = fktoghPCet;
							num3 = 13;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							AhAHJNToJdw4emOYto3o.DwUTAOlWLtI(dataGrid, keyEventHandler, AhAHJNToJdw4emOYto3o.F1NToFnR0my);
							num = 11;
							break;
						case 0:
							oNmxuuThT8U43i5iUoPg.DwUTAOlWLtI(dataGrid, keyEventHandler, oNmxuuThT8U43i5iUoPg.gc5Thwiapln);
							num3 = 6;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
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
					_btnOK = value;
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
					{
						num2 = 5;
					}
				}
			}
		}
	}

	public vMaterialManager()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 6;
		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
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
					break;
				}
				goto case 0;
			case 0:
				InitializeComponent();
				num = 2;
				break;
			case 1:
				DcMaterialMgr = vmMaterialManager.DcMaterialMgr;
				num = 7;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
				{
					num = 0;
				}
				break;
			case 2:
				return;
			}
		}
	}

	private void FWyofsohJD(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		int num4 = default;
		string text = default;
		mol_SYS_Type.Material material = default;
		int num6 = default;
		IEnumerator<mol_SYS_Type.TaiQuyDoi> enumerator = default;
		int num11 = default;
		bool flag5 = default;
		mol_SYS_Type.TaiQuyDoi current = default;
		int num13 = default;
		bool flag2 = default;
		int num8 = default;
		string[] array = default;
		IEnumerator<mol_SYS_Type.Slab> enumerator2 = default;
		int num20 = default;
		bool flag7 = default;
		mol_SYS_Type.Slab current2 = default;
		IEnumerator<mol_SYS_Type.VatLieuCauTaoSan> enumerator3 = default;
		int num17 = default;
		bool flag6 = default;
		mol_SYS_Type.VatLieuCauTaoSan current3 = default;
		int num19 = default;
		int num23 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag = default;
		int num25 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 1:
					num2 = 8;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					return;
				case 0:
					try
					{
						int count = DcMaterialMgr.ListMaterial.Count;
						int num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 0;
						}
						while (true)
						{
							int num7;
							checked
							{
								int num5;
								int num9;
								switch (num3)
								{
								default:
									if (num4 != 35)
									{
										if (num4 == 1015)
										{
											goto IL_009f;
										}
										goto case 0;
									}
									text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855A476 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
									num3 = 30;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
									{
										num3 = 13;
									}
									continue;
								case 9:
									material = DcMaterialMgr.ListMaterial[num6];
									num3 = 7;
									continue;
								case 8:
									try
									{
										enumerator = vmMain.DcMain.ListTaiQuyDoi.GetEnumerator();
										int num10 = 4;
										while (true)
										{
											switch (num10)
											{
											default:
												if (num11 != 12)
												{
													if (num11 == 992)
													{
														goto IL_0181;
													}
													goto case 0;
												}
												if (!flag5)
												{
													num10 = 1;
													if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
													{
														num10 = 0;
													}
													continue;
												}
												goto case 3;
											case 2:
											case 4:
												flag5 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num11 = 12;
												goto IL_0181;
											case 0:
												current.ReCalculate();
												num10 = 2;
												continue;
											case 3:
												current = enumerator.Current;
												num10 = 0;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
												{
													num10 = 9;
												}
												continue;
											case 1:
												break;
												IL_0181:
												num10 = num11;
												continue;
											}
											break;
										}
									}
									finally
									{
										if (enumerator != null)
										{
											int num12 = 1;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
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
												case 1:
													break;
												case 0:
													goto end_IL_0284;
												}
												cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
												num12 = 0;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
												{
													num12 = 0;
												}
												continue;
												end_IL_0284:
												break;
											}
										}
									}
									goto end_IL_00a3;
								case 16:
									if (flag2)
									{
										num3 = 17;
										continue;
									}
									goto case 10;
								case 1:
									num6 = 0;
									num5 = 5;
									goto IL_009b;
								case 7:
									text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(num6 + 1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A12A28 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
									num3 = 14;
									continue;
								case 14:
									text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, material.Name, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB69366 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
									num3 = 27;
									continue;
								case 26:
									num6++;
									num3 = 24;
									continue;
								case 15:
									num8 = count - 1;
									num3 = 1;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
									{
										num3 = 6;
									}
									continue;
								case 12:
									array = new string[count - 1 + 1];
									num5 = 15;
									goto IL_009b;
								case 17:
									try
									{
										enumerator2 = vmMain.DcMain.ListSlab.GetEnumerator();
										int num14 = 2;
										while (true)
										{
											switch (num14)
											{
											default:
												if (num20 != 12)
												{
													if (num20 == 992)
													{
														goto IL_0403;
													}
													goto case 2;
												}
												if (!flag7)
												{
													num14 = 9;
													if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
													{
														num14 = 4;
													}
													continue;
												}
												goto case 0;
											case 0:
												current2 = enumerator2.Current;
												num14 = 1;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
												{
													num14 = 10;
												}
												continue;
											case 2:
											case 3:
											{
												flag7 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												int num21 = 12;
												if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
												{
													num21 = 8;
												}
												num20 = num21;
												goto IL_0403;
											}
											case 1:
												try
												{
													enumerator3 = current2.ListVatLieuCauTao.GetEnumerator();
													int num15 = 2;
													if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
													{
														num15 = 0;
													}
													while (true)
													{
														switch (num15)
														{
														default:
															if (num17 != 12)
															{
																if (num17 == 992)
																{
																	goto IL_04d3;
																}
																goto case 0;
															}
															goto end_IL_04d7;
														case 0:
														case 2:
															flag6 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator3, CDI77RTwBtuq553njJLC.U5aTwby20NG);
															num15 = 3;
															break;
														case 3:
															if (!flag6)
															{
																int num16 = 0;
																if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
																{
																	num16 = 12;
																}
																num17 = num16;
																goto IL_04d3;
															}
															goto case 4;
														case 4:
															current3 = enumerator3.Current;
															num15 = 1;
															break;
														case 1:
															{
																current3.Recalculate();
																num15 = 6;
																if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
																{
																	num15 = 0;
																}
																break;
															}
															IL_04d3:
															num15 = num17;
															break;
														}
														continue;
														end_IL_04d7:
														break;
													}
												}
												finally
												{
													if (enumerator3 != null)
													{
														int num18 = 7;
														if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
														{
															num18 = 1;
														}
														while (true)
														{
															switch (num18)
															{
															default:
																if (num19 == 989)
																{
																	num18 = num19;
																	continue;
																}
																break;
															case 1:
																break;
															case 0:
																goto end_IL_05eb;
															}
															cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator3, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
															num18 = 5;
															if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
															{
																num18 = 0;
															}
															continue;
															end_IL_05eb:
															break;
														}
													}
												}
												goto case 2;
											case 4:
												break;
												IL_0403:
												num14 = num20;
												continue;
											}
											break;
										}
									}
									finally
									{
										if (enumerator2 != null)
										{
											int num22 = 1;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
											{
												num22 = 1;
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
												case 1:
													cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
													num22 = 0;
													if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
													{
														num22 = 4;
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
								case 19:
									flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(material.DonVi, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x219421FF ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num3 = 21;
									continue;
								case 20:
									if (flag4)
									{
										num3 = 8;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
										{
											num3 = 15;
										}
										continue;
									}
									goto end_IL_00a3;
								case 27:
									text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(material.TrongLuong, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F0B9D ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
									num3 = 19;
									continue;
								case 4:
									flag = count > 0;
									num3 = 16;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
									{
										num3 = 25;
									}
									continue;
								case 21:
									if (flag3)
									{
										num5 = 35;
										goto IL_009b;
									}
									goto case 23;
								case 2:
									SC9PGETh1ifu0IqZrIQG.DwUTAOlWLtI(mol_SYS_Var.SYS_Material_Custom_Path, array, SC9PGETh1ifu0IqZrIQG.bZwThZilFgA);
									num3 = 0;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
									{
										num3 = 35;
									}
									continue;
								case 3:
									num9 = ((vmMain.DcMain.ListSlab.Count > 0) ? 1 : 0);
									goto IL_09f1;
								case 10:
									if (vmMain.DcMain.ListTaiQuyDoi != null)
									{
										num3 = 18;
										continue;
									}
									num7 = 0;
									break;
								case 5:
								case 24:
									if (num6 > num8)
									{
										num3 = 2;
										continue;
									}
									goto case 9;
								case 11:
								case 13:
									text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(material.HSDoTinCay, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
									num3 = 6;
									continue;
								case 0:
									if (vmMain.DcMain.ListSlab != null)
									{
										num3 = 3;
										continue;
									}
									num9 = 0;
									goto IL_09f1;
								case 18:
									num7 = ((vmMain.DcMain.ListTaiQuyDoi.Count > 0) ? 1 : 0);
									break;
								case 6:
									array[num6] = text;
									num3 = 26;
									continue;
								case 25:
									if (flag)
									{
										num3 = 12;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
										{
											num3 = 22;
										}
										continue;
									}
									goto end_IL_00a3;
								case 23:
									text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(unchecked(-(-110217673)) ^ 0x7FC2E6D8 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
									num3 = 11;
									continue;
								case 22:
									goto end_IL_00a3;
									IL_009b:
									num4 = num5;
									goto IL_009f;
									IL_009f:
									num3 = num4;
									continue;
									IL_09f1:
									flag2 = unchecked((byte)num9) != 0;
									num3 = 16;
									continue;
								}
							}
							flag4 = (byte)num7 != 0;
							num3 = 20;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
							{
								num3 = 3;
							}
							continue;
							end_IL_00a3:
							break;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num24 = 2;
						while (true)
						{
							switch (num24)
							{
							case 0:
								return;
							default:
								if (num25 != 990)
								{
									return;
								}
								num24 = num25;
								break;
							case 2:
								BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301F2CE ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0));
								num24 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
								{
									num24 = 5;
								}
								break;
							case 1:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num24 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
								{
									num24 = 0;
								}
								break;
							}
						}
					}
					break;
				case 3:
					break;
				}
				I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
				num2 = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
				{
					num2 = 2;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void g2VosRQuvP(object P_0, RoutedEventArgs P_1)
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
					I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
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

	private void U06oafltXA(object P_0, RoutedEventArgs P_1)
	{
		int num = 3;
		vHieuChinhVatLieu vHieuChinhVatLieu2 = default;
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
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vHieuChinhVatLieu2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						vHieuChinhVatLieu2 = new vHieuChinhVatLieu();
						num3 = 2;
						continue;
					case 2:
						UA5WxCToBWDJVPhFsPdj.DwUTAOlWLtI(vHieuChinhVatLieu2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE9B4C6 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), UA5WxCToBWDJVPhFsPdj.Kq9TobDTqJV);
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 7;
						}
						continue;
					case 0:
						return;
					case 4:
						break;
					case 1:
						tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(vHieuChinhVatLieu2.btnOK, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301D060 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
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
			vHieuChinhVatLieu2.CurrentFunction = 0;
			num = 11;
		}
	}

	private void VSUoeEi7L7(object P_0, RoutedEventArgs P_1)
	{
		int num = 4;
		vHieuChinhVatLieu vHieuChinhVatLieu2 = default;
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
							goto case 4;
						}
						vHieuChinhVatLieu2.CurrentFunction = 1;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vHieuChinhVatLieu2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						if (flag)
						{
							num3 = 5;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
							{
								num3 = 8;
							}
							continue;
						}
						return;
					case 4:
						flag = DcMaterialMgr.IndSelected > -1;
						num3 = 3;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
						UA5WxCToBWDJVPhFsPdj.DwUTAOlWLtI(vHieuChinhVatLieu2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B3293 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), UA5WxCToBWDJVPhFsPdj.Kq9TobDTqJV);
						num3 = 13;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						return;
					case 5:
						vHieuChinhVatLieu2 = new vHieuChinhVatLieu();
						num3 = 2;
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
			tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(vHieuChinhVatLieu2.btnOK, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0A6F2 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
			num = 13;
		}
	}

	private void AoEoM1ChsL(object P_0, RoutedEventArgs P_1)
	{
		int num = 7;
		bool flag = default;
		List<mol_SYS_Type.Material> list = default;
		IEnumerator enumerator2 = default;
		int num12 = default;
		bool flag6 = default;
		object obj = default;
		int num14 = default;
		List<mol_SYS_Type.Material>.Enumerator enumerator = default;
		int num5 = default;
		mol_SYS_Type.Material current = default;
		bool flag2 = default;
		int num8 = default;
		IEnumerator enumerator6 = default;
		int num31 = default;
		IEnumerator<mol_SYS_Type.Wall> enumerator7 = default;
		int num38 = default;
		bool flag14 = default;
		IEnumerator<mol_SYS_Type.VatLieuCauTaoTuong> enumerator8 = default;
		mol_SYS_Type.Wall current4 = default;
		int num35 = default;
		bool flag12 = default;
		mol_SYS_Type.Material material2 = default;
		mol_SYS_Type.VatLieuCauTaoTuong current5 = default;
		bool flag13 = default;
		int num37 = default;
		int num40 = default;
		bool flag11 = default;
		int num42 = default;
		IEnumerator enumerator3 = default;
		int num27 = default;
		bool flag10 = default;
		mol_SYS_Type.Material material = default;
		IEnumerator<mol_SYS_Type.Slab> enumerator4 = default;
		IEnumerator<mol_SYS_Type.VatLieuCauTaoSan> enumerator5 = default;
		mol_SYS_Type.Slab current2 = default;
		int num21 = default;
		bool flag9 = default;
		mol_SYS_Type.VatLieuCauTaoSan current3 = default;
		bool flag8 = default;
		int num24 = default;
		bool flag7 = default;
		int num26 = default;
		int num29 = default;
		MessageBoxResult messageBoxResult = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag3 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num15;
					int num9;
					switch (num3)
					{
					default:
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_0014;
							}
							goto case 15;
						}
						num15 = ((vmMain.DcMain.ListWall.Count > 0) ? 1 : 0);
						goto IL_10a1;
					case 0:
						if (flag)
						{
							num3 = 14;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
							{
								num3 = 3;
							}
							continue;
						}
						return;
					case 12:
						return;
					case 3:
						list = new List<mol_SYS_Type.Material>();
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 18;
						}
						continue;
					case 2:
						try
						{
							enumerator2 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(dtViewMaterial, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num10 = 3;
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
											goto IL_0127;
										}
									}
									else if (!flag6)
									{
										num10 = 5;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
										{
											num10 = 4;
										}
										continue;
									}
									goto case 1;
								case 2:
									list.Add((mol_SYS_Type.Material)obj);
									num10 = 0;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
									{
										num10 = 12;
									}
									continue;
								case 0:
								case 3:
									flag6 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num11 = 12;
									goto IL_0123;
								case 1:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num11 = 2;
									goto IL_0123;
								case 4:
									break;
									IL_0123:
									num12 = num11;
									goto IL_0127;
									IL_0127:
									num10 = num12;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num13;
							if (!(enumerator2 is IDisposable))
							{
								num13 = 8;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
								{
									num13 = 1;
								}
								goto IL_025a;
							}
							goto IL_027e;
							IL_025a:
							while (true)
							{
								switch (num13)
								{
								default:
									if (num14 == 990)
									{
										goto IL_0256;
									}
									goto end_IL_025a;
								case 0:
									break;
								case 1:
									goto end_IL_025a;
								case 2:
									goto end_IL_025a;
								}
								goto IL_027e;
								IL_0256:
								num13 = num14;
								continue;
								end_IL_025a:
								break;
							}
							goto end_IL_021d;
							IL_027e:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num13 = 2;
							goto IL_025a;
							end_IL_021d:;
						}
						goto case 15;
					case 13:
						num9 = ((vmMain.DcMain.ListSlab.Count > 0) ? 1 : 0);
						goto IL_1094;
					case 5:
						try
						{
							enumerator = list.GetEnumerator();
							int num4 = 4;
							while (true)
							{
								switch (num4)
								{
								default:
									switch (num5)
									{
									case 992:
										break;
									default:
										return;
									case 12:
										DcMaterialMgr.ListMaterial.Remove(current);
										num4 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
										{
											num4 = 1;
										}
										goto end_IL_030b;
									}
									goto IL_0307;
								case 1:
								case 4:
									flag2 = enumerator.MoveNext();
									num4 = 12;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
									{
										num4 = 0;
									}
									break;
								case 0:
									if (!flag2)
									{
										num4 = 3;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
										{
											num4 = 5;
										}
										break;
									}
									goto case 2;
								case 2:
								{
									current = enumerator.Current;
									int num6 = 2;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
									{
										num6 = 12;
									}
									num5 = num6;
									goto IL_0307;
								}
								case 3:
									return;
									IL_0307:
									num4 = num5;
									break;
									end_IL_030b:
									break;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
							{
								num7 = 2;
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
					case 11:
						try
						{
							enumerator6 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(dtViewMaterial, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num30 = 3;
							while (true)
							{
								switch (num30)
								{
								default:
									if (num31 != 12)
									{
										if (num31 != 992)
										{
											break;
										}
										goto IL_049d;
									}
									try
									{
										enumerator7 = vmMain.DcMain.ListWall.GetEnumerator();
										int num32 = 3;
										while (true)
										{
											switch (num32)
											{
											default:
												if (num38 != 12)
												{
													if (num38 == 992)
													{
														goto IL_0505;
													}
													goto case 0;
												}
												if (!flag14)
												{
													num32 = 2;
													continue;
												}
												break;
											case 4:
												try
												{
													enumerator8 = current4.ListVatLieuCauTao.GetEnumerator();
													int num33 = 0;
													if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
													{
														num33 = 1;
													}
													while (true)
													{
														switch (num33)
														{
														default:
															if (num35 != 15)
															{
																if (num35 == 995)
																{
																	goto IL_057f;
																}
																goto case 6;
															}
															return;
														case 7:
															flag12 = SxM5HgTo8KPMroPqxdfJ.DwUTAOlWLtI(material2, current5.VatLieu, SxM5HgTo8KPMroPqxdfJ.K05ToUkx9lo);
															num33 = 2;
															continue;
														case 2:
															if (flag12)
															{
																num33 = 4;
																continue;
															}
															goto case 1;
														case 1:
														case 5:
															flag13 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator8, CDI77RTwBtuq553njJLC.U5aTwby20NG);
															num33 = 6;
															continue;
														case 4:
														{
															BqkURAMo8JWFFFqJQH.tW5XGBRZ9(FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA5635 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), material2.Name, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EBBE9 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC));
															int num34 = 5;
															if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
															{
																num34 = 15;
															}
															num35 = num34;
															goto IL_057f;
														}
														case 6:
															if (!flag13)
															{
																num33 = 4;
																if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
																{
																	num33 = 0;
																}
																continue;
															}
															break;
														case 3:
															break;
														case 0:
															goto end_IL_0583;
															IL_057f:
															num33 = num35;
															continue;
														}
														current5 = enumerator8.Current;
														num33 = 7;
														if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
														{
															num33 = 1;
														}
														continue;
														end_IL_0583:
														break;
													}
												}
												finally
												{
													if (enumerator8 != null)
													{
														int num36 = 0;
														if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
														{
															num36 = 4;
														}
														while (true)
														{
															switch (num36)
															{
															default:
																if (num37 == 989)
																{
																	num36 = num37;
																	continue;
																}
																break;
															case 0:
																cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator8, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																num36 = 1;
																if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
																{
																	num36 = 6;
																}
																continue;
															case 1:
																break;
															}
															break;
														}
													}
												}
												goto case 0;
											case 0:
											case 3:
												flag14 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator7, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num38 = 12;
												goto IL_0505;
											case 1:
												break;
											case 2:
												goto end_IL_0509;
												IL_0505:
												num32 = num38;
												continue;
											}
											current4 = enumerator7.Current;
											num32 = 4;
											continue;
											end_IL_0509:
											break;
										}
									}
									finally
									{
										int num39;
										if (enumerator7 == null)
										{
											num39 = 1;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
											{
												num39 = 2;
											}
											goto IL_0847;
										}
										goto IL_086b;
										IL_0847:
										while (true)
										{
											switch (num39)
											{
											default:
												if (num40 == 990)
												{
													goto IL_0843;
												}
												goto end_IL_0847;
											case 2:
												break;
											case 1:
												goto end_IL_0847;
											case 0:
												goto end_IL_0847;
											}
											goto IL_086b;
											IL_0843:
											num39 = num40;
											continue;
											end_IL_0847:
											break;
										}
										goto end_IL_080f;
										IL_086b:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator7, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num39 = 0;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
										{
											num39 = 2;
										}
										goto IL_0847;
										end_IL_080f:;
									}
									break;
								case 0:
									if (!flag11)
									{
										num30 = 4;
										continue;
									}
									goto case 1;
								case 1:
									material2 = (mol_SYS_Type.Material)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator6, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num31 = 12;
									goto IL_049d;
								case 2:
								case 3:
									break;
								case 4:
									goto end_IL_04a1;
									IL_049d:
									num30 = num31;
									continue;
								}
								flag11 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator6, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num30 = 4;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
								{
									num30 = 0;
								}
								continue;
								end_IL_04a1:
								break;
							}
						}
						finally
						{
							if (enumerator6 is IDisposable)
							{
								int num41 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
								{
									num41 = 3;
								}
								while (true)
								{
									switch (num41)
									{
									default:
										if (num42 == 989)
										{
											num41 = num42;
											continue;
										}
										break;
									case 0:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator6 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num41 = 2;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
										{
											num41 = 1;
										}
										continue;
									case 1:
										break;
									}
									break;
								}
							}
						}
						goto case 16;
					case 8:
						try
						{
							enumerator3 = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(dtViewMaterial, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num16 = 3;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num16 = 1;
							}
							while (true)
							{
								switch (num16)
								{
								default:
									if (num27 != 12)
									{
										if (num27 == 992)
										{
											goto IL_0a19;
										}
										goto case 1;
									}
									if (!flag10)
									{
										num16 = 3;
										continue;
									}
									goto case 4;
								case 4:
									material = (mol_SYS_Type.Material)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator3, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num16 = 11;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
									{
										num16 = 0;
									}
									continue;
								case 1:
								case 2:
									flag10 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator3, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num27 = 12;
									goto IL_0a19;
								case 0:
									try
									{
										enumerator4 = vmMain.DcMain.ListSlab.GetEnumerator();
										int num17 = 2;
										while (true)
										{
											IL_0aec:
											int num18 = num17;
											while (true)
											{
												IL_0af0:
												int num19 = num18;
												while (true)
												{
													switch (num19)
													{
													default:
														if (num18 != 12)
														{
															if (num18 == 992)
															{
																goto IL_0af0;
															}
															goto case 1;
														}
														try
														{
															enumerator5 = current2.ListVatLieuCauTao.GetEnumerator();
															int num20 = 6;
															while (true)
															{
																int num22;
																switch (num20)
																{
																default:
																	if (num21 != 15)
																	{
																		if (num21 == 995)
																		{
																			goto IL_0bcb;
																		}
																		goto case 2;
																	}
																	flag9 = SxM5HgTo8KPMroPqxdfJ.DwUTAOlWLtI(material, current3.VatLieu, SxM5HgTo8KPMroPqxdfJ.K05ToUkx9lo);
																	num20 = 2;
																	continue;
																case 5:
																	BqkURAMo8JWFFFqJQH.tW5XGBRZ9(FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EC9E7 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), material.Name, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6EB3C ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC));
																	num20 = 3;
																	if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
																	{
																		num20 = 13;
																	}
																	continue;
																case 4:
																	if (!flag8)
																	{
																		num20 = 5;
																		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
																		{
																			num20 = 1;
																		}
																		continue;
																	}
																	goto case 7;
																case 7:
																	current3 = enumerator5.Current;
																	num22 = 15;
																	goto IL_0bc7;
																case 2:
																	if (!flag9)
																	{
																		break;
																	}
																	num22 = 5;
																	goto IL_0bc7;
																case 0:
																case 6:
																	break;
																case 3:
																	return;
																case 1:
																	goto end_IL_0bcf;
																	IL_0bc7:
																	num21 = num22;
																	goto IL_0bcb;
																	IL_0bcb:
																	num20 = num21;
																	continue;
																}
																flag8 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator5, CDI77RTwBtuq553njJLC.U5aTwby20NG);
																num20 = 4;
																if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
																{
																	num20 = 9;
																}
																continue;
																end_IL_0bcf:
																break;
															}
														}
														finally
														{
															if (enumerator5 != null)
															{
																int num23 = 6;
																if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
																{
																	num23 = 0;
																}
																while (true)
																{
																	switch (num23)
																	{
																	default:
																		if (num24 == 989)
																		{
																			num23 = num24;
																			continue;
																		}
																		break;
																	case 0:
																		cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator5, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																		num23 = 6;
																		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
																		{
																			num23 = 1;
																		}
																		continue;
																	case 1:
																		break;
																	}
																	break;
																}
															}
														}
														goto case 2;
													case 2:
													case 4:
														flag7 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator4, CDI77RTwBtuq553njJLC.U5aTwby20NG);
														num17 = 3;
														break;
													case 1:
														current2 = enumerator4.Current;
														num17 = 12;
														if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
														{
															num17 = 0;
														}
														break;
													case 3:
														if (!flag7)
														{
															num19 = 0;
															if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
															{
																num19 = 7;
															}
															continue;
														}
														goto case 1;
													case 0:
														goto end_IL_0af4;
													}
													goto IL_0aec;
													continue;
													end_IL_0af4:
													break;
												}
												break;
											}
											break;
										}
									}
									finally
									{
										if (enumerator4 != null)
										{
											int num25 = 0;
											if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
											{
												num25 = 6;
											}
											while (true)
											{
												switch (num25)
												{
												default:
													if (num26 == 989)
													{
														num25 = num26;
														continue;
													}
													break;
												case 0:
													cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator4, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
													num25 = 3;
													if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
													{
														num25 = 1;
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
								case 3:
									break;
									IL_0a19:
									num16 = num27;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num28;
							if (!(enumerator3 is IDisposable))
							{
								num28 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
								{
									num28 = 5;
								}
								goto IL_0ee2;
							}
							goto IL_0f2a;
							IL_0ee2:
							while (true)
							{
								switch (num28)
								{
								default:
									if (num29 == 990)
									{
										goto IL_0ede;
									}
									goto end_IL_0ee2;
								case 1:
									goto end_IL_0ee2;
								case 2:
									break;
								case 0:
									goto end_IL_0ee2;
								}
								goto IL_0f2a;
								IL_0ede:
								num28 = num29;
								continue;
								end_IL_0ee2:
								break;
							}
							goto end_IL_0ea5;
							IL_0f2a:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator3 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num28 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
							{
								num28 = 1;
							}
							goto IL_0ee2;
							end_IL_0ea5:;
						}
						goto case 1;
					case 15:
						num = 5;
						break;
					case 1:
						if (vmMain.DcMain.ListWall != null)
						{
							num = 24;
							break;
						}
						num15 = 0;
						goto IL_10a1;
					case 14:
						if (vmMain.DcMain.ListSlab != null)
						{
							num3 = 13;
							continue;
						}
						num9 = 0;
						goto IL_1094;
					case 16:
						messageBoxResult = BqkURAMo8JWFFFqJQH.ghaUS24Oh(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1525897986 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870));
						num3 = 9;
						continue;
					case 6:
						if (!flag4)
						{
							num = 12;
							break;
						}
						goto case 14;
					case 4:
						if (flag5)
						{
							num3 = 8;
							continue;
						}
						goto case 1;
					case 17:
						return;
					case 7:
						flag4 = DcMaterialMgr.IndSelected > -1;
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 5;
						}
						continue;
					case 10:
						if (flag3)
						{
							num3 = 11;
							continue;
						}
						goto case 16;
					case 9:
						{
							flag = messageBoxResult == MessageBoxResult.Yes;
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
							{
								num3 = 17;
							}
							continue;
						}
						IL_1094:
						flag5 = (byte)num9 != 0;
						num3 = 4;
						continue;
						IL_10a1:
						flag3 = (byte)num15 != 0;
						num3 = 10;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num3 = 14;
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

	private void hYwovBBcjo(object P_0, MouseButtonEventArgs P_1)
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
					VSUoeEi7L7(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
					num2 = 2;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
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

	private void fktoghPCet(object P_0, KeyEventArgs P_1)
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
						return;
					case 3:
						break;
					case 1:
						flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Delete;
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						if (!flag)
						{
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
							{
								num3 = 2;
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
			AoEoM1ChsL(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
			num = 10;
		}
	}

	private void qh9odbHUi5(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		vMaterialLibrary vMaterialLibrary2 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
					vMaterialLibrary2 = new vMaterialLibrary();
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vMaterialLibrary2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
					num2 = 1;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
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

	private void qfPo8qhNCb(object P_0, KeyEventArgs P_1)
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
					case 0:
						break;
					case 1:
						if (!flag)
						{
							return;
						}
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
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
			g2VosRQuvP(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
			num = 9;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		int num = 4;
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
						if (num2 == 12)
						{
							return;
						}
						goto end_IL_0014;
					case 1:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						if (contentLoaded)
						{
							break;
						}
						goto case 5;
					case 0:
						return;
					case 4:
						contentLoaded = _contentLoaded;
						num3 = 3;
						continue;
					case 5:
						_contentLoaded = true;
						num3 = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x29972C21 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), UriKind.Relative);
						num3 = 5;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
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
				if (num2 != 993)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 12;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
			{
				num = 2;
			}
		}
	}

	void IComponentConnector.InitializeComponent()
	{
		//ILSpy generated this explicit interface implementation from .override directive in InitializeComponent
		this.InitializeComponent();
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	public void System_Windows_Markup_IComponentConnector_Connect(int connectionId, object target)
	{
		int num = 25;
		bool flag4 = default;
		bool flag2 = default;
		bool flag5 = default;
		bool flag = default;
		bool flag6 = default;
		bool flag7 = default;
		bool flag3 = default;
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
						if (num2 != 42)
						{
							goto end_IL_0014;
						}
						if (!flag4)
						{
							num3 = 33;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num3 = 13;
							}
							continue;
						}
						goto case 34;
					case 15:
						return;
					case 29:
						if (!flag2)
						{
							num3 = 8;
							continue;
						}
						goto case 27;
					case 30:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, FWyofsohJD, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 23;
						}
						continue;
					case 23:
						return;
					case 1:
					case 13:
						flag5 = connectionId == 7;
						num3 = 16;
						continue;
					case 33:
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						goto case 4;
					case 34:
						dtViewMaterial = (DataGrid)target;
						num3 = 18;
						continue;
					case 0:
						btnOK = (Button)target;
						num3 = 30;
						continue;
					case 27:
						btnAdd = (Button)target;
						num3 = 23;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
						{
							num3 = 2;
						}
						continue;
					case 24:
						if (!flag6)
						{
							num3 = 26;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 30;
							}
							continue;
						}
						goto case 21;
					case 28:
						if (flag7)
						{
							num3 = 35;
							continue;
						}
						goto case 12;
					case 6:
					case 14:
						flag7 = connectionId == 4;
						num = 28;
						break;
					case 10:
						flag4 = connectionId == 6;
						num = 2;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num = 42;
						}
						break;
					case 25:
						flag6 = connectionId == 1;
						num3 = 24;
						continue;
					case 16:
						if (!flag5)
						{
							num3 = 32;
							continue;
						}
						goto case 0;
					case 12:
						flag3 = connectionId == 5;
						num3 = 31;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 23;
						}
						continue;
					case 18:
						return;
					case 31:
						if (flag3)
						{
							num3 = 22;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 10;
					case 5:
						btnLibrary = (Button)target;
						num3 = 20;
						continue;
					case 9:
						return;
					case 17:
					case 26:
						flag2 = connectionId == 2;
						num3 = 29;
						continue;
					case 20:
						return;
					case 2:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnAdd, U06oafltXA, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 15;
						continue;
					case 19:
						return;
					case 8:
					case 11:
						flag = connectionId == 3;
						num3 = 33;
						continue;
					case 4:
						btnDelete = (Button)target;
						num3 = 22;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 21;
						}
						continue;
					case 35:
						btnEdit = (Button)target;
						num3 = 9;
						continue;
					case 22:
						return;
					case 21:
						JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI((vMaterialManager)target, qfPo8qhNCb, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
						num3 = 19;
						continue;
					case 7:
						return;
					case 3:
					case 32:
						_contentLoaded = true;
						num3 = 7;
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

	static vMaterialManager()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool e77QsETMJBgTELRpeliy()
	{
		return MK7DY7TMGJyg1NSEKPk0 == null;
	}

	internal static vMaterialManager MhSkQkTMFv8qcieSCM5w()
	{
		return MK7DY7TMGJyg1NSEKPk0;
	}
}
