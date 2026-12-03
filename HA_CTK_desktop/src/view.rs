use super::{App, Beam, Settings, calculation, move_row};
use eframe::egui::{self, Color32, Stroke, Vec2};

// Values recovered from the original CtkMainForm/CtkQuickCalculator XAML.
// Keep them centralized so every dialog follows the same KCS theme.
const KCS_DARK_PRIMARY: Color32 = Color32::from_rgb(56, 142, 60); // #388E3C
#[allow(dead_code)]
const KCS_PRIMARY: Color32 = Color32::from_rgb(76, 175, 80); // #4CAF50
const KCS_GROUP_GREEN: Color32 = Color32::from_rgb(102, 170, 95); // #66AA5F
const KCS_LIGHT_PRIMARY: Color32 = Color32::from_rgb(200, 230, 201); // #C8E6C9
const KCS_TEXT_PRIMARY: Color32 = Color32::from_rgb(33, 33, 33); // #212121
const KCS_TEXT_SECONDARY: Color32 = Color32::from_rgb(105, 105, 105); // DimGray
#[allow(dead_code)]
const KCS_TEXT_GRAY: Color32 = Color32::from_rgb(49, 83, 100); // #315364
#[allow(dead_code)]
const KCS_TEXT_MUTE: Color32 = Color32::from_rgb(228, 228, 228); // #E4E4E4
#[allow(dead_code)]
const KCS_TEXT_LINK: Color32 = Color32::from_rgb(17, 103, 177); // #1167B1
#[allow(dead_code)]
const KCS_TEXT_LINK_HOVER: Color32 = Color32::from_rgb(144, 224, 239); // #90E0EF
const KCS_ACCENT: Color32 = Color32::from_rgb(139, 195, 74); // #8BC34A
#[allow(dead_code)]
const KCS_DIVIDER: Color32 = Color32::from_rgb(240, 240, 240); // #F0F0F0
const KCS_DANGER: Color32 = Color32::from_rgb(237, 27, 36); // #ED1B24
#[allow(dead_code)]
const KCS_DANGER_LIGHT: Color32 = Color32::from_rgb(255, 124, 129); // #FF7C81
const KCS_DANGER_DARK: Color32 = Color32::from_rgb(179, 2, 8); // #B30208
#[allow(dead_code)]
const KCS_WARNING: Color32 = Color32::from_rgb(255, 202, 0); // #FFCA00
#[allow(dead_code)]
const KCS_WARNING_DARK: Color32 = Color32::from_rgb(255, 140, 0); // #FF8C00
const KCS_SUCCESS: Color32 = Color32::from_rgb(13, 110, 253); // #0D6EFD
const KCS_SUCCESS_LIGHT: Color32 = Color32::from_rgb(168, 203, 254); // #A8CBFE
#[allow(dead_code)]
const KCS_SUCCESS_DARK: Color32 = Color32::from_rgb(9, 75, 172); // #094BAC
#[allow(dead_code)]
const KCS_INFO: Color32 = Color32::from_rgb(0, 201, 243); // #00C9F3
#[allow(dead_code)]
const KCS_SECONDARY: Color32 = Color32::from_rgb(113, 130, 150); // #718296
const KCS_BG_GRAY: Color32 = Color32::from_rgb(235, 236, 240); // #EBECF0
const KCS_BG_WHITE: Color32 = Color32::WHITE;
#[allow(dead_code)]
const KCS_BG_LIGHT: Color32 = Color32::from_rgb(249, 249, 249); // #F9F9F9
#[allow(dead_code)]
const KCS_BG_INPUT_ZONE: Color32 = Color32::from_rgb(219, 212, 104); // #DBD468, source opacity 0.1
const KCS_TYPE_BACKGROUND: Color32 = Color32::from_rgb(236, 235, 239); // #ECEBEF
const KCS_TYPE_GRID: Color32 = Color32::from_rgb(167, 193, 160); // #A7C1A0
#[allow(dead_code)]
const KCS_THEME_HEADER: Color32 = Color32::from_rgb(37, 130, 13); // #25820D
#[allow(dead_code)]
const KCS_THEME_HOVER_START: Color32 = Color32::from_rgb(45, 140, 204); // #2D8CCC
#[allow(dead_code)]
const KCS_THEME_HOVER_END: Color32 = Color32::from_rgb(97, 135, 161); // #6187A1

// Exact dialog schema recovered from the shipped CTK XAML.  These are UI
// contracts only; event semantics for the two edit forms remain unresolved.
#[allow(dead_code)]
pub(super) const ORIGINAL_CTK_MAIN_FORM_TITLE: &str = "Thống kê";
pub(super) const ORIGINAL_WORKBENCH_TITLE: &str = "HA CTK - Phần mềm thống kê cốt thép";
pub(super) const ORIGINAL_WORKBENCH_SIZE: [f32; 2] = [550.0, 670.0];
pub(super) const ORIGINAL_QUICK_WINDOW_TITLE: &str = "Tính nhanh";
pub(super) const ORIGINAL_QUICK_HEADER_TITLE: &str = "Quick Calculator";
pub(super) const ORIGINAL_TYPE_WINDOW_TITLE: &str = "Loại thống kê";
pub(super) const ORIGINAL_TYPE_HEADER_TITLE: &str = "Chọn loại thống kê";
pub(super) const ORIGINAL_EXPORT_WINDOW_SIZE: [f32; 2] = [300.0, 140.0];
pub(super) const ORIGINAL_SETTINGS_WINDOW_SIZE: [f32; 2] = [510.0, 320.0];
pub(super) const ORIGINAL_TYPE_WINDOW_SIZE: [f32; 2] = [600.0, 600.0];
#[allow(dead_code)]
pub(super) const ORIGINAL_SIMPLE_BEAM_WIDTH: f32 = 550.0;
#[allow(dead_code)]
pub(super) const ORIGINAL_SIMPLE_BEAM_FIELDS: [&str; 10] = [
    "Tên cấu kiện", "Số lượng", "Chiều dài, L (mm)", "Chiều rộng, B (mm)",
    "Chiều rộng, H (mm)", "n1", "ø1", "n2", "ø2", "ø3/@3",
];
#[allow(dead_code)]
pub(super) const ORIGINAL_CTM_WINDOW_TITLE: &str = "Hiệu chỉnh 1 cấu kiện";
#[allow(dead_code)]
pub(super) const ORIGINAL_CTM_HEADER_TITLE: &str = "Hiệu chỉnh thống kê";
#[allow(dead_code)]
pub(super) const ORIGINAL_CTM_FIELD_ORDER: [&str; 18] = [
    "SH", "DK", "SL1", "SLCK", "L1", "L2", "L3", "L4", "L5", "L6", "L7", "M", "R",
    "D", "H", "A", "A1", "A2",
];
#[allow(dead_code)]
pub(super) const ORIGINAL_TKM_WINDOW_TITLE: &str = "Hiệu chỉnh nhiều";
#[allow(dead_code)]
pub(super) const ORIGINAL_TKM_FIELD_ORDER: [&str; 4] = ["SH", "DK", "SL1", "SLCK"];

// Common WPF dialog contracts recovered from the original kcs_common_wpf
// XAML. These records describe geometry and window metadata only. They are
// reusable UI/dictionary facts; event semantics remain placeholders until a
// matching handler is confirmed by static evidence or runtime observation.
#[derive(Clone, Copy, Debug)]
#[allow(dead_code)]
pub(super) struct OriginalCommonDialog {
    pub(super) id: &'static str,
    pub(super) title: &'static str,
    pub(super) width: Option<f32>,
    pub(super) height: Option<f32>,
    pub(super) max_width: Option<f32>,
    pub(super) max_height: Option<f32>,
    pub(super) topmost: bool,
}

