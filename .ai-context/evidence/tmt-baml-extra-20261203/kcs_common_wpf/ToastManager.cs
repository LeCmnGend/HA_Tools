using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common_wpf;

public class ToastManager
{
	public enum ENUM_ToastType
	{
		Info,
		Success,
		Warning,
		Error
	}

	private static Dictionary<Window, Grid> ToastLayerMap;

	private static Dictionary<Window, StackPanel> ToastStackMap;

	private static ToastManager cIeb3jwieTMZv3V13VkX;

	static ToastManager()
	{
		int num = 4;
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
					case 1:
						break;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						ToastLayerMap = new Dictionary<Window, Grid>();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 8;
						}
						continue;
					case 0:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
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
			ToastStackMap = new Dictionary<Window, StackPanel>();
			num = 11;
		}
	}

	public ToastManager()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
		{
			num = 4;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				return;
			}
			if (num2 == 988)
			{
				num = num2;
				continue;
			}
			return;
		}
	}

	public static void Show(Window window, string message, ENUM_ToastType type = ENUM_ToastType.Success, int offsetY = 30, int durationSeconds = 3, Action onClosed = null)
	{
		int num = 4;
		bool flag = default;
		ctrToastControl ctrToastControl2 = default;
		StackPanel value = default;
		Grid grid = default;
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
							goto case 4;
						}
						if (!flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 6;
					case 3:
						ctrToastControl2 = new ctrToastControl();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
					{
						StackPanel stackPanel = new StackPanel();
						hhsniBTBzwGijOH26hS4.DwUTAOlWLtI(stackPanel, VerticalAlignment.Top, hhsniBTBzwGijOH26hS4.FKNTbAdE2mQ);
						vF181uThYNQRIQugR2mM.DwUTAOlWLtI(stackPanel, HorizontalAlignment.Right, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
						kQwXdJThM87HuaAnbtTG.DwUTAOlWLtI(stackPanel, new Thickness(0.0, 5.0, 5.0, 0.0), kQwXdJThM87HuaAnbtTG.TX0Thv8nlGs);
						value = stackPanel;
						num3 = 2;
						continue;
					}
					case 9:
						kQwXdJThM87HuaAnbtTG.DwUTAOlWLtI(ctrToastControl2, new Thickness(0.0, offsetY, 0.0, 0.0), kQwXdJThM87HuaAnbtTG.TX0Thv8nlGs);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						return;
					case 8:
						vF181uThYNQRIQugR2mM.DwUTAOlWLtI(ctrToastControl2, HorizontalAlignment.Right, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
						num3 = 9;
						continue;
					case 4:
						grid = lhSkQsHdPS(window);
						num3 = 3;
						continue;
					case 5:
					case 7:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(value, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ctrToastControl2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 11;
						continue;
					case 2:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(grid, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), value, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 10;
						continue;
					case 10:
						ToastStackMap[window] = value;
						num3 = 5;
						continue;
					case 11:
						ctrToastControl2.Show(message, (int)type, (ENUM_ToastType)durationSeconds, onClosed);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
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
			flag = !ToastStackMap.TryGetValue(window, out value);
			num = 18;
		}
	}

	private static Grid lhSkQsHdPS(object P_0)
	{
		int num = 2;
		bool flag2 = default;
		Grid grid = default;
		bool flag = default;
		Grid result = default;
		UIElement uIElement = default;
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
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						goto case 4;
					case 8:
						if (!flag2)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto case 14;
					case 13:
						grid = new Grid();
						num = 7;
						break;
					case 2:
						flag = ToastLayerMap.ContainsKey((Window)P_0);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 14;
						}
						continue;
					case 4:
					case 5:
						return result;
					case 9:
					case 12:
						tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(P_0, grid, tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(P_0, null, tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
						{
							num3 = 13;
						}
						continue;
					case 7:
						flag2 = uIElement != null;
						num3 = 8;
						continue;
					case 15:
						result = ToastLayerMap[(Window)P_0];
						num = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num = 22;
						}
						break;
					case 0:
						ToastLayerMap[(Window)P_0] = grid;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
						if (!flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 15;
					case 10:
						result = grid;
						num3 = 5;
						continue;
					case 14:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(grid, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), uIElement, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 12;
						continue;
					case 6:
					case 11:
						uIElement = nDxKC4TnpYfCqV9ENrhf.DwUTAOlWLtI(P_0, nDxKC4TnpYfCqV9ENrhf.v50TnVmXTm9) as UIElement;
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
		}
	}

	internal static bool ThG7rHwiMV4FAMZNlgsg()
	{
		return cIeb3jwieTMZv3V13VkX == null;
	}

	internal static ToastManager LVWHw2wivJAjdS4KOVG0()
	{
		return cIeb3jwieTMZv3V13VkX;
	}
}
