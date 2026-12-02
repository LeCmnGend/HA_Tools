using System;
using System.Collections;
using System.Collections.Generic;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsSYS_VAR
{
	public enum ENUM_HUONG_KHO_GIAY
	{
		AUTO = 1,
		DEGREE_0,
		DEGREE_90
	}

	public enum ENUM_PRINT_ORDER
	{
		ROW_FROM_TOP = 1,
		ROW_FROM_BOTTOM,
		COL_FROM_TOP
	}

	public static string SYS_SERVER_NAME;

	public const string SYS_SERVER_NAME_ForDatabase = "https://database.ketcausoft.com/";

	public const string SYS_SERVER_NAME_ForLisence = "https://kcs-cm.com";

	public const string SYS_SERVER_NAME_ForLisence_Const = "https://kcs-cm.com";

	public const string SYS_SERVER_NAME_KCM_Public = "https://cm.ketcausoft.com/";

	public const string SYS_SERVER_NAME_KPM = "https://pm.ketcausoft.com/";

	public const string SYS_SERVER_NAME_WEFLY = "https://wefly-str.com/";

	public static string SYS_Link_KCS_Unsubscribe;

	public const string SYS_Path_COM = "C:\\KetcauSoft\\Com\\";

	public const string SYS_Path_API = "C:\\KetcauSoft\\Com\\API\\";

	public const string SYS_Path_Setup = "C:\\KetcauSoft\\";

	public static string SYS_Path_Setup_vStructure;

	public static string SYS_Path_COM_vStructure;

	public const string SYS_NAME_KCS_AUTHOR_HO_VIET_HUNG = "Hồ Việt Hùng";

	public const string SYS_NAME_KCS_AUTHOR_DinhTrongDat = "Đinh Đạt";

	public const string SYS_NAME_KCS_AUTHOR_NguyenDinhViet = "Nguyễn Đình Việt";

	public const string SYS_NAME_KCS_AUTHOR_TrinhTienAnh = "Trịnh Tiến Anh";

	public static string SYS_SERECKEY_FOR_FIREBASE_PUSHER;

	public static string SYS_Key_for_KCS_Encrypt;

	public static string SYS_Protect_Key_v2;

	public static string SYS_Protect_Key_v3;

	public static string SYS_Protect_Key_v4;

	public static clsSYS_TYPE.ENUM_Language SYS_Language;

	public static string SYS_Link_API_KCS_SignIn;

	public static string SYS_Link_API_KCS_CreateAccount;

	public static string SYS_Link_API_KCS_ActiveAccount;

	public static string SYS_Link_API_KCS_VipMemberAddExp;

	public static string SYS_Link_API_KCS_UploadImage_v1;

	public static string SYS_Link_API_KCS_Login_byLisence;

	public const string SYS_Link_API_Request_Time = "https://kcs-cm.com/api/get-time-v2024";

	public const string SYS_Link_API_ForLisence_Login_KCM = "https://kcs-cm.com/api/login";

	public const string SYS_Link_API_ForLisence_Add_Log_Create_Token = "https://kcs-cm.com/api/add-create-token-log";

	public const string SYS_Link_API_Counter_KCS_Inside = "https://kcs-cm.com/api/counter-kcsinside-v2024-withoutdetail";

	public const string SYS_Link_API_Counter_KCS_Soft = "https://kcs-cm.com/api/counter-soft-v2024";

	public const string SYS_Link_API_Lisence_Online_Login = "https://kcs-cm.com/api/lisence-online-login-v2024-v2";

	public const string SYS_Link_API_Lisence_Online_Check = "https://kcs-cm.com/kcs/api/lisence-online-check-v2023";

	public const string SYS_Link_API_Lisence_Online_Check_ApiToken = "https://kcs-cm.com/api/lisence-online-check-apitoken-v2024";

	public const string SYS_Link_API_Lisence_Online_SignIn = "https://kcs-cm.com/api/lisence-online-signin-v2024-v2";

	public const string SYS_Link_API_Lisence_Online_Check_Email_for_SignIn = "https://kcs-cm.com/api/lisence-online-check-email-for-signin-v2024";

	public const string SYS_Link_API_Lisence_Online_Check_OTP_for_SignIn = "https://kcs-cm.com/api/lisence-online-check-otp-for-signin-v2024";

	public const string SYS_Link_API_Lisence_Online_Reset_Password = "https://kcs-cm.com/api/lisence-online-resetpassword-v2024";

	public const string SYS_Link_API_Lisence_Online_Forget_Password = "https://kcs-cm.com/api/lisence-online-forgetpassword-v2024";

	public const string SYS_Link_API_Save_Invalid_PhoneNumber = "https://kcs-cm.com/api/save-invalid-phonenumber";

	public static string SYS_Link_API_Soft_Get_Softlist_Short;

	public static string SYS_Link_API_Soft_Get_SoftInfo;

	public const string SYS_File_KCS_Token = "C:\\KetcauSoft\\Com\\kcs.token";

	public const string SYS_File_SingleUpdate = "C:\\KetcauSoft\\SingleUpdate\\SingleUpdate.exe";

	public const string SYS_TEXT_SoftName_RCCdLite = "RCCd Lite";

	public const string SYS_TEXT_SoftFullName_RCCdLite = "Triển khai chi tiết cột";

	public static string SQL_KCS_ServerName;

	public static string SQL_KCS_UserName;

	public static string SQL_KCS_Password;

	public static string SQL_KCS_DatabaseName;

	public static string SQL_Data_ServerName;

	public static string SQL_Data_UserName;

	public static string SQL_Data_Password;

	public static string SQL_Data_DatabaseName;

	public const string SQL_KPM_ServerName = "pm.ketcausoft.com";

	public const string SQL_KPM_UserName = "kpmadmin";

	public const string SQL_KPM_Password = "bb3cbab9abf04900";

	public const string SQL_KPM_DatabaseName = "kpm";

	public const string SQL_eContract_ServerName = "quanlyhopdong.vn";

	public const string SQL_eContract_UserName = "quanlyhopdong";

	public const string SQL_eContract_Password = "73c5efcc26c0fb0c";

	public const string SQL_eContract_DatabaseName = "quanlyhopdong";

	public static string SQL_KCM_ServerName;

	public static string SQL_KCM_UserName;

	public static string SQL_KCM_Password;

	public static string SQL_KCM_DatabaseName;

	public static string SYS_BunnyCDN_StorageZoneName;

	public static string SYS_BunnyCDN_Password;

	public static string SYS_BunnyCDN_RootPath;

	public static string SYS_BunnyCDN_PullZone;

	public static string SYS_REG_Soft_Name;

	public static string SYS_REG_Soft_Name_forCheck;

	public static string SYS_REG_Soft_FullName;

	public static string SYS_REG_Soft_ID;

	public static int SYS_REG_Soft_Group;

	public static List<string> SYS_Define_ImageExt_Array;

	public static string SYS_Main_Caption;

	public static string SYS_File_Project;

	public static bool SYS_GET_OUT;

	public static bool SYS_Load_File_Status;

	public static int SYS_Open_File_Mode;

	public static bool SYS_isForceShutDown;

	public static bool SYS_KCSLoginState;

	public static ArrayList SYS_Dialog_Result_Array;

	public static ArrayList SYS_Dialog_Result_Array_1;

	public static int SYS_Dialog_Result_Integer;

	public static int SYS_Dialog_Result_Integer_1;

	public static int SYS_Dialog_Result_Integer_2;

	public static int SYS_Dialog_Result_Integer_3;

	public static int SYS_Dialog_Result_Integer_4;

	public static decimal SYS_Dialog_Result_Decimal;

	public static decimal SYS_Dialog_Result_Decimal_1;

	public static decimal SYS_Dialog_Result_Decimal_2;

	public static decimal SYS_Dialog_Result_Decimal_3;

	public static decimal SYS_Dialog_Result_Decimal_4;

	public static string SYS_Dialog_Result_String;

	public static string SYS_Dialog_Result_String_1;

	public static string SYS_Dialog_Result_String_2;

	public static string SYS_Dialog_Result_String_3;

	public static string SYS_Dialog_Result_String_4;

	public static string SYS_Dialog_Result_String_5;

	public static string SYS_Dialog_Result_String_6;

	public static string SYS_Dialog_Result_String_7;

	public static bool SYS_Dialog_Result_Boolean;

	public static bool SYS_Dialog_Result_Boolean_1;

	public static bool SYS_Dialog_Result_Boolean_2;

	public static bool SYS_Dialog_Result_Boolean_3;

	public const int SYS_ID_DIALOG_RESULT_STARTUP_00_NONE = 0;

	public const int SYS_ID_DIALOG_RESULT_STARTUP_01_OPEN_PROJECT = 1;

	public const int SYS_ID_DIALOG_RESULT_STARTUP_02_OPEN_MDB = 2;

	public const int SYS_ID_DIALOG_RESULT_STARTUP_11_API_Etabs = 11;

	public const int SYS_ID_DIALOG_RESULT_STARTUP_21_OPEN_FILE_LAST = 21;

	public const int SYS_ID_DIALOG_RESULT_STARTUP_99_NEW = 99;

	public const int SYS_ID_DIALOG_MODE_01_NEW = 1;

	public const int SYS_ID_DIALOG_MODE_02_MOD = 2;

	public const int SYS_ID_SECTION_SHAPE_01_RECT = 1;

	public const int SYS_ID_SECTION_SHAPE_02_CIRCLE = 2;

	public const int SYS_ID_SECTION_SHAPE_03_I = 3;

	public const int SYS_ID_SECTION_SHAPE_04_C = 4;

	public const int SYS_ID_SECTION_SHAPE_05_Pipe = 5;

	public const string SYS_TEXT_SECTION_SHAPE_01_RECT = "Hình chữ nhật";

	public const string SYS_TEXT_SECTION_SHAPE_02_CIRCLE = "Hình tròn";

	public const string SYS_TEXT_SECTION_SHAPE_03_I = "Chữ I";

	public const string SYS_TEXT_SECTION_SHAPE_04_C = "Chữ C";

	public const string SYS_TEXT_SECTION_SHAPE_05_Pipe = "Thép ống";

	public const string SYS_TEXT_SECTION_SHAPE_11_Polyline = "Polygon";

	public const int SYS_ID_SELECT_MODE_01_ByPoint = 1;

	public const int SYS_ID_SELECT_MODE_02_ByWindow = 2;

	public const string SYS_SYMBOL_TABLE = "TABLE*";

	public const string SYS_SYMBOL_RESULT = "^";

	public const string SYS_SYMBOL_SEPARATOR = "$";

	public const string SYS_SYMBOL_SEPARATOR2 = "#";

	public const string SYS_SYMBOL_SEPARATOR3 = "^";

	public const string SYS_SYMBOL_SEPARATOR4 = "&";

	public const string SYS_SYMBOL_SEPARATOR5 = "~";

	public const string SYS_SYMBOL_SEPARATOR6 = "`";

	public const string SYS_TEXT_HEADER_CONFIG = "CONFIG";

	public const string SYS_TEXT_HEADER_DESIGN_CONFIG = "DESIGN CONFIG";

	public const string SYS_TEXT_HEADER_DETAILING_CONFIG = "DETAILING CONFIG";

	public const string SYS_TEXT_HEADER_PROJECT_CONFIG = "PROJECT CONFIG";

	public const string SYS_TEXT_HEADER_PROGRAM_CONFIG = "PROGRAM CONFIG";

	public const string SYS_TEXT_HEADER_BarCapacity = "BAR CAPACITY";

	public const string SYS_SYMBOL_vbCrLf = "$vbCrLf$";

	public const string SYS_SYMBOL_ArraySeparator = "^";

	public const int SYS_ID_KCS_LISENCE_MODE_01_CODE = 1;

	public const int SYS_ID_KCS_LISENCE_MODE_02_ONLINE = 2;

	public const int SYS_ID_KCS_LISENCE_MODE_03_KHOACUNG = 3;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_00_Full_UnLimit = 0;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_01_Full_Limit = 1;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_02_GoiTinhToan = 2;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_03_GoiVe = 3;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_04_GoiNhaDan = 4;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_05_GoiPhuTro = 5;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_06_KetCauThep = 6;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_91_Unlimit_BTCT_Tinhtoan = 91;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_92_Unlimit_BTCT_Ve = 92;

	public const int SYS_ID_KCS_OnlineLisence_TYPE_93_Unlimit_KCT = 93;

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_00_Full_UnLimit = "Không giới hạn thời gian";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_01_Full_Limit = "Trọn bộ phần mềm BTCT";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_02_GoiTinhToan = "Gói BTCT: phần mềm tính toán";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_03_GoiVe = "Gói BTCT: phần mềm vẽ";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_04_GoiNhaDan = "Gói BTCT: nhà dân";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_05_GoiPhuTro = "Các phần mềm phụ trợ";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_06_KetCauThep = "Kết cấu Thép";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_91_UnLimit_BTCT_Tinhtoan = "Không giới hạn thời gian - Gói tính toán BTCT";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_92_UnLimit_BTCT_Ve = "Không giới hạn thời gian - Gói vẽ BTCT";

	public const string SYS_TEXT_KCS_OnlineLisence_TYPE_93_UnLimit_KCT = "Không giới hạn thời gian - Gói KCT";

	public const string SYS_MESSAGE_TRIAL_LISENCE_BLOCK_FUNTION = "Chức năng không thực thi trong phiên bản DÙNG THỬ";

	public const string SYS_MESSAGE_TRIAL_LISENCE_CANT_EXPORT_RebarSchedule = "Bản dùng thử không xuất thống kê thép";

	public const string SYS_TEXT_TRIAL_MAIN_TITLE = " [BẢN DÙNG THỬ]";

	public static DateTime SYS_VALUE_NullTime;

	public const string SYS_TEXT_Soft_REG_Name_RCBc_2026 = "RCBc 2026";

	public const string SYS_TEXT_Soft_REG_Name_RCB = "RCB";

	public const string SYS_TEXT_Soft_REG_Name_RCCd = "RCCd";

	public const string SYS_TEXT_Soft_REG_Name_RCCd_Lite = "RCCd_Lite";

	public const string SYS_TEXT_Soft_REG_Name_RCS = "RCS";

	public const string SYS_TEXT_Soft_REG_Name_RCS_2023 = "RCS 2023";

	public const string SYS_TEXT_Soft_REG_Name_IFDe = "IFDe";

	public const string SYS_TEXT_Soft_REG_Name_PFDe = "PFDe";

	public const string SYS_TEXT_Soft_REG_Name_VCT = "VCT";

	public const string SYS_TEXT_Soft_REG_Name_Plotter = "KCS Plotter";

	public const string SYS_TEXT_Soft_REG_Name_CTK = "CTK";

	public const string SYS_TEXT_Soft_REG_Name_SFD = "KCS SFD";

	public const string SYS_TEXT_Soft_REG_Name_KCS_LAT = "KCS LAT";

	public const string SYS_TEXT_Soft_REG_Name_QuickDraw = "QuickDraw";

	public const string SYS_TEXT_Soft_REG_Name_EQL = "EQL 2026";

	public const string SYS_TEXT_Soft_REG_Name_DSG = "DSG";

	public const string SYS_TEXT_Soft_REG_Name_KSP = "KSP";

	public const string SYS_TEXT_Soft_REG_Name_DesignDefine = "DesignDefine";

	public static decimal SYS_As_Error;

	public static string SYS_CAD_DIMSTYLE;

	public static string SYS_CAD_DIMSTYLE_SUB;

	public static decimal SYS_CAD_TextH_SM;

	public static decimal SYS_CAD_TextH_BIG;

	public static decimal SYS_CAD_TextH_MID;

	public static decimal SYS_CAD_TextFoot;

	public static decimal SYS_CAD_TextWF;

	public static decimal SYS_CAD_DimFoot1;

	public static decimal SYS_CAD_DimFoot2;

	public const string SYS_CAD_XData_App = "HOANGVAN";

	public static ArrayList SYS_CAD_Style_CheckArray;

	public const int SYS_ID_STYLE_TYPE_01_LAYER = 1;

	public const int SYS_ID_STYLE_TYPE_02_DimStyle = 2;

	public const int SYS_ID_STYLE_TYPE_03_FontStyle = 3;

	public const int SYS_ID_STYLE_TYPE_04_Block = 4;

	public const string SYS_TEXT_HATCH_PATTERN_BETONG = "BETONG";

	public const int SYS_ID_VIEWMODE_11_COC = 11;

	public const int SYS_ID_VIEWMODE_21_COT = 21;

	public const int SYS_ID_VIEWMODE_31_MBKC = 31;

	public const int SYS_ID_VIEWMODE_32_MB_GiangMai = 32;

	public const int SYS_ID_VIEWMODE_33_MB_XaGo = 33;

	public const int SYS_ID_VIEWMODE_34_MB_XaGo_SkyDoor = 34;

	public const int SYS_ID_VIEWMODE_35_MB_GiangXaGo = 35;

	public const int SYS_ID_VIEWMODE_39_MD_GiangKhung = 39;

	public const int SYS_ID_VIEWMODE_41_FRAME = 41;

	public const int SYS_ID_VIEWMODE_42_FRAME_JOINT = 42;

	public const int SYS_ID_VIEWMODE_51_MB_ThepSan = 51;

	public const int SYS_ID_VIEWMODE_81_Form_Editor = 81;

	public const int SYS_ID_VIEWMODE_91_Analysis = 91;

	public const string SYS_TEXT_VIEWMODE_11_COC = "Mặt bằng Cọc";

	public const string SYS_TEXT_VIEWMODE_21_COT = "Mặt bằng Cột";

	public const string SYS_TEXT_VIEWMODE_31_MBKC = "Mặt bằng Kết cấu";

	public const string SYS_TEXT_VIEWMODE_32_MB_GiangMai = "Mặt bằng Giằng mái";

	public const string SYS_TEXT_VIEWMODE_33_MB_XaGo = "Mặt bằng Xà gồ";

	public const string SYS_TEXT_VIEWMODE_34_MB_XaGo_SkyDoor = "Mặt bằng Xà gồ cửa trời";

	public const string SYS_TEXT_VIEWMODE_35_MB_GiangXaGo = "Mặt bằng Giằng xà gồ";

	public const string SYS_TEXT_VIEWMODE_39_MD_GiangKhung = "Mặt đứng Giằng khung";

	public const string SYS_TEXT_VIEWMODE_41_FRAME = "Mặt đứng khung";

	public const string SYS_TEXT_VIEWMODE_51_MB_ThepSan = "Mặt bằng thép sàn";

	public const string SYS_TEXT_VIEWMODE_81_Form_Editor = "Hiệu chỉnh khung tên";

	public const string SYS_TEXT_VIEWMODE_91_Analysis = "Sơ đồ tính";

	public static string SYS_Filename_Metadata;

	public static string SYS_File_GetKhungTen_Config;

	public static string File_KCS_Config;

	public static string SYS_File_Style_Default;

	public static string SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh;

	public static string SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach;

	public static int SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong;

	public static int SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi;

	public static int SYS_KCS_CONFIG_Detail_ChieuDaiNeo;

	public static int SYS_KCS_CONFIG_Detail_Cover_PhanThan;

	public static int SYS_KCS_CONFIG_Detail_Cover_PhanMong;

	public static int SYS_KCS_CONFIG_Detail_Cover_San;

	public static int SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc;

	public static int SYS_KCS_CONFIG_Detail_LotMong_T1;

	public static int SYS_KCS_CONFIG_Detail_LotMong_T2;

	public static int SYS_KCS_CONFIG_THONGKE_Lamtron_TK;

	public static int SYS_KCS_CONFIG_THONGKE_Lamtron_THT;

	public static bool SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien;

	public static int SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type;

	public static decimal SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut;

	public static int SYS_KCS_CONFIG_THONGKE_Scale;

	public static ArrayList SYS_KCS_CONFIG_Fi_Array;

	public static string SYS_KCS_CONFIG_FILE_STYLE;

	public static decimal SYS_KCS_CONFIG_TEXT_HEIGHT;

	public static decimal SYS_KCS_CONFIG_TEXT_HEIGHT_MID;

	public static decimal SYS_KCS_CONFIG_TEXT_HEIGHT_BIG;

	public static decimal SYS_KCS_CONFIG_Text_Space;

	public static decimal SYS_KCS_CONFIG_Text_WidthFactor;

	public static decimal SYS_KCS_CONFIG_DIM_Space;

	public static decimal SYS_KCS_CONFIG_DIM_Foot;

	public static decimal SYS_KCS_CONFIG_DIM_Foot2;

	public static decimal SYS_KCS_CONFIG_DIM_Ext;

	public static decimal SYS_KCS_CONFIG_BorderGap;

	public static int SYS_KCS_CONFIG_Bar_BendingRadius;

	public static int SYS_KCS_CONFIG_Bar_Offset;

	public static int SYS_KCS_CONFIG_SectionSymbol_Lenght;

	public static bool SYS_KCS_CONFIG_App_KSM_isStartup_withCAD;

	public static string SYS_L_AXIS;

	public static string SYS_L_AXIS_CIRCLE;

	public static string SYS_L_AXIS_LABEL;

	public static string SYS_L_AXIS_SUB;

	public static string SYS_L_BEAM;

	public static string SYS_L_BORDER;

	public static string SYS_L_CHI;

	public static string SYS_L_COLUMN;

	public static string SYS_L_COLUMN_FINISH;

	public static string SYS_L_COMMENT;

	public static string SYS_L_DIM;

	public static string SYS_L_HATCH;

	public static string SYS_L_HATCH_COLUMN;

	public static string SYS_L_HIDDEN;

	public static string SYS_L_KHONG_IN;

	public static string SYS_L_LANH_TO;

	public static string SYS_L_PILE;

	public static string SYS_L_SOTHEP_CIRCLE;

	public static string SYS_L_SOTHEP_TEXT;

	public static string SYS_L_SSD;

	public static string SYS_L_SSD_HIDDEN;

	public static string SYS_L_STEEL;

	public static string SYS_L_STEEL_BOTTOM;

	public static string SYS_L_STEEL_HIDDEN;

	public static string SYS_L_STEEL_SNODE;

	public static string SYS_L_STEEL_TOP;

	public static string SYS_L_STIRRUP;

	public static string SYS_L_TEXT;

	public static string SYS_L_TEXT_SLCK;

	public static string SYS_L_TEXT_TCK;

	public static string SYS_L_TEXT_THCT;

	public static string SYS_L_TEXT_TMC;

	public static string SYS_L_TEXT_TMCS;

	public static string SYS_L_THONGKE;

	public static string SYS_L_THONGKE_THIN;

	public static string SYS_L_WALL;

	public static string SYS_L_TEXT_BANVE_SO;

	public static string SYS_L_TEXT_BANVE_TEN;

	public static string SYS_L_XREF;

	public static string SYS_L_XREF_LOCK;

	public static string SYS_L_HATCH_PILE;

	public static string SYS_L_Plotter_Block;

	public static string SYS_L_Plotter;

	public static string SYS_TextStyle;

	public static string SYS_HatchPattern_BetongCotThep;

	public static string SYS_HatchPattern_BetongLot;

	public static int SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;

	public static int SYS_ID_KCS_CONFIG_TongHopCotThep_02_TheoDuongKinh;

	private static clsSYS_VAR korj9sTQd22bUFugpdP2;

	static clsSYS_VAR()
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
						if (num2 != 93)
						{
							if (num2 == 1074)
							{
								goto end_IL_0014;
							}
							goto case 17;
						}
						SYS_BunnyCDN_StorageZoneName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB4EE0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 59;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 23;
						}
						continue;
					case 49:
						SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = 10;
						num = 46;
						break;
					case 59:
						SYS_BunnyCDN_Password = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540386B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
						num3 = 67;
						continue;
					case 55:
						SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = 5m;
						num3 = 77;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 48;
						}
						continue;
					case 84:
						SYS_CAD_DIMSTYLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB4D18 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 26;
						continue;
					case 52:
						SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
						num3 = 68;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 12;
						}
						continue;
					case 81:
						SQL_KCM_UserName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAE6C0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 2;
						}
						continue;
					case 51:
						SYS_Filename_Metadata = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194FE73 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad);
						num3 = 30;
						continue;
					case 23:
						SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997DFD3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
						num3 = 10;
						continue;
					case 34:
						SYS_Link_API_KCS_UploadImage_v1 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB4880 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 28;
						continue;
					case 4:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 3;
						continue;
					case 20:
						SYS_Link_KCS_Unsubscribe = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359CDA37 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num3 = 68;
						}
						continue;
					case 86:
						SYS_Link_API_KCS_CreateAccount = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C633A7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 71;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 79;
						}
						continue;
					case 58:
						SYS_KCS_CONFIG_Bar_BendingRadius = 30;
						num3 = 40;
						continue;
					case 67:
						SYS_Define_ImageExt_Array = new List<string>(new string[6]
						{
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BA2D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D9B32 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB1278 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAF14B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9335D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0FFCE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763)
						});
						num3 = 74;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 89;
						}
						continue;
					case 54:
						SYS_SERVER_NAME = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A54F58 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c);
						num3 = 20;
						continue;
					case 61:
						SQL_KCS_UserName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D14D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
						num3 = 36;
						continue;
					case 2:
						SQL_KCM_Password = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB64FCC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 66;
						continue;
					case 33:
						SYS_Link_API_KCS_SignIn = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -657400059 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 86;
						continue;
					case 36:
						SQL_KCS_Password = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730156CE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0);
						num3 = 16;
						continue;
					case 50:
						return;
					case 77:
						SYS_Protect_Key_v2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04EE2A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 53;
						}
						continue;
					case 73:
						SYS_KCS_CONFIG_Detail_ChieuDaiNeo = 30;
						num3 = 83;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 5;
						}
						continue;
					case 35:
						SYS_Link_API_Soft_Get_Softlist_Short = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B333A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 69;
						continue;
					case 42:
						SYS_KCS_CONFIG_THONGKE_Lamtron_TK = 2;
						num3 = 71;
						continue;
					case 9:
						SYS_CAD_TextWF = 0.75m;
						num3 = 39;
						continue;
					case 8:
						SYS_KCS_CONFIG_Detail_LotMong_T2 = 100;
						num3 = 42;
						continue;
					case 28:
						SYS_Link_API_KCS_Login_byLisence = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x7CF8E402 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 35;
						continue;
					case 24:
						SYS_KCS_CONFIG_Detail_Cover_PhanMong = 40;
						num3 = 78;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num3 = 25;
						}
						continue;
					case 16:
						SQL_KCS_DatabaseName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6340F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e);
						num3 = 6;
						continue;
					case 65:
						SQL_Data_DatabaseName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x508046DE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3);
						num3 = 14;
						continue;
					case 85:
						SYS_KCS_CONFIG_DIM_Foot = 8m;
						num3 = 60;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
						{
							num3 = 60;
						}
						continue;
					case 46:
						SYS_KCS_CONFIG_Detail_LotMong_T1 = 100;
						num3 = 8;
						continue;
					case 30:
						SYS_File_GetKhungTen_Config = Helper_Func.Get_Config_Folder(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B67858 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E66CAA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9));
						num3 = 63;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 69;
						}
						continue;
					case 47:
						SYS_As_Error = 99999999900m;
						num3 = 84;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
						{
							num3 = 91;
						}
						continue;
					case 27:
						SYS_File_Style_Default = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A8637 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513);
						num3 = 53;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 50;
						}
						continue;
					case 53:
						SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62F20 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 76;
						}
						continue;
					case 62:
						SYS_KCS_CONFIG_FILE_STYLE = SYS_File_Style_Default;
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 52;
						}
						continue;
					case 63:
						File_KCS_Config = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194FECF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 54;
						}
						continue;
					case 83:
						SYS_KCS_CONFIG_Detail_Cover_PhanThan = 25;
						num3 = 24;
						continue;
					case 75:
						SYS_Path_COM_vStructure = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_Path_Setup_vStructure, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9ED3C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 78;
						}
						continue;
					case 76:
						SQL_Data_UserName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B96B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 45;
						}
						continue;
					case 60:
						SYS_KCS_CONFIG_DIM_Foot2 = 6m;
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 37;
						}
						continue;
					case 25:
						SYS_KCS_CONFIG_Detail_Cover_San = 20;
						num3 = 49;
						continue;
					case 79:
						SYS_Link_API_KCS_ActiveAccount = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E193B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 32;
						continue;
					case 12:
						SYS_KCS_CONFIG_TEXT_HEIGHT_MID = 4m;
						num3 = 68;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 77;
						}
						continue;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 43;
						continue;
					case 82:
						SYS_KCS_CONFIG_Text_Space = 1m;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 4;
						}
						continue;
					case 39:
						SYS_CAD_DimFoot1 = 200m;
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 9;
						}
						continue;
					case 6:
						SQL_Data_ServerName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -295047364 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
						num3 = 76;
						continue;
					case 71:
						SYS_KCS_CONFIG_THONGKE_Lamtron_THT = 1;
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 54;
						}
						continue;
					case 64:
						SYS_CAD_TextH_MID = 100m;
						num3 = 73;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 19;
						}
						continue;
					case 66:
						SQL_KCM_DatabaseName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD129D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num = 93;
						break;
					case 56:
						SYS_ID_KCS_CONFIG_TongHopCotThep_02_TheoDuongKinh = 2;
						num3 = 50;
						continue;
					case 13:
						SYS_CAD_Style_CheckArray = new ArrayList();
						num3 = 51;
						continue;
					case 45:
						SQL_Data_Password = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0xF98A618 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c);
						num3 = 65;
						continue;
					case 69:
						SYS_Link_API_Soft_Get_SoftInfo = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D4605FD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 69;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 70;
						}
						continue;
					case 32:
						SYS_Link_API_KCS_VipMemberAddExp = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_SERVER_NAME, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1F072 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 34;
						continue;
					case 37:
						SYS_KCS_CONFIG_DIM_Ext = 1.5m;
						num3 = 63;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 78;
						}
						continue;
					case 19:
						SYS_CAD_TextFoot = 20m;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 86;
						}
						continue;
					case 44:
						SYS_KCS_CONFIG_App_KSM_isStartup_withCAD = true;
						num3 = 21;
						continue;
					case 26:
						SYS_CAD_TextH_SM = 62.5m;
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 57;
						}
						continue;
					case 14:
						SQL_KCM_ServerName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA06561 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 81;
						continue;
					case 7:
						SYS_Protect_Key_v4 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB4914 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 33;
						}
						continue;
					case 40:
						SYS_KCS_CONFIG_Bar_Offset = 20;
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 17;
						}
						continue;
					case 78:
						SYS_KCS_CONFIG_BorderGap = 15m;
						num3 = 58;
						continue;
					case 70:
						SQL_KCS_ServerName = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953F2BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
						num3 = 61;
						continue;
					case 11:
						SYS_SERECKEY_FOR_FIREBASE_PUSHER = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F335E7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						num3 = 72;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 54;
						}
						continue;
					case 21:
						SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh = 1;
						num3 = 56;
						continue;
					case 48:
						SYS_KCS_CONFIG_THONGKE_Scale = 1;
						num3 = 29;
						continue;
					case 80:
						SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;
						num3 = 79;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 55;
						}
						continue;
					case 41:
						SYS_VALUE_NullTime = new DateTime(1970, 1, 1, 1, 1, 1);
						num3 = 47;
						continue;
					case 22:
						SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = 12;
						num3 = 73;
						continue;
					case 1:
						SYS_Protect_Key_v3 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E66BC4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						num3 = 7;
						continue;
					case 31:
						SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = true;
						num3 = 80;
						continue;
					case 57:
						SYS_CAD_TextH_BIG = 125m;
						num3 = 64;
						continue;
					case 74:
						SYS_Dialog_Result_Array = new ArrayList();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 48;
						}
						continue;
					case 43:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 54;
						continue;
					case 5:
						SYS_Dialog_Result_Array_1 = new ArrayList();
						num3 = 41;
						continue;
					case 38:
						SYS_CAD_DimFoot2 = 150m;
						num3 = 13;
						continue;
					case 10:
						SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = 40;
						num3 = 22;
						continue;
					case 15:
						SYS_KCS_CONFIG_DIM_Space = 2m;
						num3 = 85;
						continue;
					case 0:
						SYS_KCS_CONFIG_Text_WidthFactor = 0.7m;
						num = 15;
						break;
					case 29:
						SYS_KCS_CONFIG_Fi_Array = new ArrayList();
						num3 = 62;
						continue;
					case 18:
						SYS_Path_Setup_vStructure = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAE370 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 75;
						continue;
					case 17:
						SYS_KCS_CONFIG_SectionSymbol_Lenght = 6;
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 22;
						}
						continue;
					case 72:
						SYS_Key_for_KCS_Encrypt = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7CEBD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
						num3 = 62;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 77;
						}
						continue;
					case 68:
						SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = 5m;
						num3 = 82;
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

	public clsSYS_VAR()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 2;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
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

	public static ArrayList Return_OnlineLisence_Type_Array()
	{
		int num = 3;
		ArrayList arrayList = default;
		ArrayList result = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14485FA0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1CBA2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 7;
						break;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0004A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2695E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						continue;
					case 3:
						arrayList = new ArrayList();
						num3 = 2;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D4606E7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 16;
						}
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x10DCC2A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 19;
						break;
					case 6:
						result = arrayList;
						num3 = 8;
						continue;
					case 8:
					case 11:
						return result;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14485F6C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAF0F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 5;
						}
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB2CEE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 18;
						}
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA05877 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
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

	public static string Return_OnlineLisence_Type_Name_by_ID(int id)
	{
		int num = 7;
		string text = default;
		string result = default;
		int num4 = default;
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
						if (num2 != 32)
						{
							if (num2 == 1013)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						goto case 8;
					case 13:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E66DCA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						num = 20;
						break;
					case 12:
						goto IL_00ca;
					case 8:
						return result;
					case 6:
						num4 = id;
						num3 = 10;
						continue;
					case 0:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997B721 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
						num3 = 15;
						continue;
					case 7:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB1376 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6);
						num3 = 6;
						continue;
					case 18:
						goto IL_01c8;
					case 1:
					case 3:
					case 4:
					case 5:
					case 11:
					case 14:
					case 15:
					case 17:
					case 19:
					case 20:
					case 25:
						result = text;
						num = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
						{
							num = 3;
						}
						break;
					case 9:
						goto IL_0238;
					case 21:
						goto IL_0299;
					case 2:
					case 22:
						switch (num4)
						{
						case 93:
							break;
						case 91:
							goto IL_0299;
						default:
							goto IL_02f2;
						case 92:
							goto IL_0375;
						}
						goto case 0;
					case 10:
						switch (num4)
						{
						case 3:
							break;
						case 4:
							goto IL_00ca;
						case 1:
							goto IL_01c8;
						case 2:
							goto IL_0238;
						default:
							goto IL_0332;
						case 5:
							goto IL_03b2;
						case 6:
							goto IL_03da;
						}
						goto case 13;
					case 23:
						goto IL_0375;
					case 24:
						goto IL_03b2;
					case 16:
						goto IL_03da;
						IL_03da:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE26814 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de);
						num3 = 4;
						continue;
						IL_03b2:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA59C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb);
						num3 = 25;
						continue;
						IL_0332:
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 22;
						}
						continue;
						IL_00ca:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8EED3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 14;
						}
						continue;
						IL_0375:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D28F3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 11;
						}
						continue;
						IL_02f2:
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 21;
						}
						continue;
						IL_0299:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50807BBE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 17;
						}
						continue;
						IL_0238:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB4CC4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 26;
						}
						continue;
						IL_01c8:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9EA94 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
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
		}
	}

	public static int Return_OnlineLisence_Type_ID_by_Name(string name)
	{
		int num = 57;
		string text = default;
		int num5 = default;
		uint num4 = default;
		int result = default;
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
						if (num2 != 74)
						{
							if (num2 == 1055)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						goto case 53;
					case 2:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7C8A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 60;
							}
							break;
						}
						goto case 4;
					case 57:
						num5 = 0;
						num3 = 56;
						break;
					case 0:
						if (num4 != 1215335150)
						{
							num3 = 54;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 40;
							}
							break;
						}
						goto case 11;
					case 16:
					case 61:
						if (num4 != 3507022122u)
						{
							num3 = 57;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 49;
							}
							break;
						}
						goto case 40;
					case 29:
					case 60:
						if (num4 != 858986093)
						{
							num3 = 66;
							break;
						}
						goto case 46;
					case 33:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A952F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 19;
							break;
						}
						goto case 4;
					case 39:
						if (num4 != 3275945735u)
						{
							num3 = 61;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num3 = 62;
							}
							break;
						}
						goto case 15;
					case 35:
					case 66:
						if (num4 != 1153314873)
						{
							num3 = 52;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
							{
								num3 = 1;
							}
							break;
						}
						goto case 33;
					case 24:
						num4 = _003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D.ComputeStringHash(text);
						num3 = 73;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 8;
						}
						break;
					case 17:
					case 19:
						num5 = 4;
						num3 = 65;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 58;
						}
						break;
					case 15:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1154881439 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 73;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num3 = 67;
							}
							break;
						}
						goto case 7;
					case 6:
					case 49:
						if (num4 != 3685514229u)
						{
							num3 = 31;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 47;
							}
							break;
						}
						goto case 63;
					case 23:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B9437 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 42;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
							{
								num3 = 21;
							}
							break;
						}
						goto case 32;
					case 18:
						if (num4 != 293509131)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num3 = 32;
							}
							break;
						}
						goto case 26;
					case 4:
					case 12:
					case 25:
					case 27:
					case 28:
					case 31:
					case 34:
					case 36:
					case 37:
					case 41:
					case 42:
					case 43:
					case 44:
					case 45:
					case 50:
					case 51:
					case 52:
					case 55:
					case 58:
					case 59:
					case 62:
					case 65:
					case 67:
						result = num5;
						num3 = 48;
						break;
					case 5:
						if (num4 > 531529272)
						{
							num3 = 59;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
							{
								num3 = 60;
							}
							break;
						}
						goto case 18;
					case 63:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D2943 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 43;
							break;
						}
						goto case 3;
					case 10:
					case 14:
						if (num4 != 531529272)
						{
							num3 = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
							{
								num3 = 6;
							}
							break;
						}
						goto case 2;
					case 8:
						if (num4 > 1153314873)
						{
							num3 = 30;
							break;
						}
						goto case 5;
					case 56:
						text = name;
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 42;
						}
						break;
					case 1:
					case 9:
						num5 = 91;
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 37;
						}
						break;
					case 53:
						num5 = 3;
						num3 = 55;
						break;
					case 40:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87048E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							goto end_IL_0010;
						}
						goto case 4;
					case 7:
						num5 = 6;
						num3 = 60;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 59;
						}
						break;
					case 13:
						num5 = 92;
						num3 = 36;
						break;
					case 21:
						num5 = 5;
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num3 = 12;
						}
						break;
					case 46:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BB8F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 28;
							break;
						}
						goto case 13;
					case 22:
					case 47:
						num5 = 1;
						num3 = 72;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 27;
						}
						break;
					case 26:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359CE2AF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 74;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num3 = 1;
							}
							break;
						}
						goto case 4;
					case 32:
						num5 = 2;
						num3 = 50;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 18;
						}
						break;
					case 54:
					case 64:
						if (num4 != 2322581160u)
						{
							num3 = 62;
							break;
						}
						goto case 23;
					case 20:
					case 48:
						return result;
					case 30:
					case 38:
						if (num4 <= 2322581160u)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 56;
							}
							break;
						}
						goto case 39;
					case 3:
						num5 = 93;
						num3 = 58;
						break;
					case 11:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1CBEA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 34;
							break;
						}
						goto case 21;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 74;
		}
	}

	internal static bool ml7S17TQ8eK5tsD1Vw4x()
	{
		return korj9sTQd22bUFugpdP2 == null;
	}

	internal static clsSYS_VAR MU03n8TQUP4GIw0US0bg()
	{
		return korj9sTQd22bUFugpdP2;
	}
}
