using System;
using System.Collections.Generic;
using System.Windows;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using kcs_common;

namespace YH60G9VMQJk6rvf37Bq;

[StandardModule]
internal sealed class zlB1lxVe4GWSFL0kjRq
{
	private static zlB1lxVe4GWSFL0kjRq SK8EsZwnfIZgspNp7cnI;

	public static clsSYS_TYPE.cSTR_Point U16VvVeIc7(this Point P_0)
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
				case 1:
					result = new clsSYS_TYPE.cSTR_Point(new decimal(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_0, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj)), new decimal(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_0, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu)));
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_0081;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0081;
				IL_0081:
				return result;
			}
		}
	}

	public static Point YA1VgVO99X(this object P_0)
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
						break;
					}
					goto case 2;
				case 2:
					result = new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_Point)P_0).X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_Point)P_0).Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static List<Point> qgLVdpnJHy(this List<clsSYS_TYPE.cSTR_Point> P_0)
	{
		int num = 4;
		List<clsSYS_TYPE.cSTR_Point>.Enumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		clsSYS_TYPE.cSTR_Point current = default;
		List<Point> list = default;
		int num7 = default;
		List<Point> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 992)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 3:
					try
					{
						enumerator = P_0.GetEnumerator();
						int num3 = 3;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num5 != 12)
								{
									if (num5 == 992)
									{
										goto IL_0061;
									}
									goto case 1;
								}
								goto end_IL_0065;
							case 1:
							case 3:
								flag = enumerator.MoveNext();
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
								{
									num3 = 0;
								}
								break;
							case 2:
								current = enumerator.Current;
								num3 = 4;
								break;
							case 4:
								list.Add(YA1VgVO99X(current));
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
								{
									num3 = 1;
								}
								break;
							case 0:
								{
									if (!flag)
									{
										int num4 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
										{
											num4 = 10;
										}
										num5 = num4;
										goto IL_0061;
									}
									goto case 2;
								}
								IL_0061:
								num3 = num5;
								break;
							}
							continue;
							end_IL_0065:
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						int num6 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num6 = 0;
						}
						while (true)
						{
							switch (num6)
							{
							default:
								if (num7 == 988)
								{
									num6 = num7;
									continue;
								}
								break;
							case 0:
								break;
							}
							break;
						}
					}
					goto case 0;
				case 0:
					result = list;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
					{
						num2 = 2;
					}
					break;
				case 4:
					list = new List<Point>();
					num2 = 3;
					break;
				case 1:
				case 2:
					return result;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	static zlB1lxVe4GWSFL0kjRq()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool JBtfU7wnsbOPJ0fWW2Gn()
	{
		return SK8EsZwnfIZgspNp7cnI == null;
	}

	internal static zlB1lxVe4GWSFL0kjRq fqnaCAwnatpUHit4BCYg()
	{
		return SK8EsZwnfIZgspNp7cnI;
	}
}
