#![windows_subsystem = "windows"]

use eframe::egui;
use std::io::Write;
use std::path::PathBuf;
mod calculation;
mod excel;
mod view;

const KEYS: [&str; 17] = [
    "A_Symbol", "B_Name", "C_Type", "D_Fi", "E_SL", "F_L1", "G_L2", "H_L3", "I_L4", "J_L5", "K_L6",
    "L_L7", "M_M", "N_R", "P_D", "Q_H", "xData",
];

// The WPF expression evaluator inserts multiplication between a number and
// parentheses, for example 2(100+50) and (100+50)2.
fn evaluate_expression(expression: &str) -> Result<f64, meval::Error> {
    let mut normalized = String::with_capacity(expression.len());
    let mut previous = None;
    for current in expression.chars().filter(|c| !c.is_whitespace()) {
        if previous.is_some_and(|p: char| {
            (p.is_ascii_digit() && current == '(') || (p == ')' && current.is_ascii_digit())
        }) {
            normalized.push('*');
        }
        normalized.push(current);
        previous = Some(current);
    }
    meval::eval_str(normalized)
}

fn shared_config_integer(key: &str, default: i32) -> i32 {
    let text = std::fs::read_to_string(r"C:\HA_TOOL\HA_CONFIG\HA_Config.txt").unwrap_or_default();
    let tag = format!("{{{key}:");
    text.split_once(&tag)
        .and_then(|(_, rest)| rest.split_once('}'))
        .and_then(|(v, _)| v.parse().ok())
        .unwrap_or(default)
}

fn shared_config_fis() -> Vec<i32> {
    let text = std::fs::read_to_string(r"C:\HA_TOOL\HA_CONFIG\HA_Config.txt").unwrap_or_default();
    let values: Vec<i32> = text
        .split_once("{SYS_KCS_CONFIG_Fi_Array:")
        .and_then(|(_, rest)| rest.split_once('}'))
        .map(|(s, _)| s.split(',').filter_map(|v| v.trim().parse().ok()).collect())
        .unwrap_or_default();
    if values.is_empty() {
        vec![6, 8, 10, 12, 14, 16, 18, 20, 22, 25, 28, 32]
    } else {
        values
    }
}

fn beam_combo(ui: &mut egui::Ui, id: &str, value: &mut String, choices: &[i32]) {
    egui::ComboBox::from_id_salt(id)
        .width(60.0)
        .selected_text(value.as_str())
        .show_ui(ui, |ui| {
            for number in choices {
                ui.selectable_value(value, number.to_string(), number.to_string());
            }
        });
}

#[derive(Clone)]
struct Row {
    fields: [String; 17],
}

impl Row {
    fn empty(kind: &str) -> Self {
        let mut fields = std::array::from_fn(|_| "0".to_string());
        fields[0] = kind.into();
        fields[1].clear();
        fields[16].clear();
        Self { fields }
    }
    fn dimensions(&self) -> Option<calculation::Dimensions> {
        let n = |i: usize| self.fields[i].parse::<i32>().ok();
        Some(calculation::Dimensions {
            kind: n(2)?,
            l: [n(5)?, n(6)?, n(7)?, n(8)?, n(9)?, n(10)?, n(11)?],
            m: n(12)?,
            r: n(13)?,
            d: n(14)?,
            quantity: n(4)?,
        })
    }
}

fn parse_tk6(bytes: &[u8]) -> Result<Vec<Row>, String> {
    let text = std::str::from_utf8(bytes)
        .map_err(|e| format!("Tệp không phải UTF-8: {e}"))?
        .trim_start_matches('\u{feff}');
    let mut rows = Vec::new();
    for (line_no, line) in text.lines().enumerate() {
        if line.trim().is_empty() {
            continue;
        }
        let mut row = Row::empty("0");
        let mut seen = [false; 17];
        for segment in line.split('$') {
            let (key, value) = segment
                .split_once(':')
                .ok_or_else(|| format!("Dòng {} sai định dạng", line_no + 1))?;
            let index = KEYS
                .iter()
                .position(|k| *k == key)
                .ok_or_else(|| format!("Dòng {} có khóa lạ: {key}", line_no + 1))?;
            if seen[index] {
                return Err(format!("Dòng {} có khóa trùng: {key}", line_no + 1));
            }
            seen[index] = true;
            row.fields[index] = value.to_string();
        }
        if seen.iter().any(|x| !x) {
            return Err(format!("Dòng {} thiếu trường", line_no + 1));
        }
        for i in (0..16).filter(|i| *i != 1) {
            row.fields[i]
                .parse::<i32>()
                .map_err(|_| format!("Dòng {}: {} không phải số nguyên", line_no + 1, KEYS[i]))?;
        }
        rows.push(row);
    }
    Ok(rows)
}

// ASSUMPTION: legacy files have 110-byte VB random records and use Windows-1258.
// This must be checked against an actual TK5 file from the user.
fn parse_tk5(bytes: &[u8]) -> Result<Vec<Row>, String> {
    const RECORD_SIZE: usize = 110;
    if bytes.is_empty() || bytes.len() % RECORD_SIZE != 0 {
        return Err("TK5 không khớp giả thiết 110 byte mỗi bản ghi".into());
    }
    let mut rows = Vec::new();
    for (index, record) in bytes.chunks_exact(RECORD_SIZE).enumerate() {
        let number = |at: usize| i32::from_le_bytes(record[at..at + 4].try_into().unwrap());
        let symbol = number(0);
        if symbol != 1 && symbol != 2 {
            return Err(format!("TK5 dòng {} có loại không hợp lệ", index + 1));
        }
        let (name, _, errors) = encoding_rs::WINDOWS_1258.decode(&record[4..54]);
        if errors {
            return Err(format!("TK5 dòng {} có tên không giải mã được", index + 1));
        }
        let mut row = Row::empty(&symbol.to_string());
        row.fields[1] = name.trim_matches([' ', '\0']).to_string();
        for (legacy_index, target_index) in [
            Some(2),
            Some(3),
            Some(4),
            Some(5),
            Some(6),
            Some(7),
            Some(8),
            None,
            Some(10),
            Some(11),
            Some(12),
            Some(13),
            Some(14),
            Some(15),
        ]
        .iter()
        .enumerate()
        {
            if let Some(target) = target_index {
                row.fields[*target] = number(54 + legacy_index * 4).to_string();
            }
        }
        rows.push(row);
    }
    Ok(rows)
}

fn serialize_tk6(rows: &[Row]) -> Result<Vec<u8>, String> {
    let mut text = String::from("\u{feff}");
    for (line_no, row) in rows.iter().enumerate() {
        for (i, value) in row.fields.iter().enumerate() {
            if value.contains(['$', '\r', '\n']) {
                return Err(format!(
                    "Dòng {}: {} chứa ký tự phân cách",
                    line_no + 1,
                    KEYS[i]
                ));
            }
            if i != 1 && i != 16 {
                value.parse::<i32>().map_err(|_| {
                    format!("Dòng {}: {} không phải số nguyên", line_no + 1, KEYS[i])
                })?;
            }
            if i > 0 {
                text.push('$');
            }
            text.push_str(KEYS[i]);
            text.push(':');
            text.push_str(value);
        }
        text.push_str("\r\n");
    }
    Ok(text.into_bytes())
}

fn save_document(
    path: &std::path::Path,
    rows: &[Row],
    original: Option<&[u8]>,
) -> Result<Vec<u8>, String> {
    let bytes = serialize_tk6(rows)?;
    if let Some(original) = original {
        let current =
            std::fs::read(path).map_err(|e| format!("Không đọc được tệp hiện tại: {e}"))?;
        if current != original {
            return Err("Tệp đã thay đổi bên ngoài. Hãy dùng Lưu thành tệp khác.".into());
        }
    }
    let parent = path.parent().ok_or("Không xác định được thư mục")?;
    let mut temp = tempfile::NamedTempFile::new_in(parent).map_err(|e| e.to_string())?;
    temp.write_all(&bytes).map_err(|e| e.to_string())?;
    temp.flush().map_err(|e| e.to_string())?;
    temp.persist(path).map_err(|e| e.error.to_string())?;
    Ok(bytes)
}

