using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class KCS_WindowManager
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__3_002D0<_0024CLS0> where _0024CLS0 : Window, new()
	{
		public bool _0024VB_0024Local_isTopMost;

		internal static object H5L1fiwBmKy4as60LSMK;

		public _Closure_0024__3_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
			{
				num = 1;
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

		[SpecialName]
		internal _0024CLS0 _Lambda_0024__0()
		{
			_0024CLS0 val = Nbp3w8Cmx2<_0024CLS0>();
			if (!val.IsVisible)
			{
				val.Show();
				gtfs7ITcHhmxn8gpB1u6.DwUTAOlWLtI(val, _0024VB_0024Local_isTopMost, gtfs7ITcHhmxn8gpB1u6.bOSTcN6X0Yg);
			}
			sbw3ImfcjL((Window)val);
			return val;
		}

		static _Closure_0024__3_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool TgklBMwBtoWGl4xkRweP()
		{
			return H5L1fiwBmKy4as60LSMK == null;
		}

		internal static object jFdT26wBqyUywnbcUonQ()
		{
			return H5L1fiwBmKy4as60LSMK;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D0<_0024CLS0> where _0024CLS0 : Window
	{
		public bool _0024VB_0024Local_mustBeVisible;

		private static object oRhnb0wBeObGxZKaTFMn;

		public _Closure_0024__8_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
			{
				num = 0;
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

		[SpecialName]
		internal _0024CLS0 _Lambda_0024__0()
		{
			Type key = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(_0024CLS0).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
			WeakReference<Window> value = null;
			if (_map.TryGetValue(key, out value))
			{
				Window target = null;
				if (value != null && value.TryGetTarget(out target) && target != null && XKmPgCT0n6pPUMSn2V7r.DwUTAOlWLtI(target, XKmPgCT0n6pPUMSn2V7r.AuXT00fUvt4) && (!_0024VB_0024Local_mustBeVisible || Bmj1GuTELtSU0RnlqarX.DwUTAOlWLtI(target, Bmj1GuTELtSU0RnlqarX.p7ITEXL7VtS)))
				{
					return target as _0024CLS0;
				}
			}
			return null;
		}

		static _Closure_0024__8_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool flmHxWwBMQgibO4CIZ2G()
		{
			return oRhnb0wBeObGxZKaTFMn == null;
		}

		internal static object Uon44twBv8MV0xIjPKqn()
		{
			return oRhnb0wBeObGxZKaTFMn;
		}
	}

	private static readonly ConcurrentDictionary<Type, WeakReference<Window>> _map;

	internal static KCS_WindowManager Sj68eLwrk3YZxu4KL6X0;

	static KCS_WindowManager()
	{
		int num = 3;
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
							goto case 2;
						}
						return;
					case 0:
						break;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 2;
						continue;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 0;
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
			_map = new ConcurrentDictionary<Type, WeakReference<Window>>();
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
			{
				num = 5;
			}
		}
	}

	public KCS_WindowManager()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
		{
			num = 0;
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

	public static T Show<T>(bool isTopMost = false) where T : Window, new()
	{
		_Closure_0024__3_002D0<T> CS_0024_003C_003E8__locals2 = new _Closure_0024__3_002D0<T>();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_isTopMost = isTopMost;
		return xinkSjVJDo([SpecialName] () =>
		{
			T val = Nbp3w8Cmx2<T>();
			if (!val.IsVisible)
			{
				val.Show();
				gtfs7ITcHhmxn8gpB1u6.DwUTAOlWLtI(val, CS_0024_003C_003E8__locals2._0024VB_0024Local_isTopMost, gtfs7ITcHhmxn8gpB1u6.bOSTcN6X0Yg);
			}
			sbw3ImfcjL((Window)val);
			return val;
		});
	}

	public static bool CloseIfOpen<T>() where T : Window
	{
		return xinkSjVJDo([SpecialName] () =>
		{
			int num = 5;
			bool flag = default;
			T val = default;
			bool result = default;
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
								goto case 4;
							}
							goto case 2;
						case 4:
							flag = val != null;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 6;
							}
							continue;
						case 0:
							val.Close();
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 6;
							}
							continue;
						case 1:
						case 3:
							result = false;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
							{
								num3 = 6;
							}
							continue;
						case 8:
							if (!flag)
							{
								num3 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 0;
						case 2:
						case 6:
							return result;
						case 5:
							val = LcP3Aga03y<T>();
							num3 = 4;
							continue;
						case 7:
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
				result = true;
				num = 15;
			}
		});
	}

	public static void Load_Position(Window window, string file_config, bool is_CheckHeightForm = false)
	{
		int num = 13;
		clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		string text = default;
		bool flag = default;
		double num5 = default;
		bool flag2 = default;
		double num4 = default;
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
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 9;
						}
						HHNp3OT0JIqQdUKRUwbk.DwUTAOlWLtI(window, WindowStartupLocation.Manual, HHNp3OT0JIqQdUKRUwbk.YEFT0FEHGX0);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object(text);
						num3 = 2;
						continue;
					case 1:
						a0635W2ZfH(window);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
						{
							num3 = 15;
						}
						continue;
					case 0:
						flag = !is_CheckHeightForm;
						num3 = 3;
						continue;
					case 2:
						num5 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(kCS_DATA_Tag_Object.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0B5677 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513)), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
						num3 = 14;
						continue;
					case 5:
						CeQC5nT0lG7Xw1SxnusJ.DwUTAOlWLtI(window, num5, CeQC5nT0lG7Xw1SxnusJ.w3VT0WUmDKL);
						num = 9;
						break;
					case 13:
						text = Helper_File.Load_File_Ex_to_String(file_config);
						num3 = 12;
						continue;
					case 11:
						return;
					case 4:
						if (flag2)
						{
							num3 = 7;
							continue;
						}
						goto case 6;
					case 7:
						return;
					case 9:
						ojKBgDT0PESoQxpyOvEP.DwUTAOlWLtI(window, num4, ojKBgDT0PESoQxpyOvEP.ADxT0SjDfey);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 10;
						}
						continue;
					case 8:
						return;
					case 12:
						flag2 = NuSrOaTI75W0kaGGQeND.DwUTAOlWLtI(text, NuSrOaTI75W0kaGGQeND.zcgTIyQ66Ng);
						num = 4;
						break;
					case 14:
						num4 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(kCS_DATA_Tag_Object.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x6249948F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de)), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
						num = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num = 21;
						}
						break;
					case 10:
						ajb3jsn4nW(window);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 15;
						}
						continue;
					case 3:
						if (flag)
						{
							num3 = 11;
							continue;
						}
						goto case 1;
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

	public static void Save_Position(Window window, string file_config)
	{
		int num = 1;
		clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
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
					case 3:
						goto end_IL_0010;
					case 1:
						kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA1A481 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), NFe18oT0zU62KSGJu4mm.DwUTAOlWLtI(window, NFe18oT0zU62KSGJu4mm.IsRTcArqIhL));
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 9;
						}
						continue;
					}
					switch (num2)
					{
					case 991:
						break;
					default:
						return;
					case 10:
						Helper_File.Save_File_Ex(file_config, kCS_DATA_Tag_Object.Get_to_String());
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 2;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5081872C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), NO0p0eTcTEDE2IEpAPhD.DwUTAOlWLtI(window, NO0p0eTcTEDE2IEpAPhD.AssTcwMCJWM));
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
			{
				num = 7;
			}
		}
	}

	private static uQTnihkzsXZKjPZE82r xinkSjVJDo<uQTnihkzsXZKjPZE82r>(Func<uQTnihkzsXZKjPZE82r> P_0)
	{
		System.Windows.Application application = iZX05TTAJnLUINRDS8Fv.DwUTAOlWLtI(iZX05TTAJnLUINRDS8Fv.FwUTAFnIIt8);
		if (application == null || eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(application, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu) == null)
		{
			return P_0();
		}
		if (JMQ9NmT0pIwyoEp4dGww.DwUTAOlWLtI(eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(application, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu), JMQ9NmT0pIwyoEp4dGww.AldT0VIhc0c))
		{
			return P_0();
		}
		return eNu6ByTTLM2CFmPhnZ8I.DwUTAOlWLtI(application, eNu6ByTTLM2CFmPhnZ8I.PodTTXD3tDu).Invoke(P_0, DispatcherPriority.Normal);
	}

	private static ockBqj3Tx4KciBvZdtc LcP3Aga03y<ockBqj3Tx4KciBvZdtc>(bool P_0 = false) where ockBqj3Tx4KciBvZdtc : Window
	{
		_Closure_0024__8_002D0<ockBqj3Tx4KciBvZdtc> CS_0024_003C_003E8__locals2 = new _Closure_0024__8_002D0<ockBqj3Tx4KciBvZdtc>();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_mustBeVisible = P_0;
		return xinkSjVJDo([SpecialName] () =>
		{
			Type key = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(ockBqj3Tx4KciBvZdtc).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
			WeakReference<Window> value = null;
			if (_map.TryGetValue(key, out value))
			{
				Window target = null;
				if (value != null && value.TryGetTarget(out target) && target != null && XKmPgCT0n6pPUMSn2V7r.DwUTAOlWLtI(target, XKmPgCT0n6pPUMSn2V7r.AuXT00fUvt4) && (!CS_0024_003C_003E8__locals2._0024VB_0024Local_mustBeVisible || Bmj1GuTELtSU0RnlqarX.DwUTAOlWLtI(target, Bmj1GuTELtSU0RnlqarX.p7ITEXL7VtS)))
				{
					return target as ockBqj3Tx4KciBvZdtc;
				}
			}
			return (ockBqj3Tx4KciBvZdtc)null;
		});
	}

	private static I1h9lp3o6TyLhI7JgBL Nbp3w8Cmx2<I1h9lp3o6TyLhI7JgBL>() where I1h9lp3o6TyLhI7JgBL : Window, new()
	{
		return xinkSjVJDo([SpecialName] () =>
		{
			I1h9lp3o6TyLhI7JgBL val = LcP3Aga03y<I1h9lp3o6TyLhI7JgBL>();
			if (val != null)
			{
				return val;
			}
			I1h9lp3o6TyLhI7JgBL val2 = new I1h9lp3o6TyLhI7JgBL();
			odNfyaT0Y14jDdw0PjHR.DwUTAOlWLtI(val2, [SpecialName] (object sender, EventArgs e) =>
			{
				int num = 2;
				Type type = default;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0025;
						case 2:
							type = JLKuVbTyDVlXXDkE4Am4.DwUTAOlWLtI(sender, JLKuVbTyDVlXXDkE4Am4.PlYTyR5oPLu);
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num2 = 5;
							}
							continue;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0065;
						IL_0025:
						if (num == 990)
						{
							break;
						}
						goto IL_0065;
						IL_0065:
						ConcurrentDictionary<Type, WeakReference<Window>> map = _map;
						Type key = type;
						WeakReference<Window> value = null;
						map.TryRemove(key, out value);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num2 = 5;
						}
					}
				}
			}, odNfyaT0Y14jDdw0PjHR.RXoT0miRfmr);
			_map[kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(I1h9lp3o6TyLhI7JgBL).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln)] = new WeakReference<Window>(val2);
			return val2;
		});
	}

	private static void sbw3ImfcjL(object P_0)
	{
		int num = 3;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						jNwvbgTH2L4BWcc7MfLh.DwUTAOlWLtI(P_0, jNwvbgTH2L4BWcc7MfLh.oDfTHKuRDW0);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 12;
						}
						continue;
					case 6:
					case 7:
						flag2 = dEhqlrTcjvpvvBgvfkPA.DwUTAOlWLtI(P_0, dEhqlrTcjvpvvBgvfkPA.Kw0Tc5PkDhN);
						num3 = 8;
						continue;
					case 3:
						flag = GPwKaGTcoNkFaXclLCnn.DwUTAOlWLtI(P_0, GPwKaGTcoNkFaXclLCnn.uPVTcI7CvgU) == WindowState.Minimized;
						num3 = 2;
						continue;
					case 2:
						if (!flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 0;
					case 8:
						gtfs7ITcHhmxn8gpB1u6.DwUTAOlWLtI(P_0, true, gtfs7ITcHhmxn8gpB1u6.bOSTcN6X0Yg);
						num3 = 4;
						continue;
					case 0:
						aPRc3RTchTG2ybjOpZL7.DwUTAOlWLtI(P_0, WindowState.Normal, aPRc3RTchTG2ybjOpZL7.nejTc9RoMDI);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(P_0, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
						num3 = 5;
						continue;
					case 5:
						return;
					case 4:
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
			gtfs7ITcHhmxn8gpB1u6.DwUTAOlWLtI(P_0, flag2, gtfs7ITcHhmxn8gpB1u6.bOSTcN6X0Yg);
			num = 15;
		}
	}

	private static bool N6e3haPiAG<SbHGPO39vms1vxybP40>(bool P_0 = false) where SbHGPO39vms1vxybP40 : Window
	{
		return LcP3Aga03y<SbHGPO39vms1vxybP40>(P_0) != null;
	}

	private static void ajb3jsn4nW(object P_0)
	{
		int num = 8;
		checked
		{
			Rectangle rectangle = default;
			bool flag = default;
			int num4 = default;
			Screen[] array = default;
			Screen screen = default;
			bool flag2 = default;
			Rectangle rectangle2 = default;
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
							caX9HETc1AbdPa38bfIT.DwUTAOlWLtI(ref rectangle, (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(NO0p0eTcTEDE2IEpAPhD.DwUTAOlWLtI(P_0, NO0p0eTcTEDE2IEpAPhD.AssTcwMCJWM), pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g), caX9HETc1AbdPa38bfIT.HD2TcZlZPGW);
							num3 = 2;
							continue;
						case 10:
						case 14:
							flag = num4 < array.Length;
							num3 = 12;
							continue;
						case 5:
						case 6:
							num4++;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 10;
							}
							continue;
						case 17:
							HHNp3OT0JIqQdUKRUwbk.DwUTAOlWLtI(P_0, WindowStartupLocation.CenterScreen, HHNp3OT0JIqQdUKRUwbk.YEFT0FEHGX0);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
							{
								num3 = 1;
							}
							continue;
						case 9:
							return;
						case 0:
							screen = array[num4];
							num3 = 13;
							continue;
						case 4:
							HSFSfiTc7rEqpVKNvOni.DwUTAOlWLtI(ref rectangle, (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(BubjRbTKfbHuYGFWa8Vq.DwUTAOlWLtI(P_0, BubjRbTKfbHuYGFWa8Vq.LlJTKsK9NMh), pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g), HSFSfiTc7rEqpVKNvOni.bQETcyqrHw6);
							num3 = 3;
							continue;
						case 2:
							kA8FYkTcxDfgqlZL7Gyr.DwUTAOlWLtI(ref rectangle, (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(NFe18oT0zU62KSGJu4mm.DwUTAOlWLtI(P_0, NFe18oT0zU62KSGJu4mm.IsRTcArqIhL), pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g), kA8FYkTcxDfgqlZL7Gyr.kBWTc4iCLpc);
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 4;
							}
							continue;
						case 16:
							num4 = 0;
							num3 = 14;
							continue;
						case 3:
							DAXXdgTci2vel28rL4xR.DwUTAOlWLtI(ref rectangle, (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(JycnaFTKa04cKFvWcj8m.DwUTAOlWLtI(P_0, JycnaFTKa04cKFvWcj8m.gDuTKe0n7WA), pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g), DAXXdgTci2vel28rL4xR.NZCTcryHDvV);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
							{
								num3 = 9;
							}
							continue;
						case 8:
							break;
						case 7:
							flag2 = K36kGrTcB5LDqscII1I1.DwUTAOlWLtI(ref rectangle2, rectangle, K36kGrTcB5LDqscII1I1.xhXTcbehZYx);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
							{
								num3 = 15;
							}
							continue;
						case 1:
							return;
						case 15:
							if (flag2)
							{
								return;
							}
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
							{
								num3 = 10;
							}
							continue;
						case 11:
							array = aQ7cEFTck4LTFsVyQ6hA.DwUTAOlWLtI(aQ7cEFTck4LTFsVyQ6hA.c1rTc3n8Hky);
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
							{
								num3 = 24;
							}
							continue;
						case 13:
							rectangle2 = U0psmtTcu9tpu8SqlQgn.DwUTAOlWLtI(screen, U0psmtTcu9tpu8SqlQgn.mdtTcCf6x8b);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num3 = 7;
							}
							continue;
						case 12:
							if (!flag)
							{
								num3 = 17;
								continue;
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
				rectangle = default;
				num = 24;
			}
		}
	}

	private static void a0635W2ZfH(object P_0)
	{
		int num = 7;
		Screen screen = default;
		IntPtr intPtr = default;
		bool flag = default;
		bool flag2 = default;
		Rectangle rectangle = default;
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
							goto case 1;
						}
						return;
					case 8:
						screen = lc0DUOTc2ys9Nl6FsDfP.DwUTAOlWLtI(intPtr, lc0DUOTc2ys9Nl6FsDfP.lXXTcKVOIbi);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						if (flag)
						{
							num3 = 2;
							continue;
						}
						return;
					case 7:
						flag2 = GPwKaGTcoNkFaXclLCnn.DwUTAOlWLtI(P_0, GPwKaGTcoNkFaXclLCnn.uPVTcI7CvgU) != WindowState.Normal;
						num3 = 6;
						continue;
					case 0:
						rectangle = U0psmtTcu9tpu8SqlQgn.DwUTAOlWLtI(screen, U0psmtTcu9tpu8SqlQgn.mdtTcCf6x8b);
						num3 = 3;
						continue;
					case 4:
						return;
					case 2:
						break;
					case 5:
						intPtr = K4l3OnTKouwA0qvRjjUA.DwUTAOlWLtI(new WindowInteropHelper((Window)P_0), K4l3OnTKouwA0qvRjjUA.GGKTKIuKh8e);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
						if (flag2)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 5;
					case 3:
						flag = NFe18oT0zU62KSGJu4mm.DwUTAOlWLtI(P_0, NFe18oT0zU62KSGJu4mm.IsRTcArqIhL) + ykAVXOTKJIHjirqCHdFH.DwUTAOlWLtI(P_0, ykAVXOTKJIHjirqCHdFH.NARTKFYjVsL) > (double)hObOfGTcpERguaC3wGIy.DwUTAOlWLtI(ref rectangle, hObOfGTcpERguaC3wGIy.W4yTcVcWnZe);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 7;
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
			VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(P_0, RU9EHETcnyvWJi4Lr3uM.DwUTAOlWLtI(ref rectangle, RU9EHETcnyvWJi4Lr3uM.DmYTc0QVJxG), VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
			num = 15;
		}
	}

	internal static bool eIXX0xwr3CBW8OWByPKj()
	{
		return Sj68eLwrk3YZxu4KL6X0 == null;
	}

	internal static KCS_WindowManager KNRaXWwruhaCVaQmI61O()
	{
		return Sj68eLwrk3YZxu4KL6X0;
	}
}
