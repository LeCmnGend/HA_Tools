using System;
using System.Collections.Generic;
using System.Windows;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using kcs_common;

namespace XwQZvuEbGp8XsiauwSf;

[StandardModule]
internal sealed class n5eWuuEBufwtPvSEZJb
{
	internal static n5eWuuEBufwtPvSEZJb lBOGnMwDyJLLli9MsLZA;

	public static clsSYS_TYPE.cSTR_Point FPlE2u6iUw(this Point P_0)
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = new clsSYS_TYPE.cSTR_Point(new decimal(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_0, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj)), new decimal(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_0, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu)));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
					{
						num2 = 0;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static Point wrYEKkYvy4(this object P_0)
	{
		int num = 1;
		Point result = default;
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
				goto IL_005f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005f;
				IL_005f:
				result = new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_Point)P_0).X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_Point)P_0).Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public static List<Point> b2pEpiWMFC(this List<clsSYS_TYPE.cSTR_Point> P_0)
	{
		int num = 3;
		List<Point> result = default;
		List<Point> list = default;
		List<clsSYS_TYPE.cSTR_Point>.Enumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		clsSYS_TYPE.cSTR_Point current = default;
		int num7 = default;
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
					goto case 1;
				case 0:
					result = list;
					num2 = 4;
					break;
				case 1:
				case 4:
					return result;
				case 3:
					list = new List<Point>();
					num2 = 2;
					break;
				case 2:
					try
					{
						enumerator = P_0.GetEnumerator();
						int num3 = 4;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num5 != 12)
								{
									if (num5 == 992)
									{
										goto IL_00a8;
									}
									goto case 3;
								}
								if (!flag)
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
									{
										num3 = 9;
									}
									continue;
								}
								break;
							case 0:
							case 4:
							{
								flag = enumerator.MoveNext();
								int num4 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
								{
									num4 = 12;
								}
								num5 = num4;
								goto IL_00a8;
							}
							case 3:
								list.Add(wrYEKkYvy4(current));
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
								{
									num3 = 0;
								}
								continue;
							case 2:
								break;
							case 1:
								goto end_IL_00ac;
								IL_00a8:
								num3 = num5;
								continue;
							}
							current = enumerator.Current;
							num3 = 3;
							continue;
							end_IL_00ac:
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						int num6 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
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
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	static n5eWuuEBufwtPvSEZJb()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool zyFZflwDishuQMMqLHeI()
	{
		return lBOGnMwDyJLLli9MsLZA == null;
	}

	internal static n5eWuuEBufwtPvSEZJb SWYKbwwDrYE5VscjFYWE()
	{
		return lBOGnMwDyJLLli9MsLZA;
	}
}