fn move_row(rows: &mut [Row], selected: usize, down: bool) -> Option<usize> {
    if selected >= rows.len() {
        return None;
    }
    if rows[selected].fields[0] != "1" {
        let target = if down {
            selected.checked_add(1)?
        } else {
            selected.checked_sub(1)?
        };
        if target >= rows.len() || rows[target].fields[0] == "1" {
            return None;
        }
        rows.swap(selected, target);
        return Some(target);
    }
    let end = (selected + 1..rows.len())
        .find(|&i| rows[i].fields[0] == "1")
        .unwrap_or(rows.len());
    if down {
        if end == rows.len() {
            return None;
        }
        let next_end = (end + 1..rows.len())
            .find(|&i| rows[i].fields[0] == "1")
            .unwrap_or(rows.len());
        rows[selected..next_end].rotate_left(end - selected);
        Some(selected + next_end - end)
    } else {
        let previous = (0..selected).rev().find(|&i| rows[i].fields[0] == "1")?;
        rows[previous..end].rotate_right(end - selected);
        Some(previous)
    }
}

struct Beam {
    name: String,
    values: [String; 10],
}

struct Settings {
    path: PathBuf,
    original: Option<Vec<u8>>,
    lines: [String; 8],
}
impl Settings {
    fn load() -> Result<Self, String> {
        let base = std::env::var_os("LOCALAPPDATA").ok_or("Không tìm thấy LOCALAPPDATA")?;
        let path = PathBuf::from(base).join("HA_CTK/Config/CTK/config_setting.txt");
        let original = if path.exists() {
            Some(std::fs::read(&path).map_err(|e| e.to_string())?)
        } else {
            None
        };
        let mut lines =
            ["True", "False", "True", "True", "100", "50", "True", "True"].map(str::to_string);
        if let Some(bytes) = &original {
            let text = std::str::from_utf8(bytes)
                .map_err(|e| e.to_string())?
                .trim_start_matches('\u{feff}');
            let data: Vec<_> = text.lines().collect();
            if data.len() != 8 {
                return Err("Cài đặt CTK không đủ tám dòng".into());
            }
            for (line, value) in lines.iter_mut().zip(data) {
                *line = value.to_string();
            }
        }
        Ok(Self {
            path,
            original,
            lines,
        })
    }
    fn save(&self) -> Result<(), String> {
        for i in [0, 1, 2, 3, 6, 7] {
            if !["true", "false"].contains(&self.lines[i].to_lowercase().as_str()) {
                return Err("Giá trị lựa chọn không hợp lệ".into());
            }
        }
        for i in [4, 5] {
            if !self.lines[i]
                .replace(',', ".")
                .parse::<f64>()
                .is_ok_and(f64::is_finite)
            {
                return Err("Độ dài không hợp lệ".into());
            }
        }
        if let Some(original) = &self.original {
            if std::fs::read(&self.path).map_err(|e| e.to_string())? != *original {
                return Err("Cài đặt đã thay đổi từ ứng dụng khác".into());
            }
        } else if self.path.exists() {
            return Err("Cài đặt đã được tạo từ ứng dụng khác".into());
        }
        let parent = self.path.parent().ok_or("Không xác định được thư mục")?;
        std::fs::create_dir_all(parent).map_err(|e| e.to_string())?;
        let mut temp = tempfile::NamedTempFile::new_in(parent).map_err(|e| e.to_string())?;
        temp.write_all(format!("\u{feff}{}\r\n", self.lines.join("\r\n")).as_bytes())
            .map_err(|e| e.to_string())?;
        temp.flush().map_err(|e| e.to_string())?;
        temp.persist(&self.path).map_err(|e| e.error.to_string())?;
        Ok(())
    }
}
impl Default for Beam {
    fn default() -> Self {
        Self {
            name: "D-1".into(),
            values: ["1", "12000", "220", "500", "12", "2", "12", "2", "8", "150"]
                .map(str::to_string),
        }
    }
}
impl Beam {
    fn rows(&self, hook_factor: i32) -> Result<Vec<Row>, String> {
        let v: Vec<i32> = self
            .values
            .iter()
            .map(|s| {
                s.parse::<i32>()
                    .map_err(|_| "Thông số dầm phải là số nguyên".to_string())
            })
            .collect::<Result<_, _>>()?;
        if self.name.trim().is_empty()
            || v.iter().any(|n| *n <= 0)
            || v[1] <= 50
            || v[2] <= 50
            || v[3] <= 50
        {
            return Err("Tên hoặc kích thước dầm không hợp lệ".into());
        }
        let mut group = Row::empty("1");
        group.fields[1] = self.name.clone();
        group.fields[4] = v[0].to_string();
        let mut bottom = Row::empty("2");
        bottom.fields[1] = "1".into();
        bottom.fields[2] = "1".into();
        bottom.fields[3] = v[4].to_string();
        bottom.fields[4] = v[5].to_string();
        bottom.fields[6] = (v[1] - 50).to_string();
        let mut top = Row::empty("2");
        top.fields[1] = "2".into();
        top.fields[2] = "8".into();
        top.fields[3] = v[6].to_string();
        top.fields[4] = v[7].to_string();
        top.fields[5] = (v[3] - 50).to_string();
        top.fields[6] = (v[1] - 50).to_string();
        top.fields[7] = (v[3] - 50).to_string();
        let mut stirrup = Row::empty("2");
        stirrup.fields[1] = "3".into();
        stirrup.fields[2] = "13".into();
        stirrup.fields[3] = v[8].to_string();
        stirrup.fields[4] =
            ((f64::from(v[1]) / f64::from(v[9])).round_ties_even() as i32).to_string();
        stirrup.fields[5] = (v[2] - 50).to_string();
        stirrup.fields[6] = (v[3] - 50).to_string();
        stirrup.fields[12] = v[8]
            .checked_mul(hook_factor)
            .ok_or("Tràn số chiều dài móc")?
            .to_string();
        Ok(vec![group, bottom, top, stirrup])
    }
}

enum ExportEvent {
    Progress(usize, usize),
    Finished(Result<(), String>),
}

#[derive(Default)]
struct App {
    rows: Vec<Row>,
    selected: Option<usize>,
    selected_rows: Vec<usize>,
    path: Option<PathBuf>,
    error: String,
    dirty: bool,
    loaded_bytes: Option<Vec<u8>>,
    shapes: Vec<(String, egui::TextureHandle)>,
    quick_open: bool,
    quick_expression: String,
    quick_normal_round: bool,
    quick_add_one: bool,
    beam: Option<Beam>,
    settings: Option<Settings>,
    topmost: bool,
    group_name: String,
    group_quantity: String,
    bar_draft: Option<Row>,
    show_shapes: bool,
    insert_mode: bool,
    insert_at: Option<usize>,
    export_channel: Option<std::sync::mpsc::Receiver<ExportEvent>>,
    export_progress: (usize, usize),
    title_icon: Option<egui::TextureHandle>,
    material_icons: std::collections::HashMap<&'static str, egui::TextureHandle>,
    dialog_icon: Option<egui::TextureHandle>,
    accept_icon: Option<egui::TextureHandle>,
    cancel_icon: Option<egui::TextureHandle>,
    settings_images: Vec<egui::TextureHandle>,
    settings_image: Option<usize>,
    copy_choices: Option<Vec<(usize, String, bool)>>,
}

impl App {
    fn open_copy_dialog(&mut self) {
        let choices: Vec<_> = self
            .rows
            .iter()
            .enumerate()
            .filter(|(_, r)| r.fields[0] == "1")
            .map(|(i, r)| (i, r.fields[1].clone(), false))
            .collect();
        if choices.is_empty() {
            self.error = "Chưa có cấu kiện để copy".into();
        } else {
            self.copy_choices = Some(choices);
        }
    }

