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

namespace kcs_common_wpf;

[StandardModule]
public sealed class Helper_File
{
	public class KCS_File_Object
	{
		public ArrayList xArray;

		public List<string> xlist;

		private string file_name;

		private string file_name_default;

		internal static KCS_File_Object R1vbvawbyMytC4Ljt17v;

		public KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 10)
					{
						if (num2 == 990)
						{
							goto IL_004f;
						}
						goto case 0;
					}
					xlist = new List<string>();
					num = 2;
					break;
				case 0:
					xArray = new ArrayList();
					num2 = 10;
					goto IL_004f;
				case 1:
					return;
				case 2:
					{
						xlist = new List<string>();
						num = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num = 1;
						}
						break;
					}
					IL_004f:
					num = num2;
					break;
				}
			}
		}

		public KCS_File_Object(string _file_name, string _file_name_default = "")
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
			{
				num = 1;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					switch (num2)
					{
					case 992:
						break;
					default:
						return;
					case 12:
						file_name_default = _file_name_default;
						num = 4;
						goto end_IL_0053;
					}
					goto IL_004f;
				case 2:
					file_name = _file_name;
					num2 = 12;
					goto IL_004f;
				case 1:
					xlist = new List<string>();
					num = 2;
					break;
				case 3:
					return;
				case 0:
					xArray = new ArrayList();
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
					{
						num = 6;
					}
					break;
				case 4:
					{
						xlist = new List<string>();
						num = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num = 10;
						}
						break;
					}
					IL_004f:
					num = num2;
					break;
					end_IL_0053:
					break;
				}
			}
		}

		public void Add_TableName(string table_name)
		{
			int num = 2;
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
					case 1:
						xlist.Add(item);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num2 = 4;
						}
						continue;
					case 2:
						break;
					case 0:
						return;
					}
					goto IL_0064;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0064;
					IL_0064:
					item = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -1862639555 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), table_name, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
					{
						num2 = 1;
					}
				}
			}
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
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
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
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
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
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
						if (num == 990)
						{
							break;
						}
						goto case 1;
					case 1:
						result = Save_File_Ex(file_name, xlist);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num2 = 6;
						}
						continue;
					case 0:
					case 2:
						return result;
					}
					break;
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
								goto case 1;
							}
							goto case 2;
						case 2:
						case 3:
							return result;
						case 6:
							xlist = Load_File_Ex_v2(file_name, isWithMsg: false, file_name_default);
							num = 5;
							break;
						case 0:
							if (!flag)
							{
								num3 = 8;
								continue;
							}
							goto case 1;
						case 5:
							if (xlist != null)
							{
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
								{
									num3 = 4;
								}
								continue;
							}
							num4 = 0;
							goto IL_014a;
						case 7:
						case 8:
							result = false;
							num = 15;
							break;
						case 4:
							num4 = ((xlist.Count > 0) ? 1 : 0);
							goto IL_014a;
						case 1:
							{
								result = true;
								num3 = 3;
								continue;
							}
							IL_014a:
							flag = (byte)num4 != 0;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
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
							goto case 3;
						case 0:
							goto end_IL_0010;
						case 4:
							result = "";
							num3 = 3;
							continue;
						case 6:
							if (flag)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
								{
									num3 = 13;
								}
								continue;
							}
							goto case 4;
						case 2:
							if (xlist == null)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
								{
									num3 = 13;
								}
								continue;
							}
							goto case 5;
						case 3:
						case 7:
							return result;
						case 5:
							num4 = ((xlist.Count > 0) ? 1 : 0);
							break;
						case 1:
							num4 = 0;
							break;
						}
						flag = (byte)num4 != 0;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 2;
						}
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				result = xlist[0];
				num = 14;
			}
		}

		public bool Check_TableName(string xText)
		{
			int num = 1;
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
							if (num2 != 12 && num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 3;
						case 3:
						case 4:
							return result;
						case 1:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21185D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E97F8D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							if (flag)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto case 5;
						case 2:
							break;
						case 5:
							result = false;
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
				result = true;
				num = 12;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
				{
					num = 4;
				}
			}
		}

		public string Get_TableName(string xText)
		{
			int num = 3;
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
							goto IL_0029;
						case 2:
							result = text;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
						case 1:
							break;
						case 3:
							goto end_IL_0010;
						}
						goto IL_0083;
						IL_0029:
						if (num2 == 991)
						{
							break;
						}
						goto IL_0083;
						IL_0083:
						return result;
					}
					continue;
					end_IL_0010:
					break;
				}
				text = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0E2D5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
				num = 2;
			}
		}

		static KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool kcr95dwbiGwvidwdWaaD()
		{
			return R1vbvawbyMytC4Ljt17v == null;
		}

		internal static KCS_File_Object cGWyxewbrH0dTNSCBoTh()
		{
			return R1vbvawbyMytC4Ljt17v;
		}
	}

	private const string SYS_SYMBOL_TABLE = "TABLE*";

	internal static Helper_File kA97O6wkFCBaCX6USAQb;

	public static bool Save_File_Ex(string file_name, List<string> xlist)
	{
		int num = 3;
		string text = default;
		int num5 = default;
		int num7 = default;
		bool result = default;
		bool flag = default;
		int num17 = default;
		int num19 = default;
		bool flag2 = default;
		int num13 = default;
		StreamWriter streamWriter = default;
		List<string>.Enumerator enumerator = default;
		int num10 = default;
		bool flag3 = default;
		string current = default;
		int num12 = default;
		int num15 = default;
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
							goto case 4;
						}
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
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
							int num6 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num6 = 1;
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
								case 2:
									result = false;
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
									{
										num6 = 2;
									}
									continue;
								case 0:
									break;
								case 1:
									goto end_IL_02a1;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
								{
									num6 = 1;
								}
								continue;
								end_IL_02a1:
								break;
							}
							goto case 7;
						}
						goto case 10;
					case 5:
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						result = true;
						num3 = 9;
						continue;
					case 0:
						if (flag)
						{
							num = 17;
							break;
						}
						goto case 10;
					case 8:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num16 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num16 = 1;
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
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
									{
										num18 = 1;
									}
									continue;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num18 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
									{
										num18 = 1;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
							goto case 7;
						}
						goto case 5;
					case 10:
						flag2 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 17;
						}
						continue;
					case 1:
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num8 = 2;
							while (true)
							{
								switch (num8)
								{
								default:
									if (num13 == 991)
									{
										num8 = num13;
										continue;
									}
									break;
								case 1:
									zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
									num8 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
									{
										num8 = 7;
									}
									continue;
								case 3:
									try
									{
										enumerator = xlist.ToList().GetEnumerator();
										int num9 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
										{
											num9 = 2;
										}
										while (true)
										{
											switch (num9)
											{
											default:
												if (num10 != 12)
												{
													if (num10 == 992)
													{
														goto IL_03e9;
													}
													goto case 1;
												}
												if (!flag3)
												{
													num9 = 4;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
													{
														num9 = 5;
													}
													continue;
												}
												goto case 0;
											case 2:
											case 3:
												flag3 = enumerator.MoveNext();
												num10 = 12;
												goto IL_03e9;
											case 1:
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, current, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												num9 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
												{
													num9 = 3;
												}
												continue;
											case 0:
												current = enumerator.Current;
												num9 = 8;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
												{
													num9 = 1;
												}
												continue;
											case 4:
												break;
												IL_03e9:
												num9 = num10;
												continue;
											}
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										int num11 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
										{
											num11 = 3;
										}
										while (true)
										{
											switch (num11)
											{
											default:
												if (num12 == 988)
												{
													num11 = num12;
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
								case 2:
									break;
								case 0:
									goto end_IL_035b;
								}
								streamWriter = new StreamWriter(file_name, append: true, encoding);
								num8 = 3;
								continue;
								end_IL_035b:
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
									goto case 1;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num14 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num14 = 5;
									}
									continue;
								case 2:
									result = false;
									num14 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
									{
										num14 = 5;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
							goto case 7;
						}
						goto case 4;
					case 7:
					case 9:
						return result;
					case 6:
						if (flag2)
						{
							num3 = 8;
							continue;
						}
						goto case 5;
					case 2:
						flag = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num = 2;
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

	public static bool Save_File_Ex(string file_name, ArrayList xArray)
	{
		int num = 4;
		string text2 = default;
		int num18 = default;
		int num20 = default;
		bool result = default;
		bool flag3 = default;
		bool flag2 = default;
		int num14 = default;
		int num16 = default;
		int num10 = default;
		StreamWriter streamWriter = default;
		IEnumerator enumerator = default;
		int num6 = default;
		bool flag = default;
		string text = default;
		int num8 = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text2, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num17 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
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
								case 0:
									goto end_IL_02d3;
								default:
									if (num20 == 990)
									{
										num19 = num20;
										continue;
									}
									break;
								case 2:
									result = false;
									num19 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
									{
										num19 = 1;
									}
									continue;
								case 1:
									break;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num19 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
								{
									num19 = 0;
								}
								continue;
								end_IL_02d3:
								break;
							}
							goto case 6;
						}
						goto case 7;
					case 7:
						flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num3 = 0;
						}
						break;
					case 0:
						if (flag3)
						{
							num3 = 5;
							break;
						}
						goto case 1;
					case 9:
						if (flag2)
						{
							goto end_IL_0010;
						}
						goto case 7;
					case 2:
						result = true;
						num3 = 6;
						break;
					case 1:
						num3 = 10;
						break;
					case 4:
						text2 = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 3;
						break;
					case 6:
					case 8:
						return result;
					case 3:
						flag2 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text2, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 9;
						break;
					case 5:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num13 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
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
							int num15 = 2;
							while (true)
							{
								switch (num15)
								{
								case 0:
									break;
								default:
									if (num16 == 990)
									{
										num15 = num16;
										continue;
									}
									goto case 2;
								case 2:
									result = false;
									num15 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
									{
										num15 = 0;
									}
									continue;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num15 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
									{
										num15 = 7;
									}
									continue;
								}
								break;
							}
							goto case 6;
						}
						goto case 1;
					case 10:
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num4 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num4 = 5;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num10 != 991)
									{
										goto end_IL_038d;
									}
									goto IL_0389;
								case 3:
									streamWriter = new StreamWriter(file_name, append: true, encoding);
									num10 = 2;
									goto IL_0389;
								case 1:
									break;
								case 2:
									try
									{
										enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xArray, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num5 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
										{
											num5 = 1;
										}
										while (true)
										{
											switch (num5)
											{
											default:
												if (num6 != 12)
												{
													if (num6 == 992)
													{
														goto IL_0430;
													}
													goto case 1;
												}
												if (!flag)
												{
													num5 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
													{
														num5 = 4;
													}
													continue;
												}
												goto case 2;
											case 0:
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												num5 = 3;
												continue;
											case 1:
											case 3:
											{
												flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												int num7 = 12;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
												{
													num7 = 6;
												}
												num6 = num7;
												goto IL_0430;
											}
											case 2:
												text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num5 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
												{
													num5 = 8;
												}
												continue;
											case 4:
												break;
												IL_0430:
												num5 = num6;
												continue;
											}
											break;
										}
									}
									finally
									{
										if (!(enumerator is IDisposable))
										{
											num8 = 2;
											goto IL_054a;
										}
										goto IL_0596;
										IL_0596:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										int num9 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
										{
											num9 = 1;
										}
										goto IL_054e;
										IL_054a:
										num9 = num8;
										goto IL_054e;
										IL_054e:
										switch (num9)
										{
										case 2:
											goto end_IL_0526;
										case 0:
											goto IL_0596;
										case 1:
											goto end_IL_0526;
										}
										if (num8 == 990)
										{
											goto IL_054a;
										}
										goto IL_0596;
										end_IL_0526:;
									}
									break;
								case 0:
									goto end_IL_038d;
									IL_0389:
									num4 = num10;
									continue;
								}
								zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
								num4 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
								{
									num4 = 0;
								}
								continue;
								end_IL_038d:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num11 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
							{
								num11 = 1;
							}
							while (true)
							{
								switch (num11)
								{
								case 2:
									break;
								default:
									if (num12 == 990)
									{
										num11 = num12;
										continue;
									}
									break;
								case 1:
									result = false;
									num11 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
									{
										num11 = 8;
									}
									continue;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num11 = 2;
									continue;
								}
								break;
							}
							goto case 6;
						}
						goto case 2;
					}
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
		int num = 3;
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
						if (num2 == 10)
						{
							result = Save_File_Ex(file_name, list);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto IL_0037;
					case 2:
						goto end_IL_0010;
					case 3:
						list = new List<string>();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_00d1;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_00d1;
					IL_00d1:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			list.Add(xText);
			num = 10;
		}
	}

	public static List<string> Load_File_Ex_v2(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 3;
		bool flag = default;
		bool flag4 = default;
		List<string> list = default;
		List<string> result = default;
		int num7 = default;
		bool flag3 = default;
		string text = default;
		bool flag2 = default;
		int num9 = default;
		bool flag5 = default;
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
							goto case 16;
						}
						goto case 0;
					case 3:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 2;
						continue;
					case 9:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 11;
							continue;
						}
						goto case 14;
					case 7:
						if (flag4)
						{
							num3 = 8;
							continue;
						}
						goto case 8;
					case 0:
					case 4:
						list = new List<string>();
						num = 12;
						break;
					case 14:
						num4 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						goto IL_0442;
					case 10:
						result = list;
						num3 = 5;
						continue;
					case 8:
						result = new List<string>();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 18;
						}
						continue;
					case 1:
					case 5:
					case 13:
						return result;
					case 12:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num5 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
							{
								num5 = 7;
							}
							while (true)
							{
								int num6;
								switch (num5)
								{
								default:
									if (num7 != 15)
									{
										if (num7 == 995)
										{
											goto IL_01cc;
										}
										goto case 5;
									}
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num6 = 6;
									goto IL_01c8;
								case 3:
									if (flag3)
									{
										num5 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
										{
											num5 = 2;
										}
										continue;
									}
									break;
								case 7:
									text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num5 = 11;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
									{
										num5 = 5;
									}
									continue;
								case 2:
								case 4:
									flag2 = text == null;
									num5 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
									{
										num5 = 0;
									}
									continue;
								case 1:
									break;
								case 5:
									flag3 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num6 = 3;
									goto IL_01c8;
								case 0:
									if (flag2)
									{
										num6 = 15;
										goto IL_01c8;
									}
									goto case 7;
								case 6:
									goto end_IL_01d0;
									IL_01cc:
									num5 = num7;
									continue;
									IL_01c8:
									num7 = num6;
									goto IL_01cc;
								}
								list.Add(text);
								num5 = 4;
								continue;
								end_IL_01d0:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num8 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num8 = 2;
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
									break;
								case 1:
									goto end_IL_0369;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num8 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
								{
									num8 = 6;
								}
								continue;
								end_IL_0369:
								break;
							}
						}
						goto case 10;
					case 6:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num = 23;
						break;
					case 15:
						flag4 = isWithMsg;
						num3 = 7;
						continue;
					case 2:
						if (!flag)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 9;
					case 16:
						if (flag5)
						{
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 15;
					case 11:
						{
							num4 = 0;
							goto IL_0442;
						}
						IL_0442:
						flag5 = (byte)num4 != 0;
						num3 = 16;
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
		int num = 3;
		ArrayList result = default;
		bool flag5 = default;
		ArrayList arrayList = default;
		bool flag4 = default;
		int num5 = default;
		string text = default;
		bool flag3 = default;
		bool flag2 = default;
		int num8 = default;
		bool flag = default;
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
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 13;
						}
						goto case 0;
					case 15:
						result = null;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 22;
						}
						continue;
					case 3:
						flag5 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 2;
						continue;
					case 2:
						if (flag5)
						{
							num3 = 13;
							continue;
						}
						goto case 8;
					case 10:
						result = arrayList;
						num = 22;
						break;
					case 1:
					case 4:
						flag4 = isWithMsg;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 17;
						}
						continue;
					case 0:
					case 5:
						return result;
					case 11:
						num9 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						goto IL_0459;
					case 8:
					case 9:
						arrayList = new ArrayList();
						num3 = 12;
						continue;
					case 6:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 15;
						}
						continue;
					case 14:
						if (flag4)
						{
							num3 = 15;
							continue;
						}
						goto case 15;
					case 13:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 11;
							continue;
						}
						num9 = 0;
						goto IL_0459;
					case 12:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num4 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num4 = 11;
							}
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num5 != 15)
									{
										if (num5 == 995)
										{
											goto IL_0229;
										}
										goto case 0;
									}
									goto end_IL_022d;
								case 3:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 7;
									break;
								case 1:
									flag3 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num6 = 4;
									goto IL_0225;
								case 6:
								case 7:
									flag2 = text == null;
									num4 = 5;
									break;
								case 4:
									if (flag3)
									{
										num4 = 6;
										break;
									}
									goto case 3;
								case 2:
									text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
									{
										num4 = 1;
									}
									break;
								case 5:
									if (flag2)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
										{
											num4 = 0;
										}
										break;
									}
									goto case 2;
								case 0:
									{
										lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
										num6 = 14;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
										{
											num6 = 15;
										}
										goto IL_0225;
									}
									IL_0225:
									num5 = num6;
									goto IL_0229;
									IL_0229:
									num4 = num5;
									break;
								}
								continue;
								end_IL_022d:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num7 = 6;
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
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
									{
										num7 = 4;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 10;
					case 7:
						{
							if (!flag)
							{
								num = 4;
								break;
							}
							goto case 6;
						}
						IL_0459:
						flag = (byte)num9 != 0;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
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
		}
	}

	public static string Load_File_Ex_to_String(string file_name, bool isWithMsg = false)
	{
		int num = 5;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						if (arrayList == null)
						{
							num3 = 7;
							continue;
						}
						goto case 8;
					case 0:
					case 3:
					case 9:
						return result;
					case 1:
						result = "";
						num3 = 9;
						continue;
					case 8:
						num4 = ((P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0) ? 1 : 0);
						goto IL_0193;
					case 4:
					case 6:
						result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						goto case 1;
					case 5:
						break;
					case 7:
						{
							num4 = 1;
							goto IL_0193;
						}
						IL_0193:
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
			arrayList = Load_File_Ex(file_name, isWithMsg);
			num = 16;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
			{
				num = 7;
			}
		}
	}

	public static string Get_TableName_from_String(string xText)
	{
		int num = 3;
		bool flag = default;
		string result = default;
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
						if (!flag)
						{
							num3 = 2;
							continue;
						}
						goto case 1;
					case 1:
						result = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5055A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						break;
					case 0:
					case 4:
					case 5:
						return result;
					case 2:
					case 6:
						result = "";
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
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
			while (num2 == 994);
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BCAD3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132E985 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
			num = 13;
		}
	}

	static Helper_File()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool WIWoxuwklltLcATMmfmw()
	{
		return kA97O6wkFCBaCX6USAQb == null;
	}

	internal static Helper_File gpGbNpwkWjOTy8csU1CO()
	{
		return kA97O6wkFCBaCX6USAQb;
	}
}
