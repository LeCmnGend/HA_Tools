using System.Collections;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_assistant;

public class KCS_CheckStyle_Manager
{
	internal static KCS_CheckStyle_Manager YKOa8nwmJI7QHdwbUrST;

	public KCS_CheckStyle_Manager(bool Clear_Array = true)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
		{
			num = 1;
		}
		int num3 = default;
		bool flag = default;
		while (true)
		{
			int num2;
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
					if (!flag)
					{
						return;
					}
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
					{
						num = 10;
					}
					goto end_IL_0053;
				}
				goto IL_004f;
			case 2:
				return;
			case 0:
				clsSYS_VAR.SYS_CAD_Style_CheckArray = new ArrayList();
				num2 = 2;
				goto IL_004b;
			case 1:
				{
					flag = Clear_Array;
					num2 = 10;
					goto IL_004b;
				}
				IL_004b:
				num3 = num2;
				goto IL_004f;
				IL_004f:
				num = num3;
				break;
				end_IL_0053:
				break;
			}
		}
	}

	public void Add(clsSYS_TYPE.KCS_DrawingObjectType object_type, string type_value)
	{
		int num = 2;
		clsSYS_TYPE.KCS_DrawingObjectType kCS_DrawingObjectType = default;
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
							goto case 2;
						}
						return;
					case 16:
						return;
					case 1:
						if (kCS_DrawingObjectType <= clsSYS_TYPE.KCS_DrawingObjectType.Dimension)
						{
							num3 = 6;
							continue;
						}
						goto case 11;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73018BA8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 9;
						break;
					case 7:
						return;
					case 9:
						return;
					case 6:
						if (kCS_DrawingObjectType != clsSYS_TYPE.KCS_DrawingObjectType.Block)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 5;
					case 2:
						kCS_DrawingObjectType = object_type;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 24;
						}
						continue;
					case 11:
						if (kCS_DrawingObjectType != clsSYS_TYPE.KCS_DrawingObjectType.Layer)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
							{
								num3 = 23;
							}
							continue;
						}
						goto case 0;
					case 13:
						return;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EB179 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
					case 8:
						if (kCS_DrawingObjectType != clsSYS_TYPE.KCS_DrawingObjectType.Font)
						{
							num = 7;
							break;
						}
						goto case 4;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31377110 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 16;
						}
						continue;
					case 14:
						return;
					case 15:
						return;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(3, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5961C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 13;
						}
						continue;
					case 10:
					case 12:
						if (kCS_DrawingObjectType != clsSYS_TYPE.KCS_DrawingObjectType.Dimension)
						{
							num = 24;
							break;
						}
						goto case 17;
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

	public void Add_Layer(string type_value)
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
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755BEEF0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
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

	public void Add_Block(string type_value)
	{
		int num = 1;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47203FB6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
					{
						num2 = 4;
					}
					continue;
				}
				break;
			}
		}
		while (num == 989);
	}

	public void Add_FontStyle(string type_value)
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
				AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(3, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87096F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public void Add_DimStyle(string type_value)
	{
		int num = 1;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F3ED3B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
					{
						num2 = 3;
					}
					continue;
				}
				break;
			}
		}
		while (num == 989);
	}

	static KCS_CheckStyle_Manager()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool e0wmcvwmFwnKFR4f1C9m()
	{
		return YKOa8nwmJI7QHdwbUrST == null;
	}

	internal static KCS_CheckStyle_Manager dRWUdLwmlIXIf8SbhJoH()
	{
		return YKOa8nwmJI7QHdwbUrST;
	}
}