    fn copy_groups(&mut self, indices: &[usize]) {
        let mut appended = Vec::new();
        for &i in indices {
            if self.rows.get(i).is_none_or(|r| r.fields[0] != "1") {
                continue;
            }
            let end = (i + 1..self.rows.len())
                .find(|&j| self.rows[j].fields[0] == "1")
                .unwrap_or(self.rows.len());
            let mut group = self.rows[i..end].to_vec();
            group[0].fields[1].push_str(" (copy)");
            appended.extend(group);
        }
        if !appended.is_empty() {
            self.rows.extend(appended);
            self.selected = self.rows.len().checked_sub(1);
            self.selected_rows = self.selected.into_iter().collect();
            self.dirty = true;
        }
    }
    fn ensure_drafts(&mut self) {
        if self.bar_draft.is_none() {
            self.group_name = "D1-1".into();
            self.group_quantity = "1".into();
            let mut row = Row::empty("2");
            row.fields[1] = "1".into();
            row.fields[2] = "1".into();
            row.fields[3] = "18".into();
            row.fields[4] = "2".into();
            row.fields[6] = "4000".into();
            self.bar_draft = Some(row);
        }
    }

    fn select_row(&mut self, index: usize, ctrl: bool, shift: bool) {
        if shift {
            let start = self.selected.unwrap_or(index);
            self.selected_rows = (start.min(index)..=start.max(index)).collect();
        } else if ctrl {
            if self.selected_rows.contains(&index) {
                self.selected_rows.retain(|i| *i != index);
            } else {
                self.selected_rows.push(index);
            }
        } else {
            self.selected_rows = vec![index];
        }
        self.selected = Some(index);
        let row = &self.rows[index];
        if row.fields[0] == "1" {
            self.group_name = row.fields[1].clone();
            self.group_quantity = row.fields[4].clone();
        } else {
            self.bar_draft = Some(row.clone());
        }
    }

    fn draft(&self, kind: &str, update: bool) -> Result<Row, String> {
        let mut row = if kind == "1" {
            let mut row = Row::empty("1");
            row.fields[1] = self.group_name.trim().into();
            row.fields[4] = self.group_quantity.clone();
            row
        } else {
            self.bar_draft.clone().ok_or("Không có dữ liệu cốt thép")?
        };
        for i in (0..16).filter(|i| *i != 1) {
            let v = evaluate_expression(row.fields[i].trim())
                .map_err(|_| format!("{} không hợp lệ", KEYS[i]))?;
            let v = v.round_ties_even();
            if !v.is_finite() || v < i32::MIN as f64 || v > i32::MAX as f64 {
                return Err(format!("{} vượt giới hạn", KEYS[i]));
            }
            row.fields[i] = (v as i32).to_string();
        }
        if row.fields[1].trim().is_empty() || row.fields[4].parse::<i32>().unwrap_or(0) <= 0 {
            return Err("Tên và số lượng phải hợp lệ".into());
        }
        if kind == "2" {
            let shape = row.fields[2].parse::<i32>().unwrap_or(0);
            let fi = row.fields[3].parse::<i32>().unwrap_or(0);
            if !(1..=40).contains(&fi) {
                return Err("Đường kính phải từ 1 đến 40".into());
            }
            let checks: &[(usize, &[i32])] = &[
                (5, &[5, 8, 13, 16, 17, 20, 21, 23, 27, 29, 37, 38, 40, 67]),
                (6, &[1, 3, 5, 8, 13, 16, 17, 20, 21, 23, 24, 27, 37, 38, 40]),
                (7, &[8, 16, 20, 21, 23, 24, 27, 37, 38]),
                (8, &[21, 23, 24]),
                (9, &[21]),
                (12, &[3, 13, 29]),
                (14, &[15, 67]),
                (15, &[29]),
                (13, &[40]),
            ];
            for (index, shapes) in checks {
                if shapes.contains(&shape) && row.fields[*index].parse::<i32>().unwrap_or(0) < 1 {
                    return Err(format!("{} phải lớn hơn 0", KEYS[*index]));
                }
            }
            if !update {
                let mut d = row.dimensions().ok_or("Dữ liệu thép không hợp lệ")?;
                let mut h = row.fields[15].parse::<i32>().unwrap_or(0);
                calculation::normalize_for_export(&mut d, &mut h);
                for (index, value) in d.l.into_iter().enumerate() {
                    row.fields[index + 5] = value.to_string();
                }
                row.fields[12] = d.m.to_string();
                row.fields[13] = d.r.to_string();
                row.fields[14] = d.d.to_string();
                row.fields[15] = h.to_string();
            }
        }
        serialize_tk6(std::slice::from_ref(&row))?;
        Ok(row)
    }

    fn put_draft(&mut self, kind: &str, update: bool) {
        let row = match self.draft(kind, update) {
            Ok(v) => v,
            Err(e) => {
                self.error = e;
                return;
            }
        };
        if update {
            if let Some(i) = self.selected.filter(|&i| self.rows[i].fields[0] == kind) {
                self.rows[i] = row;
                self.dirty = true;
            } else {
                self.error = "Chọn đúng dòng cần sửa".into();
            }
            return;
        }
        if kind == "1" && self.rows.last().is_some_and(|r| r.fields[0] == "1") {
            self.error = "Cấu kiện trước chưa có thống kê".into();
            return;
        }
        if kind == "2" && !self.rows.iter().any(|r| r.fields[0] == "1") {
            self.error = "Thêm cấu kiện trước khi thêm thép".into();
            return;
        }
        if kind == "1"
            && self
                .rows
                .iter()
                .any(|r| r.fields[0] == "1" && r.fields[1] == row.fields[1])
        {
            self.error = "Tên cấu kiện đã tồn tại".into();
            return;
        }
        let pos = if kind == "2" && self.insert_mode {
            self.insert_at
                .unwrap_or(self.rows.len())
                .min(self.rows.len())
        } else {
            self.rows.len()
        };
        if kind == "2" && !self.rows[..pos].iter().any(|r| r.fields[0] == "1") {
            self.error = "Chọn vị trí sau cấu kiện để chèn thép".into();
            return;
        }
        self.rows.insert(pos, row);
        if kind == "2" && self.insert_mode {
            self.insert_at = Some(pos + 1);
        }
        self.selected = Some(pos);
        self.selected_rows = vec![pos];
        self.dirty = true;
        self.error.clear();
        if kind == "2" {
            if let Some(bar) = self.bar_draft.as_mut() {
                if let Ok(number) = bar.fields[1].trim().parse::<i32>() {
                    if let Some(next) = number.checked_add(1) {
                        bar.fields[1] = next.to_string();
                    }
                }
            }
        } else if let Some((prefix, last)) = self.group_name.rsplit_once('-') {
            if let Ok(number) = last.parse::<i32>() {
                if let Some(next) = number.checked_add(1) {
                    self.group_name = format!("{prefix}-{next}");
                }
            }
        }
    }

    fn renumber_statistics(&mut self) {
        let mut number = 1;
        for row in &mut self.rows {
            match row.fields[0].as_str() {
                "1" => number = 1,
                "2" => {
                    row.fields[1] = number.to_string();
                    number += 1;
                }
                _ => {}
            }
        }
        if let Some(row) = self.bar_draft.as_mut() {
            row.fields[1] = number.to_string();
        }
        self.dirty = true;
    }

