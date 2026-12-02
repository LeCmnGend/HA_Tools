using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;
using b3vSW1gwF4lElEDwdse;
using ifbvvsy7ETSEFkMBHTM;
using kcs_common;
using pQx8Ee7wWf2FIj87m6M;

namespace QC02_Plugin;

public class molFile_QC02
{
	public enum ENUM_LOAIPHO
	{
		Loai_1 = 1,
		Loai_2
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<DataRow, string> _0024I24_002D0;

		public static Func<DataRow, string> _0024I27_002D0;

		internal static _Closure_0024__ FakHdEwxnCXcd5rRckBw;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
			{
				num = 6;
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

		static _Closure_0024__()
		{
			int num = 2;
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
								goto case 0;
							}
							return;
						case 3:
							break;
						case 2:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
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
				_0024I = new _Closure_0024__();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
				{
					num = 10;
				}
			}
		}

		[SpecialName]
		internal string _Lambda_0024__24_002D0(DataRow t)
		{
			int num = 2;
			string result = default;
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
						result = t.Field<string>(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B38FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290));
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num2 = 2;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		[SpecialName]
		internal string _Lambda_0024__27_002D0(DataRow t)
		{
			int num = 1;
			string result = default;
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
						result = t.Field<string>(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0347F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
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

		internal static bool Cu9Yshwx0QYSCqluJFO5()
		{
			return FakHdEwxnCXcd5rRckBw == null;
		}

		internal static _Closure_0024__ BZYV4vwxcFoIkVqCivkE()
		{
			return FakHdEwxnCXcd5rRckBw;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__18_002D0
	{
		public string _0024VB_0024Local_tLabel;

		public int _0024VB_0024Local_TinhThanh_ID;

		internal static _Closure_0024__18_002D0 SS5FZ3wxEpGxSS9WVEtt;

		public _Closure_0024__18_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(DataRow x)
		{
			int num = 2;
			bool result = default;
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
						result = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.Field<string>(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B56B4A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870)), _0024VB_0024Local_tLabel, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) & (x.Field<int>(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB61FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27)) == _0024VB_0024Local_TinhThanh_ID);
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_00b9;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_00b9;
					IL_00b9:
					return result;
				}
			}
		}

		static _Closure_0024__18_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool fI9rNvwxDCU21v5Yr2uP()
		{
			return SS5FZ3wxEpGxSS9WVEtt == null;
		}

		internal static _Closure_0024__18_002D0 KGnhUFwxRePX1IHE4oxg()
		{
			return SS5FZ3wxEpGxSS9WVEtt;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__28_002D0
	{
		public string _0024VB_0024Local_QuanHuyen;

		public int _0024VB_0024Local_TinhThanh_ID;

		internal static _Closure_0024__28_002D0 jJdxucwxYucTIDq4ExhO;

		public _Closure_0024__28_002D0(_Closure_0024__28_002D0 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (num2 != 10)
					{
						if (num2 == 990)
						{
							goto IL_004e;
						}
						goto case 1;
					}
					return;
				case 2:
					_0024VB_0024Local_TinhThanh_ID = arg0._0024VB_0024Local_TinhThanh_ID;
					num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
					{
						num3 = 10;
					}
					goto IL_004a;
				case 0:
					if (arg0 != null)
					{
						num = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
						{
							num = 1;
						}
						break;
					}
					return;
				case 1:
					{
						_0024VB_0024Local_QuanHuyen = arg0._0024VB_0024Local_QuanHuyen;
						num3 = 2;
						goto IL_004a;
					}
					IL_004e:
					num = num2;
					break;
					IL_004a:
					num2 = num3;
					goto IL_004e;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(DataRow t)
		{
			int num = 1;
			bool result = default;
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
						result = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(t.Field<string>(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B38FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290)), _0024VB_0024Local_QuanHuyen, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) & (t.Field<int>(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x313289AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c)) == _0024VB_0024Local_TinhThanh_ID);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num2 = 4;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static _Closure_0024__28_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool W6N8QawxmntSWmRGGdSc()
		{
			return jJdxucwxYucTIDq4ExhO == null;
		}

		internal static _Closure_0024__28_002D0 bdmpA5wxtvgTJBumVFjd()
		{
			return jJdxucwxYucTIDq4ExhO;
		}
	}

	public static DataTable Data_New_QC02_Tinh_Thanh_Table;

	public static DataTable Data_New_QC02_Quan_Huyen_Table;

	public const string NEW_QC_02_PATH = "C:\\KetcauSoft\\Com\\QC022022 Default.txt";

	public const string SYMBOL_TABLE = "TABLE*";

	public const string SYMBOL_SEPARATOR = "$";

	public const string SYMBOL_SEPARATOR2 = "#";

	public const string SYMBOL_SEPARATOR3 = ":";

	public const string TEXT_HEADER_CONFIG = "CONFIG";

	internal static molFile_QC02 XF8UOdwZTgwRdwi9lqlv;

	public molFile_QC02()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
		{
			num = 2;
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

	public static void Define_Data_Table_QC02()
	{
		int num = 12;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9C75E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 9;
						}
						continue;
					case 9:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0FC0D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 12:
						Data_New_QC02_Tinh_Thanh_Table = new DataTable(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -852436298 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0));
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 14;
						}
						continue;
					case 0:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14487204 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 3;
						continue;
					case 2:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F265806 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num = 4;
						break;
					case 10:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A56542 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num = 19;
						break;
					case 4:
						return;
					case 7:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EAFD2F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 19;
						}
						continue;
					case 6:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA4B63 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 2;
						continue;
					case 5:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B38FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 10;
						}
						continue;
					case 3:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x7C9D6B53 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 8;
						}
						continue;
					case 11:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0FCC5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 9;
						}
						continue;
					case 8:
						Data_New_QC02_Quan_Huyen_Table = new DataTable(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6407A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9));
						num3 = 7;
						continue;
					case 1:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA04A9B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 6;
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

	public static bool File_Save_New_QC022022(DataTable tblTinh, DataTable tblHuyen)
	{
		int num = 5;
		bool flag3 = default;
		bool result = default;
		StreamWriter streamWriter = default;
		string text = default;
		int num5 = default;
		int num7 = default;
		IEnumerator enumerator2 = default;
		int num14 = default;
		string text2 = default;
		DataRow dataRow2 = default;
		bool flag2 = default;
		int num17 = default;
		IEnumerator enumerator = default;
		int num10 = default;
		DataRow dataRow = default;
		bool flag = default;
		int num12 = default;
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
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						if (flag3)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 10;
					case 4:
						break;
					case 2:
					case 11:
						return result;
					case 12:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num3 = 9;
						continue;
					case 3:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(text, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
							{
								num4 = 3;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 == 988)
									{
										num4 = num5;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 2;
							while (true)
							{
								switch (num6)
								{
								case 0:
									break;
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									goto case 2;
								case 2:
									result = false;
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
									{
										num6 = 3;
									}
									continue;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
									{
										num6 = 0;
									}
									continue;
								}
								break;
							}
							goto case 2;
						}
						goto case 10;
					case 5:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B936F8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num3 = 9;
						}
						continue;
					case 7:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E97F8D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 14;
						}
						continue;
					case 13:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21185D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 11;
						}
						continue;
					case 6:
						try
						{
							enumerator2 = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(tblHuyen, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num13 = 1;
							while (true)
							{
								switch (num13)
								{
								default:
									if (num14 != 19)
									{
										if (num14 == 999)
										{
											goto IL_030d;
										}
										goto case 6;
									}
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73017926 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B4A65 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
									{
										num13 = 3;
									}
									continue;
								case 6:
									LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text2, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
									num13 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
									{
										num13 = 11;
									}
									continue;
								case 11:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x795361A7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B9C5E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
									{
										num13 = 0;
									}
									continue;
								case 9:
									if (!flag2)
									{
										num13 = 4;
										continue;
									}
									goto case 10;
								case 7:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD3CB1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
									{
										num13 = 19;
									}
									continue;
								case 10:
								{
									dataRow2 = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									int num15 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
									{
										num15 = 19;
									}
									num14 = num15;
									goto IL_030d;
								}
								case 3:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D5D50 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -1498908499 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
									{
										num13 = 5;
									}
									continue;
								case 1:
								case 2:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num13 = 9;
									continue;
								case 8:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA7F0B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA3A78 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 11;
									continue;
								case 5:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997A5BB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B7D16 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 8;
									continue;
								case 0:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x508068FC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA2EAB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 18;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
									{
										num13 = 7;
									}
									continue;
								case 4:
									break;
									IL_030d:
									num13 = num14;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num16;
							if (!(enumerator2 is IDisposable))
							{
								num16 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
								{
									num16 = 2;
								}
								goto IL_07b9;
							}
							goto IL_0801;
							IL_07b9:
							while (true)
							{
								switch (num16)
								{
								default:
									if (num17 == 990)
									{
										goto IL_07b5;
									}
									break;
								case 2:
									goto end_IL_07b9;
								case 0:
									break;
								case 1:
									goto end_IL_07b9;
								}
								goto IL_0801;
								IL_07b5:
								num16 = num17;
								continue;
								end_IL_07b9:
								break;
							}
							goto end_IL_077c;
							IL_0801:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num16 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
							{
								num16 = 1;
							}
							goto IL_07b9;
							end_IL_077c:;
						}
						goto case 12;
					case 8:
						try
						{
							enumerator = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(tblTinh, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num8 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num8 = 9;
							}
							while (true)
							{
								switch (num8)
								{
								default:
									if (num10 != 16)
									{
										if (num10 == 996)
										{
											goto IL_0897;
										}
										goto case 3;
									}
									goto end_IL_089b;
								case 2:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0820F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6A718 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
									{
										num8 = 1;
									}
									break;
								case 7:
								case 8:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num8 = 3;
									break;
								case 1:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5DC32 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
									{
										num8 = 6;
									}
									break;
								case 3:
									if (!flag)
									{
										int num9 = 16;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
										{
											num9 = 5;
										}
										num10 = num9;
										goto IL_0897;
									}
									goto case 0;
								case 4:
									text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DB60E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50809A34 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 5;
									break;
								case 6:
									LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text2, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
									num8 = 7;
									break;
								case 0:
									dataRow = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num8 = 4;
									break;
								case 5:
									{
										text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text2, hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0136E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E830EB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num8 = 2;
										break;
									}
									IL_0897:
									num8 = num10;
									break;
								}
								continue;
								end_IL_089b:
								break;
							}
						}
						finally
						{
							int num11;
							if (!(enumerator is IDisposable))
							{
								num11 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
								{
									num11 = 2;
								}
								goto IL_0b84;
							}
							goto IL_0bcc;
							IL_0b84:
							while (true)
							{
								switch (num11)
								{
								default:
									if (num12 == 990)
									{
										goto IL_0b80;
									}
									goto end_IL_0b84;
								case 2:
									goto end_IL_0b84;
								case 1:
									break;
								case 0:
									goto end_IL_0b84;
								}
								goto IL_0bcc;
								IL_0b80:
								num11 = num12;
								continue;
								end_IL_0b84:
								break;
							}
							goto end_IL_0b47;
							IL_0bcc:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num11 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
							{
								num11 = 0;
							}
							goto IL_0b84;
							end_IL_0b47:;
						}
						goto case 13;
					case 1:
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 8;
						}
						continue;
					case 10:
						streamWriter = new StreamWriter(text, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num3 = 7;
						continue;
					case 0:
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 15;
						}
						continue;
					case 9:
						result = true;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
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
			flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(text, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
			num = 20;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
			{
				num = 8;
			}
		}
	}

	public static bool File_Load_New_QC022022()
	{
		int num = 7;
		string path = default;
		bool flag = default;
		int num5 = default;
		string text = default;
		string text2 = default;
		DataRow dataRow = default;
		string[] array = default;
		bool flag5 = default;
		string text3 = default;
		DataRow dataRow2 = default;
		bool flag2 = default;
		bool flag4 = default;
		bool flag3 = default;
		int num8 = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						oxt7OwTChjw61a8IDKAT.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), oxt7OwTChjw61a8IDKAT.qSYTC91nSCQ);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
					case 5:
						path = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE93F0A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060);
						num = 19;
						break;
					case 6:
						if (!flag)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 3;
					case 1:
						try
						{
							StreamReader streamReader = new StreamReader(path, detectEncodingFromByteOrderMarks: true);
							int num4 = 33;
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num5 != 45)
									{
										if (num5 == 1025)
										{
											goto IL_00e0;
										}
										goto case 8;
									}
									text = text2;
									num4 = 42;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
									{
										num4 = 21;
									}
									continue;
								case 33:
									text2 = "";
									num4 = 5;
									continue;
								case 13:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D8C73 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), array[1], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 24;
									continue;
								case 26:
									flag5 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num4 = 10;
									continue;
								case 8:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA4B41 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), array[3], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 7;
									continue;
								case 7:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AB86D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), array[4], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num6 = 6;
									goto IL_00dc;
								case 36:
									eJa6OqT7B1IGuqEXoDmI.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), dataRow2, eJa6OqT7B1IGuqEXoDmI.fR3T7budEgV);
									num4 = 9;
									continue;
								case 14:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D3A03 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), array[2], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 12;
									continue;
								case 28:
									if (!flag2)
									{
										num4 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
										{
											num4 = 31;
										}
										continue;
									}
									goto case 16;
								case 11:
								case 31:
									flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 35;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
									{
										num4 = 3;
									}
									continue;
								case 16:
									dataRow2 = CBM0ekT7i16XMgk3ILTW.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, CBM0ekT7i16XMgk3ILTW.yHZT7ryVvAw);
									num6 = 3;
									goto IL_00dc;
								case 29:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953DC9D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), array[6], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
									{
										num4 = 20;
									}
									continue;
								case 35:
									if (!flag2)
									{
										num6 = 2;
										goto IL_00dc;
									}
									goto case 25;
								case 17:
									array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text3, new char[1] { '$' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
									num6 = 43;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
									{
										num6 = 45;
									}
									goto IL_00dc;
								case 3:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E034B7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), array[0], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 37;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
									{
										num4 = 21;
									}
									continue;
								case 34:
									text2 = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(text3, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB01D0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
									num4 = 20;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
									{
										num4 = 39;
									}
									continue;
								case 30:
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num6 = 19;
									goto IL_00dc;
								case 5:
								case 27:
									text3 = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num4 = 11;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
									{
										num4 = 26;
									}
									continue;
								case 12:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73017824 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), array[3], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num6 = 36;
									goto IL_00dc;
								case 2:
								case 9:
								case 15:
								case 20:
								case 23:
									flag4 = text3 == null;
									num4 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
									{
										num4 = 1;
									}
									continue;
								case 10:
									if (flag5)
									{
										goto case 2;
									}
									num4 = 32;
									continue;
								case 37:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E87507 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), array[1], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
									{
										num4 = 10;
									}
									continue;
								case 21:
									flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 18;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
									{
										num4 = 28;
									}
									continue;
								case 25:
									dataRow = CBM0ekT7i16XMgk3ILTW.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, CBM0ekT7i16XMgk3ILTW.yHZT7ryVvAw);
									num4 = 4;
									continue;
								case 18:
								case 32:
									flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(text3, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87005B6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F98DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 22;
									continue;
								case 1:
									if (!flag4)
									{
										num4 = 27;
										continue;
									}
									goto case 30;
								case 22:
									if (flag3)
									{
										num4 = 34;
										continue;
									}
									goto case 17;
								case 0:
									eJa6OqT7B1IGuqEXoDmI.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), dataRow, eJa6OqT7B1IGuqEXoDmI.fR3T7budEgV);
									num4 = 23;
									continue;
								case 24:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9C74A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), array[2], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 8;
									continue;
								case 6:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E640B4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), array[5], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 25;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
									{
										num4 = 29;
									}
									continue;
								case 4:
									pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6AC65 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), array[0], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
									num4 = 13;
									continue;
								case 19:
									break;
									IL_00e0:
									num4 = num5;
									continue;
									IL_00dc:
									num5 = num6;
									goto IL_00e0;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num7 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num7 = 0;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										num7 = num8;
										continue;
									}
									goto case 0;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num7 = 2;
									continue;
								case 1:
									result = false;
									num7 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
									{
										num7 = 0;
									}
									continue;
								case 2:
									break;
								}
								break;
							}
							goto case 2;
						}
						goto case 8;
					case 8:
						result = true;
						num = 11;
						break;
					case 3:
						bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C61B3B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), MsgBoxStyle.Information, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BBA4A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 12;
						}
						continue;
					case 12:
						result = false;
						num3 = 10;
						continue;
					case 0:
						oxt7OwTChjw61a8IDKAT.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), oxt7OwTChjw61a8IDKAT.qSYTC91nSCQ);
						num3 = 9;
						continue;
					case 2:
					case 10:
					case 11:
						return result;
					case 7:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -718691333 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 6;
						continue;
					case 9:
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 17;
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

	public static bool CheckData()
	{
		int num = 4;
		DataTable dataTable2 = default;
		string text2 = default;
		string text5 = default;
		string text4 = default;
		string connectionString = default;
		string text = default;
		string text3 = default;
		bool result = default;
		DataTable dataTable = default;
		MySqlConnection mySqlConnection = default;
		int num5 = default;
		MySqlDataAdapter mySqlDataAdapter = default;
		string selectCommandText2 = default;
		bool flag = default;
		int num7 = default;
		int num9 = default;
		string selectCommandText = default;
		int num13 = default;
		int num12 = default;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						dataTable2 = new DataTable();
						num3 = 5;
						continue;
					case 0:
						text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6359D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e);
						num3 = 6;
						continue;
					case 9:
						text5 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0FCBE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						text4 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AED111 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808);
						num3 = 9;
						continue;
					case 7:
						connectionString = sjskgdToLoyr8K2SOfWb.DwUTAOlWLtI(new string[11]
						{
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5DB56 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870),
							text4,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -962540418 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da),
							text5,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA04C67 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379),
							text2,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE01400 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea),
							text,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x2F4608D0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321),
							text3,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720CAEC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7)
						}, sjskgdToLoyr8K2SOfWb.c6ZToXQW6T8);
						num3 = 2;
						continue;
					case 3:
						return result;
					case 4:
						dataTable = new DataTable();
						num = 16;
						break;
					case 8:
						text3 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73017E64 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						mySqlConnection = new MySqlConnection(connectionString);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						try
						{
							iKrLusTCjajJRuqO7id4.DwUTAOlWLtI(mySqlConnection, iKrLusTCjajJRuqO7id4.Rh6TC5Qq0a0);
							int num4 = 2;
							while (true)
							{
								switch (num4)
								{
								default:
								{
									if (num5 != 20)
									{
										if (num5 != 1000)
										{
											break;
										}
										goto IL_0298;
									}
									MySqlCommandBuilder mySqlCommandBuilder = new MySqlCommandBuilder(mySqlDataAdapter);
									num4 = 9;
									continue;
								}
								case 7:
									selectCommandText2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E91815 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911);
									num4 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
									{
										num4 = 10;
									}
									continue;
								case 1:
									File_Save_New_QC022022(dataTable, dataTable2);
									num4 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
									{
										num4 = 12;
									}
									continue;
								case 12:
									result = true;
									num4 = 8;
									continue;
								case 0:
									flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194D2D3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
									num4 = 6;
									continue;
								case 9:
									Dc2hb7TCHD7HBNOtwUBF.DwUTAOlWLtI(mySqlDataAdapter, dataTable2, Dc2hb7TCHD7HBNOtwUBF.fqrTCNTiW5J);
									num4 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
									{
										num4 = 0;
									}
									continue;
								case 10:
									mySqlDataAdapter = new MySqlDataAdapter(selectCommandText2, mySqlConnection);
									num5 = 20;
									goto IL_0298;
								case 4:
									try
									{
										Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E91FD3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
										int num6 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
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
									catch (Exception ex)
									{
										Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
										Exception ex2 = ex;
										int num8 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
										{
											num8 = 7;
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
												OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
												num8 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
												{
													num8 = 6;
												}
												continue;
											case 1:
												break;
											}
											break;
										}
									}
									goto case 1;
								case 3:
									mySqlDataAdapter = new MySqlDataAdapter(selectCommandText, mySqlConnection);
									num4 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
									{
										num4 = 11;
									}
									continue;
								case 5:
									Dc2hb7TCHD7HBNOtwUBF.DwUTAOlWLtI(mySqlDataAdapter, dataTable, Dc2hb7TCHD7HBNOtwUBF.fqrTCNTiW5J);
									num4 = 7;
									continue;
								case 11:
								{
									MySqlCommandBuilder mySqlCommandBuilder = new MySqlCommandBuilder(mySqlDataAdapter);
									num4 = 20;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
									{
										num4 = 5;
									}
									continue;
								}
								case 6:
									if (flag)
									{
										num4 = 4;
										continue;
									}
									goto case 1;
								case 2:
									break;
								case 8:
									goto end_IL_029c;
									IL_0298:
									num4 = num5;
									continue;
								}
								selectCommandText = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AEF95B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808);
								num4 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
								{
									num4 = 14;
								}
								continue;
								end_IL_029c:
								break;
							}
						}
						catch (MySqlException ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							MySqlException ex4 = ex3;
							int num10 = 3;
							while (true)
							{
								int num11;
								switch (num10)
								{
								default:
									if (num13 != 19)
									{
										if (num13 != 999)
										{
											break;
										}
										goto IL_0608;
									}
									goto end_IL_060c;
								case 1:
								case 10:
									if (num12 != 1045)
									{
										num10 = 6;
										continue;
									}
									goto case 7;
								case 11:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num11 = 19;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
									{
										num11 = 0;
									}
									goto IL_0604;
								case 3:
									num12 = wwruTNTC19Xql4Jd63iQ.DwUTAOlWLtI(ex4, wwruTNTC19Xql4Jd63iQ.kklTCZfqtFo);
									num10 = 9;
									continue;
								case 9:
									if (num12 != 0)
									{
										goto case 1;
									}
									num10 = 2;
									continue;
								case 2:
								case 5:
									pv7K6HTCxZF9gcHpbZvW.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F265C8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), pv7K6HTCxZF9gcHpbZvW.iFcTC4CKwE3);
									num10 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
									{
										num10 = 8;
									}
									continue;
								case 0:
								case 4:
								case 6:
								case 8:
									break;
								case 7:
									{
										pv7K6HTCxZF9gcHpbZvW.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EB2BD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), pv7K6HTCxZF9gcHpbZvW.iFcTC4CKwE3);
										num11 = 4;
										goto IL_0604;
									}
									IL_0604:
									num13 = num11;
									goto IL_0608;
									IL_0608:
									num10 = num13;
									continue;
								}
								result = false;
								num10 = 11;
								continue;
								end_IL_060c:
								break;
							}
						}
						goto case 3;
					case 6:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D9808 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f);
						num = 8;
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

	public static int Return_TinhThanh_ID_by_Label(string tLabel)
	{
		int num = 2;
		bool flag = default;
		int num4 = default;
		DataRow[] array = default;
		int result = default;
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
						switch (num2)
						{
						case 993:
							break;
						case 12:
							goto IL_00ef;
						default:
							goto end_IL_0010;
						}
						break;
					case 3:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						goto case 1;
					case 4:
						num4 = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7B0F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						result = num4;
						num3 = 5;
						continue;
					case 2:
						goto end_IL_0010;
					case 0:
					case 5:
						{
							return result;
						}
						IL_00ef:
						flag = array.Count() > 0;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 3;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x44C334A8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), tLabel, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA028CD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
			num = 12;
		}
	}

	public static string Return_TinhThanh_Label_by_ID(int ID)
	{
		int num = 5;
		string result = default;
		string text = default;
		bool flag = default;
		DataRow[] array = default;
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
						if (num2 == 14)
						{
							goto case 1;
						}
						if (num2 == 995)
						{
							goto end_IL_0014;
						}
						goto case 4;
					case 0:
					case 6:
						return result;
					case 1:
						result = text;
						num3 = 6;
						continue;
					case 5:
						text = "";
						num3 = 4;
						continue;
					case 3:
						flag = array.Count() > 0;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B664CA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 3;
						continue;
					case 7:
						break;
					case 2:
						if (!flag)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
							{
								num3 = 1;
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
			text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -785732237 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
			num = 14;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
			{
				num = 3;
			}
		}
	}

	public static ENUM_LOAIPHO Return_LoaiPho_by_TinhThanh_ID(int ID)
	{
		int num = 1;
		bool flag = default;
		ENUM_LOAIPHO result = default;
		ENUM_LOAIPHO eNUM_LOAIPHO2 = default;
		bool flag2 = default;
		DataRow[] array = default;
		ENUM_LOAIPHO eNUM_LOAIPHO = default;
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
						if (num2 != 22)
						{
							goto end_IL_0014;
						}
						if (flag)
						{
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 2;
					case 10:
						result = ENUM_LOAIPHO.Loai_2;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 4;
						}
						continue;
					case 7:
						flag = eNUM_LOAIPHO2 == (ENUM_LOAIPHO)Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA9FA4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
						num3 = 12;
						continue;
					case 8:
					case 13:
					case 14:
					case 15:
						return result;
					case 4:
						result = ENUM_LOAIPHO.Loai_1;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 13;
						}
						continue;
					case 0:
						flag2 = array.Count() > 0;
						num3 = 5;
						continue;
					case 1:
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB5144 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						if (flag2)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 11;
					case 2:
						result = ENUM_LOAIPHO.Loai_1;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 14;
						}
						continue;
					case 12:
						if (!flag)
						{
							num3 = 9;
							continue;
						}
						goto case 4;
					case 6:
						eNUM_LOAIPHO = (ENUM_LOAIPHO)qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB660FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
						num3 = 11;
						continue;
					case 3:
					case 9:
						break;
					case 11:
						eNUM_LOAIPHO2 = eNUM_LOAIPHO;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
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
			while (num2 == 1003);
			flag = eNUM_LOAIPHO2 == (ENUM_LOAIPHO)Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6FFDDF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
			num = 22;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
			{
				num = 9;
			}
		}
	}

	public static ENUM_LOAIPHO Return_LoaiPho_by_TinhThanh_Label(string tLabel)
	{
		int num = 2;
		bool flag2 = default;
		ENUM_LOAIPHO result = default;
		DataRow[] array = default;
		bool flag = default;
		ENUM_LOAIPHO eNUM_LOAIPHO2 = default;
		ENUM_LOAIPHO eNUM_LOAIPHO = default;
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
							goto case 0;
						}
						goto case 6;
					case 5:
						if (!flag2)
						{
							num = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num = 23;
							}
							break;
						}
						goto case 15;
					case 12:
						result = ENUM_LOAIPHO.Loai_2;
						num3 = 4;
						continue;
					case 2:
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15402735 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), tLabel, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F764F8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 1;
						continue;
					case 1:
						flag2 = array.Count() > 0;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 17;
						}
						continue;
					case 10:
						result = ENUM_LOAIPHO.Loai_1;
						num3 = 3;
						continue;
					case 7:
						if (!flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
							{
								num3 = 23;
							}
							continue;
						}
						goto case 8;
					case 3:
					case 4:
					case 14:
					case 16:
						return result;
					case 11:
						if (flag)
						{
							num3 = 12;
							continue;
						}
						goto case 10;
					case 15:
						eNUM_LOAIPHO2 = (ENUM_LOAIPHO)qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132895F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
						num3 = 6;
						continue;
					case 8:
						result = ENUM_LOAIPHO.Loai_1;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 12;
						}
						continue;
					case 13:
						flag = eNUM_LOAIPHO == (ENUM_LOAIPHO)Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359CA6F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 7;
						}
						continue;
					case 0:
					case 9:
						flag = eNUM_LOAIPHO == (ENUM_LOAIPHO)Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD3867 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
						num = 11;
						break;
					case 6:
						eNUM_LOAIPHO = eNUM_LOAIPHO2;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 15;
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

	public static int Return_QuanHuyen_ID_by_Label_TinhThanh(string tLabel, string TinhThanh)
	{
		int num = 4;
		_Closure_0024__18_002D0 obj = default;
		bool flag = default;
		int result = default;
		int num4 = default;
		DataRow dataRow = default;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						obj._0024VB_0024Local_TinhThanh_ID = Return_TinhThanh_ID_by_Label(TinhThanh);
						num3 = 8;
						continue;
					case 5:
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto case 9;
					case 0:
					case 1:
					case 7:
						return result;
					case 9:
						result = num4;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						result = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7B0F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
						dataRow = DlRmdSTC7cfT2lcOH4qj.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, DlRmdSTC7cfT2lcOH4qj.Wd8TCyYJDA8).Where(obj._Lambda_0024__0).FirstOrDefault();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						break;
					case 6:
						flag = dataRow != null;
						num3 = 5;
						continue;
					case 4:
						obj = new _Closure_0024__18_002D0();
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
			obj._0024VB_0024Local_tLabel = tLabel;
			num = 16;
		}
	}

	public static string Return_QuanHuyen_Label_by_ID(int ID)
	{
		int num = 1;
		string result = default;
		string text = default;
		bool flag = default;
		DataRow[] array = default;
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
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						goto case 6;
					case 3:
					case 4:
						return result;
					case 1:
						text = "";
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 12;
						}
						continue;
					case 5:
						break;
					case 6:
						result = text;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 4;
						}
						continue;
					case 7:
						if (!flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num3 = 9;
							}
							continue;
						}
						break;
					case 2:
						flag = array.Count() > 0;
						num3 = 7;
						continue;
					case 0:
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA7BD9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 2;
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
			text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6D68A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
			num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
			{
				num = 14;
			}
		}
	}

	public static string Return_QC02_Vunggio_by_QuanhuyenID(int Tinh_id, int QuanHuyen_ID, string chuThich)
	{
		int num = 14;
		bool flag2 = default;
		int num5 = default;
		DataRow[] array = default;
		bool flag = default;
		bool flag3 = default;
		DataRow[] array2 = default;
		string text2 = default;
		int num4 = default;
		DataRow dataRow = default;
		string text3 = default;
		string result = default;
		string text = default;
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
						if (num2 == 26)
						{
							goto case 16;
						}
						if (num2 == 1007)
						{
							goto end_IL_0014;
						}
						goto case 8;
					case 3:
					case 9:
						flag2 = num5 < array.Length;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
						{
							num3 = 19;
						}
						continue;
					case 17:
						if (flag)
						{
							num3 = 15;
							continue;
						}
						goto case 7;
					case 12:
						if (!flag3)
						{
							num3 = 16;
							continue;
						}
						goto case 18;
					case 18:
						array = array2;
						num3 = 5;
						continue;
					case 6:
						flag3 = array2.Count() > 0;
						num3 = 12;
						continue;
					case 14:
						text2 = Return_QuanHuyen_Label_by_ID(QuanHuyen_ID);
						num3 = 13;
						continue;
					case 19:
						if (!flag2)
						{
							num = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num = 26;
							}
							break;
						}
						goto case 11;
					case 5:
						num5 = 0;
						num = 9;
						break;
					case 10:
						num4 = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DB7AE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num3 = 16;
						}
						continue;
					case 0:
						text3 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E64082 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 10;
						continue;
					case 4:
						array2 = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E00F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD5F09 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 6;
						}
						continue;
					case 11:
						dataRow = array[num5];
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 16:
						result = text;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 15:
						text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C61A3B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 7;
						}
						continue;
					case 13:
						text = "";
						num3 = 4;
						continue;
					case 1:
					case 2:
						return result;
					case 7:
						num5 = checked(num5 + 1);
						num3 = 3;
						continue;
					case 8:
						flag = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(text3, chuThich, hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba) & (num4 == Tinh_id);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
						{
							num3 = 17;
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

	public static decimal Return_QC02_Giatoc_by_QuanhuyenID(int QuanHuyen_ID)
	{
		int num = 6;
		bool flag = default;
		DataRow[] array = default;
		decimal result = default;
		decimal num4 = default;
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
						if (num2 != 13)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 1:
						if (!flag)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 5:
						flag = array.Count() > 0;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
					case 4:
						goto end_IL_0010;
					case 6:
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448424A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(QuanHuyen_ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
						return result;
					case 3:
						break;
					}
					num4 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AEFF55 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
					num3 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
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
			while (num2 == 994);
			result = num4;
			num = 13;
		}
	}

	public static decimal Return_Gia_Tri_Ap_Luc_Gio_Wo(string Vung_Gio)
	{
		int num = 7;
		string text = default;
		decimal num4 = default;
		decimal result = default;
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
							goto case 7;
						}
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A16DA8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num = 8;
							break;
						}
						goto case 15;
					case 8:
					case 21:
						num4 = 155m;
						num3 = 3;
						continue;
					case 0:
					case 4:
						return result;
					case 7:
						text = Vung_Gio;
						num3 = 6;
						continue;
					case 1:
					case 17:
						num4 = 65m;
						num3 = 19;
						continue;
					case 2:
					case 3:
					case 10:
					case 12:
					case 14:
					case 19:
					case 20:
						result = num4;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x169789F7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 16;
					case 5:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211510D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
							{
								num = 28;
							}
							break;
						}
						goto case 9;
					case 11:
					case 18:
						num4 = 185m;
						num3 = 10;
						continue;
					case 15:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31373698 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 18;
							continue;
						}
						goto case 2;
					case 9:
						num4 = 125m;
						num3 = 12;
						continue;
					case 13:
						num4 = 95m;
						num3 = 2;
						continue;
					case 16:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6AED3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 13;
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

	public static void Relist_Tinh_Thanh(ComboBox cbo)
	{
		int num = 3;
		int num9 = default;
		int num11 = default;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		DataRow dataRow = default;
		int num7 = default;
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
						try
						{
							E4lyTvTius2NQHHOwtdL.DwUTAOlWLtI(cbo, 0, E4lyTvTius2NQHHOwtdL.mRoTiCO6HYk);
							int num8 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
							{
								num8 = 0;
							}
							while (true)
							{
								switch (num8)
								{
								case 0:
									return;
								}
								if (num9 == 988)
								{
									num8 = num9;
									continue;
								}
								return;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num10 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num10 = 0;
							}
							while (true)
							{
								switch (num10)
								{
								default:
									if (num11 == 989)
									{
										num10 = num11;
										break;
									}
									return;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num10 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
									{
										num10 = 4;
									}
									break;
								case 1:
									return;
								}
							}
						}
					case 4:
						break;
					case 0:
						try
						{
							enumerator = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
							{
								num4 = 10;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_01af;
										}
										goto case 1;
									}
									if (!flag)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
										{
											num4 = 3;
										}
										continue;
									}
									goto case 3;
								case 3:
									dataRow = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num4 = 2;
									continue;
								case 2:
									DwblSbTi2eajhNTABFVQ.DwUTAOlWLtI(cbo.Items, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB886E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), DwblSbTi2eajhNTABFVQ.zmZTiKo3D1y);
									num4 = 4;
									continue;
								case 1:
								case 4:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num5 = 12;
									goto IL_01af;
								case 0:
									break;
									IL_01af:
									num4 = num5;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
								{
									num6 = 0;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_02ec;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
									{
										num6 = 1;
									}
									continue;
									end_IL_02ec:
									break;
								}
							}
						}
						break;
					case 1:
						return;
					case 3:
						ieeuj0TiBP4tRP0YE9rU.DwUTAOlWLtI(cbo.Items, ieeuj0TiBP4tRP0YE9rU.NB6Tibqy3Eg);
						num3 = 2;
						continue;
					case 2:
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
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
				continue;
				end_IL_0010:
				break;
			}
			num = 11;
		}
	}

	public static void Relist_Quan_Huyen(ComboBox cbo, string TinhThanh)
	{
		int num = 3;
		List<IGrouping<string, DataRow>>.Enumerator enumerator = default;
		List<IGrouping<string, DataRow>> list = default;
		int num9 = default;
		List<DataRow> list2 = default;
		IGrouping<string, DataRow> current = default;
		bool flag = default;
		int num11 = default;
		int num5 = default;
		int num7 = default;
		DataRow[] source = default;
		int num12 = default;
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
					case 4:
						try
						{
							enumerator = list.GetEnumerator();
							int num8 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num8 = 0;
							}
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 != 13)
									{
										if (num9 == 993)
										{
											goto IL_0110;
										}
										goto case 0;
									}
									list2 = current.ToList();
									num8 = 5;
									continue;
								case 0:
								case 4:
									flag = enumerator.MoveNext();
									num8 = 2;
									continue;
								case 5:
									DwblSbTi2eajhNTABFVQ.DwUTAOlWLtI(cbo.Items, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(list2[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD8BC9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), DwblSbTi2eajhNTABFVQ.zmZTiKo3D1y);
									num8 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
									{
										num8 = 8;
									}
									continue;
								case 3:
									current = enumerator.Current;
									num9 = 13;
									goto IL_0110;
								case 2:
									if (!flag)
									{
										num8 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
										{
											num8 = 1;
										}
										continue;
									}
									goto case 3;
								case 1:
									break;
									IL_0110:
									num8 = num9;
									continue;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num10 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num10 = 0;
							}
							while (true)
							{
								switch (num10)
								{
								default:
									if (num11 == 988)
									{
										num10 = num11;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 5;
					case 2:
						goto end_IL_0010;
					case 3:
						ieeuj0TiBP4tRP0YE9rU.DwUTAOlWLtI(cbo.Items, ieeuj0TiBP4tRP0YE9rU.NB6Tibqy3Eg);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
						try
						{
							E4lyTvTius2NQHHOwtdL.DwUTAOlWLtI(cbo, 0, E4lyTvTius2NQHHOwtdL.mRoTiCO6HYk);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num4 = 1;
							}
							while (true)
							{
								switch (num4)
								{
								case 0:
									return;
								}
								if (num5 == 988)
								{
									num4 = num5;
									continue;
								}
								return;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num6 = 0;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										num6 = num7;
										break;
									}
									goto case 1;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 2;
									break;
								case 0:
									bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(ex2, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), MsgBoxStyle.OkOnly, null, bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
									{
										num6 = 3;
									}
									break;
								case 2:
									return;
								}
							}
						}
					case 1:
						return;
					case 5:
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 12;
						}
						continue;
					case 6:
						list = source.GroupBy((_Closure_0024__._0024I24_002D0 == null) ? (_Closure_0024__._0024I24_002D0 = [SpecialName] (DataRow t) =>
						{
							int num13 = 2;
							string result = default;
							while (true)
							{
								int num14 = num13;
								while (true)
								{
									switch (num14)
									{
									default:
										if (num13 == 990)
										{
											goto end_IL_0014;
										}
										goto case 0;
									case 0:
									case 1:
										return result;
									case 2:
										result = t.Field<string>(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B38FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290));
										num14 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
										{
											num14 = 2;
										}
										break;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure_0024__._0024I24_002D0).ToList();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 6;
						}
						continue;
					}
					switch (num2)
					{
					case 994:
						break;
					default:
						return;
					case 13:
						source = GZijlZTyiyo5amcNh2UD.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE017C4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(num12, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7870D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F703AC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), GZijlZTyiyo5amcNh2UD.dfCTyr97v0M);
						num3 = 6;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num12 = Return_TinhThanh_ID_by_Label(TinhThanh);
			num = 13;
		}
	}

	public static void Relist_Chu_Thich(ComboBox cbo, string QuanHuyen, string TinhThanh, Label lblTatCaVung)
	{
		int num = 21;
		bool flag2 = default;
		ArrayList arrayList = default;
		DataRow[] array2 = default;
		DataRow[] array = default;
		int num5 = default;
		string text2 = default;
		DataRow dataRow = default;
		ArrayList arrayList2 = default;
		bool flag = default;
		string text = default;
		int num4 = default;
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
						if (num2 != 33)
						{
							if (num2 == 1014)
							{
								goto end_IL_0014;
							}
							goto case 15;
						}
						if (flag2)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 10;
					case 16:
						clsFunc.Relist_Array_to_Combo(cbo, arrayList);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 13;
						}
						continue;
					case 13:
						ANy6s4TCifHqpFh5ETSl.DwUTAOlWLtI(lblTatCaVung, true, ANy6s4TCifHqpFh5ETSl.kJKTCrIlMIj);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 26;
						}
						continue;
					case 7:
						vXAT27TCkrI5nlos7CyA.DwUTAOlWLtI(cbo, "", vXAT27TCkrI5nlos7CyA.xRJTC3HYcKb);
						num3 = 23;
						continue;
					case 8:
						return;
					case 26:
						return;
					case 15:
						ANy6s4TCifHqpFh5ETSl.DwUTAOlWLtI(cbo, true, ANy6s4TCifHqpFh5ETSl.kJKTCrIlMIj);
						num3 = 24;
						continue;
					case 24:
						ANy6s4TCifHqpFh5ETSl.DwUTAOlWLtI(lblTatCaVung, false, ANy6s4TCifHqpFh5ETSl.kJKTCrIlMIj);
						num3 = 8;
						continue;
					case 21:
						ieeuj0TiBP4tRP0YE9rU.DwUTAOlWLtI(cbo.Items, ieeuj0TiBP4tRP0YE9rU.NB6Tibqy3Eg);
						num3 = 20;
						continue;
					case 22:
						array2 = array;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num3 = 9;
						}
						continue;
					case 1:
						flag2 = array.Length > 1;
						num = 33;
						break;
					case 11:
						num5 = 0;
						num = 6;
						break;
					case 4:
						text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720CCE8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						arrayList2 = tLGMSk7T3sw1ACCyIoJ.ObF7INduLs(text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA0D43 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b));
						num3 = 19;
						continue;
					case 9:
						num5 = checked(num5 + 1);
						num = 12;
						break;
					case 6:
					case 12:
						flag = num5 < array2.Length;
						num3 = 3;
						continue;
					case 25:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6FFD8F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(num4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num = 18;
						break;
					case 5:
						arrayList = new ArrayList();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 22;
						}
						continue;
					case 10:
						ieeuj0TiBP4tRP0YE9rU.DwUTAOlWLtI(cbo.Items, ieeuj0TiBP4tRP0YE9rU.NB6Tibqy3Eg);
						num3 = 7;
						continue;
					case 14:
					case 17:
						dataRow = array2[num5];
						num3 = 4;
						continue;
					case 3:
						if (flag)
						{
							num3 = 14;
							continue;
						}
						goto case 16;
					case 2:
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, text, IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 20;
						}
						continue;
					case 20:
						num4 = Return_TinhThanh_ID_by_Label(TinhThanh);
						num3 = 25;
						continue;
					case 23:
						ANy6s4TCifHqpFh5ETSl.DwUTAOlWLtI(cbo, false, ANy6s4TCifHqpFh5ETSl.kJKTCrIlMIj);
						num3 = 13;
						continue;
					case 18:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04C072 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), xHXR3Zy4YK2rMZ2G6x4.z8HyyGgusN(QuanHuyen), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 2;
						}
						continue;
					case 19:
						AwvuNYT5uaMhgdiJpf47.DwUTAOlWLtI(arrayList, arrayList2, AwvuNYT5uaMhgdiJpf47.rN1T5CoQn14);
						num3 = 9;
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

	public static List<string> Return_List_Tinh_Thanh()
	{
		int num = 4;
		List<string> list = default;
		IEnumerator enumerator = default;
		int num4 = default;
		bool flag = default;
		DataRow dataRow = default;
		int num7 = default;
		List<string> result = default;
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
					goto case 4;
				case 4:
					list = new List<string>();
					num2 = 3;
					continue;
				case 3:
					try
					{
						enumerator = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_New_QC02_Tinh_Thanh_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
						int num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 7;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 != 12)
								{
									if (num4 == 992)
									{
										goto IL_00bf;
									}
								}
								else if (!flag)
								{
									num3 = 3;
									continue;
								}
								goto case 2;
							case 2:
								dataRow = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
								{
									num3 = 11;
								}
								continue;
							case 0:
							case 4:
							{
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								int num5 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
								{
									num5 = 12;
								}
								num4 = num5;
								goto IL_00bf;
							}
							case 1:
								list.Add(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448C474 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
								{
									num3 = 0;
								}
								continue;
							case 3:
								break;
								IL_00bf:
								num3 = num4;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num6;
						if (!(enumerator is IDisposable))
						{
							num6 = 2;
							goto IL_0208;
						}
						goto IL_0250;
						IL_0250:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						num6 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num6 = 8;
						}
						goto IL_0208;
						IL_0208:
						while (true)
						{
							switch (num6)
							{
							default:
								if (num7 == 990)
								{
									goto IL_0204;
								}
								break;
							case 2:
								goto end_IL_0208;
							case 0:
								break;
							case 1:
								goto end_IL_0208;
							}
							goto IL_0250;
							IL_0204:
							num6 = num7;
							continue;
							end_IL_0208:
							break;
						}
					}
					break;
				case 1:
				case 2:
					return result;
				case 0:
					break;
				}
				result = list;
				num2 = 2;
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static List<string> Return_List_Quan_Huyen(int TinhThanhID)
	{
		int num = 5;
		List<IGrouping<string, DataRow>>.Enumerator enumerator = default;
		List<IGrouping<string, DataRow>> list = default;
		int num5 = default;
		List<string> list2 = default;
		List<DataRow> list3 = default;
		bool flag = default;
		IGrouping<string, DataRow> current = default;
		int num7 = default;
		List<string> result = default;
		DataRow[] source = default;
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
							goto case 5;
						}
						try
						{
							enumerator = list.GetEnumerator();
							int num4 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num4 = 1;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									switch (num5)
									{
									case 993:
										break;
									default:
										goto end_IL_0179;
									case 13:
										list2.Add(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(list3[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D065B8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
										num4 = 5;
										continue;
									}
									goto IL_0175;
								case 2:
								case 5:
									flag = enumerator.MoveNext();
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
									{
										num4 = 3;
									}
									continue;
								case 1:
									list3 = current.ToList();
									num5 = 13;
									goto IL_0175;
								case 3:
									if (!flag)
									{
										num4 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
										{
											num4 = 9;
										}
										continue;
									}
									break;
								case 0:
									break;
								case 4:
									goto end_IL_0179;
									IL_0175:
									num4 = num5;
									continue;
								}
								current = enumerator.Current;
								num4 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
								{
									num4 = 1;
								}
								continue;
								end_IL_0179:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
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
						goto case 3;
					case 3:
						result = list2;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						source = GZijlZTyiyo5amcNh2UD.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855523A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(TinhThanhID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21187BB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194D7B3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), GZijlZTyiyo5amcNh2UD.dfCTyr97v0M);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
					case 2:
						return result;
					case 5:
						list2 = new List<string>();
						num = 4;
						break;
					case 0:
						list = source.GroupBy((_Closure_0024__._0024I27_002D0 == null) ? (_Closure_0024__._0024I27_002D0 = [SpecialName] (DataRow t) =>
						{
							int num8 = 1;
							string result2 = default;
							while (true)
							{
								int num9 = num8;
								while (true)
								{
									switch (num9)
									{
									default:
										if (num8 == 990)
										{
											goto end_IL_0014;
										}
										goto case 0;
									case 0:
									case 2:
										return result2;
									case 1:
										result2 = t.Field<string>(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0347F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105));
										num9 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
										{
											num9 = 0;
										}
										break;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure_0024__._0024I27_002D0).ToList();
						num = 12;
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

	public static List<string> Return_List_Chu_Thich(string QuanHuyen, int TinhThanh_ID)
	{
		int num = 29;
		checked
		{
			List<string> list = default;
			string text2 = default;
			List<string> result = default;
			string text = default;
			DataRow dataRow = default;
			int num5 = default;
			bool flag4 = default;
			DataRow[] array2 = default;
			DataRow[] array = default;
			int num4 = default;
			bool flag2 = default;
			bool flag3 = default;
			string[] array3 = default;
			string[] array4 = default;
			_Closure_0024__28_002D0 obj = default;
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
							if (num2 != 38)
							{
								if (num2 == 1019)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							list.Add(JOH75jT9oeb7K9tAEm6k.DwUTAOlWLtI(text2, JOH75jT9oeb7K9tAEm6k.tV8T9IFNjgn));
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 8;
							}
							continue;
						case 6:
							result = list;
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num3 = 1;
							}
							continue;
						case 10:
							text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9C74A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num3 = 27;
							continue;
						case 19:
							num5 = 0;
							num3 = 21;
							continue;
						case 26:
						case 31:
							list.Add(text);
							num3 = 24;
							continue;
						case 23:
							flag4 = array2.Length > 1;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num3 = 23;
							}
							continue;
						case 12:
							dataRow = array[num4];
							num3 = 10;
							continue;
						case 25:
							if (!flag2)
							{
								num3 = 31;
								continue;
							}
							goto case 3;
						case 11:
							num4 = 0;
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
							{
								num3 = 16;
							}
							continue;
						case 14:
						case 16:
							flag3 = num4 < array.Length;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
							{
								num3 = 23;
							}
							continue;
						case 17:
							array3 = array4;
							num3 = 19;
							continue;
						case 20:
						case 24:
							num4++;
							num3 = 14;
							continue;
						case 18:
						case 22:
							return result;
						case 2:
							obj._0024VB_0024Local_TinhThanh_ID = TinhThanh_ID;
							num3 = 13;
							continue;
						case 3:
							array4 = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { ',' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
							num3 = 17;
							continue;
						case 8:
							num5++;
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num3 = 1;
							}
							continue;
						case 9:
							if (flag4)
							{
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 6;
						case 28:
							obj._0024VB_0024Local_QuanHuyen = QuanHuyen;
							num3 = 2;
							continue;
						case 13:
							list = new List<string>();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
							{
								num3 = 4;
							}
							continue;
						case 4:
							array2 = DlRmdSTC7cfT2lcOH4qj.DwUTAOlWLtI(Data_New_QC02_Quan_Huyen_Table, DlRmdSTC7cfT2lcOH4qj.Wd8TCyYJDA8).Where(obj._Lambda_0024__0).ToArray();
							num3 = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
							{
								num3 = 10;
							}
							continue;
						case 29:
							obj = new _Closure_0024__28_002D0(obj);
							num3 = 28;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 30;
							}
							continue;
						case 15:
							if (!flag3)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
								{
									num3 = 30;
								}
								continue;
							}
							goto case 12;
						case 27:
							flag2 = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DD50E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
							num3 = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
							{
								num3 = 14;
							}
							continue;
						case 0:
						case 30:
							break;
						case 5:
							if (!flag)
							{
								goto case 20;
							}
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
							{
								num3 = 26;
							}
							continue;
						case 1:
						case 21:
							flag = num5 < array3.Length;
							num3 = 35;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 5;
							}
							continue;
						case 7:
							array = array2;
							num3 = 11;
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
				text2 = array3[num5];
				num = 38;
			}
		}
	}

	static molFile_QC02()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool cvcOqswZwFcGjM6rlZ6W()
	{
		return XF8UOdwZTgwRdwi9lqlv == null;
	}

	internal static molFile_QC02 uth3LXwZoO6XWHRfbibY()
	{
		return XF8UOdwZTgwRdwi9lqlv;
	}
}
