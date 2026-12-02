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

namespace TMT_2023;

[StandardModule]
public sealed class Helper_File
{
	public class KCS_File_Object
	{
		public ArrayList xArray;

		public List<string> xlist;

		private string file_name;

		private string file_name_default;

		private static KCS_File_Object abVXjOT8TpuTKhital4M;

		public KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
			{
				num = 0;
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
						goto case 1;
					}
					xlist = new List<string>();
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
					{
						num = 0;
					}
					break;
				case 1:
					xlist = new List<string>();
					num = 2;
					break;
				case 0:
				{
					xArray = new ArrayList();
					int num2 = 10;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
					{
						num2 = 0;
					}
					num3 = num2;
					goto IL_004f;
				}
				case 2:
					return;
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
							if (num2 == 12)
							{
								file_name = _file_name;
								num3 = 4;
								continue;
							}
							goto IL_0065;
						case 2:
							return;
						case 4:
							file_name_default = _file_name_default;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							goto end_IL_003a;
						case 3:
							xArray = new ArrayList();
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							break;
						}
						goto IL_00f0;
						IL_0065:
						if (num2 == 992)
						{
							break;
						}
						goto IL_00f0;
						IL_00f0:
						xlist = new List<string>();
						num3 = 2;
					}
					continue;
					end_IL_003a:
					break;
				}
				xlist = new List<string>();
				num = 12;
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
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num2 = 2;
						}
						continue;
					case 1:
						break;
					case 2:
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
					item = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132E985 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), table_name, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
					{
						num2 = 6;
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
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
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
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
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
						result = Save_File_Ex(file_name, xlist);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num2 = 2;
						}
						continue;
					case 0:
					case 1:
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
								goto case 4;
							}
							goto case 2;
						case 5:
							result = false;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
							{
								num3 = 2;
							}
							continue;
						case 7:
							num4 = ((xlist.Count > 0) ? 1 : 0);
							break;
						case 8:
							goto end_IL_0010;
						case 1:
							xlist = Load_File_Ex_v2(file_name, isWithMsg: false, file_name_default);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num3 = 14;
							}
							continue;
						case 0:
							if (xlist == null)
							{
								num3 = 4;
								continue;
							}
							goto case 7;
						case 2:
						case 6:
							return result;
						case 3:
							if (flag)
							{
								num3 = 8;
								continue;
							}
							goto case 5;
						case 4:
							num4 = 0;
							break;
						}
						flag = (byte)num4 != 0;
						num3 = 3;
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
			int num = 3;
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
								goto case 2;
							}
							goto case 0;
						case 3:
							if (xlist != null)
							{
								num3 = 2;
								continue;
							}
							num4 = 0;
							break;
						case 1:
							result = "";
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							num4 = ((xlist.Count > 0) ? 1 : 0);
							break;
						case 0:
						case 6:
							return result;
						case 4:
							goto end_IL_0010;
						case 5:
							if (flag)
							{
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto case 1;
						}
						flag = (byte)num4 != 0;
						num3 = 5;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				result = xlist[0];
				num = 13;
			}
		}

		public bool Check_TableName(string xText)
		{
			int num = 4;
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
							goto case 2;
						case 1:
							result = true;
							num = 5;
							break;
						case 0:
							result = false;
							num = 12;
							break;
						case 4:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BEE50 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -632384348 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 3;
							continue;
						case 2:
						case 5:
							return result;
						case 3:
							if (flag)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
								{
									num3 = 4;
								}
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
			}
		}

		public string Get_TableName(string xText)
		{
			int num = 2;
			string result = default;
			string text = default;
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
						goto case 1;
					case 1:
						result = text;
						num2 = 3;
						break;
					case 2:
						text = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6964B1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num2 = 4;
						}
						break;
					case 0:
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

		internal static bool ct7wN2T8waEEcLEmwFva()
		{
			return abVXjOT8TpuTKhital4M == null;
		}

		internal static KCS_File_Object ktjg37T8oudcRo2RTHaD()
		{
			return abVXjOT8TpuTKhital4M;
		}
	}

	private const string SYS_SYMBOL_TABLE = "TABLE*";

	internal static Helper_File yw75iZTvMMKySWonVbvM;

	public static bool Save_File_Ex(string file_name, List<string> xlist)
	{
		int num = 4;
		bool flag3 = default;
		string text = default;
		int num17 = default;
		int num19 = default;
		bool result = default;
		int num13 = default;
		StreamWriter streamWriter = default;
		List<string>.Enumerator enumerator = default;
		int num10 = default;
		bool flag2 = default;
		string current = default;
		int num12 = default;
		int num15 = default;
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
							goto case 1;
						}
						if (flag3)
						{
							num3 = 8;
							continue;
						}
						goto case 5;
					case 4:
						text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 3;
						continue;
					case 8:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num16 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num16 = 2;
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
							int num18 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
							{
								num18 = 2;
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
									goto case 0;
								case 0:
									result = false;
									num18 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
									{
										num18 = 4;
									}
									continue;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num18 = 2;
									continue;
								case 2:
									break;
								}
								break;
							}
							goto case 2;
						}
						goto case 5;
					case 5:
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
					case 6:
						return result;
					case 7:
						goto end_IL_0010;
					case 10:
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num8 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num8 = 1;
							}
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
								case 2:
									zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
									num8 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
									{
										num8 = 0;
									}
									continue;
								case 3:
									try
									{
										enumerator = xlist.ToList().GetEnumerator();
										int num9 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
										{
											num9 = 1;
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
														goto IL_02b2;
													}
													goto case 2;
												}
												if (!flag2)
												{
													num9 = 4;
													continue;
												}
												goto case 0;
											case 0:
												current = enumerator.Current;
												num9 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
												{
													num9 = 0;
												}
												continue;
											case 1:
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, current, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												num9 = 3;
												continue;
											case 2:
											case 3:
												flag2 = enumerator.MoveNext();
												num10 = 12;
												goto IL_02b2;
											case 4:
												break;
												IL_02b2:
												num9 = num10;
												continue;
											}
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										int num11 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
										{
											num11 = 0;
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
									goto case 2;
								case 1:
									break;
								case 0:
									goto end_IL_0224;
								}
								streamWriter = new StreamWriter(file_name, append: true, encoding);
								num8 = 3;
								continue;
								end_IL_0224:
								break;
							}
						}
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num14 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
							{
								num14 = 2;
							}
							while (true)
							{
								switch (num14)
								{
								case 1:
									goto end_IL_0453;
								default:
									if (num15 == 990)
									{
										num14 = num15;
										continue;
									}
									break;
								case 2:
									result = false;
									num14 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
									{
										num14 = 0;
									}
									continue;
								case 0:
									break;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num14 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
								{
									num14 = 1;
								}
								continue;
								end_IL_0453:
								break;
							}
							goto case 2;
						}
						break;
					case 1:
						if (flag)
						{
							num3 = 9;
							continue;
						}
						goto end_IL_0010;
					case 3:
						flag = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num4 = 2;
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
									num6 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
									{
										num6 = 1;
									}
									continue;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num6 = 1;
									}
									continue;
								}
								break;
							}
							goto case 2;
						}
						goto end_IL_0010;
					case 0:
						break;
					}
					result = true;
					num3 = 6;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
			num = 17;
		}
	}

	public static bool Save_File_Ex(string file_name, ArrayList xArray)
	{
		int num = 2;
		bool flag3 = default;
		bool flag2 = default;
		int num10 = default;
		StreamWriter streamWriter = default;
		IEnumerator enumerator = default;
		int num7 = default;
		bool flag = default;
		string text2 = default;
		int num9 = default;
		int num12 = default;
		bool result = default;
		int num18 = default;
		int num20 = default;
		string text = default;
		int num14 = default;
		int num16 = default;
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
							goto case 10;
						}
						if (flag3)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 3;
					case 8:
						if (flag2)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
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
									if (num10 == 991)
									{
										num4 = num10;
										continue;
									}
									goto case 2;
								case 2:
									streamWriter = new StreamWriter(file_name, append: true, encoding);
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
									{
										num4 = 0;
									}
									continue;
								case 3:
									break;
								case 0:
									try
									{
										enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xArray, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num5 = 3;
										while (true)
										{
											switch (num5)
											{
											default:
												if (num7 != 12)
												{
													if (num7 != 992)
													{
														break;
													}
													goto IL_017b;
												}
												if (!flag)
												{
													num5 = 1;
													continue;
												}
												goto case 4;
											case 2:
											case 3:
											{
												flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												int num6 = 12;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
												{
													num6 = 8;
												}
												num7 = num6;
												goto IL_017b;
											}
											case 0:
												LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text2, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
												num5 = 2;
												continue;
											case 4:
												text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num5 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
												{
													num5 = 3;
												}
												continue;
											case 1:
												break;
												IL_017b:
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
											num8 = 8;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
											{
												num8 = 1;
											}
											goto IL_0299;
										}
										goto IL_02bd;
										IL_0299:
										while (true)
										{
											switch (num8)
											{
											default:
												if (num9 == 990)
												{
													goto IL_0295;
												}
												break;
											case 2:
												break;
											case 1:
												goto end_IL_0299;
											case 0:
												goto end_IL_0299;
											}
											goto IL_02bd;
											IL_0295:
											num8 = num9;
											continue;
											end_IL_0299:
											break;
										}
										goto end_IL_025c;
										IL_02bd:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num8 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
										{
											num8 = 1;
										}
										goto IL_0299;
										end_IL_025c:;
									}
									break;
								case 1:
									goto end_IL_00d8;
								}
								zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
								num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
								{
									num4 = 2;
								}
								continue;
								end_IL_00d8:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num11 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
							{
								num11 = 6;
							}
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
									goto case 2;
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num11 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
									{
										num11 = 1;
									}
									continue;
								case 0:
									result = false;
									num11 = 2;
									continue;
								case 1:
									break;
								}
								break;
							}
							goto case 4;
						}
						goto case 6;
					case 3:
						flag2 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 8;
						continue;
					case 6:
						result = true;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 17;
						}
						continue;
					case 1:
						goto end_IL_0010;
					case 4:
					case 7:
						return result;
					case 0:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num17 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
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
							int num19 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
							{
								num19 = 1;
							}
							while (true)
							{
								switch (num19)
								{
								case 0:
									break;
								default:
									if (num20 == 990)
									{
										num19 = num20;
										continue;
									}
									break;
								case 1:
									result = false;
									num19 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
									{
										num19 = 2;
									}
									continue;
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num19 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
									{
										num19 = 3;
									}
									continue;
								}
								break;
							}
							goto case 4;
						}
						break;
					case 5:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num13 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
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
							int num15 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num15 = 3;
							}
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
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num15 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
									{
										num15 = 4;
									}
									continue;
								case 0:
									result = false;
									num15 = 2;
									continue;
								}
								break;
							}
							goto case 4;
						}
						goto case 3;
					case 2:
						text = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						break;
					}
					num3 = 10;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
					{
						num3 = 6;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag3 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						goto case 0;
					case 0:
						return result;
					case 2:
						list.Add(xText);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						list = new List<string>();
						num3 = 2;
						continue;
					case 1:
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
			result = Save_File_Ex(file_name, list);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
			{
				num = 10;
			}
		}
	}

	public static List<string> Load_File_Ex_v2(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 9;
		bool flag3 = default;
		string text = default;
		List<string> list = default;
		bool flag2 = default;
		int num9 = default;
		bool flag = default;
		bool flag5 = default;
		bool flag4 = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 9;
						}
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num5 = 7;
							while (true)
							{
								IL_0189:
								int num6 = num5;
								while (true)
								{
									IL_018d:
									int num7 = num6;
									while (true)
									{
										switch (num7)
										{
										default:
											if (num6 != 17 && num6 == 997)
											{
												goto IL_018d;
											}
											goto case 2;
										case 5:
											if (!flag3)
											{
												goto IL_01e6;
											}
											goto case 0;
										case 4:
										case 7:
											text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
											num7 = 6;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
											{
												num7 = 8;
											}
											continue;
										case 3:
											lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
											num7 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
											{
												num7 = 13;
											}
											continue;
										case 2:
											list.Add(text);
											num7 = 9;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
											{
												num7 = 9;
											}
											continue;
										case 8:
											flag3 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
											num7 = 5;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
											{
												num7 = 10;
											}
											continue;
										case 0:
										case 9:
											flag2 = text == null;
											num7 = 9;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
											{
												num7 = 6;
											}
											continue;
										case 6:
											if (!flag2)
											{
												num7 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
												{
													num7 = 1;
												}
												continue;
											}
											goto case 3;
										case 1:
											break;
										}
										break;
									}
									break;
									IL_01e6:
									num5 = 17;
									goto IL_0189;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num8 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
							{
								num8 = 0;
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
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
									{
										num8 = 2;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
						goto case 3;
					case 6:
					case 10:
						flag = isWithMsg;
						num3 = 11;
						continue;
					case 2:
					case 14:
						list = new List<string>();
						num = 23;
						break;
					case 0:
						if (!flag5)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 4;
					case 8:
						if (flag4)
						{
							num = 15;
							break;
						}
						goto case 2;
					case 9:
						flag4 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 8;
						continue;
					case 1:
						result = new List<string>();
						num3 = 5;
						continue;
					case 3:
						result = list;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 13;
						}
						continue;
					case 15:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 13;
							}
							continue;
						}
						goto case 16;
					case 4:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num3 = 2;
						}
						continue;
					case 5:
					case 7:
					case 12:
						return result;
					case 11:
						if (flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 1;
					case 16:
						num4 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						goto IL_04d1;
					case 13:
						{
							num4 = 0;
							goto IL_04d1;
						}
						IL_04d1:
						flag5 = (byte)num4 != 0;
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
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
		}
	}

	public static ArrayList Load_File_Ex(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 2;
		bool flag2 = default;
		ArrayList result = default;
		ArrayList arrayList = default;
		bool flag3 = default;
		int num6 = default;
		string text = default;
		bool flag5 = default;
		bool flag4 = default;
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
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						if (flag2)
						{
							num3 = 16;
							continue;
						}
						goto case 16;
					case 3:
						result = arrayList;
						num3 = 9;
						continue;
					case 16:
						result = null;
						num3 = 5;
						continue;
					case 6:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 12;
						continue;
					case 0:
					case 4:
						break;
					case 5:
					case 9:
					case 13:
						return result;
					case 7:
						if (!flag3)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 6;
					case 15:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num5 = 7;
							while (true)
							{
								switch (num5)
								{
								default:
									if (num6 != 16)
									{
										if (num6 == 996)
										{
											goto IL_01ad;
										}
										goto case 4;
									}
									goto end_IL_01b1;
								case 0:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num5 = 6;
									break;
								case 4:
								case 6:
									flag5 = text == null;
									num5 = 5;
									break;
								case 3:
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num6 = 16;
									goto IL_01ad;
								case 5:
									if (!flag5)
									{
										num5 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
										{
											num5 = 10;
										}
										break;
									}
									goto case 3;
								case 1:
									if (flag4)
									{
										num5 = 4;
										break;
									}
									goto case 0;
								case 8:
									flag4 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num5 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
									{
										num5 = 1;
									}
									break;
								case 2:
								case 7:
									{
										text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
										num5 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
										{
											num5 = 15;
										}
										break;
									}
									IL_01ad:
									num5 = num6;
									break;
								}
								continue;
								end_IL_01b1:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
							{
								num7 = 3;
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
								case 0:
									break;
								case 1:
									goto end_IL_0361;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
								{
									num7 = 1;
								}
								continue;
								end_IL_0361:
								break;
							}
						}
						goto case 3;
					case 10:
						num4 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						goto IL_04a7;
					case 8:
					case 11:
					case 12:
						arrayList = new ArrayList();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 15;
						}
						continue;
					case 17:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 14;
							}
							continue;
						}
						goto case 10;
					case 2:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						if (!flag)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 17;
					case 14:
						{
							num4 = 0;
							goto IL_04a7;
						}
						IL_04a7:
						flag3 = (byte)num4 != 0;
						num3 = 7;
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
			flag2 = isWithMsg;
			num = 8;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
			{
				num = 24;
			}
		}
	}

	public static string Load_File_Ex_to_String(string file_name, bool isWithMsg = false)
	{
		int num = 8;
		bool flag = default;
		string result = default;
		ArrayList arrayList = default;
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
						goto case 2;
					case 1:
						if (!flag)
						{
							num3 = 3;
							continue;
						}
						goto case 6;
					case 2:
					case 5:
						return result;
					case 7:
						if (arrayList != null)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num3 = 1;
							}
							continue;
						}
						num4 = 1;
						goto IL_0180;
					case 6:
						result = "";
						num3 = 2;
						continue;
					case 0:
						num4 = ((P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0) ? 1 : 0);
						goto IL_0180;
					case 3:
					case 4:
						break;
					case 8:
						{
							arrayList = Load_File_Ex(file_name, isWithMsg);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 7;
							}
							continue;
						}
						IL_0180:
						flag = (byte)num4 != 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 8;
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
			result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
			{
				num = 15;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						goto case 3;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F78567 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D5AD9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 4;
						continue;
					case 0:
					case 1:
					case 2:
						return result;
					case 4:
						if (!flag)
						{
							break;
						}
						goto case 6;
					case 6:
						result = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997C4BB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						result = "";
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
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
			num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
			{
				num = 13;
			}
		}
	}

	static Helper_File()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool ClEuAqTvv9DNjU2EGtjI()
	{
		return yw75iZTvMMKySWonVbvM == null;
	}

	internal static Helper_File xC9jBATvgl8xYak7wZdG()
	{
		return yw75iZTvMMKySWonVbvM;
	}
}
