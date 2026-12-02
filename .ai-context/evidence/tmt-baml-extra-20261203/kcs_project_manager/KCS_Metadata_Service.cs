using System;
using System.Collections.Generic;
using System.Linq;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_project_manager;

public class KCS_Metadata_Service
{
	private static string _file_name;

	private static string file_ARC;

	private static kcs_common.clsSYS_TYPE.cSTR_GetKhungTen_Config KhungTen_Data;

	private static int DrawScale_Plan;

	private static string layer_Axis_ARC;

	private static string layer_Column_ARC;

	private static string layer_Wall_ARC;

	private static string layer_Door_ARC;

	private static List<kcs_common.clsSYS_TYPE.cSTR_Grid> grid_system;

	private static List<kcs_common.clsSYS_TYPE.cSTR_Story_byLevel> story_data;

	private static List<clsSYS_TYPE.cSTR_PlanARC_Info> planARC_data;

	private static List<clsSYS_TYPE.cSTR_PlanSTR_Info> planSTR_data;

	private static List<kcs_common.clsSYS_TYPE.cSTR_Model_Column> column_data;

	private static List<kcs_common.clsSYS_TYPE.cSTR_Model_Beam> beam_data;

	private static List<kcs_common.clsSYS_TYPE.cSTR_Model_Slab> slab_data;

	private static List<kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall> brickwall_data;

	private static List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment> arealoadset_data;

	private static List<kcs_common.clsSYS_TYPE.cSTR_LoadCase> loadcase;

	private static List<kcs_common.clsSYS_TYPE.cSTR_LoadCombo> loadcombo;

	private static List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define> arealoadset_define;

	private static List<clsSYS_TYPE.cSTR_Group_Info> column_groups;

	private static List<clsSYS_TYPE.cSTR_Group_Info> beam_groups;

	private static string Tablename_fileARC;

	private static string Tablename_KhungTen;

	private static string Tablename_Drawscale_Plan;

	private static string Tablename_Layer_Axis_ARC;

	private static string Tablename_Layer_Column_ARC;

	private static string Tablename_Layer_Wall_ARC;

	private static string Tablename_Layer_Door_ARC;

	private static string Tablename_GridSystem;

	private static string Tablename_StoryData;

	private static string Tablename_PlanArcData;

	private static string Tablename_PlanStrData;

	private static string Tablename_ColumnData;

	private static string Tablename_ColumnGroup;

	private static string Tablename_BeamData;

	private static string Tablename_BeamGroup;

	private static string Tablename_SlabData;

	private static string Tablename_BrickWallData;

	private static string Tablename_AreaLoadSetAssigmentData;

	private static string Tablename_LoadCaseDefine;

	private static string Tablename_LoadComboDefine;

	private static string Tablename_AreaLoadSetDefine;

	internal static KCS_Metadata_Service UNoM63w86fsTnX1jMHi8;