    fn remove_selected(&mut self, kind: &str) {
        let mut indices: Vec<usize> = self
            .selected_rows
            .iter()
            .copied()
            .filter(|&i| self.rows.get(i).is_some_and(|r| r.fields[0] == kind))
            .collect();
        if indices.is_empty() {
            if let Some(i) = self.selected.filter(|&i| self.rows[i].fields[0] == kind) {
                indices.push(i);
            }
        }
        if indices.is_empty() {
            self.error = "Chọn đúng dòng cần xóa".into();
            return;
        }
        if (kind == "2" && indices.len() == 1)
            || rfd::MessageDialog::new()
                .set_title("Xóa")
                .set_description("Xóa dòng đã chọn và các dòng thuộc cấu kiện?")
                .set_buttons(rfd::MessageButtons::YesNo)
                .show()
                == rfd::MessageDialogResult::Yes
        {
            indices.sort_unstable();
            indices.dedup();
            for i in indices.into_iter().rev() {
                let end = if kind == "1" {
                    (i + 1..self.rows.len())
                        .find(|&j| self.rows[j].fields[0] == "1")
                        .unwrap_or(self.rows.len())
                } else {
                    i + 1
                };
                let start = if kind == "2"
                    && i > 0
                    && end < self.rows.len()
                    && self.rows[i - 1].fields[0] == "1"
                    && self.rows[end].fields[0] == "1"
                {
                    i - 1
                } else {
                    i
                };
                self.rows.drain(start..end);
            }
            self.selected = None;
            self.selected_rows.clear();
            self.dirty = true;
        }
    }
    fn import_tk5(&mut self) {
        if !self.confirm_discard() {
            return;
        }
        if let Some(path) = rfd::FileDialog::new()
            .add_filter("TK5", &["tk5"])
            .pick_file()
        {
            match std::fs::read(path)
                .map_err(|e| e.to_string())
                .and_then(|b| parse_tk5(&b))
            {
                Ok(rows) => {
                    self.rows = rows;
                    self.path = None;
                    self.loaded_bytes = None;
                    self.selected = None;
                    self.selected_rows.clear();
                    self.dirty = true;
                    self.error = "ASSUMPTION: TK5 dùng bản ghi 110 byte và mã Windows-1258; chưa đối chiếu tệp thực.".into();
                }
                Err(error) => self.error = error,
            }
        }
    }
    fn open(&mut self) {
        if !self.confirm_discard() {
            return;
        }
        if let Some(path) = rfd::FileDialog::new()
            .add_filter("CTK", &["tk6"])
            .pick_file()
        {
            match std::fs::read(&path)
                .map_err(|e| e.to_string())
                .and_then(|b| parse_tk6(&b).map(|rows| (b, rows)))
            {
                Ok((bytes, rows)) => {
                    self.rows = rows;
                    self.path = Some(path);
                    self.loaded_bytes = Some(bytes);
                    self.dirty = false;
                    self.selected = None;
                    self.selected_rows.clear();
                    self.error.clear();
                }
                Err(error) => self.error = error,
            }
        }
    }

    fn confirm_discard(&self) -> bool {
        !self.dirty
            || rfd::MessageDialog::new()
                .set_title("HA CTK")
                .set_description("Dữ liệu chưa lưu sẽ bị bỏ. Tiếp tục?")
                .set_buttons(rfd::MessageButtons::YesNo)
                .show()
                == rfd::MessageDialogResult::Yes
    }

    fn save(&mut self, save_as: bool) {
        let Some(path) = (if save_as || self.path.is_none() {
            rfd::FileDialog::new()
                .add_filter("CTK", &["tk6"])
                .set_file_name("ThongKe.tk6")
                .save_file()
        } else {
            self.path.clone()
        }) else {
            return;
        };
        let original = if self.path.as_ref() == Some(&path) {
            self.loaded_bytes.as_deref()
        } else {
            None
        };
        let result = save_document(&path, &self.rows, original);
        match result {
            Ok(bytes) => {
                self.path = Some(path);
                self.loaded_bytes = Some(bytes);
                self.dirty = false;
                self.error.clear();
            }
            Err(error) => self.error = error,
        }
    }

    fn export_cad(&mut self) {
        let path = PathBuf::from(r"C:\HA_TOOL\HA_CTK\CTK Export.txt");
        if path.exists()
            && rfd::MessageDialog::new()
                .set_title("Xuất CAD")
                .set_description("Thay CTK Export.txt đang dùng bởi plugin CAD?")
                .set_buttons(rfd::MessageButtons::YesNo)
                .show()
                != rfd::MessageDialogResult::Yes
        {
            return;
        }
        match save_document(&path, &self.rows, None) {
            Ok(_) => self.error = "Đã xuất CTK Export.txt. Dùng lệnh ITK trong AutoCAD.".into(),
            Err(error) => self.error = error,
        }
    }

    fn export_excel(&mut self) {
        let Some(destination) = rfd::FileDialog::new()
            .add_filter("Excel", &["xlsx"])
            .set_file_name("ThongKe.xlsx")
            .save_file()
        else {
            return;
        };
        let root = std::env::current_exe()
            .ok()
            .and_then(|p| p.parent().map(|p| p.to_path_buf()))
            .unwrap_or_default();
        let lap = shared_config_integer("SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong", 40);
        if self.export_channel.is_some() {
            self.error = "Đang xuất Excel".into();
            return;
        }
        let rows = self.rows.clone();
        let (tx, rx) = std::sync::mpsc::channel();
        self.export_progress = (0, rows.len());
        self.export_channel = Some(rx);
        std::thread::spawn(move || {
            let result = excel::export(
                &rows,
                &root.join("HA CTK Resources/Form/CTK_2024.xlsx"),
                &root.join("HA CTK Resources/Form/Resources"),
                &destination,
                lap,
                |i, n| {
                    let _ = tx.send(ExportEvent::Progress(i, n));
                },
            );
            let _ = tx.send(ExportEvent::Finished(result));
        });
    }
}

