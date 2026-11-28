#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]
use eframe::egui::{self, Color32};
use ha_stk::{
    catalog::{self, Section},
    custom::{self, CustomSection},
    document::{self, Document},
    stk::{self, Decimal, Record},
};
use std::path::PathBuf;

struct App {
    doc: Document,
    path: Option<PathBuf>,
    loaded_bytes: Option<Vec<u8>>,
    catalog: Vec<Section>,
    group_name: String,
    group_count: String,
    label: String,
    count: String,
    length: String,
    mass: String,
    sizes: [String; 4],
    type_id: i32,
    section: usize,
    error: String,
    dirty: bool,
    insert_at: Option<usize>,
    show_picker: bool,
    icons: Vec<(i32, egui::TextureHandle)>,
    custom_rows: Vec<CustomSection>,
    custom_original: Option<Vec<u8>>,
    custom_path: PathBuf,
    custom_selected: usize,
    custom_editor: Option<Vec<CustomSection>>,
    custom_cursor: Option<usize>,
    custom_entry: Option<(Option<usize>, String, String)>,
}

impl Default for App {
    fn default() -> Self {
        let assets = std::env::current_exe()
            .ok()
            .and_then(|p| p.parent().map(|p| p.join("Assets")))
            .unwrap_or_default();
        let (catalog, catalog_error) =
            match std::fs::read_to_string(assets.join("KCS Steel v2.txt"))
                .map_err(|e| e.to_string())
                .and_then(|data| catalog::read(&data))
            {
                Ok(rows) => (rows, String::new()),
                Err(e) => (
                    Vec::new(),
                    format!("Không đọc được dữ liệu tiết diện dùng chung: {e}"),
                ),
            };
        let custom_path = assets.join("user_define.txt");
        let (custom_rows, custom_original) = custom::load(&custom_path).unwrap_or_default();
        Self {
            doc: Document::default(),
            path: None,
            loaded_bytes: None,
            catalog,
            group_name: "DT-1".into(),
            group_count: "1".into(),
            label: "1".into(),
            count: "2".into(),
            length: "200".into(),
            mass: "0".into(),
            sizes: ["0".into(), "0".into(), "0".into(), "0".into()],
            type_id: 1,
            section: 0,
            error: catalog_error,
            dirty: false,
            insert_at: None,
            show_picker: false,
            icons: Vec::new(),
            custom_rows,
            custom_original,
            custom_path,
            custom_selected: 0,
            custom_editor: None,
            custom_cursor: None,
            custom_entry: None,
        }
    }
}

fn designation(section: &Section) -> String {
    let prefix = match section.typeid {
        1 | 2 => "L",
        3 | 4 => "H",
        5 | 6 | 8 => "C",
        7 => "Hộp",
        9 => "Z",
        10 => "Pile",
        _ => "",
    };
    let sizes = [section.size1, section.size2, section.size3, section.size4];
    let n = sizes.iter().rposition(|n| *n != 0.0).map_or(0, |n| n + 1);
    format!(
        "{}-{}",
        prefix,
        sizes[..n]
            .iter()
            .map(|n| n.to_string())
            .collect::<Vec<_>>()
            .join("x")
    )
}

fn action_button(text: &str) -> egui::Button<'_> {
    egui::Button::new(egui::RichText::new(text).color(Color32::WHITE))
        .fill(Color32::from_rgb(76, 175, 80))
        .stroke(egui::Stroke::new(1.0, Color32::from_rgb(56, 142, 60)))
        .corner_radius(0)
}

