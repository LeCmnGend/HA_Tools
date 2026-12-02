using System.Collections;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace QC02_Plugin;

public class KCS_CheckStyle_Manager
{
	private static KCS_CheckStyle_Manager RULG7wwZ2vJkWPXqFKe1;

	public KCS_CheckStyle_Manager(bool Clear_Array = true)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 10;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
		{
			num = 0;
		}
		int num3 = default;
		bool flag = default;
		while (true)
		{
			int num2;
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
				return;
			case 0:
				flag = Clear_Array;
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
				{
					num = 1;
				}
				break;
			case 2:
				clsSYS_VAR.SYS_CAD_Style_CheckArray = new ArrayList();
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
				{
					num2 = 10;
				}
				goto IL_004b;
			case 1:
				{
					if (!flag)
					{
						return;
					}
					num2 = 2;
					goto IL_004b;
				}
				IL_004f:
				num = num3;
				break;
				IL_004b:
				num3 = num2;
				goto IL_004f;
			}
		}
	}

	public void Add(clsSYS_TYPE.KCS_DrawingObjectType object_type, string type_value)
	{
		int num = 16;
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
						if (num2 != 25)
						{
							if (num2 == 1006)
							{
								goto end_IL_0014;
							}
							goto case 9;
						}
						goto case 11;
					case 3:
						return;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA77BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						continue;
					case 1:
						return;
					case 15:
						if (kCS_DrawingObjectType > clsSYS_TYPE.KCS_DrawingObjectType.Dimension)
						{
							num = 9;
							break;
						}
						goto case 13;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EAB80B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 0;
						}
						continue;
					case 13:
						if (kCS_DrawingObjectType != clsSYS_TYPE.KCS_DrawingObjectType.Block)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 2;
					case 12:
						return;
					case 11:
						if (kCS_DrawingObjectType != clsSYS_TYPE.KCS_DrawingObjectType.Font)
						{
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 7;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(3, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F0B9D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						continue;
					case 14:
						return;
					case 9:
					case 17:
						if (kCS_DrawingObjectType != clsSYS_TYPE.KCS_DrawingObjectType.Layer)
						{
							num = 25;
							break;
						}
						goto case 8;
					case 6:
						return;
					case 0:
						return;
					case 16:
						kCS_DrawingObjectType = object_type;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 15;
						}
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EB179 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						continue;
					case 10:
					case 18:
						if (kCS_DrawingObjectType != clsSYS_TYPE.KCS_DrawingObjectType.Dimension)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 5;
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

	public void Add_Layer(string type_value)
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
				AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540E47F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
				num2 = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
				{
					num2 = 0;
				}
			}
		}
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
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x299757FD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
					{
						num2 = 0;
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
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(3, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87096F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
					{
						num2 = 6;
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
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2111697 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
					{
						num2 = 0;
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

	internal static bool In6YQFwZKIiStVTFdOMS()
	{
		return RULG7wwZ2vJkWPXqFKe1 == null;
	}

	internal static KCS_CheckStyle_Manager CMaywXwZpHFurD4KPhis()
	{
		return RULG7wwZ2vJkWPXqFKe1;
	}
}