impl eframe::App for App {
    fn ui(&mut self, ui: &mut egui::Ui, _: &mut eframe::Frame) {
        if self.title_icon.is_none() || self.settings_images.is_empty() {
            let load = |name: &str, bytes: &[u8]| {
                image::load_from_memory(bytes).ok().map(|image| {
                    let rgba = image.to_rgba8();
                    let color = egui::ColorImage::from_rgba_unmultiplied(
                        [rgba.width() as usize, rgba.height() as usize],
                        rgba.as_raw(),
                    );
                    ui.ctx()
                        .load_texture(name, color, egui::TextureOptions::LINEAR)
                })
            };
            self.title_icon = load(
                "ctk-title",
                include_bytes!("../../Resources/HA_CTK/Original/resources/windows-table.ico"),
            );
            self.dialog_icon = load(
                "ctk-dialog",
                include_bytes!("../../Resources/HA_CTK/Original/assets/images/global/favicon.ico"),
            );
            self.accept_icon = load(
                "ctk-accept",
                include_bytes!(
                    "../../Resources/HA_CTK/Original/assets/images/button/accept-16.png"
                ),
            );
            self.cancel_icon = load(
                "ctk-cancel",
                include_bytes!(
                    "../../Resources/HA_CTK/Original/assets/images/button/cancel-16.png"
                ),
            );
            macro_rules! material_icon {
                ($name:literal) => {
                    if let Some(texture) = load(
                        $name,
                        include_bytes!(concat!(
                            "../../Resources/HA_CTK/Original/MaterialDesign/",
                            $name,
                            ".png"
                        )),
                    ) {
                        self.material_icons.insert($name, texture);
                    }
                };
            }
            material_icon!("Plus");
            material_icon!("Autorenew");
            material_icon!("Minus");
            material_icon!("ArrowUp");
            material_icon!("ArrowDown");
            material_icon!("Calculator");
            material_icon!("Pin");
            material_icon!("Close");
            material_icon!("FileOutline");
            material_icon!("FolderOpen");
            material_icon!("ContentSave");
            material_icon!("ContentSaveAll");
            material_icon!("FileExport");
            material_icon!("ExitToApp");
            material_icon!("ContentCopy");
            material_icon!("Cog");
            material_icon!("FileExcelBox");
            self.settings_images = [
                include_bytes!("../../Resources/HA_CTK/Original/resources/l_steel.jpg").as_slice(),
                include_bytes!("../../Resources/HA_CTK/Original/resources/r_steel.jpg").as_slice(),
            ]
            .into_iter()
            .enumerate()
            .filter_map(|(i, b)| load(&format!("ctk-setting-{i}"), b))
            .collect();
        }
        let key = |key, shift| {
            ui.ctx()
                .input(|i| i.modifiers.ctrl && i.modifiers.shift == shift && i.key_pressed(key))
        };
        if self.export_channel.is_none() && key(egui::Key::N, false) && self.confirm_discard() {
            *self = Self::default();
        }
        if key(egui::Key::O, false) {
            self.open();
        }
        if key(egui::Key::S, false) {
            self.save(false);
        }
        if key(egui::Key::S, true) {
            self.save(true);
        }
        if key(egui::Key::I, false) {
            self.import_tk5();
        }
        if key(egui::Key::E, false) {
            self.export_cad();
        }
        let no_dialog = !self.quick_open
            && self.beam.is_none()
            && self.settings.is_none()
            && self.copy_choices.is_none()
            && !self.show_shapes
            && self.export_channel.is_none();
        if no_dialog && ui.ctx().input(|i| i.key_pressed(egui::Key::Escape)) {
            self.selected = None;
            self.selected_rows.clear();
        }
        if no_dialog && ui.ctx().input(|i| i.key_pressed(egui::Key::Enter)) {
            if self.selected.is_none() {
                self.put_draft("2", false);
            } else if self
                .selected
                .and_then(|i| self.rows.get(i))
                .is_some_and(|r| r.fields[0] == "2")
            {
                self.put_draft("2", true);
            }
        }
        if no_dialog
            && ui.ctx().input(|i| i.key_pressed(egui::Key::F5))
            && rfd::MessageDialog::new()
                .set_title("HA CTK")
                .set_description("Bạn muốn đánh lại số thứ tự thống kê?")
                .set_buttons(rfd::MessageButtons::YesNo)
                .show()
                == rfd::MessageDialogResult::Yes
        {
            self.renumber_statistics();
        }
        if no_dialog && !ui.ctx().egui_wants_keyboard_input() {
            if ui.ctx().input(|i| i.key_pressed(egui::Key::Delete)) {
                if let Some(kind) = self
                    .selected
                    .and_then(|i| self.rows.get(i))
                    .map(|r| r.fields[0].clone())
                {
                    self.remove_selected(&kind);
                }
            }
            for (key, down) in [(egui::Key::ArrowUp, false), (egui::Key::ArrowDown, true)] {
                if ui.ctx().input(|i| i.key_pressed(key)) {
                    if let Some(index) = self
                        .selected
                        .and_then(|i| move_row(&mut self.rows, i, down))
                    {
                        self.selected = Some(index);
                        self.selected_rows = vec![index];
                        self.dirty = true;
                    }
                }
            }
        }
        if self.shapes.is_empty() {
            if let Some(root) = std::env::current_exe()
                .ok()
                .and_then(|p| p.parent().map(|p| p.to_path_buf()))
            {
                if let Ok(files) = std::fs::read_dir(root.join("HA CTK Resources/Form/Resources")) {
                    for file in files.flatten() {
                        let name = file.file_name().to_string_lossy().to_string();
                        let Some(id) = name.strip_prefix('T').and_then(|x| x.strip_suffix(".bmp"))
                        else {
                            continue;
                        };
                        if id.parse::<i32>().is_err() {
                            continue;
                        }
                        let Ok(reader) = image::ImageReader::open(file.path()) else {
                            continue;
                        };
                        let Ok(reader) = reader.with_guessed_format() else {
                            continue;
                        };
                        let Ok(decoded) = reader.decode() else {
                            continue;
                        };
                        let rgba = decoded.to_rgba8();
                        let img = egui::ColorImage::from_rgba_unmultiplied(
                            [rgba.width() as usize, rgba.height() as usize],
                            rgba.as_raw(),
                        );
                        self.shapes.push((
                            id.to_string(),
                            ui.ctx().load_texture(
                                format!("shape-{id}"),
                                img,
                                egui::TextureOptions::LINEAR,
                            ),
                        ));
                    }
                    self.shapes
                        .sort_by_key(|(id, _)| id.parse::<i32>().unwrap_or(0));
                }
            }
        }
        if ui.ctx().input(|i| i.viewport().close_requested())
            && (self.export_channel.is_some() || !self.confirm_discard())
        {
            ui.ctx()
                .send_viewport_cmd(egui::ViewportCommand::CancelClose);
        }
        self.ensure_drafts();
        view::draw(self, ui);
        let mut finished = None;
        if let Some(rx) = &self.export_channel {
            loop {
                match rx.try_recv() {
                    Ok(ExportEvent::Progress(i, n)) => self.export_progress = (i, n),
                    Ok(ExportEvent::Finished(result)) => {
                        finished = Some(result);
                        break;
                    }
                    Err(std::sync::mpsc::TryRecvError::Empty) => break,
                    Err(std::sync::mpsc::TryRecvError::Disconnected) => {
                        finished = Some(Err("Tiến trình xuất kết thúc bất thường".into()));
                        break;
                    }
                }
            }
        }
        if let Some(result) = finished {
            self.export_channel = None;
            self.error = match result {
                Ok(()) => "Đã xuất Excel".into(),
                Err(error) => error,
            };
        }
        if self.export_channel.is_some() {
            ui.ctx()
                .request_repaint_after(std::time::Duration::from_millis(80));
            view::popup(
                ui.ctx(),
                "export-status",
                "Trạng thái xuất",
                view::ORIGINAL_EXPORT_WINDOW_SIZE,
                |ui| {
                    view::dialog_header(ui, "Trạng thái", self.dialog_icon.as_ref(), None);
                    egui::Frame::new()
                        .inner_margin(egui::Margin::same(10))
                        .show(ui, |ui| {
                            let (i, n) = self.export_progress;
                            ui.label(format!("Đang xuất {i}/{n}"));
                            ui.add_sized(
                                [275.0, 20.0],
                                egui::ProgressBar::new(if n == 0 {
                                    0.0
                                } else {
                                    i as f32 / n as f32
                                })
                                .fill(egui::Color32::from_rgb(56, 142, 60)),
                            );
                        });
                },
            );
        }
        if let Some(choices) = &mut self.copy_choices {
            let mut selected = None;
            let mut cancel = false;
            view::popup(
                ui.ctx(),
                "copy-selection",
                "Chọn các cấu kiện để copy",
                [350.0, 370.0],
                |ui| {
                    if ui.ctx().input(|i| {
                        i.key_pressed(egui::Key::Escape) || i.viewport().close_requested()
                    }) {
                        cancel = true;
                    }
                    if view::dialog_header(
                        ui,
                        "Chọn các cấu kiện để copy",
                        self.dialog_icon.as_ref(),
                        None,
                    ) {
                        cancel = true;
                    }
                    egui::Frame::new()
                        .inner_margin(egui::Margin::same(10))
                        .show(ui, |ui| {
                            egui::Frame::group(ui.style()).show(ui, |ui| {
                                ui.set_min_size(egui::vec2(320.0, 220.0));
                                egui::ScrollArea::vertical()
                                    .max_height(210.0)
                                    .show(ui, |ui| {
                                        for (_, name, checked) in choices.iter_mut() {
                                            ui.checkbox(checked, name.as_str());
                                        }
                                    });
                            });
                            ui.horizontal(|ui| {
                                if ui.button("Chọn tất cả").clicked() {
                                    for (_, _, checked) in choices.iter_mut() {
                                        *checked = true;
                                    }
                                }
                                if ui.button("Bỏ chọn").clicked() {
                                    for (_, _, checked) in choices.iter_mut() {
                                        *checked = false;
                                    }
                                }
                            });
                            ui.add_space(8.0);
                            let (ok, cancel_button) = view::dialog_buttons(
                                ui,
                                self.accept_icon.as_ref(),
                                self.cancel_icon.as_ref(),
                            );
                            if ok {
                                selected = Some(
                                    choices
                                        .iter()
                                        .filter_map(
                                            |(i, _, checked)| {
                                                if *checked { Some(*i) } else { None }
                                            },
                                        )
                                        .collect::<Vec<_>>(),
                                );
                            }
                            if cancel_button {
                                cancel = true;
                            }
                        });
                },
            );
            if cancel {
                self.copy_choices = None;
            } else if let Some(indices) = selected {
                self.copy_choices = None;
                self.copy_groups(&indices);
            }
        }
        if self.quick_open {
            let mut accept = None;
            view::popup(
                ui.ctx(),
                "quick-calc",
                view::ORIGINAL_QUICK_WINDOW_TITLE,
                [300.0, 265.0],
                |ui| {
                    if ui.ctx().input(|i| {
                        i.key_pressed(egui::Key::Escape) || i.viewport().close_requested()
                    }) {
                        accept = Some(f64::NAN);
                    }
                    let close = view::dialog_header(
                        ui,
                        view::ORIGINAL_QUICK_HEADER_TITLE,
                        self.dialog_icon.as_ref(),
                        None,
                    );
                    egui::Frame::new()
                        .inner_margin(egui::Margin::same(10))
                        .show(ui, |ui| {
                            ui.set_min_width(280.0);
                            ui.label("Nhập phép tính, ví dụ (5000/150+2)*2");
                            view::text_box(ui, &mut self.quick_expression, [270.0, 24.0]);
                            let result = evaluate_expression(&self.quick_expression)
                                .ok()
                                .filter(|v| v.is_finite())
                                .map(|v| {
                                    let value = if self.quick_normal_round {
                                        v.round_ties_even()
                                    } else {
                                        v.ceil()
                                    };
                                    value + if self.quick_add_one { 1.0 } else { 0.0 }
                                })
                                .filter(|v| *v >= i32::MIN as f64 && *v <= i32::MAX as f64);
                            ui.label(
                                result.map_or("Kết quả không hợp lệ".to_string(), |v| {
                                    format!("Kết quả: {v}")
                                }),
                            );
                            ui.radio_value(
                                &mut self.quick_normal_round,
                                false,
                                "Làm tròn tăng lên (Ví dụ 3.33 = 4)",
                            );
                            ui.radio_value(
                                &mut self.quick_normal_round,
                                true,
                                "Làm tròn thông thường (Ví dụ 3.33 = 3)",
                            );
                            ui.checkbox(&mut self.quick_add_one, "Cộng thêm 1");
                            ui.add_space(27.0);
                            let (ok, cancel) = view::dialog_buttons(
                                ui,
                                self.accept_icon.as_ref(),
                                self.cancel_icon.as_ref(),
                            );
                            if ok || ui.ctx().input(|i| i.key_pressed(egui::Key::Enter)) {
                                accept = result;
                            }
                            if cancel {
                                accept = Some(f64::NAN);
                            }
                        });
                    if close {
                        accept = Some(f64::NAN);
                    }
                },
            );
            if let Some(result) = accept {
                if result.is_nan() {
                    self.quick_open = false;
                } else if let Some(row) = self.bar_draft.as_mut() {
                    match Settings::load().and_then(|mut s| {
                        s.lines[2] = if !self.quick_normal_round {
                            "True"
                        } else {
                            "False"
                        }
                        .into();
                        s.lines[3] = if self.quick_add_one { "True" } else { "False" }.into();
                        s.save()
                    }) {
                        Ok(()) => {
                            row.fields[4] = (result as i32).to_string();
                            self.quick_open = false;
                        }
                        Err(error) => self.error = error,
                    }
                } else {
                    self.error = "Chọn dòng trước khi áp dụng kết quả.".into();
                }
            }
        }
        if let Some(beam) = &mut self.beam {
            let mut accepted = false;
            let mut cancelled = false;
            let diameters = shared_config_fis();
            view::popup(
                ui.ctx(),
                "simple-beam",
                "Thêm dầm đơn giản",
                [view::ORIGINAL_SIMPLE_BEAM_WIDTH, 565.0],
                |ui| {
                    if ui.ctx().input(|i| {
                        i.key_pressed(egui::Key::Escape) || i.viewport().close_requested()
                    }) {
                        cancelled = true;
                    }
                    let close = view::dialog_header(
                        ui,
                        "Thêm dầm đơn giản",
                        self.dialog_icon.as_ref(),
                        None,
                    );
                    egui::Frame::new()
                        .inner_margin(egui::Margin::same(10))
                        .show(ui, |ui| {
                            ui.horizontal_top(|ui| {
                                ui.vertical(|ui| {
                                    ui.set_width(255.0);
                                    view::frame_box(ui, "Tên cấu kiện", 235.0, |ui| {
                                        egui::Grid::new("beam-name").show(ui, |ui| {
                                            ui.label("Tên cấu kiện");
                                            view::text_box(ui, &mut beam.name, [100.0, 24.0]);
                                            ui.end_row();
                                            ui.label("Số lượng");
                                            view::text_box(ui, &mut beam.values[0], [100.0, 24.0]);
                                            ui.end_row();
                                        });
                                    });
                                    view::frame_box(ui, "Kích thước", 235.0, |ui| {
                                        egui::Grid::new("beam-dim").show(ui, |ui| {
                                            for (label, index) in [
                                                ("Chiều dài, L (mm)", 1),
                                                ("Chiều rộng, B (mm)", 2),
                                                ("Chiều rộng, H (mm)", 3),
                                            ] {
                                                ui.label(label);
                                                view::text_box(
                                                    ui,
                                                    &mut beam.values[index],
                                                    [100.0, 24.0],
                                                );
                                                ui.end_row();
                                            }
                                        });
                                    });
                                    view::frame_box(ui, "Thép dầm", 235.0, |ui| {
                                        for (title, a, b) in [
                                            ("Thép dầm, nhóm 1", 5, 4),
                                            ("Thép dầm, nhóm 2", 7, 6),
                                            ("Đai dầm, nhóm 3", 8, 9),
                                        ] {
                                            ui.label(title);
                                            ui.horizontal(|ui| {
                                                ui.label(if a == 8 {
                                                    "ø3"
                                                } else if a == 5 {
                                                    "n1"
                                                } else {
                                                    "n2"
                                                });
                                                beam_combo(
                                                    ui,
                                                    &format!("beam-{a}"),
                                                    &mut beam.values[a],
                                                    if a == 8 {
                                                        &diameters
                                                    } else {
                                                        &[1, 2, 3, 4, 5]
                                                    },
                                                );
                                                ui.label(if a == 8 {
                                                    "@3"
                                                } else if a == 5 {
                                                    "ø1"
                                                } else {
                                                    "ø2"
                                                });
                                                if a == 8 {
                                                    view::text_box(
                                                        ui,
                                                        &mut beam.values[b],
                                                        [60.0, 24.0],
                                                    );
                                                } else {
                                                    beam_combo(
                                                        ui,
                                                        &format!("beam-{b}"),
                                                        &mut beam.values[b],
                                                        &diameters,
                                                    );
                                                }
                                            });
                                        }
                                    });
                                });
                                let (canvas, _) = ui.allocate_exact_size(
                                    egui::vec2(250.0, 400.0),
                                    egui::Sense::hover(),
                                );
                                ui.painter().rect_filled(canvas, 0, egui::Color32::BLACK);
                                let width = beam.values[2]
                                    .parse::<f32>()
                                    .unwrap_or(220.0)
                                    .clamp(80.0, 1000.0);
                                let height = beam.values[3]
                                    .parse::<f32>()
                                    .unwrap_or(500.0)
                                    .clamp(80.0, 1500.0);
                                let scale = (110.0 / width).min(200.0 / height);
                                let section = egui::Rect::from_center_size(
                                    canvas.center() + egui::vec2(40.0, 0.0),
                                    egui::vec2(width * scale, height * scale),
                                );
                                ui.painter().rect_stroke(
                                    section,
                                    0,
                                    egui::Stroke::new(1.0, egui::Color32::GREEN),
                                    egui::StrokeKind::Inside,
                                );
                                let flange = section.width() / 6.0;
                                let flange_y = section.top() + section.height() / 4.0;
                                for x in [section.left(), section.right()] {
                                    let dx = if x == section.left() { -flange } else { flange };
                                    ui.painter().line_segment(
                                        [egui::pos2(x, flange_y), egui::pos2(x + dx, flange_y)],
                                        egui::Stroke::new(1.0, egui::Color32::GREEN),
                                    );
                                    ui.painter().line_segment(
                                        [
                                            egui::pos2(x + dx, flange_y),
                                            egui::pos2(x + dx, section.top()),
                                        ],
                                        egui::Stroke::new(1.0, egui::Color32::RED),
                                    );
                                }
                                ui.painter().line_segment(
                                    [
                                        egui::pos2(section.left() - flange, section.top()),
                                        egui::pos2(section.right() + flange, section.top()),
                                    ],
                                    egui::Stroke::new(1.0, egui::Color32::GREEN),
                                );
                                ui.painter().rect_stroke(
                                    section.shrink(10.0),
                                    2,
                                    egui::Stroke::new(1.0, egui::Color32::from_rgb(255, 165, 0)),
                                    egui::StrokeKind::Inside,
                                );
                                let orange = egui::Color32::from_rgb(255, 165, 0);
                                let cy = section.center().y;
                                let cx = section.left() - 70.0;
                                ui.painter().circle_stroke(
                                    egui::pos2(cx, cy),
                                    11.0,
                                    egui::Stroke::new(1.0, orange),
                                );
                                ui.painter().text(
                                    egui::pos2(cx, cy),
                                    egui::Align2::CENTER_CENTER,
                                    "3",
                                    egui::FontId::proportional(12.0),
                                    orange,
                                );
                                ui.painter().line_segment(
                                    [
                                        egui::pos2(cx + 11.0, cy),
                                        egui::pos2(section.left() + 10.0, cy),
                                    ],
                                    egui::Stroke::new(1.0, orange),
                                );
                                ui.painter().text(
                                    egui::pos2(cx + 14.0, cy - 5.0),
                                    egui::Align2::LEFT_BOTTOM,
                                    format!("ø{}a{}", beam.values[8], beam.values[9]),
                                    egui::FontId::proportional(12.0),
                                    orange,
                                );
                                for (y, index) in [
                                    (section.bottom() - 20.0, 5usize),
                                    (section.top() + 20.0, 7usize),
                                ] {
                                    let count = beam.values[index]
                                        .parse::<usize>()
                                        .unwrap_or(2)
                                        .clamp(1, 5);
                                    for i in 0..count {
                                        let fraction = if count == 1 {
                                            0.5
                                        } else {
                                            i as f32 / (count - 1) as f32
                                        };
                                        let x = section.left()
                                            + 18.0
                                            + fraction * (section.width() - 36.0);
                                        ui.painter().circle_filled(
                                            egui::pos2(x, y),
                                            4.0,
                                            egui::Color32::MAGENTA,
                                        );
                                    }
                                }
                            });
                            ui.add_space(8.0);
                            let (ok, cancel) = view::dialog_buttons(
                                ui,
                                self.accept_icon.as_ref(),
                                self.cancel_icon.as_ref(),
                            );
                            accepted = ok;
                            if cancel {
                                cancelled = true;
                            }
                        });
                    if close {
                        cancelled = true;
                    }
                },
            );
            if cancelled {
                self.beam = None;
            } else if accepted {
                let factor = shared_config_integer("SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc", 10);
                match beam.rows(factor) {
                    Ok(rows) => {
                        self.rows.extend(rows);
                        self.selected = self.rows.len().checked_sub(1);
                        self.selected_rows = self.selected.into_iter().collect();
                        self.dirty = true;
                        self.beam = None;
                    }
                    Err(error) => self.error = error,
                }
            }
        }
        if let Some(settings) = &mut self.settings {
            let mut save = false;
            let mut cancelled = false;
            let example = self
                .settings_image
                .and_then(|i| self.settings_images.get(i))
                .cloned();
            view::settings_popup(ui.ctx(), example.as_ref(), |ui| {
                if ui
                    .ctx()
                    .input(|i| i.key_pressed(egui::Key::Escape) || i.viewport().close_requested())
                {
                    cancelled = true;
                }
                if view::dialog_header(
                    ui,
                    "Các đoạn không xét",
                    self.dialog_icon.as_ref(),
                    self.material_icons.get("Close"),
                ) {
                    cancelled = true;
                }
                egui::Frame::new()
                    .inner_margin(egui::Margin::same(10))
                    .show(ui, |ui| {
                        ui.set_min_width(220.0);
                        view::frame_box(ui, "Độ dài các đoạn sẽ bỏ qua", 195.0, |ui| {
                            egui::Grid::new("settings-length").show(ui, |ui| {
                                ui.label("Độ dài thép");
                                if view::text_box(ui, &mut settings.lines[4], [95.0, 24.0])
                                    .clicked()
                                {
                                    self.settings_image = Some(0);
                                }
                                ui.end_row();
                                ui.label("Đoạn bẻ cong");
                                if view::text_box(ui, &mut settings.lines[5], [95.0, 24.0])
                                    .clicked()
                                {
                                    self.settings_image = Some(1);
                                }
                                ui.end_row();
                            });
                            ui.add_space(17.0);
                        });
                        ui.add_space(10.0);
                        view::frame_box(ui, "Cách chọn khoảng dải thép", 195.0, |ui| {
                            let mut dim = settings.lines[7].eq_ignore_ascii_case("true");
                            if ui.radio_value(&mut dim, true, "Chọn Dimension").changed() {
                                settings.lines[7] = "True".into();
                            }
                            if ui.radio_value(&mut dim, false, "Nhập tay").changed() {
                                settings.lines[7] = "False".into();
                            }
                            ui.add_space(7.0);
                        });
                        ui.add_space(34.0);
                        ui.horizontal(|ui| {
                            ui.add_space(35.0);
                            save = ui
                                .add_sized(
                                    [80.0, 36.0],
                                    egui::Button::new(
                                        egui::RichText::new("Hoàn thành")
                                            .color(egui::Color32::WHITE),
                                    )
                                    .fill(egui::Color32::from_rgb(13, 110, 253)),
                                )
                                .clicked();
                            if ui
                                .add_sized(
                                    [60.0, 36.0],
                                    egui::Button::new(
                                        egui::RichText::new("Hủy bỏ").color(egui::Color32::WHITE),
                                    )
                                    .fill(egui::Color32::from_rgb(237, 27, 36)),
                                )
                                .clicked()
                            {
                                cancelled = true;
                            }
                        });
                    });
            });
            if cancelled {
                self.settings = None;
                self.settings_image = None;
            } else if save {
                match settings.save() {
                    Ok(()) => {
                        self.settings = None;
                        self.settings_image = None;
                    }
                    Err(e) => self.error = e,
                }
            }
        }
    }

