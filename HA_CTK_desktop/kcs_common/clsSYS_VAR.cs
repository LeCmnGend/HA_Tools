using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsSYS_VAR
{
	public enum KCS_SideValue
	{
		TopLeft = 1,
		BottomRight = -1
	}

	public enum KCS_SelectMode
	{
		None,
		byWindow,
		byPick
	}

	public static string SYS_SERVER_NAME;

	public const string SYS_SERVER_NAME_ForDatabase = "https://database.ketcausoft.com/";

	public const string SYS_SERVER_NAME_ForLisence = "https://kcs-cm.com";

	public const string SYS_SERVER_NAME_ForLisence_Const = "https://kcs-cm.com";

	public const string SYS_SERVER_NAME_KCM_Public = "https://cm.ketcausoft.com/";

	public const string SYS_SERVER_NAME_KPM = "https://pm.ketcausoft.com/";

	public const string SYS_SERVER_NAME_WEFLY = "https://wefly-str.com/";

	public const string SYS_Path_COM = "C:\\KetcauSoft\\Com\\";

	public const string SYS_Path_API = "C:\\KetcauSoft\\Com\\API\\";

	public const string SYS_Path_Setup = "C:\\KetcauSoft\\";

	public static string SYS_Path_Setup_vStructure;

	public static string SYS_Path_COM_vStructure;

	public const string SYS_NAME_KCS_AUTHOR_HO_VIET_HUNG = "Hồ Việt Hùng";

	public static string SYS_SERECKEY_FOR_FIREBASE_PUSHER;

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

	public const string SYS_TEXT_Soft_REG_Name_RCB = "RCB";

	public const string SYS_TEXT_Soft_REG_Name_RCCd = "RCCd";

	public const string SYS_TEXT_Soft_REG_Name_RCCd_Lite = "RCCd_Lite";

	public const string SYS_TEXT_Soft_REG_Name_RCS = "RCS";

	public const string SYS_TEXT_Soft_REG_Name_IFDe = "IFDe";

	public const string SYS_TEXT_Soft_REG_Name_PFDe = "PFDe";

	public const string SYS_TEXT_Soft_REG_Name_VCT = "VCT";

	public const string SYS_TEXT_Soft_REG_Name_Plotter = "KCS Plotter";

	public const string SYS_TEXT_Soft_REG_Name_CTK = "CTK";

	public const string SYS_TEXT_Soft_REG_Name_SFD = "KCS SFD";

	public const string SYS_TEXT_Soft_REG_Name_KCS_LAT = "KCS LAT";

	public const string SYS_TEXT_Soft_REG_Name_QuickDraw = "QuickDraw";

	public const string SYS_TEXT_Soft_REG_Name_KSP = "KSP";

	public const string SYS_TEXT_Soft_REG_Name_DesignDefine = "DesignDefine";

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

	public static ArrayList SYS_KCS_CONFIG_Fi_Array;

	public static string SYS_KCS_CONFIG_FILE_STYLE;

	public static decimal SYS_KCS_CONFIG_TEXT_HEIGHT;

	public static decimal SYS_KCS_CONFIG_TEXT_HEIGHT_MID;

	public static decimal SYS_KCS_CONFIG_TEXT_HEIGHT_BIG;

	public static decimal SYS_KCS_CONFIG_Text_Space;

	public static decimal SYS_KCS_CONFIG_Text_WidthFactor;

	public static decimal SYS_KCS_CONFIG_DIM_Space;

	public static decimal SYS_KCS_CONFIG_DIM_Foot;

	public static decimal SYS_KCS_CONFIG_DIM_Ext;

	public static decimal SYS_KCS_CONFIG_BorderGap;

	public static int SYS_KCS_CONFIG_Bar_BendingRadius;

	public static int SYS_KCS_CONFIG_SectionSymbol_Lenght;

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

	internal static clsSYS_VAR hxy06x6eLtWJ6MNywOs2;

	static clsSYS_VAR()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		SYS_SERVER_NAME = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27506);
		SYS_Path_Setup_vStructure = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27556);
		SYS_Path_COM_vStructure = SYS_Path_Setup_vStructure + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27588);
		SYS_SERECKEY_FOR_FIREBASE_PUSHER = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27600);
		SYS_Protect_Key_v2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27664);
		SYS_Protect_Key_v3 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27728);
		SYS_Protect_Key_v4 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(27862);
		SYS_Link_API_KCS_SignIn = SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28052);
		SYS_Link_API_KCS_CreateAccount = SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28082);
		SYS_Link_API_KCS_ActiveAccount = SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28128);
		SYS_Link_API_KCS_VipMemberAddExp = SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28174);
		SYS_Link_API_KCS_UploadImage_v1 = SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28226);
		SYS_Link_API_KCS_Login_byLisence = SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28268);
		SYS_Link_API_Soft_Get_Softlist_Short = SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28318);
		SYS_Link_API_Soft_Get_SoftInfo = SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28366);
		SQL_KCS_ServerName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28410);
		SQL_KCS_UserName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28442);
		SQL_KCS_Password = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28466);
		SQL_KCS_DatabaseName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28442);
		SQL_Data_ServerName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28506);
		SQL_Data_UserName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28556);
		SQL_Data_Password = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28570);
		SQL_Data_DatabaseName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28606);
		SQL_KCM_ServerName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28632);
		SQL_KCM_UserName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28656);
		SQL_KCM_Password = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28670);
		SQL_KCM_DatabaseName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28656);
		SYS_BunnyCDN_StorageZoneName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28706);
		SYS_BunnyCDN_Password = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28740);
		SYS_Define_ImageExt_Array = new List<string>(new string[6]
		{
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28826),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28836),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28846),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28856),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28866),
			LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28878)
		});
		SYS_Dialog_Result_Array = new ArrayList();
		SYS_Dialog_Result_Array_1 = new ArrayList();
		SYS_VALUE_NullTime = new DateTime(1970, 1, 1, 1, 1, 1);
		SYS_CAD_DIMSTYLE = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28890);
		SYS_CAD_TextH_SM = 62.5m;
		SYS_CAD_TextH_BIG = 125m;
		SYS_CAD_TextH_MID = 100m;
		SYS_CAD_TextFoot = 20m;
		SYS_CAD_TextWF = 0.75m;
		SYS_CAD_DimFoot1 = 200m;
		SYS_CAD_DimFoot2 = 150m;
		SYS_CAD_Style_CheckArray = new ArrayList();
		File_KCS_Config = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28912);
		SYS_File_Style_Default = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26776);
		SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8046);
		SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8056);
		SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = 40;
		SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = 12;
		SYS_KCS_CONFIG_Detail_ChieuDaiNeo = 30;
		SYS_KCS_CONFIG_Detail_Cover_PhanThan = 25;
		SYS_KCS_CONFIG_Detail_Cover_PhanMong = 40;
		SYS_KCS_CONFIG_Detail_Cover_San = 20;
		SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = 10;
		SYS_KCS_CONFIG_Detail_LotMong_T1 = 100;
		SYS_KCS_CONFIG_Detail_LotMong_T2 = 100;
		SYS_KCS_CONFIG_THONGKE_Lamtron_TK = 2;
		SYS_KCS_CONFIG_THONGKE_Lamtron_THT = 1;
		SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = true;
		SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;
		SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = 5m;
		SYS_KCS_CONFIG_Fi_Array = new ArrayList();
		SYS_KCS_CONFIG_FILE_STYLE = SYS_File_Style_Default;
		SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
		SYS_KCS_CONFIG_TEXT_HEIGHT_MID = 4m;
		SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = 5m;
		SYS_KCS_CONFIG_Text_Space = 1m;
		SYS_KCS_CONFIG_Text_WidthFactor = 0.7m;
		SYS_KCS_CONFIG_DIM_Space = 2m;
		SYS_KCS_CONFIG_DIM_Foot = 8m;
		SYS_KCS_CONFIG_DIM_Ext = 1.5m;
		SYS_KCS_CONFIG_BorderGap = 15m;
		SYS_KCS_CONFIG_Bar_BendingRadius = 30;
		SYS_KCS_CONFIG_SectionSymbol_Lenght = 6;
		SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh = 1;
		SYS_ID_KCS_CONFIG_TongHopCotThep_02_TheoDuongKinh = 2;
	}

	public clsSYS_VAR()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static ArrayList Return_OnlineLisence_Type_Array()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28992));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29044));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29090));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29150));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29196));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29234));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29278));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29306));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29400));
		arrayList.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29480));
		return arrayList;
	}

	public static string Return_OnlineLisence_Type_Name_by_ID(int id)
	{
		string result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(28992);
		switch (id)
		{
		case 91:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29306);
			break;
		case 92:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29400);
			break;
		case 93:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29480);
			break;
		case 1:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29044);
			break;
		case 2:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29090);
			break;
		case 3:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29150);
			break;
		case 4:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29196);
			break;
		case 5:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29234);
			break;
		case 6:
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29278);
			break;
		}
		return result;
	}

	public static int Return_OnlineLisence_Type_ID_by_Name(string name)
	{
		int result = 0;
		switch (_003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D.ComputeStringHash(name))
		{
		case 1153314873u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29196), TextCompare: false) == 0)
			{
				result = 4;
			}
			break;
		case 858986093u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29400), TextCompare: false) == 0)
			{
				result = 92;
			}
			break;
		case 531529272u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29044), TextCompare: false) == 0)
			{
				result = 1;
			}
			break;
		case 293509131u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29306), TextCompare: false) == 0)
			{
				result = 91;
			}
			break;
		case 3685514229u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29480), TextCompare: false) == 0)
			{
				result = 93;
			}
			break;
		case 3507022122u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29150), TextCompare: false) == 0)
			{
				result = 3;
			}
			break;
		case 3275945735u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29278), TextCompare: false) == 0)
			{
				result = 6;
			}
			break;
		case 2322581160u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29090), TextCompare: false) == 0)
			{
				result = 2;
			}
			break;
		case 1215335150u:
			if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(29234), TextCompare: false) == 0)
			{
				result = 5;
			}
			break;
		}
		return result;
	}

	internal static bool dPv5Tf6eS6yRRnrhbwYh()
	{
		return hxy06x6eLtWJ6MNywOs2 == null;
	}

	internal static clsSYS_VAR QF4w3i6eV1DRvTLR6oWb()
	{
		return hxy06x6eLtWJ6MNywOs2;
	}
}
