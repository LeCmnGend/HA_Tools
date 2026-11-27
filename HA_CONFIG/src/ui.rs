use std::collections::BTreeMap;
use std::path::PathBuf;

use eframe::egui::{self, Color32, CornerRadius, Stroke, Vec2};

use crate::config::{ConfigDocument, ConfigError};

const GREEN: Color32 = Color32::from_rgb(49, 131, 60);
const HOVER_GREEN: Color32 = Color32::from_rgb(56, 142, 60);
const TEXT: Color32 = Color32::from_rgb(33, 33, 33);
const BORDER: Color32 = Color32::from_rgb(205, 218, 227);
const TAB_STRIP_HEIGHT: f32 = 28.0;
const BOLD_FONT_FAMILY: &str = "HA UI Bold";
pub const WINDOW_SIZE: [f32; 2] = [540.0, 881.0 + TAB_STRIP_HEIGHT];
const PANEL_WIDTH: f32 = WINDOW_SIZE[0] - 10.0;
const PANEL_HEIGHT: f32 = WINDOW_SIZE[1] - 10.0;

const HA_LOGO: &[u8] = include_bytes!("../../Resources/Branding/HA icon.png");
const CONCRETE_IMAGE: &[u8] = include_bytes!("../../Resources/Assets/Images/Config/concrete_lean.png");
const ACCEPT_ICON: &[u8] = include_bytes!("../../Resources/Images/Button/accept-16.png");
const CANCEL_ICON: &[u8] = include_bytes!("../../Resources/Images/Button/cancel-16.png");

const TEXT_FIELDS: &[(&str, &str)] = &[
    ("SYS_KCS_CONFIG_THONGKE_Lamtron_TK", "txtLamtron_TK"),
    ("SYS_KCS_CONFIG_THONGKE_Lamtron_THT", "txtLamtron_THT"),
    ("SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut", "txtTHT_HaoHutThep"),
    ("SYS_KCS_CONFIG_THONGKE_Scale", "txtThongKe_Scale"),
    ("SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh", "txtKyHieuThep_DuongKinh"),
    ("SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach", "txtKyHieuThep_KhoangCach"),
    ("SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong", "txtDetail_ChieuDaiNoiChong"),
    ("SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi", "txtDetail_KhoangCach2DoanNoi"),
    ("SYS_KCS_CONFIG_Detail_ChieuDaiNeo", "txtDetail_ChieuDaiNeo"),
    ("SYS_KCS_CONFIG_Detail_Cover_PhanThan", "txtDetail_Cover_PhanThan"),
    ("SYS_KCS_CONFIG_Detail_Cover_PhanMong", "txtDetail_Cover_PhanMong"),
    ("SYS_KCS_CONFIG_Detail_Cover_San", "txtDetail_Cover_San"),
    ("SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc", "txtDetail_StirrupHook"),
    ("SYS_KCS_CONFIG_Detail_LotMong_T1", "txtDetail_LotMong_T1"),
    ("SYS_KCS_CONFIG_Detail_LotMong_T2", "txtDetail_LotMong_T2"),
    ("SYS_KCS_CONFIG_Fi_Array", "txtConfig_Fi"),
    ("SYS_KCS_CONFIG_TEXT_HEIGHT", "txtTextHeight"),
];

const INTEGER_FIELDS: &[&str] = &[
    "SYS_KCS_CONFIG_THONGKE_Lamtron_TK",
    "SYS_KCS_CONFIG_THONGKE_Lamtron_THT",
    "SYS_KCS_CONFIG_THONGKE_Scale",
    "SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong",
    "SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi",
    "SYS_KCS_CONFIG_Detail_ChieuDaiNeo",
    "SYS_KCS_CONFIG_Detail_Cover_PhanThan",
    "SYS_KCS_CONFIG_Detail_Cover_PhanMong",
    "SYS_KCS_CONFIG_Detail_Cover_San",
    "SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc",
    "SYS_KCS_CONFIG_Detail_LotMong_T1",
    "SYS_KCS_CONFIG_Detail_LotMong_T2",
];

pub struct ConfigApp {
    path: PathBuf,
    original: Option<ConfigDocument>,
    fields: BTreeMap<&'static str, String>,
    summary_type: i32,
    per_component: bool,
    textures: Textures,
    dialog: Option<Dialog>,
}

struct Textures {
    logo: egui::TextureHandle,
    concrete: egui::TextureHandle,
    accept: egui::TextureHandle,
    cancel: egui::TextureHandle,
}

