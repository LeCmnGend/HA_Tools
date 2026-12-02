using System;
using System.Collections;
using System.IO;
using System.Text;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsFunc_File
{
	public class KCS_File_Object
	{
		public ArrayList xArray;

		internal static KCS_File_Object oDfmoTTFOlOllKHrR8I2;

		public KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
			{
				num = 1;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					return;
				case 2:
					return;
				case 0:
					xArray = new ArrayList();
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
					{
						num = 0;
					}
					break;
				case 1:
					xArray = new ArrayList();
					num = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
					{
						num = 0;
					}
					break;
				}
			}
		}

		public KCS_File_Object(string file_name)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
			{
				num = 1;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						continue;
					}
					break;
				case 1:
					xArray = new ArrayList();
					num = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
					{
						num = 0;
					}
					continue;
				case 0:
					break;
				case 2:
					return;
				}
				xArray = Load_File_Ex(file_name);
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
				{
					num = 5;
				}
			}
		}

		public void Add_TableName(string table_name)
		{
			int num = 2;
			string text = default;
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
						goto case 1;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(xArray, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
						{
							num2 = 0;
						}
						break;
					case 0:
						return;
					case 2:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F37E7D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), table_name, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num2 = 1;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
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
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(xArray, xText, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		public bool Save(string file_name)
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
						result = Save_File_Ex(file_name, xArray);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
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

		static KCS_File_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool kCqPgpTFQahr0gneAIHU()
		{
			return oDfmoTTFOlOllKHrR8I2 == null;
		}

		internal static KCS_File_Object s1bAt5TFGRcM9i4T03Pw()
		{
			return oDfmoTTFOlOllKHrR8I2;
		}
	}

	internal static clsFunc_File fhopkJTOexVhdrdgLd6Q;

	public clsFunc_File()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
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

	public static string Get_TableName_from_String(string xText)
	{
		int num = 2;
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
						if (num2 != 12)
						{
							goto end_IL_0014;
						}
						if (flag)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 5;
					case 3:
						result = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE9F59 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
					case 1:
					case 4:
						return result;
					case 5:
						result = "";
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 4;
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
			while (num2 == 993);
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE072CE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE21AC4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
			{
				num = 6;
			}
		}
	}

	public static bool Save_File_Ex(string file_name, ArrayList xArray)
	{
		int num = 2;
		bool flag3 = default;
		bool flag2 = default;
		string text2 = default;
		bool result = default;
		int num17 = default;
		int num19 = default;
		int num13 = default;
		int num15 = default;
		StreamWriter streamWriter = default;
		IEnumerator enumerator = default;
		int num7 = default;
		string text = default;
		bool flag = default;
		int num9 = default;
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
							goto case 2;
						}
						if (flag3)
						{
							num3 = 6;
							continue;
						}
						goto case 9;
					case 5:
						break;
					case 7:
						if (flag2)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 1:
						flag2 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text2, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num3 = 7;
						}
						continue;
					case 9:
						num3 = 3;
						continue;
					case 4:
						result = true;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text2, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num16 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num16 = 0;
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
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
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num18 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
									{
										num18 = 0;
									}
									continue;
								case 1:
									result = false;
									num18 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
									{
										num18 = 8;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
							goto case 8;
						}
						break;
					case 2:
						text2 = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(file_name, soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_name, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num12 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num14 = 1;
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
									break;
								case 1:
									result = false;
									num14 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
									{
										num14 = 0;
									}
									continue;
								case 0:
									break;
								case 2:
									goto end_IL_0313;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num14 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
								{
									num14 = 1;
								}
								continue;
								end_IL_0313:
								break;
							}
							goto case 8;
						}
						goto case 9;
					case 8:
					case 10:
						return result;
					case 3:
						try
						{
							UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
							int num4 = 2;
							while (true)
							{
								IL_03dd:
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										if (num4 == 991)
										{
											break;
										}
										goto end_IL_03e1;
									case 2:
										streamWriter = new StreamWriter(file_name, append: true, encoding);
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
										{
											num5 = 9;
										}
										continue;
									case 0:
										try
										{
											enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xArray, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
											int num6 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
											{
												num6 = 12;
											}
											while (true)
											{
												switch (num6)
												{
												default:
													if (num7 != 12)
													{
														if (num7 == 992)
														{
															goto IL_046e;
														}
														goto case 1;
													}
													LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
													num6 = 8;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
													{
														num6 = 0;
													}
													continue;
												case 4:
													if (!flag)
													{
														num6 = 2;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
														{
															num6 = 3;
														}
														continue;
													}
													goto case 1;
												case 0:
												case 2:
													flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
													num6 = 4;
													continue;
												case 1:
													text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
													num7 = 12;
													goto IL_046e;
												case 3:
													break;
													IL_046e:
													num6 = num7;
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
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
												{
													num8 = 2;
												}
												goto IL_05a1;
											}
											goto IL_05e9;
											IL_05a1:
											while (true)
											{
												switch (num8)
												{
												default:
													if (num9 == 990)
													{
														goto IL_059d;
													}
													goto end_IL_05a1;
												case 2:
													goto end_IL_05a1;
												case 0:
													break;
												case 1:
													goto end_IL_05a1;
												}
												goto IL_05e9;
												IL_059d:
												num8 = num9;
												continue;
												end_IL_05a1:
												break;
											}
											goto end_IL_0564;
											IL_05e9:
											cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
											num8 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
											{
												num8 = 7;
											}
											goto IL_05a1;
											end_IL_0564:;
										}
										goto case 3;
									case 3:
										zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
										{
											num5 = 6;
										}
										continue;
									case 1:
										goto end_IL_03e1;
									}
									goto IL_03dd;
									continue;
									end_IL_03e1:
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
							{
								num10 = 5;
							}
							while (true)
							{
								switch (num10)
								{
								case 2:
									break;
								default:
									if (num11 == 990)
									{
										num10 = num11;
										continue;
									}
									goto case 1;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num10 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
									{
										num10 = 2;
									}
									continue;
								case 0:
									result = false;
									num10 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
									{
										num10 = 1;
									}
									continue;
								}
								break;
							}
							goto case 8;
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
			flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
			num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
			{
				num = 17;
			}
		}
	}

	public static bool Save_File_Ex(string file_name, string xText)
	{
		int num = 1;
		bool result = default;
		ArrayList arrayList = default;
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
						goto case 3;
					case 3:
						return result;
					case 1:
						arrayList = new ArrayList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						break;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, xText, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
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
			result = Save_File_Ex(file_name, arrayList);
			num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
			{
				num = 10;
			}
		}
	}

	public static ArrayList Load_File_Ex(string file_name, bool isWithMsg = false, string file_name_default = "")
	{
		int num = 14;
		bool flag2 = default;
		ArrayList result = default;
		ArrayList arrayList = default;
		bool flag5 = default;
		int num7 = default;
		bool flag4 = default;
		string text = default;
		bool flag3 = default;
		int num9 = default;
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
							goto case 12;
						}
						if (!flag2)
						{
							num3 = 16;
							continue;
						}
						goto case 9;
					case 9:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(file_name_default, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num3 = 13;
							}
							continue;
						}
						num4 = 0;
						goto IL_0494;
					case 13:
						num4 = (gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name_default, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw) ? 1 : 0);
						goto IL_0494;
					case 12:
						result = null;
						num3 = 6;
						continue;
					case 14:
						flag2 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_name, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num = 23;
						break;
					case 10:
					case 11:
					case 16:
						arrayList = new ArrayList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 18;
						}
						continue;
					case 3:
					case 6:
					case 7:
						return result;
					case 8:
						if (flag5)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 2;
					case 0:
						try
						{
							StreamReader streamReader = new StreamReader(file_name, detectEncodingFromByteOrderMarks: true);
							int num5 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num5 = 6;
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
											goto IL_01d1;
										}
										goto case 7;
									}
									goto end_IL_01d5;
								case 4:
									lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
									num6 = 15;
									goto IL_01cd;
								case 0:
								case 2:
									flag4 = text == null;
									num6 = 5;
									goto IL_01cd;
								case 5:
									if (flag4)
									{
										num5 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
										{
											num5 = 7;
										}
										continue;
									}
									goto case 6;
								case 3:
									if (flag3)
									{
										num5 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
										{
											num5 = 0;
										}
										continue;
									}
									break;
								case 7:
									flag3 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
									num5 = 3;
									continue;
								case 6:
									text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
									num5 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
									{
										num5 = 7;
									}
									continue;
								case 1:
									break;
									IL_01cd:
									num7 = num6;
									goto IL_01d1;
									IL_01d1:
									num5 = num7;
									continue;
								}
								AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
								num5 = 2;
								continue;
								end_IL_01d5:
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
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num8 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
									{
										num8 = 4;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
						goto case 4;
					case 5:
						clsFunc.MsgBox_Error(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D09862 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), file_name, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5));
						num = 12;
						break;
					case 1:
						lQWr7uTIcqIkpPv5eCCq.DwUTAOlWLtI(file_name_default, file_name, lQWr7uTIcqIkpPv5eCCq.OvuTIELS753);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 11;
						}
						continue;
					case 2:
						flag = isWithMsg;
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 15;
						}
						continue;
					case 4:
						result = arrayList;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 3;
						}
						continue;
					case 15:
						{
							if (flag)
							{
								num3 = 5;
								continue;
							}
							goto case 12;
						}
						IL_0494:
						flag5 = (byte)num4 != 0;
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
		}
	}

	public static string Load_File_Ex_to_String(string file_name, bool isWithMsg = false)
	{
		int num = 9;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						goto case 7;
					case 6:
						if (!flag)
						{
							break;
						}
						goto case 5;
					case 7:
						result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 2;
						continue;
					case 0:
					case 2:
					case 3:
						return result;
					case 9:
						arrayList = Load_File_Ex(file_name, isWithMsg);
						num3 = 8;
						continue;
					case 8:
						if (arrayList == null)
						{
							num3 = 4;
							continue;
						}
						goto case 1;
					case 1:
						num4 = ((P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0) ? 1 : 0);
						goto IL_0169;
					case 5:
						result = "";
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						{
							num4 = 1;
							goto IL_0169;
						}
						IL_0169:
						flag = (byte)num4 != 0;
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
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
			{
				num = 16;
			}
		}
	}

	static clsFunc_File()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool F5OfrNTOM5vblpncRGky()
	{
		return fhopkJTOexVhdrdgLd6Q == null;
	}

	internal static clsFunc_File omIdbDTOvRqKhaeBhTIx()
	{
		return fhopkJTOexVhdrdgLd6Q;
	}
}
