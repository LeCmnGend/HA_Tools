using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_assistant;

[StandardModule]
public sealed class Helper_File
{
	public class KCS_File_Object
	{
		public ArrayList xArray;

		public List<string> xlist;

		private string file_name;

		private string file_name_default;

		private static KCS_File_Object CjEfvJwqGonuL8o0lpgy;

		public KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
			{
				num = 1;
			}
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					switch (num3)
					{
					case 990:
						break;
					default:
						return;
					case 10:
						xlist = new List<string>();
						num = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num = 0;
						}
						goto end_IL_0053;
					}
					goto IL_004f;
				case 2:
					return;
				case 1:
				{
					xArray = new ArrayList();
					int num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
					{
						num2 = 10;
					}
					num3 = num2;
					goto IL_004f;
				}
				case 0:
					{
						xlist = new List<string>();
						num = 2;
						break;
					}
					IL_004f:
					num = num3;
					break;
					end_IL_0053:
					break;
				}
			}
		}

		public KCS_File_Object(string _file_name, string _file_name_default = "")
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 12)
					{
						if (num2 == 992)
						{
							goto IL_003a;
						}
						goto case 2;
					}
					xlist = new List<string>();
					num = 3;
					break;
				case 1:
				{
					file_name_default = _file_name_default;
					int num3 = 12;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
					{
						num3 = 8;
					}
					num2 = num3;
					goto IL_003a;
				}
				case 4:
					xArray = new ArrayList();
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
					{
						num = 4;
					}
					break;
				case 2:
					xlist = new List<string>();
					num = 10;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
					{
						num = 0;
					}
					break;
				case 3:
					return;
				case 0:
					{
						file_name = _file_name;
						num = 1;
						break;
					}
					IL_003a:
					num = num2;
					break;
				}
			}
		}

		public void Add_TableName(string table_name)
		{
			int num = 2;
			string item = default;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						xlist.Add(item);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num2 = 6;
						}
						continue;
					case 2:
						item = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50800972 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), table_name, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num2 = 4;
						}
						continue;
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 990);
		}

		public void Add_Row(string xText)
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
						xlist.Add(xText);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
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

		public void Add_Row_withJsonConvert(object xobject)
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
					xlist.Add(clsFunc_JSON.JSON_Convert_Class_to_String(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xobject, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx)));
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		public void Add_Row_withJsonConvert_wType(object xobject)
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
					xlist.Add(clsFunc_JSON.JSON_Convert_Class_to_String_wType(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xobject, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx)));
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		public void Add_List<T>(List<T> xlist_object)
		{
			foreach (T item in xlist_object.ToList())
			{
				xlist.Add(clsFunc_JSON.JSON_Convert_Class_to_JSON(item));
			}
		}

		public bool Save()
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
						goto IL_0025;
					case 1:
						result = Save_File_Ex(file_name, xlist);
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_008f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_008f;
					IL_008f:
					return result;
				}
			}
		}

		public bool Load()
		{
			int num = 8;
			bool result = default;
			bool flag = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						int num4;
						switch (num3)
						{
						default:
							if (num2 != 15 && num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 5;
						case 1:
							goto end_IL_0010;
						case 5:
						case 6:
							return result;
						case 2:
							if (!flag)
							{
								num3 = 4;
								continue;
							}
							goto end_IL_0010;
						case 3:
							num4 = ((xlist.Count > 0) ? 1 : 0);
							break;
						case 0:
						case 4:
							result = false;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num3 = 6;
							}
							continue;
						case 7:
							if (xlist != null)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
								{
									num3 = 3;
								}
								continue;
							}
							num4 = 0;
							break;
						case 8:
							xlist = Load_File_Ex_v2(file_name, isWithMsg: false, file_name_default);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						flag = (byte)num4 != 0;
						num3 = 2;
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
		}

		public string Get_First()
		{
			int num = 2;
			string result = default;
			bool flag = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						int num4;
						switch (num3)
						{
						default:
							if (num2 != 13)
							{
								if (num2 == 994)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							goto case 3;
						case 6:
							result = xlist[0];
							num3 = 4;
							continue;
						case 5:
							goto end_IL_0010;
						case 2:
							if (xlist != null)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							num4 = 0;
							break;
						case 3:
						case 4:
							return result;
						case 1:
							num4 = ((xlist.Count > 0) ? 1 : 0);
							break;
						case 0:
							if (flag)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto end_IL_0010;
						}
						flag = (byte)num4 != 0;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 0;
						}
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				result = "";
				num = 13;
			}
		}

		public bool Check_TableName(string xText)
		{
			int num = 3;
			bool result = default;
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
							if (num2 != 12)
							{
								if (num2 == 993)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							result = true;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num3 = 1;
							}
							break;
						case 0:
							result = false;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 5;
							}
							break;
						case 1:
						case 4:
						case 5:
							return result;
						case 2:
							if (flag)
							{
								goto end_IL_0010;
							}
							goto case 0;
						case 3:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137E256 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0E2D5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 2;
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

		public string Get_TableName(string xText)
		{
			int num = 2;
			string text = default;
			string result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0029;
					case 2:
						text = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0E2D5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num2 = 1;
						}
						continue;
					case 1:
						result = text;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num2 = 5;
						}
						continue;
					case 0:
					case 3:
						break;
					}
					goto IL_00c2;
					IL_0029:
					if (num == 991)
					{
						break;
					}
					goto IL_00c2;
					IL_00c2:
					return result;
				}
			}
		}

		static KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool OPvQeuwqJV39HTZGmMtT()
		{
			return CjEfvJwqGonuL8o0lpgy == null;
		}

		internal static KCS_File_Object Neq1fnwqFRkWhwehqhsU()
		{
			return CjEfvJwqGonuL8o0lpgy;
		}
	}

	private const string SYS_SYMBOL_TABLE = "TABLE*";

	internal static Helper_File S7q0oFwtKeUTUybgaCqK;

	public static bool Save_File_Ex(string file_name, List<string> xlist)
	{
		int num = 5;
		bool result = default;
		List<string>.Enumerator enumerator = default;
		int num12 = default;
		string current = default;
		bool flag2 = default;
		StreamWriter streamWriter = default;
		int num14 = default;
		int num16 = default;
		bool flag3 = default;
		string text = default;
		int num18 = default;
		int num20 = default;
		bool flag = default;
		int num5 = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						goto case 0;
					case 0:
						return result;
					case 2:
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num8 = 2;
							while (true)
							{
								IL_008b:
								int num9 = num8;
								while (true)
								{
									switch (num9)
									{
									default:
										if (num8 == 991)
										{
											break;
										}
										goto end_IL_008f;
									case 0:
										try
										{
											enumerator = xlist.ToList().GetEnumerator();
											int num10 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
											{
												num10 = 0;
											}
											while (true)
											{
												switch (num10)
												{
												default:
													if (num12 == 12)
													{
														break;
													}
													if (num12 != 992)
													{
														goto end_IL_00f6;
													}
													goto IL_00f2;
												case 2:
													current = enumerator.Current;
													num10 = 5;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
													{
														num10 = 1;
													}
													continue;
												case 4:
													if (!flag2)
													{
														num10 = 8;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
														{
															num10 = 3;
														}
														continue;
													}
													goto case 2;
												case 0:
													break;
												case 1:
												{
													LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, current, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
													int num11 = 10;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
													{
														num11 = 12;
													}
													num12 = num11;
													goto IL_00f2;
												}
												case 3:
													goto end_IL_00f6;
													IL_00f2:
													num10 = num12;
													continue;
												}
												flag2 = enumerator.MoveNext();
												num10 = 4;
												continue;
												end_IL_00f6:
												break;
											}
										}
										finally
										{
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											int num13 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
											{
												num13 = 0;
											}
											while (true)
											{
												switch (num13)
												{
												default:
													if (num14 == 988)
													{
														num13 = num14;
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
									case 2:
										streamWriter = new StreamWriter(file_name, append: true, encoding);
										num9 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
										{
											num9 = 0;
										}
										continue;
									case 3:
										zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
										num9 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
										{
											num9 = 1;
										}
										continue;
									case 1:
										goto end_IL_008f;
									}
									goto IL_008b;
									continue;
									end_IL_008f:
									break;
								}
								break;
							}
						}
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num15 = 2;
							while (true)
							{
								switch (num15)
								{
								case 1:
									break;
								default:
									if (num16 == 990)
									{
										num15 = num16;
										continue;
									}
									break;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num15 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
									{
										num15 = 1;
									}
									continue;
								case 2:
									result = false;
									num15 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
									{
										num15 = 0;
									}
									continue;
								}
								break;
							}
							goto case 0;
						}
						break;
					case 10:
						if (flag3)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 6;
					case 1:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num17 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
							{
								num17 = 0;
							}
							while (true)
							{
								switch (num17)
								{
								default:
									if (num18 == 988)
									{
										num17 = num18;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						catch (Exception ex5)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex5, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex6 = ex5;
							int num19 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num19 = 3;
							}
							while (true)
							{
								switch (num19)
								{
								case 0:
									goto end_IL_042c;
								default:
									if (num20 == 990)
									{
										num19 = num20;
										continue;
									}
									break;
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num19 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
									{
										num19 = 0;
									}
									continue;
								case 1:
									break;
								}
								result = false;
								num19 = 2;
								continue;
								end_IL_042c:
								break;
							}
							goto case 0;
						}
						goto case 9;
					case 5:
						text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 4;
						continue;
					case 6:
						num3 = 2;
						continue;
					case 8:
						if (flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 9;
					case 7:
						break;
					case 4:
						flag = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 8;
						continue;
					case 3:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
							{
								num4 = 1;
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
							int num6 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
							{
								num6 = 0;
							}
							while (true)
							{
								switch (num6)
								{
								case 2:
									break;
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									goto case 0;
								case 0:
									result = false;
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
									{
										num6 = 1;
									}
									continue;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 2;
									continue;
								}
								break;
							}
							goto case 0;
						}
						goto case 6;
					case 9:
						flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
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
			result = true;
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
			{
				num = 17;
			}
		}
	}

	public static bool Save_File_Ex(string file_name, ArrayList xArray)
	{
		int num = 1;
		bool flag3 = default;
		string text2 = default;
		bool result = default;
		bool flag2 = default;
		int num18 = default;
		int num20 = default;
		int num14 = default;
		StreamWriter streamWriter = default;
		IEnumerator enumerator = default;
		int num10 = default;
		string text = default;
		bool flag = default;
		int num13 = default;
		int num16 = default;
		int num5 = default;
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
						if (num2 != 17 && num2 == 998)
						{
							goto end_IL_0014;
						}
						goto case 9;
					case 0:
						flag3 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text2, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 10;
						continue;
					case 10:
						if (flag3)
						{
							num3 = 4;
							continue;
						}
						break;
					case 9:
						return result;
					case 3:
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						text2 = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						if (flag2)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 3;
					case 4:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text2, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num17 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
							{
								num17 = 1;
							}
							while (true)
							{
								switch (num17)
								{
								default:
									if (num18 == 988)
									{
										num17 = num18;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						catch (Exception ex5)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex5, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex6 = ex5;
							int num19 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num19 = 5;
							}
							while (true)
							{
								switch (num19)
								{
								case 1:
									goto end_IL_01cd;
								default:
									if (num20 == 990)
									{
										num19 = num20;
										continue;
									}
									break;
								case 0:
									result = false;
									num19 = 2;
									continue;
								case 2:
									break;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num19 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
								{
									num19 = 7;
								}
								continue;
								end_IL_01cd:
								break;
							}
							goto case 9;
						}
						break;
					case 2:
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num8 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
							{
								num8 = 5;
							}
							while (true)
							{
								switch (num8)
								{
								default:
									if (num14 == 991)
									{
										num8 = num14;
										continue;
									}
									goto case 0;
								case 0:
									streamWriter = new StreamWriter(file_name, append: true, encoding);
									num8 = 3;
									continue;
								case 3:
									try
									{
										enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xArray, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num9 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
										{
											num9 = 6;
										}
										while (true)
										{
											switch (num9)
											{
											default:
												if (num10 != 12)
												{
													if (num10 != 992)
													{
														goto end_IL_02ee;
													}
													goto IL_02ea;
												}
												goto case 4;
											case 1:
											{
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												int num11 = 12;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
												{
													num11 = 5;
												}
												num10 = num11;
												goto IL_02ea;
											}
											case 4:
												flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num9 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
												{
													num9 = 3;
												}
												continue;
											case 2:
												if (!flag)
												{
													num9 = 7;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
													{
														num9 = 0;
													}
													continue;
												}
												break;
											case 3:
												break;
											case 0:
												goto end_IL_02ee;
												IL_02ea:
												num9 = num10;
												continue;
											}
											text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
											num9 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
											{
												num9 = 9;
											}
											continue;
											end_IL_02ee:
											break;
										}
									}
									finally
									{
										int num12;
										if (!(enumerator is IDisposable))
										{
											num12 = 6;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
											{
												num12 = 2;
											}
											goto IL_0432;
										}
										goto IL_047a;
										IL_0432:
										while (true)
										{
											switch (num12)
											{
											default:
												if (num13 == 990)
												{
													goto IL_042e;
												}
												goto end_IL_0432;
											case 2:
												goto end_IL_0432;
											case 0:
												break;
											case 1:
												goto end_IL_0432;
											}
											goto IL_047a;
											IL_042e:
											num12 = num13;
											continue;
											end_IL_0432:
											break;
										}
										goto end_IL_03f5;
										IL_047a:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num12 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
										{
											num12 = 1;
										}
										goto IL_0432;
										end_IL_03f5:;
									}
									break;
								case 2:
									break;
								case 1:
									goto end_IL_0272;
								}
								zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
								num8 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
								{
									num8 = 9;
								}
								continue;
								end_IL_0272:
								break;
							}
						}
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num15 = 2;
							while (true)
							{
								switch (num15)
								{
								case 1:
									break;
								default:
									if (num16 == 990)
									{
										num15 = num16;
										continue;
									}
									goto case 0;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num15 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
									{
										num15 = 1;
									}
									continue;
								case 2:
									result = false;
									num15 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
									{
										num15 = 2;
									}
									continue;
								}
								break;
							}
							goto case 9;
						}
						goto end_IL_0010;
					case 8:
						break;
					case 7:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num4 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num4 = 0;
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
							int num6 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
							{
								num6 = 6;
							}
							while (true)
							{
								switch (num6)
								{
								case 1:
									break;
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									break;
								case 0:
									result = false;
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
									{
										num6 = 2;
									}
									continue;
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
									{
										num6 = 1;
									}
									continue;
								}
								break;
							}
							goto case 9;
						}
						goto case 3;
					case 6:
						goto end_IL_0010;
					}
					flag2 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
					num3 = 5;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			result = true;
			num = 17;
		}
	}

	public static bool Save_File_Ex(string file_name, string xText)
	{
		int num = 1;
		bool result = default;
		List<string> list = default;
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
						if (num2 != 10 && num2 == 991)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 2:
						return result;
					case 1:
						list = new List<string>();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						break;
					case 0:
						list.Add(xText);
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
			result = Save_File_Ex(file_name, list);
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
			{
				num = 0;
			}
		}
	}

	public static List<string> Load_File_Ex_v2(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 16;
		bool flag3 = default;
		List<string> list = default;
		bool flag5 = default;
		List<string> result = default;
		bool flag4 = default;
		int num5 = default;
		string text = default;
		bool flag2 = default;
		bool flag = default;
		int num8 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num9;
					switch (num3)
					{
					default:
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						goto case 6;
					case 8:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 5;
						continue;
					case 15:
						if (!flag3)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 3;
					case 0:
					case 1:
					case 5:
						list = new List<string>();
						num3 = 11;
						continue;
					case 14:
						if (!flag5)
						{
							break;
						}
						goto case 8;
					case 2:
					case 4:
					case 13:
						return result;
					case 10:
						result = list;
						num3 = 13;
						continue;
					case 12:
						result = new List<string>();
						num3 = 2;
						continue;
					case 9:
						if (flag4)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 12;
					case 3:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 7;
							continue;
						}
						num9 = 0;
						goto IL_0481;
					case 16:
						flag3 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 17;
						}
						continue;
					case 6:
						flag4 = isWithMsg;
						num3 = 9;
						continue;
					case 7:
						num9 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						goto IL_0481;
					case 11:
						{
							try
							{
								StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
								int num4 = 4;
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 == 15)
										{
											break;
										}
										if (num5 == 995)
										{
											goto IL_024b;
										}
										goto case 5;
									case 4:
										text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
										num4 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
										{
											num4 = 5;
										}
										continue;
									case 3:
										if (flag2)
										{
											num4 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
											{
												num4 = 1;
											}
											continue;
										}
										goto case 4;
									case 5:
										flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
										num4 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
										{
											num4 = 11;
										}
										continue;
									case 2:
										if (flag)
										{
											num4 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
											{
												num4 = 13;
											}
											continue;
										}
										goto case 6;
									case 6:
									{
										list.Add(text);
										int num6 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
										{
											num6 = 15;
										}
										num5 = num6;
										goto IL_024b;
									}
									case 1:
										lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
										num4 = 7;
										continue;
									case 0:
										break;
									case 7:
										goto end_IL_024f;
										IL_024b:
										num4 = num5;
										continue;
									}
									flag2 = text == null;
									num4 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
									{
										num4 = 3;
									}
									continue;
									end_IL_024f:
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num7 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
								{
									num7 = 1;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 989)
										{
											num7 = num8;
											continue;
										}
										break;
									case 1:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
										{
											num7 = 7;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
							goto case 10;
						}
						IL_0481:
						flag5 = (byte)num9 != 0;
						num3 = 14;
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
			num = 23;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
			{
				num = 22;
			}
		}
	}

	public static ArrayList Load_File_Ex(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 8;
		bool flag4 = default;
		ArrayList result = default;
		ArrayList arrayList = default;
		bool flag5 = default;
		bool flag3 = default;
		int num5 = default;
		string text = default;
		bool flag = default;
		bool flag2 = default;
		int num8 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num9;
					switch (num3)
					{
					default:
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						goto case 13;
					case 10:
						if (flag4)
						{
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 12;
					case 13:
					case 14:
						return result;
					case 2:
					case 5:
					case 6:
						arrayList = new ArrayList();
						num3 = 9;
						continue;
					case 0:
						num9 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						break;
					case 4:
						if (!flag5)
						{
							num3 = 15;
							continue;
						}
						goto case 3;
					case 7:
						if (!flag3)
						{
							num3 = 2;
							continue;
						}
						goto case 11;
					case 3:
					case 15:
						result = null;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 6;
						continue;
					case 16:
						goto end_IL_0010;
					case 11:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
							{
								num3 = 1;
							}
							continue;
						}
						num9 = 0;
						break;
					case 8:
						flag3 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 7;
						continue;
					case 9:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num4 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num4 = 6;
							}
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num5 == 16)
									{
										break;
									}
									if (num5 == 996)
									{
										goto IL_0239;
									}
									goto case 1;
								case 6:
									text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num4 = 5;
									continue;
								case 8:
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num6 = 2;
									goto IL_0235;
								case 5:
									flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num4 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
									{
										num4 = 0;
									}
									continue;
								case 7:
									if (flag2)
									{
										num4 = 8;
										continue;
									}
									goto case 6;
								case 1:
								case 4:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num6 = 16;
									goto IL_0235;
								case 0:
									if (flag)
									{
										break;
									}
									num4 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
									{
										num4 = 1;
									}
									continue;
								case 3:
									break;
								case 2:
									goto end_IL_023d;
									IL_0239:
									num4 = num5;
									continue;
									IL_0235:
									num5 = num6;
									goto IL_0239;
								}
								flag2 = text == null;
								num4 = 7;
								continue;
								end_IL_023d:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num7 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
							{
								num7 = 1;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 989)
									{
										num7 = num8;
										continue;
									}
									break;
								case 1:
									break;
								case 0:
									goto end_IL_03d8;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
								{
									num7 = 7;
								}
								continue;
								end_IL_03d8:
								break;
							}
						}
						goto end_IL_0010;
					case 12:
						flag5 = isWithMsg;
						num3 = 4;
						continue;
					}
					flag4 = (byte)num9 != 0;
					num3 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
					{
						num3 = 10;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			result = arrayList;
			num = 23;
		}
	}

	public static string Load_File_Ex_to_String(string file_name, bool isWithMsg = false)
	{
		int num = 8;
		string result = default;
		ArrayList arrayList = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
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
						num4 = 1;
						goto IL_0193;
					case 4:
						result = "";
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						num4 = ((P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0) ? 1 : 0);
						goto IL_0193;
					case 1:
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						goto case 4;
					case 6:
					case 9:
						result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 2;
						}
						continue;
					case 7:
						if (arrayList == null)
						{
							break;
						}
						goto case 5;
					case 8:
						arrayList = Load_File_Ex(file_name, isWithMsg);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
					case 2:
					case 3:
						{
							return result;
						}
						IL_0193:
						flag = (byte)num4 != 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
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
			num = 16;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
			{
				num = 9;
			}
		}
	}

	public static string Get_TableName_from_String(string xText)
	{
		int num = 5;
		bool flag = default;
		string result = default;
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
						if (flag)
						{
							num = 2;
							break;
						}
						goto case 4;
					case 4:
						result = "";
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						result = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997C4BB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num3 = 3;
						continue;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5055A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953BC57 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num = 12;
						break;
					case 0:
					case 1:
					case 3:
						return result;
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

	static Helper_File()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool fx62wowtpHsKAoajHYMA()
	{
		return S7q0oFwtKeUTUybgaCqK == null;
	}

	internal static Helper_File AMJfNAwtVPKD8WJlNOjI()
	{
		return S7q0oFwtKeUTUybgaCqK;
	}
}
