using System;
using System.CodeDom.Compiler;
using System.Collections;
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
public class vLiveLoadLibrary : Window, IComponentConnector
{
	private vmLiveLoadLibrary DcLiveLoadLibrary;

	[AccessedThroughProperty("lstLiveLoad")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DataGrid _lstLiveLoad;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	private bool _contentLoaded;

	internal static vLiveLoadLibrary o0W2VZTMmFCCt4YwLm9Y;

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
						num2 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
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
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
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
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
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

	public vLiveLoadLibrary()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 0;
		if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
		{
			num = 6;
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
			case 1:
				return;
			case 0:
				DcLiveLoadLibrary = vmLiveLoadLibrary.DcLiveLoadLibrary;
				num = 2;
				break;
			case 2:
				InitializeComponent();
				num = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
				{
					num = 1;
				}
				break;
			}
		}
	}

	private void KrqT6WoNl8(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		int num5 = default;
		string[] array2 = default;
		string[] array3 = default;
		int num4 = default;
		mol_SYS_Type.LiveLoad liveLoad = default;
		string[] array = default;
		bool flag3 = default;
		string text = default;
		bool flag2 = default;
		int num8 = default;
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
					try
					{
						bool flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(mol_SYS_Var.SYS_LiveLoad_Default_Path, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						int num3 = 19;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 2;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num5 != 36)
								{
									if (num5 == 1016)
									{
										goto IL_0078;
									}
									goto case 15;
								}
								array2 = array3;
								num3 = 8;
								continue;
							case 3:
							case 21:
								num4 = checked(num4 + 1);
								num3 = 9;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
								{
									num3 = 13;
								}
								continue;
							case 5:
								liveLoad.PhanLoai = array[3];
								num3 = 13;
								continue;
							case 19:
								if (!flag)
								{
									num3 = 20;
									continue;
								}
								break;
							case 16:
								liveLoad.PhanDaiHan = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(array[6], bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1);
								num3 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
								{
									num3 = 2;
								}
								continue;
							case 8:
								num4 = 0;
								num3 = 19;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
								{
									num3 = 0;
								}
								continue;
							case 1:
								liveLoad.KyHieuKhuVuc = array[1];
								num3 = 24;
								continue;
							case 18:
							case 20:
								BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2111517 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
								num3 = 7;
								continue;
							case 26:
								DcLiveLoadLibrary.ListLiveLoad.Add(liveLoad);
								num3 = 34;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
								{
									num3 = 3;
								}
								continue;
							case 12:
								flag3 = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(array[0], bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) != 10.0;
								num3 = 23;
								continue;
							case 15:
							case 17:
								text = array2[num4];
								num3 = 35;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
								{
									num3 = 27;
								}
								continue;
							case 27:
								array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { '$' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
								num3 = 12;
								continue;
							case 22:
								liveLoad.HSDoTinCay = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(array[5], bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1);
								num3 = 16;
								continue;
							case 10:
								liveLoad.ID = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(array[0], Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
								num3 = 1;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
								{
									num3 = 15;
								}
								continue;
							case 4:
							{
								DcLiveLoadLibrary.ListLiveLoad = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.LiveLoad>();
								int num6 = 36;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
								{
									num6 = 10;
								}
								num5 = num6;
								goto IL_0078;
							}
							case 11:
								if (flag2)
								{
									num3 = 15;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
									{
										num3 = 4;
									}
									continue;
								}
								return;
							case 28:
								return;
							case 23:
								if (!flag3)
								{
									num3 = 21;
									continue;
								}
								goto case 14;
							case 0:
							case 9:
								flag2 = num4 < array2.Length;
								num3 = 6;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
								{
									num3 = 11;
								}
								continue;
							case 13:
								liveLoad.TaiPhanBoTieuChuan = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(array[4], bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1);
								num3 = 22;
								continue;
							case 24:
								liveLoad.TenKhuVuc = array[2];
								num3 = 0;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
								{
									num3 = 5;
								}
								continue;
							case 14:
								liveLoad = new mol_SYS_Type.LiveLoad();
								num3 = 5;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
								{
									num3 = 10;
								}
								continue;
							case 7:
								return;
							case 2:
								liveLoad.TaiPhanBoTinhToan = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(array[7], bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1);
								num3 = 26;
								continue;
							case 25:
								break;
							case 6:
								return;
								IL_0078:
								num3 = num5;
								continue;
							}
							array3 = rg4XsKTTQr21BCUV8PhC.DwUTAOlWLtI(mol_SYS_Var.SYS_LiveLoad_Default_Path, rg4XsKTTQr21BCUV8PhC.e9FTTGjacEW);
							num3 = 31;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
							{
								num3 = 4;
							}
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num7 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num7 = 7;
						}
						while (true)
						{
							switch (num7)
							{
							default:
								if (num8 == 990)
								{
									num7 = num8;
									break;
								}
								return;
							case 1:
								BqkURAMo8JWFFFqJQH.mOULenw6p(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D040AE ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763));
								num7 = 2;
								break;
							case 2:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num7 = 7;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
								{
									num7 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					}
				case 2:
					num2 = 6;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
					{
						num2 = 1;
					}
					break;
				case 0:
					return;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void QJxTOMChsG(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		IEnumerator enumerator = default;
		int num6 = default;
		bool flag = default;
		mol_SYS_Type.LiveLoad liveLoad = default;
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
						if (num2 != 10)
						{
							goto end_IL_0014;
						}
						try
						{
							enumerator = YjOtf9TokODhspCwqJOw.DwUTAOlWLtI(VeoloBTon3mXfVNtoX1n.DwUTAOlWLtI(lstLiveLoad, VeoloBTon3mXfVNtoX1n.EghTo0w6dNR), YjOtf9TokODhspCwqJOw.fJoTo3rK4TH);
							int num4 = 4;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 != 12)
									{
										if (num6 == 992)
										{
											goto IL_00f3;
										}
										goto case 3;
									}
									if (!flag)
									{
										num4 = 1;
										if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
										{
											num4 = 3;
										}
										continue;
									}
									break;
								case 0:
									vmLiveLoadManager.DcLiveLoadManager.ListLiveLoad.Add((mol_SYS_Type.LiveLoad)liveLoad.Copy());
									num4 = 3;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num4 = 9;
									}
									continue;
								case 2:
									break;
								case 3:
								case 4:
								{
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									int num5 = 10;
									if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
									{
										num5 = 12;
									}
									num6 = num5;
									goto IL_00f3;
								}
								case 1:
									goto end_IL_00f7;
									IL_00f3:
									num4 = num6;
									continue;
								}
								liveLoad = (mol_SYS_Type.LiveLoad)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num4 = 12;
								if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
								{
									num4 = 0;
								}
								continue;
								end_IL_00f7:
								break;
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 2;
								goto IL_0243;
							}
							goto IL_0267;
							IL_0267:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num7 = 1;
							}
							goto IL_0243;
							IL_0243:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_023f;
									}
									goto end_IL_0243;
								case 0:
									break;
								case 2:
									goto end_IL_0243;
								case 1:
									goto end_IL_0243;
								}
								goto IL_0267;
								IL_023f:
								num7 = num8;
								continue;
								end_IL_0243:
								break;
							}
						}
						goto case 3;
					case 1:
						break;
					case 2:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 7;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						vmLiveLoadManager.DcLiveLoadManager.ReListLiveLoad();
						num3 = 9;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 2;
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
				if (num2 != 991)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 10;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
			{
				num = 9;
			}
		}
	}

	private void Ow9TQqwZYk(object P_0, RoutedEventArgs P_1)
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
					num2 = 4;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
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

	private void Hy0TGCx7dc(object P_0, KeyEventArgs P_1)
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
							goto end_IL_0014;
						}
						if (!flag)
						{
							num3 = 3;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 2;
					case 3:
						return;
					case 2:
						Ow9TQqwZYk(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
						num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						return;
					case 1:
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
			flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
			num = 8;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
			{
				num = 10;
			}
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		int num = 2;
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
							goto case 3;
						}
						return;
					case 1:
						if (contentLoaded)
						{
							goto end_IL_0010;
						}
						goto case 3;
					case 3:
						_contentLoaded = true;
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 6;
						}
						break;
					case 4:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 5;
						break;
					case 0:
						uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA17EB ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), UriKind.Relative);
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 4;
						}
						break;
					case 5:
						return;
					case 2:
						contentLoaded = _contentLoaded;
						num3 = 8;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 1;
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
		int num = 18;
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
							goto case 4;
						}
						return;
					case 19:
						return;
					case 15:
						if (!flag3)
						{
							num3 = 20;
							continue;
						}
						goto case 5;
					case 21:
						if (!flag4)
						{
							num3 = 4;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
							{
								num3 = 18;
							}
							continue;
						}
						goto case 1;
					case 11:
						break;
					case 10:
					case 20:
						flag2 = connectionId == 4;
						num3 = 6;
						continue;
					case 0:
						btnCancel = (Button)target;
						num3 = 6;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 3;
						}
						continue;
					case 13:
						JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI((vLiveLoadLibrary)target, Hy0TGCx7dc, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
						num3 = 9;
						continue;
					case 17:
						if (flag)
						{
							num3 = 13;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 20;
							}
							continue;
						}
						goto case 14;
					case 5:
						btnOK = (Button)target;
						num3 = 11;
						continue;
					case 14:
						flag4 = connectionId == 2;
						num3 = 15;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 21;
						}
						continue;
					case 3:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnCancel, Ow9TQqwZYk, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 13;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
						{
							num3 = 2;
						}
						continue;
					case 7:
						return;
					case 16:
						_contentLoaded = true;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num3 = 14;
						}
						continue;
					case 1:
						lstLiveLoad = (DataGrid)target;
						num3 = 19;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						return;
					case 12:
						return;
					case 9:
						pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI((vLiveLoadLibrary)target, KrqT6WoNl8, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
						num3 = 7;
						continue;
					case 6:
						if (flag2)
						{
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 16;
					case 4:
					case 8:
						flag3 = connectionId == 3;
						num3 = 15;
						continue;
					case 18:
						flag = connectionId == 1;
						num3 = 17;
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
			itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, QJxTOMChsG, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
			num = 28;
		}
	}

	void IComponentConnector.Connect(int connectionId, object target)
	{
		//ILSpy generated this explicit interface implementation from .override directive in System_Windows_Markup_IComponentConnector_Connect
		this.System_Windows_Markup_IComponentConnector_Connect(connectionId, target);
	}

	static vLiveLoadLibrary()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool pvnLv8TMtZMxZK5M1QTu()
	{
		return o0W2VZTMmFCCt4YwLm9Y == null;
	}

	internal static vLiveLoadLibrary bKI8AMTMqMUTcFkGHwa3()
	{
		return o0W2VZTMmFCCt4YwLm9Y;
	}
}
