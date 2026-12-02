using System;
using System.Globalization;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class KCS_Excel_Object
{
	public enum ENUM_Border_LineType
	{
		xlContinuous = 1,
		xlDash = -4115,
		xlDot = -4118,
		xlDashDot = 4,
		xlDashDotDot = 5,
		xlSlantDashDot = 13
	}

	public enum ENUM_Border_LineWeight
	{
		xlHairline = 1,
		xlThin = 2,
		xlMedium = -4138,
		xlThick = 4
	}

	private object xlApp;

	private object xlWorkbook;

	private object xlWorkSheet;

	private CultureInfo oldCI;

	private clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Array Key_Array;

	internal static KCS_Excel_Object ONUCdkTGBXN0FlcHQIXu;

	public KCS_Excel_Object()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
		{
			num = 4;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 == 989)
				{
					num = num2;
					break;
				}
				return;
			case 1:
				Start_Excel();
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
				{
					num = 0;
				}
				break;
			case 0:
				return;
			}
		}
	}

	public void Start_Excel()
	{
		int num = 4;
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
						return;
					case 3:
						zB1cqQT4Ba4ol5VGsAQT.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.berT43Vy4Oq), new CultureInfo(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E95477 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911)), zB1cqQT4Ba4ol5VGsAQT.ChJT4brYjc3);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						xlApp = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xZvkCeTIQ8kgulWJM6GB.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9B2E95 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), "", xZvkCeTIQ8kgulWJM6GB.YufTIG2b6yf), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						break;
					case 4:
						oldCI = khnmYTT4uqG2JequjKC2.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.berT43Vy4Oq), khnmYTT4uqG2JequjKC2.P6eT4CvNsHp);
						num3 = 3;
						continue;
					case 1:
						GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(xlApp, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D33EC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), new object[1] { false }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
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
			GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(xlApp, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6D1D2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), new object[1] { false }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
			{
				num = 11;
			}
		}
	}

	public void Close_Excel()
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
					goto IL_0025;
				case 2:
					return;
				case 0:
					zB1cqQT4Ba4ol5VGsAQT.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.DwUTAOlWLtI(AfIAEiT4k0mWMues5yqt.berT43Vy4Oq), oldCI, zB1cqQT4Ba4ol5VGsAQT.ChJT4brYjc3);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
					{
						num2 = 2;
					}
					continue;
				case 1:
					break;
				}
				goto IL_0073;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0073;
				IL_0073:
				xlApp = null;
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
				{
					num2 = 6;
				}
			}
		}
	}

	public void Open_File(string file_name, int isSetWorkSheet = 1)
	{
		int num = 1;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				object[] array2;
				bool[] array4;
				object obj2;
				switch (num2)
				{
				default:
					goto IL_0025;
				case 2:
					return;
				case 1:
				{
					object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlApp, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A699AD3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
					string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x29973B23 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
					object[] array = new object[1] { file_name };
					array2 = array;
					bool[] array3 = new bool[1] { true };
					array4 = array3;
					obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
					if (array4[0])
					{
						file_name = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
					}
					xlWorkbook = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
					{
						num2 = 0;
					}
					continue;
				}
				case 0:
					break;
				}
				goto IL_0126;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0126;
				IL_0126:
				object obj3 = xlWorkbook;
				string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x795343D3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
				object[] array5 = new object[1] { isSetWorkSheet };
				array2 = array5;
				bool[] array6 = new bool[1] { true };
				array4 = array6;
				obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3, null, text2, array5, null, null, array6, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
				if (array4[0])
				{
					isSetWorkSheet = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
				}
				xlWorkSheet = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public void Close_File(bool isWithSave = true)
	{
		int num = 5;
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
					case 1:
						goto end_IL_0010;
					case 2:
						xlWorkbook = null;
						num3 = 3;
						continue;
					case 4:
						if (flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto end_IL_0010;
					case 0:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xlWorkbook, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C69C87 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						flag = isWithSave;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						return;
					}
					switch (num2)
					{
					case 993:
						break;
					default:
						return;
					case 12:
						xlWorkSheet = null;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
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
			hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xlWorkbook, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F763EB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
			num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
			{
				num = 12;
			}
		}
	}

	public void Set_Current_WorkSheet(int id)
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
				goto IL_0035;
				IL_0021:
				if (num == 989)
				{
					break;
				}
				goto IL_0035;
				IL_0035:
				object obj = xlWorkbook;
				string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E01D51 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
				object[] array = new object[1] { id };
				object[] array2 = array;
				bool[] array3 = new bool[1] { true };
				bool[] array4 = array3;
				object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
				if (array4[0])
				{
					id = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
				}
				xlWorkSheet = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
				num2 = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public void Get_Key_List(string Column_Head_Text, string KEY_END_OF_FILE = "KEY_END_OF_FILE")
	{
		int num = 1;
		int num5 = default;
		object[,] array = default;
		int num6 = default;
		bool flag2 = default;
		string text = default;
		clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		bool flag = default;
		int num7 = default;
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
						if (num2 != 28)
						{
							if (num2 == 1009)
							{
								goto end_IL_0014;
							}
							goto case 14;
						}
						goto case 11;
					case 2:
						num5 = 1;
						num3 = 16;
						continue;
					case 3:
					case 6:
						if (array[num5, 1] == null)
						{
							num3 = 8;
							continue;
						}
						goto case 9;
					case 14:
					case 16:
						if (num5 <= num6)
						{
							num3 = 3;
							continue;
						}
						return;
					case 11:
						num5 = checked(num5 + 1);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 14;
						}
						continue;
					case 9:
						num4 = (wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(array[num5, 1], "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2) ? 1 : 0);
						goto IL_032b;
					case 10:
						flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, KEY_END_OF_FILE, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num = 4;
						break;
					case 15:
						kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object();
						num3 = 12;
						continue;
					case 5:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE97516 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), num5);
						num3 = 17;
						continue;
					case 17:
						Key_Array.Add(kCS_DATA_Tag_Object);
						num3 = 11;
						continue;
					case 13:
						return;
					case 18:
						return;
					case 4:
						if (flag2)
						{
							num3 = 18;
							continue;
						}
						goto case 15;
					case 20:
						text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(array[num5, 1], N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 10;
						continue;
					case 7:
						if (flag)
						{
							num = 28;
							break;
						}
						goto case 20;
					case 0:
						num7 = 5000;
						num3 = 21;
						continue;
					case 1:
						Key_Array = new clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Array();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 3;
						}
						continue;
					case 21:
						array = Get_Range_Value(PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BAD21 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), Column_Head_Text, PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX), num7, 1);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 27;
						}
						continue;
					case 19:
						num6 = num7;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 16;
						}
						continue;
					case 12:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132C3DD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), text);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 27;
						}
						continue;
					case 8:
						{
							num4 = 1;
							goto IL_032b;
						}
						IL_032b:
						flag = (byte)num4 != 0;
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
		}
	}

	public int Find_Key(string String_Key)
	{
		int num = 2;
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
					goto case 1;
				case 1:
					result = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(text, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
					num2 = 3;
					break;
				case 2:
					text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Key_Array.Find_Value(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AEB501 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), String_Key, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB62A62 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f)), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
					{
						num2 = 1;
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

	public string Get_Cell_Value(string Column_Label, int Row_Num)
	{
		int num = 1;
		string result = default;
		string text2 = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						goto case 6;
					case 3:
					case 5:
						return result;
					case 1:
						text2 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Label, JOH75jT9oeb7K9tAEm6k.DwUTAOlWLtI(x9mTvlT47q63W4GEA0jj.DwUTAOlWLtI(ref Row_Num, x9mTvlT47q63W4GEA0jj.q2ET4yHM5B5), JOH75jT9oeb7K9tAEm6k.tV8T9IFNjgn), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
						result = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EAD75D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num = 3;
						break;
					case 4:
						text2 = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						if (!array4[0])
						{
							num = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
							{
								num = 2;
							}
							break;
						}
						goto case 4;
					case 0:
					{
						object obj = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B269F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						object[] array = new object[1] { text2 };
						array2 = array;
						bool[] array3 = new bool[1] { true };
						array4 = array3;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 3;
						}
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

	public object[,] Get_Range_Value(string startCell, int rows, int cols)
	{
		int num = 8;
		bool[] array = default;
		object obj4 = default;
		object[] array7 = default;
		object obj2 = default;
		object[,] result = default;
		object[,] array6 = default;
		object[] array4 = default;
		object obj = default;
		bool[] array2 = default;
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
						if (num2 == 23)
						{
							goto case 3;
						}
						if (num2 == 1004)
						{
							goto end_IL_0014;
						}
						goto case 7;
					case 9:
					case 14:
						if (!array[1])
						{
							num3 = 3;
							continue;
						}
						break;
					case 4:
					case 5:
					{
						object obj5 = obj4;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E096DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						object[] array8 = new object[2] { rows, cols };
						array7 = array8;
						bool[] array9 = new bool[2] { true, true };
						array = array9;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj5, null, text2, array8, null, null, array9, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 13;
						}
						continue;
					}
					case 6:
						rows = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array7[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 9;
						continue;
					case 13:
						result = array6;
						num3 = 16;
						continue;
					case 0:
					case 11:
						startCell = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array4[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 5;
						continue;
					case 3:
						obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 10;
						continue;
					case 12:
						sAnUmiT3fwHvkTuqCado.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), sAnUmiT3fwHvkTuqCado.nYUT3scwdMI);
						num3 = 13;
						continue;
					case 15:
						break;
					case 10:
						array6 = (object[,])xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBFDC0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 12;
						continue;
					case 2:
					case 16:
						return result;
					case 7:
						if (!array2[0])
						{
							goto case 4;
						}
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
					{
						object obj3 = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA4251 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
						object[] array3 = new object[1] { startCell };
						array4 = array3;
						bool[] array5 = new bool[1] { true };
						array2 = array5;
						obj4 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3, null, text, array3, null, null, array5, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 7;
						continue;
					}
					case 1:
						if (!array[0])
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
							{
								num3 = 20;
							}
							continue;
						}
						goto case 6;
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
			cols = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array7[1], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
			num = 20;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
			{
				num = 23;
			}
		}
	}

	public void Set_Cell_Value(string Column_Label, int Row_Num, object tValue)
	{
		int num = 2;
		bool[] array4 = default;
		string text = default;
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
						if (num2 != 12)
						{
							goto end_IL_0014;
						}
						goto case 5;
					case 3:
						if (!array4[0])
						{
							num3 = 5;
							continue;
						}
						goto case 0;
					case 0:
						text = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num = 4;
						}
						break;
					case 4:
						return;
					case 1:
					{
						object obj2 = xlWorkSheet;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F77ADB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
						object[] array = new object[1] { text };
						array2 = array;
						bool[] array3 = new bool[1] { true };
						array4 = array3;
						obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, text2, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 3;
						continue;
					}
					case 2:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Label, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Num, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 12;
						}
						continue;
					case 5:
						tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5F94A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), new object[1] { tValue }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
						num = 4;
						break;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 993)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	public void Set_Cell_Value(string Range_Name, object tValue)
	{
		int num = 1;
		bool[] array4 = default;
		object[] array2 = default;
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
						switch (num2)
						{
						case 992:
							goto end_IL_0014;
						case 11:
							return;
						}
						goto end_IL_0010;
					case 3:
					case 4:
						goto end_IL_0010;
					case 0:
						if (!array4[0])
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 2;
					case 1:
					{
						object obj = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x6454EA3C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808);
						object[] array = new object[1] { Range_Name };
						array2 = array;
						bool[] array3 = new bool[1] { true };
						array4 = array3;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 0;
						}
						continue;
					}
					case 2:
						{
							Range_Name = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						end_IL_0014:
						break;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DC0A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), new object[1] { tValue }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
			num = 11;
		}
	}

	public void Set_Cell_Value(int Column_Num, int Row_Num, object tValue)
	{
		int num = 5;
		string text = default;
		object obj2 = default;
		bool[] array2 = default;
		object[] array = default;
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
						return;
					case 5:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(N9EOi5TjJMSUxE4QK02s.DwUTAOlWLtI(uW2POwT4iw6N4qN0fSRU.DwUTAOlWLtI(checked(Column_Num + 64), uW2POwT4iw6N4qN0fSRU.BwkT4rN166h), N9EOi5TjJMSUxE4QK02s.rCpTjFc50W7), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Num, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
					case 3:
						tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x299738AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), new object[1] { tValue }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
						num = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num = 5;
						}
						break;
					case 0:
						if (array2[0])
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 2;
					case 4:
					{
						object obj = xlWorkSheet;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B9A91A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						object[] array3 = new object[1] { text };
						array = array3;
						bool[] array4 = new bool[1] { true };
						array2 = array4;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text2, array3, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 0;
						}
						continue;
					}
					case 1:
					case 6:
						text = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num = 3;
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

	public void Set_Range_Value(string startCell, object[,] data)
	{
		int num = 1;
		int num4 = default;
		object obj3 = default;
		int num6 = default;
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
				case 1:
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					break;
				}
				goto IL_005b;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005b;
				IL_005b:
				try
				{
					object obj = xlWorkSheet;
					string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -881268970 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c);
					object[] array = new object[1] { startCell };
					object[] array2 = array;
					bool[] array3 = new bool[1] { true };
					bool[] array4 = array3;
					object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
					int num3 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
					{
						num3 = 1;
					}
					while (true)
					{
						switch (num3)
						{
						case 2:
							return;
						default:
							if (num4 != 14)
							{
								if (num4 != 994)
								{
									break;
								}
								goto IL_00d4;
							}
							goto case 4;
						case 6:
							sAnUmiT3fwHvkTuqCado.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj3, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), sAnUmiT3fwHvkTuqCado.nYUT3scwdMI);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num3 = 4;
							}
							continue;
						case 5:
							GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj3, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448EECE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), new object[1] { data }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
							num3 = 6;
							continue;
						case 4:
							startCell = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
						case 3:
							break;
						case 1:
							{
								if (array4[0])
								{
									num4 = 14;
									goto IL_00d4;
								}
								break;
							}
							IL_00d4:
							num3 = num4;
							continue;
						}
						obj3 = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720D8FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), new object[2]
						{
							Xynfr8T3aacw1fDpvsPj.DwUTAOlWLtI(data, 0, Xynfr8T3aacw1fDpvsPj.Kc9T3eAEFOI),
							Xynfr8T3aacw1fDpvsPj.DwUTAOlWLtI(data, 1, Xynfr8T3aacw1fDpvsPj.Kc9T3eAEFOI)
						}, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 5;
					}
				}
				catch (Exception ex)
				{
					Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
					Exception ex2 = ex;
					int num5 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
					{
						num5 = 4;
					}
					while (true)
					{
						switch (num5)
						{
						case 0:
							return;
						default:
							if (num6 == 990)
							{
								num5 = num6;
								continue;
							}
							break;
						case 1:
							bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(ex2, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), MsgBoxStyle.OkOnly, null, bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
							num5 = 2;
							continue;
						case 2:
							break;
						}
						OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
						num5 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num5 = 0;
						}
					}
				}
			}
		}
	}

	public void Set_Image(string Column_Label, int Row_Num, string imagePath)
	{
		int num = 1;
		int num4 = default;
		double num5 = default;
		double num6 = default;
		double num7 = default;
		double num8 = default;
		object[] array4 = default;
		bool[] array = default;
		object obj3 = default;
		object obj2 = default;
		int num11 = default;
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
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					return;
				case 0:
					break;
				}
				goto IL_005b;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005b;
				IL_005b:
				try
				{
					string text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Label, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Num, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					int num3 = 5;
					while (true)
					{
						int num9;
						switch (num3)
						{
						case 7:
							return;
						case 12:
							return;
						default:
						{
							if (num4 != 32)
							{
								if (num4 == 1012)
								{
									goto IL_008c;
								}
								goto case 23;
							}
							object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA00DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EFC91 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
							object[] array2 = new object[7];
							array2[6] = imagePath;
							array2[0] = false;
							array2[1] = true;
							array2[2] = num5;
							array2[3] = num6;
							array2[4] = num7;
							array2[5] = num8;
							object[] array3 = (array4 = array2);
							string[] array5 = new string[6]
							{
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2317A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BE105 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301329C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE058B0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B61E36 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997C397 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc)
							};
							bool[] array6 = new bool[7];
							Bv1Ic6TwQer95wnoNq4X.DwUTAOlWLtI(array6, __ldtoken(_003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D._0A4D459C12A9893FA7FD88A72DB6E2AB1074C2B9E6EA051D0F6B95FB796D7965), Bv1Ic6TwQer95wnoNq4X.S9XTwG5qqTn);
							array = array6;
							hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, text2, array3, array5, null, array6, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
							num3 = 11;
							break;
						}
						case 11:
							if (!array[6])
							{
								num3 = 21;
								break;
							}
							goto case 18;
						case 5:
						{
							object obj4 = xlWorkSheet;
							string text3 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -772007633 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106);
							object[] array7 = new object[1] { text };
							array4 = array7;
							bool[] array8 = new bool[1] { true };
							array = array8;
							obj3 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj4, null, text3, array7, null, null, array8, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							num3 = 24;
							break;
						}
						case 3:
						case 10:
							obj2 = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj3, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
							num3 = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num3 = 26;
							}
							break;
						case 16:
							num6 = (double)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array4[3], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(double).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
							{
								num3 = 15;
							}
							break;
						case 9:
							num7 = (double)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array4[4], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(double).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
							num3 = 17;
							break;
						case 15:
						case 21:
							if (!array[2])
							{
								num3 = 14;
								break;
							}
							goto case 6;
						case 0:
						case 17:
							if (!array[5])
							{
								num3 = 12;
								break;
							}
							goto case 1;
						case 2:
							num7 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB2BB8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
							num3 = 19;
							break;
						case 19:
							num8 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E978A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
							num9 = 32;
							goto IL_0088;
						case 14:
						case 22:
							if (!array[3])
							{
								num3 = 8;
								break;
							}
							goto case 16;
						case 20:
							text = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array4[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
							num3 = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num3 = 3;
							}
							break;
						case 1:
							num8 = (double)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array4[5], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(double).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
							num3 = 7;
							break;
						case 6:
							num5 = (double)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array4[2], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(double).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
							num3 = 22;
							break;
						case 8:
						case 13:
							if (!array[4])
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
								{
									num3 = 20;
								}
								break;
							}
							goto case 9;
						case 23:
							num5 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E955FF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
							num3 = 4;
							break;
						case 18:
							imagePath = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array4[6], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
							num3 = 15;
							break;
						case 4:
							num6 = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211AFAF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
							num9 = 2;
							goto IL_0088;
						case 24:
							{
								if (!array[0])
								{
									num3 = 10;
									break;
								}
								goto case 20;
							}
							IL_008c:
							num3 = num4;
							break;
							IL_0088:
							num4 = num9;
							goto IL_008c;
						}
					}
				}
				catch (Exception ex)
				{
					Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
					Exception ex2 = ex;
					int num10 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
					{
						num10 = 6;
					}
					while (true)
					{
						switch (num10)
						{
						case 1:
							return;
						default:
							if (num11 != 990)
							{
								return;
							}
							num10 = num11;
							break;
						case 2:
							OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
							num10 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
							{
								num10 = 1;
							}
							break;
						case 0:
							bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(ex2, MsgBoxStyle.OkOnly, null, bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
							num10 = 2;
							break;
						}
					}
				}
			}
		}
	}

	public void Set_Border(string FromColLabel, string ToColLabel, int FromRowID, int ToRowID, ENUM_Border_LineType border_style, ENUM_Border_LineWeight border_weight)
	{
		int num = 4;
		bool[] array2 = default;
		object[] array = default;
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
						if (array2[0])
						{
							num3 = 2;
							continue;
						}
						goto case 0;
					case 3:
					case 7:
						border_weight = (ENUM_Border_LineWeight)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[1], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(ENUM_Border_LineWeight).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 5;
						}
						continue;
					case 5:
						return;
					case 6:
						return;
					case 4:
						break;
					case 0:
					case 1:
						if (!array2[1])
						{
							return;
						}
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
					case 8:
						border_style = (ENUM_Border_LineType)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(ENUM_Border_LineType).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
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
			object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x795343EB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), new object[1] { sjskgdToLoyr8K2SOfWb.DwUTAOlWLtI(new string[5]
			{
				FromColLabel,
				HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(FromRowID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp),
				DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE9A0FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060),
				ToColLabel,
				HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(ToRowID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)
			}, sjskgdToLoyr8K2SOfWb.c6ZToXQW6T8) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
			string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A57164 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c);
			object[] array3 = new object[2] { border_style, border_weight };
			array = array3;
			bool[] array4 = new bool[2] { true, true };
			array2 = array4;
			hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, text, array3, null, null, array4, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
			num = 15;
		}
	}

	public string Return_Column_ID_to_Label(int col_id)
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
						break;
					}
					goto case 2;
				case 2:
					result = N9EOi5TjJMSUxE4QK02s.DwUTAOlWLtI(uW2POwT4iw6N4qN0fSRU.DwUTAOlWLtI(checked(col_id + 64), uW2POwT4iw6N4qN0fSRU.BwkT4rN166h), N9EOi5TjJMSUxE4QK02s.rCpTjFc50W7);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
					{
						num2 = 3;
					}
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public bool Export_ToPDF(string save_file_pdf)
	{
		int num = 2;
		bool result = default;
		int num4 = default;
		int num6 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_002d;
				case 2:
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
					{
						num2 = 1;
					}
					continue;
				case 4:
					result = true;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
					{
						num2 = 6;
					}
					continue;
				case 1:
					try
					{
						object obj = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E32BD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
						object[] array = new object[2] { 0, save_file_pdf };
						object[] array2 = array;
						bool[] array3 = new bool[2] { false, true };
						bool[] array4 = array3;
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, text, array, null, null, array3, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						int num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 0;
						}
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
								goto case 2;
							case 1:
								break;
							case 2:
							case 4:
								save_file_pdf = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[1], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
								num3 = 3;
								continue;
							case 0:
								if (!array4[1])
								{
									break;
								}
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
								{
									num3 = 10;
								}
								continue;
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
						int num5 = 2;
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
							case 2:
								result = false;
								num5 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
								{
									num5 = 0;
								}
								continue;
							case 0:
								break;
							case 1:
								goto end_IL_0014;
							}
							OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
							num5 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num5 = 1;
							}
						}
					}
					goto case 4;
				case 0:
				case 3:
					break;
					end_IL_0014:
					break;
				}
				goto IL_02b4;
				IL_002d:
				if (num == 992)
				{
					break;
				}
				goto IL_02b4;
				IL_02b4:
				return result;
			}
		}
	}

	public void Hide_Range(int Row_Start, int Row_End)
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
				tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA1B45 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), new object[1] { RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0xF9D01C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Start, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5080229A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_End, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RKdOZBToakspGZsiXJmG.cquToeT8itu) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6DF4A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870FA70 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), new object[1] { true }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public void Hide_Cell(int Row_ID)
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
				tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855C88C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), new object[1] { yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F39DFF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F77AB7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA1B3F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), new object[1] { true }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public void Select_Cell(int Col_ID, int Row_ID)
	{
		int num = 7;
		object[] array2 = default;
		bool[] array = default;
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
						if (num2 != 15)
						{
							goto end_IL_0014;
						}
						goto case 5;
					case 7:
					{
						object obj2 = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E01E37 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						object[] array3 = new object[2] { Row_ID, Col_ID };
						array2 = array3;
						bool[] array4 = new bool[2] { true, true };
						array = array4;
						obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, text, array3, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 6;
						continue;
					}
					case 0:
					case 3:
						Row_ID = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num = 15;
						break;
					case 1:
					case 4:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BACFE9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 10;
						}
						continue;
					case 6:
						if (array[0])
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 5;
					case 2:
						Col_ID = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[1], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num = 4;
						break;
					case 8:
						return;
					case 5:
						if (!array[1])
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 2;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 996)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	public void Select_Row(int Row_ID)
	{
		int num = 3;
		bool[] array4 = default;
		object obj2 = default;
		object[] array2 = default;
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
						if (!array4[0])
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 2;
					case 4:
						return;
					case 0:
					case 1:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C65117 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num = 4;
						break;
					case 2:
						Row_ID = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
					{
						object obj = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E60B9A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						object[] array = new object[1] { Row_ID };
						array2 = array;
						bool[] array3 = new bool[1] { true };
						array4 = array3;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num = 11;
						break;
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

	public void PasteTo(string Column_Name, int Row_ID)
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
					goto IL_0025;
				case 1:
					hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B56BA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
					{
						num2 = 4;
					}
					continue;
				case 0:
					return;
				case 2:
					break;
				}
				goto IL_0095;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0095;
				IL_0095:
				hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E85C11 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), new object[1] { yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Name, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_ID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA005D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
				num2 = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public void CopyPaste_Format(int CopyFromRowID, string pasteFromColLabel, string pasteToColLabel, int pasteFromRowID, int pasteToRowID)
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (!array[0])
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 4;
					case 5:
						return;
					case 4:
						CopyFromRowID = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 3;
						continue;
					case 0:
					case 3:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E7BCF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F74DB4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), new object[1] { sjskgdToLoyr8K2SOfWb.DwUTAOlWLtI(new string[5]
						{
							pasteFromColLabel,
							HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(pasteFromRowID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F79938 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122),
							pasteToColLabel,
							HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(pasteToRowID, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)
						}, sjskgdToLoyr8K2SOfWb.c6ZToXQW6T8) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D09846 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), new object[1] { -4122 }, null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 5;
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
			object obj2 = xlWorkSheet;
			string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7AE67 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
			object[] array3 = new object[1] { CopyFromRowID };
			array2 = array3;
			bool[] array4 = new bool[1] { true };
			array = array4;
			obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, text, array3, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
			num = 12;
		}
	}

	public void CopyPaste_Range(string copy_rangename, string copyToCell)
	{
		int num = 5;
		object[] array3 = default;
		bool[] array = default;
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
					{
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						object obj3 = xlWorkSheet;
						string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7AE41 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
						object[] array5 = new object[1] { copyToCell };
						array3 = array5;
						bool[] array6 = new bool[1] { true };
						array = array6;
						obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3, null, text2, array5, null, null, array6, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 9;
						continue;
					}
					case 3:
						copy_rangename = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array3[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
						return;
					case 10:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0981E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						if (!array[0])
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 3;
					case 6:
						copyToCell = (string)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array3[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num = 7;
						break;
					case 5:
					{
						object obj2 = xlWorkSheet;
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50802254 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3);
						object[] array2 = new object[1] { copy_rangename };
						array3 = array2;
						bool[] array4 = new bool[1] { true };
						array = array4;
						obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, text, array2, null, null, array4, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 4;
						}
						continue;
					}
					case 0:
					case 1:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D71E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num = 17;
						}
						break;
					case 2:
					case 7:
						hq6JTnTIDRqvVFRdE0wh.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730133FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), new object[0], null, null, null, true, hq6JTnTIDRqvVFRdE0wh.kiPTIRhKHLD);
						num = 10;
						break;
					case 9:
						if (!array[0])
						{
							num3 = 2;
							continue;
						}
						goto case 6;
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

	public void Set_Char_Font(string Column_Label, int Row_Num, int Char_Start, int Char_Length, string Font_Name)
	{
		int num = 6;
		object obj2 = default;
		bool[] array4 = default;
		object[] array2 = default;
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
							goto case 2;
						}
						goto case 3;
					case 2:
					case 7:
						tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6DCAC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E03A1B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), new object[1] { Font_Name }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
						num3 = 8;
						continue;
					case 5:
						if (!array4[0])
						{
							num3 = 3;
							continue;
						}
						goto case 4;
					case 0:
					case 1:
						Char_Length = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[1], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 12;
						}
						continue;
					case 6:
					{
						object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B820A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), new object[1] { yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Label, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Num, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C6C7D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						object[] array = new object[2] { Char_Start, Char_Length };
						array2 = array;
						bool[] array3 = new bool[2] { true, true };
						array4 = array3;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num = 5;
						break;
					}
					case 4:
						Char_Start = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num = 15;
						}
						break;
					case 8:
						return;
					case 3:
						if (!array4[1])
						{
							goto case 2;
						}
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 4;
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

	public void Set_Char_Subscript(string Column_Label, int Row_Num, int Char_Start, int Char_Length)
	{
		int num = 2;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						goto case 5;
					case 0:
					case 8:
						tbdvNhTItMtsfsXQkhw3.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FBA2F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DC096 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), new object[1] { true }, null, null, false, true, tbdvNhTItMtsfsXQkhw3.vbQTIqxo81N);
						num3 = 4;
						continue;
					case 6:
					case 7:
						Char_Length = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[1], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 10;
						}
						continue;
					case 3:
					case 9:
						Char_Start = (int)qhUFBDTIYcmqV1bivgGp.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), qhUFBDTIYcmqV1bivgGp.RhhTImWgQqX);
						num = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num = 16;
						}
						break;
					case 5:
						if (!array4[1])
						{
							goto case 0;
						}
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 6;
						}
						continue;
					case 1:
						if (!array4[0])
						{
							goto case 5;
						}
						num = 3;
						break;
					case 2:
					{
						object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xlWorkSheet, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D04CAE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), new object[1] { yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Column_Label, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(Row_Num, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5) }, null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFDA17D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						object[] array = new object[2] { Char_Start, Char_Length };
						array2 = array;
						bool[] array3 = new bool[2] { true, true };
						array4 = array3;
						obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 12;
						}
						continue;
					}
					case 4:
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
		}
	}

	static KCS_Excel_Object()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool bpCIJYTGbVfNFJXmSYWI()
	{
		return ONUCdkTGBXN0FlcHQIXu == null;
	}

	internal static KCS_Excel_Object OBPPK2TG20O0lZPSWCmG()
	{
		return ONUCdkTGBXN0FlcHQIXu;
	}
}