struct Dialog {
    title: &'static str,
    message: String,
    close_after: bool,
}

impl ConfigApp {
    pub fn new(cc: &eframe::CreationContext<'_>, path: PathBuf) -> Self {
        #[cfg(windows)]
        hide_native_border(cc);
        configure_fonts(&cc.egui_ctx);
        apply_theme(&cc.egui_ctx);
        let textures = Textures {
            logo: load_texture(&cc.egui_ctx, "ha-logo", HA_LOGO),
            concrete: load_texture(&cc.egui_ctx, "concrete-lean", CONCRETE_IMAGE),
            accept: load_texture(&cc.egui_ctx, "accept", ACCEPT_ICON),
            cancel: load_texture(&cc.egui_ctx, "cancel", CANCEL_ICON),
        };

        let loaded = ConfigDocument::load(&path);
        let mut fields = BTreeMap::new();
        let mut summary_type = 1;
        let mut per_component = false;
        let mut dialog = None;
        let original = match loaded {
            Ok(document) => {
                for (key, _) in TEXT_FIELDS {
                    if let Some(value) = document.get(key) {
                        fields.insert(*key, value.to_owned());
                    }
                }
                if let Some(fi) = document.get("SYS_KCS_CONFIG_Fi_Array") {
                    fields.insert("SYS_KCS_CONFIG_Fi_Array", format_fi(fi));
                }
                summary_type = if document.get("SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type") == Some("1") { 1 } else { 2 };
                per_component = document
                    .get("SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien")
                    .and_then(parse_bool)
                    .unwrap_or(false);
                Some(document)
            }
            Err(error) => {
                dialog = Some(Dialog {
                    title: "Không đọc được cấu hình",
                    message: error.to_string(),
                    close_after: true,
                });
                None
            }
        };

        Self { path, original, fields, summary_type, per_component, textures, dialog }
    }

    fn save(&mut self, ctx: &egui::Context) {
        let Some(original) = self.original.as_ref() else { return };
        match self.updated_document(original).and_then(|updated| {
            updated.save_atomic(&self.path).map(|()| updated)
        }) {
            Ok(updated) => {
                self.original = Some(updated);
                ctx.send_viewport_cmd(egui::ViewportCommand::Close);
            }
            Err(error) => {
                self.dialog = Some(Dialog {
                    title: "Không lưu được cấu hình",
                    message: error.to_string(),
                    close_after: false,
                });
            }
        }
    }

    fn updated_document(&self, original: &ConfigDocument) -> Result<ConfigDocument, ConfigError> {
        let mut updated = original.clone();
        for (key, _) in TEXT_FIELDS {
            let raw = self.fields.get(key).cloned().unwrap_or_default();
            let value = if *key == "SYS_KCS_CONFIG_Fi_Array" {
                parse_fi(&raw)?
            } else if INTEGER_FIELDS.contains(key) {
                parse_integer(&raw)?.to_string()
            } else if *key == "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut" || *key == "SYS_KCS_CONFIG_TEXT_HEIGHT" {
                normalize_decimal(&raw)?
            } else {
                raw
            };
            updated.set(key, value)?;
        }
        updated.set(
            "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type",
            if self.summary_type == 1 { "1" } else { "2" }.to_owned(),
        )?;
        updated.set(
            "SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien",
            if self.per_component { "True" } else { "False" }.to_owned(),
        )?;
        Ok(updated)
    }
}

impl eframe::App for ConfigApp {
    fn ui(&mut self, ui: &mut egui::Ui, _frame: &mut eframe::Frame) {
        let origin = ui.max_rect().min + Vec2::splat(5.0);
        let panel = panel_rect(origin, 0.0, 0.0, PANEL_WIDTH, PANEL_HEIGHT);
        ui.painter().rect_filled(panel, 5, Color32::WHITE);

        self.draw_header(ui, origin);
        Self::draw_tabs(ui, origin);
        self.draw_content(ui, origin + Vec2::new(0.0, TAB_STRIP_HEIGHT));
        self.draw_footer(ui, origin);

        if self.dialog.is_some() {
            self.draw_dialog(ui.ctx());
        }
    }

    fn clear_color(&self, _visuals: &egui::Visuals) -> [f32; 4] {
        [0.0, 0.0, 0.0, 0.0]
    }
}

