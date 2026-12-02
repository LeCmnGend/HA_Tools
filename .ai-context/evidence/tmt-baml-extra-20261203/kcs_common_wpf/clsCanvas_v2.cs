using System;
using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using zkZRDYuL8GHpkUF6IVA;

namespace kcs_common_wpf;

public class clsCanvas_v2
{
	public struct STR_Canvas_Tag
	{
		public int object_id;

		public int object_type;

		public DoubleCollection stroke_dash_array;

		public Brush border_color;

		public int border_thickness;

		public Brush background_color;

		public bool is_filled;

		public bool is_ForSelectObject;

		public string xdata;

		internal static object HUt6m8w3rFdhq6MLCaQo;

		public void Copy_from(STR_Canvas_Tag xobject)
		{
			int num = 2;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					IL_0010:
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						case 1:
							goto end_IL_0014;
						case 3:
							background_color = xobject.background_color;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							goto IL_00b6;
						case 0:
							return;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							border_color = xobject.border_color;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					border_thickness = xobject.border_thickness;
					num = 3;
					break;
					IL_00b6:
					stroke_dash_array = xobject.stroke_dash_array;
					num = 10;
					break;
				}
			}
		}

		static STR_Canvas_Tag()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool bqCAZJw3kwX8hifTJr6L()
		{
			return HUt6m8w3rFdhq6MLCaQo == null;
		}

		internal static object pDl2wQw33NEK3BCmR05m()
		{
			return HUt6m8w3rFdhq6MLCaQo;
		}
	}

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_SelectionPreview;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_SelectedObject;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Grid;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_KhongIn;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Border;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Hidden;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Hatch;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Hatch_Column;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Dim;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_CHI;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Mute;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Text;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_DimStick;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_SSD;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_SSD_Hidden;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Steel;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Steel_Hidden;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Steel_Finish;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Stirrup;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Concrete_Region;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Hollow_Region;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Steel_SNODE;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_CheckRed;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_CheckGreen;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_CheckGray;

	private static decimal TextHeight_FontToFit;

	private static decimal TextHeight_CutOfTop;

	private static decimal TextHeight_Effect;

	private static decimal TextHeight_CutOfBottom;

	private static string Fontname;

	internal static clsCanvas_v2 svdsm4w7jT9xWxdVrre5;

	static clsCanvas_v2()
	{
		int num = 56;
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
						if (num2 != 103)
						{
							if (num2 == 1084)
							{
								goto end_IL_0014;
							}
							goto case 33;
						}
						SYS_CANVAS_LAYER_Stirrup.border_color = i4XkfmTbcwQSwui8q38Y.DwUTAOlWLtI(i4XkfmTbcwQSwui8q38Y.y2KTbE1E53e);
						num3 = 82;
						continue;
					case 96:
						SYS_CANVAS_LAYER_SelectedObject = default;
						num = 12;
						break;
					case 8:
					{
						double[] array = new double[4];
						Bv1Ic6TwQer95wnoNq4X.DwUTAOlWLtI(array, __ldtoken(_003CPrivateImplementationDetails_003E_007B6B7B14D3_002DAED5_002D125A_002D8930_002DD1D00661B6EB_007D._861CE39D8458C526BDB7B982F5C7411F494D1C640A8C57806948FCF57E47F0F4), Bv1Ic6TwQer95wnoNq4X.S9XTwG5qqTn);
						SYS_CANVAS_LAYER_Grid.stroke_dash_array = new DoubleCollection(array);
						num3 = 40;
						continue;
					}
					case 13:
						SYS_CANVAS_LAYER_Steel_Hidden.border_thickness = 3;
						num3 = 58;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 59;
						}
						continue;
					case 85:
						SYS_CANVAS_LAYER_Mute.border_thickness = 1;
						num3 = 72;
						continue;
					case 47:
						SYS_CANVAS_LAYER_SSD.border_color = O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt);
						num = 70;
						break;
					case 58:
						SYS_CANVAS_LAYER_Steel_Hidden.stroke_dash_array = new DoubleCollection(new double[2] { 5.0, 3.0 });
						num = 77;
						break;
					case 43:
						SYS_CANVAS_LAYER_Concrete_Region.background_color = new SolidColorBrush(qSwHUkTbuTTGls8xewiV.DwUTAOlWLtI(168, byte.MaxValue, 235, 205, qSwHUkTbuTTGls8xewiV.sqPTbCfRh5k));
						num = 16;
						break;
					case 21:
						SYS_CANVAS_LAYER_Steel_Hidden = default;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 75;
						}
						continue;
					case 80:
						SYS_CANVAS_LAYER_Steel.border_color = jEX3U3TbkkmX862qZbZe.DwUTAOlWLtI(jEX3U3TbkkmX862qZbZe.c9ZTb38Ftv2);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 101;
						}
						continue;
					case 92:
						SYS_CANVAS_LAYER_CheckRed.border_thickness = 3;
						num3 = 74;
						continue;
					case 79:
						TextHeight_Effect = 0.62m;
						num3 = 66;
						continue;
					case 16:
						SYS_CANVAS_LAYER_Concrete_Region.border_thickness = 0;
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 30;
						}
						continue;
					case 44:
						SYS_CANVAS_LAYER_CheckGreen.border_color = jEX3U3TbkkmX862qZbZe.DwUTAOlWLtI(jEX3U3TbkkmX862qZbZe.c9ZTb38Ftv2);
						num3 = 94;
						continue;
					case 10:
						SYS_CANVAS_LAYER_Hatch.border_color = jEX3U3TbkkmX862qZbZe.DwUTAOlWLtI(jEX3U3TbkkmX862qZbZe.c9ZTb38Ftv2);
						num = 42;
						break;
					case 25:
						SYS_CANVAS_LAYER_SSD = default;
						num3 = 47;
						continue;
					case 51:
						SYS_CANVAS_LAYER_Mute.border_color = new SolidColorBrush(jVgP9RTbB46NMjvnPA2q.DwUTAOlWLtI(230, 230, 230, jVgP9RTbB46NMjvnPA2q.RlDTbbI1ffJ));
						num3 = 85;
						continue;
					case 60:
						SYS_CANVAS_LAYER_Concrete_Region = default;
						num = 53;
						break;
					case 74:
						SYS_CANVAS_LAYER_CheckGreen = default;
						num = 44;
						break;
					case 28:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 78;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 76;
						}
						continue;
					case 2:
						SYS_CANVAS_LAYER_Border.border_color = JO7bxFTCfSOpoxqi5jDm.DwUTAOlWLtI(JO7bxFTCfSOpoxqi5jDm.yQdTCsai0Qv);
						num3 = 26;
						continue;
					case 14:
						SYS_CANVAS_LAYER_Hidden.border_color = JO7bxFTCfSOpoxqi5jDm.DwUTAOlWLtI(JO7bxFTCfSOpoxqi5jDm.yQdTCsai0Qv);
						num = 3;
						break;
					case 95:
						SYS_CANVAS_LAYER_CheckGray = default;
						num3 = 38;
						continue;
					case 18:
						return;
					case 31:
						SYS_CANVAS_LAYER_Steel_Finish.border_thickness = 1;
						num3 = 88;
						continue;
					case 82:
						SYS_CANVAS_LAYER_Stirrup.border_thickness = 3;
						num3 = 60;
						continue;
					case 81:
						SYS_CANVAS_LAYER_Steel_SNODE.background_color = new SolidColorBrush(qSwHUkTbuTTGls8xewiV.DwUTAOlWLtI(168, 0, 0, 139, qSwHUkTbuTTGls8xewiV.sqPTbCfRh5k));
						num3 = 56;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 5;
						}
						continue;
					case 83:
						SYS_CANVAS_LAYER_Hatch_Column.border_thickness = 0;
						num3 = 11;
						continue;
					case 20:
						SYS_CANVAS_LAYER_KhongIn = default;
						num3 = 89;
						continue;
					case 22:
						SYS_CANVAS_LAYER_Steel_Hidden.border_color = jEX3U3TbkkmX862qZbZe.DwUTAOlWLtI(jEX3U3TbkkmX862qZbZe.c9ZTb38Ftv2);
						num3 = 13;
						continue;
					case 30:
						SYS_CANVAS_LAYER_Hollow_Region = default;
						num3 = 64;
						continue;
					case 38:
						SYS_CANVAS_LAYER_CheckGray.border_color = EhkkyyTb7n0j404ouOkQ.DwUTAOlWLtI(EhkkyyTb7n0j404ouOkQ.W00TbykmycB);
						num3 = 88;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 48;
						}
						continue;
					case 66:
						TextHeight_CutOfBottom = 0.2m;
						num = 37;
						break;
					case 87:
						SYS_CANVAS_LAYER_SelectionPreview.border_color = voFoG7Tbj1Fmp0721v3v.DwUTAOlWLtI(voFoG7Tbj1Fmp0721v3v.dRCTb5GR9ia);
						num3 = 41;
						continue;
					case 41:
						SYS_CANVAS_LAYER_SelectionPreview.border_thickness = 1;
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 54;
						}
						continue;
					case 94:
						SYS_CANVAS_LAYER_CheckGreen.border_thickness = 3;
						num3 = 95;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 89;
						}
						continue;
					case 54:
						SYS_CANVAS_LAYER_SelectionPreview.background_color = q49fHwTbHZgidgtNrPUS.DwUTAOlWLtI(q49fHwTbHZgidgtNrPUS.HWTTbN1mlV3);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 67;
						}
						continue;
					case 36:
						SYS_CANVAS_LAYER_SSD_Hidden.border_color = q49fHwTbHZgidgtNrPUS.DwUTAOlWLtI(q49fHwTbHZgidgtNrPUS.HWTTbN1mlV3);
						num3 = 4;
						continue;
					case 3:
						SYS_CANVAS_LAYER_Hidden.border_thickness = 1;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 27;
						}
						continue;
					case 46:
						SYS_CANVAS_LAYER_SSD_Hidden = default;
						num3 = 36;
						continue;
					case 42:
						SYS_CANVAS_LAYER_Hatch.background_color = new SolidColorBrush(qSwHUkTbuTTGls8xewiV.DwUTAOlWLtI(168, byte.MaxValue, 235, 205, qSwHUkTbuTTGls8xewiV.sqPTbCfRh5k));
						num3 = 49;
						continue;
					case 56:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 55;
						continue;
					case 78:
						SYS_CANVAS_LAYER_Mute = default;
						num3 = 51;
						continue;
					case 17:
						SYS_CANVAS_LAYER_CHI = default;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 19;
						}
						continue;
					case 71:
						SYS_CANVAS_LAYER_Grid = default;
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 8;
						}
						continue;
					case 0:
						SYS_CANVAS_LAYER_DimStick = default;
						num3 = 57;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 27;
						}
						continue;
					case 63:
						SYS_CANVAS_LAYER_Steel.border_thickness = 3;
						num3 = 21;
						continue;
					case 93:
						SYS_CANVAS_LAYER_Dim.border_color = new SolidColorBrush(jVgP9RTbB46NMjvnPA2q.DwUTAOlWLtI(33, 33, 33, jVgP9RTbB46NMjvnPA2q.RlDTbbI1ffJ));
						num3 = 32;
						continue;
					case 29:
						SYS_CANVAS_LAYER_Grid.border_thickness = 1;
						num3 = 20;
						continue;
					case 72:
						SYS_CANVAS_LAYER_Text = default;
						num3 = 68;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 50;
						}
						continue;
					case 9:
						SYS_CANVAS_LAYER_Border = default;
						num = 2;
						break;
					case 34:
						SYS_CANVAS_LAYER_CheckRed = default;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 59;
						}
						continue;
					case 61:
						SYS_CANVAS_LAYER_Hollow_Region.background_color = BvF8p5TbDLRFeXOj8Hnw.DwUTAOlWLtI(BvF8p5TbDLRFeXOj8Hnw.pulTbRpUYmX);
						num3 = 90;
						continue;
					case 19:
						SYS_CANVAS_LAYER_Hatch_Column.background_color = new SolidColorBrush(jVgP9RTbB46NMjvnPA2q.DwUTAOlWLtI(230, 230, 230, jVgP9RTbB46NMjvnPA2q.RlDTbbI1ffJ));
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 83;
						}
						continue;
					case 11:
						SYS_CANVAS_LAYER_Dim = default;
						num3 = 93;
						continue;
					case 55:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 28;
						continue;
					case 23:
						SYS_CANVAS_LAYER_CHI.border_thickness = 1;
						num3 = 78;
						continue;
					case 50:
						SYS_CANVAS_LAYER_Text.border_color = new SolidColorBrush(jVgP9RTbB46NMjvnPA2q.DwUTAOlWLtI(33, 33, 33, jVgP9RTbB46NMjvnPA2q.RlDTbbI1ffJ));
						num = 68;
						break;
					case 4:
						SYS_CANVAS_LAYER_SSD_Hidden.border_thickness = 1;
						num3 = 73;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
						{
							num3 = 61;
						}
						continue;
					case 73:
						SYS_CANVAS_LAYER_Steel = default;
						num3 = 80;
						continue;
					case 86:
						SYS_CANVAS_LAYER_DimStick.border_thickness = 2;
						num3 = 74;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
						{
							num3 = 25;
						}
						continue;
					case 37:
						Fontname = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD0791 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num3 = 18;
						continue;
					case 1:
						SYS_CANVAS_LAYER_CHI.border_color = new SolidColorBrush(jVgP9RTbB46NMjvnPA2q.DwUTAOlWLtI(33, 33, 33, jVgP9RTbB46NMjvnPA2q.RlDTbbI1ffJ));
						num3 = 23;
						continue;
					case 70:
						SYS_CANVAS_LAYER_SSD.border_thickness = 1;
						num3 = 64;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 52;
						}
						continue;
					case 15:
						SYS_CANVAS_LAYER_SelectedObject.border_thickness = 1;
						num3 = 24;
						continue;
					case 90:
						SYS_CANVAS_LAYER_Hollow_Region.border_thickness = 2;
						num = 33;
						break;
					case 89:
						SYS_CANVAS_LAYER_KhongIn.border_color = SKjvdKTbibtvPO8rsff3.DwUTAOlWLtI(SKjvdKTbibtvPO8rsff3.XjHTbrrBN1R);
						num3 = 46;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 69;
						}
						continue;
					case 48:
						SYS_CANVAS_LAYER_CheckGray.border_thickness = 3;
						num3 = 91;
						continue;
					case 59:
						SYS_CANVAS_LAYER_CheckRed.border_color = O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt);
						num3 = 92;
						continue;
					case 53:
						SYS_CANVAS_LAYER_Concrete_Region.border_color = jEX3U3TbkkmX862qZbZe.DwUTAOlWLtI(jEX3U3TbkkmX862qZbZe.c9ZTb38Ftv2);
						num3 = 43;
						continue;
					case 75:
						SYS_CANVAS_LAYER_Steel_SNODE.border_color = jEX3U3TbkkmX862qZbZe.DwUTAOlWLtI(jEX3U3TbkkmX862qZbZe.c9ZTb38Ftv2);
						num = 81;
						break;
					case 62:
						SYS_CANVAS_LAYER_Hatch_Column.border_color = jEX3U3TbkkmX862qZbZe.DwUTAOlWLtI(jEX3U3TbkkmX862qZbZe.c9ZTb38Ftv2);
						num3 = 19;
						continue;
					case 65:
						SYS_CANVAS_LAYER_Hatch = default;
						num = 10;
						break;
					case 26:
						SYS_CANVAS_LAYER_Border.border_thickness = 2;
						num3 = 84;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 91;
						}
						continue;
					case 57:
						SYS_CANVAS_LAYER_DimStick.border_color = new SolidColorBrush(jVgP9RTbB46NMjvnPA2q.DwUTAOlWLtI(33, 33, 33, jVgP9RTbB46NMjvnPA2q.RlDTbbI1ffJ));
						num3 = 98;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 86;
						}
						continue;
					case 35:
						SYS_CANVAS_LAYER_Steel.background_color = k4udCcTbn593Wgv0r2Ld.DwUTAOlWLtI(k4udCcTbn593Wgv0r2Ld.ARsTb0wloiJ);
						num3 = 63;
						continue;
					case 52:
						SYS_CANVAS_LAYER_SSD.background_color = C4s4oPTbprcfgoM2YHsB.DwUTAOlWLtI(C4s4oPTbprcfgoM2YHsB.VmZTbVARDUS);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num3 = 46;
						}
						continue;
					case 45:
						SYS_CANVAS_LAYER_Hatch_Column = default;
						num = 62;
						break;
					case 68:
						SYS_CANVAS_LAYER_Text.border_thickness = 1;
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 32:
						SYS_CANVAS_LAYER_Dim.border_thickness = 1;
						num3 = 92;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 17;
						}
						continue;
					case 33:
						SYS_CANVAS_LAYER_Steel_SNODE = default;
						num3 = 57;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 75;
						}
						continue;
					case 40:
						SYS_CANVAS_LAYER_Grid.border_color = EhkkyyTb7n0j404ouOkQ.DwUTAOlWLtI(EhkkyyTb7n0j404ouOkQ.W00TbykmycB);
						num = 29;
						break;
					case 67:
						SYS_CANVAS_LAYER_SelectionPreview.stroke_dash_array = new DoubleCollection(new double[2] { 5.0, 3.0 });
						num3 = 96;
						continue;
					case 49:
						SYS_CANVAS_LAYER_Hatch.border_thickness = 0;
						num3 = 45;
						continue;
					case 84:
						SYS_CANVAS_LAYER_Hidden = default;
						num3 = 63;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 14;
						}
						continue;
					case 91:
						TextHeight_FontToFit = 1.25m;
						num3 = 39;
						continue;
					case 27:
						SYS_CANVAS_LAYER_Hidden.stroke_dash_array = new DoubleCollection(new double[2] { 5.0, 3.0 });
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 65;
						}
						continue;
					case 7:
						SYS_CANVAS_LAYER_Steel_Finish.border_color = voFoG7Tbj1Fmp0721v3v.DwUTAOlWLtI(voFoG7Tbj1Fmp0721v3v.dRCTb5GR9ia);
						num3 = 65;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 31;
						}
						continue;
					case 77:
						SYS_CANVAS_LAYER_Steel_Finish = default;
						num3 = 7;
						continue;
					case 64:
						SYS_CANVAS_LAYER_Hollow_Region.border_color = JO7bxFTCfSOpoxqi5jDm.DwUTAOlWLtI(JO7bxFTCfSOpoxqi5jDm.yQdTCsai0Qv);
						num3 = 61;
						continue;
					case 76:
						SYS_CANVAS_LAYER_SelectionPreview = default;
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
						{
							num3 = 87;
						}
						continue;
					case 88:
						SYS_CANVAS_LAYER_Stirrup = default;
						num = 103;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num = 98;
						}
						break;
					case 6:
						SYS_CANVAS_LAYER_SelectedObject.is_filled = true;
						num = 71;
						break;
					case 69:
						SYS_CANVAS_LAYER_KhongIn.border_thickness = 0;
						num3 = 9;
						continue;
					case 12:
						SYS_CANVAS_LAYER_SelectedObject.border_color = v3PB9LTb1s5oUTudowMs.DwUTAOlWLtI(v3PB9LTb1s5oUTudowMs.BC7TbZR0Z9E);
						num3 = 15;
						continue;
					case 24:
						SYS_CANVAS_LAYER_SelectedObject.background_color = YEqOxOTbxZOV0AWyZ0bE.DwUTAOlWLtI(YEqOxOTbxZOV0AWyZ0bE.jctTb4R8p6N);
						num3 = 6;
						continue;
					case 5:
						SYS_CANVAS_LAYER_Steel_SNODE.border_thickness = 3;
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 34;
						}
						continue;
					case 39:
						TextHeight_CutOfTop = 0.18m;
						num = 79;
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

	public clsCanvas_v2()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
		{
			num = 1;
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

	public static STR_Canvas_Tag Get_CanvasTag_by_Layer(clsSYS_TYPE.KCS_DrawingObjectLayer xLayer)
	{
		int num = 47;
		clsSYS_TYPE.KCS_DrawingObjectLayer kCS_DrawingObjectLayer = default;
		STR_Canvas_Tag sTR_Canvas_Tag = default;
		STR_Canvas_Tag result = default;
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
						if (num2 != 67 && num2 == 1048)
						{
							goto end_IL_0014;
						}
						goto IL_0775;
					case 23:
						if (kCS_DrawingObjectLayer > clsSYS_TYPE.KCS_DrawingObjectLayer.Color_Red)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
							{
								num3 = 30;
							}
							continue;
						}
						goto case 48;
					case 43:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Stirrup;
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 59;
						}
						continue;
					case 32:
						goto IL_019b;
					case 58:
						goto IL_01c2;
					case 21:
						goto IL_022b;
					case 33:
						goto IL_0270;
					case 47:
						sTR_Canvas_Tag = default;
						num3 = 46;
						continue;
					case 30:
						goto IL_02dd;
					case 28:
						goto IL_0373;
					case 41:
						goto IL_039a;
					case 34:
					case 52:
						return result;
					case 20:
						goto IL_03d3;
					case 8:
						goto IL_03e5;
					case 7:
						goto IL_03f7;
					case 6:
					case 9:
						if (kCS_DrawingObjectLayer != clsSYS_TYPE.KCS_DrawingObjectLayer.Color_Gray)
						{
							num = 67;
							break;
						}
						goto case 26;
					case 1:
						goto IL_0455;
					case 39:
						goto IL_0467;
					case 35:
						goto IL_0488;
					case 36:
						goto IL_04af;
					case 38:
						goto IL_04f4;
					case 0:
						kCS_DrawingObjectLayer = xLayer;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 55;
						}
						continue;
					case 18:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_CheckGreen;
						num3 = 4;
						continue;
					case 29:
						goto IL_0550;
					case 11:
					case 15:
						if (kCS_DrawingObjectLayer != clsSYS_TYPE.KCS_DrawingObjectLayer.Color_Green)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
							{
								num3 = 20;
							}
							continue;
						}
						goto case 18;
					case 46:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Grid;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 11;
						}
						continue;
					case 48:
						switch (kCS_DrawingObjectLayer)
						{
						case clsSYS_TYPE.KCS_DrawingObjectLayer.STIRRUP:
							break;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.SSD_HIDDEN:
							goto IL_019b;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.DIM:
							goto IL_01c2;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.AXIS_LABEL:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.TEXT:
							goto IL_022b;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL_HIDDEN:
							goto IL_0270;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.Mute:
							goto IL_02dd;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.KHONG_IN:
							goto IL_0373;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.Concrete_Region:
							goto IL_039a;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.CHI:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.SOTHEP_CIRCLE:
							goto IL_03d3;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.HIDDEN:
							goto IL_03e5;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.BORDER:
							goto IL_03f7;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK:
							goto IL_0455;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.AXIS_CIRCLE:
							goto IL_0467;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.AXIS:
							goto IL_0488;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.SSD:
							goto IL_04af;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL:
							goto IL_04f4;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.Hollow_Region:
							goto IL_0550;
						default:
							goto IL_0663;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.HATCH:
							goto IL_066d;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.HATCH_COLUMN:
							goto IL_06d9;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL_SNODE:
							goto IL_0754;
						case clsSYS_TYPE.KCS_DrawingObjectLayer.AXIS_SUB:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.BEAM:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.COLUMN:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.COLUMN_FINISH:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.Comments:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.HATCH_PILE:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.HATCH_Selected:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.KIEN_TRUC:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.LANH_TO:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.PILE:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.SOTHEP_TEXT:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL_BOTTOM:
						case clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL_TOP:
							goto IL_0775;
						}
						goto case 43;
					case 24:
						goto IL_066d;
					case 10:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_CheckRed;
						num3 = 56;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 40;
						}
						continue;
					case 44:
						goto IL_06d9;
					case 26:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_CheckGray;
						num3 = 54;
						continue;
					case 16:
						goto IL_0754;
					case 2:
					case 4:
					case 5:
					case 12:
					case 13:
					case 14:
					case 17:
					case 19:
					case 22:
					case 25:
					case 27:
					case 31:
					case 37:
					case 40:
					case 42:
					case 45:
					case 49:
					case 50:
					case 53:
					case 54:
					case 55:
					case 56:
					case 57:
					case 59:
					case 60:
						goto IL_0775;
					case 3:
					case 51:
						{
							if (kCS_DrawingObjectLayer != clsSYS_TYPE.KCS_DrawingObjectLayer.Color_Red)
							{
								num3 = 53;
								continue;
							}
							goto case 10;
						}
						IL_03e5:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Hidden;
						num3 = 17;
						continue;
						IL_03d3:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_CHI;
						num3 = 57;
						continue;
						IL_039a:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Concrete_Region;
						num3 = 55;
						continue;
						IL_0373:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_KhongIn;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 6;
						}
						continue;
						IL_02dd:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Mute;
						num3 = 19;
						continue;
						IL_0270:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Steel_Hidden;
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 13;
						}
						continue;
						IL_01c2:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Dim;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 25;
						}
						continue;
						IL_022b:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Text;
						num3 = 12;
						continue;
						IL_0754:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Steel_SNODE;
						num3 = 42;
						continue;
						IL_06d9:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Hatch_Column;
						num = 31;
						break;
						IL_066d:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Hatch;
						num3 = 22;
						continue;
						IL_0663:
						num3 = 51;
						continue;
						IL_0550:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Hollow_Region;
						num3 = 49;
						continue;
						IL_04f4:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Steel;
						num3 = 50;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 11;
						}
						continue;
						IL_04af:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_SSD;
						num3 = 37;
						continue;
						IL_0488:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Grid;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
						{
							num3 = 38;
						}
						continue;
						IL_019b:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_SSD_Hidden;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
						{
							num3 = 50;
						}
						continue;
						IL_0467:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_CHI;
						num3 = 40;
						continue;
						IL_0455:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_DimStick;
						num3 = 14;
						continue;
						IL_03f7:
						sTR_Canvas_Tag = SYS_CANVAS_LAYER_Border;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 60;
						}
						continue;
						IL_0775:
						result = sTR_Canvas_Tag;
						num3 = 56;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 34;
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

	public static TextBlock Canvas_Add_Text(Canvas myCanvas, double X1, double Y1, string content, double height, clsSYS_TYPE.KCS_TextAlignment text_alignment, STR_Canvas_Tag xtag, bool isBold = false, decimal anfa = 0m, decimal width_factor = 1m)
	{
		int num = 70;
		TextBlock textBlock = default;
		clsSYS_TYPE.KCS_TextAlignment kCS_TextAlignment = default;
		TransformGroup transformGroup = default;
		RotateTransform rotateTransform2 = default;
		RotateTransform rotateTransform = default;
		TextBlock result = default;
		TextBlock textBlock2 = default;
		bool flag = default;
		bool flag9 = default;
		bool flag12 = default;
		double num4 = default;
		bool flag6 = default;
		bool flag7 = default;
		bool flag8 = default;
		bool flag4 = default;
		bool flag5 = default;
		FormattedText formattedText = default;
		RotateTransform rotateTransform6 = default;
		RotateTransform rotateTransform5 = default;
		bool flag10 = default;
		double num5 = default;
		bool flag11 = default;
		RotateTransform rotateTransform3 = default;
		RotateTransform rotateTransform4 = default;
		bool flag2 = default;
		ScaleTransform scaleTransform = default;
		bool flag3 = default;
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
						if (num2 != 103)
						{
							if (num2 == 1084)
							{
								goto end_IL_0014;
							}
							goto case 47;
						}
						goto case 8;
					case 76:
						V4mKXuThQtmONJwBORYX.DwUTAOlWLtI(textBlock, xtag.border_color, V4mKXuThQtmONJwBORYX.OmKThG6usbE);
						num3 = 57;
						continue;
					case 34:
						if (kCS_TextAlignment != clsSYS_TYPE.KCS_TextAlignment.TopLeft)
						{
							num3 = 89;
							continue;
						}
						goto case 63;
					case 65:
						w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), rotateTransform2, w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
						num3 = 9;
						continue;
					case 74:
						w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), rotateTransform, w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
						num3 = 68;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num3 = 67;
						}
						continue;
					case 10:
						result = textBlock2;
						num = 43;
						break;
					case 53:
						flag = (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(width_factor, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) != 0) & (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(width_factor, 1m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) != 0);
						num3 = 40;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 45;
						}
						continue;
					case 79:
						if (flag9)
						{
							num3 = 50;
							continue;
						}
						goto case 8;
					case 91:
						J4TjIHTbtODK1j3NUK5D.DwUTAOlWLtI(textBlock2, a8NKDDTbYTnUAi5cIC5Y.DwUTAOlWLtI(a8NKDDTbYTnUAi5cIC5Y.bSGTbmVpCdQ), J4TjIHTbtODK1j3NUK5D.kwbTbqZqGRE);
						num3 = 80;
						continue;
					case 37:
						flag12 = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(content, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04CFCC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba) | hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(content, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E08837 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
						num3 = 35;
						continue;
					case 69:
						content = lsm2qAT9HUBCb9G1ZCGa.DwUTAOlWLtI(content, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C610C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), N9EOi5TjJMSUxE4QK02s.DwUTAOlWLtI(uW2POwT4iw6N4qN0fSRU.DwUTAOlWLtI(216, uW2POwT4iw6N4qN0fSRU.BwkT4rN166h), N9EOi5TjJMSUxE4QK02s.rCpTjFc50W7), lsm2qAT9HUBCb9G1ZCGa.udGT9NMFFLo);
						num3 = 17;
						continue;
					case 56:
						textBlock2 = textBlock;
						num3 = 36;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 96;
						}
						continue;
					case 83:
						X1 -= num4;
						num3 = 82;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
						{
							num3 = 4;
						}
						continue;
					case 70:
						content = lsm2qAT9HUBCb9G1ZCGa.DwUTAOlWLtI(content, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC25D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), N9EOi5TjJMSUxE4QK02s.DwUTAOlWLtI(uW2POwT4iw6N4qN0fSRU.DwUTAOlWLtI(216, uW2POwT4iw6N4qN0fSRU.BwkT4rN166h), N9EOi5TjJMSUxE4QK02s.rCpTjFc50W7), lsm2qAT9HUBCb9G1ZCGa.udGT9NMFFLo);
						num3 = 69;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 8;
						}
						continue;
					case 38:
						if (!flag6)
						{
							num3 = 32;
							continue;
						}
						goto case 75;
					case 48:
						X1 -= num4 / 2.0;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 21;
						}
						continue;
					case 72:
						if (!flag7)
						{
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 64;
							}
							continue;
						}
						goto case 90;
					case 2:
						flag9 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(anfa, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) != 0;
						num3 = 79;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 48;
						}
						continue;
					case 18:
						num4 *= OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(width_factor, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 5;
						continue;
					case 30:
						flag8 = flag4;
						num3 = 52;
						continue;
					case 21:
						flag7 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(anfa, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) != 0;
						num3 = 72;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 29;
						}
						continue;
					case 0:
						flag6 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(anfa, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) != 0;
						num3 = 60;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 38;
						}
						continue;
					case 41:
						if (flag5)
						{
							num3 = 26;
							continue;
						}
						goto case 8;
					case 62:
						TextHeight_CutOfBottom = 0.2m;
						num3 = 51;
						continue;
					case 27:
						switch (kCS_TextAlignment)
						{
						case clsSYS_TYPE.KCS_TextAlignment.BottomRight:
							break;
						default:
							goto IL_05df;
						case clsSYS_TYPE.KCS_TextAlignment.BottomLeft:
							goto IL_0ab7;
						case clsSYS_TYPE.KCS_TextAlignment.BottomCenter:
							goto IL_100e;
						}
						goto case 83;
					case 42:
					case 80:
					{
						string textToFormat = content;
						CultureInfo culture = UAFl7OTrfLEx5cn97CfX.DwUTAOlWLtI(UAFl7OTrfLEx5cn97CfX.YH2TrsCUcC3);
						Typeface typeface = new Typeface(new FontFamily(Fontname), LCNj9VTCD5rYdTwf4mh2.DwUTAOlWLtI(LCNj9VTCD5rYdTwf4mh2.a0LTCR9Waad), XiEQrJTCY74MFTP0XWLt.DwUTAOlWLtI(XiEQrJTCY74MFTP0XWLt.WCUTCmq09Qr), Gcs3HXTCtabPiMwexab8.DwUTAOlWLtI(Gcs3HXTCtabPiMwexab8.VOZTCq31mTm));
						SolidColorBrush foreground = JO7bxFTCfSOpoxqi5jDm.DwUTAOlWLtI(JO7bxFTCfSOpoxqi5jDm.yQdTCsai0Qv);
						NumberSubstitution numberSubstitution = new NumberSubstitution();
						DpiScale dpiScale = FP90OCTCaecWr8swigAT.DwUTAOlWLtI(new TextBlock(), FP90OCTCaecWr8swigAT.lkfTCeuQmYC);
						formattedText = new FormattedText(textToFormat, culture, FlowDirection.LeftToRight, typeface, height, foreground, numberSubstitution, O6oagQTCMKu1x3Fx6SWW.DwUTAOlWLtI(ref dpiScale, O6oagQTCMKu1x3Fx6SWW.agkTCvI66SI));
						num3 = 15;
						continue;
					}
					case 57:
						owRUefTCByPCqB7FLfDH.DwUTAOlWLtI(textBlock, new FontFamily(Fontname), owRUefTCByPCqB7FLfDH.RHNTCbXtW9R);
						num3 = 81;
						continue;
					case 6:
						Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(textBlock, height, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
						num3 = 76;
						continue;
					case 61:
						w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), rotateTransform6, w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
						num3 = 73;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 25;
						}
						continue;
					case 20:
						w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), rotateTransform5, w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
						num3 = 88;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 55;
						}
						continue;
					case 11:
						if (!flag10)
						{
							num = 103;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
							{
								num = 94;
							}
							break;
						}
						goto case 92;
					case 63:
						Y1 -= num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(TextHeight_CutOfTop, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 39;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 2;
						}
						continue;
					case 51:
						num4 = Vo5NKqTCgmsWqyisJgcf.DwUTAOlWLtI(formattedText, Vo5NKqTCgmsWqyisJgcf.VjLTCdZwEBl);
						num3 = 79;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 31;
						}
						continue;
					case 31:
						num5 = K2ZfE3TC8J7VnTXbuLLg.DwUTAOlWLtI(formattedText, K2ZfE3TC8J7VnTXbuLLg.zTwTCUvKhrw);
						num3 = 82;
						continue;
					case 54:
						content = lsm2qAT9HUBCb9G1ZCGa.DwUTAOlWLtI(content, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE935AC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), "", lsm2qAT9HUBCb9G1ZCGa.udGT9NMFFLo);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 87;
						}
						continue;
					case 90:
						rotateTransform5 = new RotateTransform(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(yGCvZAuUtPs5vcP2t8K.iPvCKOdK1g(anfa), NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), num4, num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(TextHeight_CutOfTop, TextHeight_Effect, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num3 = 20;
						continue;
					case 35:
						if (flag12)
						{
							num3 = 87;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
							{
								num3 = 54;
							}
							continue;
						}
						goto case 71;
					case 73:
						aO4VG1TCplY3fHdYR40W.DwUTAOlWLtI(textBlock2, tNjZiHThcKOBeeV4PbG7.DwUTAOlWLtI(tNjZiHThcKOBeeV4PbG7.BpIThEV3Xvi), aO4VG1TCplY3fHdYR40W.Xl3TCV5swep);
						num3 = 30;
						continue;
					case 81:
						vF181uThYNQRIQugR2mM.DwUTAOlWLtI(textBlock, HorizontalAlignment.Left, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
						{
							num3 = 22;
						}
						continue;
					case 24:
						if (!flag11)
						{
							num3 = 79;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
							{
								num3 = 36;
							}
							continue;
						}
						goto case 28;
					case 47:
					case 86:
						if (kCS_TextAlignment != clsSYS_TYPE.KCS_TextAlignment.MiddleCenter)
						{
							num3 = 49;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 75;
							}
							continue;
						}
						goto case 48;
					case 88:
						if (kCS_TextAlignment <= clsSYS_TYPE.KCS_TextAlignment.MiddleCenter)
						{
							num3 = 27;
							continue;
						}
						goto case 34;
					case 94:
						w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), rotateTransform3, w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
						num3 = 78;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 34;
						}
						continue;
					case 67:
						w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), rotateTransform4, w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
						num3 = 36;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 29;
						}
						continue;
					case 12:
						flag5 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(anfa, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) != 0;
						num3 = 41;
						continue;
					case 39:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(textBlock2, Y1, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num = 13;
						break;
					case 26:
						rotateTransform3 = new RotateTransform(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(yGCvZAuUtPs5vcP2t8K.iPvCKOdK1g(anfa), NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), num4 / 2.0, num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(TextHeight_CutOfTop, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 94;
						}
						continue;
					case 36:
					case 59:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(textBlock2, X1, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 39;
						}
						continue;
					case 84:
						goto IL_0ab7;
					case 4:
						Y1 -= num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(TextHeight_CutOfTop, TextHeight_Effect, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 21;
						continue;
					case 14:
						flag10 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(anfa, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) != 0;
						num3 = 95;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 11;
						}
						continue;
					case 95:
						TextHeight_CutOfTop = 0.18m;
						num = 62;
						break;
					case 52:
						if (!flag8)
						{
							num3 = 42;
							continue;
						}
						goto case 91;
					case 93:
						rotateTransform2 = new RotateTransform(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(yGCvZAuUtPs5vcP2t8K.iPvCKOdK1g(anfa), NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), num4 / 2.0, num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(TextHeight_CutOfTop, TextHeight_Effect, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num = 65;
						break;
					case 5:
						kCS_TextAlignment = text_alignment;
						num3 = 79;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 88;
						}
						continue;
					case 50:
						rotateTransform = new RotateTransform(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(yGCvZAuUtPs5vcP2t8K.iPvCKOdK1g(anfa), NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), 0.0, num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(TextHeight_CutOfTop, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num = 74;
						break;
					case 58:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(textBlock, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 56;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 56;
						}
						continue;
					case 1:
					case 43:
						return result;
					case 75:
						rotateTransform6 = new RotateTransform(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(yGCvZAuUtPs5vcP2t8K.iPvCKOdK1g(anfa), NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), num4 / 2.0, num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(TextHeight_CutOfTop, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(TextHeight_Effect, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num = 61;
						break;
					case 28:
						Ml8BQ5TCLpDbtg8x4Jak.DwUTAOlWLtI(textBlock2, transformGroup, Ml8BQ5TCLpDbtg8x4Jak.fF6TCX1Glru);
						num3 = 59;
						continue;
					case 87:
						content = lsm2qAT9HUBCb9G1ZCGa.DwUTAOlWLtI(content, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359CFA81 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), "", lsm2qAT9HUBCb9G1ZCGa.udGT9NMFFLo);
						num3 = 86;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 7;
						}
						continue;
					case 22:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(textBlock, content, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 58;
						continue;
					case 60:
						flag2 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(anfa, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) != 0;
						num3 = 85;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 34;
						}
						continue;
					case 16:
						w7qJBATbaKS18kmtJOxL.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), scaleTransform, w7qJBATbaKS18kmtJOxL.nfOTbewUlv7);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
						{
							num3 = 18;
						}
						continue;
					case 45:
						X1 -= num4 / 2.0;
						num3 = 46;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 81;
						}
						continue;
					case 66:
						scaleTransform = new ScaleTransform(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(width_factor, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), 1.0);
						num = 16;
						break;
					case 23:
					case 89:
						if (kCS_TextAlignment != clsSYS_TYPE.KCS_TextAlignment.TopCenter)
						{
							num3 = 33;
							continue;
						}
						goto case 45;
					case 8:
					case 9:
					case 25:
					case 29:
					case 32:
					case 33:
					case 49:
					case 55:
					case 64:
					case 68:
					case 78:
						flag11 = WZZTpOTbMVrZSCDYEL3p.DwUTAOlWLtI(alLRY4Tbfu5IJtU9I0wd.DwUTAOlWLtI(transformGroup, alLRY4Tbfu5IJtU9I0wd.jlETbsZUee9), WZZTpOTbMVrZSCDYEL3p.egLTbvWfVyR) > 0;
						num3 = 24;
						continue;
					case 46:
						Y1 -= num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(TextHeight_CutOfTop, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 12;
						continue;
					case 19:
						if (flag3)
						{
							num3 = 77;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
							{
								num3 = 73;
							}
							continue;
						}
						goto case 30;
					case 17:
						flag4 = false;
						num3 = 37;
						continue;
					case 82:
						transformGroup = new TransformGroup();
						num3 = 53;
						continue;
					case 44:
						Y1 -= num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(TextHeight_CutOfTop, TextHeight_Effect, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 60;
						continue;
					case 7:
						flag4 = true;
						num3 = 71;
						continue;
					case 13:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), textBlock2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 10;
						continue;
					case 96:
						flag3 = isBold;
						num3 = 19;
						continue;
					case 85:
						if (!flag2)
						{
							goto case 8;
						}
						num3 = 93;
						continue;
					case 77:
						goto IL_100e;
					case 3:
						Y1 -= num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(TextHeight_CutOfTop, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(TextHeight_Effect, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 97;
						}
						continue;
					case 92:
						rotateTransform4 = new RotateTransform(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(yGCvZAuUtPs5vcP2t8K.iPvCKOdK1g(anfa), NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), 0.0, num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(TextHeight_CutOfTop, TextHeight_Effect, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num3 = 49;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 67;
						}
						continue;
					case 40:
						if (flag)
						{
							num = 66;
							break;
						}
						goto case 5;
					case 15:
						TextHeight_FontToFit = 1.22m;
						num3 = 50;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 95;
						}
						continue;
					case 71:
						{
							textBlock = new TextBlock();
							num3 = 6;
							continue;
						}
						IL_100e:
						X1 -= num4 / 2.0;
						num = 44;
						break;
						IL_0ab7:
						Y1 -= num5 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(TextHeight_CutOfTop, TextHeight_Effect, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 44;
						}
						continue;
						IL_05df:
						num = 47;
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

	public static TextBlock Canvas_Add_Text_Symbol(Canvas myCanvas, double X1, double Y1, string content, double height, clsSYS_TYPE.KCS_TextAlignment text_alignment, STR_Canvas_Tag xtag, bool isBold = false, decimal anfa = 0m, decimal width_factor = 1m)
	{
		int num = 1;
		TextBlock textBlock = default;
		TextBlock result = default;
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
							goto case 2;
						}
						textBlock = Canvas_Add_Text(myCanvas, X1, Y1, content, height, text_alignment, xtag, isBold, anfa, width_factor);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 9;
						}
						continue;
					case 2:
					case 3:
						return result;
					case 4:
						result = textBlock;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
						Fontname = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15402DCB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 4;
						}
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
			Fontname = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB6B3C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
			{
				num = 11;
			}
		}
	}

	public static clsSYS_TYPE.cSTR_Point Canvas_Get_TextSize(TextBlock txtBlock)
	{
		int num = 3;
		clsSYS_TYPE.cSTR_Point result = default;
		FormattedText formattedText = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0029;
				case 2:
					result = new clsSYS_TYPE.cSTR_Point(new decimal(Vo5NKqTCgmsWqyisJgcf.DwUTAOlWLtI(formattedText, Vo5NKqTCgmsWqyisJgcf.VjLTCdZwEBl)), new decimal(K2ZfE3TC8J7VnTXbuLLg.DwUTAOlWLtI(formattedText, K2ZfE3TC8J7VnTXbuLLg.zTwTCUvKhrw)));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
					{
						num2 = 1;
					}
					continue;
				case 3:
				{
					string textToFormat = FcnTLDTbgkqV7x76EfJe.DwUTAOlWLtI(txtBlock, FcnTLDTbgkqV7x76EfJe.Bu4TbdQD9Io);
					CultureInfo culture = UAFl7OTrfLEx5cn97CfX.DwUTAOlWLtI(UAFl7OTrfLEx5cn97CfX.YH2TrsCUcC3);
					Typeface typeface = new Typeface(new FontFamily(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D002B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc)), LCNj9VTCD5rYdTwf4mh2.DwUTAOlWLtI(LCNj9VTCD5rYdTwf4mh2.a0LTCR9Waad), XiEQrJTCY74MFTP0XWLt.DwUTAOlWLtI(XiEQrJTCY74MFTP0XWLt.WCUTCmq09Qr), Gcs3HXTCtabPiMwexab8.DwUTAOlWLtI(Gcs3HXTCtabPiMwexab8.VOZTCq31mTm));
					double emSize = KKfAugTb8Z1A4dxfvNWV.DwUTAOlWLtI(txtBlock, KKfAugTb8Z1A4dxfvNWV.HN4TbUbCMcQ);
					SolidColorBrush foreground = JO7bxFTCfSOpoxqi5jDm.DwUTAOlWLtI(JO7bxFTCfSOpoxqi5jDm.yQdTCsai0Qv);
					NumberSubstitution numberSubstitution = new NumberSubstitution();
					DpiScale dpiScale = FP90OCTCaecWr8swigAT.DwUTAOlWLtI(new TextBlock(), FP90OCTCaecWr8swigAT.lkfTCeuQmYC);
					formattedText = new FormattedText(textToFormat, culture, FlowDirection.LeftToRight, typeface, emSize, foreground, numberSubstitution, O6oagQTCMKu1x3Fx6SWW.DwUTAOlWLtI(ref dpiScale, O6oagQTCMKu1x3Fx6SWW.agkTCvI66SI));
					num2 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
					{
						num2 = 2;
					}
					continue;
				}
				case 0:
				case 1:
					break;
				}
				goto IL_015f;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_015f;
				IL_015f:
				return result;
			}
		}
	}

	public static Line Canvas_Add_Line(Canvas myCanvas, double X1, double Y1, double X2, double Y2, STR_Canvas_Tag xtag)
	{
		int num = 2;
		Line line = default;
		bool flag = default;
		Line result = default;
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
							goto case 16;
						}
						g8O7YtTClaF93SBRbKpp.DwUTAOlWLtI(line, true, g8O7YtTClaF93SBRbKpp.y1GTCWxktTY);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						flag = (X1 == X2) & (Y1 == Y2);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 14;
						}
						continue;
					case 7:
					case 8:
						line = new Line();
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), line, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 21;
						}
						continue;
					case 13:
						McIgICTCQr4ejv106760.DwUTAOlWLtI(line, xtag.border_color, McIgICTCQr4ejv106760.pIFTCGQ9rd8);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 9;
						}
						continue;
					case 14:
						rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(line, xtag.border_thickness, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
						num3 = 13;
						continue;
					case 9:
						break;
					case 15:
						result = line;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
						EOqFJOTCPtjnc4q3LAjD.DwUTAOlWLtI(line, X1, EOqFJOTCPtjnc4q3LAjD.k8OTCSGuoAL);
						num3 = 16;
						continue;
					case 3:
					case 5:
					case 17:
						return result;
					case 1:
						if (!flag)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 10;
					case 10:
						result = new Line();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 22;
						}
						continue;
					case 6:
						LpKuv0TBTWplRPl3kDwW.DwUTAOlWLtI(line, X2, LpKuv0TBTWplRPl3kDwW.YLsTBw8h1rx);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 7;
						}
						continue;
					case 12:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(line, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 4;
						}
						continue;
					case 16:
						b8RkaYTCzte9d1GfCcLd.DwUTAOlWLtI(line, Y1, b8RkaYTCzte9d1GfCcLd.HILTBAnTVRy);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 6;
						}
						continue;
					case 11:
						fPGwB1TBoxT6ehd0prn8.DwUTAOlWLtI(line, Y2, fPGwB1TBoxT6ehd0prn8.HTXTBIhWgZF);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 17;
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
			HukBJsTCJaCn0ZDeATCp.DwUTAOlWLtI(line, xtag.stroke_dash_array, HukBJsTCJaCn0ZDeATCp.LEdTCFi3qja);
			num = 24;
		}
	}

	public static Line Canvas_Add_Line(Canvas myCanvas, clsSYS_TYPE.cSTR_Line xline, STR_Canvas_Tag xtag)
	{
		int num = 2;
		Line result = default;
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
					result = Canvas_Add_Line(myCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(xline.X1, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(xline.Y1, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(xline.X2, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(xline.Y2, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
					{
						num2 = 1;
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

	public static Line Canvas_Add_Line(Canvas myCanvas, clsSYS_TYPE.cSTR_Point P1, clsSYS_TYPE.cSTR_Point P2, STR_Canvas_Tag xtag)
	{
		int num = 2;
		Line result = default;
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
				case 1:
					return result;
				case 2:
					result = Canvas_Add_Line(myCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P1.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P1.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P2.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P2.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
					{
						num2 = 5;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static Rectangle Canvas_Add_Rectangle(Canvas myCanvas, double X1, double Y1, double X2, double Y2, STR_Canvas_Tag xtag, bool isFilled, double radiusX = 0.0, double radiusY = 0.0)
	{
		int num = 7;
		bool flag = default;
		Rectangle rectangle = default;
		Rectangle result = default;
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
						if (num2 != 26)
						{
							if (num2 == 1007)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						flag = isFilled;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 17;
						}
						continue;
					case 13:
						rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(rectangle, xtag.border_thickness, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
						num3 = 16;
						continue;
					case 14:
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(rectangle, C0naKETjaRPrV0R3judH.DwUTAOlWLtI(Y1 - Y2, C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						num3 = 18;
						continue;
					case 2:
						result = rectangle;
						num3 = 15;
						continue;
					case 17:
						CcgQkATBHAoYqQ44PFYD.DwUTAOlWLtI(rectangle, radiusY, CcgQkATBHAoYqQ44PFYD.oObTBNUC5rl);
						num3 = 8;
						continue;
					case 16:
						McIgICTCQr4ejv106760.DwUTAOlWLtI(rectangle, xtag.border_color, McIgICTCQr4ejv106760.pIFTCGQ9rd8);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 12;
						}
						continue;
					case 7:
						xtag.is_filled = isFilled;
						num = 6;
						break;
					case 12:
						HukBJsTCJaCn0ZDeATCp.DwUTAOlWLtI(rectangle, xtag.stroke_dash_array, HukBJsTCJaCn0ZDeATCp.LEdTCFi3qja);
						num = 26;
						break;
					case 18:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), rectangle, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 2;
						continue;
					case 9:
						p33NgFTBjF1cPLS7Ib61.DwUTAOlWLtI(rectangle, radiusX, p33NgFTBjF1cPLS7Ib61.X64TB5aI0PS);
						num3 = 17;
						continue;
					case 0:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(rectangle, fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(X1, X2, fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
					case 15:
						return result;
					case 5:
						if (!flag)
						{
							num3 = 10;
							continue;
						}
						goto case 3;
					case 10:
					case 11:
						g8O7YtTClaF93SBRbKpp.DwUTAOlWLtI(rectangle, true, g8O7YtTClaF93SBRbKpp.y1GTCWxktTY);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 12;
						}
						continue;
					case 1:
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(rectangle, C0naKETjaRPrV0R3judH.DwUTAOlWLtI(X1 - X2, C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						num3 = 14;
						continue;
					case 8:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(rectangle, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 21;
						}
						continue;
					case 3:
						sIsSYETBhdRohTSIHrcL.DwUTAOlWLtI(rectangle, xtag.background_color, sIsSYETBhdRohTSIHrcL.afXTB9U4Awi);
						num3 = 11;
						continue;
					case 19:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(rectangle, fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(Y1, Y2, fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 25;
						}
						continue;
					case 6:
						rectangle = new Rectangle();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 13;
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

	public static Ellipse Canvas_Add_Circle(Canvas myCanvas, double X1, double Y1, double R, STR_Canvas_Tag xtag, bool isFilled)
	{
		int num = 8;
		Ellipse ellipse = default;
		bool flag = default;
		Ellipse result = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(ellipse, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 5;
						continue;
					case 12:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(ellipse, Y1 - R, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num3 = 14;
						continue;
					case 10:
						sIsSYETBhdRohTSIHrcL.DwUTAOlWLtI(ellipse, xtag.background_color, sIsSYETBhdRohTSIHrcL.afXTB9U4Awi);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 8;
						}
						continue;
					case 7:
						ellipse = new Ellipse();
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 20;
						}
						continue;
					case 9:
						flag = isFilled;
						num3 = 16;
						continue;
					case 14:
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(ellipse, 2.0 * R, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						num3 = 4;
						continue;
					case 3:
						McIgICTCQr4ejv106760.DwUTAOlWLtI(ellipse, xtag.border_color, McIgICTCQr4ejv106760.pIFTCGQ9rd8);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 9;
						}
						continue;
					case 11:
						result = ellipse;
						num3 = 6;
						continue;
					case 16:
						if (flag)
						{
							num3 = 10;
							continue;
						}
						goto case 13;
					case 4:
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(ellipse, 2.0 * R, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 5;
						}
						continue;
					case 15:
						rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(ellipse, xtag.border_thickness, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), ellipse, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 11;
						continue;
					case 1:
						break;
					case 8:
						xtag.is_filled = isFilled;
						num3 = 7;
						continue;
					case 13:
						g8O7YtTClaF93SBRbKpp.DwUTAOlWLtI(ellipse, true, g8O7YtTClaF93SBRbKpp.y1GTCWxktTY);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
					case 6:
						return result;
					case 2:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(ellipse, X1 - R, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num3 = 12;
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
			HukBJsTCJaCn0ZDeATCp.DwUTAOlWLtI(ellipse, xtag.stroke_dash_array, HukBJsTCJaCn0ZDeATCp.LEdTCFi3qja);
			num = 23;
		}
	}

	public static Path Canvas_Add_ARC(Canvas myCanvas, double X, double Y, double R, decimal startAngle, decimal endAngle, STR_Canvas_Tag xtag, bool isAngleInRadians = true)
	{
		int num = 23;
		PathFigure pathFigure = default;
		PathFigure pathFigure2 = default;
		Path result = default;
		Path path2 = default;
		Path path = default;
		Point point2 = default;
		decimal num6 = default;
		decimal num5 = default;
		ArcSegment arcSegment2 = default;
		decimal num7 = default;
		decimal num4 = default;
		bool flag = default;
		Point point = default;
		PathGeometry pathGeometry = default;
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
						if (num2 != 35)
						{
							if (num2 == 1016)
							{
								goto end_IL_0014;
							}
							goto case 18;
						}
						pathFigure = pathFigure2;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 9;
						}
						continue;
					case 12:
						result = path2;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 28;
						}
						continue;
					case 16:
						path = new Path();
						num3 = 17;
						continue;
					case 5:
						wo7WVfTblWFUuPOvuyUE.DwUTAOlWLtI(pathFigure2, point2, wo7WVfTblWFUuPOvuyUE.FVsTbWTSdUE);
						num3 = 25;
						continue;
					case 1:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(path, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 18;
						continue;
					case 17:
						McIgICTCQr4ejv106760.DwUTAOlWLtI(path, xtag.border_color, McIgICTCQr4ejv106760.pIFTCGQ9rd8);
						num3 = 10;
						continue;
					case 13:
						num6 = yGCvZAuUtPs5vcP2t8K.zioC2MpkZ4(num5);
						num3 = 14;
						continue;
					case 25:
					{
						PathFigure pathFigure3 = pathFigure2;
						PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
						CpDiXNTbPYsvgpyfwSJ1.DwUTAOlWLtI(pathSegmentCollection, arcSegment2, CpDiXNTbPYsvgpyfwSJ1.UUZTbS01eFj);
						KTZeRKTbzEO5N0TttUMm.DwUTAOlWLtI(pathFigure3, pathSegmentCollection, KTZeRKTbzEO5N0TttUMm.fBPT2AgAkga);
						num = 35;
						break;
					}
					case 19:
						num7 = yGCvZAuUtPs5vcP2t8K.zioC2MpkZ4(num4);
						num3 = 13;
						continue;
					case 15:
						num5 = yGCvZAuUtPs5vcP2t8K.zioC2MpkZ4(endAngle);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num3 = 12;
						}
						continue;
					case 18:
						path2 = path;
						num3 = 3;
						continue;
					case 3:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), path2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 21;
						}
						continue;
					case 10:
						rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(path, xtag.border_thickness, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
						num3 = 24;
						continue;
					case 21:
						num6 = endAngle;
						num3 = 26;
						continue;
					case 0:
					case 11:
						return result;
					case 6:
						num4 = startAngle;
						num = 9;
						break;
					case 22:
						if (!flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
							{
								num3 = 28;
							}
							continue;
						}
						goto case 6;
					case 14:
					case 26:
						point2 = new Point(X + R * c99quUT5cjmQFxXK2gqy.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num4, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), c99quUT5cjmQFxXK2gqy.nOPT5ELkidi), Y - R * SKdjXbT5D2wVa3TICYiP.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num4, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), SKdjXbT5D2wVa3TICYiP.YhAT5RRqc7p));
						num3 = 27;
						continue;
					case 2:
						pathFigure2 = new PathFigure();
						num3 = 5;
						continue;
					case 8:
						num7 = startAngle;
						num3 = 21;
						continue;
					case 28:
					{
						ArcSegment arcSegment = new ArcSegment();
						UXLfCaTbLhqiA6AetYHi.DwUTAOlWLtI(arcSegment, point, UXLfCaTbLhqiA6AetYHi.tk1TbXLVncA);
						sIFXdcTb6FU2o8fZ9QYG.DwUTAOlWLtI(arcSegment, new Size(R, R), sIFXdcTb6FU2o8fZ9QYG.ygbTbObOZCN);
						B4ZkPKTbQ0yYe5NaMKwW.DwUTAOlWLtI(arcSegment, SweepDirection.Counterclockwise, B4ZkPKTbQ0yYe5NaMKwW.F0UTbGnr0Pp);
						fKamNTTbJZWc7fKwsSy9.DwUTAOlWLtI(arcSegment, M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(num6, num7, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), 180m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0, fKamNTTbJZWc7fKwsSy9.aGKTbF7y65Q);
						arcSegment2 = arcSegment;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num3 = 10;
						}
						continue;
					}
					case 27:
						point = new Point(X + R * c99quUT5cjmQFxXK2gqy.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), c99quUT5cjmQFxXK2gqy.nOPT5ELkidi), Y - R * SKdjXbT5D2wVa3TICYiP.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), SKdjXbT5D2wVa3TICYiP.YhAT5RRqc7p));
						num3 = 28;
						continue;
					case 23:
						flag = isAngleInRadians;
						num3 = 22;
						continue;
					case 9:
						num5 = endAngle;
						num3 = 19;
						continue;
					case 7:
					case 20:
						num4 = yGCvZAuUtPs5vcP2t8K.zioC2MpkZ4(startAngle);
						num3 = 15;
						continue;
					case 4:
					{
						PathGeometry pathGeometry2 = new PathGeometry();
						PathFigureCollection pathFigureCollection = new PathFigureCollection();
						SeS2cAT2TmveN93nmn5K.DwUTAOlWLtI(pathFigureCollection, pathFigure, SeS2cAT2TmveN93nmn5K.U9gT2wX5L3C);
						Vg4WSMT2oZmDCO6k6qL1.DwUTAOlWLtI(pathGeometry2, pathFigureCollection, Vg4WSMT2oZmDCO6k6qL1.o6LT2Iw9PQb);
						pathGeometry = pathGeometry2;
						num3 = 16;
						continue;
					}
					case 24:
						M05OtVT2hrhNKuJgi7tg.DwUTAOlWLtI(path, pathGeometry, M05OtVT2hrhNKuJgi7tg.ploT29fPmQp);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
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

	public static Polyline Canvas_Add_Polyline(Canvas myCanvas, ArrayList point_array, bool isClosed, STR_Canvas_Tag xtag)
	{
		int num = 2;
		Polyline polyline = default;
		bool flag2 = default;
		Polyline result = default;
		PointCollection pointCollection = default;
		IEnumerator enumerator = default;
		int num5 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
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
					switch (num3)
					{
					default:
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), polyline, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 17;
						}
						continue;
					case 11:
						if (!flag2)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
							{
								num3 = 22;
							}
							continue;
						}
						goto case 3;
					case 2:
						polyline = new Polyline();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 16;
						}
						continue;
					case 10:
						g8O7YtTClaF93SBRbKpp.DwUTAOlWLtI(polyline, true, g8O7YtTClaF93SBRbKpp.y1GTCWxktTY);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 4;
						}
						continue;
					case 8:
					case 12:
						return result;
					case 7:
						HukBJsTCJaCn0ZDeATCp.DwUTAOlWLtI(polyline, xtag.stroke_dash_array, HukBJsTCJaCn0ZDeATCp.LEdTCFi3qja);
						num3 = 10;
						continue;
					case 6:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(polyline, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num = 22;
						break;
					case 5:
					case 15:
						tnZoKTT21xyyo4r3V9QG.DwUTAOlWLtI(polyline, pointCollection, tnZoKTT21xyyo4r3V9QG.TZTT2ZxhmXv);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 6;
						}
						continue;
					case 14:
						result = polyline;
						num3 = 12;
						continue;
					case 0:
						McIgICTCQr4ejv106760.DwUTAOlWLtI(polyline, xtag.border_color, McIgICTCQr4ejv106760.pIFTCGQ9rd8);
						num3 = 7;
						continue;
					case 13:
						flag2 = isClosed;
						num = 11;
						break;
					case 4:
						pointCollection = new PointCollection();
						num3 = 9;
						continue;
					case 3:
						SimkcsT2jx2OPxbhp6ab.DwUTAOlWLtI(pointCollection, wf7aoGT2HRYkPjqV4qU2.DwUTAOlWLtI(pointCollection, 0, wf7aoGT2HRYkPjqV4qU2.U99T2NRQZKI), SimkcsT2jx2OPxbhp6ab.TMcT25LaC0k);
						num3 = 15;
						continue;
					case 1:
						rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(polyline, xtag.border_thickness, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 16;
						}
						continue;
					case 9:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(point_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num4 = 4;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_028f;
										}
										goto case 0;
									}
									goto end_IL_0293;
								case 3:
									cSTR_Point = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
									{
										num4 = 1;
									}
									break;
								case 0:
								case 4:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
									{
										num4 = 0;
									}
									break;
								case 1:
									if (!flag)
									{
										num5 = 12;
										goto IL_028f;
									}
									goto case 3;
								case 2:
									{
										SimkcsT2jx2OPxbhp6ab.DwUTAOlWLtI(pointCollection, new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Point.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Point.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC)), SimkcsT2jx2OPxbhp6ab.TMcT25LaC0k);
										num4 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
										{
											num4 = 0;
										}
										break;
									}
									IL_028f:
									num4 = num5;
									break;
								}
								continue;
								end_IL_0293:
								break;
							}
						}
						finally
						{
							int num6;
							if (!(enumerator is IDisposable))
							{
								num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
								{
									num6 = 8;
								}
								goto IL_03f7;
							}
							goto IL_043f;
							IL_03f7:
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										goto IL_03f3;
									}
									break;
								case 1:
									goto end_IL_03f7;
								case 0:
									break;
								case 2:
									goto end_IL_03f7;
								}
								goto IL_043f;
								IL_03f3:
								num6 = num7;
								continue;
								end_IL_03f7:
								break;
							}
							goto end_IL_03ba;
							IL_043f:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num6 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
							{
								num6 = 0;
							}
							goto IL_03f7;
							end_IL_03ba:;
						}
						goto case 13;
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

	public static Polygon Canvas_Add_Polygon(Canvas myCanvas, ArrayList point_array, STR_Canvas_Tag xtag, bool isFilled)
	{
		int num = 7;
		Polygon polygon = default;
		Polygon result = default;
		bool flag2 = default;
		PointCollection pointCollection = default;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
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
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						McIgICTCQr4ejv106760.DwUTAOlWLtI(polygon, xtag.border_color, McIgICTCQr4ejv106760.pIFTCGQ9rd8);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 7;
						}
						continue;
					case 15:
						result = polygon;
						num3 = 4;
						continue;
					case 11:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(polygon, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 3;
						continue;
					case 5:
						HukBJsTCJaCn0ZDeATCp.DwUTAOlWLtI(polygon, xtag.stroke_dash_array, HukBJsTCJaCn0ZDeATCp.LEdTCFi3qja);
						num3 = 13;
						continue;
					case 6:
						polygon = new Polygon();
						num3 = 8;
						continue;
					case 1:
						if (flag2)
						{
							num3 = 10;
							continue;
						}
						goto case 12;
					case 12:
						g8O7YtTClaF93SBRbKpp.DwUTAOlWLtI(polygon, true, g8O7YtTClaF93SBRbKpp.y1GTCWxktTY);
						num3 = 9;
						continue;
					case 13:
						flag2 = isFilled;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						pointCollection = new PointCollection();
						num3 = 2;
						continue;
					case 7:
						xtag.is_filled = isFilled;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 8;
						}
						continue;
					case 4:
					case 14:
						return result;
					case 0:
						WEALEWT2xWZOusLuZBAw.DwUTAOlWLtI(polygon, pointCollection, WEALEWT2xWZOusLuZBAw.SosT24hZ8cm);
						num3 = 11;
						continue;
					case 8:
						break;
					case 10:
						sIsSYETBhdRohTSIHrcL.DwUTAOlWLtI(polygon, xtag.background_color, sIsSYETBhdRohTSIHrcL.afXTB9U4Awi);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 21;
						}
						continue;
					case 3:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), polygon, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 15;
						continue;
					case 2:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(point_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num4 = 3;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 != 992)
										{
											goto end_IL_027a;
										}
										goto IL_0276;
									}
									goto case 3;
								case 3:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 4;
									continue;
								case 4:
									if (!flag)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
										{
											num4 = 0;
										}
										continue;
									}
									break;
								case 2:
									break;
								case 1:
									SimkcsT2jx2OPxbhp6ab.DwUTAOlWLtI(pointCollection, new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Point.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Point.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC)), SimkcsT2jx2OPxbhp6ab.TMcT25LaC0k);
									num5 = 12;
									goto IL_0276;
								case 0:
									goto end_IL_027a;
									IL_0276:
									num4 = num5;
									continue;
								}
								cSTR_Point = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
								{
									num4 = 2;
								}
								continue;
								end_IL_027a:
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
								{
									num6 = 1;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_03b4;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
									{
										num6 = 5;
									}
									continue;
									end_IL_03b4:
									break;
								}
							}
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
			rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(polygon, xtag.border_thickness, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
			num = 22;
		}
	}

	public static Grid Canvas_Add_GridObject(Canvas myCanvas, double X1, double Y1, double xWidth, double xHeight)
	{
		int num = 4;
		Grid grid = default;
		Grid result = default;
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
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(grid, X1, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 5;
						continue;
					case 1:
					case 3:
						return result;
					case 4:
					{
						Grid grid2 = new Grid();
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(grid2, xWidth, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(grid2, xHeight, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						grid = grid2;
						num = 12;
						break;
					}
					case 2:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), grid, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(grid, Y1, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num = 2;
						break;
					case 0:
						result = grid;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 3;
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

	public static Image Canvas_Add_Image(Canvas myCanvas, string image_link, int width, int height, double X_left, double Y_top, STR_Canvas_Tag xtag)
	{
		int num = 8;
		Image image2 = default;
		Image image = default;
		Image result = default;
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
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						w0lumdTBB7ox6kBd09xx.DwUTAOlWLtI(image2, EdgeMode.Aliased, w0lumdTBB7ox6kBd09xx.ipqTBb76AIH);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num3 = 12;
						}
						continue;
					case 5:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), image2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num = 4;
						break;
					case 8:
						image = new Image();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 7;
						}
						continue;
					case 6:
						xaia1rTBum6F0sQyHmk8.DwUTAOlWLtI(image2, BitmapScalingMode.HighQuality, xaia1rTBum6F0sQyHmk8.S29TBCFnZsl);
						num = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num = 20;
						}
						break;
					case 7:
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(image, width, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 11;
						}
						continue;
					case 12:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(image2, Y_top, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num = 5;
						break;
					case 0:
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(image, height, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						num3 = 10;
						continue;
					case 4:
						result = image2;
						num3 = 3;
						continue;
					case 10:
						XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(image, new BitmapImage(new Uri(image_link, UriKind.Relative)), XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
						num3 = 9;
						continue;
					case 3:
					case 11:
						return result;
					case 9:
						HF95ffTBkHnY399OdoBV.DwUTAOlWLtI(image, Stretch.UniformToFill, HF95ffTBkHnY399OdoBV.JVhTB3M9lkn);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(image2, X_left, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 0;
						}
						continue;
					case 13:
						image2 = image;
						num3 = 6;
						continue;
					case 1:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(image, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num3 = 12;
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

	public static Image Canvas_Add_Image_Avatar(Canvas myCanvas, string image_link, int width, int height, double X_left, double Y_top, STR_Canvas_Tag xtag, string name = "")
	{
		int num = 4;
		Border border2 = default;
		RadialGradientBrush radialGradientBrush = default;
		Image image = default;
		Image image2 = default;
		Border border = default;
		TextBlock textBlock = default;
		Image result = default;
		bool flag = default;
		TextBlock textBlock2 = default;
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
						if (num2 != 52)
						{
							if (num2 == 1033)
							{
								goto end_IL_0014;
							}
							goto case 16;
						}
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(border2, height, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						num3 = 15;
						continue;
					case 40:
						fbGikNTB6lq0XW7aiRhR.DwUTAOlWLtI(border2, new Thickness(2.0), fbGikNTB6lq0XW7aiRhR.TdKTBOJNynh);
						num3 = 43;
						continue;
					case 44:
						b558YaTBc83xSOFV8HHs.DwUTAOlWLtI(radialGradientBrush, 0.5, b558YaTBc83xSOFV8HHs.dTqTBEDMiRn);
						num3 = 2;
						continue;
					case 8:
						xaia1rTBum6F0sQyHmk8.DwUTAOlWLtI(image, BitmapScalingMode.HighQuality, xaia1rTBum6F0sQyHmk8.S29TBCFnZsl);
						num3 = 10;
						continue;
					case 30:
						sFPUXpTB8Hd7r40SvP38.DwUTAOlWLtI(image2, name, sFPUXpTB8Hd7r40SvP38.hYRTBUIZbR9);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 9;
						}
						continue;
					case 32:
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(image2, width, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						num3 = 37;
						continue;
					case 7:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), border, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 26;
						continue;
					case 14:
						XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(image2, new BitmapImage(new Uri(image_link)), XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
						num3 = 27;
						continue;
					case 37:
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(image2, height, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						num3 = 14;
						continue;
					case 41:
						vF181uThYNQRIQugR2mM.DwUTAOlWLtI(textBlock, HorizontalAlignment.Center, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 13;
						}
						continue;
					case 42:
						textBlock = new TextBlock();
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 41;
						}
						continue;
					case 16:
						qbHYR2TBn5W7VHQGrbTo.DwUTAOlWLtI(radialGradientBrush, 0.5, qbHYR2TBn5W7VHQGrbTo.RTFTB0UqDeZ);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 44;
						}
						continue;
					case 34:
						hhsniBTBzwGijOH26hS4.DwUTAOlWLtI(textBlock, VerticalAlignment.Center, hhsniBTBzwGijOH26hS4.FKNTbAdE2mQ);
						num3 = 39;
						continue;
					case 5:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(image, Y_top, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num3 = 38;
						continue;
					case 22:
					case 35:
						return result;
					case 43:
						R7rFkATBJax2BUIcHnDX.DwUTAOlWLtI(border2, zZwlw1TBQIIJifcfWDcj.DwUTAOlWLtI(zZwlw1TBQIIJifcfWDcj.u0iTBGBxwIN), R7rFkATBJax2BUIcHnDX.CgeTBFdM3mL);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 23;
						}
						continue;
					case 11:
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(border2, width, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						num = 52;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num = 33;
						}
						break;
					case 12:
					{
						GradientStopCollection gradientStopCollection2 = RvZu2KTBDQvcWKjQ17sD.DwUTAOlWLtI(radialGradientBrush, RvZu2KTBDQvcWKjQ17sD.aKiTBRg5bjL);
						GradientStop gradientStop2 = new GradientStop();
						Hek44GTBYAExq808wiH9.DwUTAOlWLtI(gradientStop2, 1.0, Hek44GTBYAExq808wiH9.nERTBmFJ8xd);
						Jh1wWSTBf1VyXNHtci5t.DwUTAOlWLtI(gradientStop2, iP6j3hTBMJFLRkXFyZ6u.DwUTAOlWLtI(iP6j3hTBMJFLRkXFyZ6u.coSTBvAmjhi), Jh1wWSTBf1VyXNHtci5t.Bt7TBsbU8I9);
						VvsrNoTBaOCSrLGSeZ1A.DwUTAOlWLtI(gradientStopCollection2, gradientStop2, VvsrNoTBaOCSrLGSeZ1A.QlPTBeOaUd0);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 28;
						}
						continue;
					}
					case 15:
						jUUNAnTBLV0WrL6jd6v1.DwUTAOlWLtI(border2, new CornerRadius(14.0), jUUNAnTBLV0WrL6jd6v1.IWNTBXAmjlr);
						num3 = 40;
						continue;
					case 1:
						border = border2;
						num3 = 18;
						continue;
					case 45:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(border, X_left, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num = 17;
						break;
					case 18:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(name, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 19;
						continue;
					case 27:
						HF95ffTBkHnY399OdoBV.DwUTAOlWLtI(image2, Stretch.UniformToFill, HF95ffTBkHnY399OdoBV.JVhTB3M9lkn);
						num3 = 13;
						continue;
					case 29:
						ReagDqTbTuWXnfe0ThQ9.DwUTAOlWLtI(border, textBlock2, ReagDqTbTuWXnfe0ThQ9.T1sTbwbvu5w);
						num3 = 45;
						continue;
					case 23:
						ewpgFbTBPdF3xsYkh1hv.DwUTAOlWLtI(border2, (Brush)psO6EbTBlDTlHZg5lqWl.DwUTAOlWLtI(iZX05TTAJnLUINRDS8Fv.DwUTAOlWLtI(iZX05TTAJnLUINRDS8Fv.FwUTAFnIIt8), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997A1DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), psO6EbTBlDTlHZg5lqWl.i1lTBWp5TFo), ewpgFbTBPdF3xsYkh1hv.dsNTBSsZtf0);
						num3 = 33;
						continue;
					case 38:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(myCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), image, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num = 20;
						break;
					case 33:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(border2, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 49;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 1;
						}
						continue;
					case 13:
						NSn2qsTC2lIIRS68WYni.DwUTAOlWLtI(image2, xtag, NSn2qsTC2lIIRS68WYni.IQ8TCK1yIIy);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 2;
						}
						continue;
					case 20:
						result = image;
						num3 = 22;
						continue;
					case 6:
						LvDSaVTBpABTMMHh53k4.DwUTAOlWLtI(radialGradientBrush, new Point(0.5, 0.5), LvDSaVTBpABTMMHh53k4.oxeTBVj93Pr);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
						{
							num3 = 16;
						}
						continue;
					case 36:
						border2 = new Border();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 11;
						}
						continue;
					case 9:
						image = image2;
						num3 = 8;
						continue;
					case 39:
						Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(textBlock, (double)height / 2.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
						num = 25;
						break;
					case 31:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(textBlock, Helper_Func.Get_Avatar_Name(name), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 21;
						continue;
					case 24:
						Rvnbb3TBg2QDJ0D5uUTt.DwUTAOlWLtI(image2, radialGradientBrush, Rvnbb3TBg2QDJ0D5uUTt.OpkTBdB5UqX);
						num3 = 30;
						continue;
					case 10:
						w0lumdTBB7ox6kBd09xx.DwUTAOlWLtI(image, EdgeMode.Aliased, w0lumdTBB7ox6kBd09xx.ipqTBb76AIH);
						num3 = 36;
						continue;
					case 2:
					{
						GradientStopCollection gradientStopCollection = RvZu2KTBDQvcWKjQ17sD.DwUTAOlWLtI(radialGradientBrush, RvZu2KTBDQvcWKjQ17sD.aKiTBRg5bjL);
						GradientStop gradientStop = new GradientStop();
						Hek44GTBYAExq808wiH9.DwUTAOlWLtI(gradientStop, 0.99, Hek44GTBYAExq808wiH9.nERTBmFJ8xd);
						Jh1wWSTBf1VyXNHtci5t.DwUTAOlWLtI(gradientStop, P6it08TBtH8kr2ofJTVT.DwUTAOlWLtI(P6it08TBtH8kr2ofJTVT.EdeTBqgae6r), Jh1wWSTBf1VyXNHtci5t.Bt7TBsbU8I9);
						VvsrNoTBaOCSrLGSeZ1A.DwUTAOlWLtI(gradientStopCollection, gradientStop, VvsrNoTBaOCSrLGSeZ1A.QlPTBeOaUd0);
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 12;
						}
						continue;
					}
					case 25:
						aO4VG1TCplY3fHdYR40W.DwUTAOlWLtI(textBlock, tNjZiHThcKOBeeV4PbG7.DwUTAOlWLtI(tNjZiHThcKOBeeV4PbG7.BpIThEV3Xvi), aO4VG1TCplY3fHdYR40W.Xl3TCV5swep);
						num3 = 31;
						continue;
					case 3:
						JxD9biTB2iRjENomj7hm.DwUTAOlWLtI(radialGradientBrush, new Point(0.5, 0.5), JxD9biTB2iRjENomj7hm.SQSTBKN63o8);
						num = 6;
						break;
					case 28:
						image2 = new Image();
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 51;
						}
						continue;
					case 26:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(image, X_left, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num = 5;
						break;
					case 0:
						textBlock2 = textBlock;
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 29;
						}
						continue;
					case 21:
						V4mKXuThQtmONJwBORYX.DwUTAOlWLtI(textBlock, (Brush)psO6EbTBlDTlHZg5lqWl.DwUTAOlWLtI(iZX05TTAJnLUINRDS8Fv.DwUTAOlWLtI(iZX05TTAJnLUINRDS8Fv.FwUTAFnIIt8), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x313788D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), psO6EbTBlDTlHZg5lqWl.i1lTBWp5TFo), V4mKXuThQtmONJwBORYX.OmKThG6usbE);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						radialGradientBrush = new RadialGradientBrush();
						num3 = 3;
						continue;
					case 17:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(border, Y_top, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num = 7;
						break;
					case 19:
						if (flag)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num3 = 42;
							}
							continue;
						}
						goto case 45;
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

	public static void Canvas_ChangeColor(object item, STR_Canvas_Tag xTag)
	{
		int num = 3;
		bool flag2 = default;
		bool is_filled = default;
		Type type2 = default;
		bool flag = default;
		Type type = default;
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
							goto case 6;
						}
						if (flag2)
						{
							num3 = 22;
							continue;
						}
						goto case 12;
					case 19:
						if (flag2)
						{
							num3 = 6;
							continue;
						}
						return;
					case 20:
						is_filled = xTag.is_filled;
						num3 = 4;
						continue;
					case 6:
						type2 = JLKuVbTyDVlXXDkE4Am4.DwUTAOlWLtI(item, JLKuVbTyDVlXXDkE4Am4.PlYTyR5oPLu);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 15:
						flag = rBGwCwTbhUeTaBtUnFpM.DwUTAOlWLtI(type2, kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(Border).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), rBGwCwTbhUeTaBtUnFpM.dlfTb91e97Q);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 20;
						}
						continue;
					case 12:
						flag2 = rBGwCwTbhUeTaBtUnFpM.DwUTAOlWLtI(type, kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(FrameworkElement).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), rBGwCwTbhUeTaBtUnFpM.dlfTb91e97Q);
						num = 19;
						break;
					case 1:
						if (!flag)
						{
							num3 = 10;
							continue;
						}
						goto case 17;
					case 10:
						return;
					case 9:
						GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(item, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953D685 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), new object[1] { xTag.border_color }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
						num3 = 11;
						continue;
					case 7:
						V4mKXuThQtmONJwBORYX.DwUTAOlWLtI((TextBlock)item, xTag.border_color, V4mKXuThQtmONJwBORYX.OmKThG6usbE);
						num3 = 13;
						continue;
					case 13:
						return;
					case 17:
						ewpgFbTBPdF3xsYkh1hv.DwUTAOlWLtI((Border)item, xTag.background_color, ewpgFbTBPdF3xsYkh1hv.dsNTBSsZtf0);
						num3 = 23;
						continue;
					case 21:
						if (flag2)
						{
							num3 = 9;
							continue;
						}
						goto case 18;
					case 16:
						return;
					case 2:
						flag2 = rBGwCwTbhUeTaBtUnFpM.DwUTAOlWLtI(type, kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(Shape).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), rBGwCwTbhUeTaBtUnFpM.dlfTb91e97Q);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(item, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E64A58 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), new object[1] { xTag.background_color }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 2;
						}
						continue;
					case 22:
						ewpgFbTBPdF3xsYkh1hv.DwUTAOlWLtI((Border)item, xTag.background_color, ewpgFbTBPdF3xsYkh1hv.dsNTBSsZtf0);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 11;
						}
						continue;
					case 11:
						GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(item, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B93CBA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), new object[1] { xTag.stroke_dash_array }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
						num3 = 20;
						continue;
					case 14:
						if (flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
							{
								num3 = 29;
							}
							continue;
						}
						goto case 15;
					case 0:
						flag = rBGwCwTbhUeTaBtUnFpM.DwUTAOlWLtI(type2, kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(TextBlock).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), rBGwCwTbhUeTaBtUnFpM.dlfTb91e97Q);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 14;
						}
						continue;
					case 8:
						return;
					case 23:
						return;
					case 3:
						type = MZE3PkTbolWKb9C5ffld.DwUTAOlWLtI(JLKuVbTyDVlXXDkE4Am4.DwUTAOlWLtI(item, JLKuVbTyDVlXXDkE4Am4.PlYTyR5oPLu), MZE3PkTbolWKb9C5ffld.P8OTbIVVNYc);
						num3 = 2;
						continue;
					case 18:
						flag2 = rBGwCwTbhUeTaBtUnFpM.DwUTAOlWLtI(type, kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(Decorator).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), rBGwCwTbhUeTaBtUnFpM.dlfTb91e97Q);
						num = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num = 30;
						}
						break;
					case 4:
						if (!is_filled)
						{
							return;
						}
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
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
		}
	}

	internal static bool mYWlerw75dfUfuyC0v4s()
	{
		return svdsm4w7jT9xWxdVrre5 == null;
	}

	internal static clsCanvas_v2 oZ2U0Sw7HqfQx0ucZsno()
	{
		return svdsm4w7jT9xWxdVrre5;
	}
}
