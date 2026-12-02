using System;
using System.Collections.Generic;
using System.Drawing;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using kcs_common;

namespace cp7b1SyM6mese5G6Gsu;

[StandardModule]
internal sealed class qMVumAyeHjEly6523uJ
{
	internal static qMVumAyeHjEly6523uJ aVh5ZOwZOUUNuQTwdJQL;

	public static clsSYS_TYPE.cSTR_Point yGIyvmslNy(this Point P_0)
	{
		int num = 2;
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
				case 1:
					return result;
				case 2:
					result = new clsSYS_TYPE.cSTR_Point(new decimal(xH3SGETxMDadtrlWs0hB.DwUTAOlWLtI(ref P_0, xH3SGETxMDadtrlWs0hB.FQ8Txv0RtyS)), new decimal(E50ZLxTxg514B4pgFukP.DwUTAOlWLtI(ref P_0, E50ZLxTxg514B4pgFukP.qNTTxdcI55c)));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
					{
						num2 = 5;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static Point NA1ygihpDE(this object P_0)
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
					result = new Point(PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_Point)P_0).X, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n), PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_Point)P_0).Y, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
					{
						num2 = 3;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static List<Point> pbhydF6hGc(this List<clsSYS_TYPE.cSTR_Point> P_0)
	{
		int num = 3;
		List<Point> list = default;
		List<Point> result = default;
		List<clsSYS_TYPE.cSTR_Point>.Enumerator enumerator = default;
		int num4 = default;
		clsSYS_TYPE.cSTR_Point current = default;
		bool flag = default;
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
					goto case 0;
				case 3:
					list = new List<Point>();
					num2 = 9;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
					{
						num2 = 2;
					}
					continue;
				case 0:
				case 1:
					return result;
				case 2:
					try
					{
						enumerator = P_0.GetEnumerator();
						int num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 11;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 == 12)
								{
									break;
								}
								if (num4 == 992)
								{
									goto IL_00c4;
								}
								goto case 3;
							case 2:
								current = enumerator.Current;
								num3 = 3;
								continue;
							case 4:
								if (!flag)
								{
									num3 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
									{
										num3 = 1;
									}
									continue;
								}
								goto case 2;
							case 3:
							{
								list.Add(NA1ygihpDE(current));
								int num5 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
								{
									num5 = 12;
								}
								num4 = num5;
								goto IL_00c4;
							}
							case 0:
								break;
							case 1:
								goto end_IL_00c8;
								IL_00c4:
								num3 = num4;
								continue;
							}
							flag = enumerator.MoveNext();
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 7;
							}
							continue;
							end_IL_00c8:
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						int num6 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num6 = 3;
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
					break;
				case 4:
					break;
				}
				result = list;
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
				{
					num2 = 8;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	static qMVumAyeHjEly6523uJ()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool i8IUg6wZQcVn44ftiEaq()
	{
		return aVh5ZOwZOUUNuQTwdJQL == null;
	}

	internal static qMVumAyeHjEly6523uJ eUblQvwZGLCboxiD7WaO()
	{
		return aVh5ZOwZOUUNuQTwdJQL;
	}
}