impl ConfigApp {
    fn draw_header(&self, ui: &mut egui::Ui, origin: egui::Pos2) {
        let header = panel_rect(origin, 0.0, 0.0, PANEL_WIDTH, 27.0);
        ui.painter().rect_filled(header, CornerRadius { nw: 5, ne: 5, sw: 0, se: 0 }, GREEN);
        ui.place(
            panel_rect(origin, 11.0, 5.0, 18.0, 18.0),
            egui::Image::new(&self.textures.logo).fit_to_exact_size(Vec2::splat(18.0)),
        );
        paint_text(ui, origin, 39.0, 14.0, crate::APP_TITLE, Color32::WHITE);

        let close_rect = panel_rect(origin, PANEL_WIDTH - 35.0, 0.0, 32.0, 27.0);
        let drag_rect = egui::Rect::from_min_max(header.min, egui::pos2(close_rect.left(), header.bottom()));
        let title = ui.interact(drag_rect, ui.scope_id().with("title-drag"), egui::Sense::drag());
        if title.drag_started_by(egui::PointerButton::Primary) {
            ui.ctx().send_viewport_cmd(egui::ViewportCommand::StartDrag);
        }
        let close = egui::Button::new(egui::RichText::new("×").size(22.0).color(Color32::WHITE))
            .frame(false);
        if ui.place(close_rect, close).clicked() {
            ui.ctx().send_viewport_cmd(egui::ViewportCommand::Close);
        }
    }

    fn draw_tabs(ui: &mut egui::Ui, origin: egui::Pos2) {
        let bottom = 27.0 + TAB_STRIP_HEIGHT;
        ui.painter().hline(
            origin.x + 1.0..=origin.x + PANEL_WIDTH - 1.0,
            origin.y + bottom,
            Stroke::new(1.0, BORDER),
        );
        let tab_label = egui::RichText::new("Thiết lập chung")
            .family(egui::FontFamily::Name(BOLD_FONT_FAMILY.into()));
        let settings_tab = egui::Button::selectable(true, tab_label)
            .fill(Color32::from_rgb(239, 248, 240))
            .stroke(Stroke::new(1.0, GREEN))
            .corner_radius(CornerRadius { nw: 3, ne: 3, sw: 0, se: 0 });
        ui.place(panel_rect(origin, 12.0, bottom - 24.0, 108.0, 24.0), settings_tab);
    }