impl App {
    fn row_designation(&self, row: &Record) -> String {
        if row.type_id == 99 {
            return format!("Mo = {}", row.mass);
        }
        if row.type_id == 91 {
            return self
                .custom_rows
                .iter()
                .find(|r| row.sizes[0].to_string() == r.id.to_string())
                .map_or(String::new(), |r| r.name.clone());
        }
        if let Some(section) = self.catalog.iter().find(|s| {
            s.typeid == row.type_id
                && [s.size1, s.size2, s.size3, s.size4]
                    .iter()
                    .zip(row.sizes.iter())
                    .all(|(a, b)| {
                        a.to_string()
                            .parse::<Decimal>()
                            .is_ok_and(|v| v.to_string() == b.to_string())
                    })
        }) {
            return designation(section);
        }
        let prefix = match row.type_id {
            1 | 2 => "L",
            3 | 4 => "H",
            5 | 6 | 8 => "C",
            7 => "Hộp",
            9 => "Z",
            10 => "Pile",
            _ => "",
        };
        format!(
            "{}-{}",
            prefix,
            row.sizes
                .iter()
                .filter(|d| d.coefficient != 0)
                .map(ToString::to_string)
                .collect::<Vec<_>>()
                .join("x")
        )
    }
    fn confirm_discard(&self) -> bool {
        !self.dirty
            || rfd::MessageDialog::new()
                .set_title("HA STK")
                .set_description("Dữ liệu chưa lưu sẽ bị bỏ. Tiếp tục?")
                .set_buttons(rfd::MessageButtons::YesNo)
                .show()
                == rfd::MessageDialogResult::Yes
    }
    fn open(&mut self) {
        if !self.confirm_discard() {
            return;
        }
        if let Some(path) = rfd::FileDialog::new()
            .add_filter("STK", &["stk"])
            .pick_file()
        {
            match std::fs::read(&path)
                .map_err(|e| e.to_string())
                .and_then(|b| stk::read(&b).map(|rows| (rows, b)))
            {
                Ok((rows, bytes)) => {
                    self.doc = Document {
                        rows,
                        selected: None,
                    };
                    self.path = Some(path);
                    self.loaded_bytes = Some(bytes);
                    self.dirty = false;
                    self.insert_at = None;
                }
                Err(e) => self.error = e,
            }
        }
    }
    fn save(&mut self, save_as: bool) {
        let target = if save_as || self.path.is_none() {
            rfd::FileDialog::new()
                .add_filter("STK", &["stk"])
                .save_file()
        } else {
            self.path.clone()
        };
        if let Some(path) = target {
            if self.path.as_ref() == Some(&path)
                && self
                    .loaded_bytes
                    .as_ref()
                    .is_some_and(|original| std::fs::read(&path).ok().as_ref() != Some(original))
            {
                self.error = "Tệp đã thay đổi bên ngoài; hãy dùng Save As".into();
                return;
            }
            let result = stk::write(&self.doc.rows).and_then(|data| {
                use std::io::Write;
                let parent = path.parent().ok_or("Không xác định thư mục")?;
                let mut temp =
                    tempfile::NamedTempFile::new_in(parent).map_err(|e| e.to_string())?;
                temp.write_all(&data).map_err(|e| e.to_string())?;
                temp.persist(&path).map_err(|e| e.error.to_string())?;
                Ok(data)
            });
            match result {
                Ok(bytes) => {
                    self.path = Some(path);
                    self.loaded_bytes = Some(bytes);
                    self.dirty = false
                }
                Err(e) => self.error = e,
            }
        }
    }
    fn export(&mut self, csv: bool) {
        if self.doc.rows.is_empty() {
            self.error = "Chưa có dữ liệu để xuất.".into();
            return;
        }
        let (kind, extension) = if csv { ("CSV", "csv") } else { ("Text", "txt") };
        if let Some(path) = rfd::FileDialog::new()
            .add_filter(kind, &[extension])
            .save_file()
        {
            let contents = if csv {
                document::export_csv(&self.doc.rows)
            } else {
                document::export_text(&self.doc.rows)
            };
            if let Err(e) = std::fs::write(path, contents) {
                self.error = e.to_string();
            }
        }
    }
    fn regenerate_catalog_text(&mut self) {
        let result = (|| -> Result<(), String> {
            use std::io::Write;
            let assets = std::env::current_exe()
                .map_err(|e| e.to_string())?
                .parent()
                .ok_or("Không xác định thư mục ứng dụng")?
                .join("Assets");
            let input = std::fs::read_to_string(assets.join("KCS Steel v2.txt"))
                .map_err(|e| e.to_string())?;
            let sections = catalog::read(&input)?;
            if sections.is_empty() {
                return Err("Danh mục thép trống".into());
            }
            let mut temp = tempfile::NamedTempFile::new_in(&assets).map_err(|e| e.to_string())?;
            temp.write_all(catalog::steel_text(&sections).as_bytes())
                .map_err(|e| e.to_string())?;
            temp.persist(assets.join("steel.txt"))
                .map_err(|e| e.error.to_string())?;
            Ok(())
        })();
        match result {
            Ok(()) => {
                rfd::MessageDialog::new()
                    .set_title("HA STK")
                    .set_description("Done")
                    .show();
            }
            Err(e) => self.error = e,
        }
    }
    fn selected(&mut self, index: usize) {
        self.doc.selected = Some(index);
        if let Some(h) = self.doc.selected_component() {
            self.group_name = self.doc.rows[h].label.clone();
            self.group_count = self.doc.rows[h].quantity.to_string();
        }
        let row = &self.doc.rows[index];
        if row.kind == 2 {
            self.label = row.label.clone();
            self.count = row.quantity.to_string();
            self.length = row.length.to_string();
            self.mass = row.mass.to_string();
            self.sizes = row.sizes.clone().map(|d| d.to_string());
            if row.type_id == 91 {
                if let Some(i) = self
                    .custom_rows
                    .iter()
                    .position(|c| c.id.to_string() == row.sizes[0].to_string())
                {
                    self.custom_selected = i;
                }
            }
            self.type_id = row.type_id;
            if let Some(i) = self.catalog.iter().position(|s| {
                s.typeid == row.type_id
                    && [s.size1, s.size2, s.size3, s.size4]
                        .iter()
                        .zip(row.sizes.iter())
                        .all(|(a, b)| {
                            a.to_string()
                                .parse::<Decimal>()
                                .is_ok_and(|v| v.to_string() == b.to_string())
                        })
            }) {
                self.section = i;
            }
        }
    }
    fn add_group(&mut self) {
        let Ok(quantity) = self.group_count.parse() else {
            self.error = "Số lượng không hợp lệ".into();
            return;
        };
        let zero = Decimal {
            coefficient: 0,
            scale: 0,
        };
        self.doc.rows.push(Record {
            kind: 1,
            label: self.group_name.trim().into(),
            type_id: 0,
            quantity,
            mass: zero.clone(),
            sizes: [zero.clone(), zero.clone(), zero.clone(), zero],
            length: 0,
        });
        self.dirty = true;
    }
    fn statistic(&self) -> Result<Record, String> {
        let dec = |v: f64| v.to_string().parse::<Decimal>().map_err(str::to_string);
        let (mass, sizes) = if (1..=10).contains(&self.type_id) {
            let section = self
                .catalog
                .get(self.section)
                .filter(|s| s.typeid == self.type_id)
                .ok_or("Chưa chọn tiết diện thép")?;
            (
                dec(section.mo)?,
                [
                    dec(section.size1)?,
                    dec(section.size2)?,
                    dec(section.size3)?,
                    dec(section.size4)?,
                ],
            )
        } else if self.type_id == 91 {
            let row = self
                .custom_rows
                .get(self.custom_selected)
                .ok_or("Chưa chọn dữ liệu tùy chỉnh")?;
            let zero = Decimal {
                coefficient: 0,
                scale: 0,
            };
            (
                dec(row.mass)?,
                [
                    Decimal {
                        coefficient: row.id as i128,
                        scale: 0,
                    },
                    zero.clone(),
                    zero.clone(),
                    zero,
                ],
            )
        } else {
            (
                self.mass.parse().map_err(|_| "Khối lượng không hợp lệ")?,
                [
                    self.sizes[0].parse().map_err(|_| "S1 không hợp lệ")?,
                    self.sizes[1].parse().map_err(|_| "S2 không hợp lệ")?,
                    self.sizes[2].parse().map_err(|_| "S3 không hợp lệ")?,
                    self.sizes[3].parse().map_err(|_| "S4 không hợp lệ")?,
                ],
            )
        };
        Ok(Record {
            kind: 2,
            label: self.label.trim().into(),
            type_id: self.type_id,
            quantity: self.count.parse().map_err(|_| "Số lượng không hợp lệ")?,
            mass,
            sizes,
            length: self.length.parse().map_err(|_| "Chiều dài không hợp lệ")?,
        })
    }
}