	public static string file_name
	{
		get
		{
			int num = 1;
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
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 2:
						return result;
					case 1:
						result = _file_name;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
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
					_file_name = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
					{
						num2 = 5;
					}
				}
			}
		}
	}

	static KCS_Metadata_Service()
	{
		int num = 2;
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
						if (num2 != 44)
						{
							if (num2 == 1025)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						Tablename_BrickWallData = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31331B89 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 21;
						}
						continue;
					case 14:
						Tablename_AreaLoadSetAssigmentData = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3136107A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num3 = 3;
						}
						continue;
					case 22:
						Tablename_BeamData = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1A2BEB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
						{
							num3 = 24;
						}
						continue;
					case 23:
						beam_data = new List<kcs_common.clsSYS_TYPE.cSTR_Model_Beam>();
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 37;
						}
						continue;
					case 18:
						brickwall_data = new List<kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall>();
						num3 = 37;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 17;
						}
						continue;
					case 5:
						column_data = new List<kcs_common.clsSYS_TYPE.cSTR_Model_Column>();
						num3 = 23;
						continue;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 6;
						continue;
					case 25:
						Tablename_AreaLoadSetDefine = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2996377B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 11;
						}
						continue;
					case 19:
						grid_system = new List<kcs_common.clsSYS_TYPE.cSTR_Grid>();
						num = 9;
						break;
					case 4:
						arealoadset_define = new List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define>();
						num3 = 15;
						continue;
					case 15:
						column_groups = new List<clsSYS_TYPE.cSTR_Group_Info>();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
						{
							num3 = 27;
						}
						continue;
					case 26:
						loadcombo = new List<kcs_common.clsSYS_TYPE.cSTR_LoadCombo>();
						num3 = 4;
						continue;
					case 9:
						story_data = new List<kcs_common.clsSYS_TYPE.cSTR_Story_byLevel>();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 33;
						}
						continue;
					case 32:
						Tablename_LoadComboDefine = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA1D915 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 25;
						}
						continue;
					case 12:
						Tablename_BeamGroup = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F6946C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
						num3 = 31;
						continue;
					case 0:
						beam_groups = new List<clsSYS_TYPE.cSTR_Group_Info>();
						num3 = 21;
						continue;
					case 20:
						Tablename_Layer_Column_ARC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABB7029 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
						num3 = 11;
						continue;
					case 10:
						Tablename_PlanStrData = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1A2BB5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 29;
						}
						continue;
					case 34:
						Tablename_Drawscale_Plan = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1449DF5A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 29;
						}
						continue;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 39;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
						{
							num3 = 1;
						}
						continue;
					case 33:
						planARC_data = new List<clsSYS_TYPE.cSTR_PlanARC_Info>();
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 36;
						}
						continue;
					case 27:
						Tablename_GridSystem = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BB29D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 30;
						continue;
					case 3:
						Tablename_LoadCaseDefine = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x871F7D0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
						{
							num3 = 32;
						}
						continue;
					case 17:
						Tablename_PlanArcData = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F6ABE8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
						num3 = 10;
						continue;
					case 36:
						planSTR_data = new List<clsSYS_TYPE.cSTR_PlanSTR_Info>();
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 26;
						}
						continue;
					case 21:
						Tablename_fileARC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9A06A9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 13;
						}
						continue;
					case 8:
						loadcase = new List<kcs_common.clsSYS_TYPE.cSTR_LoadCase>();
						num3 = 26;
						continue;
					case 30:
						Tablename_StoryData = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA1E7E5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 17;
						}
						continue;
					case 7:
						Tablename_Layer_Axis_ARC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6889CD9A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 20;
						continue;
					case 37:
						arealoadset_data = new List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment>();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 42;
						}
						continue;
					case 11:
						Tablename_Layer_Wall_ARC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDACC38 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 28;
						continue;
					case 24:
						Tablename_ColumnGroup = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E7D236 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						num3 = 22;
						continue;
					case 29:
						Tablename_ColumnData = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359D62D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						num3 = 24;
						continue;
					case 35:
						slab_data = new List<kcs_common.clsSYS_TYPE.cSTR_Model_Slab>();
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 32;
						}
						continue;
					case 16:
						return;
					case 13:
						Tablename_KhungTen = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE3D6AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de);
						num3 = 34;
						continue;
					case 31:
						Tablename_SlabData = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEB5B28 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num = 44;
						break;
					case 28:
						Tablename_Layer_Door_ARC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E12FDD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 26;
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

	public KCS_Metadata_Service()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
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

	private static void Ypes4jPqeR()
	{
		int num = 7;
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
							goto case 5;
						}
						loadcombo = new List<kcs_common.clsSYS_TYPE.cSTR_LoadCombo>();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						KhungTen_Data = new kcs_common.clsSYS_TYPE.cSTR_GetKhungTen_Config();
						num3 = 9;
						continue;
					case 14:
						loadcase = new List<kcs_common.clsSYS_TYPE.cSTR_LoadCase>();
						num = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num = 2;
						}
						break;
					case 8:
						arealoadset_data = new List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment>();
						num3 = 14;
						continue;
					case 3:
						beam_groups = new List<clsSYS_TYPE.cSTR_Group_Info>();
						num3 = 12;
						continue;
					case 12:
						return;
					case 15:
						beam_data = new List<kcs_common.clsSYS_TYPE.cSTR_Model_Beam>();
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						arealoadset_define = new List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define>();
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						column_groups = new List<clsSYS_TYPE.cSTR_Group_Info>();
						num3 = 3;
						continue;
					case 5:
						planSTR_data = new List<clsSYS_TYPE.cSTR_PlanSTR_Info>();
						num3 = 10;
						continue;
					case 2:
						planARC_data = new List<clsSYS_TYPE.cSTR_PlanARC_Info>();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num3 = 20;
						}
						continue;
					case 7:
						file_ARC = "";
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 6;
						}
						continue;
					case 13:
						brickwall_data = new List<kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall>();
						num3 = 8;
						continue;
					case 0:
						slab_data = new List<kcs_common.clsSYS_TYPE.cSTR_Model_Slab>();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 13;
						}
						continue;
					case 11:
						story_data = new List<kcs_common.clsSYS_TYPE.cSTR_Story_byLevel>();
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 2;
						}
						continue;
					case 9:
						grid_system = new List<kcs_common.clsSYS_TYPE.cSTR_Grid>();
						num3 = 11;
						continue;
					case 10:
						column_data = new List<kcs_common.clsSYS_TYPE.cSTR_Model_Column>();
						num = 15;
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

	public static string Get_fileARC_name(string _data_file = "")
	{
		int num = 3;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						if (flag)
						{
							num3 = 5;
							continue;
						}
						goto case 0;
					case 4:
						result = file_ARC;
						num3 = 2;
						continue;
					case 1:
					case 2:
						return result;
					case 0:
						ncrs7ekFWb();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						_file_name = _data_file;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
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
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 8;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
			{
				num = 12;
			}
		}
	}

	public static void Save_fileARC_name(string _fileARC_name, string _data_file = "")
	{
		int num = 1;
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
						if (num2 == 12)
						{
							return;
						}
						goto IL_003f;
					case 3:
						_file_name = _data_file;
						num3 = 5;
						continue;
					case 4:
						goto end_IL_0010;
					case 0:
						if (flag)
						{
							num3 = 3;
							continue;
						}
						goto case 5;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						ncrs7ekFWb();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 11;
						}
						continue;
					case 2:
						break;
					}
					goto IL_00de;
					IL_003f:
					if (num2 == 993)
					{
						break;
					}
					goto IL_00de;
					IL_00de:
					file_ARC = _fileARC_name;
					num3 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
					{
						num3 = 2;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			Save();
			num = 12;
		}
	}

	public static kcs_common.clsSYS_TYPE.cSTR_GetKhungTen_Config Get_KhungTen_Data(string _data_file = "")
	{
		int num = 2;
		bool flag = default;
		kcs_common.clsSYS_TYPE.cSTR_GetKhungTen_Config khungTen_Data = default;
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
						if (!flag)
						{
							num3 = 3;
							continue;
						}
						goto case 6;
					case 0:
					case 3:
						ncrs7ekFWb();
						num3 = 4;
						continue;
					case 4:
						khungTen_Data = KhungTen_Data;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
						break;
					case 6:
						_file_name = _data_file;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
					case 5:
						return khungTen_Data;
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
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 13;
		}
	}

	public static void Save_KhungTen_Data(kcs_common.clsSYS_TYPE.cSTR_GetKhungTen_Config _khungten_data, string _data_file = "")
	{
		int num = 4;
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
							goto end_IL_0014;
						}
						goto IL_0052;
					case 2:
						break;
					case 1:
						KhungTen_Data = _khungten_data;
						num3 = 5;
						continue;
					case 5:
						Save();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						return;
					case 3:
						{
							if (flag)
							{
								num3 = 2;
								continue;
							}
							goto IL_0052;
						}
						IL_0052:
						ncrs7ekFWb();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 9;
						}
						continue;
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
			_file_name = _data_file;
			num = 12;
		}
	}

	public static int Get_DrawScale_Plan(string _data_file = "")
	{
		int num = 4;
		int drawScale_Plan = default;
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
						drawScale_Plan = DrawScale_Plan;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						break;
					case 4:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						_file_name = _data_file;
						num3 = 5;
						continue;
					case 1:
					case 2:
						return drawScale_Plan;
					case 3:
						if (flag)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
							{
								num3 = 0;
							}
							continue;
						}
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
			ncrs7ekFWb();
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
			{
				num = 3;
			}
		}
	}

	public static void Save_DrawScale_Plan(int _DrawScale_Plan, string _data_file = "")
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
					case 0:
						Save();
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
						if (flag)
						{
							goto end_IL_0010;
						}
						goto case 1;
					case 1:
						ncrs7ekFWb();
						num3 = 2;
						continue;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 4;
						continue;
					case 3:
						return;
					case 2:
						DrawScale_Plan = _DrawScale_Plan;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 0;
						}
						continue;
					}
					switch (num2)
					{
					case 993:
						break;
					default:
						return;
					case 12:
						_file_name = _data_file;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 1;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 12;
		}
	}

	public static string Get_Layer_Axis_ARC(string _data_file = "")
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
					switch (num3)
					{
					default:
						switch (num2)
						{
						case 993:
							break;
						case 12:
							goto IL_0052;
						default:
							goto end_IL_0010;
						}
						break;
					case 0:
						goto end_IL_0010;
					case 1:
					case 5:
						return result;
					case 3:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						goto end_IL_0010;
					case 4:
						{
							_file_name = _data_file;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num3 = 12;
							}
							continue;
						}
						IL_0052:
						result = layer_Axis_ARC;
						num3 = 5;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			ncrs7ekFWb();
			num = 12;
		}
	}

	public static void Save_Layer_Axis_ARC(string _Layer_Axis_ARC, string _data_file = "")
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
					default:
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						return;
					case 2:
						ncrs7ekFWb();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						layer_Axis_ARC = _Layer_Axis_ARC;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						_file_name = _data_file;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 2;
						}
						continue;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 4;
						continue;
					case 4:
						if (flag)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 2;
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
			Save();
			num = 12;
		}
	}

	public static string Get_Layer_Column_ARC(string _data_file = "")
	{
		int num = 5;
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
					switch (num3)
					{
					default:
						switch (num2)
						{
						case 994:
							break;
						default:
							goto end_IL_0010;
						case 13:
							goto IL_00f8;
						}
						break;
					case 2:
					case 6:
						return result;
					case 4:
						if (!flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 0:
					case 3:
						goto end_IL_0010;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 4;
						continue;
					case 1:
						{
							_file_name = _data_file;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
							{
								num3 = 3;
							}
							continue;
						}
						IL_00f8:
						result = layer_Column_ARC;
						num3 = 6;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			ncrs7ekFWb();
			num = 13;
		}
	}

	public static void Save_Layer_Column_ARC(string _Layer, string _data_file = "")
	{
		int num = 3;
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
							goto case 3;
						}
						layer_Column_ARC = _Layer;
						num3 = 4;
						continue;
					case 1:
						_file_name = _data_file;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
						if (flag)
						{
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						break;
					case 5:
						return;
					case 0:
						break;
					case 4:
						Save();
						num3 = 5;
						continue;
					case 3:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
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
			ncrs7ekFWb();
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
			{
				num = 2;
			}
		}
	}

	public static string Get_Layer_Wall_ARC(string _data_file = "")
	{
		int num = 6;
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
						result = layer_Wall_ARC;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						if (!flag)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 4;
					case 0:
					case 1:
						return result;
					case 6:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 5;
						continue;
					case 4:
						_file_name = _data_file;
						num3 = 2;
						continue;
					case 2:
					case 3:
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
			ncrs7ekFWb();
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
			{
				num = 0;
			}
		}
	}

	public static void Save_Layer_Wall_ARC(string _Layer, string _data_file = "")
	{
		int num = 6;
		bool flag = default;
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
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 0:
					case 1:
						ncrs7ekFWb();
						num3 = 5;
						continue;
					case 6:
						goto end_IL_0010;
					case 2:
						Save();
						num3 = 4;
						continue;
					case 5:
						layer_Wall_ARC = _Layer;
						num3 = 2;
						continue;
					case 3:
						break;
					case 4:
						return;
					}
					_file_name = _data_file;
					num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
					{
						num3 = 5;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			while (num2 == 994);
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 13;
		}
	}

	public static string Get_Layer_Door_ARC(string _data_file = "")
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
							goto IL_0043;
						}
						goto case 6;
					case 3:
						goto end_IL_0010;
					case 4:
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						goto end_IL_0010;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 4;
						continue;
					case 6:
						ncrs7ekFWb();
						num3 = 2;
						continue;
					case 2:
						result = layer_Door_ARC;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0116;
					IL_0043:
					if (num2 == 994)
					{
						break;
					}
					goto IL_0116;
					IL_0116:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			_file_name = _data_file;
			num = 13;
		}
	}

	public static void Save_Layer_Door_ARC(string _Layer, string _data_file = "")
	{
		int num = 3;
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
					case 0:
						_file_name = _data_file;
						num3 = 5;
						continue;
					case 5:
						goto end_IL_0010;
					case 1:
						return;
					case 2:
						if (flag)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto end_IL_0010;
					case 3:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						Save();
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 1;
						}
						continue;
					}
					switch (num2)
					{
					case 993:
						break;
					default:
						return;
					case 12:
						layer_Door_ARC = _Layer;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 3;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			ncrs7ekFWb();
			num = 12;
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Grid> Get_GridSystem(string _data_file = "")
	{
		int num = 2;
		bool flag = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Grid> result = default;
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
							goto case 4;
						}
						goto case 3;
					case 0:
						_file_name = _data_file;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						break;
					case 1:
						if (flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 4;
					case 4:
						ncrs7ekFWb();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 10;
						}
						continue;
					case 3:
						return result;
					case 2:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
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
			result = grid_system;
			num = 12;
		}
	}

	public static void Save_GridSystem(List<kcs_common.clsSYS_TYPE.cSTR_Grid> _GridSystem, string _data_file = "")
	{
		int num = 4;
		bool flag = default;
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
							Save();
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto end_IL_0014;
					case 2:
						_file_name = _data_file;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto case 0;
					case 1:
						return;
					case 0:
						ncrs7ekFWb();
						num3 = 5;
						continue;
					case 5:
						break;
					case 4:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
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
			while (num2 == 993);
			grid_system = _GridSystem;
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
			{
				num = 12;
			}
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Story_byLevel> Get_StoryData(string _data_file = "")
	{
		int num = 1;
		bool flag = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byLevel> result = default;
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
						goto case 5;
					case 0:
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto case 4;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						break;
					case 4:
						ncrs7ekFWb();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						_file_name = _data_file;
						num3 = 4;
						continue;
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
			result = story_data;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
			{
				num = 0;
			}
		}
	}

	public static void Save_StoryData(List<kcs_common.clsSYS_TYPE.cSTR_Story_byLevel> _StoryData, string _data_file = "")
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
						if (num2 != 13)
						{
							goto end_IL_0014;
						}
						goto case 5;
					case 0:
						return;
					case 4:
						story_data = _StoryData;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						Save();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						if (!flag)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num3 = 5;
							}
							continue;
						}
						break;
					case 5:
						ncrs7ekFWb();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						break;
					case 2:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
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
				if (num2 != 994)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			_file_name = _data_file;
			num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
			{
				num = 13;
			}
		}
	}

	public static List<clsSYS_TYPE.cSTR_PlanARC_Info> Get_PlanArcData(string _data_file = "")
	{
		int num = 4;
		bool flag = default;
		List<clsSYS_TYPE.cSTR_PlanARC_Info> result = default;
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
						if (flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 2;
					case 2:
						ncrs7ekFWb();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
					case 5:
						return result;
					case 4:
						break;
					case 1:
						_file_name = _data_file;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						result = planARC_data;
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
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 12;
		}
	}

	public static void Save_PlanArcData(List<clsSYS_TYPE.cSTR_PlanARC_Info> _PlanArcData, string _data_file = "")
	{
		int num = 6;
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
						if (num2 != 13)
						{
							goto end_IL_0014;
						}
						goto case 1;
					case 2:
						planARC_data = _PlanArcData;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						if (!flag)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						break;
					case 1:
						ncrs7ekFWb();
						num3 = 2;
						continue;
					case 6:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 5;
						continue;
					case 0:
						break;
					case 4:
						Save();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						return;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 994)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			_file_name = _data_file;
			num = 13;
		}
	}

	public static List<clsSYS_TYPE.cSTR_PlanSTR_Info> Get_PlanStrData(string _data_file = "")
	{
		int num = 6;
		bool flag = default;
		List<clsSYS_TYPE.cSTR_PlanSTR_Info> result = default;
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
							goto case 2;
						}
						if (!flag)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num3 = 5;
							}
							continue;
						}
						break;
					case 2:
					case 3:
						return result;
					case 0:
						result = planSTR_data;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 13;
						}
						continue;
					case 4:
					case 5:
						ncrs7ekFWb();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						goto end_IL_0010;
					case 1:
						break;
					}
					_file_name = _data_file;
					num3 = 4;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 13;
		}
	}

	public static void Save_PlanStrData(List<clsSYS_TYPE.cSTR_PlanSTR_Info> _PlanStrData, string _data_file = "")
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
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 5;
					case 5:
						ncrs7ekFWb();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						_file_name = _data_file;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 5;
						}
						continue;
					case 1:
						planSTR_data = _PlanStrData;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						Save();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						return;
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
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 12;
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Model_Column> Get_ColumnData(string _data_file = "")
	{
		int num = 1;
		List<kcs_common.clsSYS_TYPE.cSTR_Model_Column> result = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						result = column_data;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 12;
						}
						continue;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
					case 3:
						return result;
					case 0:
						if (!flag)
						{
							num = 4;
							break;
						}
						goto case 6;
					case 6:
						_file_name = _data_file;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 5;
						}
						continue;
					case 4:
					case 5:
						ncrs7ekFWb();
						num = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num = 2;
						}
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

	public static void Save_ColumnData(List<kcs_common.clsSYS_TYPE.cSTR_Model_Column> _ColumnData, string _data_file = "")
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
					default:
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						return;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 4;
						continue;
					case 1:
						break;
					case 0:
						column_data = _ColumnData;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						_file_name = _data_file;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto case 3;
					case 3:
						ncrs7ekFWb();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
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
			Save();
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
			{
				num = 2;
			}
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Model_Beam> Get_BeamData(string _data_file = "")
	{
		int num = 1;
		List<kcs_common.clsSYS_TYPE.cSTR_Model_Beam> result = default;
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
						if (num2 == 12)
						{
							result = beam_data;
							num3 = 4;
							continue;
						}
						goto IL_003f;
					case 5:
						_file_name = _data_file;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						goto end_IL_0010;
					case 0:
						if (flag)
						{
							num3 = 5;
							continue;
						}
						goto end_IL_0010;
					case 3:
					case 4:
						break;
					}
					goto IL_0103;
					IL_003f:
					if (num2 == 993)
					{
						break;
					}
					goto IL_0103;
					IL_0103:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			ncrs7ekFWb();
			num = 12;
		}
	}

	public static void Save_BeamData(List<kcs_common.clsSYS_TYPE.cSTR_Model_Beam> _BeamData, string _data_file = "")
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
					default:
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						goto case 0;
					case 3:
						_file_name = _data_file;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 0;
						}
						break;
					case 4:
						if (!flag)
						{
							goto end_IL_0010;
						}
						goto case 3;
					case 2:
						Save();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 1;
						}
						break;
					case 0:
						ncrs7ekFWb();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 6;
						}
						break;
					case 6:
						beam_data = _BeamData;
						num3 = 2;
						break;
					case 1:
						return;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 4;
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 13;
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Model_Slab> Get_SlabData(string _data_file = "")
	{
		int num = 1;
		List<kcs_common.clsSYS_TYPE.cSTR_Model_Slab> result = default;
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
							goto case 2;
						}
						_file_name = _data_file;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						ncrs7ekFWb();
						num = 3;
						break;
					case 2:
					case 5:
						return result;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						if (flag)
						{
							num = 12;
							break;
						}
						goto case 4;
					case 3:
						result = slab_data;
						num3 = 5;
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

	public static void Save_SlabData(List<kcs_common.clsSYS_TYPE.cSTR_Model_Slab> _SlabData, string _data_file = "")
	{
		int num = 1;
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
					case 3:
						goto end_IL_0010;
					case 0:
						if (flag)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto end_IL_0010;
					case 4:
						_file_name = _data_file;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 3;
						}
						continue;
					case 5:
						return;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						Save();
						num3 = 5;
						continue;
					}
					switch (num2)
					{
					case 993:
						break;
					default:
						return;
					case 12:
						slab_data = _SlabData;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 0;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			ncrs7ekFWb();
			num = 12;
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall> Get_BrickWallData(string _data_file = "")
	{
		int num = 4;
		bool flag = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall> result = default;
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
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
							{
								num3 = 11;
							}
							continue;
						}
						goto case 2;
					case 3:
					case 5:
						return result;
					case 4:
						break;
					case 0:
						_file_name = _data_file;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						ncrs7ekFWb();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 12;
						}
						continue;
					case 1:
						result = brickwall_data;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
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
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 12;
		}
	}

	public static void Save_BrickData(List<kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall> _BrickWallData, string _data_file = "")
	{
		int num = 3;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						goto case 1;
					case 5:
						break;
					case 0:
						brickwall_data = _BrickWallData;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
						{
							num3 = 13;
						}
						continue;
					case 1:
						ncrs7ekFWb();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						return;
					case 4:
						Save();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						if (!flag)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num3 = 1;
							}
							continue;
						}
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
			_file_name = _data_file;
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
			{
				num = 13;
			}
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment> Get_AreaLoadSetAssignmentData(string _data_file = "")
	{
		int num = 4;
		List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment> result = default;
		bool flag = default;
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
						goto case 0;
					case 0:
						return result;
					case 1:
						ncrs7ekFWb();
						num3 = 2;
						continue;
					case 5:
						_file_name = _data_file;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
						break;
					case 3:
						if (flag)
						{
							num3 = 5;
							continue;
						}
						goto case 1;
					case 4:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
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
			while (num2 == 993);
			result = arealoadset_data;
			num = 12;
		}
	}

	public static void Save_AreaLoadSetAssignmentData(List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment> _saveData, string _data_file = "")
	{
		int num = 4;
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
							num3 = 3;
							continue;
						}
						goto case 2;
					case 3:
						_file_name = _data_file;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 9;
						}
						continue;
					case 5:
						Save();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						return;
					case 4:
						break;
					case 2:
						ncrs7ekFWb();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						arealoadset_data = _saveData;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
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
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
			{
				num = 2;
			}
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define> Get_AreaLoadSetDefineData(string _data_file = "")
	{
		int num = 1;
		List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define> result = default;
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
						goto IL_00d2;
					case 2:
					case 4:
						return result;
					case 3:
						result = arealoadset_define;
						num3 = 4;
						continue;
					case 0:
						if (flag)
						{
							num3 = 5;
							continue;
						}
						goto IL_00d2;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 7;
						}
						continue;
					case 5:
						{
							_file_name = _data_file;
							num = 12;
							break;
						}
						IL_00d2:
						ncrs7ekFWb();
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

	public static void Save_AreaLoadSetDefineData(List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define> _saveData, string _data_file = "")
	{
		int num = 1;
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
						arealoadset_define = _saveData;
						num3 = 5;
						continue;
					case 0:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						break;
					case 2:
						break;
					case 1:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						Save();
						num3 = 3;
						continue;
					case 4:
						_file_name = _data_file;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 11;
						}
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
			ncrs7ekFWb();
			num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
			{
				num = 12;
			}
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_LoadCase> Get_LoadCaseData(string _data_file = "")
	{
		int num = 3;
		bool flag = default;
		List<kcs_common.clsSYS_TYPE.cSTR_LoadCase> result = default;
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
						_file_name = _data_file;
						num3 = 5;
						continue;
					case 3:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						result = loadcase;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
					case 1:
						return result;
					case 2:
						if (!flag)
						{
							break;
						}
						goto end_IL_0010;
					case 5:
						break;
					}
					ncrs7ekFWb();
					num3 = 4;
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

	public static void Save_LoadCaseData(List<kcs_common.clsSYS_TYPE.cSTR_LoadCase> _saveData, string _data_file = "")
	{
		int num = 2;
		bool flag = default;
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
						goto IL_009d;
					case 1:
						if (flag)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto IL_009d;
					case 3:
						break;
					case 5:
						return;
					case 4:
						Save();
						num3 = 5;
						continue;
					case 0:
						loadcase = _saveData;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 11;
						}
						continue;
					case 2:
						{
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
							{
								num3 = 1;
							}
							continue;
						}
						IL_009d:
						ncrs7ekFWb();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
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
			_file_name = _data_file;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
			{
				num = 7;
			}
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_LoadCombo> Get_LoadComboData(string _data_file = "")
	{
		int num = 3;
		bool flag = default;
		List<kcs_common.clsSYS_TYPE.cSTR_LoadCombo> result = default;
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
						if (!flag)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						break;
					case 0:
					case 6:
						ncrs7ekFWb();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						result = loadcombo;
						num3 = 4;
						continue;
					case 3:
						goto end_IL_0010;
					case 4:
					case 5:
						return result;
					case 2:
						break;
					}
					_file_name = _data_file;
					num3 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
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
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 13;
		}
	}

	public static void Save_LoadComboData(List<kcs_common.clsSYS_TYPE.cSTR_LoadCombo> _saveData, string _data_file = "")
	{
		int num = 6;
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
						switch (num2)
						{
						case 994:
							goto end_IL_0014;
						case 13:
							return;
						}
						goto end_IL_0010;
					case 5:
						if (!flag)
						{
							num3 = 3;
							continue;
						}
						goto case 2;
					case 4:
						goto end_IL_0010;
					case 1:
					case 3:
						ncrs7ekFWb();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 5;
						continue;
					case 0:
						loadcombo = _saveData;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						{
							_file_name = _data_file;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
							{
								num3 = 1;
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
			Save();
			num = 13;
		}
	}

	public static List<clsSYS_TYPE.cSTR_Group_Info> Get_ColumnGroupData(string _data_file = "")
	{
		int num = 3;
		bool flag = default;
		List<clsSYS_TYPE.cSTR_Group_Info> result = default;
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
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 2;
					case 3:
						break;
					case 1:
						_file_name = _data_file;
						num3 = 2;
						continue;
					case 0:
					case 4:
						return result;
					case 2:
						ncrs7ekFWb();
						num3 = 5;
						continue;
					case 5:
						result = column_groups;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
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
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
			{
				num = 11;
			}
		}
	}

	public static void Save_ColumnGroupData(List<clsSYS_TYPE.cSTR_Group_Info> _saveData, string _data_file = "")
	{
		int num = 6;
		bool flag = default;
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
						goto case 2;
					case 2:
						ncrs7ekFWb();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						return;
					case 5:
						if (!flag)
						{
							num3 = 2;
							continue;
						}
						break;
					case 1:
						break;
					case 6:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 5;
						continue;
					case 4:
						column_groups = _saveData;
						num3 = 3;
						continue;
					case 3:
						Save();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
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
			_file_name = _data_file;
			num = 8;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
			{
				num = 13;
			}
		}
	}

	public static List<clsSYS_TYPE.cSTR_Group_Info> Get_BeamGroupData(string _data_file = "")
	{
		int num = 2;
		bool flag = default;
		List<clsSYS_TYPE.cSTR_Group_Info> result = default;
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
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 4;
					case 3:
						result = beam_groups;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						_file_name = _data_file;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
					case 5:
						return result;
					case 2:
						break;
					case 4:
						ncrs7ekFWb();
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
			while (num2 == 993);
			flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
			{
				num = 12;
			}
		}
	}

	public static void Save_BeamGroupData(List<clsSYS_TYPE.cSTR_Group_Info> _saveData, string _data_file = "")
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
					default:
						if (num2 != 13)
						{
							goto end_IL_0014;
						}
						goto case 6;
					case 4:
						if (!flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 6:
						ncrs7ekFWb();
						num3 = 2;
						continue;
					case 5:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_data_file, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						return;
					case 2:
						beam_groups = _saveData;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						break;
					case 1:
						Save();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 9;
						}
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 994)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			_file_name = _data_file;
			num = 13;
		}
	}

	private static void Save()
	{
		int num = 40;
		Helper_File.KCS_File_Object kCS_File_Object = default;
		List<clsSYS_TYPE.cSTR_Group_Info>.Enumerator enumerator9 = default;
		int num43 = default;
		bool flag9 = default;
		clsSYS_TYPE.cSTR_Group_Info current9 = default;
		int num45 = default;
		List<clsSYS_TYPE.cSTR_Group_Info>.Enumerator enumerator7 = default;
		int num34 = default;
		bool flag7 = default;
		clsSYS_TYPE.cSTR_Group_Info current7 = default;
		int num37 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Grid>.Enumerator enumerator14 = default;
		int num65 = default;
		kcs_common.clsSYS_TYPE.cSTR_Grid current14 = default;
		bool flag14 = default;
		int num67 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byLevel>.Enumerator enumerator13 = default;
		int num61 = default;
		bool flag13 = default;
		kcs_common.clsSYS_TYPE.cSTR_Story_byLevel current13 = default;
		int num63 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_LoadCase>.Enumerator enumerator12 = default;
		int num57 = default;
		kcs_common.clsSYS_TYPE.cSTR_LoadCase current12 = default;
		bool flag12 = default;
		int num59 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Model_Beam>.Enumerator enumerator11 = default;
		int num52 = default;
		kcs_common.clsSYS_TYPE.cSTR_Model_Beam current11 = default;
		bool flag11 = default;
		int num55 = default;
		List<clsSYS_TYPE.cSTR_PlanARC_Info>.Enumerator enumerator10 = default;
		int num48 = default;
		bool flag10 = default;
		clsSYS_TYPE.cSTR_PlanARC_Info current10 = default;
		int num50 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment>.Enumerator enumerator8 = default;
		int num39 = default;
		bool flag8 = default;
		kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment current8 = default;
		int num41 = default;
		List<clsSYS_TYPE.cSTR_PlanSTR_Info>.Enumerator enumerator6 = default;
		int num30 = default;
		bool flag6 = default;
		clsSYS_TYPE.cSTR_PlanSTR_Info current6 = default;
		int num32 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Model_Slab>.Enumerator enumerator5 = default;
		int num25 = default;
		bool flag5 = default;
		kcs_common.clsSYS_TYPE.cSTR_Model_Slab current5 = default;
		int num27 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define>.Enumerator enumerator4 = default;
		int num19 = default;
		kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define current4 = default;
		bool flag4 = default;
		int num22 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Model_Column>.Enumerator enumerator3 = default;
		int num14 = default;
		kcs_common.clsSYS_TYPE.cSTR_Model_Column current3 = default;
		bool flag3 = default;
		int num17 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall>.Enumerator enumerator2 = default;
		int num10 = default;
		bool flag2 = default;
		kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall current2 = default;
		int num12 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_LoadCombo>.Enumerator enumerator = default;
		int num6 = default;
		kcs_common.clsSYS_TYPE.cSTR_LoadCombo current = default;
		bool flag = default;
		int num8 = default;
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
						if (num2 != 64)
						{
							if (num2 == 1045)
							{
								goto end_IL_0014;
							}
							goto case 26;
						}
						num3 = 2;
						continue;
					case 18:
						kCS_File_Object.Add_TableName(Tablename_ColumnGroup);
						num3 = 4;
						continue;
					case 35:
						num3 = 15;
						continue;
					case 6:
						kCS_File_Object.Add_TableName(Tablename_SlabData);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 32;
						}
						continue;
					case 40:
						kCS_File_Object = new Helper_File.KCS_File_Object(file_name);
						num3 = 39;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 48;
						}
						continue;
					case 8:
						try
						{
							enumerator9 = beam_groups.ToList().GetEnumerator();
							int num42 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
							{
								num42 = 10;
							}
							while (true)
							{
								switch (num42)
								{
								default:
									if (num43 != 12)
									{
										if (num43 == 992)
										{
											goto IL_01de;
										}
										goto case 1;
									}
									if (!flag9)
									{
										num42 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
										{
											num42 = 10;
										}
										continue;
									}
									goto case 2;
								case 1:
								case 4:
									flag9 = enumerator9.MoveNext();
									num43 = 12;
									goto IL_01de;
								case 2:
									current9 = enumerator9.Current;
									num42 = 3;
									continue;
								case 3:
									kCS_File_Object.Add_Row_withJsonConvert(current9);
									num42 = 4;
									continue;
								case 0:
									break;
									IL_01de:
									num42 = num43;
									continue;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator9/*cast due to constrained. prefix*/).Dispose();
							int num44 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
							{
								num44 = 0;
							}
							while (true)
							{
								switch (num44)
								{
								default:
									if (num45 == 988)
									{
										num44 = num45;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 49;
					case 49:
						kCS_File_Object.Save();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num3 = 40;
						}
						continue;
					case 54:
						num3 = 8;
						continue;
					case 36:
						try
						{
							enumerator7 = column_groups.ToList().GetEnumerator();
							int num33 = 4;
							while (true)
							{
								switch (num33)
								{
								default:
									if (num34 != 12)
									{
										if (num34 != 992)
										{
											break;
										}
										goto IL_0368;
									}
									goto case 4;
								case 4:
									flag7 = enumerator7.MoveNext();
									num33 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
									{
										num33 = 1;
									}
									continue;
								case 0:
								{
									kCS_File_Object.Add_Row_withJsonConvert(current7);
									int num35 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
									{
										num35 = 12;
									}
									num34 = num35;
									goto IL_0368;
								}
								case 1:
									if (!flag7)
									{
										num33 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
										{
											num33 = 11;
										}
										continue;
									}
									break;
								case 3:
									break;
								case 2:
									goto end_IL_036c;
									IL_0368:
									num33 = num34;
									continue;
								}
								current7 = enumerator7.Current;
								num33 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
								{
									num33 = 0;
								}
								continue;
								end_IL_036c:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator7/*cast due to constrained. prefix*/).Dispose();
							int num36 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
							{
								num36 = 0;
							}
							while (true)
							{
								switch (num36)
								{
								default:
									if (num37 == 988)
									{
										num36 = num37;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 20;
					case 28:
						kCS_File_Object.Add_Row_withJsonConvert(KhungTen_Data);
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 36;
						}
						continue;
					case 44:
						num3 = 10;
						continue;
					case 5:
						return;
					case 46:
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 57;
						}
						continue;
					case 37:
						try
						{
							enumerator14 = grid_system.ToList().GetEnumerator();
							int num64 = 3;
							while (true)
							{
								switch (num64)
								{
								default:
									if (num65 != 12)
									{
										if (num65 == 992)
										{
											goto IL_056c;
										}
										goto case 4;
									}
									goto end_IL_0570;
								case 2:
									kCS_File_Object.Add_Row_withJsonConvert(current14);
									num64 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
									{
										num64 = 1;
									}
									continue;
								case 1:
								case 3:
									flag14 = enumerator14.MoveNext();
									num64 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num64 = 0;
									}
									continue;
								case 0:
									break;
								case 4:
									{
										if (flag14)
										{
											break;
										}
										num65 = 12;
										goto IL_056c;
									}
									IL_056c:
									num64 = num65;
									continue;
								}
								current14 = enumerator14.Current;
								num64 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
								{
									num64 = 2;
								}
								continue;
								end_IL_0570:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator14/*cast due to constrained. prefix*/).Dispose();
							int num66 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num66 = 6;
							}
							while (true)
							{
								switch (num66)
								{
								default:
									if (num67 == 988)
									{
										num66 = num67;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 9;
					case 27:
						num3 = 23;
						continue;
					case 15:
						try
						{
							enumerator13 = story_data.ToList().GetEnumerator();
							int num60 = 3;
							while (true)
							{
								switch (num60)
								{
								default:
									if (num61 == 12)
									{
										break;
									}
									if (num61 != 992)
									{
										goto end_IL_0712;
									}
									goto IL_070e;
								case 4:
									if (!flag13)
									{
										num60 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
										{
											num60 = 1;
										}
										continue;
									}
									goto case 2;
								case 0:
									kCS_File_Object.Add_Row_withJsonConvert(current13);
									num61 = 12;
									goto IL_070e;
								case 2:
									current13 = enumerator13.Current;
									num60 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
									{
										num60 = 0;
									}
									continue;
								case 3:
									break;
								case 1:
									goto end_IL_0712;
									IL_070e:
									num60 = num61;
									continue;
								}
								flag13 = enumerator13.MoveNext();
								num60 = 4;
								continue;
								end_IL_0712:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator13/*cast due to constrained. prefix*/).Dispose();
							int num62 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
							{
								num62 = 0;
							}
							while (true)
							{
								switch (num62)
								{
								default:
									if (num63 == 988)
									{
										num62 = num63;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 47;
					case 57:
						kCS_File_Object.Add_TableName(Tablename_LoadComboDefine);
						num3 = 53;
						continue;
					case 3:
						kCS_File_Object.Add_TableName(Tablename_AreaLoadSetAssigmentData);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 2;
						}
						continue;
					case 29:
						num3 = 42;
						continue;
					case 23:
						try
						{
							enumerator12 = loadcase.ToList().GetEnumerator();
							int num56 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num56 = 7;
							}
							while (true)
							{
								switch (num56)
								{
								default:
									if (num57 != 12)
									{
										if (num57 == 992)
										{
											goto IL_08dc;
										}
										goto case 0;
									}
									goto end_IL_08e0;
								case 1:
									kCS_File_Object.Add_Row_withJsonConvert(current12);
									num56 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
									{
										num56 = 7;
									}
									continue;
								case 0:
								case 3:
									flag12 = enumerator12.MoveNext();
									num56 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
									{
										num56 = 0;
									}
									continue;
								case 4:
									if (flag12)
									{
										break;
									}
									num57 = 12;
									goto IL_08dc;
								case 2:
									break;
									IL_08dc:
									num56 = num57;
									continue;
								}
								current12 = enumerator12.Current;
								num56 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
								{
									num56 = 0;
								}
								continue;
								end_IL_08e0:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator12/*cast due to constrained. prefix*/).Dispose();
							int num58 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
							{
								num58 = 0;
							}
							while (true)
							{
								switch (num58)
								{
								default:
									if (num59 == 988)
									{
										num58 = num59;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 57;
					case 30:
						kCS_File_Object.Add_TableName(Tablename_KhungTen);
						num = 28;
						break;
					case 7:
						kCS_File_Object.Add_TableName(Tablename_GridSystem);
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 13;
						}
						continue;
					case 55:
						kCS_File_Object.Add_TableName(Tablename_AreaLoadSetDefine);
						num3 = 29;
						continue;
					case 4:
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 36;
						}
						continue;
					case 53:
						num3 = 13;
						continue;
					case 2:
						try
						{
							enumerator11 = beam_data.ToList().GetEnumerator();
							int num51 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
							{
								num51 = 3;
							}
							while (true)
							{
								int num53;
								switch (num51)
								{
								default:
									if (num52 != 12)
									{
										if (num52 != 992)
										{
											break;
										}
										goto IL_0b0c;
									}
									kCS_File_Object.Add_Row_withJsonConvert(current11);
									num53 = 4;
									goto IL_0b08;
								case 2:
									if (!flag11)
									{
										num51 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
										{
											num51 = 0;
										}
										continue;
									}
									goto case 1;
								case 3:
								case 4:
									break;
								case 1:
									current11 = enumerator11.Current;
									num53 = 12;
									goto IL_0b08;
								case 0:
									goto end_IL_0b10;
									IL_0b08:
									num52 = num53;
									goto IL_0b0c;
									IL_0b0c:
									num51 = num52;
									continue;
								}
								flag11 = enumerator11.MoveNext();
								num51 = 2;
								continue;
								end_IL_0b10:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator11/*cast due to constrained. prefix*/).Dispose();
							int num54 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num54 = 0;
							}
							while (true)
							{
								switch (num54)
								{
								default:
									if (num55 == 988)
									{
										num54 = num55;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 6;
					case 19:
						kCS_File_Object.Add_Row(file_ARC);
						num3 = 64;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 30;
						}
						continue;
					case 52:
						try
						{
							enumerator10 = planARC_data.ToList().GetEnumerator();
							int num46 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
							{
								num46 = 0;
							}
							while (true)
							{
								switch (num46)
								{
								default:
									if (num48 != 12)
									{
										if (num48 == 992)
										{
											goto IL_0cba;
										}
										goto case 0;
									}
									goto end_IL_0cbe;
								case 1:
								{
									if (flag10)
									{
										break;
									}
									int num47 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
									{
										num47 = 2;
									}
									num48 = num47;
									goto IL_0cba;
								}
								case 0:
								case 4:
									flag10 = enumerator10.MoveNext();
									num46 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
									{
										num46 = 1;
									}
									continue;
								case 3:
									kCS_File_Object.Add_Row_withJsonConvert_wType(current10);
									num46 = 4;
									continue;
								case 2:
									break;
									IL_0cba:
									num46 = num48;
									continue;
								}
								current10 = enumerator10.Current;
								num46 = 3;
								continue;
								end_IL_0cbe:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator10/*cast due to constrained. prefix*/).Dispose();
							int num49 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num49 = 0;
							}
							while (true)
							{
								switch (num49)
								{
								default:
									if (num50 == 988)
									{
										num49 = num50;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 33;
					case 38:
						num3 = 37;
						continue;
					case 22:
						kCS_File_Object.Add_TableName(Tablename_Layer_Door_ARC);
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 56;
						}
						continue;
					case 47:
						kCS_File_Object.Add_TableName(Tablename_PlanArcData);
						num3 = 56;
						continue;
					case 24:
						kCS_File_Object.Add_TableName(Tablename_Layer_Wall_ARC);
						num3 = 32;
						continue;
					case 11:
						kCS_File_Object.Add_Row(layer_Column_ARC);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 22;
						}
						continue;
					case 45:
						kCS_File_Object.Add_TableName(Tablename_ColumnData);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 59;
						}
						continue;
					case 9:
						kCS_File_Object.Add_TableName(Tablename_StoryData);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num3 = 44;
						}
						continue;
					case 1:
						try
						{
							enumerator8 = arealoadset_data.ToList().GetEnumerator();
							int num38 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num38 = 1;
							}
							while (true)
							{
								switch (num38)
								{
								default:
									if (num39 == 12)
									{
										goto case 0;
									}
									if (num39 == 992)
									{
										goto IL_0f37;
									}
									goto case 1;
								case 3:
									if (!flag8)
									{
										num38 = 4;
										continue;
									}
									break;
								case 0:
									flag8 = enumerator8.MoveNext();
									num38 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
									{
										num38 = 9;
									}
									continue;
								case 1:
									kCS_File_Object.Add_Row_withJsonConvert(current8);
									num39 = 12;
									goto IL_0f37;
								case 2:
									break;
								case 4:
									goto end_IL_0f3b;
									IL_0f37:
									num38 = num39;
									continue;
								}
								current8 = enumerator8.Current;
								num38 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
								{
									num38 = 6;
								}
								continue;
								end_IL_0f3b:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator8/*cast due to constrained. prefix*/).Dispose();
							int num40 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num40 = 2;
							}
							while (true)
							{
								switch (num40)
								{
								default:
									if (num41 == 988)
									{
										num40 = num41;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 55;
					case 14:
						num3 = 43;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 34;
						}
						continue;
					case 10:
						try
						{
							enumerator6 = planSTR_data.ToList().GetEnumerator();
							int num28 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
							{
								num28 = 1;
							}
							while (true)
							{
								int num29;
								switch (num28)
								{
								default:
									if (num30 == 12)
									{
										break;
									}
									if (num30 == 992)
									{
										goto IL_10e4;
									}
									goto case 1;
								case 3:
									if (!flag6)
									{
										num29 = 2;
										goto IL_10e0;
									}
									goto case 0;
								case 1:
									kCS_File_Object.Add_Row_withJsonConvert(current6);
									num29 = 12;
									goto IL_10e0;
								case 0:
									current6 = enumerator6.Current;
									num28 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
									{
										num28 = 8;
									}
									continue;
								case 4:
									break;
								case 2:
									goto end_IL_10e8;
									IL_10e0:
									num30 = num29;
									goto IL_10e4;
									IL_10e4:
									num28 = num30;
									continue;
								}
								flag6 = enumerator6.MoveNext();
								num28 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
								{
									num28 = 3;
								}
								continue;
								end_IL_10e8:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator6/*cast due to constrained. prefix*/).Dispose();
							int num31 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
							{
								num31 = 3;
							}
							while (true)
							{
								switch (num31)
								{
								default:
									if (num32 == 988)
									{
										num31 = num32;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 45;
					case 43:
						try
						{
							enumerator5 = slab_data.ToList().GetEnumerator();
							int num23 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
							{
								num23 = 3;
							}
							while (true)
							{
								switch (num23)
								{
								default:
									if (num25 != 12)
									{
										if (num25 == 992)
										{
											goto IL_1266;
										}
										goto case 0;
									}
									goto end_IL_126a;
								case 0:
								case 3:
									flag5 = enumerator5.MoveNext();
									num23 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
									{
										num23 = 4;
									}
									break;
								case 2:
									current5 = enumerator5.Current;
									num23 = 1;
									break;
								case 4:
									if (!flag5)
									{
										int num24 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
										{
											num24 = 12;
										}
										num25 = num24;
										goto IL_1266;
									}
									goto case 2;
								case 1:
									{
										kCS_File_Object.Add_Row_withJsonConvert(current5);
										num23 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
										{
											num23 = 0;
										}
										break;
									}
									IL_1266:
									num23 = num25;
									break;
								}
								continue;
								end_IL_126a:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
							int num26 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
							{
								num26 = 0;
							}
							while (true)
							{
								switch (num26)
								{
								default:
									if (num27 == 988)
									{
										num26 = num27;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 50;
					case 39:
						kCS_File_Object.Add_TableName(Tablename_fileARC);
						num = 19;
						break;
					case 56:
						num3 = 52;
						continue;
					case 25:
						kCS_File_Object.Add_Row(layer_Door_ARC);
						num3 = 7;
						continue;
					case 20:
						kCS_File_Object.Add_TableName(Tablename_BeamGroup);
						num3 = 54;
						continue;
					case 21:
						num = 41;
						break;
					case 50:
						kCS_File_Object.Add_TableName(Tablename_BrickWallData);
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
						{
							num3 = 46;
						}
						continue;
					case 33:
						kCS_File_Object.Add_TableName(Tablename_PlanStrData);
						num3 = 44;
						continue;
					case 42:
						try
						{
							enumerator4 = arealoadset_define.ToList().GetEnumerator();
							int num18 = 3;
							while (true)
							{
								switch (num18)
								{
								default:
									if (num19 != 12)
									{
										if (num19 == 992)
										{
											goto IL_1482;
										}
										goto case 4;
									}
									goto end_IL_1486;
								case 0:
									kCS_File_Object.Add_Row_withJsonConvert(current4);
									num18 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
									{
										num18 = 1;
									}
									break;
								case 4:
									if (!flag4)
									{
										int num20 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
										{
											num20 = 12;
										}
										num19 = num20;
										goto IL_1482;
									}
									goto case 2;
								case 2:
									current4 = enumerator4.Current;
									num18 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
									{
										num18 = 0;
									}
									break;
								case 1:
								case 3:
									{
										flag4 = enumerator4.MoveNext();
										num18 = 4;
										break;
									}
									IL_1482:
									num18 = num19;
									break;
								}
								continue;
								end_IL_1486:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
							int num21 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
							{
								num21 = 1;
							}
							while (true)
							{
								switch (num21)
								{
								default:
									if (num22 == 988)
									{
										num21 = num22;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 12;
					case 16:
						kCS_File_Object.Add_Row(layer_Axis_ARC);
						num3 = 17;
						continue;
					case 12:
						kCS_File_Object.Add_TableName(Tablename_LoadCaseDefine);
						num3 = 27;
						continue;
					case 32:
						kCS_File_Object.Add_Row(layer_Wall_ARC);
						num3 = 22;
						continue;
					case 41:
						try
						{
							enumerator3 = column_data.ToList().GetEnumerator();
							int num13 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num13 = 0;
							}
							while (true)
							{
								int num15;
								switch (num13)
								{
								default:
									if (num14 != 12)
									{
										if (num14 != 992)
										{
											break;
										}
										goto IL_1648;
									}
									kCS_File_Object.Add_Row_withJsonConvert(current3);
									num15 = 2;
									goto IL_1644;
								case 0:
								case 2:
									flag3 = enumerator3.MoveNext();
									num13 = 4;
									continue;
								case 4:
									if (!flag3)
									{
										num13 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
										{
											num13 = 1;
										}
										continue;
									}
									goto case 3;
								case 3:
									current3 = enumerator3.Current;
									num15 = 12;
									goto IL_1644;
								case 1:
									break;
									IL_1644:
									num14 = num15;
									goto IL_1648;
									IL_1648:
									num13 = num14;
									continue;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							int num16 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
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
						goto case 34;
					case 0:
						try
						{
							enumerator2 = brickwall_data.ToList().GetEnumerator();
							int num9 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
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
										if (num10 != 992)
										{
											break;
										}
										goto IL_17a0;
									}
									goto end_IL_17a4;
								case 1:
								case 4:
									flag2 = enumerator2.MoveNext();
									num9 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
									{
										num9 = 0;
									}
									continue;
								case 0:
									if (flag2)
									{
										break;
									}
									num10 = 12;
									goto IL_17a0;
								case 3:
									kCS_File_Object.Add_Row_withJsonConvert(current2);
									num9 = 4;
									continue;
								case 2:
									break;
									IL_17a0:
									num9 = num10;
									continue;
								}
								current2 = enumerator2.Current;
								num9 = 3;
								continue;
								end_IL_17a4:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							int num11 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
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
						goto case 3;
					case 31:
						kCS_File_Object.Add_TableName(Tablename_Layer_Axis_ARC);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
						{
							num3 = 16;
						}
						continue;
					case 17:
						kCS_File_Object.Add_TableName(Tablename_Layer_Column_ARC);
						num3 = 11;
						continue;
					case 48:
						kCS_File_Object.Add_TableName(Tablename_Drawscale_Plan);
						num3 = 51;
						continue;
					case 34:
						kCS_File_Object.Add_TableName(Tablename_BeamData);
						num = 64;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num = 41;
						}
						break;
					case 51:
						kCS_File_Object.Add_Row(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(DrawScale_Plan, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp));
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 46;
						}
						continue;
					case 13:
						try
						{
							enumerator = loadcombo.ToList().GetEnumerator();
							int num4 = 4;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 != 12)
									{
										if (num6 == 992)
										{
											goto IL_199e;
										}
										goto case 1;
									}
									goto end_IL_19a2;
								case 3:
									kCS_File_Object.Add_Row_withJsonConvert(current);
									num4 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
									{
										num4 = 2;
									}
									break;
								case 0:
									current = enumerator.Current;
									num4 = 3;
									break;
								case 1:
									if (!flag)
									{
										int num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
										{
											num5 = 9;
										}
										num6 = num5;
										goto IL_199e;
									}
									goto case 0;
								case 2:
								case 4:
									{
										flag = enumerator.MoveNext();
										num4 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
										{
											num4 = 1;
										}
										break;
									}
									IL_199e:
									num4 = num6;
									break;
								}
								continue;
								end_IL_19a2:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
							{
								num7 = 0;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 988)
									{
										num7 = num8;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 18;
					case 26:
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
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

	private static void ncrs7ekFWb()
	{
		int num = 3;
		string text2 = default;
		Helper_File.KCS_File_Object kCS_File_Object = default;
		List<string>.Enumerator enumerator = default;
		int num6 = default;
		kcs_common.clsSYS_TYPE.cSTR_LoadCase item13 = default;
		string current = default;
		bool flag3 = default;
		bool flag = default;
		string text = default;
		kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define item7 = default;
		kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment item14 = default;
		kcs_common.clsSYS_TYPE.cSTR_Model_Slab item10 = default;
		kcs_common.clsSYS_TYPE.cSTR_Model_Beam item2 = default;
		clsSYS_TYPE.cSTR_PlanSTR_Info item4 = default;
		bool flag2 = default;
		kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall item5 = default;
		kcs_common.clsSYS_TYPE.cSTR_LoadCombo item12 = default;
		kcs_common.clsSYS_TYPE.cSTR_Model_Column item8 = default;
		clsSYS_TYPE.cSTR_Group_Info item11 = default;
		kcs_common.clsSYS_TYPE.cSTR_Story_byLevel item9 = default;
		clsSYS_TYPE.cSTR_Group_Info item3 = default;
		clsSYS_TYPE.cSTR_PlanARC_Info item6 = default;
		kcs_common.clsSYS_TYPE.cSTR_Grid item = default;
		int num8 = default;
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
						text2 = "";
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						Ypes4jPqeR();
						num3 = 2;
						continue;
					case 2:
						kCS_File_Object = new Helper_File.KCS_File_Object(file_name);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 9;
						}
						continue;
					case 1:
						return;
					case 4:
						try
						{
							enumerator = kCS_File_Object.xlist.GetEnumerator();
							int num4 = 114;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num4 = 75;
							}
							while (true)
							{
								int num5;
								switch (num4)
								{
								case 116:
									return;
								default:
									if (num6 != 126)
									{
										if (num6 == 1106)
										{
											goto IL_00f2;
										}
										goto case 10;
									}
									loadcase.Add(item13);
									num4 = 115;
									continue;
								case 64:
									KhungTen_Data = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_GetKhungTen_Config>(current);
									num5 = 85;
									goto IL_00ee;
								case 98:
									if (flag3)
									{
										num5 = 24;
										goto IL_00ee;
									}
									goto case 96;
								case 5:
									layer_Door_ARC = current;
									num4 = 116;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
									{
										num4 = 80;
									}
									continue;
								case 38:
								case 76:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_AreaLoadSetDefine, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num5 = 27;
									goto IL_00ee;
								case 36:
									item7 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Define>(current);
									num4 = 58;
									continue;
								case 106:
									arealoadset_data.Add(item14);
									num4 = 67;
									continue;
								case 108:
									if (!flag)
									{
										num4 = 121;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
										{
											num4 = 13;
										}
										continue;
									}
									goto case 2;
								case 40:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_Layer_Door_ARC, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 6;
									continue;
								case 58:
									arealoadset_define.Add(item7);
									num4 = 100;
									continue;
								case 91:
									if (flag)
									{
										num4 = 87;
										continue;
									}
									goto case 82;
								case 103:
									if (!flag)
									{
										num4 = 38;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
										{
											num4 = 42;
										}
										continue;
									}
									goto case 75;
								case 94:
									if (flag)
									{
										num4 = 49;
										continue;
									}
									goto case 0;
								case 15:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_GridSystem, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 109;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
									{
										num4 = 110;
									}
									continue;
								case 28:
									if (!flag)
									{
										num4 = 118;
										continue;
									}
									goto case 93;
								case 59:
								case 118:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_Layer_Column_ARC, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
									{
										num4 = 39;
									}
									continue;
								case 71:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_PlanStrData, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 61;
									continue;
								case 46:
									item13 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_LoadCase>(current);
									num5 = 126;
									goto IL_00ee;
								case 8:
								case 97:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_KhungTen, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 57;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
									{
										num4 = 43;
									}
									continue;
								case 27:
									if (!flag)
									{
										num4 = 59;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
										{
											num4 = 88;
										}
										continue;
									}
									goto case 36;
								case 105:
									item10 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Model_Slab>(current);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
									{
										num4 = 34;
									}
									continue;
								case 109:
									if (!flag)
									{
										num4 = 97;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
										{
											num4 = 13;
										}
										continue;
									}
									break;
								case 87:
									item2 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Model_Beam>(current);
									num4 = 37;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
									{
										num4 = 109;
									}
									continue;
								case 44:
									item4 = clsFunc_JSON.JSON_Convert_StringToClass<clsSYS_TYPE.cSTR_PlanSTR_Info>(current);
									num4 = 33;
									continue;
								case 23:
								case 101:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_ColumnData, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 53;
									continue;
								case 69:
									if (!flag)
									{
										num4 = 63;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
										{
											num4 = 83;
										}
										continue;
									}
									goto case 105;
								case 112:
									if (flag)
									{
										num4 = 62;
										continue;
									}
									goto case 71;
								case 54:
								case 55:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_LoadComboDefine, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 108;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
									{
										num4 = 108;
									}
									continue;
								case 43:
									if (!flag)
									{
										num4 = 32;
										continue;
									}
									goto case 64;
								case 102:
									layer_Column_ARC = current;
									num4 = 18;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
									{
										num4 = 60;
									}
									continue;
								case 111:
									if (!flag)
									{
										num4 = 26;
										continue;
									}
									goto case 9;
								case 110:
									if (flag)
									{
										num4 = 63;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
										{
											num4 = 111;
										}
										continue;
									}
									goto case 41;
								case 7:
								case 88:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_LoadCaseDefine, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
									{
										num4 = 39;
									}
									continue;
								case 1:
									slab_data.Add(item10);
									num4 = 66;
									continue;
								case 13:
								case 117:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_ColumnGroup, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 94;
									continue;
								case 47:
									if (!flag2)
									{
										num4 = 116;
										continue;
									}
									goto case 10;
								case 10:
									current = enumerator.Current;
									num4 = 95;
									continue;
								case 9:
									item5 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Model_BrickWall>(current);
									num4 = 29;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
									{
										num4 = 13;
									}
									continue;
								case 99:
									DrawScale_Plan = Helper_String.KCS_StringToInteger(current);
									num4 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
									{
										num4 = 20;
									}
									continue;
								case 107:
									loadcombo.Add(item12);
									num4 = 25;
									continue;
								case 48:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_fileARC, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 92;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
									{
										num4 = 109;
									}
									continue;
								case 21:
									item8 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Model_Column>(current);
									num4 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
									{
										num4 = 19;
									}
									continue;
								case 3:
									if (!flag)
									{
										num4 = 101;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
										{
											num4 = 55;
										}
										continue;
									}
									goto case 46;
								case 32:
								case 104:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_Drawscale_Plan, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num5 = 57;
									goto IL_00ee;
								case 30:
								case 35:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_Layer_Wall_ARC, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 16;
									continue;
								case 57:
									if (flag)
									{
										num4 = 71;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
										{
											num4 = 99;
										}
										continue;
									}
									goto case 84;
								case 95:
									flag3 = kCS_File_Object.Check_TableName(current);
									num4 = 98;
									continue;
								case 82:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_SlabData, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
									{
										num4 = 69;
									}
									continue;
								case 2:
									item12 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_LoadCombo>(current);
									num4 = 98;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
									{
										num4 = 107;
									}
									continue;
								case 52:
									item11 = clsFunc_JSON.JSON_Convert_StringToClass<clsSYS_TYPE.cSTR_Group_Info>(current);
									num4 = 56;
									continue;
								case 39:
									if (!flag)
									{
										num4 = 35;
										continue;
									}
									goto case 102;
								case 26:
								case 45:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_AreaLoadSetAssigmentData, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 103;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
									{
										num4 = 122;
									}
									continue;
								case 75:
									item14 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Area_LoadSet_Assignment>(current);
									num4 = 106;
									continue;
								case 4:
								case 14:
								case 17:
								case 22:
								case 25:
								case 31:
								case 34:
								case 51:
								case 60:
								case 66:
								case 67:
								case 68:
								case 73:
								case 77:
								case 79:
								case 80:
								case 85:
								case 86:
								case 89:
								case 90:
								case 100:
								case 113:
								case 114:
								case 115:
									flag2 = enumerator.MoveNext();
									num4 = 47;
									continue;
								case 12:
									item9 = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Story_byLevel>(current);
									num4 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
									{
										num4 = 65;
									}
									continue;
								case 92:
									if (!flag)
									{
										num4 = 73;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
										{
											num4 = 121;
										}
										continue;
									}
									goto case 52;
								case 72:
									column_groups.Add(item3);
									num4 = 86;
									continue;
								case 62:
									item6 = clsFunc_JSON.JSON_Convert_StringToClass_wType<clsSYS_TYPE.cSTR_PlanARC_Info>(current);
									num4 = 42;
									continue;
								case 41:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_StoryData, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 70;
									continue;
								case 53:
									if (flag)
									{
										num4 = 21;
										continue;
									}
									goto case 74;
								case 24:
									text2 = kCS_File_Object.Get_TableName(current);
									num4 = 51;
									continue;
								case 56:
									beam_groups.Add(item11);
									num4 = 14;
									continue;
								case 63:
									item = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Grid>(current);
									num4 = 50;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
									{
										num4 = 108;
									}
									continue;
								case 20:
									layer_Wall_ARC = current;
									num4 = 31;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
									{
										num4 = 41;
									}
									continue;
								case 65:
									story_data.Add(item9);
									num4 = 113;
									continue;
								case 16:
									if (flag)
									{
										num4 = 20;
										continue;
									}
									goto case 40;
								case 61:
									if (!flag)
									{
										num4 = 23;
										continue;
									}
									goto case 44;
								case 19:
									column_data.Add(item8);
									num4 = 34;
									continue;
								case 33:
									planSTR_data.Add(item4);
									num4 = 89;
									continue;
								case 96:
									text = text2;
									num4 = 48;
									continue;
								case 42:
									planARC_data.Add(item6);
									num4 = 22;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
									{
										num4 = 41;
									}
									continue;
								case 74:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_BeamData, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 91;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
									{
										num4 = 17;
									}
									continue;
								case 93:
									layer_Axis_ARC = current;
									num4 = 90;
									continue;
								case 29:
									brickwall_data.Add(item5);
									num4 = 77;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
									{
										num4 = 79;
									}
									continue;
								case 6:
									if (flag)
									{
										num4 = 49;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
										{
											num4 = 5;
										}
										continue;
									}
									goto case 15;
								case 0:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_BeamGroup, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num5 = 92;
									goto IL_00ee;
								case 70:
									if (!flag)
									{
										num4 = 11;
										continue;
									}
									goto case 12;
								case 18:
								case 83:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_BrickWallData, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num5 = 111;
									goto IL_00ee;
								case 49:
									item3 = clsFunc_JSON.JSON_Convert_StringToClass<clsSYS_TYPE.cSTR_Group_Info>(current);
									num4 = 83;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
									{
										num4 = 72;
									}
									continue;
								case 37:
									beam_data.Add(item2);
									num4 = 68;
									continue;
								case 11:
								case 81:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_PlanArcData, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 112;
									continue;
								case 50:
									grid_system.Add(item);
									num4 = 4;
									continue;
								case 84:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, Tablename_Layer_Axis_ARC, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 28;
									continue;
								case 78:
									break;
									IL_00ee:
									num6 = num5;
									goto IL_00f2;
									IL_00f2:
									num4 = num6;
									continue;
								}
								file_ARC = current;
								num4 = 79;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
								{
									num4 = 77;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
							{
								num7 = 4;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 988)
									{
										num7 = num8;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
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
			kCS_File_Object.Load();
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
			{
				num = 11;
			}
		}
	}

	internal static bool ARDd9Xw8Odo0OxM46Kdi()
	{
		return UNoM63w86fsTnX1jMHi8 == null;
	}

	internal static KCS_Metadata_Service WsaDamw8Qf76cUltWbdp()
	{
		return UNoM63w86fsTnX1jMHi8;
	}
}