    fn clear_color(&self, _visuals: &egui::Visuals) -> [f32; 4] {
        [0.0, 0.0, 0.0, 0.0]
    }
}

fn main() -> eframe::Result {
    let icon = image::load_from_memory(include_bytes!(
        "../../Resources/HA_CTK/Original/resources/windows-table.ico"
    ))
    .expect("original CTK icon must decode")
    .to_rgba8();
    let icon_data = egui::IconData {
        width: icon.width(),
        height: icon.height(),
        rgba: icon.into_raw(),
    };
    eframe::run_native(
        "HA CTK",
        eframe::NativeOptions {
            viewport: egui::ViewportBuilder::default()
                .with_inner_size(view::ORIGINAL_WORKBENCH_SIZE)
                .with_icon(icon_data)
                .with_decorations(false)
                .with_min_inner_size([500.0, 600.0]),
            ..Default::default()
        },
        Box::new(|cc| {
            cc.egui_ctx.set_theme(egui::Theme::Light);
            let mut style = (*cc.egui_ctx.style_of(egui::Theme::Light)).clone();
            style.visuals = egui::Visuals::light();
            style.visuals.override_text_color = Some(egui::Color32::from_rgb(33, 33, 33));
            style.visuals.selection.bg_fill = egui::Color32::from_rgb(13, 110, 253);
            style
                .text_styles
                .insert(egui::TextStyle::Body, egui::FontId::proportional(12.0));
            style
                .text_styles
                .insert(egui::TextStyle::Button, egui::FontId::proportional(12.0));
            style.spacing.item_spacing = egui::vec2(4.0, 2.0);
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
                    if let Some(family) = fonts.families.get_mut(&egui::FontFamily::Proportional) {
                        family.insert(0, "windows-ui".into());
                    }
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
    fn quick_expression_accepts_desktop_implicit_multiplication() {
        assert_eq!(evaluate_expression("2(100+50)"), Ok(300.0));
        assert_eq!(evaluate_expression("(100+50)2"), Ok(300.0));
        assert_eq!(evaluate_expression("(5000/150+2)*2").unwrap().ceil(), 71.0);
        assert!(evaluate_expression("2(").is_err());
    }

    #[test]
    fn reads_utf8_bom_and_colons_in_values() {
        let line = KEYS
            .iter()
            .enumerate()
            .map(|(i, key)| {
                let value = if i == 1 {
                    "Dầm: A"
                } else if i == 16 {
                    "block:1"
                } else {
                    "1"
                };
                format!("{key}:{value}")
            })
            .collect::<Vec<_>>()
            .join("$");
        let rows = parse_tk6(format!("\u{feff}{line}\r\n").as_bytes()).unwrap();
        assert_eq!(rows.len(), 1);
        assert_eq!(rows[0].fields[1], "Dầm: A");
        assert_eq!(rows[0].fields[16], "block:1");
    }

    #[test]
    fn rejects_incomplete_row() {
        assert!(parse_tk6(b"A_Symbol:1$B_Name:X\r\n").is_err());
    }

    #[test]
    fn reads_supplied_sample_when_configured() {
        if let Some(path) = std::env::var_os("CTK_TK6_SAMPLE") {
            let bytes = std::fs::read(path).expect("read sample");
            let rows = parse_tk6(&bytes).expect("parse sample");
            assert!(!rows.is_empty());
            let reread = parse_tk6(&serialize_tk6(&rows).unwrap()).unwrap();
            assert_eq!(
                rows.iter().map(|r| &r.fields).collect::<Vec<_>>(),
                reread.iter().map(|r| &r.fields).collect::<Vec<_>>()
            );
        }
    }

    #[test]
    fn rejects_separator_in_field() {
        let mut row = Row::empty("1");
        row.fields[1] = "A$B".into();
        assert!(serialize_tk6(&[row]).is_err());
    }

    #[test]
    fn save_preserves_external_changes() {
        let dir = tempfile::tempdir().unwrap();
        let path = dir.path().join("document.tk6");
        let row = Row::empty("1");
        let original = save_document(&path, &[row.clone()], None).unwrap();
        std::fs::write(&path, b"external change").unwrap();
        assert!(save_document(&path, &[row], Some(&original)).is_err());
        assert_eq!(std::fs::read(path).unwrap(), b"external change");
    }

    #[test]
    fn inferred_tk5_layout_preserves_mapping() {
        let mut record = vec![b' '; 110];
        record[..4].copy_from_slice(&2i32.to_le_bytes());
        record[4..6].copy_from_slice(b"A1");
        for i in 0..14 {
            record[54 + i * 4..58 + i * 4].copy_from_slice(&((i + 1) as i32).to_le_bytes());
        }
        let row = &parse_tk5(&record).unwrap()[0];
        assert_eq!(row.fields[1], "A1");
        assert_eq!(row.fields[8], "7");
        assert_eq!(row.fields[9], "0");
        assert_eq!(row.fields[15], "14");
        assert!(parse_tk5(&record[..109]).is_err());
    }

    #[test]
    fn moves_groups_without_detaching_bars() {
        let mut rows = vec![
            Row::empty("1"),
            Row::empty("2"),
            Row::empty("1"),
            Row::empty("2"),
            Row::empty("2"),
        ];
        for (i, row) in rows.iter_mut().enumerate() {
            row.fields[1] = i.to_string();
        }
        assert_eq!(move_row(&mut rows, 0, true), Some(3));
        assert_eq!(
            rows.iter()
                .map(|r| r.fields[1].as_str())
                .collect::<Vec<_>>(),
            ["2", "3", "4", "0", "1"]
        );
        assert_eq!(move_row(&mut rows, 0, false), None);
        assert_eq!(move_row(&mut rows, 2, true), None);
    }

    #[test]
    fn simple_beam_uses_desktop_dimensions_and_hooks() {
        let rows = Beam::default().rows(10).unwrap();
        assert_eq!(rows.len(), 4);
        assert_eq!(rows[1].fields[6], "11950");
        assert_eq!(rows[2].fields[5], "450");
        assert_eq!(rows[3].fields[4], "80");
        assert_eq!(rows[3].fields[12], "80");
    }

    #[test]
    fn main_form_drafts_add_and_update_rows() {
        let mut app = App::default();
        app.ensure_drafts();
        assert_eq!(app.group_name, "D1-1");
        assert_eq!(app.bar_draft.as_ref().unwrap().fields[6], "4000");
        app.put_draft("1", false);
        app.put_draft("2", false);
        assert_eq!(app.rows.len(), 2);
        assert_eq!(app.rows[1].fields[2], "1");
        app.bar_draft.as_mut().unwrap().fields[6] = "5000".into();
        app.put_draft("2", true);
        assert_eq!(app.rows[1].fields[6], "5000");
    }

    #[test]
    fn statistic_input_evaluates_expression_and_clears_unused_dimensions() {
        let mut app = App::default();
        app.ensure_drafts();
        app.put_draft("1", false);
        let bar = app.bar_draft.as_mut().unwrap();
        bar.fields[5] = "999".into();
        bar.fields[6] = "2000*2".into();
        app.put_draft("2", false);
        assert_eq!(app.rows.len(), 2);
        assert_eq!(app.rows[1].fields[5], "0");
        assert_eq!(app.rows[1].fields[6], "4000");
    }

    #[test]
    fn insertion_keeps_existing_rows_and_group_order() {
        let mut app = App::default();
        app.ensure_drafts();
        app.put_draft("1", false);
        app.put_draft("2", false);
        app.insert_mode = true;
        app.insert_at = Some(1);
        app.bar_draft.as_mut().unwrap().fields[1] = "new".into();
        app.put_draft("2", false);
        assert_eq!(
            app.rows
                .iter()
                .map(|r| r.fields[1].as_str())
                .collect::<Vec<_>>(),
            ["D1-1", "new", "1"]
        );
    }

    #[test]
    fn settings_save_retains_all_eight_lines_and_detects_changes() {
        let dir = tempfile::tempdir().unwrap();
        let path = dir.path().join("config_setting.txt");
        let lines =
            ["True", "False", "True", "True", "100", "50", "True", "True"].map(str::to_string);
        let settings = Settings {
            path: path.clone(),
            original: None,
            lines,
        };
        settings.save().unwrap();
        let bytes = std::fs::read(&path).unwrap();
        assert_eq!(
            std::str::from_utf8(&bytes)
                .unwrap()
                .trim_start_matches('\u{feff}')
                .lines()
                .count(),
            8
        );
        assert!(settings.save().is_err());
    }

    #[test]
    fn copies_complete_selected_component() {
        let mut app = App::default();
        app.ensure_drafts();
        app.put_draft("1", false);
        app.put_draft("2", false);
        app.copy_groups(&[0]);
        assert_eq!(app.rows.len(), 4);
        assert_eq!(app.rows[2].fields[1], "D1-1 (copy)");
        assert_eq!(app.rows[3].fields[6], "4000");
    }

    #[test]
    fn renumber_restarts_for_each_component() {
        let mut app = App::default();
        app.ensure_drafts();
        app.put_draft("1", false);
        app.put_draft("2", false);
        app.put_draft("2", false);
        app.put_draft("1", false);
        app.put_draft("2", false);
        app.rows[1].fields[1] = "8".into();
        app.rows[2].fields[1] = "9".into();
        app.rows[4].fields[1] = "10".into();
        app.renumber_statistics();
        assert_eq!(
            (
                &app.rows[1].fields[1],
                &app.rows[2].fields[1],
                &app.rows[4].fields[1]
            ),
            (&"1".into(), &"2".into(), &"1".into())
        );
        assert_eq!(app.bar_draft.as_ref().unwrap().fields[1], "2");
    }

    #[test]
    fn original_window_icons_decode() {
        for bytes in [
            include_bytes!("../../Resources/HA_CTK/Original/resources/windows-table.ico")
                .as_slice(),
            include_bytes!("../../Resources/HA_CTK/Original/assets/images/global/favicon.ico")
                .as_slice(),
        ] {
            image::load_from_memory(bytes).unwrap();
        }
    }
}