    fn draw_content(&mut self, ui: &mut egui::Ui, origin: egui::Pos2) {
        // Positions are in WPF device-independent units, measured from borMain.
        draw_group(ui, panel_rect(origin, 12.0, 46.0, 506.0, 212.0), "Tổng hợp thống kê cốt thép");
        for (value, y, label) in [
            (1, 74.0, "Phân theo nhóm đường kính (Dự toán)"),
            (2, 95.0, "Phân theo từng đường kính"),
        ] {
            let mut row = ui.new_child(egui::UiBuilder::new()
                .id_salt(("summary-type", value))
                .max_rect(panel_rect(origin, 27.0, y - 10.0, 430.0, 20.0))
                .layout(egui::Layout::left_to_right(egui::Align::Center)));
            if row.add(
                egui::RadioButton::new(self.summary_type == value, label),
            ).clicked() {
                self.summary_type = value;
            }
        }
        let mut row = ui.new_child(egui::UiBuilder::new()
            .id_salt("per-component")
            .max_rect(panel_rect(origin, 27.0, 106.0, 430.0, 20.0))
            .layout(egui::Layout::left_to_right(egui::Align::Center)));
        row.add(
            egui::Checkbox::new(&mut self.per_component, "Tổng hợp thép cho từng cấu kiện"),
        );
        self.draw_fields(ui, origin, 27.0, 261.0, 134.0, &[
            ("Mức độ làm tròn khối lượng thống kê", "SYS_KCS_CONFIG_THONGKE_Lamtron_TK", ""),
            ("Mức độ làm tròn khối lượng tổng hợp thép", "SYS_KCS_CONFIG_THONGKE_Lamtron_THT", ""),
            ("Mức độ hao hụt cốt thép dự kiến (%)", "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut", ""),
            ("Tỉ lệ scale bảng thống kê", "SYS_KCS_CONFIG_THONGKE_Scale", ""),
        ]);

        draw_group(ui, panel_rect(origin, 12.0, 273.0, 506.0, 86.0), "Ký hiệu đường kính và khoảng cách cốt thép");
        self.draw_fields(ui, origin, 27.0, 140.0, 293.0, &[
            ("Ký hiệu đường kính", "SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh", ""),
            ("Ký hiệu khoảng cách", "SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach", ""),
        ]);

        draw_group(ui, panel_rect(origin, 12.0, 374.0, 240.0, 231.0), "Cấu tạo");
        self.draw_fields(ui, origin, 27.0, 164.0, 394.0, &[
            ("Chiều dài nối chồng", "SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong", "x D"),
            ("Khoảng cách 2 đoạn nối", "SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi", "x D"),
            ("Chiều dài neo mặc định", "SYS_KCS_CONFIG_Detail_ChieuDaiNeo", "x D"),
            ("Abv cốt thép phần thân", "SYS_KCS_CONFIG_Detail_Cover_PhanThan", ""),
            ("Abv cốt thép phần móng", "SYS_KCS_CONFIG_Detail_Cover_PhanMong", ""),
            ("Abv cốt thép sàn", "SYS_KCS_CONFIG_Detail_Cover_San", ""),
            ("Chiều dài bẻ móc cốt đai", "SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc", "x D"),
        ]);

        draw_group(ui, panel_rect(origin, 254.0, 374.0, 264.0, 231.0), "Kích thước lớp bê tông lót móng");
        let image_size = Vec2::new(143.0, 142.0);
        ui.place(
            panel_rect(origin, 269.0, 394.0, image_size.x, image_size.y),
            egui::Image::new(&self.textures.concrete).fit_to_exact_size(image_size),
        );
        self.draw_fields(ui, origin, 422.0, 439.0, 394.0, &[
            ("T1", "SYS_KCS_CONFIG_Detail_LotMong_T1", ""),
            ("T2", "SYS_KCS_CONFIG_Detail_LotMong_T2", ""),
        ]);

        draw_group(ui, panel_rect(origin, 12.0, 620.0, 506.0, 57.0), "Đường kính cốt thép");
        paint_text(ui, origin, 27.0, 652.0, "Sử dụng trong tính toán và triển khai", TEXT);
        self.draw_text_box(ui, panel_rect(origin, 227.0, 640.0, 281.0, 24.0), "SYS_KCS_CONFIG_Fi_Array");

        draw_group(ui, panel_rect(origin, 12.0, 692.0, 506.0, 57.0), "Chiều cao chữ");
        self.draw_fields(ui, origin, 27.0, 107.0, 712.0, &[
            ("Chiều cao chữ", "SYS_KCS_CONFIG_TEXT_HEIGHT", ""),
        ]);

        paint_text(ui, origin, 12.0, 768.0, "Tên dữ liệu online", Color32::from_gray(190));
        ui.add_enabled_ui(false, |ui| {
            for (x, width, symbol) in [(110.0, 150.0, "▾"), (265.0, 12.0, "+"), (282.0, 16.0, "✎")] {
                let button = egui::Button::new(symbol)
                    .fill(Color32::from_gray(238))
                    .stroke(Stroke::new(1.0, Color32::from_gray(190)));
                ui.place(panel_rect(origin, x, 755.0, width, 25.0), button);
            }
        });
    }

