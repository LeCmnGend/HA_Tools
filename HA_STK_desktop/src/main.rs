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
    custom_preferred_id: Option<i32>,
    custom_editor: Option<Vec<CustomSection>>,
    custom_mass_edits: Vec<String>,
    custom_cursor: Option<usize>,
    custom_entry: Option<(Option<usize>, String, String)>,
    custom_pending_delete: Option<usize>,
}

impl Default for App {
    fn default() -> Self {
        let assets = std::env::current_exe()
            .ok()
            .and_then(|p| p.parent().map(|p| p.join("Assets")))
            .unwrap_or_default();
        let (catalog, mut catalog_error) =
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
        let (custom_rows, custom_original) = match custom::load(&custom_path) {
            Ok(data) => data,
            Err(error) => {
                if !catalog_error.is_empty() {
                    catalog_error.push('\n');
                }
                catalog_error.push_str(&format!("Không đọc được dữ liệu tùy chỉnh: {error}"));
                (Vec::new(), None)
            }
        };
        Self {
            doc: Document::default(),
            path: None,
            loaded_bytes: None,
            catalog,
            group_name: "DT-1".into(),
            group_count: "1".into(),
            // ASSUMPTION: Preserve the existing HA startup defaults until original runtime values are established.
            label: "1".into(),
            count: "2".into(),
            length: "200".into(),
            mass: "0".into(),
            sizes: std::array::from_fn(|_| "0".into()),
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
            custom_preferred_id: None,
            custom_editor: None,
            custom_mass_edits: Vec::new(),
            custom_cursor: None,
            custom_entry: None,
            custom_pending_delete: None,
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
        // ASSUMPTION: Preserve HA's Type 99 mass label until the protected original display is verified.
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
        // ASSUMPTION: Preserve HA's exact four-size catalog match until original behavior is verified.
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
        let (title, kind, extension) = if csv {
            ("Export dữ liệu STK", "CSV UTF-8", "csv")
        } else {
            ("Tạo file Text dữ liệu STK", "Text data", "txt")
        };
        if let Some(path) = rfd::FileDialog::new()
            .set_title(title)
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
    // ASSUMPTION: Preserve HA's catalog-text generator as a separate action.
    // The protected original menu handler remains unresolved; its archive reconstruction differs.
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
            // ASSUMPTION: Retain the previous selection when a stored section has no match.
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
            // ASSUMPTION: Retain all four HA size values, including hidden values,
            // until original persistence is verified; do not silently discard them.
            let mut sizes: [Decimal; 4] = std::array::from_fn(|_| Decimal {
                coefficient: 0,
                scale: 0,
            });
            for (i, size) in sizes.iter_mut().enumerate() {
                *size = self.sizes[i]
                    .parse()
                    .map_err(|_| format!("S{} không hợp lệ", i + 1))?;
            }
            (
                self.mass.parse().map_err(|_| "Khối lượng không hợp lệ")?,
                sizes,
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
        let error_was_open = !self.error.is_empty();
        let manager_was_open = self.custom_editor.is_some();
        let modal_open = manager_was_open || self.show_picker || !self.error.is_empty();
        if ui.ctx().input(|i| i.viewport().close_requested())
            && (modal_open || !self.confirm_discard())
        {
            ui.ctx()
                .send_viewport_cmd(egui::ViewportCommand::CancelClose);
        }
        egui::Panel::top("menu").show(ui, |ui| {
            if modal_open {
                ui.disable();
            }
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
                        self.export(false);
                        ui.close();
                    }
                    if ui.button("Tạo danh mục thép").clicked() {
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
                        self.custom_preferred_id = if self.type_id == 91 {
                            self.custom_rows.get(self.custom_selected).map(|row| row.id)
                        } else {
                            None
                        };
                        self.custom_mass_edits = self
                            .custom_rows
                            .iter()
                            .map(|row| format!("{:.2}", row.mass))
                            .collect();
                        self.custom_cursor = (!self.custom_rows.is_empty()).then_some(0);
                        ui.close();
                    }
                    if ui.button("Copy cấu kiện").clicked() {
                        let old_len = self.doc.rows.len();
                        match self.doc.copy_component() {
                            Ok(()) => {
                                if let Some(index) = self.doc.selected {
                                    if let Some(boundary) = &mut self.insert_at {
                                        if index <= *boundary {
                                            *boundary += self.doc.rows.len() - old_len;
                                        }
                                    }
                                    self.selected(index);
                                }
                                self.dirty = true;
                            }
                            Err(e) => self.error = e.into(),
                        }
                        ui.close();
                    }
                });
            });
        });
        egui::CentralPanel::default().show(ui, |ui| {
            if modal_open {
                ui.disable();
            }
            ui.horizontal_top(|ui| {
                ui.vertical(|ui| {
                    ui.set_width(173.0);
                    ui.group(|ui| {
                        ui.set_min_height(126.0);
                        ui.spacing_mut().item_spacing.y = 3.0;
                        ui.colored_label(Color32::from_rgb(56, 142, 60), "Cấu Kiện");
                        ui.label("Tên cấu kiện");
                        ui.add(
                            egui::TextEdit::singleline(&mut self.group_name).desired_width(157.0),
                        );
                        ui.horizontal(|ui| {
                            ui.spacing_mut().item_spacing.x = 1.0;
                            ui.add_sized([80.0, 21.0], egui::Label::new("Số lượng"));
                            ui.add(
                                egui::TextEdit::singleline(&mut self.group_count)
                                    .desired_width(80.0),
                            );
                        });
                        ui.horizontal(|ui| {
                            ui.spacing_mut().item_spacing.x = 1.0;
                            if ui.add_sized([64.0, 30.0], action_button("Add")).clicked() {
                                self.add_group();
                            }
                            if ui.add_sized([47.0, 30.0], action_button("Mod")).clicked() {
                                if let (Some(i), Ok(n)) =
                                    (self.doc.selected_component(), self.group_count.parse())
                                {
                                    // ASSUMPTION: Preserve HA's component rename behavior until the original handler is verified.
                                    self.doc.rows[i].label = self.group_name.trim().to_owned();
                                    self.doc.rows[i].quantity = n;
                                    self.dirty = true;
                                } else {
                                    self.error =
                                        "Chưa chọn cấu kiện hoặc số lượng không hợp lệ".into();
                                }
                            }
                            if ui.add_sized([47.0, 30.0], action_button("Del")).clicked() {
                                if let Some(index) = self.doc.selected_component() {
                                    let prompt = format!(
                                        "Bạn đã chọn xoá cấu kiện: '{}'?",
                                        self.doc.rows[index].label
                                    );
                                    if rfd::MessageDialog::new()
                                        .set_title("Xác minh:")
                                        .set_description(prompt)
                                        .set_buttons(rfd::MessageButtons::YesNo)
                                        .show()
                                        == rfd::MessageDialogResult::Yes
                                    {
                                        let old_len = self.doc.rows.len();
                                        match self.doc.delete_component() {
                                            Ok(()) => {
                                                if let Some(boundary) = &mut self.insert_at {
                                                    let removed = old_len - self.doc.rows.len();
                                                    if index < *boundary {
                                                        *boundary -= removed.min(*boundary - index);
                                                    }
                                                }
                                                self.dirty = true;
                                            }
                                            Err(e) => self.error = e.into(),
                                        }
                                    }
                                } else {
                                    self.error = "Chưa chọn cấu kiện.".into();
                                }
                            }
                        });
                    });
                    ui.add_space(8.0);
                    ui.group(|ui| {
                        ui.set_min_height(347.0);
                        ui.colored_label(Color32::from_rgb(56, 142, 60), "Thống Kê");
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
                        } else if ui
                            .add_sized([52.0, 52.0], egui::Button::new("..."))
                            .clicked()
                        {
                            self.show_picker = true;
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
                                .width(157.0)
                                .show_ui(ui, |ui| {
                                    for (i, r) in self.custom_rows.iter().enumerate() {
                                        ui.selectable_value(&mut self.custom_selected, i, &r.name);
                                    }
                                });
                        } else if (1..=10).contains(&self.type_id) {
                            let current_type = self.type_id;
                            egui::ComboBox::from_id_salt("section")
                                .selected_text(name)
                                .width(157.0)
                                .show_ui(ui, |ui| {
                                    // ASSUMPTION: Retain the existing HA type-filtered catalog until original behavior is verified.
                                    for (i, s) in self
                                        .catalog
                                        .iter()
                                        .enumerate()
                                        .filter(|(_, s)| s.typeid == current_type)
                                    {
                                        if ui
                                            .selectable_value(&mut self.section, i, designation(s))
                                            .clicked()
                                        {
                                            self.type_id = s.typeid;
                                        }
                                    }
                                });
                        } else if self.type_id == 99 {
                            egui::ComboBox::from_id_salt("type-99-empty")
                                .selected_text("")
                                .width(157.0)
                                .show_ui(ui, |_| {});
                        } else {
                            egui::ComboBox::from_id_salt("other-section")
                                .selected_text(name)
                                .width(157.0)
                                .show_ui(ui, |ui| {
                                    for (i, section) in self.catalog.iter().enumerate() {
                                        if ui
                                            .selectable_label(false, designation(section))
                                            .clicked()
                                        {
                                            self.section = i;
                                            self.type_id = section.typeid;
                                        }
                                    }
                                });
                        }
                        ui.horizontal(|ui| {
                            ui.spacing_mut().item_spacing.x = 1.0;
                            ui.add_sized([80.0, 21.0], egui::Label::new("Số hiệu"));
                            ui.add(egui::TextEdit::singleline(&mut self.label).desired_width(50.0));
                            if ui.add_sized([28.0, 23.0], action_button(">")).clicked() {
                                self.label = self.doc.next_label().to_string();
                            }
                        });
                        ui.horizontal(|ui| {
                            ui.spacing_mut().item_spacing.x = 1.0;
                            ui.add_sized([80.0, 21.0], egui::Label::new("Số lượng:"));
                            ui.add(egui::TextEdit::singleline(&mut self.count).desired_width(50.0));
                        });
                        let size_count = match self.type_id {
                            11 => 4,
                            12 | 13 | 98 => 1,
                            _ => 0,
                        };
                        for i in 0..size_count {
                            ui.horizontal(|ui| {
                                ui.spacing_mut().item_spacing.x = 1.0;
                                ui.add_sized(
                                    [80.0, 21.0],
                                    egui::Label::new(format!("S{} ...............", i + 1)),
                                );
                                ui.add(
                                    egui::TextEdit::singleline(&mut self.sizes[i])
                                        .desired_width(80.0),
                                );
                            });
                        }
                        ui.add_space((125.0 - (size_count as f32) * 25.0).max(0.0));
                        let mut display_mass = if (1..=10).contains(&self.type_id) {
                            self.catalog
                                .get(self.section)
                                .map_or(String::new(), |s| s.mo.to_string())
                        } else if self.type_id == 91 {
                            self.custom_rows
                                .get(self.custom_selected)
                                .map_or(String::new(), |s| s.mass.to_string())
                        } else {
                            self.mass.clone()
                        };
                        ui.horizontal(|ui| {
                            ui.spacing_mut().item_spacing.x = 1.0;
                            ui.add_sized([80.0, 21.0], egui::Label::new("mo (kg/m) ...."));
                            if (1..=10).contains(&self.type_id) || self.type_id == 91 {
                                ui.add_enabled(
                                    false,
                                    egui::TextEdit::singleline(&mut display_mass)
                                        .desired_width(80.0),
                                );
                            } else {
                                // ASSUMPTION: Keep HA manual mass entry for noncatalog types until original behavior is verified.
                                ui.add(
                                    egui::TextEdit::singleline(&mut self.mass).desired_width(80.0),
                                );
                            }
                        });
                        ui.horizontal(|ui| {
                            ui.spacing_mut().item_spacing.x = 1.0;
                            ui.add_sized([80.0, 21.0], egui::Label::new("L ................"));
                            ui.add(
                                egui::TextEdit::singleline(&mut self.length).desired_width(80.0),
                            );
                        });
                    });
                    ui.horizontal(|ui| {
                        if ui.add_sized([73.0, 84.0], action_button("Add")).clicked() {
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
                                .add_sized([80.0, 40.0], action_button("Modify"))
                                .clicked()
                            {
                                if let Some(i) = self.doc.selected {
                                    if self.doc.rows[i].kind == 1 {
                                        match self.group_count.parse() {
                                            Ok(quantity) => {
                                                self.doc.rows[i].quantity = quantity;
                                                self.dirty = true;
                                            }
                                            Err(_) => self.error = "Số lượng không hợp lệ".into(),
                                        }
                                    } else if self.doc.rows[i].kind == 2 {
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
                                .add_sized([80.0, 40.0], action_button("Delete"))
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
                            ui.set_min_size(egui::vec2(325.0, 548.0));
                            egui::ScrollArea::vertical()
                                .max_height(548.0)
                                .show(ui, |ui| {
                                    ui.spacing_mut().item_spacing.y = 0.0;
                                    let mut selected = None;
                                    for (i, row) in self
                                        .doc
                                        .rows
                                        .iter()
                                        .enumerate()
                                        .take(self.insert_at.unwrap_or(self.doc.rows.len()))
                                    {
                                        let (rect, response) = ui.allocate_exact_size(
                                            egui::vec2(325.0, 30.0),
                                            egui::Sense::click(),
                                        );
                                        let painter = ui.painter();
                                        let component = row.kind == 1;
                                        painter.rect_filled(
                                            rect,
                                            0,
                                            if component {
                                                Color32::from_rgb(56, 142, 60)
                                            } else {
                                                Color32::WHITE
                                            },
                                        );
                                        let row_border = egui::Stroke::new(
                                            1.0,
                                            Color32::from_rgb(165, 214, 167),
                                        );
                                        painter.rect_stroke(
                                            rect,
                                            0,
                                            row_border,
                                            egui::StrokeKind::Inside,
                                        );
                                        let text_color = if component {
                                            Color32::WHITE
                                        } else {
                                            Color32::from_rgb(33, 33, 33)
                                        };
                                        let font = egui::FontId::proportional(if component {
                                            14.0
                                        } else {
                                            12.0
                                        });
                                        let cells = if component {
                                            vec![
                                                (0.0, 271.0, row.label.clone()),
                                                (271.0, 325.0, row.quantity.to_string()),
                                            ]
                                        } else {
                                            vec![
                                                (0.0, 41.0, row.label.clone()),
                                                (41.0, 201.0, self.row_designation(row)),
                                                (201.0, 271.0, row.length.to_string()),
                                                (271.0, 325.0, row.quantity.to_string()),
                                            ]
                                        };
                                        for (left, right, text) in cells {
                                            let cell = egui::Rect::from_min_max(
                                                egui::pos2(rect.left() + left, rect.top()),
                                                egui::pos2(rect.left() + right, rect.bottom()),
                                            );
                                            let clipped = painter.with_clip_rect(cell);
                                            let right_aligned = component && left > 0.0;
                                            clipped.text(
                                                egui::pos2(
                                                    if right_aligned {
                                                        cell.right() - 6.0
                                                    } else {
                                                        cell.left() + 4.0
                                                    },
                                                    cell.center().y,
                                                ),
                                                if right_aligned {
                                                    egui::Align2::RIGHT_CENTER
                                                } else {
                                                    egui::Align2::LEFT_CENTER
                                                },
                                                text,
                                                font.clone(),
                                                text_color,
                                            );
                                            if !component && left > 0.0 {
                                                painter.line_segment(
                                                    [cell.left_top(), cell.left_bottom()],
                                                    row_border,
                                                );
                                            }
                                        }
                                        if self.doc.selected == Some(i) {
                                            painter.rect_stroke(
                                                rect,
                                                0,
                                                egui::Stroke::new(
                                                    3.0,
                                                    Color32::from_rgb(139, 195, 74),
                                                ),
                                                egui::StrokeKind::Inside,
                                            );
                                        }
                                        if response.clicked() {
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
            egui::Window::new("Thông báo")
                .collapsible(false)
                .resizable(false)
                .order(egui::Order::Foreground)
                .default_size([360.0, 130.0])
                .show(ui.ctx(), |ui| {
                    ui.add_sized([328.0, 60.0], egui::Label::new(&self.error).wrap());
                    let mut acknowledged = false;
                    ui.with_layout(egui::Layout::right_to_left(egui::Align::Center), |ui| {
                        acknowledged = ui
                            .add_sized([90.0, 30.0], egui::Button::new("Đồng ý"))
                            .clicked();
                    });
                    if error_was_open {
                        acknowledged |= ui.input(|input| {
                            input.key_pressed(egui::Key::Enter)
                                || input.key_pressed(egui::Key::Escape)
                        });
                    }
                    if acknowledged {
                        self.error.clear();
                    }
                });
        }
        if self.show_picker {
            let mut chosen = None;
            egui::Window::new("Chon loai thep")
                .open(&mut self.show_picker)
                .default_size([347.0, 348.0])
                .resizable(false)
                .collapsible(false)
                .show(ui.ctx(), |ui| {
                    egui::Grid::new("shape-picker")
                        .num_columns(6)
                        .spacing(egui::vec2(6.0, 6.0))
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
                                        .add_sized(
                                            [52.0, 52.0],
                                            egui::Button::image(
                                                egui::Image::new(image)
                                                    .fit_to_exact_size(egui::vec2(46.0, 46.0)),
                                            ),
                                        )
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
                // ASSUMPTION: Preserve HA's existing selection when the chosen type has no catalog entry.
                if let Some(i) = self.catalog.iter().position(|s| s.typeid == id) {
                    self.section = i;
                }
                self.show_picker = false;
            }
        }
        let error_open = !self.error.is_empty();
        let entry_was_open = self.custom_entry.is_some();
        let confirmation_was_open = self.custom_pending_delete.is_some();
        let custom_entry_open =
            self.custom_entry.is_some() || self.custom_pending_delete.is_some() || error_open;
        if let Some(rows) = &mut self.custom_editor {
            let mut accept = false;
            let mut cancel = false;
            let mut list_open = true;
            egui::Window::new("Dữ liệu tùy chỉnh")
                .id(egui::Id::unique("stk-custom-data-list"))
                .open(&mut list_open)
                .default_size([546.0, 620.0])
                .resizable(false)
                .collapsible(false)
                .show(ui.ctx(), |ui| {
                    if custom_entry_open {
                        ui.disable();
                    }
                    // Archive positions the grid 32 px from the left and 56 px from the top.
                    ui.add_space(32.0);
                    ui.horizontal_top(|ui| {
                        ui.add_space(24.0);
                        egui::Frame::new()
                            .fill(Color32::from_gray(169))
                            .stroke(egui::Stroke::new(1.0, Color32::from_gray(128)))
                            .show(ui, |ui| {
                                ui.set_width(411.0);
                                ui.spacing_mut().item_spacing.y = 0.0;
                                ui.horizontal(|ui| {
                                    ui.spacing_mut().item_spacing.x = 0.0;
                                    ui.add_sized([51.0, 24.0], egui::Label::new("STT"));
                                    ui.add_sized([194.0, 24.0], egui::Label::new("Tên"));
                                    ui.add_sized([106.0, 24.0], egui::Label::new("Mo (kG/m)"));
                                });
                                egui::ScrollArea::vertical()
                                    .max_height(473.0)
                                    .min_scrolled_height(473.0)
                                    .show(ui, |ui| {
                                        ui.vertical(|ui| {
                                            ui.spacing_mut().item_spacing.y = 0.0;
                                            for (i, row) in rows.iter_mut().enumerate() {
                                                let selected = self.custom_cursor == Some(i);
                                                ui.horizontal(|ui| {
                                                    ui.spacing_mut().item_spacing.x = 0.0;
                                                    let id = ui.add_sized(
                                                        [51.0, 24.0],
                                                        egui::Button::selectable(
                                                            selected,
                                                            row.id.to_string(),
                                                        ),
                                                    );
                                                    let name = ui.add_sized(
                                                        [194.0, 24.0],
                                                        egui::TextEdit::singleline(&mut row.name),
                                                    );
                                                    let mass = ui.add_sized(
                                                        [106.0, 24.0],
                                                        egui::TextEdit::singleline(
                                                            &mut self.custom_mass_edits[i],
                                                        ),
                                                    );
                                                    if id.clicked()
                                                        || name.gained_focus()
                                                        || mass.gained_focus()
                                                    {
                                                        self.custom_cursor = Some(i);
                                                    }
                                                });
                                            }
                                        });
                                    });
                            });
                        ui.add_space(9.0);
                        ui.vertical(|ui| {
                            ui.spacing_mut().item_spacing.y = 16.0;
                            if ui
                                .add_sized([85.0, 42.0], egui::Button::new("Thêm"))
                                .clicked()
                            {
                                self.custom_entry = Some((None, String::new(), "0.00".into()));
                            }
                            if ui
                                .add_sized([85.0, 42.0], egui::Button::new("Hiệu chỉnh"))
                                .clicked()
                            {
                                if let Some(i) = self.custom_cursor.filter(|i| *i < rows.len()) {
                                    self.custom_entry = Some((
                                        Some(i),
                                        rows[i].name.clone(),
                                        self.custom_mass_edits[i].clone(),
                                    ));
                                }
                            }
                            if ui
                                .add_sized([85.0, 42.0], egui::Button::new("Xóa"))
                                .clicked()
                            {
                                if let Some(i) = self.custom_cursor.filter(|i| *i < rows.len()) {
                                    self.custom_pending_delete = Some(i);
                                }
                            }
                        });
                    });
                    ui.add_space(10.0);
                    ui.horizontal_centered(|ui| {
                        ui.add_space(((ui.available_width() - 178.0) / 2.0).max(0.0));
                        accept = ui
                            .add_sized([85.0, 44.0], egui::Button::new("Hoàn thành"))
                            .clicked();
                        cancel = ui
                            .add_sized([85.0, 44.0], egui::Button::new("Hủy bỏ"))
                            .clicked();
                    });
                    if manager_was_open && !custom_entry_open {
                        accept |= ui.input(|input| input.key_pressed(egui::Key::Enter));
                        cancel |= ui.input(|input| input.key_pressed(egui::Key::Escape));
                    }
                });
            if cancel || (!list_open && !custom_entry_open) {
                self.custom_editor = None;
            } else if accept {
                let selected_id = self.custom_preferred_id;
                let parsed_masses: Result<Vec<f64>, _> = self
                    .custom_mass_edits
                    .iter()
                    .map(|text| text.trim().replace(',', ".").parse::<f64>())
                    .collect();
                let save_result = match parsed_masses {
                    Ok(values)
                        if values.len() == rows.len()
                            && values.iter().all(|value| value.is_finite()) =>
                    {
                        for (row, value) in rows.iter_mut().zip(values) {
                            row.mass = value;
                        }
                        custom::save(&self.custom_path, self.custom_original.as_deref(), rows)
                    }
                    _ => Err("Khối lượng không hợp lệ".into()),
                };
                match save_result {
                    Ok(bytes) => {
                        self.custom_original = Some(bytes);
                        self.custom_rows = rows.clone();
                        self.custom_selected = selected_id
                            .and_then(|id| self.custom_rows.iter().position(|row| row.id == id))
                            .unwrap_or_else(|| {
                                if self.custom_selected < self.custom_rows.len() {
                                    self.custom_selected
                                } else {
                                    0
                                }
                            });
                        self.custom_editor = None;
                    }
                    Err(e) => self.error = e,
                }
            }
        }
        if let Some((index, name, mass)) = &mut self.custom_entry {
            let mut ok = false;
            let mut cancel = false;
            let mut editor_open = true;
            egui::Window::new("Dữ liệu tùy chỉnh")
                .id(egui::Id::unique("stk-custom-data-editor"))
                .open(&mut editor_open)
                .default_size([369.0, 230.0])
                .resizable(false)
                .collapsible(false)
                .show(ui.ctx(), |ui| {
                    if error_open {
                        ui.disable();
                    }
                    ui.add_space(16.0);
                    ui.group(|ui| {
                        ui.set_min_width(333.0);
                        ui.set_min_height(113.0);
                        ui.add_space(12.0);
                        ui.horizontal(|ui| {
                            ui.add_sized([75.0, 20.0], egui::Label::new("Tên"));
                            ui.add(egui::TextEdit::singleline(name).desired_width(176.0));
                        });
                        ui.horizontal(|ui| {
                            ui.add_sized([75.0, 20.0], egui::Label::new("Mo (kG/m)"));
                            ui.add(egui::TextEdit::singleline(mass).desired_width(85.0));
                        });
                    });
                    ui.add_space(16.0);
                    ui.horizontal_centered(|ui| {
                        ui.add_space(((ui.available_width() - 178.0) / 2.0).max(0.0));
                        ok = ui
                            .add_sized([85.0, 45.0], egui::Button::new("Hoàn thành"))
                            .clicked();
                        cancel = ui
                            .add_sized([85.0, 45.0], egui::Button::new("Hủy bỏ"))
                            .clicked();
                    });
                    if entry_was_open && !error_open {
                        ok |= ui.input(|input| input.key_pressed(egui::Key::Enter));
                        cancel |= ui.input(|input| input.key_pressed(egui::Key::Escape));
                    }
                });
            if cancel || (!editor_open && !error_open) {
                self.custom_entry = None;
            } else if ok {
                let mass_text = mass.trim().replace(',', ".");
                match (name.trim().is_empty(), mass_text.parse::<f64>()) {
                    (false, Ok(m)) if m.is_finite() && !name.contains(['$', '\r', '\n']) => {
                        if let Some(rows) = &mut self.custom_editor {
                            if let Some(i) = *index {
                                if let Some(row) = rows.get_mut(i) {
                                    row.name = name.trim().into();
                                    row.mass = m;
                                    self.custom_mass_edits[i] = format!("{m:.2}");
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
                                self.custom_mass_edits.push(format!("{m:.2}"));
                                self.custom_cursor = Some(rows.len() - 1);
                                if self.type_id == 91 {
                                    self.custom_preferred_id = Some(id);
                                }
                            }
                        }
                        self.custom_entry = None;
                    }
                    _ => self.error = "Tên hoặc Mo không hợp lệ".into(),
                }
            }
        }
        if let Some(index) = self.custom_pending_delete {
            let mut confirm = false;
            let mut cancel = false;
            let mut confirmation_open = true;
            let name = self
                .custom_editor
                .as_ref()
                .and_then(|rows| rows.get(index))
                .map_or("", |row| row.name.as_str());
            egui::Window::new("Xác minh:")
                .id(egui::Id::unique("stk-custom-delete-confirmation"))
                .open(&mut confirmation_open)
                .default_size([298.0, 130.0])
                .resizable(false)
                .collapsible(false)
                .show(ui.ctx(), |ui| {
                    ui.horizontal(|ui| {
                        ui.add_sized([32.0, 32.0], egui::Label::new("?"));
                        ui.label(format!("Xóa dữ liệu: {name}"));
                    });
                    ui.add_space(20.0);
                    ui.horizontal(|ui| {
                        ui.add_space(80.0);
                        confirm = ui
                            .add_sized([80.0, 26.0], egui::Button::new("OK"))
                            .clicked();
                        cancel = ui
                            .add_sized([80.0, 26.0], egui::Button::new("Cancel"))
                            .clicked();
                    });
                    if confirmation_was_open {
                        confirm |= ui.input(|input| input.key_pressed(egui::Key::Enter));
                        cancel |= ui.input(|input| input.key_pressed(egui::Key::Escape));
                    }
                });
            if confirm {
                if let Some(rows) = &mut self.custom_editor {
                    if index < rows.len() && index < self.custom_mass_edits.len() {
                        if self.custom_preferred_id == Some(rows[index].id) {
                            self.custom_preferred_id = None;
                            self.custom_selected = index;
                        }
                        rows.remove(index);
                        self.custom_mass_edits.remove(index);
                        self.custom_cursor =
                            (!rows.is_empty()).then_some(index.min(rows.len().saturating_sub(1)));
                    }
                }
                self.custom_pending_delete = None;
            } else if cancel || !confirmation_open {
                self.custom_pending_delete = None;
            }
        }
    }
}

fn main() -> eframe::Result {
    let icon = image::load_from_memory(include_bytes!("../../Resources/HA_STK/Logo/HA_STK.ico"))
        .ok()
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
