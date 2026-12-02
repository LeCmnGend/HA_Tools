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

namespace QC02_Plugin;

[StandardModule]
public sealed class Helper_File
{
	public class KCS_File_Object
	{
		public ArrayList xArray;

		public List<string> xlist;

		private string file_name;

		private string file_name_default;

		private static KCS_File_Object YpKj6iwxXIffGZjksHSx;

		public KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
			{
				num = 3;
			}
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num3 != 10)
					{
						if (num3 == 990)
						{
							goto IL_004f;
						}
						goto case 2;
					}
					return;
				case 2:
					xlist = new List<string>();
					num = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
					{
						num = 0;
					}
					break;
				case 1:
					xArray = new ArrayList();
					num = 2;
					break;
				case 0:
					{
						xlist = new List<string>();
						int num2 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num2 = 10;
						}
						num3 = num2;
						goto IL_004f;
					}
					IL_004f:
					num = num3;
					break;
				}
			}
		}

		public KCS_File_Object(string _file_name, string _file_name_default = "")
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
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
					case 992:
						break;
					default:
						return;
					case 12:
						xlist = new List<string>();
						num = 3;
						goto end_IL_0053;
					}
					goto IL_004f;
				case 4:
					xlist = new List<string>();
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
					{
						num = 1;
					}
					break;
				case 2:
					return;
				case 3:
					file_name = _file_name;
					num = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
					{
						num = 0;
					}
					break;
				case 0:
					file_name_default = _file_name_default;
					num = 4;
					break;
				case 1:
					{
						xArray = new ArrayList();
						int num2 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num2 = 12;
						}
						num3 = num2;
						goto IL_004f;
					}
					IL_004f:
					num = num3;
					break;
					end_IL_0053:
					break;
				}
			}
		}

		public void Add_TableName(string table_name)
		{
			int num = 1;
			string item = default;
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
						xlist.Add(item);
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num2 = 2;
						}
						continue;
					case 2:
						return;
					case 1:
						break;
					}
					goto IL_0066;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0066;
					IL_0066:
					item = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28553730 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), table_name, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
					{
						num2 = 0;
					}
				}
			}
		}

		public void Add_Row(string xText)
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
					xlist.Add(xText);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
					{
						num2 = 0;
					}
				}
			}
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
					xlist.Add(clsFunc_JSON.JSON_Convert_Class_to_String(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xobject, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx)));
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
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
					xlist.Add(clsFunc_JSON.JSON_Convert_Class_to_String_wType(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xobject, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx)));
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
					{
						num2 = 3;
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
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
			int num = 6;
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
							if (num2 != 15)
							{
								if (num2 == 996)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							if (xlist != null)
							{
								num3 = 7;
								continue;
							}
							num4 = 0;
							goto IL_0174;
						case 1:
						case 5:
							result = false;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
							{
								num3 = 8;
							}
							continue;
						case 2:
							result = true;
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
							{
								num3 = 0;
							}
							continue;
						case 6:
							break;
						case 0:
						case 4:
						case 8:
							return result;
						case 7:
							num4 = ((xlist.Count > 0) ? 1 : 0);
							goto IL_0174;
						case 3:
							{
								if (!flag)
								{
									num3 = 5;
									continue;
								}
								goto case 2;
							}
							IL_0174:
							flag = (byte)num4 != 0;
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
				xlist = Load_File_Ex_v2(file_name, isWithMsg: false, file_name_default);
				num = 15;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
				{
					num = 9;
				}
			}
		}

		public string Get_First()
		{
			int num = 4;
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
							if (num2 != 14)
							{
								if (num2 == 995)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							goto case 6;
						case 0:
						case 5:
							result = "";
							num = 14;
							break;
						case 1:
							result = xlist[0];
							num = 7;
							break;
						case 6:
						case 7:
							return result;
						case 2:
							if (!flag)
							{
								num3 = 5;
								continue;
							}
							goto case 1;
						case 4:
							if (xlist != null)
							{
								num3 = 3;
								continue;
							}
							num4 = 0;
							goto IL_011e;
						case 3:
							{
								num4 = ((xlist.Count > 0) ? 1 : 0);
								goto IL_011e;
							}
							IL_011e:
							flag = (byte)num4 != 0;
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
			}
		}

		public bool Check_TableName(string xText)
		{
			int num = 5;
			bool flag = default;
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
							if (num2 != 13)
							{
								if (num2 == 994)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							goto case 0;
						case 4:
							if (!flag)
							{
								num = 13;
								break;
							}
							goto case 3;
						case 3:
							result = true;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num3 = 6;
							}
							continue;
						case 1:
						case 2:
						case 6:
							return result;
						case 0:
							result = false;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 1;
							}
							continue;
						case 5:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E223F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE072CE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num = 4;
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

		public string Get_TableName(string xText)
		{
			int num = 1;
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
						if (num == 991)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 1:
						text = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE21AC4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num2 = 0;
						}
						break;
					case 0:
						result = text;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num2 = 2;
						}
						break;
					case 2:
					case 3:
						return result;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool s8EsgHwx6L8QHp7wEsNF()
		{
			return YpKj6iwxXIffGZjksHSx == null;
		}

		internal static KCS_File_Object UVRU3ywxOCg3QKjqcamT()
		{
			return YpKj6iwxXIffGZjksHSx;
		}
	}

	private const string SYS_SYMBOL_TABLE = "TABLE*";

	private static Helper_File hf2Xw5wZWGPfqwuyZ8bb;

	public static bool Save_File_Ex(string file_name, List<string> xlist)
	{
		int num = 1;
		int num9 = default;
		StreamWriter streamWriter = default;
		List<string>.Enumerator enumerator = default;
		int num6 = default;
		string current = default;
		bool flag2 = default;
		int num8 = default;
		int num11 = default;
		bool result = default;
		string text = default;
		int num17 = default;
		int num19 = default;
		bool flag3 = default;
		int num13 = default;
		int num15 = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						goto case 3;
					case 4:
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num4 = 3;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num9 == 991)
									{
										num4 = num9;
										continue;
									}
									break;
								case 0:
									zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
									num4 = 2;
									continue;
								case 3:
									break;
								case 1:
									try
									{
										enumerator = xlist.ToList().GetEnumerator();
										int num5 = 4;
										while (true)
										{
											switch (num5)
											{
											default:
												if (num6 != 12)
												{
													if (num6 == 992)
													{
														goto IL_011a;
													}
													goto case 3;
												}
												goto end_IL_011e;
											case 3:
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, current, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												num5 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
												{
													num5 = 0;
												}
												break;
											case 2:
												current = enumerator.Current;
												num5 = 3;
												break;
											case 1:
												if (!flag2)
												{
													num6 = 12;
													goto IL_011a;
												}
												goto case 2;
											case 0:
											case 4:
												{
													flag2 = enumerator.MoveNext();
													num5 = 3;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
													{
														num5 = 1;
													}
													break;
												}
												IL_011a:
												num5 = num6;
												break;
											}
											continue;
											end_IL_011e:
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										int num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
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
									goto case 0;
								case 2:
									goto end_IL_008c;
								}
								streamWriter = new StreamWriter(file_name, append: true, encoding);
								num4 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
								{
									num4 = 1;
								}
								continue;
								end_IL_008c:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num10 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
							{
								num10 = 2;
							}
							while (true)
							{
								switch (num10)
								{
								default:
									if (num11 == 990)
									{
										num10 = num11;
										continue;
									}
									break;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num10 = 2;
									continue;
								case 1:
									result = false;
									num10 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
									{
										num10 = 0;
									}
									continue;
								case 2:
									break;
								}
								break;
							}
							goto case 3;
						}
						goto end_IL_0010;
					case 8:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num16 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num16 = 4;
							}
							while (true)
							{
								switch (num16)
								{
								default:
									if (num17 == 988)
									{
										num16 = num17;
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
							int num18 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num18 = 1;
							}
							while (true)
							{
								switch (num18)
								{
								default:
									if (num19 == 990)
									{
										num18 = num19;
										continue;
									}
									break;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num18 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
									{
										num18 = 4;
									}
									continue;
								case 2:
									break;
								case 1:
									goto end_IL_03c4;
								}
								result = false;
								num18 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
								{
									num18 = 0;
								}
								continue;
								end_IL_03c4:
								break;
							}
							goto case 3;
						}
						goto case 7;
					case 5:
						goto end_IL_0010;
					case 6:
						if (flag3)
						{
							num3 = 8;
							continue;
						}
						goto case 7;
					case 2:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num12 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
							{
								num12 = 0;
							}
							while (true)
							{
								switch (num12)
								{
								default:
									if (num13 == 988)
									{
										num12 = num13;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num14 = 2;
							while (true)
							{
								switch (num14)
								{
								default:
									if (num15 == 990)
									{
										num14 = num15;
										continue;
									}
									break;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num14 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
									{
										num14 = 7;
									}
									continue;
								case 2:
									result = false;
									num14 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
									{
										num14 = 1;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
							goto case 3;
						}
						break;
					case 0:
						flag3 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 6;
						continue;
					case 1:
						text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 14;
						}
						continue;
					case 3:
						return result;
					case 7:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 9;
						}
						continue;
					case 9:
						if (flag)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
							{
								num3 = 13;
							}
							continue;
						}
						break;
					case 10:
						break;
					}
					num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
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
			result = true;
			num = 17;
		}
	}

	public static bool Save_File_Ex(string file_name, ArrayList xArray)
	{
		int num = 6;
		int num17 = default;
		StreamWriter streamWriter = default;
		IEnumerator enumerator = default;
		int num14 = default;
		string text2 = default;
		bool flag3 = default;
		int num16 = default;
		int num19 = default;
		bool result = default;
		string text = default;
		bool flag2 = default;
		int num9 = default;
		int num11 = default;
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
							goto case 7;
						}
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num12 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num12 = 0;
							}
							while (true)
							{
								switch (num12)
								{
								default:
									if (num17 == 991)
									{
										num12 = num17;
										continue;
									}
									goto end_IL_03a3;
								case 0:
									streamWriter = new StreamWriter(file_name, append: true, encoding);
									num12 = 2;
									continue;
								case 2:
									try
									{
										enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xArray, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num13 = 3;
										while (true)
										{
											switch (num13)
											{
											default:
												if (num14 != 12)
												{
													if (num14 != 992)
													{
														goto end_IL_040a;
													}
													goto IL_0406;
												}
												goto case 3;
											case 1:
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text2, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												num14 = 12;
												goto IL_0406;
											case 3:
												flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num13 = 9;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
												{
													num13 = 4;
												}
												continue;
											case 4:
												if (!flag3)
												{
													num13 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
													{
														num13 = 0;
													}
													continue;
												}
												break;
											case 2:
												break;
											case 0:
												goto end_IL_040a;
												IL_0406:
												num13 = num14;
												continue;
											}
											text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
											num13 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
											{
												num13 = 9;
											}
											continue;
											end_IL_040a:
											break;
										}
									}
									finally
									{
										int num15;
										if (!(enumerator is IDisposable))
										{
											num15 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
											{
												num15 = 6;
											}
											goto IL_0539;
										}
										goto IL_0581;
										IL_0539:
										while (true)
										{
											switch (num15)
											{
											default:
												if (num16 == 990)
												{
													goto IL_0535;
												}
												break;
											case 1:
												goto end_IL_0539;
											case 0:
												break;
											case 2:
												goto end_IL_0539;
											}
											goto IL_0581;
											IL_0535:
											num15 = num16;
											continue;
											end_IL_0539:
											break;
										}
										goto end_IL_04fc;
										IL_0581:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num15 = 2;
										goto IL_0539;
										end_IL_04fc:;
									}
									break;
								case 1:
									break;
								case 3:
									goto end_IL_03a3;
								}
								zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
								num12 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
								{
									num12 = 3;
								}
								continue;
								end_IL_03a3:
								break;
							}
						}
						catch (Exception ex5)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex5, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex6 = ex5;
							int num18 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num18 = 0;
							}
							while (true)
							{
								switch (num18)
								{
								default:
									if (num19 == 990)
									{
										num18 = num19;
										continue;
									}
									break;
								case 0:
									result = false;
									num18 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
									{
										num18 = 5;
									}
									continue;
								case 1:
									break;
								case 2:
									goto end_IL_062c;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num18 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
								{
									num18 = 2;
								}
								continue;
								end_IL_062c:
								break;
							}
							goto case 3;
						}
						goto case 10;
					case 6:
						text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 5;
						continue;
					case 1:
						flag2 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num8 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num8 = 0;
							}
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 988)
									{
										num8 = num9;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num10 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
							{
								num10 = 2;
							}
							while (true)
							{
								switch (num10)
								{
								default:
									if (num11 == 990)
									{
										goto IL_016c;
									}
									goto case 0;
								case 1:
									result = false;
									num10 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
									{
										num10 = 0;
									}
									continue;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num11 = 2;
									goto IL_016c;
								case 2:
									break;
									IL_016c:
									num10 = num11;
									continue;
								}
								break;
							}
							goto case 3;
						}
						goto case 1;
					case 5:
						flag = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num = 2;
						break;
					case 0:
						if (flag2)
						{
							num3 = 7;
							continue;
						}
						goto case 8;
					case 8:
						num = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num = 17;
						}
						break;
					case 7:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num4 = 4;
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
							{
								num6 = 3;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									break;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 2;
									continue;
								case 0:
									break;
								case 2:
									goto end_IL_02db;
								}
								result = false;
								num6 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
								{
									num6 = 1;
								}
								continue;
								end_IL_02db:
								break;
							}
							goto case 3;
						}
						goto case 8;
					case 10:
						result = true;
						num3 = 9;
						continue;
					case 3:
					case 9:
						return result;
					case 2:
						if (flag)
						{
							num3 = 4;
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

	public static bool Save_File_Ex(string file_name, string xText)
	{
		int num = 2;
		List<string> list = default;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						list.Add(xText);
						num3 = 3;
						continue;
					case 0:
					case 1:
						return result;
					case 3:
						result = Save_File_Ex(file_name, list);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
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
			list = new List<string>();
			num = 10;
		}
	}

	public static List<string> Load_File_Ex_v2(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 10;
		bool flag5 = default;
		int num6 = default;
		bool flag4 = default;
		string text = default;
		List<string> list = default;
		bool flag3 = default;
		int num9 = default;
		bool flag = default;
		bool flag2 = default;
		List<string> result = default;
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
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						goto case 7;
					case 2:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						num4 = 0;
						goto IL_046e;
					case 9:
						if (flag5)
						{
							num3 = 2;
							continue;
						}
						goto case 4;
					case 10:
						flag5 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 9;
						continue;
					case 5:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num5 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num5 = 13;
							}
							while (true)
							{
								int num7;
								switch (num5)
								{
								default:
									if (num6 != 15)
									{
										if (num6 == 995)
										{
											goto IL_0113;
										}
										goto case 1;
									}
									flag4 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num5 = 6;
									continue;
								case 4:
									list.Add(text);
									num5 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
									{
										num5 = 12;
									}
									continue;
								case 5:
									text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num7 = 15;
									goto IL_010f;
								case 1:
								case 3:
									flag3 = text == null;
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
									{
										num5 = 9;
									}
									continue;
								case 6:
									if (flag4)
									{
										num7 = 3;
										goto IL_010f;
									}
									goto case 4;
								case 7:
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num5 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
									{
										num5 = 2;
									}
									continue;
								case 0:
									if (flag3)
									{
										num5 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
										{
											num5 = 10;
										}
										continue;
									}
									goto case 5;
								case 2:
									break;
									IL_0113:
									num5 = num6;
									continue;
									IL_010f:
									num6 = num7;
									goto IL_0113;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num8 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
							{
								num8 = 6;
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
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num8 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
									{
										num8 = 0;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 15;
					case 3:
						flag = isWithMsg;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 0;
						}
						continue;
					case 12:
						if (flag2)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
							{
								num3 = 11;
							}
							continue;
						}
						goto case 3;
					case 15:
						result = list;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 12;
						}
						continue;
					case 4:
					case 8:
						list = new List<string>();
						num3 = 5;
						continue;
					case 1:
					case 13:
					case 14:
						return result;
					case 7:
						result = new List<string>();
						num3 = 14;
						continue;
					case 0:
						if (!flag)
						{
							break;
						}
						goto case 7;
					case 11:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 8;
						continue;
					case 6:
						{
							num4 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
							goto IL_046e;
						}
						IL_046e:
						flag2 = (byte)num4 != 0;
						num3 = 12;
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
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
			{
				num = 22;
			}
		}
	}

	public static ArrayList Load_File_Ex(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 1;
		int num6 = default;
		bool flag4 = default;
		bool flag5 = default;
		string text = default;
		ArrayList arrayList = default;
		int num8 = default;
		bool flag2 = default;
		ArrayList result = default;
		bool flag = default;
		bool flag3 = default;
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
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 13;
							continue;
						}
						num4 = 0;
						break;
					case 5:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num5 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num5 = 17;
							}
							while (true)
							{
								switch (num5)
								{
								default:
									if (num6 == 17)
									{
										goto case 9;
									}
									if (num6 == 997)
									{
										goto IL_00c3;
									}
									goto case 4;
								case 0:
									if (!flag4)
									{
										num5 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
										{
											num5 = 5;
										}
										continue;
									}
									goto case 9;
								case 8:
									if (!flag5)
									{
										num5 = 7;
										continue;
									}
									goto case 6;
								case 9:
									flag5 = text == null;
									num5 = 8;
									continue;
								case 6:
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num5 = 3;
									continue;
								case 4:
								case 7:
									text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num5 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
									{
										num5 = 14;
									}
									continue;
								case 1:
									flag4 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num5 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
									{
										num5 = 0;
									}
									continue;
								case 2:
								case 5:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num6 = 17;
									goto IL_00c3;
								case 3:
									break;
									IL_00c3:
									num5 = num6;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num7 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
							{
								num7 = 4;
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
									goto end_IL_029f;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num7 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
								{
									num7 = 0;
								}
								continue;
								end_IL_029f:
								break;
							}
						}
						goto case 8;
					case 4:
						if (flag2)
						{
							num3 = 7;
							continue;
						}
						goto case 7;
					case 7:
						result = null;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
					case 12:
					case 14:
						return result;
					case 2:
					case 3:
						arrayList = new ArrayList();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 17;
						}
						continue;
					case 0:
						if (flag)
						{
							goto end_IL_0010;
						}
						goto case 2;
					case 11:
					case 15:
						flag2 = isWithMsg;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num3 = 16;
						}
						continue;
					case 8:
						result = arrayList;
						num3 = 6;
						continue;
					case 10:
						if (!flag3)
						{
							num3 = 11;
							continue;
						}
						goto case 9;
					case 9:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 0;
						}
						continue;
					case 13:
						num4 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						break;
					}
					flag3 = (byte)num4 != 0;
					num3 = 10;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 22;
		}
	}

	public static string Load_File_Ex_to_String(string file_name, bool isWithMsg = false)
	{
		int num = 2;
		ArrayList arrayList = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						num4 = ((P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0) ? 1 : 0);
						goto IL_0156;
					case 1:
						if (arrayList != null)
						{
							break;
						}
						num4 = 1;
						goto IL_0156;
					case 3:
					case 4:
					case 7:
						return result;
					case 0:
					case 6:
						result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 7;
						continue;
					case 5:
						result = "";
						num3 = 3;
						continue;
					case 2:
						arrayList = Load_File_Ex(file_name, isWithMsg);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 12;
						}
						continue;
					case 8:
						{
							if (!flag)
							{
								num3 = 6;
								continue;
							}
							goto case 5;
						}
						IL_0156:
						flag = (byte)num4 != 0;
						num3 = 8;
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
			num = 15;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
			{
				num = 7;
			}
		}
	}

	public static string Get_TableName_from_String(string xText)
	{
		int num = 2;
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
							goto IL_003f;
						}
						if (flag)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 4;
					case 2:
						goto end_IL_0010;
					case 0:
						result = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABABDED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num3 = 3;
						continue;
					case 4:
						result = "";
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
					case 3:
					case 5:
						break;
					}
					goto IL_016d;
					IL_003f:
					if (num2 == 993)
					{
						break;
					}
					goto IL_016d;
					IL_016d:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABABDED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABABDED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
			num = 12;
		}
	}

	static Helper_File()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool bftwUGwZPxOpPSHxglpb()
	{
		return hf2Xw5wZWGPfqwuyZ8bb == null;
	}

	internal static Helper_File WSVeFvwZSyAa2gJ9H44V()
	{
		return hf2Xw5wZWGPfqwuyZ8bb;
	}
}
