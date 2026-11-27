pub const KNOWN_KEYS: &[&str] = &[
    "SYS_KCS_CONFIG_Text_WidthFactor",
    "SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh",
    "SYS_KCS_CONFIG_App_KSM_isStartup_withCAD",
    "SYS_KCS_CONFIG_TEXT_HEIGHT_BIG",
    "SYS_KCS_CONFIG_THONGKE_Lamtron_THT",
    "SYS_KCS_CONFIG_TEXT_HEIGHT",
    "SYS_KCS_CONFIG_FILE_STYLE",
    "SYS_KCS_CONFIG_Detail_Cover_PhanMong",
    "SYS_KCS_CONFIG_DIM_Ext",
    "SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc",
    "SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi",
    "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut",
    "SYS_KCS_CONFIG_Detail_Cover_PhanThan",
    "SYS_KCS_CONFIG_DIM_Foot",
    "SYS_KCS_CONFIG_BorderGap",
    "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type",
    "SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien",
    "SYS_KCS_CONFIG_THONGKE_Scale",
    "SYS_KCS_CONFIG_Detail_ChieuDaiNeo",
    "SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong",
    "SYS_KCS_CONFIG_Detail_LotMong_T1",
    "SYS_KCS_CONFIG_DIM_Space",
    "SYS_KCS_CONFIG_SectionSymbol_Lenght",
    "SYS_KCS_CONFIG_TEXT_HEIGHT_MID",
    "SYS_KCS_CONFIG_Fi_Array",
    "SYS_KCS_CONFIG_Detail_LotMong_T2",
    "SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach",
    "SYS_KCS_CONFIG_Text_Space",
    "SYS_KCS_CONFIG_Detail_Cover_San",
    "SYS_KCS_CONFIG_THONGKE_Lamtron_TK",
    "SYS_KCS_CONFIG_DIM_Foot2",
    "SYS_L_DIM",
    "SYS_L_XREF",
    "SYS_L_STIRRUP",
    "SYS_L_BEAM",
    "SYS_L_TEXT_SLCK",
    "SYS_L_TEXT",
    "SYS_L_HATCH_PILE",
    "SYS_L_COLUMN_FINISH",
    "SYS_L_SOTHEP_TEXT",
    "SYS_L_STEEL",
    "SYS_L_TEXT_BANVE_SO",
    "SYS_L_AXIS_SUB",
    "SYS_L_Plotter",
    "SYS_L_SSD_HIDDEN",
    "SYS_L_AXIS_LABEL",
    "SYS_L_KHONG_IN",
    "SYS_L_AXIS_CIRCLE",
    "SYS_L_THONGKE_THIN",
    "SYS_L_TEXT_TMCS",
    "SYS_L_HATCH_COLUMN",
    "SYS_L_STEEL_BOTTOM",
    "SYS_L_PILE",
    "SYS_L_COMMENT",
    "SYS_L_SSD",
    "SYS_L_AXIS",
    "SYS_L_BORDER",
    "SYS_L_XREF_LOCK",
    "SYS_L_HIDDEN",
    "SYS_L_STEEL_SNODE",
    "SYS_L_SOTHEP_CIRCLE",
    "SYS_L_TEXT_TCK",
    "SYS_L_STEEL_HIDDEN",
    "SYS_L_THONGKE",
    "SYS_L_COLUMN",
    "SYS_L_TEXT_THCT",
    "SYS_L_WALL",
    "SYS_L_TEXT_TMC",
    "SYS_L_LANH_TO",
    "SYS_L_STEEL_TOP",
    "SYS_L_HATCH",
    "SYS_L_TEXT_BANVE_TEN",
    "SYS_L_CHI",
    "SYS_L_Plotter_Block",
    "SYS_TextStyle",
    "SYS_HatchPattern_BetongCotThep",
    "SYS_HatchPattern_BetongLot",
];

#[derive(Clone, Copy, Debug, Eq, PartialEq)]
pub enum Group {
    Config,
    Layer,
    TextStyle,
    HatchPattern,
}

pub fn group_for(key: &str) -> Option<Group> {
    if key.starts_with("SYS_KCS_CONFIG_") {
        Some(Group::Config)
    } else if key.starts_with("SYS_L_") {
        Some(Group::Layer)
    } else if key == "SYS_TextStyle" {
        Some(Group::TextStyle)
    } else if key == "SYS_HatchPattern_BetongCotThep" || key == "SYS_HatchPattern_BetongLot" {
        Some(Group::HatchPattern)
    } else {
        None
    }
}

pub fn expected_count(group: Group) -> usize {
    match group {
        Group::Config => 31,
        Group::Layer => 43,
        Group::TextStyle => 1,
        Group::HatchPattern => 2,
    }
}