#[allow(dead_code)]
pub(super) const ORIGINAL_COMMON_DIALOGS: &[OriginalCommonDialog] = &[
    OriginalCommonDialog { id: "vAbout", title: "vAbout", width: Some(360.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vContent_Editor", title: "vContent_Editor", width: Some(800.0), height: Some(600.0), max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vInputBox", title: "vInputBox", width: Some(500.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vMat_Editor", title: "vMat_Editor", width: Some(300.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vMat_Manager", title: "vMat_Manager", width: Some(560.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vMessageBox", title: "vMessageBox", width: Some(400.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vNotification", title: "vNotification", width: Some(300.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vProgressBar", title: "vProgressBar", width: Some(400.0), height: None, max_width: None, max_height: None, topmost: true },
    OriginalCommonDialog { id: "vSelect_CheckList", title: "vSelect_CheckList", width: Some(350.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vSelect_Date", title: "vSelect_Date", width: Some(400.0), height: Some(240.0), max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vSelect_Rebar", title: "vSelect_Rebar", width: Some(240.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vSelect_User", title: "vSelect_User", width: Some(500.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vSelect_Version", title: "vSelect_Version", width: Some(400.0), height: None, max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vSelectCombo", title: "vSelectCombo", width: Some(400.0), height: Some(240.0), max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "vShow_Image", title: "vShow_Image", width: None, height: None, max_width: Some(600.0), max_height: Some(600.0), topmost: false },
    OriginalCommonDialog { id: "Form_Templete", title: "Form_Templete", width: Some(500.0), height: Some(580.0), max_width: None, max_height: None, topmost: false },
    OriginalCommonDialog { id: "Form_Template_Empty", title: "Form_Template_Empty", width: Some(400.0), height: None, max_width: None, max_height: None, topmost: false },
];

// UserControl contracts are kept separate from windows because these controls
// are embedded by several CTK forms. The event names come directly from XAML;
// they do not imply reconstructed behavior.
#[derive(Clone, Copy, Debug)]
#[allow(dead_code)]
pub(super) struct OriginalControlContract {
    pub(super) id: &'static str,
    pub(super) root: &'static str,
    pub(super) width: Option<f32>,
    pub(super) height: Option<f32>,
    pub(super) opacity: Option<f32>,
    pub(super) xaml_events: &'static str,
}

#[allow(dead_code)]
pub(super) const ORIGINAL_CONTROL_CONTRACTS: &[OriginalControlContract] = &[
    OriginalControlContract { id: "ctk_2024.ctr_Body", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "MouseLeftButtonDown=generatedMethod_0015" },
    OriginalControlContract { id: "ctk_2024.ctr_Header", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "MouseLeftButtonDown=AFPgdqc7W" },
    OriginalControlContract { id: "ctk_2024.ctr_Notification", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "" },
    OriginalControlContract { id: "ctk_common.ctr_Body", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "MouseLeftButtonDown=Body_MouseLeftButtonDown" },
    OriginalControlContract { id: "ctk_common.ctr_Header", root: "UserControl", width: None, height: Some(35.0), opacity: None, xaml_events: "MouseLeftButtonDown=Header_MouseLeftButtonDown" },
    OriginalControlContract { id: "kcs_common_wpf.ctrCanvas", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "" },
    OriginalControlContract { id: "kcs_common_wpf.ctrCanvas_v2", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "" },
    OriginalControlContract { id: "kcs_common_wpf.ctrContentUnit_Image", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "MouseLeftButtonDown=ImageUnit_MouseDown" },
    OriginalControlContract { id: "kcs_common_wpf.ctrContentUnit_Text", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "MouseLeftButtonDown=generatedMethod_1043; LostFocus=generatedMethod_1044; PreviewKeyDown=generatedMethod_1045" },
    OriginalControlContract { id: "kcs_common_wpf.ctrRebarBlock", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "Loaded=RebarBlock_Loaded; MouseLeftButtonDown=ute35LdpKG" },
    OriginalControlContract { id: "kcs_common_wpf.ctrSearchBox", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "TextChanged=generatedMethod_1025; Click=generatedMethod_1026" },
    OriginalControlContract { id: "kcs_common_wpf.ctrTagControl", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "" },
    OriginalControlContract { id: "kcs_common_wpf.ctrTextblock", root: "UserControl", width: None, height: None, opacity: None, xaml_events: "Loaded=Vp7320ZLZP; MouseLeftButtonDown=generatedMethod_1032; LostFocus=generatedMethod_1034; PreviewKeyDown=generatedMethod_1033" },
    OriginalControlContract { id: "kcs_common_wpf.ctrToastControl", root: "UserControl", width: Some(200.0), height: None, opacity: Some(0.0), xaml_events: "" },
];

// Named fields exposed by the original frmMain XAML connector. The names and
// control kinds are verified metadata, not guesses about calculation logic.
#[derive(Clone, Copy, Debug)]
#[allow(dead_code)]
pub(super) struct OriginalMainFieldContract {
    pub(super) id: &'static str,
    pub(super) control_type: &'static str,
}

#[allow(dead_code)]
pub(super) const ORIGINAL_MAIN_FIELDS: &[OriginalMainFieldContract] = &[
    OriginalMainFieldContract { id: "borMain", control_type: "Border" },
    OriginalMainFieldContract { id: "lblForm_Title", control_type: "TextBlock" },
    OriginalMainFieldContract { id: "chk_option", control_type: "CheckBox" },
    OriginalMainFieldContract { id: "txtCK_Name", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtCK_Num", control_type: "TextBox" },
    OriginalMainFieldContract { id: "L1", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "L2", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "L3", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "L4", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "L5", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "L6", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "L7", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "M", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "R", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "D", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "H", control_type: "RowDefinition" },
    OriginalMainFieldContract { id: "picType", control_type: "Image" },
    OriginalMainFieldContract { id: "txtSH", control_type: "TextBox" },
    OriginalMainFieldContract { id: "chkPower_Insert", control_type: "CheckBox" },
    OriginalMainFieldContract { id: "txtFi", control_type: "TextBox" },
    OriginalMainFieldContract { id: "lblSL", control_type: "Label" },
    OriginalMainFieldContract { id: "txtSL", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtAo", control_type: "TextBox" },
    OriginalMainFieldContract { id: "lblL1", control_type: "Label" },
    OriginalMainFieldContract { id: "txtL1", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtL2", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtL3", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtL4", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtL5", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtL6", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtL7", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtM", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtR", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtD", control_type: "TextBox" },
    OriginalMainFieldContract { id: "txtH", control_type: "TextBox" },
    OriginalMainFieldContract { id: "VScrollBar1", control_type: "ScrollViewer" },
    OriginalMainFieldContract { id: "Stack_ThongKe", control_type: "StackPanel" },
];

// Other CTK windows expose these named controls through their generated
// connectors. Keeping the names here lets the Rust UI grow without inventing
// bindings or event behavior that REA has not confirmed.
#[derive(Clone, Copy, Debug)]
#[allow(dead_code)]
pub(super) struct OriginalDialogFieldGroup {
    pub(super) id: &'static str,
    pub(super) fields: &'static [&'static str],
}

#[allow(dead_code)]
pub(super) const ORIGINAL_DIALOG_FIELD_GROUPS: &[OriginalDialogFieldGroup] = &[
    OriginalDialogFieldGroup {
        id: "ctk_common.vSetting",
        fields: &[
            "borMain", "lblForm_Title", "txt_L_Steel", "txt_R_Steel", "myImage",
            "btn_Get_L", "btn_Get_N", "chk_Dim", "chk_Input", "butOK", "img_L_Steel",
            "img_R_Steel",
        ],
    },
    OriginalDialogFieldGroup {
        id: "ctk_common.vExportStatus",
        fields: &["borMain", "StatusTextBlock", "ExportProgressBar"],
    },
    OriginalDialogFieldGroup {
        id: "ctk_common.vQuickCal",
        fields: &[
            "borMain", "lblForm_Title", "txtSoBiChia", "lblKetQua", "radRound_Up",
            "radRound_Nomal", "chkAdd1", "butOK",
        ],
    },
    OriginalDialogFieldGroup {
        id: "ctk_2024.frmQuickCal",
        fields: &[
            "borMain", "lblForm_Title", "txtSoBiChia", "lblKetQua", "radRound_Up",
            "radRound_Nomal", "chkAdd1",
        ],
    },
    OriginalDialogFieldGroup {
        id: "ctk_2024.frmSimplyBeam",
        fields: &[
            "borMain", "lblForm_Title", "txtName", "txtSoluong", "txtL", "txtB", "txtH",
            "cboMDX_N1", "cboMDX_F1", "cboMDX_N2", "cboMDX_F2", "cboMDX_F3", "txtA3",
            "Canvas_Matcat",
        ],
    },
    OriginalDialogFieldGroup {
        id: "ctk_2024.frmType",
        fields: &[
            "borMain", "lblForm_Title", "picT1", "picT3", "picT5", "picT7", "picT8",
            "picT11", "picT12", "picT13", "picT14", "picT15", "picT16", "picT17",
            "picT19", "picT20", "picT21", "picT22", "picT23", "picT24", "picT25",
            "picT26", "picT27", "picT28", "picT29", "picT30", "picT31", "picT32",
            "picT33", "picT34", "picT36", "picT37", "picT38", "picT39", "picT40",
            "picT41", "picT42", "picT43", "picT44", "picT45", "picT46", "picT47",
            "picT49", "picT51", "picT52", "picT54", "picT57", "picT58", "picT61",
            "picT63", "picT64", "picT67",
        ],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vAbout",
        fields: &[
            "borMain", "lblForm_Title", "lblSoftName", "lblSoftFullName", "lblVersion",
            "lblLisenceMode", "stpExpdate", "lblExpdate", "lblAuthor",
        ],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vContent_Editor",
        fields: &["borMain", "lblForm_Title", "txtName", "scrItems", "gridContent", "chkIsStatus"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vInputBox",
        fields: &["borMain", "lblForm_Title", "lblMessage", "txtInput", "chkOption"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vMat_Editor",
        fields: &[
            "borMain", "lblForm_Title", "cboDesign_CODE", "cboMat_Type", "txtName", "lblRb",
            "txtRb", "lblRbt", "txtRbt", "lblRbser", "txtRbser", "lblRbtser", "txtRbtser",
            "lblfck", "txtfck", "lblfcu", "txtfcu", "lblecu", "txtecu", "lblRs", "txtRs",
            "lblRsc", "txtRsc", "lblRsw", "txtRsw", "lblFyk", "txtFyk", "lblF", "txtF",
            "lblE", "txtE",
        ],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vMat_Manager",
        fields: &["borMain", "lblForm_Title", "cboDesign_CODE", "cboMat_Type", "gridMain", "butAddMat"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vMessageBox",
        fields: &["borMain", "lblForm_Title", "imgMain", "txtMessage", "butYes", "butNo", "butCancel"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vNotification",
        fields: &["borMain", "lblApp_title", "txtMessage_Title", "txtMessage_Content"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vProgressBar",
        fields: &["borMain", "lblForm_Title", "lblProgress", "progressBar"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vSelect_CheckList",
        fields: &["borMain", "lblForm_Title", "lblContent", "grpMain", "ListCheckbox", "butSelect_All"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vSelect_Date",
        fields: &["borMain", "lblForm_Title", "grpMain", "dpSDate"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vSelect_Rebar",
        fields: &["borMain", "lblForm_Title", "cboFi", "lblInfo", "txtN_A", "chkApply_to_All"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vSelect_User",
        fields: &[
            "borMain", "lblForm_Title", "gridName", "txtName", "lblTextHint", "txtSearch",
            "lstSearchList", "lstSelectedList",
        ],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vSelect_Version",
        fields: &["borMain", "lblForm_Title", "cboSoft", "grpMain", "lstCheckBox"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vSelectCombo",
        fields: &["borMain", "lblForm_Title", "grpMain", "cboSelect"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.vShow_Image",
        fields: &["borMain", "lblForm_Title", "imgMain"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.Form_Templete",
        fields: &["borMain"],
    },
    OriginalDialogFieldGroup {
        id: "kcs_common_wpf.Form_Template_Empty",
        fields: &["borMain", "lblForm_Title"],
    },
];

// Event bindings present in the original frmMain XAML. This is a UI contract
// for future wiring; it intentionally does not claim reconstructed behavior.
#[allow(dead_code)]
pub(super) const ORIGINAL_MAIN_XAML_EVENTS: &[&str] = &[
    "Loaded=FrmMain_Loaded",
    "Closed=FrmMain_Closed",
    "PreviewKeyDown=FrmMain_PreviewKeyDown",
    "Click=BtnClose_Click",
    "Click=MenuNew_Click",
    "Click=MenuOpen_Click",
    "Click=MenuSave_Click",
    "Click=MenuSaveAs_Click",
    "Click=MenuImport_Click",
    "Click=MenuExport_Click",
    "Click=MenuExit_Click",
    "Click=MenuCopyChenThongKe_Click",
    "Click=MenuThemDamDonGian_Click",
    "Click=MenuCaiDat_Click",
    "Click=MenuXuatExcel_Click",
    "Click=MenuMaxSize_Click",
    "Click=MenuMiniSize_Click",
    "Click=BtnThemCauKien_Click",
    "Click=BtnSuaCauKien_Click",
    "Click=BtnXoaCauKien_Click",
    "Click=BtnDiChuyenLen_Click",
    "Click=BtnDiChuyenXuong_Click",
    "Click=BtnThemThongKe_Click",
    "Click=BtnSuaThongKe_Click",
    "Click=BtnXoaThongKe_Click",
    "Click=BtnLayNhanhChieuDai_Click",
    "Checked=ChkPowerInsert_CheckedChanged",
    "Click=ChkPowerInsert_Click",
    "Unchecked=ChkPowerInsert_CheckedChanged",
    "TextChanged=TxtFi_TextChanged",
    "Click=BtnTinhNhanhSoLuong_Click",
    "PreviewKeyDown=VScrollBar1_PreviewKeyDown",
    "PreviewMouseDown=VScrollBar1_PreviewMouseDown",
    "Click=BtnHoanThanh_Click",
    "Click=BtnHuyBo_Click",
];

// Menu captions, shortcuts and visible button hints from frmMain.xaml.
// These strings are presentation contracts; command bodies remain separate.
#[allow(dead_code)]
pub(super) const ORIGINAL_MAIN_MENU_ITEMS: &[&str] = &[
    "File|New|Ctrl+N|FileOutline",
    "File|Open|Ctrl+O|FolderOpen",
    "File|Save|Ctrl+S|ContentSave",
    "File|Save As|Ctrl+Shift+S|ContentSaveAll",
    "File|Import (*.ctk5)|Ctrl+I|",
    "File|Export|Ctrl+E|FileExport",
    "File|Exit||ExitToApp",
    "Công cụ|Copy và chèn thống kê||ContentCopy",
    "Công cụ|Thêm dầm đơn giản||",
    "Công cụ|Cài đặt||Settings",
    "Xuất file|Xuất Excel||FileExcelBox",
    "Kích thước|Max Size||",
    "Kích thước|Mini Size||",
];

#[allow(dead_code)]
pub(super) const ORIGINAL_MAIN_BUTTON_TOOLTIPS: &[&str] = &[
    "Thêm cấu kiện",
    "Sửa cấu kiện",
    "Xóa cấu kiện",
    "Di chuyển lên",
    "Di chuyển xuống",
    "Thêm thống kê",
    "Sửa thống kê",
    "Xóa thống kê",
    "Lấy nhanh chiều dài trong Autocad",
    "Chèn thêm dữ liệu",
    "Tính nhanh số lượng",
];

#[derive(Clone, Copy, Debug)]
#[allow(dead_code)]
pub(super) struct OriginalDialogEventContract {
    pub(super) id: &'static str,
    pub(super) events: &'static [&'static str],
}

#[allow(dead_code)]
pub(super) const ORIGINAL_DIALOG_XAML_EVENTS: &[OriginalDialogEventContract] = &[
    OriginalDialogEventContract {
        id: "ctk_common.vQuickCal",
        events: &[
            "Click=Cancel_Click", "TextChanged=Input_TextChanged", "Click=Complete_Click",
        ],
    },
    OriginalDialogEventContract {
        id: "ctk_2024.frmQuickCal",
        events: &[
            "Click=Cancel_Click", "TextChanged=Input_TextChanged", "Click=Complete_Click",
        ],
    },
    OriginalDialogEventContract {
        id: "ctk_common.vSetting",
        events: &[
            "Loaded=generatedMethod_0263", "Click=h6UFFaa1VZ", "Click=generatedMethod_0262",
            "Click=generatedMethod_0261",
        ],
    },
    OriginalDialogEventContract {
        id: "ctk_2024.frmSimplyBeam",
        events: &[
            "Closing=Beam_Closing", "Loaded=Beam_Loaded", "Click=Cancel_Click",
            "TextChanged=Width_TextChanged", "TextChanged=Height_TextChanged",
            "PreviewMouseWheel=ComboBox_PreviewMouseWheel",
            "SelectionChanged=MDX_N1_SelectionChanged",
            "SelectionChanged=MDX_F1_SelectionChanged",
            "SelectionChanged=MDX_N2_SelectionChanged",
            "SelectionChanged=MDX_F2_SelectionChanged",
            "SelectionChanged=MDX_F3_SelectionChanged", "TextChanged=A3_TextChanged",
            "Click=Complete_Click",
        ],
    },
    OriginalDialogEventContract {
        id: "ctk_2024.frmType",
        events: &["Closing=Form_Closing", "Click=Cancel_Click"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vAbout",
        events: &["Click=generatedMethod_1126", "Click=generatedMethod_1127", "Click=OBECpaxy4l"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vContent_Editor",
        events: &[
            "Click=generatedMethod_1055", "Click=generatedMethod_1056", "Click=AddYouTube_Click",
            "Click=Delete_Click", "Click=SaveAndExit_Click",
        ],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vInputBox",
        events: &["Click=generatedMethod_1132"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vMat_Editor",
        events: &[
            "Loaded=MaterialEditor_Loaded", "SelectionChanged=generatedMethod_1090",
            "Click=generatedMethod_1089",
        ],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vMat_Manager",
        events: &[
            "Loaded=MaterialManager_Loaded", "SelectionChanged=generatedMethod_1098",
            "Click=tlyaUBGpLp", "Click=generatedMethod_1096", "Click=Confirm_Click",
        ],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vMessageBox",
        events: &["Loaded=generatedMethod_1138", "Click=ymwC9AAIYH", "Click=generatedMethod_1139"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vNotification",
        events: &["Loaded=generatedMethod_1144"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vSelect_CheckList",
        events: &["Click=generatedMethod_1160", "Click=X04GY43TYC", "Click=generatedMethod_1159"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vSelect_Date",
        events: &["Click=generatedMethod_1166"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vSelect_Rebar",
        events: &["Loaded=SelectRebar_Loaded", "Click=generatedMethod_1173"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vSelect_User",
        events: &[
            "TextChanged=generatedMethod_1185", "Click=CloseSearch_Click",
            "SelectionChanged=generatedMethod_1183", "SelectionChanged=generatedMethod_1184",
            "Click=BIKGUUTOh9",
        ],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vSelect_Version",
        events: &["SelectionChanged=RKGROD6AAK", "Click=generatedMethod_1193", "Click=wATRHCN2RV"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vSelectCombo",
        events: &["Click=wdGGN2MSBR"],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.vShow_Image",
        events: &[],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.Form_Templete",
        events: &[],
    },
    OriginalDialogEventContract {
        id: "kcs_common_wpf.Form_Template_Empty",
        events: &["Click=generatedMethod_1116"],
    },
];

// Shared resource keys found in the shipped KCS theme dictionaries. The
// current egui port consumes the palette above; these keys remain available
// for incremental visual parity work without importing WPF behavior.
#[allow(dead_code)]
pub(super) const ORIGINAL_THEME_STYLE_KEYS: &[&str] = &[
    "KCS_PrimaryColor", "KCS_LightPrimaryColor", "KCS_DarkPrimaryColor",
    "KCS_TextPrimaryColor", "KCS_TextSecondaryColor", "KCS_TextGrayColor",
    "KCS_TextMuteColor", "KCS_TextIconColor", "KCS_TextLink", "KCS_TextLinkHover",
    "KCS_AccentColor", "KCS_DeviderColor", "KCS_DangerColor", "KCS_DangerLightColor",
    "KCS_DangerDarkColor", "KCS_WarningColor", "KCS_WarningDarkColor",
    "KCS_SuccessColor", "KCS_SuccessLightColor", "KCS_SuccessDarkColor",
    "KCS_InfoColor", "KCS_SecondaryColor", "KCS_BGWhiteColor", "KCS_BGLightColor",
    "KCS_BGGrayColor", "KCS_BGInputZone", "KCS_PrimaryButton", "KCS_SuccessButton",
    "KCS_WhiteButton", "KCS_DangerButton", "KCS_InfoButton", "KCS_CloseButton",
    "KCS_CloseButton_Red", "KCS_FlatButton", "KCS_FlatButtonHover",
    "KCS_FlatButtonHover_Red", "KCS_FlatButtonHover_Primary",
    "KCS_FlatButtonHover_Success", "KCS_SideMenuButton", "KCS_ToggleButton_SideMenu",
    "KCS_LinkButton", "KCS_ToggleButton_SlideButton", "KCS_Label_Success",
    "KCS_Label_Info", "KCS_Label_Danger", "KCS_Label_Primary", "KCS_FlatTextbox",
    "KCS_FlatPassword", "KCS_Textbox_NoBorder", "KCS_DropShadow", "KCS_Border_Card",
    "KCS_Border_Card_Light", "KCS_Border_Card_Gray", "KCS_Border_Card_LightGreen",
    "KCS_FormHeadButton", "CircularButtonStyle", "ctr_HeaderStyle", "ctr_BodyStyle",
];

// WinForms dialogs still used by the original kcs_common assembly. Their
// geometry and action names are recovered from the Designer source and RESX;
// this record keeps them available as independent Rust UI placeholders.
#[derive(Clone, Copy, Debug)]
#[allow(dead_code)]
pub(super) struct OriginalWinFormsDialogContract {
    pub(super) id: &'static str,
    pub(super) client_size: [u16; 2],
    pub(super) controls: &'static str,
    pub(super) actions: &'static str,
}

#[allow(dead_code)]
pub(super) const ORIGINAL_WINFORMS_DIALOGS: &[OriginalWinFormsDialogContract] = &[
    OriginalWinFormsDialogContract {
        id: "kcs_common.frmSelect_Combo",
        client_size: [381, 214],
        controls: "grpInside(357x138), cboSelect(313x23), butOk(98x42), butCancel(98x42)",
        actions: "Cancel closes; OK requires SelectedIndex >= 0 and returns selected item",
    },
    OriginalWinFormsDialogContract {
        id: "kcs_common.frmSelect_CheckList",
        client_size: [362, 342],
        controls: "GroupBox1(236x322), lstCOMB(221x260), butCOMB_All(51x25), butCOMB_Clear(51x25), butOk(98x42), butCancel(98x42)",
        actions: "Cancel closes; OK requires checked items; All checks; Clear unchecks",
    },
];

const ORIGINAL_DIALOG_OK_SIZE: [f32; 2] = [80.0, 36.0];
const ORIGINAL_DIALOG_CANCEL_SIZE: [f32; 2] = [60.0, 36.0];

const GREEN: Color32 = KCS_DARK_PRIMARY;
const GROUP_GREEN: Color32 = KCS_GROUP_GREEN;
const TEXT: Color32 = KCS_TEXT_PRIMARY;

fn rect(origin: egui::Pos2, x: f32, y: f32, w: f32, h: f32) -> egui::Rect {
    egui::Rect::from_min_size(origin + Vec2::new(x, y), Vec2::new(w, h))
}
fn text(ui: &egui::Ui, p: egui::Pos2, value: &str) {
    ui.painter().text(
        p,
        egui::Align2::LEFT_CENTER,
        value,
        egui::FontId::proportional(12.0),
        TEXT,
    );
}
fn group(ui: &egui::Ui, bounds: egui::Rect, title: &str) {
    ui.painter().rect_stroke(
        bounds,
        3,
        Stroke::new(1.0, GROUP_GREEN),
        egui::StrokeKind::Inside,
    );
    let layout =
        ui.painter()
            .layout_no_wrap(title.to_owned(), egui::FontId::proportional(12.0), TEXT);
    let p = bounds.min + Vec2::new(8.0, -layout.size().y / 2.0);
    ui.painter().rect_filled(
        egui::Rect::from_min_size(p, layout.size()).expand2(Vec2::new(2.0, 0.0)),
        0,
        Color32::WHITE,
    );
    ui.painter().galley(p, layout, TEXT);
}

pub(super) fn frame_box<R>(
    ui: &mut egui::Ui,
    title: &str,
    min_width: f32,
    add: impl FnOnce(&mut egui::Ui) -> R,
) -> R {
    ui.add_space(5.0);
    let frame = egui::Frame::new()
        .fill(KCS_BG_WHITE)
        .stroke(Stroke::new(1.0, KCS_TEXT_PRIMARY))
        .corner_radius(2)
        .inner_margin(egui::Margin {
            left: 10,
            right: 5,
            top: 10,
            bottom: 5,
        });
    let result = frame.show(ui, |ui| {
        ui.set_min_width(min_width);
        add(ui)
    });
    let bounds = result.response.rect;
    let layout =
        ui.painter()
            .layout_no_wrap(title.to_owned(), egui::FontId::proportional(12.0), TEXT);
    let pos = bounds.min + Vec2::new(8.0, -layout.size().y / 2.0);
    ui.painter().rect_filled(
        egui::Rect::from_min_size(pos, layout.size()).expand2(Vec2::new(2.0, 0.0)),
        0,
        Color32::WHITE,
    );
    ui.painter().galley(pos, layout, TEXT);
    result.inner
}
fn green_button(
    ui: &mut egui::Ui,
    r: egui::Rect,
    icon: Option<&egui::TextureHandle>,
    tip: &str,
) -> bool {
    let clicked = ui
        .place(
            r,
            egui::Button::new("")
                .fill(KCS_DARK_PRIMARY)
                .stroke(Stroke::NONE)
                .corner_radius(4),
        )
        .on_hover_text(tip)
        .clicked();
    if let Some(icon) = icon {
        ui.painter().image(
            icon.id(),
            egui::Rect::from_center_size(r.center(), Vec2::splat(20.0)),
            egui::Rect::from_min_max(egui::pos2(0.0, 0.0), egui::pos2(1.0, 1.0)),
            Color32::WHITE,
        );
    }
    clicked
}

fn icon_button(
    ui: &mut egui::Ui,
    rect: egui::Rect,
    icon: Option<&egui::TextureHandle>,
    color: Color32,
) -> bool {
    let response = ui.put(rect, egui::Button::new("").frame(false));
    if let Some(icon) = icon {
        ui.painter().image(
            icon.id(),
            egui::Rect::from_center_size(rect.center(), Vec2::splat(20.0)),
            egui::Rect::from_min_max(egui::pos2(0.0, 0.0), egui::pos2(1.0, 1.0)),
            color,
        );
    }
    response.clicked()
}

fn menu_button(ui: &mut egui::Ui, label: &str, icon: Option<&egui::TextureHandle>) -> bool {
    let button = match icon {
        Some(icon) => egui::Button::image_and_text(
            egui::Image::new(icon)
                .fit_to_exact_size(Vec2::splat(16.0))
                .tint(TEXT),
            label,
        ),
        None => egui::Button::new(label),
    };
    ui.add(button.frame(false)).clicked()
}

fn close_button(ui: &mut egui::Ui, bounds: egui::Rect) -> bool {
    let response = ui.put(bounds, egui::Button::new("").frame(false));
    let color = if response.hovered() {
        Color32::RED
    } else {
        Color32::WHITE
    };
    let c = bounds.center();
    for (a, b) in [((-5.0, -5.0), (5.0, 5.0)), ((5.0, -5.0), (-5.0, 5.0))] {
        ui.painter().line_segment(
            [c + Vec2::new(a.0, a.1), c + Vec2::new(b.0, b.1)],
            Stroke::new(2.0, color),
        );
    }
    response.clicked()
}
fn input(ui: &mut egui::Ui, r: egui::Rect, value: &mut String, id: &str) -> bool {
    let frame = egui::Frame::new()
        .fill(KCS_BG_WHITE)
        .stroke(Stroke::new(1.0, KCS_TEXT_PRIMARY))
        .corner_radius(3)
        .inner_margin(egui::Margin::symmetric(5, 0));
    ui.place(
        r,
        egui::TextEdit::singleline(value)
            .id_salt(id)
            .frame(frame)
            .desired_width(r.width())
            .min_size(r.size())
            .align(
                if id == "group-quantity"
                    || (id.starts_with("bar-") && id != "bar-1" && id != "bar-4")
                {
                    egui::Align2::RIGHT_CENTER
                } else {
                    egui::Align2::LEFT_CENTER
                },
            ),
    )
    .changed()
}

pub(super) fn text_box(ui: &mut egui::Ui, value: &mut String, size: [f32; 2]) -> egui::Response {
    let frame = egui::Frame::new()
        .fill(KCS_BG_WHITE)
        .stroke(Stroke::new(1.0, KCS_TEXT_PRIMARY))
        .corner_radius(3)
        .inner_margin(egui::Margin::symmetric(5, 0));
    ui.add_sized(
        size,
        egui::TextEdit::singleline(value)
            .frame(frame)
            .align(egui::Align2::LEFT_CENTER),
    )
}

pub(super) fn dialog_buttons(
    ui: &mut egui::Ui,
    ok: Option<&egui::TextureHandle>,
    cancel: Option<&egui::TextureHandle>,
) -> (bool, bool) {
    let mut result = (false, false);
    ui.horizontal(|ui| {
        ui.add_space(((ui.available_width() - 145.0) / 2.0).max(0.0));
        let button = match ok {
            Some(icon) => egui::Button::image_and_text(
                egui::Image::new(icon).fit_to_exact_size(Vec2::splat(16.0)),
                "Hoàn thành",
            ),
            None => egui::Button::new("Hoàn thành"),
        };
        result.0 = ui
            .add_sized(
                ORIGINAL_DIALOG_OK_SIZE,
                button
                    .fill(KCS_SUCCESS)
                    .stroke(Stroke::NONE)
                    .corner_radius(3),
            )
            .clicked();
        let button = match cancel {
            Some(icon) => egui::Button::image_and_text(
                egui::Image::new(icon).fit_to_exact_size(Vec2::splat(16.0)),
                "Hủy bỏ",
            ),
            None => egui::Button::new("Hủy bỏ"),
        };
        result.1 = ui
            .add_sized(
                ORIGINAL_DIALOG_CANCEL_SIZE,
                button
                    .fill(KCS_DANGER)
                    .stroke(Stroke::NONE)
                    .corner_radius(3),
            )
            .clicked();
    });
    result
}

pub(super) fn dialog_header(
    ui: &mut egui::Ui,
    title: &str,
    icon: Option<&egui::TextureHandle>,
    close_icon: Option<&egui::TextureHandle>,
) -> bool {
    let mut close = false;
    egui::Frame::new()
        .fill(GREEN)
        .inner_margin(egui::Margin::symmetric(10, 3))
        .show(ui, |ui| {
            ui.set_min_width(ui.available_width());
            ui.horizontal(|ui| {
                if let Some(icon) = icon {
                    ui.image((icon.id(), Vec2::splat(18.0)));
                }
                ui.label(egui::RichText::new(title).color(Color32::WHITE));
                ui.with_layout(egui::Layout::right_to_left(egui::Align::Center), |ui| {
                    let (bounds, _) =
                        ui.allocate_exact_size(Vec2::splat(20.0), egui::Sense::hover());
                    close = if close_icon.is_some() {
                        icon_button(ui, bounds, close_icon, Color32::WHITE)
                    } else {
                        close_button(ui, bounds)
                    };
                });
            });
        });
    close
}

pub(super) fn popup<R>(
    ctx: &egui::Context,
    id: &'static str,
    title: &str,
    size: [f32; 2],
    mut draw: impl FnMut(&mut egui::Ui) -> R,
) -> R {
    let viewport = egui::ViewportBuilder::default()
        .with_title(title)
        .with_inner_size(size)
        .with_decorations(false)
        .with_resizable(false);
    ctx.show_viewport_immediate(egui::ViewportId::from_hash_of(id), viewport, |ui, _| {
        let frame = ui.max_rect().shrink(5.0);
        ui.painter().rect_filled(frame, 5, KCS_BG_WHITE);
        ui.painter().rect_stroke(
            frame,
            5,
            Stroke::new(1.0, KCS_DARK_PRIMARY),
            egui::StrokeKind::Inside,
        );
        ui.scope_builder(egui::UiBuilder::new().max_rect(frame), |ui| draw(ui)).inner
    })
}

pub(super) fn settings_popup<R>(
    ctx: &egui::Context,
    image: Option<&egui::TextureHandle>,
    mut draw: impl FnMut(&mut egui::Ui) -> R,
) -> R {
    let viewport = egui::ViewportBuilder::default()
        .with_title("Các đoạn không xét")
        .with_inner_size(ORIGINAL_SETTINGS_WINDOW_SIZE)
        .with_decorations(false)
        .with_transparent(true)
        .with_resizable(false);
    ctx.show_viewport_immediate(
        egui::ViewportId::from_hash_of("settings"),
        viewport,
        |ui, _| {
            let origin = ui.max_rect().min;
            let left = rect(origin, 5.0, 5.0, 240.0, 310.0);
            ui.painter().rect_filled(left, 5, KCS_BG_WHITE);
            ui.painter()
                .rect_stroke(left, 5, Stroke::new(1.0, KCS_DARK_PRIMARY), egui::StrokeKind::Inside);
            let result = ui
                .scope_builder(egui::UiBuilder::new().max_rect(left), |ui| draw(ui))
                .inner;
            if let Some(image) = image {
                ui.put(
                    rect(origin, 250.0, 10.0, 250.0, 200.0),
                    egui::Image::new(image).fit_to_exact_size(Vec2::new(250.0, 200.0)),
                );
            }
            result
        },
    )
}

pub fn draw(app: &mut App, ui: &mut egui::Ui) {
    // frmMain.xaml wraps the whole workbench in a 5px rounded Border.
    let root = ui.max_rect().shrink(5.0);
    let o = root.min;
    let w = root.width();
    let h = root.height();
    ui.painter().rect_filled(root, 5, KCS_BG_WHITE);
    ui.painter().rect_stroke(
        root,
        5,
        Stroke::new(1.0, KCS_DARK_PRIMARY),
        egui::StrokeKind::Inside,
    );
    let header = rect(o, 0.0, 0.0, w, 26.0);
    ui.painter().rect_filled(header, 3, GREEN);
    ui.painter().text(
        o + Vec2::new(36.0, 13.0),
        egui::Align2::LEFT_CENTER,
        ORIGINAL_WORKBENCH_TITLE,
        egui::FontId::proportional(12.0),
        Color32::WHITE,
    );
    let icon = rect(o, 12.0, 6.0, 15.0, 14.0);
    if let Some(image) = &app.title_icon {
        ui.put(icon, egui::Image::new(image).fit_to_exact_size(icon.size()));
    }
    let drag = ui.interact(
        rect(o, 0.0, 0.0, w - 36.0, 26.0),
        ui.scope_id().with("header-drag"),
        egui::Sense::drag(),
    );
    if drag.drag_started_by(egui::PointerButton::Primary) {
        ui.ctx().send_viewport_cmd(egui::ViewportCommand::StartDrag);
    }
    if close_button(ui, rect(o, w - 30.0, 0.0, 28.0, 25.0)) {
        ui.ctx().send_viewport_cmd(egui::ViewportCommand::Close);
    }
    let mut action: Option<&str> = None;
    ui.scope_builder(
        egui::UiBuilder::new().max_rect(rect(o, 10.0, 28.0, w - 45.0, 28.0)),
        |ui| {
            ui.style_mut().visuals.widgets.inactive.bg_fill = Color32::WHITE;
            ui.style_mut().visuals.widgets.inactive.bg_stroke = Stroke::NONE;
            ui.horizontal(|ui| {
                ui.menu_button("File", |ui| {
                    for (name, code, icon) in [
                        ("New                         Ctrl+N", "new", "FileOutline"),
                        ("Open                        Ctrl+O", "open", "FolderOpen"),
                        ("Save                         Ctrl+S", "save", "ContentSave"),
                        (
                            "Save As            Ctrl+Shift+S",
                            "save_as",
                            "ContentSaveAll",
                        ),
                        ("Import (*.ctk5)            Ctrl+I", "import", ""),
                        ("Export                       Ctrl+E", "cad", "FileExport"),
                        ("Exit", "exit", "ExitToApp"),
                    ] {
                        if menu_button(ui, name, app.material_icons.get(icon)) {
                            action = Some(code);
                            ui.close();
                        }
                    }
                });
                ui.menu_button("Công cụ", |ui| {
                    if menu_button(
                        ui,
                        "Copy và chèn thống kê",
                        app.material_icons.get("ContentCopy"),
                    ) {
                        action = Some("copy");
                        ui.close();
                    }
                    if ui.button("Thêm dầm đơn giản").clicked() {
                        action = Some("beam");
                        ui.close();
                    }
                    if menu_button(ui, "Cài đặt", app.material_icons.get("Cog")) {
                        action = Some("settings");
                        ui.close();
                    }
                });
                ui.menu_button("Xuất file", |ui| {
                    if menu_button(ui, "Xuất Excel", app.material_icons.get("FileExcelBox")) {
                        action = Some("excel");
                        ui.close();
                    }
                });
                ui.menu_button("Kích thước", |ui| {
                    if ui.button("Max Size").clicked() {
                        action = Some("max");
                        ui.close();
                    }
                    if ui.button("Mini Size").clicked() {
                        action = Some("mini");
                        ui.close();
                    }
                });
            });
        },
    );
    let pin = rect(o, w - 30.0, 29.0, 24.0, 24.0);
    let pin_color = if app.topmost {
        Color32::from_gray(60)
    } else {
        Color32::from_gray(150)
    };
    if let Some(icon) = app.material_icons.get("Pin") {
        ui.painter().image(
            icon.id(),
            egui::Rect::from_center_size(pin.center(), Vec2::splat(20.0)),
            egui::Rect::from_min_max(egui::pos2(0.0, 0.0), egui::pos2(1.0, 1.0)),
            pin_color,
        );
    }
    if ui
        .interact(pin, ui.scope_id().with("topmost"), egui::Sense::click())
        .on_hover_text("Always on Top")
        .clicked()
    {
        app.topmost = !app.topmost;
        ui.ctx()
            .send_viewport_cmd(egui::ViewportCommand::WindowLevel(if app.topmost {
                egui::WindowLevel::AlwaysOnTop
            } else {
                egui::WindowLevel::Normal
            }));
    }
    match action {
        Some("new") if app.confirm_discard() => *app = App::default(),
        Some("open") => app.open(),
        Some("save") => app.save(false),
        Some("save_as") => app.save(true),
        Some("import") => app.import_tk5(),
        Some("excel") => app.export_excel(),
        Some("cad") => app.export_cad(),
        Some("exit") => ui.ctx().send_viewport_cmd(egui::ViewportCommand::Close),
        Some("copy") => app.open_copy_dialog(),
        Some("beam") => app.beam = Some(Beam::default()),
        Some("settings") => match Settings::load() {
            Ok(s) => app.settings = Some(s),
            Err(e) => app.error = e,
        },
        Some("max") => {
            let height = ui
                .ctx()
                .input(|i| i.viewport().monitor_size)
                .map_or(870.0, |size| (size.y - 200.0).max(600.0));
            ui.ctx()
                .send_viewport_cmd(egui::ViewportCommand::InnerSize(egui::vec2(550.0, height)));
        }
        Some("mini") => ui.ctx().send_viewport_cmd(egui::ViewportCommand::InnerSize(
            egui::vec2(
                ORIGINAL_WORKBENCH_SIZE[0],
                ORIGINAL_WORKBENCH_SIZE[1],
            ),
        )),
        _ => {}
    }
    app.ensure_drafts();
    let group_box = rect(o, 12.0, 76.0, 218.0, 125.0);
    let stats_box = rect(o, 12.0, 217.0, 218.0, (h - 233.0).max(200.0));
    group(ui, group_box, "Cấu kiện");
    group(ui, stats_box, "Thống kê");
    let list = rect(
        o,
        236.0,
        76.0,
        (w - 252.0).max(100.0),
        (h - 94.0).max(100.0),
    );
    ui.painter().rect_filled(list, 0, KCS_BG_GRAY);
    if green_button(
        ui,
        rect(o, 36.0, 97.0, 29.0, 29.0),
        app.material_icons.get("Plus"),
        "Thêm cấu kiện",
    ) {
        app.put_draft("1", false);
    }
    if green_button(
        ui,
        rect(o, 84.0, 97.0, 29.0, 29.0),
        app.material_icons.get("Autorenew"),
        "Sửa cấu kiện",
    ) {
        app.put_draft("1", true);
    }
    if green_button(
        ui,
        rect(o, 132.0, 97.0, 29.0, 29.0),
        app.material_icons.get("Minus"),
        "Xóa cấu kiện",
    ) {
        app.remove_selected("1");
    }
    for (y, icon, down) in [(94.0, "ArrowUp", false), (116.0, "ArrowDown", true)] {
        if icon_button(
            ui,
            rect(o, 181.0, y, 27.0, 23.0),
            app.material_icons.get(icon),
            Color32::BLACK,
        ) {
            if let Some(i) = app.selected.and_then(|i| move_row(&mut app.rows, i, down)) {
                app.selected = Some(i);
                app.selected_rows = vec![i];
                app.dirty = true;
            }
        }
    }
    text(ui, o + Vec2::new(36.0, 149.0), "Tên cấu kiện");
    input(
        ui,
        rect(o, 128.0, 137.0, 91.0, 24.0),
        &mut app.group_name,
        "group-name",
    );
    text(ui, o + Vec2::new(36.0, 178.0), "Số lượng");
    input(
        ui,
        rect(o, 128.0, 166.0, 91.0, 24.0),
        &mut app.group_quantity,
        "group-quantity",
    );
    if green_button(
        ui,
        rect(o, 36.0, 236.0, 29.0, 29.0),
        app.material_icons.get("Plus"),
        "Thêm thống kê",
    ) {
        app.put_draft("2", false);
    }
    if green_button(
        ui,
        rect(o, 84.0, 236.0, 29.0, 29.0),
        app.material_icons.get("Autorenew"),
        "Sửa thống kê",
    ) {
        app.put_draft("2", true);
    }
    if green_button(
        ui,
        rect(o, 132.0, 236.0, 29.0, 29.0),
        app.material_icons.get("Minus"),
        "Xóa thống kê",
    ) {
        app.remove_selected("2");
    }
    let shape_rect = rect(o, 36.0, 275.0, 175.0, 52.0);
    ui.painter().rect_stroke(
        shape_rect,
        0,
        Stroke::new(1.0, GROUP_GREEN),
        egui::StrokeKind::Inside,
    );
    let bar = app.bar_draft.as_mut().expect("draft initialized");
    if let Some((_, image)) = app.shapes.iter().find(|(id, _)| *id == bar.fields[2]) {
        ui.put(
            rect(o, 48.0, 276.0, 150.0, 50.0),
            egui::Image::new(image).fit_to_exact_size(Vec2::new(150.0, 50.0)),
        );
    }
    if ui
        .interact(
            shape_rect,
            ui.scope_id().with("choose-shape"),
            egui::Sense::click(),
        )
        .clicked()
    {
        app.show_shapes = true;
    }
    let kind = bar.fields[2].parse::<i32>().unwrap_or(1);
    for (index, label, y) in [
        (1, "Số hiệu", 333.0),
        (3, "ø", 362.0),
        (
            4,
            if kind == 67 {
                "Số vòng"
            } else {
                "Số lượng"
            },
            391.0,
        ),
    ] {
        text(ui, o + Vec2::new(36.0, y + 12.0), label);
        let changed = input(
            ui,
            rect(
                o,
                102.0,
                y,
                if index == 1 || index == 4 {
                    91.0
                } else {
                    110.0
                },
                24.0,
            ),
            &mut bar.fields[index],
            &format!("bar-{index}"),
        );
        if index == 3 && changed {
            if let Ok(fi) = bar.fields[3].parse::<i32>() {
                if (1..=40).contains(&fi) {
                    bar.fields[12] = (fi
                        * super::shared_config_integer(
                            "SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc",
                            10,
                        ))
                    .to_string();
                }
            }
        }
    }
    if ui
        .place(
            rect(o, 197.0, 336.0, 16.0, 18.0),
            egui::Checkbox::without_text(&mut app.insert_mode),
        )
        .on_hover_text("Chèn thêm dữ liệu")
        .changed()
    {
        app.insert_at = if app.insert_mode {
            Some(app.selected.unwrap_or(app.rows.len()))
        } else {
            None
        };
    }
    let calc = rect(o, 198.0, 395.0, 11.0, 15.0);
    if let Some(icon) = app.material_icons.get("Calculator") {
        ui.painter().image(
            icon.id(),
            egui::Rect::from_center_size(calc.center(), Vec2::splat(20.0)),
            egui::Rect::from_min_max(egui::pos2(0.0, 0.0), egui::pos2(1.0, 1.0)),
            Color32::BLACK,
        );
    }
    if ui
        .interact(
            calc.expand(3.0),
            ui.scope_id().with("quick-calculator"),
            egui::Sense::click(),
        )
        .on_hover_text("Tính nhanh số lượng")
        .clicked()
    {
        app.quick_open = true;
        if app.quick_expression.is_empty() {
            app.quick_expression = "5000/150".into();
            app.quick_add_one = true;
        }
        if let Ok(settings) = Settings::load() {
            app.quick_normal_round = !settings.lines[2].eq_ignore_ascii_case("true");
            app.quick_add_one = settings.lines[3].eq_ignore_ascii_case("true");
        }
    }
    let mut dims = calculation::Dimensions {
        kind,
        l: [1; 7],
        m: 1,
        r: 1,
        d: 1,
        quantity: 1,
    };
    let mut hh = 1;
    calculation::normalize_for_export(&mut dims, &mut hh);
    let shown = [
        dims.l[0], dims.l[1], dims.l[2], dims.l[3], dims.l[4], dims.l[5], dims.l[6], dims.m,
        dims.r, dims.d, hh,
    ];
    let mut y = 422.0;
    for (n, visible) in shown.iter().enumerate() {
        if *visible == 0 {
            continue;
        }
        let labels = ["L1", "L2", "L3", "L4", "L5", "L6", "L7", "M", "R", "D", "H"];
        let indices = [5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];
        let idx = indices[n];
        text(
            ui,
            o + Vec2::new(36.0, y + 12.0),
            if kind == 67 && n == 0 {
                "Bước ...."
            } else {
                labels[n]
            },
        );
        input(
            ui,
            rect(o, 102.0, y, 110.0, 24.0),
            &mut bar.fields[idx],
            &format!("bar-{idx}"),
        );
        y += 29.0;
    }
    let lap = super::shared_config_integer("SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong", 40);
    let mut select = None;
    ui.scope_builder(egui::UiBuilder::new().max_rect(list.shrink(4.0)), |ui| {
        egui::ScrollArea::vertical().show(ui, |ui| {
            for (i, row) in app.rows.iter().enumerate() {
                if app.insert_mode && app.insert_at == Some(i) {
                    let (marker, _) = ui.allocate_exact_size(
                        Vec2::new(ui.available_width(), 5.0),
                        egui::Sense::hover(),
                    );
                    ui.painter().rect_filled(marker, 0, Color32::RED);
                }
                let (bounds, response) = ui.allocate_exact_size(
                    Vec2::new(ui.available_width().max(100.0), 35.0),
                    egui::Sense::click(),
                );
                let group = row.fields[0] == "1";
                let fill = if group {
                    KCS_DARK_PRIMARY
                } else if app.selected_rows.contains(&i) || response.hovered() {
                    KCS_LIGHT_PRIMARY
                } else {
                    KCS_BG_WHITE
                };
                ui.painter().rect_filled(bounds.shrink(2.0), 3, fill);
                ui.painter().rect_stroke(
                    bounds.shrink(2.0),
                    3,
                    Stroke::new(
                        1.0,
                        if group {
                            KCS_LIGHT_PRIMARY
                        } else {
                            Color32::GRAY
                        },
                    ),
                    egui::StrokeKind::Inside,
                );
                let color = if group { Color32::WHITE } else { TEXT };
                if group {
                    ui.painter().text(
                        bounds.left_center() + Vec2::new(8.0, 0.0),
                        egui::Align2::LEFT_CENTER,
                        &row.fields[1],
                        egui::FontId::proportional(12.0),
                        color,
                    );
                    ui.painter().text(
                        bounds.right_center() - Vec2::new(17.0, 0.0),
                        egui::Align2::CENTER_CENTER,
                        &row.fields[4],
                        egui::FontId::proportional(12.0),
                        color,
                    );
                } else {
                    let length = row
                        .dimensions()
                        .and_then(|d| {
                            calculation::export_length(&d, row.fields[3].parse().ok()?, lap).ok()
                        })
                        .map_or("?".into(), |v| v.to_string());
                    let x = bounds.left();
                    let y = bounds.center().y;
                    for (pos, value) in [
                        (x + 17.0, row.fields[1].as_str()),
                        (bounds.right() - 100.0, row.fields[3].as_str()),
                        (bounds.right() - 57.0, length.as_str()),
                        (bounds.right() - 19.0, row.fields[4].as_str()),
                    ] {
                        ui.painter().text(
                            egui::pos2(pos, y),
                            egui::Align2::CENTER_CENTER,
                            value,
                            egui::FontId::proportional(12.0),
                            TEXT,
                        );
                    }
                    if let Some((_, image)) = app.shapes.iter().find(|(id, _)| *id == row.fields[2])
                    {
                        let image_rect = egui::Rect::from_center_size(
                            egui::pos2((x + bounds.right() - 120.0) / 2.0 + 10.0, y),
                            Vec2::new((bounds.width() - 165.0).clamp(40.0, 120.0), 25.0),
                        );
                        ui.put(
                            image_rect,
                            egui::Image::new(image).fit_to_exact_size(image_rect.size()),
                        );
                    }
                }
                if response.clicked() {
                    select = Some(i);
                }
            }
            if app.insert_mode && app.insert_at == Some(app.rows.len()) {
                let (marker, _) = ui.allocate_exact_size(
                    Vec2::new(ui.available_width(), 5.0),
                    egui::Sense::hover(),
                );
                ui.painter().rect_filled(marker, 0, Color32::RED);
            }
        });
    });
    if let Some(i) = select {
        let (ctrl, shift) = ui
            .ctx()
            .input(|input| (input.modifiers.ctrl, input.modifiers.shift));
        app.select_row(i, ctrl, shift);
    }
    if app.show_shapes {
        let mut open = true;
        let mut chosen = None;
        popup(
            ui.ctx(),
            "shape-picker",
            ORIGINAL_TYPE_WINDOW_TITLE,
            ORIGINAL_TYPE_WINDOW_SIZE,
            |ui| {
                if ui
                    .ctx()
                    .input(|i| i.key_pressed(egui::Key::Escape) || i.viewport().close_requested())
                {
                    chosen = Some(String::new());
                }
                if dialog_header(
                    ui,
                    ORIGINAL_TYPE_HEADER_TITLE,
                    app.dialog_icon.as_ref(),
                    None,
                ) {
                    chosen = Some(String::new());
                }
                egui::Frame::new()
                    .fill(KCS_TYPE_BACKGROUND)
                    .inner_margin(10)
                    .show(ui, |ui| {
                        egui::Frame::new()
                            .fill(KCS_TYPE_GRID)
                            .inner_margin(5)
                            .show(ui, |ui| {
                                egui::ScrollArea::vertical()
                                    .max_height(570.0)
                                    .show(ui, |ui| {
                        let ids = [
                            1, 3, 5, 7, 8, 11, 12, 13, 14, 15, 16, 17, 19, 20, 21, 22, 23, 24, 25,
                            26, 27, 28, 29, 30, 31, 32, 33, 34, 36, 37, 38, 39, 40, 41, 42, 43, 44,
                            45, 46, 47, 49, 51, 52, 54, 57, 58, 61, 63, 64, 67,
                        ];
                                        egui::Grid::new("shape-grid")
                                            .num_columns(5)
                                            .spacing(Vec2::new(2.0, 2.0))
                                            .show(ui, |ui| {
                                                for (i, id) in ids.iter().enumerate() {
                                                    if let Some((_, image)) = app
                                                        .shapes
                                                        .iter()
                                                        .find(|(value, _)| {
                                                            value.parse::<i32>().ok() == Some(*id)
                                                        })
                                                    {
                                                        if ui
                                                            .add(
                                                                egui::Button::image(
                                                                    egui::Image::new(image)
                                                                        .fit_to_exact_size(Vec2::new(
                                                                            105.0, 48.0,
                                                                        )),
                                                                )
                                                                .fill(Color32::WHITE)
                                                                .stroke(Stroke::new(0.5, Color32::BLACK))
                                                                .corner_radius(0),
                                                            )
                                                            .clicked()
                                                        {
                                                            chosen = Some(id.to_string());
                                                        }
                                                    } else {
                                                        ui.label(format!("T{id}"));
                                                    }
                                                    if i % 5 == 4 {
                                                        ui.end_row();
                                                    }
                                        }
                                            });
                                    });
                            });
                    });
            },
        );
        if let Some(id) = chosen {
            if !id.is_empty() {
                if let Some(bar) = app.bar_draft.as_mut() {
                    bar.fields[2] = id;
                    if let Ok(fi) = bar.fields[3].parse::<i32>() {
                        if let Some(value) = fi.checked_mul(super::shared_config_integer(
                            "SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc",
                            10,
                        )) {
                            bar.fields[12] = value.to_string();
                        }
                    }
                }
            }
            open = false;
        }
        app.show_shapes = open;
    }
    if !app.error.is_empty() {
        let message = app.error.clone();
        let mut open = true;
        egui::Window::new("HA CTK")
            .open(&mut open)
            .collapsible(false)
            .show(ui.ctx(), |ui| {
                ui.label(message);
                if ui.button("OK").clicked() {
                    app.error.clear();
                }
            });
        if !open {
            app.error.clear();
        }
    }
}