impl eframe::App for App {
    fn ui(&mut self, ui: &mut egui::Ui, _: &mut eframe::Frame) {
        let title = self
            .path
            .as_ref()
            .and_then(|p| p.file_stem())
            .map(|s| format!("HA STK - {}", s.to_string_lossy()))
            .unwrap_or_else(|| "HA STK - Phần mềm thống kê thép hình".into());
        ui.ctx()
            .send_viewport_cmd(egui::ViewportCommand::Title(title));
        if self.custom_editor.is_none() && !self.show_picker {
            let shortcut = |key, shift| {
                ui.ctx()
                    .input(|i| i.modifiers.ctrl && i.modifiers.shift == shift && i.key_pressed(key))
            };
            if shortcut(egui::Key::N, false) && self.confirm_discard() {
                self.doc = Document::default();
                self.path = None;
                self.loaded_bytes = None;
                self.dirty = false;
                self.insert_at = None;
            }
            if shortcut(egui::Key::O, false) {
                self.open();
            }
            if shortcut(egui::Key::S, false) {
                self.save(false);
            }
            if shortcut(egui::Key::S, true) {
                self.save(true);
            }
            if shortcut(egui::Key::E, false) {
                self.export(true);
            }
        }
        if self.icons.is_empty() {
            let dir = std::env::current_exe()
                .ok()
                .and_then(|p| p.parent().map(|p| p.join("Assets/Images")))
                .unwrap_or_default();
            if let Ok(files) = std::fs::read_dir(dir) {
                for file in files.flatten() {
                    let name = file.file_name().to_string_lossy().to_lowercase();
                    let Some(rest) = name.strip_prefix("kcs_stk.g.resources__resources_t") else {
                        continue;
                    };
                    let Some((number, _)) = rest.split_once('_') else {
                        continue;
                    };
                    let Ok(id) = number.parse::<i32>() else {
                        continue;
                    };
                    let Ok(image) = image::open(file.path()) else {
                        continue;
                    };
                    let rgba = image.to_rgba8();
                    let color = egui::ColorImage::from_rgba_unmultiplied(
                        [rgba.width() as usize, rgba.height() as usize],
                        rgba.as_raw(),
                    );
                    self.icons.push((
                        id,
                        ui.ctx().load_texture(
                            format!("section-{id}"),
                            color,
                            egui::TextureOptions::LINEAR,
                        ),
                    ));
                }
                self.icons.sort_by_key(|(id, _)| *id);
            }
        }
        if ui.ctx().input(|i| i.viewport().close_requested()) && !self.confirm_discard() {
            ui.ctx()
                .send_viewport_cmd(egui::ViewportCommand::CancelClose);
        }
        egui::Panel::top("menu").show(ui, |ui| {
            egui::MenuBar::new().ui(ui, |ui| {
                ui.menu_button("File", |ui| {
                    if ui.button("New                 Ctrl+N").clicked() {
                        if self.confirm_discard() {
                            self.doc = Document::default();
                            self.path = None;
                            self.loaded_bytes = None;
                            self.dirty = false;
                            self.insert_at = None;
                        }
                        ui.close();
                    }
                    if ui.button("Open                Ctrl+O").clicked() {
                        self.open();
                        ui.close();
                    }
                    if ui.button("Save                 Ctrl+S").clicked() {
                        self.save(false);
                        ui.close();
                    }
                    if ui.button("Save As   Ctrl+Shift+S").clicked() {
                        self.save(true);
                        ui.close();
                    }
                    if ui.button("Export               Ctrl+E").clicked() {
                        self.export(true);
                        ui.close();
                    }
                    if ui.button("Tạo file Text dữ liệu").clicked() {
                        self.regenerate_catalog_text();
                        ui.close();
                    }
                    if ui.button("Exit").clicked() {
                        ui.ctx().send_viewport_cmd(egui::ViewportCommand::Close);
                        ui.close();
                    }
                });
                ui.menu_button("Công cụ", |ui| {
                    if ui.button("Dữ liệu tùy chỉnh").clicked() {
                        self.custom_editor = Some(self.custom_rows.clone());
                        self.custom_cursor = None;
                        ui.close();
                    }
                    if ui.button("Copy cấu kiện").clicked() {
                        match self.doc.copy_component() {
                            Ok(()) => self.dirty = true,
                            Err(e) => self.error = e.into(),
                        }
                        ui.close();
                    }
                });
            });
        });
        egui::CentralPanel::default().show(ui, |ui| {
            ui.horizontal_top(|ui| {
                ui.vertical(|ui| {
                    ui.set_width(173.0);
                    ui.group(|ui| {
                        ui.label("Cấu Kiện");
                        ui.label("Tên cấu kiện");
                        ui.text_edit_singleline(&mut self.group_name);
                        ui.horizontal(|ui| {
                            ui.label("Số lượng");
                            ui.text_edit_singleline(&mut self.group_count);
                        });
                        ui.horizontal(|ui| {
                            if ui.add(action_button("Add")).clicked() {
                                self.add_group();
                            }
                            if ui.add(action_button("Mod")).clicked() {
                                if let (Some(i), Ok(n)) =
                                    (self.doc.selected_component(), self.group_count.parse())
                                {
                                    self.doc.rows[i].label = self.group_name.trim().to_owned();
                                    self.doc.rows[i].quantity = n;
                                    self.dirty = true;
                                } else {
                                    self.error =
                                        "Chưa chọn cấu kiện hoặc số lượng không hợp lệ".into();
                                }
                            }
                            if ui.add(action_button("Del")).clicked()
                                && rfd::MessageDialog::new()
                                    .set_title("Xác minh:")
                                    .set_description("Xóa cấu kiện đã chọn?")
                                    .set_buttons(rfd::MessageButtons::YesNo)
                                    .show()
                                    == rfd::MessageDialogResult::Yes
                            {
                                match self.doc.delete_component() {
                                    Ok(()) => self.dirty = true,
                                    Err(e) => self.error = e.into(),
                                }
                            }
                        });
                    });
                    ui.add_space(8.0);
                    ui.group(|ui| {
                        ui.set_min_height(330.0);
                        ui.label("Thống Kê");
                        if let Some((_, image)) =
                            self.icons.iter().find(|(id, _)| *id == self.type_id)
                        {
                            if ui
                                .add(
                                    egui::Button::image(
                                        egui::Image::new(image)
                                            .fit_to_exact_size(egui::vec2(52.0, 52.0)),
                                    )
                                    .frame(false),
                                )
                                .clicked()
                            {
                                self.show_picker = true;
                            }
                        }
                        let name = self
                            .catalog
                            .get(self.section)
                            .map(designation)
                            .unwrap_or_default();
                        if self.type_id == 91 {
                            let title = self
                                .custom_rows
                                .get(self.custom_selected)
                                .map_or("", |r| r.name.as_str());
                            egui::ComboBox::from_id_salt("custom-section")
                                .selected_text(title)
                                .width(150.0)
                                .show_ui(ui, |ui| {
                                    for (i, r) in self.custom_rows.iter().enumerate() {
                                        ui.selectable_value(&mut self.custom_selected, i, &r.name);
                                    }
                                });
                        } else if (1..=10).contains(&self.type_id) {
                            egui::ComboBox::from_id_salt("section")
                                .selected_text(name)
                                .width(150.0)
                                .show_ui(ui, |ui| {
                                    for (i, s) in self
                                        .catalog
                                        .iter()
                                        .enumerate()
                                        .filter(|(_, s)| s.typeid == self.type_id)
                                    {
                                        if ui
                                            .selectable_value(&mut self.section, i, designation(s))
                                            .clicked()
                                        {}
                                    }
                                });
                        }
                        ui.horizontal(|ui| {
                            ui.label("Số hiệu");
                            ui.add(egui::TextEdit::singleline(&mut self.label).desired_width(50.0));
                            if ui.add(action_button(">")).clicked() {
                                self.label = self.doc.next_label().to_string();
                            }
                        });
                        ui.horizontal(|ui| {
                            ui.label("Số lượng:");
                            ui.add(egui::TextEdit::singleline(&mut self.count).desired_width(50.0));
                        });
                        let size_count = match self.type_id {
                            11 => 4,
                            12 | 13 | 98 => 1,
                            _ => 0,
                        };
                        for i in 0..size_count {
                            ui.horizontal(|ui| {
                                ui.label(format!("S{} ...............", i + 1));
                                ui.add(
                                    egui::TextEdit::singleline(&mut self.sizes[i])
                                        .desired_width(70.0),
                                );
                            });
                        }
                        ui.add_space((125.0 - (size_count as f32) * 25.0).max(0.0));
                        if (1..=10).contains(&self.type_id) {
                            ui.label(format!(
                                "mo (kg/m) ....  {}",
                                self.catalog.get(self.section).map_or(0.0, |s| s.mo)
                            ));
                        } else if self.type_id == 91 {
                            ui.label(format!(
                                "mo (kg/m) ....  {}",
                                self.custom_rows
                                    .get(self.custom_selected)
                                    .map_or(0.0, |s| s.mass)
                            ));
                        } else {
                            ui.horizontal(|ui| {
                                ui.label("mo (kg/m) ....");
                                ui.add(
                                    egui::TextEdit::singleline(&mut self.mass).desired_width(70.0),
                                );
                            });
                        }
                        ui.horizontal(|ui| {
                            ui.label("L ................");
                            ui.add(
                                egui::TextEdit::singleline(&mut self.length).desired_width(70.0),
                            );
                        });
                    });
                    ui.horizontal(|ui| {
                        if ui.add_sized([73.0, 80.0], action_button("Add")).clicked() {
                            match self.statistic() {
                                Ok(row) => {
                                    self.doc.insert_before_hidden(row, &mut self.insert_at);
                                    if let Ok(n) = self.label.parse::<i32>() {
                                        self.label = n.saturating_add(1).to_string();
                                    }
                                    self.dirty = true
                                }
                                Err(e) => self.error = e,
                            }
                        }
                        ui.vertical(|ui| {
                            if ui
                                .add_sized([80.0, 38.0], action_button("Modify"))
                                .clicked()
                            {
                                if let Some(i) = self.doc.selected {
                                    if self.doc.rows[i].kind == 2 {
                                        match self.statistic() {
                                            Ok(row) => {
                                                self.doc.rows[i] = row;
                                                self.dirty = true
                                            }
                                            Err(e) => self.error = e,
                                        }
                                    }
                                }
                            }
                            if ui
                                .add_sized([80.0, 38.0], action_button("Delete"))
                                .clicked()
                            {
                                if let Some(i) =
                                    self.doc.selected.filter(|i| self.doc.rows[*i].kind == 2)
                                {
                                    self.doc.rows.remove(i);
                                    if let Some(boundary) = &mut self.insert_at {
                                        if i < *boundary {
                                            *boundary -= 1;
                                        }
                                    }
                                    if let Some(previous) = i.checked_sub(1) {
                                        self.selected(previous);
                                    } else {
                                        self.doc.selected = None;
                                    }
                                    self.dirty = true;
                                }
                            }
                        });
                    });
                });
                ui.separator();
                ui.vertical(|ui| {
                    egui::Frame::new()
                        .fill(Color32::WHITE)
                        .stroke(egui::Stroke::new(1.0, Color32::GRAY))
                        .show(ui, |ui| {
                            ui.set_min_size(egui::vec2(325.0, 536.0));
                            egui::ScrollArea::vertical()
                                .max_height(536.0)
                                .show(ui, |ui| {
                                    let mut selected = None;
                                    for (i, row) in self
                                        .doc
                                        .rows
                                        .iter()
                                        .enumerate()
                                        .take(self.insert_at.unwrap_or(self.doc.rows.len()))
                                    {
                                        let name = if row.kind == 1 {
                                            format!(
                                                "{}                              {}",
                                                row.label, row.quantity
                                            )
                                        } else {
                                            format!(
                                                "{}      {}      {}      {}",
                                                row.label,
                                                self.row_designation(row),
                                                row.length,
                                                row.quantity
                                            )
                                        };
                                        let color = if row.kind == 1 {
                                            Color32::from_rgb(35, 137, 10)
                                        } else {
                                            Color32::WHITE
                                        };
                                        if ui
                                            .add_sized(
                                                [320.0, 30.0],
                                                egui::Button::new(egui::RichText::new(name).color(
                                                    if row.kind == 1 {
                                                        Color32::WHITE
                                                    } else {
                                                        Color32::BLACK
                                                    },
                                                ))
                                                .fill(color)
                                                .selected(self.doc.selected == Some(i)),
                                            )
                                            .clicked()
                                        {
                                            selected = Some(i);
                                        }
                                    }
                                    if let Some(i) = selected {
                                        self.selected(i)
                                    }
                                });
                        });
                    let mut enabled = self.insert_at.is_some();
                    if ui.checkbox(&mut enabled, "Power Insert").changed() {
                        if enabled {
                            self.insert_at = self.doc.selected;
                            if let Some(i) = self.insert_at {
                                self.doc.selected = i.checked_sub(1);
                            }
                        } else {
                            self.insert_at = None;
                            self.doc.selected = self.doc.rows.len().checked_sub(1);
                        }
                    }
                });
            });
        });
        if !self.error.is_empty() {
            egui::Window::new("HA STK")
                .collapsible(false)
                .show(ui.ctx(), |ui| {
                    ui.label(&self.error);
                    if ui.button("OK").clicked() {
                        self.error.clear();
                    }
                });
        }
        if self.show_picker {
            let mut chosen = None;
            egui::Window::new("Chọn loại thép")
                .open(&mut self.show_picker)
                .show(ui.ctx(), |ui| {
                    egui::Grid::new("shape-picker")
                        .num_columns(6)
                        .show(ui, |ui| {
                            let layout = [
                                1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 0, 0, 11, 0, 0, 0, 0, 0, 12, 98, 0,
                                0, 0, 0, 13, 0, 0, 0, 0, 0, 99, 91, 0, 0, 0, 0,
                            ];
                            for (n, id) in layout.into_iter().enumerate() {
                                if let Some((_, image)) =
                                    self.icons.iter().find(|(key, _)| *key == id)
                                {
                                    if ui
                                        .add(egui::Button::image(
                                            egui::Image::new(image)
                                                .fit_to_exact_size(egui::vec2(52.0, 52.0)),
                                        ))
                                        .clicked()
                                    {
                                        chosen = Some(id);
                                    }
                                } else {
                                    ui.allocate_space(egui::vec2(52.0, 52.0));
                                }
                                if n % 6 == 5 {
                                    ui.end_row();
                                }
                            }
                        });
                });
            if let Some(id) = chosen {
                self.type_id = id;
                if let Some(i) = self.catalog.iter().position(|s| s.typeid == id) {
                    self.section = i;
                }
                self.show_picker = false;
            }
        }
        if let Some(rows) = &mut self.custom_editor {
            let mut accept = false;
            let mut cancel = false;
            egui::Window::new("Dữ liệu tùy chỉnh")
                .default_size([546.0, 620.0])
                .show(ui.ctx(), |ui| {
                    ui.horizontal(|ui| {
                        ui.label("STT");
                        ui.label("Tên");
                        ui.label("Mo (kg/m)");
                    });
                    ui.horizontal_top(|ui| {
                        egui::ScrollArea::vertical()
                            .max_height(450.0)
                            .show(ui, |ui| {
                                for (i, row) in rows.iter().enumerate() {
                                    if ui
                                        .selectable_label(
                                            self.custom_cursor == Some(i),
                                            format!(
                                                "{}     {}      {:.2}",
                                                row.id, row.name, row.mass
                                            ),
                                        )
                                        .clicked()
                                    {
                                        self.custom_cursor = Some(i);
                                    }
                                }
                            });
                        ui.vertical(|ui| {
                            if ui.add(action_button("Thêm")).clicked() {
                                self.custom_entry = Some((None, String::new(), "0.00".into()));
                            }
                            if ui.add(action_button("Hiệu chỉnh")).clicked() {
                                if let Some(i) = self.custom_cursor.filter(|i| *i < rows.len()) {
                                    self.custom_entry = Some((
                                        Some(i),
                                        rows[i].name.clone(),
                                        format!("{:.2}", rows[i].mass),
                                    ));
                                }
                            }
                            if ui.add(action_button("Xóa")).clicked() {
                                if let Some(i) = self.custom_cursor.filter(|i| *i < rows.len()) {
                                    if rfd::MessageDialog::new()
                                        .set_title("Xác minh:")
                                        .set_description(format!("Xóa dữ liệu: {}", rows[i].name))
                                        .set_buttons(rfd::MessageButtons::OkCancel)
                                        .show()
                                        == rfd::MessageDialogResult::Ok
                                    {
                                        rows.remove(i);
                                        self.custom_cursor = None;
                                    }
                                }
                            }
                        });
                    });
                    ui.horizontal(|ui| {
                        accept = ui.button("Hoàn thành").clicked();
                        cancel = ui.button("Hủy bỏ").clicked();
                    });
                });
            if cancel {
                self.custom_editor = None;
            } else if accept {
                match custom::save(&self.custom_path, self.custom_original.as_deref(), rows) {
                    Ok(bytes) => {
                        self.custom_original = Some(bytes);
                        self.custom_rows = rows.clone();
                        self.custom_editor = None;
                    }
                    Err(e) => self.error = e,
                }
            }
        }
        if let Some((index, name, mass)) = &mut self.custom_entry {
            let mut ok = false;
            let mut cancel = false;
            egui::Window::new("Hiệu chỉnh dữ liệu tùy chỉnh")
                .default_size([369.0, 230.0])
                .show(ui.ctx(), |ui| {
                    ui.horizontal(|ui| {
                        ui.label("Tên");
                        ui.text_edit_singleline(name);
                    });
                    ui.horizontal(|ui| {
                        ui.label("Mo (kg/m)");
                        ui.text_edit_singleline(mass);
                    });
                    ui.horizontal(|ui| {
                        ok = ui.add(action_button("Hoàn thành")).clicked();
                        cancel = ui.add(action_button("Hủy bỏ")).clicked();
                    });
                });
            if cancel {
                self.custom_entry = None;
            } else if ok {
                match (name.trim().is_empty(), mass.trim().parse::<f64>()) {
                    (false, Ok(m)) if m.is_finite() && !name.contains(['$', '\r', '\n']) => {
                        if let Some(rows) = &mut self.custom_editor {
                            if let Some(i) = *index {
                                if let Some(row) = rows.get_mut(i) {
                                    row.name = name.trim().into();
                                    row.mass = m;
                                }
                            } else {
                                let id = rows
                                    .iter()
                                    .map(|r| r.id)
                                    .max()
                                    .unwrap_or(0)
                                    .saturating_add(1);
                                rows.push(CustomSection {
                                    id,
                                    name: name.trim().into(),
                                    mass: m,
                                });
                                self.custom_cursor = Some(rows.len() - 1);
                            }
                        }
                        self.custom_entry = None;
                    }
                    _ => self.error = "Tên hoặc Mo không hợp lệ".into(),
                }
            }
        }
    }
}