    fn draw_fields(
        &mut self,
        ui: &mut egui::Ui,
        origin: egui::Pos2,
        label_x: f32,
        input_x: f32,
        top: f32,
        rows: &[(&str, &'static str, &str)],
    ) {
        for (index, &(label, key, unit)) in rows.iter().enumerate() {
            let y = top + index as f32 * 29.0;
            paint_text(ui, origin, label_x, y + 12.0, label, TEXT);
            self.draw_text_box(ui, panel_rect(origin, input_x, y, 60.0, 24.0), key);
            if !unit.is_empty() {
                paint_text(ui, origin, input_x + 61.0, y + 12.0, unit, TEXT);
            }
        }
    }

    fn draw_text_box(&mut self, ui: &mut egui::Ui, rect: egui::Rect, key: &'static str) {
        let value = self.fields.entry(key).or_default();
        let frame = egui::Frame::new()
            .fill(Color32::from_gray(251))
            .stroke(Stroke::new(1.0, Color32::from_gray(82)))
            .corner_radius(3)
            .inner_margin(egui::Margin::symmetric(5, 0));
        ui.place(
            rect,
            egui::TextEdit::singleline(value)
                .id_salt(key)
                .frame(frame)
                .desired_width(rect.width())
                .min_size(rect.size())
                .vertical_align(egui::Align::Center),
        );
    }

    fn draw_footer(&mut self, ui: &mut egui::Ui, origin: egui::Pos2) {
        let y = PANEL_HEIGHT - 1.0 - (80.0 + 42.0) / 2.0;
        let x = (PANEL_WIDTH - 172.0) / 2.0;
        let accept = egui::Button::image_and_text(
            egui::Image::new(&self.textures.accept).fit_to_exact_size(Vec2::splat(16.0)),
            "Hoàn thành",
        ).fill(Color32::WHITE)
            .stroke(Stroke::new(1.0, Color32::from_rgb(0, 120, 215)))
            .corner_radius(0);
        if ui.place(panel_rect(origin, x, y, 95.0, 42.0), accept).clicked() {
            self.save(ui.ctx());
        }
        let cancel = egui::Button::image_and_text(
            egui::Image::new(&self.textures.cancel).fit_to_exact_size(Vec2::splat(16.0)),
            "Hủy bỏ",
        ).fill(Color32::from_gray(221))
            .stroke(Stroke::new(1.0, Color32::from_gray(118)))
            .corner_radius(0);
        if ui.place(panel_rect(origin, x + 100.0, y, 72.0, 42.0), cancel).clicked() {
            ui.ctx().send_viewport_cmd(egui::ViewportCommand::Close);
        }
    }


    fn draw_dialog(&mut self, ctx: &egui::Context) {
        let Some(dialog) = self.dialog.as_ref() else { return };
        let close_after = dialog.close_after;
        let mut close = false;
        egui::Window::new(dialog.title)
            .collapsible(false)
            .resizable(false)
            .anchor(egui::Align2::CENTER_CENTER, Vec2::ZERO)
            .show(ctx, |ui| {
                ui.label(&dialog.message);
                if ui.button("OK").clicked() {
                    close = true;
                }
            });
        if close {
            self.dialog = None;
            if close_after {
                ctx.send_viewport_cmd(egui::ViewportCommand::Close);
            }
        }
    }
}

fn panel_rect(origin: egui::Pos2, x: f32, y: f32, width: f32, height: f32) -> egui::Rect {
    egui::Rect::from_min_size(origin + Vec2::new(x, y), Vec2::new(width, height))
}

fn paint_text(ui: &egui::Ui, origin: egui::Pos2, x: f32, y: f32, text: &str, color: Color32) {
    ui.painter().text(
        origin + Vec2::new(x, y),
        egui::Align2::LEFT_CENTER,
        text,
        egui::FontId::proportional(12.0),
        color,
    );
}

fn draw_group(ui: &egui::Ui, bounds: egui::Rect, title: &str) {
    let painter = ui.painter();
    painter.rect_stroke(bounds, 3, Stroke::new(1.0, BORDER), egui::StrokeKind::Inside);
    let title = painter.layout_no_wrap(title.to_owned(), egui::FontId::proportional(12.0), TEXT);
    let title_pos = bounds.min + Vec2::new(7.0, -title.size().y / 2.0);
    let title_background = egui::Rect::from_min_size(title_pos, title.size()).expand2(Vec2::new(3.0, 0.0));
    painter.rect_filled(title_background, 0, Color32::WHITE);
    painter.galley(title_pos, title, TEXT);
}


#[cfg(windows)]
fn hide_native_border(cc: &eframe::CreationContext<'_>) {
    use raw_window_handle::{HasWindowHandle, RawWindowHandle};
    use windows_sys::Win32::Graphics::Dwm::{
        DWMWA_BORDER_COLOR, DWMWA_COLOR_NONE, DwmSetWindowAttribute,
    };

    let Ok(handle) = cc.window_handle() else { return };
    let RawWindowHandle::Win32(handle) = handle.as_raw() else { return };
    let color = DWMWA_COLOR_NONE;
    // Older Windows versions ignore the unsupported border color attribute.
    unsafe {
        DwmSetWindowAttribute(
            handle.hwnd.get() as _,
            DWMWA_BORDER_COLOR as u32,
            (&color as *const u32).cast(),
            size_of::<u32>() as u32,
        );
    }
}

fn configure_fonts(ctx: &egui::Context) {
    let mut fonts = egui::FontDefinitions::default();
    let windows_fonts = std::env::var_os("SystemRoot")
        .map(|root| PathBuf::from(root).join("Fonts"));
    let mut proportional = fonts.families[&egui::FontFamily::Proportional].clone();
    if let Some(dir) = &windows_fonts {
        if let Ok(data) = std::fs::read(dir.join("segoeui.ttf")) {
            let name = "Segoe UI".to_owned();
            fonts.font_data.insert(name.clone(), egui::FontData::from_owned(data).into());
            proportional.insert(0, name);
        }
    }

    let mut bold = proportional.clone();
    if let Some(dir) = &windows_fonts {
        if let Ok(data) = std::fs::read(dir.join("segoeuib.ttf")) {
            let name = "Segoe UI Bold".to_owned();
            fonts.font_data.insert(name.clone(), egui::FontData::from_owned(data).into());
            bold.insert(0, name);
        }
    }
    fonts.families.insert(egui::FontFamily::Proportional, proportional);
    fonts.families.insert(egui::FontFamily::Name(BOLD_FONT_FAMILY.into()), bold);
    ctx.set_fonts(fonts);
}

fn apply_theme(ctx: &egui::Context) {
    ctx.set_theme(egui::Theme::Light);
    let mut style = (*ctx.style_of(egui::Theme::Light)).clone();
    style.text_styles.insert(egui::TextStyle::Body, egui::FontId::proportional(12.0));
    style.text_styles.insert(egui::TextStyle::Button, egui::FontId::proportional(12.0));
    style.visuals = egui::Visuals::light();
    style.visuals.override_text_color = Some(TEXT);
    style.visuals.panel_fill = Color32::TRANSPARENT;
    style.visuals.window_fill = Color32::WHITE;
    style.visuals.selection.bg_fill = Color32::from_rgb(13, 110, 253);
    style.spacing.item_spacing = Vec2::new(4.0, 2.5);
    style.spacing.button_padding = Vec2::new(5.0, 2.0);
    style.spacing.icon_width = 16.0;
    style.spacing.text_edit_width = 60.0;
    style.visuals.widgets.inactive.bg_fill = Color32::WHITE;
    style.visuals.widgets.inactive.bg_stroke = Stroke::new(1.0, Color32::from_rgb(120, 120, 120));
    style.visuals.widgets.hovered.bg_fill = Color32::WHITE;
    style.visuals.widgets.hovered.bg_stroke = Stroke::new(1.0, HOVER_GREEN);
    style.visuals.widgets.active.bg_fill = Color32::WHITE;
    style.visuals.widgets.active.bg_stroke = Stroke::new(1.0, GREEN);
    ctx.set_style_of(egui::Theme::Light, style);
}

fn load_texture(ctx: &egui::Context, name: &str, bytes: &[u8]) -> egui::TextureHandle {
    let image = image::load_from_memory(bytes).expect("embedded HA_CONFIG PNG is valid").to_rgba8();
    let size = [image.width() as usize, image.height() as usize];
    let color_image = egui::ColorImage::from_rgba_unmultiplied(size, image.as_raw());
    ctx.load_texture(name, color_image, egui::TextureOptions::LINEAR)
}

pub fn window_icon() -> egui::IconData {
    let image = image::load_from_memory(HA_LOGO).expect("embedded HA icon is valid").to_rgba8();
    let (width, height) = image.dimensions();
    egui::IconData {
        rgba: image.into_raw(),
        width,
        height,
    }
}

fn format_fi(raw: &str) -> String {
    raw.split(',').map(str::trim).filter(|part| !part.is_empty()).collect::<Vec<_>>().join(", ")
}

fn parse_fi(raw: &str) -> Result<String, ConfigError> {
    let mut values = Vec::new();
    for part in raw.split(',').map(str::trim).filter(|part| !part.is_empty()) {
        let value = parse_integer(part)
            .map_err(|_| ConfigError::Invalid(format!("Đường kính thép Fi không hợp lệ: '{part}'")))?;
        values.push(value.to_string());
    }
    Ok(values.join(","))
}

fn parse_integer(raw: &str) -> Result<i32, ConfigError> {
    raw.trim()
        .parse::<i32>()
        .map_err(|_| ConfigError::Invalid(format!("Giá trị số nguyên không hợp lệ: '{raw}'")))
}

fn normalize_decimal(raw: &str) -> Result<String, ConfigError> {
    let normalized = raw.trim().replace(',', ".");
    let value = normalized
        .parse::<f64>()
        .map_err(|_| ConfigError::Invalid(format!("Giá trị số không hợp lệ: '{raw}'")))?;
    if !value.is_finite() {
        return Err(ConfigError::Invalid(format!("Giá trị số không hợp lệ: '{raw}'")));
    }
    Ok(value.to_string())
}

fn parse_bool(raw: &str) -> Option<bool> {
    if raw.trim().eq_ignore_ascii_case("true") {
        Some(true)
    } else if raw.trim().eq_ignore_ascii_case("false") {
        Some(false)
    } else {
        None
    }
}
