using System;
using System.Collections.Generic;
using System.Windows;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using kcs_common;

namespace kp0nATMcSaFN1NasJsX;

[StandardModule]
internal sealed class zbsar9M0UTsQxDPW21v
{
	internal static zbsar9M0UTsQxDPW21v ieukZxwL1IKbdLFfwQKj;

	public static clsSYS_TYPE.cSTR_Point SY0MEwPDcE(this Point P_0)
	{
		int num = 1;
		clsSYS_TYPE.cSTR_Point result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0025;
				case 0:
				case 2:
					return result;
				case 1:
					break;
				}
				goto IL_003b;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_003b;
				IL_003b:
				result = new clsSYS_TYPE.cSTR_Point(new decimal(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_0, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj)), new decimal(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_0, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu)));
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public static Point IA9MDvYb1F(this object P_0)
	{
		int num = 2;
		Point result = default;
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
					result = new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_Point)P_0).X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_Point)P_0).Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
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

	public static List<Point> xouMRsccuR(this List<clsSYS_TYPE.cSTR_Point> P_0)
	{
		int num = 2;
		List<Point> result = default;
		List<Point> list = default;
		List<clsSYS_TYPE.cSTR_Point>.Enumerator enumerator = default;
		int num4 = default;
		clsSYS_TYPE.cSTR_Point current = default;
		bool flag = default;
		int num6 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_002d;
				case 0:
				case 4:
					return result;
				case 2:
					list = new List<Point>();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
					{
						num2 = 2;
					}
					continue;
				case 1:
					try
					{
						enumerator = P_0.GetEnumerator();
						int num3 = 3;
						while (true)
						{
							switch (num3)
							{
							default:
								switch (num4)
								{
								case 992:
									break;
								default:
									goto end_IL_00b3;
								case 12:
									list.Add(IA9MDvYb1F(current));
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
									{
										num3 = 3;
									}
									continue;
								}
								goto IL_00af;
							case 4:
								current = enumerator.Current;
								num4 = 12;
								goto IL_00af;
							case 1:
							case 3:
								flag = enumerator.MoveNext();
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
								{
									num3 = 0;
								}
								continue;
							case 0:
								if (!flag)
								{
									num3 = 2;
									continue;
								}
								goto case 4;
							case 2:
								break;
								IL_00af:
								num3 = num4;
								continue;
								end_IL_00b3:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						int num5 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num5 = 0;
						}
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 988)
								{
									num5 = num6;
									continue;
								}
								break;
							case 0:
								break;
							}
							break;
						}
					}
					break;
				case 3:
					break;
				}
				goto IL_020c;
				IL_002d:
				if (num == 992)
				{
					break;
				}
				goto IL_020c;
				IL_020c:
				result = list;
				num2 = 4;
			}
		}
	}

	static zbsar9M0UTsQxDPW21v()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool OaNju7wLZIntrNZE2XJF()
	{
		return ieukZxwL1IKbdLFfwQKj == null;
	}

	internal static zbsar9M0UTsQxDPW21v mG48bVwLx6PpyH2CRhO8()
	{
		return ieukZxwL1IKbdLFfwQKj;
	}
}
