using System;
using System.Globalization;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsFunc_Excel
{
	private static object xlApp;

	private static object xlWorkbook;

	private static object xlWorkSheet;

	private static CultureInfo oldCI;

	private static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array Key_Array;

	internal static clsFunc_Excel R1INJfTOfqyl1hF6uyRN;

	public clsFunc_Excel()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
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

	public static int Excel_Find_Key(string String_Key, string Column_Head_Text)
	{
		int num = 6;
		bool[] array7 = default;
		bool flag = default;
		int num5 = default;
		int result = default;
		object obj4 = default;
		object obj3 = default;
		object[] array6 = default;
		int num4 = default;
		string text3 = default;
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
							goto case 4;
						}
						goto case 14;
					case 7:
						if (!array7[0])
						{
							num3 = 12;
							continue;
						}
						goto case 1;
					case 10:
						if (!flag)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 4;
					case 11:
						if (num5 > 2000)
						{
							num3 = 14;
							continue;
						}
						goto case 5;
					case 8:
					case 9:
						return result;
					case 3:
					case 12:
						flag = wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj4, xSMJveT9QbrdyCarXq5B.DwUTAOlWLtI(String_Key, xSMJveT9QbrdyCarXq5B.uCtT9GnxVG4), false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 10;
						}
						continue;
					case 6:
						num5 = 1;
						num = 5;
						break;
					case 1:
						tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(obj3, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F77977 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), new object[1] { array6[0] }, null, null, true, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
						num3 = 3;
						continue;
					case 0:
					case 2:
						num5 = checked(num5 + 1);
						num3 = 11;
						continue;
					case 14:
						result = num4;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 9;
						}
						continue;
					case 5:
						text3 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Head_Text, JOH75jT9oeb7K9tAEm6k.DwUTAOlWLtI(x9mTvlT47q63W4GEA0jj.DwUTAOlWLtI(ref num5, x9mTvlT47q63W4GEA0jj.q2ET4yHM5B5), JOH75jT9oeb7K9tAEm6k.tV8T9IFNjgn), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 13;
						}
						continue;
					case 4:
						num4 = num5;
						num = 21;
						break;
					case 13:
					{
						Type type = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(Strings).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -459242188 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
						object[] array = new object[1];
						object obj = xlWorkSheet;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31371DEA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
						object[] array2 = new object[1] { text3 };
						object[] array3 = array2;
						bool[] array4 = new bool[1] { true };
						bool[] array5 = array4;
						object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text2, array2, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						if (array5[0])
						{
							text3 = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array3[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						}
						array[0] = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3 = obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26C4DC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						array6 = array;
						obj4 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type, text, array, null, null, array7 = new bool[1] { true }, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 7;
						continue;
					}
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

	public static int Excel_Find_Key(string String_Key)
	{
		int num = 1;
		int result = default;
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
					goto case 2;
				case 2:
				case 3:
					return result;
				case 1:
					text = Key_Array.Find_Value(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730132B6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), String_Key, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BF361 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15));
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
					{
						num2 = 0;
					}
					break;
				case 0:
					result = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(text, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
					{
						num2 = 6;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static void Excel_Get_Keys(string Column_Head_Text, string KEY_END_OF_FILE = "KEY_END_OF_FILE")
	{
		int num = 2;
		bool flag = default;
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		int num4 = default;
		bool flag2 = default;
		string text = default;
		string text3 = default;
		object obj2 = default;
		object[] array2 = default;
		bool[] array4 = default;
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
						if (num2 != 30)
						{
							if (num2 == 1011)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						if (flag)
						{
							return;
						}
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 3;
						}
						continue;
					case 11:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x472086B2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(num4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp));
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						if (!flag2)
						{
							num3 = 13;
							continue;
						}
						goto case 4;
					case 6:
						return;
					case 19:
					case 22:
						kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
						num = 8;
						break;
					case 0:
					case 13:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, KEY_END_OF_FILE, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num = 30;
						}
						break;
					case 3:
						Key_Array.Add(kCS_DATA_Tag_Object);
						num3 = 4;
						continue;
					case 18:
						if (num4 <= 5000)
						{
							num3 = 21;
							continue;
						}
						return;
					case 10:
						flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 5;
						}
						continue;
					case 14:
					case 21:
						text3 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Head_Text, JOH75jT9oeb7K9tAEm6k.DwUTAOlWLtI(x9mTvlT47q63W4GEA0jj.DwUTAOlWLtI(ref num4, x9mTvlT47q63W4GEA0jj.q2ET4yHM5B5), JOH75jT9oeb7K9tAEm6k.tV8T9IFNjgn), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 12;
						continue;
					case 23:
						return;
					case 1:
						num4 = 1;
						num3 = 14;
						continue;
					case 9:
					case 15:
						text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EDE2F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 22;
						}
						continue;
					case 2:
						Key_Array = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
					case 16:
						text3 = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 9;
						continue;
					case 4:
					case 17:
						num4 = checked(num4 + 1);
						num3 = 18;
						continue;
					case 20:
						if (!array4[0])
						{
							goto case 9;
						}
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
						{
							num3 = 7;
						}
						continue;
					case 12:
					{
						object obj = xlWorkSheet;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F381C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						object[] array = new object[1] { text3 };
						array2 = array;
						bool[] array3 = new bool[1] { true };
						array4 = array3;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text2, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 20;
						continue;
					}
					case 8:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132C3DD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), text);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 11;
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

	public static string Excel_Get_Cell_Value(string Column_Label, int Row_Num)
	{
		int num = 2;
		string text2 = default;
		object[] array3 = default;
		bool[] array = default;
		object obj2 = default;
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
					{
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						object obj = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5FAE6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c);
						object[] array2 = new object[1] { text2 };
						array3 = array2;
						bool[] array4 = new bool[1] { true };
						array = array4;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array2, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 4;
						continue;
					}
					case 5:
						text2 = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array3[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 8;
						}
						continue;
					case 0:
					case 6:
						result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9839D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						if (!array[0])
						{
							num3 = 6;
							continue;
						}
						goto case 5;
					case 2:
						break;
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
			text2 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Label, JOH75jT9oeb7K9tAEm6k.DwUTAOlWLtI(x9mTvlT47q63W4GEA0jj.DwUTAOlWLtI(ref Row_Num, x9mTvlT47q63W4GEA0jj.q2ET4yHM5B5), JOH75jT9oeb7K9tAEm6k.tV8T9IFNjgn), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
			num = 13;
		}
	}

	public static void Excel_Set_Range_Value(string Column_Label, int Row_Num, object tValue)
	{
		int num = 5;
		string text = default;
		object[] array3 = default;
		bool[] array = default;
		object obj2 = default;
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
							goto case 3;
						}
						goto case 0;
					case 4:
					{
						object obj = xlWorkSheet;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26C770 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321);
						object[] array2 = new object[1] { text };
						array3 = array2;
						bool[] array4 = new bool[1] { true };
						array = array4;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text2, array2, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 3;
						continue;
					}
					case 5:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Label, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Num, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						if (array[0])
						{
							break;
						}
						goto end_IL_0010;
					case 0:
						tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x28311F7E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), new object[1] { tValue }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
						num3 = 2;
						continue;
					case 1:
						break;
					case 2:
						return;
					}
					text = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array3[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
					num3 = 9;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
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
			num = 12;
		}
	}

	public static void Excel_Set_Range_Value(int Column_Num, int Row_Num, object tValue)
	{
		int num = 2;
		string text = default;
		object[] array2 = default;
		bool[] array4 = default;
		object obj2 = default;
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
						goto case 5;
					case 1:
					{
						object obj = xlWorkSheet;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x141CFF89 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						object[] array = new object[1] { text };
						array2 = array;
						bool[] array3 = new bool[1] { true };
						array4 = array3;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text2, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 4;
						continue;
					}
					case 5:
						tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EACE5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), new object[1] { tValue }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
						num3 = 3;
						continue;
					case 0:
						break;
					case 3:
						return;
					case 4:
						if (!array4[0])
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
							{
								num3 = 5;
							}
							continue;
						}
						break;
					case 2:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(N9EOi5TjJMSUxE4QK02s.DwUTAOlWLtI(uW2POwT4iw6N4qN0fSRU.DwUTAOlWLtI(checked(Column_Num + 64), uW2POwT4iw6N4qN0fSRU.BwkT4rN166h), N9EOi5TjJMSUxE4QK02s.rCpTjFc50W7), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Num, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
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
			while (num2 == 993);
			text = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
			num = 12;
		}
	}

	public static void Excel_Set_Range_Image(string Column_Label, int Row_Num, string imagePath)
	{
		int num = 1;
		int num5 = default;
		double num8 = default;
		object obj = default;
		object obj4 = default;
		double num9 = default;
		object[] array = default;
		bool[] array2 = default;
		double num4 = default;
		double num7 = default;
		int num11 = default;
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
					try
					{
						string text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Label, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Num, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						int num3 = 18;
						while (true)
						{
							int num6;
							switch (num3)
							{
							default:
								if (num5 != 35)
								{
									if (num5 == 1015)
									{
										goto IL_006a;
									}
									goto case 18;
								}
								num8 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B57C4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
								{
									num3 = 23;
								}
								break;
							case 11:
							case 23:
								obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj4, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								num6 = 35;
								goto IL_0066;
							case 3:
							case 27:
								num9 = (double)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[4], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(double).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
								num3 = 26;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
								{
									num3 = 15;
								}
								break;
							case 22:
								if (!array2[6])
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
									{
										num3 = 10;
									}
									break;
								}
								goto case 5;
							case 15:
							case 16:
								if (array2[5])
								{
									num3 = 20;
									break;
								}
								return;
							case 8:
								num9 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7AF0F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
								num3 = 26;
								break;
							case 18:
							{
								object obj3 = xlWorkSheet;
								string text3 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46B49D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8);
								object[] array7 = new object[1] { text };
								array = array7;
								bool[] array8 = new bool[1] { true };
								array2 = array8;
								obj4 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3, null, text3, array7, null, null, array8, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
								num3 = 30;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
								{
									num3 = 6;
								}
								break;
							}
							case 26:
								num4 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B63372 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
								num3 = 17;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
								{
									num3 = 1;
								}
								break;
							case 7:
								return;
							case 12:
							case 14:
								if (!array2[3])
								{
									num3 = 16;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
									{
										num3 = 19;
									}
									break;
								}
								goto case 2;
							case 10:
							case 25:
								if (!array2[2])
								{
									num3 = 12;
									break;
								}
								goto case 0;
							case 17:
							{
								object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A048EA2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
								string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x795397D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
								object[] array3 = new object[7];
								array3[6] = imagePath;
								array3[0] = false;
								array3[1] = true;
								array3[2] = num8;
								array3[3] = num7;
								array3[4] = num9;
								array3[5] = num4;
								object[] array4 = (array = array3);
								string[] array5 = new string[6]
								{
									DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A048E8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb),
									DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A694F67 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31),
									DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E889DF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477),
									DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137C828 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b),
									DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A694ED9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31),
									DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870029A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8)
								};
								bool[] array6 = new bool[7];
								Bv1Ic6TwQer95wnoNq4X.DwUTAOlWLtI(array6, __ldtoken(_003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D._0A4D459C12A9893FA7FD88A72DB6E2AB1074C2B9E6EA051D0F6B95FB796D7965), Bv1Ic6TwQer95wnoNq4X.S9XTwG5qqTn);
								array2 = array6;
								hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj2, null, text2, array4, array5, null, array6, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
								num3 = 22;
								break;
							}
							case 2:
								num7 = (double)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[3], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(double).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
								num3 = 9;
								break;
							case 6:
								if (!array2[0])
								{
									goto case 11;
								}
								num3 = 21;
								break;
							case 5:
								imagePath = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[6], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
								num6 = 25;
								goto IL_0066;
							case 13:
								num7 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E955F3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
								num3 = 20;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
								{
									num3 = 8;
								}
								break;
							case 21:
							case 24:
								text = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
								{
									num3 = 28;
								}
								break;
							case 0:
								num8 = (double)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[2], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(double).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
								num6 = 14;
								goto IL_0066;
							case 9:
							case 19:
								if (array2[4])
								{
									num3 = 27;
									break;
								}
								goto case 15;
							case 1:
							case 20:
								num4 = (double)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[5], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(double).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
								num3 = 4;
								break;
							case 4:
								return;
								IL_0066:
								num5 = num6;
								goto IL_006a;
								IL_006a:
								num3 = num5;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num10 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num10 = 1;
						}
						while (true)
						{
							switch (num10)
							{
							default:
								if (num11 == 990)
								{
									num10 = num11;
									break;
								}
								goto case 0;
							case 0:
								bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(ex2, MsgBoxStyle.OkOnly, null, bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
								num10 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
								{
									num10 = 2;
								}
								break;
							case 2:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num10 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
								{
									num10 = 1;
								}
								break;
							case 1:
								return;
							}
						}
					}
				case 2:
					return;
				case 1:
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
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

	public static string Excel_Column_ID_to_Label(int col_id)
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
					goto IL_0025;
				case 2:
					result = N9EOi5TjJMSUxE4QK02s.DwUTAOlWLtI(uW2POwT4iw6N4qN0fSRU.DwUTAOlWLtI(checked(col_id + 64), uW2POwT4iw6N4qN0fSRU.BwkT4rN166h), N9EOi5TjJMSUxE4QK02s.rCpTjFc50W7);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0096;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0096;
				IL_0096:
				return result;
			}
		}
	}

	public static void Excel_Open_App()
	{
		int num = 2;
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
						if (num2 == 9)
						{
							return;
						}
						goto end_IL_0014;
					case 1:
						zB1cqQT4Ba4ol5VGsAQT.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.berT43Vy4Oq), new CultureInfo(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132C27F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c)), zB1cqQT4Ba4ol5VGsAQT.ChJT4brYjc3);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						oldCI = khnmYTT4uqG2JequjKC2.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.berT43Vy4Oq), khnmYTT4uqG2JequjKC2.P6eT4CvNsHp);
						num3 = 1;
						continue;
					case 0:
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
			while (num2 == 990);
			xlApp = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xZvkCeTIQ8kgulWJM6GB.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B0A16 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), "", xZvkCeTIQ8kgulWJM6GB.YufTIG2b6yf), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
			{
				num = 9;
			}
		}
	}

	public static void Excel_Close_App()
	{
		int num = 2;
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
				case 0:
					return;
				case 1:
					zB1cqQT4Ba4ol5VGsAQT.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.berT43Vy4Oq), oldCI, zB1cqQT4Ba4ol5VGsAQT.ChJT4brYjc3);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
					{
						num2 = 0;
					}
					break;
				case 2:
					xlApp = null;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
					{
						num2 = 6;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static void Excel_Open_File(string file_name, int isSetWorkSheet = 1)
	{
		int num = 2;
		object obj2 = default;
		object[] array = default;
		bool[] array4 = default;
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
						goto case 4;
					case 6:
					case 8:
						xlWorkbook = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 10;
						continue;
					case 10:
					{
						object obj3 = xlWorkbook;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A27D5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513);
						object[] array5 = new object[1] { isSetWorkSheet };
						array = array5;
						bool[] array6 = new bool[1] { true };
						array4 = array6;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3, null, text2, array5, null, null, array6, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 17;
						}
						continue;
					}
					case 1:
						if (array4[0])
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 6;
					case 2:
					{
						object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlApp, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA438F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5FAC2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c);
						object[] array2 = new object[1] { file_name };
						array = array2;
						bool[] array3 = new bool[1] { true };
						array4 = array3;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array2, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 5;
						}
						continue;
					}
					case 0:
						break;
					case 4:
						xlWorkSheet = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 9;
						continue;
					case 9:
						return;
					case 3:
						if (!array4[0])
						{
							num3 = 4;
							continue;
						}
						break;
					case 5:
					case 7:
						file_name = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 5;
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
			isSetWorkSheet = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
			{
				num = 17;
			}
		}
	}

	public static void Excel_Close_File(bool isWithSave = true)
	{
		int num = 2;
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
							goto case 0;
						}
						if (flag)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 1;
					case 0:
						xlWorkbook = null;
						num3 = 5;
						continue;
					case 4:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xlWorkbook, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D3100 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
						{
							num3 = 10;
						}
						continue;
					case 3:
						xlWorkSheet = null;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 8;
						}
						continue;
					case 5:
						return;
					case 2:
						break;
					case 1:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xlWorkbook, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EACDC1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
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
			flag = isWithSave;
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
			{
				num = 12;
			}
		}
	}

	public static void Excel_Set_Current_WorkSheet(int id)
	{
		int num = 1;
		object[] array2 = default;
		bool[] array = default;
		object obj2 = default;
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
							goto case 1;
						}
						goto case 4;
					case 2:
						id = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						if (!array[0])
						{
							break;
						}
						goto case 2;
					case 1:
					{
						object obj = xlWorkbook;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A699B35 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31);
						object[] array3 = new object[1] { id };
						array2 = array3;
						bool[] array4 = new bool[1] { true };
						array = array4;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array3, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num3 = 0;
						}
						continue;
					}
					case 4:
						xlWorkSheet = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 3;
						continue;
					case 3:
						return;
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
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
			{
				num = 11;
			}
		}
	}

	public static bool Excel_ExportToPDF(string save_file_pdf)
	{
		int num = 4;
		int num4 = default;
		int num6 = default;
		bool result = default;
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
				case 3:
					try
					{
						object obj = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B0BFA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
						object[] array = new object[2] { 0, save_file_pdf };
						object[] array2 = array;
						bool[] array3 = new bool[2] { false, true };
						bool[] array4 = array3;
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, text, array, null, null, array3, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						int num3 = 4;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 == 992)
								{
									num3 = num4;
									continue;
								}
								goto case 0;
							case 0:
							case 2:
								save_file_pdf = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[1], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
								num3 = 3;
								continue;
							case 4:
								if (array4[1])
								{
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
									{
										num3 = 6;
									}
									continue;
								}
								break;
							case 1:
								break;
							case 3:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num5 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
						{
							num5 = 1;
						}
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 990)
								{
									num5 = num6;
									continue;
								}
								break;
							case 1:
								result = false;
								num5 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
								{
									num5 = 6;
								}
								continue;
							case 0:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num5 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
								{
									num5 = 8;
								}
								continue;
							case 2:
								break;
							}
							break;
						}
						goto case 0;
					}
					goto case 1;
				case 1:
					result = true;
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
					{
						num2 = 0;
					}
					break;
				case 0:
				case 2:
					return result;
				case 4:
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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

	public static void Excel_Hide_Range(int Row_Start, int Row_End)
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
				tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888FF82 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), new object[1] { RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA5E6F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Start, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0xF98C278 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_End, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RKdOZBToakspGZsiXJmG.cquToeT8itu) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C6FB3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0D561 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), new object[1] { true }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
				num2 = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public static void Excel_Hide_Cell(int Row_ID)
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
					tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A699B0D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), new object[1] { yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -1766371378 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6FFF0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F77AA1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), new object[1] { true }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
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

	public static void Excel_Select_Cell(int Col_ID, int Row_ID)
	{
		int num = 5;
		bool[] array2 = default;
		object obj = default;
		object[] array = default;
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
						if (num2 != 15)
						{
							goto end_IL_0014;
						}
						if (array2[0])
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 2;
					case 8:
						return;
					case 4:
					case 6:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD7673 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 3;
						}
						continue;
					case 5:
						break;
					case 0:
						Col_ID = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[1], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 4;
						continue;
					case 2:
					case 7:
						if (!array2[1])
						{
							num3 = 6;
							continue;
						}
						goto case 0;
					case 1:
					case 3:
						Row_ID = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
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
			while (num2 == 996);
			object obj2 = xlWorkSheet;
			string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15408BDB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
			object[] array3 = new object[2] { Row_ID, Col_ID };
			array = array3;
			bool[] array4 = new bool[2] { true, true };
			array2 = array4;
			obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, text, array3, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
			num = 15;
		}
	}

	public static void Excel_Select_Row(int Row_ID)
	{
		int num = 2;
		bool[] array = default;
		object[] array2 = default;
		object obj = default;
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
							goto case 0;
						}
						if (!array[0])
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 4;
					case 2:
						break;
					case 4:
						Row_ID = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
					case 1:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B596F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 3;
						continue;
					case 3:
						return;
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
			object obj2 = xlWorkSheet;
			string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1926E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d);
			object[] array3 = new object[1] { Row_ID };
			array2 = array3;
			bool[] array4 = new bool[1] { true };
			array = array4;
			obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, text, array3, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
			num = 11;
		}
	}

	public static void Excel_PasteTo(string Column_Name, int Row_ID)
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 1;
				case 1:
					hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301E752 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), new object[1] { yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Name, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD7673 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
					{
						num2 = 0;
					}
					break;
				case 0:
					hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB2ADC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
					{
						num2 = 2;
					}
					break;
				case 2:
					return;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static void Excel_PasteFormat(int CopyFromRowID, string pasteFromColLabel, string pasteToColLabel, int pasteFromRowID, int pasteToRowID)
	{
		int num = 2;
		object[] array3 = default;
		bool[] array = default;
		object obj2 = default;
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
							goto case 2;
						}
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0C9F3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), new object[1] { sjskgdToLoyr8K2SOfWb.DwUTAOlWLtI(new string[5]
						{
							pasteFromColLabel,
							HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(pasteFromRowID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DC31E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea),
							pasteToColLabel,
							HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(pasteToRowID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)
						}, sjskgdToLoyr8K2SOfWb.c6ZToXQW6T8) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E954D9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), new object[1] { -4122 }, null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
					{
						object obj = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA96ED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
						object[] array2 = new object[1] { CopyFromRowID };
						array3 = array2;
						bool[] array4 = new bool[1] { true };
						array = array4;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array2, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 1;
						}
						continue;
					}
					case 1:
						if (!array[0])
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 4:
						return;
					case 0:
					case 3:
						goto end_IL_0010;
					case 5:
						break;
					}
					CopyFromRowID = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array3[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
					num3 = 3;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953976D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
			num = 12;
		}
	}

	public static void Excel_CopyRange(string copy_rangename, string copyToCell)
	{
		int num = 4;
		bool[] array = default;
		object[] array2 = default;
		object obj = default;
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
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1241894411 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
						if (!array[0])
						{
							num3 = 5;
							continue;
						}
						goto case 0;
					case 6:
						copy_rangename = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
						{
							num3 = 9;
						}
						continue;
					case 5:
					case 10:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137C946 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num = 17;
						break;
					case 0:
						copyToCell = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 10;
						}
						continue;
					case 7:
						return;
					case 8:
					{
						object obj2 = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E7BD3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638);
						object[] array3 = new object[1] { copyToCell };
						array2 = array3;
						bool[] array4 = new bool[1] { true };
						array = array4;
						obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, text, array3, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 2;
						continue;
					}
					case 4:
					{
						object obj3 = xlWorkSheet;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D1792 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						object[] array5 = new object[1] { copy_rangename };
						array2 = array5;
						bool[] array6 = new bool[1] { true };
						array = array6;
						obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3, null, text2, array5, null, null, array6, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 2;
						}
						continue;
					}
					case 3:
						if (!array[0])
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 6;
					case 1:
					case 9:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211AEEB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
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

	static clsFunc_Excel()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool ctiH3nTOsWoYejso8KaJ()
	{
		return R1INJfTOfqyl1hF6uyRN == null;
	}

	internal static clsFunc_Excel zl76gqTOa81ylHdMP7r7()
	{
		return R1INJfTOfqyl1hF6uyRN;
	}
}
