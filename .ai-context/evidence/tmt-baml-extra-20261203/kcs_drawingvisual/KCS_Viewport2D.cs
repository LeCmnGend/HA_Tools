using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using A5NQMUt5K5EtglnacD8;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using tM8L7pfGGtyQGV6LlaW;
using yro7GUtvli7Ixvvc2jB;

namespace kcs_drawingvisual;

public class KCS_Viewport2D
{
	private double old_CenterX;

	private double old_CenterY;

	private static KCS_Viewport2D OhXyqXweRye9rm4c6Rxi;

	public double CenterX
	{
		get;
		[CompilerGenerated]
		set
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
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num2 = 2;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	public double CenterY
	{
		get;
		[CompilerGenerated]
		set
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
					field = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public double Scale
	{
		get;
		[CompilerGenerated]
		set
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
					field = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public double ZoomFactor
	{
		get;
		[CompilerGenerated]
		set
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
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num2 = 2;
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
	}

	public double ScreenWidth
	{
		get;
		[CompilerGenerated]
		set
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
					field = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public double ScreenHeight
	{
		get;
		[CompilerGenerated]
		set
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
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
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
	}

	public decimal DrawingScale
	{
		get;
		[CompilerGenerated]
		set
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
					field = value;
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public bool isWith_Thickness
	{
		get;
		[CompilerGenerated]
		set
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
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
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
	}

	public KCS_Viewport2D()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 5;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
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
					goto IL_004e;
				}
				goto case 1;
			case 2:
				ZoomFactor = 0.8;
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
				{
					num = 0;
				}
				break;
			case 0:
				return;
			case 1:
				{
					Scale = 1.0;
					num2 = 2;
					goto IL_004e;
				}
				IL_004e:
				num = num2;
				break;
			}
		}
	}

	public Transform GetTransform()
	{
		int num = 4;
		TransformGroup transformGroup = default;
		Transform result = default;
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
						if (num2 == 11)
						{
							w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), new ScaleTransform(Scale, 0.0 - Scale), w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto end_IL_0014;
					case 3:
						result = transformGroup;
						num3 = 2;
						continue;
					case 0:
					case 2:
						return result;
					case 1:
						w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), new TranslateTransform(ScreenWidth / 2.0 - CenterX * Scale, ScreenHeight / 2.0 + CenterY * Scale), w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
						num3 = 3;
						continue;
					case 4:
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
			while (num2 == 992);
			transformGroup = new TransformGroup();
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
			{
				num = 11;
			}
		}
	}

	public kcs_common.clsSYS_TYPE.cSTR_Point ScreenToWorld(Point p)
	{
		int num = 3;
		Matrix matrix = default;
		kcs_common.clsSYS_TYPE.cSTR_Point result = default;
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
						if (num2 != 10 && num2 == 991)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 3:
						matrix = ATn6fvTY7Tg3XnJkTOmw.DwUTAOlWLtI(GetTransform(), ATn6fvTY7Tg3XnJkTOmw.O7VTYyTOwqO);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						break;
					case 2:
						EJ10InTYiSMBwCZTr56h.DwUTAOlWLtI(ref matrix, EJ10InTYiSMBwCZTr56h.va8TYrRsWt7);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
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
			result = aYLfVRfQyn6PteZlIWh.cPafJy0sp9(RxLcYsTYkBLkWWfXfjHh.DwUTAOlWLtI(ref matrix, p, RxLcYsTYkBLkWWfXfjHh.uSuTY3b4UfX));
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
			{
				num = 7;
			}
		}
	}

	public Point WorldToScreen(Point p)
	{
		int num = 1;
		Point result = default;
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
				case 2:
					return result;
				case 1:
					break;
				}
				goto IL_005f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005f;
				IL_005f:
				result = yxpqm1TYuR9XnW3JflaS.DwUTAOlWLtI(GetTransform(), p, yxpqm1TYuR9XnW3JflaS.fF9TYCsfW26);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
				{
					num2 = 2;
				}
			}
		}
	}

	public void ZoomIn(Point mouseScreen)
	{
		int num = 2;
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = default;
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
							goto case 4;
						}
						cSTR_Point2 = ScreenToWorld(mouseScreen);
						num3 = 3;
						continue;
					case 2:
						cSTR_Point = ScreenToWorld(mouseScreen);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
						break;
					case 0:
						return;
					case 3:
						CenterX += OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point.X, cSTR_Point2.X, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						CenterY += OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point.Y, cSTR_Point2.Y, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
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
			Scale /= ZoomFactor;
			num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
			{
				num = 11;
			}
		}
	}

	public void ZoomOut(Point mouseScreen)
	{
		int num = 2;
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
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
					case 4:
						return;
					case 2:
						cSTR_Point = ScreenToWorld(mouseScreen);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						CenterX += OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point.X, cSTR_Point2.X, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						goto end_IL_0010;
					case 0:
						CenterY += OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point.Y, cSTR_Point2.Y, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 4;
						continue;
					}
					switch (num2)
					{
					case 992:
						break;
					default:
						return;
					case 11:
						cSTR_Point2 = ScreenToWorld(mouseScreen);
						num3 = 3;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			Scale *= ZoomFactor;
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
			{
				num = 3;
			}
		}
	}

	public void ZoomExtents(clsSYS_TYPE.KCS_DrawingObjectData SYS_DrawingObjectData)
	{
		int num = 1;
		Rect rect = default;
		double num4 = default;
		double num5 = default;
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
							goto case 5;
						}
						CenterX = h5c9x0TYB7Nqf67NVCb5.DwUTAOlWLtI(ref rect, h5c9x0TYB7Nqf67NVCb5.PDCTYbI29aD) + DAoLVpT2llRtl3fYRgbu.DwUTAOlWLtI(ref rect, DAoLVpT2llRtl3fYRgbu.lOQT2WbgW5J) / 2.0;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						num4 = ScreenWidth / DAoLVpT2llRtl3fYRgbu.DwUTAOlWLtI(ref rect, DAoLVpT2llRtl3fYRgbu.lOQT2WbgW5J);
						num3 = 5;
						continue;
					case 2:
						Scale = fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(num4, num5, fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh) * 0.9;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						return;
					case 1:
						rect = XhJNSGtj1TtWp9LaZ7d.i0jtNON7nD(SYS_DrawingObjectData.ToList());
						num = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num = 8;
						}
						break;
					case 3:
						CenterY = Soot5bTY2YMs2uuiFEgj.DwUTAOlWLtI(ref rect, Soot5bTY2YMs2uuiFEgj.CW6TYKj09hf) + pM7kk9Tct0qPb317igNt.DwUTAOlWLtI(ref rect, pM7kk9Tct0qPb317igNt.dCeTcqv3GeY) / 2.0;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						num5 = ScreenHeight / pM7kk9Tct0qPb317igNt.DwUTAOlWLtI(ref rect, pM7kk9Tct0qPb317igNt.dCeTcqv3GeY);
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

	public void ZoomToWorldRect(Rect worldRect, double marginPx = 10.0)
	{
		int num = 3;
		double num7 = default;
		double num8 = default;
		Rect rect = default;
		bool flag = default;
		double scale = default;
		double num4 = default;
		bool flag2 = default;
		double num5 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num9;
					int num6;
					switch (num3)
					{
					default:
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						goto case 12;
					case 4:
						num7 = num8 / DAoLVpT2llRtl3fYRgbu.DwUTAOlWLtI(ref rect, DAoLVpT2llRtl3fYRgbu.lOQT2WbgW5J);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num3 = 16;
						}
						continue;
					case 15:
						if (!flag)
						{
							num = 24;
							break;
						}
						return;
					case 2:
						num9 = ((ScreenHeight <= 0.0) ? 1 : 0);
						goto IL_032b;
					case 17:
						return;
					case 14:
						scale = fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(num7, num4, fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh);
						num = 7;
						break;
					case 7:
						Scale = scale;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 0;
						}
						continue;
					case 12:
						num8 = uGlJNmT5kb6VsjToDD9A.DwUTAOlWLtI(1.0, ScreenWidth - 2.0 * marginPx, uGlJNmT5kb6VsjToDD9A.RCaT53yCDGu);
						num3 = 5;
						continue;
					case 6:
						return;
					case 9:
						return;
					case 13:
						rect = gaxtAOEdqm(worldRect);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 11;
						}
						continue;
					case 1:
						if (flag2)
						{
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto case 13;
					case 10:
						num6 = ((pM7kk9Tct0qPb317igNt.DwUTAOlWLtI(ref rect, pM7kk9Tct0qPb317igNt.dCeTcqv3GeY) <= 0.0) ? 1 : 0);
						goto IL_034d;
					case 3:
						if (!(ScreenWidth <= 0.0))
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 22;
							}
							continue;
						}
						num9 = 1;
						goto IL_032b;
					case 8:
						CenterY = h78cXHTYn98f0XEcQBdv.DwUTAOlWLtI(ref rect, h78cXHTYn98f0XEcQBdv.C4lTY0Y9jsM) + pM7kk9Tct0qPb317igNt.DwUTAOlWLtI(ref rect, pM7kk9Tct0qPb317igNt.dCeTcqv3GeY) / 2.0;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 6;
						}
						continue;
					case 5:
						num5 = uGlJNmT5kb6VsjToDD9A.DwUTAOlWLtI(1.0, ScreenHeight - 2.0 * marginPx, uGlJNmT5kb6VsjToDD9A.RCaT53yCDGu);
						num3 = 4;
						continue;
					case 11:
						if (!(DAoLVpT2llRtl3fYRgbu.DwUTAOlWLtI(ref rect, DAoLVpT2llRtl3fYRgbu.lOQT2WbgW5J) <= 0.0))
						{
							num3 = 10;
							continue;
						}
						num6 = 1;
						goto IL_034d;
					case 0:
						CenterX = DoJMqGTYpX8Ner4D02Zi.DwUTAOlWLtI(ref rect, DoJMqGTYpX8Ner4D02Zi.lyPTYVVZU3o) + DAoLVpT2llRtl3fYRgbu.DwUTAOlWLtI(ref rect, DAoLVpT2llRtl3fYRgbu.lOQT2WbgW5J) / 2.0;
						num = 8;
						break;
					case 16:
						{
							num4 = num5 / pM7kk9Tct0qPb317igNt.DwUTAOlWLtI(ref rect, pM7kk9Tct0qPb317igNt.dCeTcqv3GeY);
							num3 = 14;
							continue;
						}
						IL_034d:
						flag = (byte)num6 != 0;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 15;
						}
						continue;
						IL_032b:
						flag2 = (byte)num9 != 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 1;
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

	private Rect gaxtAOEdqm(Rect P_0)
	{
		int num = 1;
		double y = default;
		Rect result = default;
		double x = default;
		double x2 = default;
		double y2 = default;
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
						if (num2 == 12)
						{
							y = fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(h78cXHTYn98f0XEcQBdv.DwUTAOlWLtI(ref P_0, h78cXHTYn98f0XEcQBdv.C4lTY0Y9jsM), aNisyTTYDx75fJLd92fO.DwUTAOlWLtI(ref P_0, aNisyTTYDx75fJLd92fO.eRiTYR4wOn4), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh);
							num3 = 3;
							continue;
						}
						goto end_IL_0014;
					case 5:
						result = new Rect(new Point(x, y), new Point(x2, y2));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						y2 = uGlJNmT5kb6VsjToDD9A.DwUTAOlWLtI(h78cXHTYn98f0XEcQBdv.DwUTAOlWLtI(ref P_0, h78cXHTYn98f0XEcQBdv.C4lTY0Y9jsM), aNisyTTYDx75fJLd92fO.DwUTAOlWLtI(ref P_0, aNisyTTYDx75fJLd92fO.eRiTYR4wOn4), uGlJNmT5kb6VsjToDD9A.RCaT53yCDGu);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 11;
						}
						continue;
					case 0:
						break;
					case 2:
					case 4:
						return result;
					case 1:
						x = fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(DoJMqGTYpX8Ner4D02Zi.DwUTAOlWLtI(ref P_0, DoJMqGTYpX8Ner4D02Zi.lyPTYVVZU3o), U3TmSrTYc52idfNR49Re.DwUTAOlWLtI(ref P_0, U3TmSrTYc52idfNR49Re.f2PTYEwKi2k), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 1;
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
			x2 = uGlJNmT5kb6VsjToDD9A.DwUTAOlWLtI(DoJMqGTYpX8Ner4D02Zi.DwUTAOlWLtI(ref P_0, DoJMqGTYpX8Ner4D02Zi.lyPTYVVZU3o), U3TmSrTYc52idfNR49Re.DwUTAOlWLtI(ref P_0, U3TmSrTYc52idfNR49Re.f2PTYEwKi2k), uGlJNmT5kb6VsjToDD9A.RCaT53yCDGu);
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
			{
				num = 8;
			}
		}
	}

	public void Start_Pan()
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
					goto case 0;
				case 2:
					return;
				case 0:
					old_CenterY = CenterY;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
					{
						num2 = 2;
					}
					break;
				case 1:
					old_CenterX = CenterX;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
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

	public void Pan(double dxScreen, double dyScreen)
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
					CenterX = old_CenterX - dxScreen / Scale;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
					{
						num2 = 3;
					}
					break;
				case 2:
					return;
				case 0:
					CenterY = old_CenterY + dyScreen / Scale;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
					{
						num2 = 2;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public void Pan(Point P1, Point P2)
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
					Pan(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu));
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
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

	public Rect Get_WorldBounds()
	{
		int num = 2;
		Rect result = default;
		decimal num5 = default;
		decimal num4 = default;
		decimal num6 = default;
		decimal num7 = default;
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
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
						if (num2 != 14)
						{
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						result = new Rect(new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num4, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC)), new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num7, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC)));
						num3 = 3;
						continue;
					case 2:
						cSTR_Point = ScreenToWorld(new Point(0.0, 0.0));
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 9;
						}
						continue;
					case 6:
						num6 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(cSTR_Point.X, cSTR_Point2.X, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 2;
						}
						continue;
					case 5:
						num5 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(cSTR_Point.X, cSTR_Point2.X, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 6;
						continue;
					case 0:
						num4 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(cSTR_Point.Y, cSTR_Point2.Y, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 7;
						continue;
					case 1:
						cSTR_Point2 = ScreenToWorld(new Point(ScreenWidth, ScreenHeight));
						num3 = 5;
						continue;
					case 7:
						break;
					case 3:
					case 4:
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
			num7 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(cSTR_Point.Y, cSTR_Point2.Y, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
			num = 14;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
			{
				num = 6;
			}
		}
	}

	public double Get_SelectionTolerence()
	{
		int num = 4;
		bool flag = default;
		double result = default;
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
						goto case 2;
					case 1:
						break;
					case 3:
						if (flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 4:
						flag = Scale != 0.0;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						result = WqYmSrtM3p1AKwt0bv0.SYS_Config_SelectionTolerance / Scale;
						num3 = 2;
						continue;
					case 2:
					case 5:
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
			while (num2 == 993);
			result = 1.0;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
			{
				num = 3;
			}
		}
	}

	static KCS_Viewport2D()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool iJL0f6weY2PXFbRq2Ahe()
	{
		return OhXyqXweRye9rm4c6Rxi == null;
	}

	internal static KCS_Viewport2D aadvEnwem2utsDFcIRdk()
	{
		return OhXyqXweRye9rm4c6Rxi;
	}
}
