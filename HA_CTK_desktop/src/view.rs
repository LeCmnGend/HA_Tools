use super::{App, Beam, Settings, calculation, move_row};
use eframe::egui::{self, Color32, Stroke, Vec2};

const GREEN: Color32 = Color32::from_rgb(49, 131, 60);
const GROUP_GREEN: Color32 = Color32::from_rgb(102, 170, 95);
const TEXT: Color32 = Color32::from_rgb(20, 20, 20);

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
        .fill(Color32::WHITE)
        .stroke(Stroke::new(1.0, Color32::from_rgb(205, 218, 227)))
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
                .fill(Color32::from_rgb(35, 137, 10))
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
        .fill(Color32::WHITE)
        .stroke(Stroke::new(1.0, Color32::from_gray(70)))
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
        .fill(Color32::WHITE)
        .stroke(Stroke::new(1.0, Color32::from_gray(82)))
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
        ui.add_space(((ui.available_width() - 172.0) / 2.0).max(0.0));
        let button = match ok {
            Some(icon) => egui::Button::image_and_text(
                egui::Image::new(icon).fit_to_exact_size(Vec2::splat(16.0)),
                "Hoàn thành",
            ),
            None => egui::Button::new("Hoàn thành"),
        };
        result.0 = ui
            .add_sized(
                [95.0, 42.0],
                button
                    .fill(Color32::WHITE)
                    .stroke(Stroke::new(1.0, Color32::from_rgb(0, 120, 215)))
                    .corner_radius(0),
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
                [72.0, 42.0],
                button
                    .fill(Color32::from_gray(221))
                    .stroke(Stroke::new(1.0, Color32::from_gray(118)))
                    .corner_radius(0),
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
        .inner_margin(egui::Margin::symmetric(7, 3))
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
        ui.painter().rect_filled(ui.max_rect(), 4, Color32::WHITE);
        ui.painter().rect_stroke(
            ui.max_rect(),
            4,
            Stroke::new(1.0, GREEN),
            egui::StrokeKind::Inside,
        );
        draw(ui)
    })
}

pub(super) fn settings_popup<R>(
    ctx: &egui::Context,
    image: Option<&egui::TextureHandle>,
    mut draw: impl FnMut(&mut egui::Ui) -> R,
) -> R {
    let viewport = egui::ViewportBuilder::default()
        .with_title("Các đoạn không xét")
        .with_inner_size([510.0, 320.0])
        .with_decorations(false)
        .with_transparent(true)
        .with_resizable(false);
    ctx.show_viewport_immediate(
        egui::ViewportId::from_hash_of("settings"),
        viewport,
        |ui, _| {
            let origin = ui.max_rect().min;
            let left = rect(origin, 5.0, 5.0, 240.0, 310.0);
            ui.painter().rect_filled(left, 4, Color32::WHITE);
            ui.painter()
                .rect_stroke(left, 4, Stroke::new(1.0, GREEN), egui::StrokeKind::Inside);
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
    let root = ui.max_rect();
    let o = root.min;
    let w = root.width();
    let h = root.height();
    ui.painter().rect_filled(root, 0, Color32::WHITE);
    let header = rect(o, 0.0, 0.0, w, 26.0);
    ui.painter().rect_filled(header, 3, GREEN);
    ui.painter().text(
        o + Vec2::new(36.0, 13.0),
        egui::Align2::LEFT_CENTER,
        "HA CTK - Phần mềm thống kê cốt thép",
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
        Some("mini") => ui
            .ctx()
            .send_viewport_cmd(egui::ViewportCommand::InnerSize(egui::vec2(550.0, 670.0))),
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
    ui.painter()
        .rect_filled(list, 0, Color32::from_rgb(235, 235, 239));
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
                    Color32::from_rgb(37, 130, 13)
                } else if app.selected_rows.contains(&i) || response.hovered() {
                    Color32::from_rgb(200, 230, 201)
                } else {
                    Color32::WHITE
                };
                ui.painter().rect_filled(bounds.shrink(2.0), 3, fill);
                ui.painter().rect_stroke(
                    bounds.shrink(2.0),
                    3,
                    Stroke::new(
                        1.0,
                        if group {
                            Color32::from_rgb(146, 255, 201)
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
            "Chọn loại thống kê",
            [600.0, 600.0],
            |ui| {
                if ui
                    .ctx()
                    .input(|i| i.key_pressed(egui::Key::Escape) || i.viewport().close_requested())
                {
                    chosen = Some(String::new());
                }
                if dialog_header(ui, "Chọn loại thống kê", app.dialog_icon.as_ref(), None) {
                    chosen = Some(String::new());
                }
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
                                        .find(|(value, _)| value.parse::<i32>().ok() == Some(*id))
                                    {
                                        if ui
                                            .add(
                                                egui::Button::image(
                                                    egui::Image::new(image)
                                                        .fit_to_exact_size(Vec2::new(105.0, 48.0)),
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
