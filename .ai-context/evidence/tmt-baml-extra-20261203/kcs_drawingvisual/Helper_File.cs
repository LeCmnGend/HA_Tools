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

namespace kcs_drawingvisual;

[StandardModule]
public sealed class Helper_File
{
	public class KCS_File_Object
	{
		public ArrayList xArray;

		public List<string> xlist;

		private string file_name;

		private string file_name_default;

		private static KCS_File_Object qA4Df9wgLvJ6ZJHi0pxF;

		public KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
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
						num = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num = 1;
						}
						goto end_IL_003e;
					}
					goto IL_003a;
				case 1:
					xlist = new List<string>();
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
					{
						num = 0;
					}
					break;
				case 0:
					return;
				case 2:
					{
						xArray = new ArrayList();
						int num2 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num2 = 4;
						}
						num3 = num2;
						goto IL_003a;
					}
					IL_003a:
					num = num3;
					break;
					end_IL_003e:
					break;
				}
			}
		}

		public KCS_File_Object(string _file_name, string _file_name_default = "")
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
			{
				num = 4;
			}
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (num3 != 12)
					{
						if (num3 == 992)
						{
							goto IL_004f;
						}
						goto case 3;
					}
					xlist = new List<string>();
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
					{
						num = 5;
					}
					break;
				case 4:
					xArray = new ArrayList();
					num = 1;
					break;
				case 1:
					xlist = new List<string>();
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
					{
						num = 4;
					}
					break;
				case 3:
					file_name_default = _file_name_default;
					num2 = 12;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
					{
						num2 = 10;
					}
					goto IL_004b;
				case 0:
					file_name = _file_name;
					num2 = 3;
					goto IL_004b;
				case 2:
					return;
					IL_004f:
					num = num3;
					break;
					IL_004b:
					num3 = num2;
					goto IL_004f;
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
					case 2:
						return;
					case 0:
						xlist.Add(item);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num2 = 2;
						}
						continue;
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
					item = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888003E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), table_name, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
					{
						num2 = 3;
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
					xlist.Add(xText);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		public void Add_Row_withJsonConvert(object xobject)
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
						xlist.Add(clsFunc_JSON.JSON_Convert_Class_to_String(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xobject, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx)));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num2 = 1;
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
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
					{
						num2 = 6;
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
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num2 = 4;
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
							if (num2 != 15)
							{
								if (num2 == 996)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							num4 = ((xlist.Count > 0) ? 1 : 0);
							break;
						case 5:
							result = true;
							num3 = 6;
							continue;
						case 7:
							if (xlist == null)
							{
								num4 = 0;
								break;
							}
							goto end_IL_0010;
						case 0:
						case 2:
						case 6:
							return result;
						case 8:
							xlist = Load_File_Ex_v2(file_name, isWithMsg: false, file_name_default);
							num3 = 7;
							continue;
						case 4:
							if (!flag)
							{
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 5;
						case 1:
						case 3:
							result = false;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num3 = 12;
							}
							continue;
						}
						flag = (byte)num4 != 0;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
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
							if (num2 != 14)
							{
								if (num2 == 995)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							num4 = ((xlist.Count > 0) ? 1 : 0);
							goto IL_0148;
						case 2:
							if (xlist != null)
							{
								num = 14;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
								{
									num = 4;
								}
								break;
							}
							num4 = 0;
							goto IL_0148;
						case 1:
						case 5:
							result = "";
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
							{
								num3 = 12;
							}
							continue;
						case 7:
							result = xlist[0];
							num = 6;
							break;
						case 0:
						case 4:
						case 6:
							return result;
						case 3:
							{
								if (!flag)
								{
									num3 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
									{
										num3 = 1;
									}
									continue;
								}
								goto case 7;
							}
							IL_0148:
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
			}
		}

		public bool Check_TableName(string xText)
		{
			int num = 4;
			bool flag = default;
			bool result = default;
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
							if (num2 != 12)
							{
								goto end_IL_0014;
							}
							goto case 1;
						case 4:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953BC57 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA02AA7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
							{
								num3 = 3;
							}
							continue;
						case 1:
						case 2:
							return result;
						case 0:
							break;
						case 5:
							result = false;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							if (flag)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto case 5;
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
				while (num2 == 993);
				result = true;
				num = 12;
			}
		}

		public string Get_TableName(string xText)
		{
			int num = 3;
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
					case 3:
						text = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953BC57 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num2 = 2;
						continue;
					case 2:
						result = text;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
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

		internal static bool lKkUqLwgXA0qdnoBQdiB()
		{
			return qA4Df9wgLvJ6ZJHi0pxF == null;
		}

		internal static KCS_File_Object cNGYnnwg6u9hOcD0QSlf()
		{
			return qA4Df9wgLvJ6ZJHi0pxF;
		}
	}

	private const string SYS_SYMBOL_TABLE = "TABLE*";

	internal static Helper_File GK325CwMaoBA2MTNOXTl;

	public static bool Save_File_Ex(string file_name, List<string> xlist)
	{
		int num = 3;
		bool flag2 = default;
		bool flag3 = default;
		string text = default;
		int num17 = default;
		int num19 = default;
		bool result = default;
		int num13 = default;
		int num15 = default;
		int num9 = default;
		StreamWriter streamWriter = default;
		List<string>.Enumerator enumerator = default;
		int num6 = default;
		bool flag = default;
		string current = default;
		int num8 = default;
		int num11 = default;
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
						if (flag2)
						{
							num3 = 6;
							continue;
						}
						goto case 8;
					case 7:
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 10;
						}
						continue;
					case 8:
						flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 5;
						continue;
					case 6:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num16 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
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
									goto case 2;
								case 2:
									result = false;
									num18 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
									{
										num18 = 7;
									}
									continue;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num18 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
									{
										num18 = 0;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
							goto case 0;
						}
						goto case 8;
					case 9:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num12 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num12 = 5;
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
							int num14 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num14 = 2;
							}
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
									goto case 0;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num14 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
									{
										num14 = 3;
									}
									continue;
								case 2:
									result = false;
									num14 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
									{
										num14 = 0;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
							goto case 0;
						}
						goto case 7;
					case 0:
					case 4:
						return result;
					case 10:
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num4 = 2;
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
									goto case 1;
								case 1:
									zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
									{
										num4 = 6;
									}
									continue;
								case 2:
									streamWriter = new StreamWriter(file_name, append: true, encoding);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
									{
										num4 = 3;
									}
									continue;
								case 3:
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
														goto IL_03a5;
													}
													goto case 3;
												}
												goto end_IL_03a9;
											case 0:
											case 4:
												flag = enumerator.MoveNext();
												num5 = 3;
												break;
											case 1:
												current = enumerator.Current;
												num5 = 2;
												break;
											case 2:
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, current, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												num5 = 8;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
												{
													num5 = 0;
												}
												break;
											case 3:
												{
													if (!flag)
													{
														num6 = 12;
														goto IL_03a5;
													}
													goto case 1;
												}
												IL_03a5:
												num5 = num6;
												break;
											}
											continue;
											end_IL_03a9:
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										int num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
										{
											num7 = 6;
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
									goto case 1;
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
							int num10 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num10 = 7;
							}
							while (true)
							{
								switch (num10)
								{
								case 1:
									break;
								default:
									if (num11 != 990)
									{
										break;
									}
									goto IL_052d;
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num10 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
									{
										num10 = 1;
									}
									continue;
								case 0:
									{
										result = false;
										num11 = 2;
										goto IL_052d;
									}
									IL_052d:
									num10 = num11;
									continue;
								}
								break;
							}
							goto case 0;
						}
						goto case 1;
					case 2:
						break;
					case 5:
						if (flag3)
						{
							num3 = 9;
							continue;
						}
						goto case 7;
					case 3:
						text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 2;
						continue;
					case 1:
						result = true;
						num3 = 4;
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
			flag2 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
			num = 17;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
			{
				num = 15;
			}
		}
	}

	public static bool Save_File_Ex(string file_name, ArrayList xArray)
	{
		int num = 3;
		int num10 = default;
		IEnumerator enumerator = default;
		int num7 = default;
		bool flag2 = default;
		StreamWriter streamWriter = default;
		string text = default;
		int num9 = default;
		int num12 = default;
		bool result = default;
		string text2 = default;
		int num18 = default;
		int num20 = default;
		int num14 = default;
		int num16 = default;
		bool flag3 = default;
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
							goto case 8;
						}
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
							{
								num4 = 7;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num10 == 991)
									{
										num4 = num10;
										continue;
									}
									goto case 1;
								case 3:
									try
									{
										enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xArray, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
										{
											num5 = 0;
										}
										while (true)
										{
											int num6;
											switch (num5)
											{
											default:
												if (num7 != 12)
												{
													if (num7 == 992)
													{
														goto IL_034e;
													}
												}
												else if (!flag2)
												{
													num5 = 3;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
													{
														num5 = 0;
													}
													continue;
												}
												goto case 2;
											case 1:
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												num6 = 4;
												goto IL_034a;
											case 2:
												text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num5 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
												{
													num5 = 8;
												}
												continue;
											case 0:
											case 4:
												flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num6 = 12;
												goto IL_034a;
											case 3:
												break;
												IL_034a:
												num7 = num6;
												goto IL_034e;
												IL_034e:
												num5 = num7;
												continue;
											}
											break;
										}
									}
									finally
									{
										int num8;
										if (!(enumerator is IDisposable))
										{
											num8 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
											{
												num8 = 1;
											}
											goto IL_0481;
										}
										goto IL_04c9;
										IL_0481:
										while (true)
										{
											switch (num8)
											{
											default:
												if (num9 == 990)
												{
													goto IL_047d;
												}
												goto end_IL_0481;
											case 1:
												goto end_IL_0481;
											case 0:
												break;
											case 2:
												goto end_IL_0481;
											}
											goto IL_04c9;
											IL_047d:
											num8 = num9;
											continue;
											end_IL_0481:
											break;
										}
										goto end_IL_0444;
										IL_04c9:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num8 = 2;
										goto IL_0481;
										end_IL_0444:;
									}
									break;
								case 1:
									streamWriter = new StreamWriter(file_name, append: true, encoding);
									num4 = 3;
									continue;
								case 0:
									break;
								case 2:
									goto end_IL_02eb;
								}
								zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
								num4 = 2;
								continue;
								end_IL_02eb:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num11 = 2;
							while (true)
							{
								switch (num11)
								{
								default:
									if (num12 == 990)
									{
										num11 = num12;
										continue;
									}
									break;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num11 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
									{
										num11 = 0;
									}
									continue;
								case 2:
									break;
								case 1:
									goto end_IL_055f;
								}
								result = false;
								num11 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
								{
									num11 = 0;
								}
								continue;
								end_IL_055f:
								break;
							}
							goto case 1;
						}
						goto case 7;
					case 6:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text2, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num17 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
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
							int num19 = 2;
							while (true)
							{
								switch (num19)
								{
								default:
									if (num20 == 990)
									{
										num19 = num20;
										continue;
									}
									break;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num19 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
									{
										num19 = 0;
									}
									continue;
								case 2:
									break;
								case 0:
									goto end_IL_00ff;
								}
								result = false;
								num19 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
								{
									num19 = 2;
								}
								continue;
								end_IL_00ff:
								break;
							}
							goto case 1;
						}
						goto case 4;
					case 8:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num13 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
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
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num15 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num15 = 1;
							}
							while (true)
							{
								switch (num15)
								{
								default:
									if (num16 == 990)
									{
										num15 = num16;
										continue;
									}
									goto case 2;
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num15 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
									{
										num15 = 2;
									}
									continue;
								case 1:
									result = false;
									num15 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
									{
										num15 = 2;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
							goto case 1;
						}
						break;
					case 3:
						text2 = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 10;
						continue;
					case 10:
						if (flag3)
						{
							num3 = 8;
							continue;
						}
						break;
					case 1:
					case 9:
						return result;
					case 2:
						flag = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text2, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
						break;
					case 7:
						result = true;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 10;
						}
						continue;
					case 5:
						if (flag)
						{
							num3 = 6;
							continue;
						}
						goto case 4;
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
						if (num2 != 10)
						{
							goto IL_0037;
						}
						goto case 2;
					case 3:
						goto end_IL_0010;
					case 2:
						return result;
					case 0:
						list.Add(xText);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						break;
					}
					goto IL_00ad;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_00ad;
					IL_00ad:
					list = new List<string>();
					num3 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
					{
						num3 = 0;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			result = Save_File_Ex(file_name, list);
			num = 10;
		}
	}

	public static List<string> Load_File_Ex_v2(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 1;
		int num6 = default;
		bool flag4 = default;
		string text = default;
		bool flag5 = default;
		List<string> list = default;
		int num9 = default;
		List<string> result = default;
		bool flag3 = default;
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
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 16;
						continue;
					case 13:
						num4 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						goto IL_0455;
					case 4:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num5 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
							{
								num5 = 4;
							}
							while (true)
							{
								int num7;
								switch (num5)
								{
								default:
									if (num6 != 16)
									{
										if (num6 == 996)
										{
											goto IL_00cb;
										}
										goto case 4;
									}
									flag4 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num5 = 16;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
									{
										num5 = 2;
									}
									continue;
								case 4:
								case 7:
									flag5 = text == null;
									num5 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
									{
										num5 = 0;
									}
									continue;
								case 2:
									if (flag4)
									{
										goto case 4;
									}
									num7 = 3;
									goto IL_00c7;
								case 0:
									if (flag5)
									{
										num7 = 6;
										goto IL_00c7;
									}
									goto case 5;
								case 6:
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num5 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num5 = 12;
									}
									continue;
								case 5:
									text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num7 = 16;
									goto IL_00c7;
								case 3:
								case 8:
									list.Add(text);
									num5 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
									{
										num5 = 4;
									}
									continue;
								case 1:
									break;
									IL_00c7:
									num6 = num7;
									goto IL_00cb;
									IL_00cb:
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
							int num8 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
							{
								num8 = 1;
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
									break;
								case 0:
									goto end_IL_0290;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num8 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
								{
									num8 = 4;
								}
								continue;
								end_IL_0290:
								break;
							}
						}
						goto case 7;
					case 5:
					case 6:
						result = new List<string>();
						num3 = 12;
						continue;
					case 2:
						flag3 = isWithMsg;
						num = 8;
						break;
					case 8:
						if (!flag3)
						{
							num3 = 5;
							continue;
						}
						goto case 5;
					case 0:
						if (flag2)
						{
							num = 3;
							break;
						}
						goto case 14;
					case 10:
						if (flag)
						{
							num = 23;
							break;
						}
						goto case 2;
					case 9:
					case 11:
					case 12:
						return result;
					case 7:
						result = list;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 9;
						}
						continue;
					case 14:
					case 16:
						list = new List<string>();
						num3 = 4;
						continue;
					case 1:
						flag2 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 15;
							continue;
						}
						goto case 13;
					case 15:
						{
							num4 = 0;
							goto IL_0455;
						}
						IL_0455:
						flag = (byte)num4 != 0;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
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
		}
	}

	public static ArrayList Load_File_Ex(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 14;
		bool flag2 = default;
		int num6 = default;
		bool flag5 = default;
		string text = default;
		ArrayList arrayList = default;
		bool flag4 = default;
		int num8 = default;
		bool flag3 = default;
		bool flag = default;
		ArrayList result = default;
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
							goto case 15;
						}
						if (flag2)
						{
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 10;
					case 6:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 9;
							continue;
						}
						goto case 3;
					case 5:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num5 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
							{
								num5 = 0;
							}
							while (true)
							{
								switch (num5)
								{
								default:
									if (num6 != 17)
									{
										if (num6 == 997)
										{
											goto IL_00d2;
										}
										goto case 1;
									}
									if (!flag5)
									{
										num5 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
										{
											num5 = 1;
										}
										continue;
									}
									goto case 7;
								case 1:
								case 3:
									text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num5 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num5 = 13;
									}
									continue;
								case 0:
								case 9:
									flag5 = text == null;
									num6 = 17;
									goto IL_00d2;
								case 2:
								case 4:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num5 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
									{
										num5 = 9;
									}
									continue;
								case 7:
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num5 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
									{
										num5 = 17;
									}
									continue;
								case 5:
									if (flag4)
									{
										goto case 0;
									}
									num5 = 4;
									continue;
								case 6:
									flag4 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num5 = 5;
									continue;
								case 8:
									break;
									IL_00d2:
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
							int num7 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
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
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
									{
										num7 = 0;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 1;
					case 0:
					case 11:
						arrayList = new ArrayList();
						num = 5;
						break;
					case 13:
						if (flag3)
						{
							num = 6;
							break;
						}
						goto case 0;
					case 10:
						flag = isWithMsg;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 18;
						}
						continue;
					case 4:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 15;
						}
						continue;
					case 14:
						flag3 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 13;
						continue;
					case 7:
					case 8:
					case 12:
						return result;
					case 2:
						if (flag)
						{
							num3 = 15;
							continue;
						}
						goto case 15;
					case 1:
						result = arrayList;
						num3 = 7;
						continue;
					case 3:
						num4 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						goto IL_0455;
					case 15:
						result = null;
						num = 12;
						break;
					case 9:
						{
							num4 = 0;
							goto IL_0455;
						}
						IL_0455:
						flag2 = (byte)num4 != 0;
						num = 22;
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

	public static string Load_File_Ex_to_String(string file_name, bool isWithMsg = false)
	{
		int num = 3;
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
						if (num2 != 14)
						{
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						num4 = ((P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0) ? 1 : 0);
						break;
					case 3:
						arrayList = Load_File_Ex(file_name, isWithMsg);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						if (flag)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 4;
					case 2:
						if (arrayList == null)
						{
							num4 = 1;
							break;
						}
						goto end_IL_0010;
					case 5:
						result = "";
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
					case 1:
					case 7:
						return result;
					}
					flag = (byte)num4 != 0;
					num3 = 6;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 14;
		}
	}

	public static string Get_TableName_from_String(string xText)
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
					switch (num3)
					{
					default:
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						goto case 2;
					case 1:
						result = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5055A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num3 = 2;
						continue;
					case 4:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6345E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BEE50 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 3;
						continue;
					case 0:
					case 6:
						break;
					case 2:
					case 5:
						return result;
					case 3:
						if (!flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
							{
								num3 = 13;
							}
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
			result = "";
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
			{
				num = 5;
			}
		}
	}

	static Helper_File()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool lQFIZhwMeINQkJn5vMfd()
	{
		return GK325CwMaoBA2MTNOXTl == null;
	}

	internal static Helper_File HjrD3rwMMSjIUO3b7BlV()
	{
		return GK325CwMaoBA2MTNOXTl;
	}
}