fn main() -> eframe::Result {
    let icon_path = std::env::current_exe()
        .ok()
        .and_then(|p| p.parent().map(|p| p.join("Assets/Logo/logo_user_2026.png")));
    let icon = icon_path
        .and_then(|p| image::open(p).ok())
        .map(|i| i.to_rgba8());
    let mut viewport = egui::ViewportBuilder::default()
        .with_inner_size([542.0, 603.0])
        .with_resizable(false);
    if let Some(icon) = icon {
        viewport = viewport.with_icon(egui::IconData {
            width: icon.width(),
            height: icon.height(),
            rgba: icon.into_raw(),
        });
    }
    eframe::run_native(
        "HA STK",
        eframe::NativeOptions {
            viewport,
            ..Default::default()
        },
        Box::new(|cc| {
            cc.egui_ctx.set_theme(egui::Theme::Light);
            let mut style = (*cc.egui_ctx.style_of(egui::Theme::Light)).clone();
            style.visuals.panel_fill = Color32::WHITE;
            style.visuals.extreme_bg_color = Color32::WHITE;
            style.visuals.widgets.inactive.bg_stroke =
                egui::Stroke::new(1.0, Color32::from_gray(130));
            style.visuals.widgets.inactive.corner_radius = egui::CornerRadius::ZERO;
            style
                .text_styles
                .insert(egui::TextStyle::Body, egui::FontId::proportional(12.0));
            style
                .text_styles
                .insert(egui::TextStyle::Button, egui::FontId::proportional(12.0));
            cc.egui_ctx.set_style_of(egui::Theme::Light, style);
            if let Some(dir) =
                std::env::var_os("SystemRoot").map(|p| PathBuf::from(p).join("Fonts"))
            {
                if let Ok(bytes) = std::fs::read(dir.join("segoeui.ttf")) {
                    let mut fonts = egui::FontDefinitions::default();
                    fonts.font_data.insert(
                        "windows-ui".into(),
                        egui::FontData::from_owned(bytes).into(),
                    );
                    fonts
                        .families
                        .get_mut(&egui::FontFamily::Proportional)
                        .unwrap()
                        .insert(0, "windows-ui".into());
                    cc.egui_ctx.set_fonts(fonts);
                }
            }
            Ok(Box::new(App::default()))
        }),
    )
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn type_99_uses_entered_mass_without_catalog() {
        let app = App {
            type_id: 99,
            mass: "1.85".into(),
            length: "200".into(),
            count: "2".into(),
            ..Default::default()
        };
        let row = app.statistic().unwrap();
        assert_eq!(row.type_id, 99);
        assert_eq!(row.mass.to_string(), "1.85");
        assert_eq!(row.length, 200);
        assert_eq!(row.quantity, 2);
    }
    #[test]
    fn type_91_uses_custom_identity_and_mass() {
        let mut app = App {
            type_id: 91,
            ..Default::default()
        };
        app.custom_rows = vec![CustomSection {
            id: 7,
            name: "D20".into(),
            mass: 2.47,
        }];
        let row = app.statistic().unwrap();
        assert_eq!(row.sizes[0].coefficient, 7);
        assert_eq!(row.mass.to_string(), "2.47");
    }
}
