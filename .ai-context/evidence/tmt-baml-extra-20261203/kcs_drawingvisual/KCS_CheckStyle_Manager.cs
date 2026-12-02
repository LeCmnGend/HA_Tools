using System.Collections;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_drawingvisual;

public class KCS_CheckStyle_Manager
{
	private static KCS_CheckStyle_Manager jyGi3RwM5jsihmTfbOPv;

	public KCS_CheckStyle_Manager(bool Clear_Array = true)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 10;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
		{
			num = 0;
		}
		int num2 = default;
		bool flag = default;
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
					goto case 1;
				}
				return;
			case 1:
			{
				clsSYS_VAR.SYS_CAD_Style_CheckArray = new ArrayList();
				int num3 = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
				{
					num3 = 7;
				}
				num2 = num3;
				goto IL_004f;
			}
			case 2:
				if (flag)
				{
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
					{
						num = 7;
					}
					break;
				}
				return;
			case 0:
				{
					flag = Clear_Array;
					num = 2;
					break;
				}
				IL_004f:
				num = num2;
				break;
			}
		}
	}

	public void Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType object_type, string type_value)
	{
		int num = 4;
		kcs_common.clsSYS_TYPE.KCS_DrawingObjectType kCS_DrawingObjectType = default;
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
							goto case 8;
						}
						return;
					case 4:
						kCS_DrawingObjectType = object_type;
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						return;
					case 1:
					case 6:
						if (kCS_DrawingObjectType != kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Layer)
						{
							num3 = 8;
							continue;
						}
						goto case 18;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D02054 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						continue;
					case 11:
						return;
					case 17:
						if (kCS_DrawingObjectType != kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Block)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num3 = 20;
							}
							continue;
						}
						break;
					case 7:
						return;
					case 9:
						return;
					case 10:
						return;
					case 12:
						return;
					case 3:
						if (kCS_DrawingObjectType > kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num3 = 24;
							}
							continue;
						}
						goto case 17;
					case 0:
					case 5:
						if (kCS_DrawingObjectType != kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension)
						{
							num3 = 7;
							continue;
						}
						goto case 13;
					case 15:
						goto end_IL_0010;
					case 8:
					case 16:
						if (kCS_DrawingObjectType != kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Font)
						{
							num3 = 9;
							continue;
						}
						goto end_IL_0010;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA2EAB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 11;
						continue;
					case 14:
						break;
					}
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE28982 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num3 = 10;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(3, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EB179 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
			num = 25;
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
				AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855A476 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
				{
					num2 = 2;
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
				case 1:
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(4, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -1896839536 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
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
				AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(3, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B9C5E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public void Add_DimStyle(string type_value)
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
				AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_CAD_Style_CheckArray, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B4A65 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), type_value, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
				num2 = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	static KCS_CheckStyle_Manager()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool qYnUhswMHZTLygKDlIlK()
	{
		return jyGi3RwM5jsihmTfbOPv == null;
	}

	internal static KCS_CheckStyle_Manager CbPW9lwMNYOMvVC0Nr2f()
	{
		return jyGi3RwM5jsihmTfbOPv;
	}
}
