#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]
use eframe::egui::{self, Color32};
use serde_json::Value;
use std::{
    collections::{HashMap, HashSet},
    fs,
    io::{Cursor, Read, Write},
    path::{Path, PathBuf},
    process::Command,
    time::{Duration, Instant},
};

fn qc02_path() -> Result<PathBuf, String> {
    std::env::current_exe()
        .ok()
        .and_then(|p| p.parent().map(|d| d.join("Assets").join("original").join("data").join("QC022022 Default.txt")))
        .ok_or_else(|| "Không xác định được thư mục ứng dụng".to_owned())
}
const EMPTY_PROJECT: &str =
    include_str!("../../Resources/HA_EQL/Assets/original/data/forms/default-project.eql26");
const SPECTRUM_TEMPLATE: &[u8] =
    include_bytes!("../../Resources/HA_EQL/Assets/original/data/forms/FORM_GIA_TRI_PHO.xlsx");

#[derive(Clone)]
struct Province {
    id: i64,
    name: String,
    spectrum: i32,
}
#[derive(Clone)]
struct District {
    id: i64,
    province: i64,
    name: String,
    ag: f64,
}
#[derive(Clone, Debug)]
struct StructuralStory {
    id: i64,
    name: String,
    mass: f64,
}
#[derive(Clone, Debug)]
struct StructuralMode {
    id: i64,
    direction: String,
    period: f64,
    shapes: HashMap<i64, f64>,
}
#[derive(Clone, Debug)]
struct StructuralModel {
    stories: Vec<StructuralStory>,
    modes: Vec<StructuralMode>,
}
fn locations() -> Result<(Vec<Province>, Vec<District>), String> {
    let path = qc02_path()?;
    let qc02 = fs::read_to_string(&path)
        .map_err(|e| format!("Không đọc được dữ liệu địa danh {}: {e}", path.display()))?;
    let (mut ps, mut ds, mut section) = (Vec::new(), Vec::new(), "");
    for line in qc02.lines() {
        let line = line.trim_start_matches('\u{feff}');
        if let Some(name) = line.strip_prefix("TABLE*") {
            section = name.trim();
            continue;
        }
        let f: Vec<_> = line.split('$').collect();
        if section == "Tinh thanh" && f.len() >= 3 {
            if let (Ok(id), Ok(spectrum)) = (f[0].parse(), f[2].parse()) {
                ps.push(Province {
                    id,
                    name: f[1].into(),
                    spectrum,
                });
            }
        } else if section == "Quan huyen" && f.len() >= 6 {
            if let (Ok(id), Ok(ag), Ok(province)) = (f[0].parse(), f[3].parse(), f[5].parse()) {
                let name = if f[2].is_empty() {
                    f[1].to_owned()
                } else {
                    format!("{} — {}", f[1], f[2])
                };
                ds.push(District {
                    id,
                    province,
                    name,
                    ag,
                });
            }
        }
    }
    Ok((ps, ds))
}

struct App {
    provinces: Vec<Province>,
    districts: Vec<District>,
    province: i64,
    district: i64,
    soil: usize,
    consequence: usize,
    ductility: usize,
    structural: usize,
    kw: String,
    regular_elevation: bool,
    regular_plan: bool,
    acceleration_g: Option<f64>,
    acceleration_dialog: bool,
    kw_confirm: bool,
    acceleration_custom: bool,
    acceleration_real: bool,
    acceleration_input: String,
    method: usize,
    mode: usize,
    results: Vec<(f64, f64)>,
    path: Option<PathBuf>,
    tables: Option<Vec<(String, Vec<String>)>>,
    model: Option<StructuralModel>,
    status: String,
    toast_seen: String,
    toast_started: Option<Instant>,
    toast_kind: ToastKind,
    icons: Vec<egui::TextureHandle>,
}
#[derive(Clone, Copy)]
enum ToastKind {
    Success,
    Error,
    Warning,
}
/// Local time as .NET DateTime.ToString() on the en-US machine culture: "M/d/yyyy h:mm:ss tt".
/// Original toasts append this with no separator ("Đã lưu" + time).
fn dotnet_now() -> String {
    #[repr(C)]
    #[derive(Default)]
    struct SystemTime {
        year: u16,
        month: u16,
        day_of_week: u16,
        day: u16,
        hour: u16,
        minute: u16,
        second: u16,
        milliseconds: u16,
    }
    unsafe extern "system" {
        fn GetLocalTime(time: *mut SystemTime);
    }
    let mut t = SystemTime::default();
    unsafe { GetLocalTime(&mut t) };
    let hour12 = if t.hour % 12 == 0 { 12 } else { t.hour % 12 };
    let marker = if t.hour < 12 { "AM" } else { "PM" };
    format!("{}/{}/{} {}:{:02}:{:02} {}", t.month, t.day, t.year, hour12, t.minute, t.second, marker)
}
impl App {
    fn notify(&mut self, message: impl Into<String>, kind: ToastKind) {
        self.status = message.into();
        self.toast_kind = kind;
    }
    /// Original: Kw < 0.5 asks for confirmation before calculating (decoded 13782).
    fn kw_below_half(kw: &str) -> bool {
        kw.trim().parse::<f64>().is_ok_and(|k| k.is_finite() && k > 0. && k < 0.5)
    }
    fn run_calculation(&mut self) {
        match self.calculate() {
            Ok(()) => self.notify(format!("Đã tính toán xong\n{}", dotnet_now()), ToastKind::Success),
            Err(_) => self.notify(format!("Lỗi khi tính toán\n{}", dotnet_now()), ToastKind::Error),
        }
    }
}
impl Default for App {
    fn default() -> Self {
        let (provinces, districts, status) = match locations() {
            Ok((provinces, districts)) => (provinces, districts, String::new()),
            Err(error) => (Vec::new(), Vec::new(), error),
        };
        Self {
            provinces,
            districts,
            province: 56,
            district: 667,
            soil: 2,
            consequence: 3,
            ductility: 0,
            structural: 0,
            kw: "1".into(),
            regular_elevation: true,
            regular_plan: true,
            acceleration_g: None,
            acceleration_dialog: false,
            kw_confirm: false,
            acceleration_custom: false,
            acceleration_real: false,
            acceleration_input: "0.1".into(),
            method: 0,
            results: Vec::new(),
            path: None,
            tables: None,
            model: None,
            mode: 0,
            toast_seen: status.clone(),
            status,
            toast_started: None,
            toast_kind: ToastKind::Success,
            icons: Vec::new(),
        }
    }
}
const SOILS: [&str; 5] = ["A", "B", "C", "D", "E"];
const CONSEQUENCES: [&str; 4] = ["C1", "C2", "C3-a", "C3-b"];
const DUCTILITIES: [&str; 3] = ["DCL", "DCM", "DCH"];
const STRUCTURES: [&str; 5] = [
    "Hệ khung, hoặc tương đương",
    "Hệ tường, hoặc tương đương",
    "Hệ con lắc ngược",
    "Hệ tường không ghép",
    "Hệ dễ xoắn",
];
fn spectrum_display(value: f64) -> String {
    let scaled = (value * 10_000.0 * 100_000_000.0).round() / 100_000_000.0;
    format!("{:.4}", scaled.round_ties_even() / 10_000.0)
}
fn number(v: &Value, key: &str) -> Result<i64, String> {
    v.get(key)
        .and_then(Value::as_i64)
        .ok_or_else(|| format!("Thiếu hoặc sai trường {key}"))
}
fn id_index(id: i64, values: &[i64]) -> Result<usize, String> {
    values
        .iter()
        .position(|&x| x == id)
        .ok_or_else(|| format!("Mã không hỗ trợ: {id}"))
}
fn parse_tables(content: &str) -> Result<Vec<(String, Vec<String>)>, String> {
    let mut tables: Vec<(String, Vec<String>)> = Vec::new();
    for line in content.lines() {
        let line = line.trim_start_matches('\u{feff}');
        if let Some(name) = line.strip_prefix("TABLE*") {
            if name.trim().is_empty() {
                return Err("Thiếu tên bảng".into());
            }
            tables.push((name.to_owned(), Vec::new()));
        } else if !line.is_empty() {
            tables
                .last_mut()
                .ok_or("Dữ liệu trước tiêu đề bảng")?
                .1
                .push(line.to_owned());
        }
    }
    Ok(tables)
}
fn parse_structural_model(
    tables: &[(String, Vec<String>)],
) -> Result<Option<StructuralModel>, String> {
    let rows = |name: &str| -> Result<Vec<Value>, String> {
        let matches: Vec<_> = tables
            .iter()
            .filter(|(n, _)| n.eq_ignore_ascii_case(name))
            .collect();
        if matches.len() > 1 {
            return Err(format!("Bảng {name} bị trùng"));
        }
        matches.first().map_or(Ok(Vec::new()), |(_, rows)| {
            rows.iter()
                .map(|row| serde_json::from_str(row).map_err(|e| format!("{name}: {e}")))
                .collect()
        })
    };
    let raw_stories = rows("cSTR_Story_byMass")?;
    let raw_modes = rows("cSTR_Mode_Info")?;
    let raw_shapes = rows("cSTR_Building_Mode")?;
    if raw_stories.is_empty() && raw_modes.is_empty() && raw_shapes.is_empty() {
        return Ok(None);
    }
    if raw_stories.is_empty() || raw_modes.is_empty() || raw_shapes.is_empty() {
        return Err("Dữ liệu tầng, mode hoặc dạng dao động chưa đầy đủ".into());
    }
    let mut stories = Vec::new();
    let mut story_ids = HashSet::new();
    for row in raw_stories {
        let id = number(&row, "id")?;
        let name = row
            .get("label")
            .and_then(Value::as_str)
            .ok_or("Thiếu tên tầng")?
            .to_owned();
        let mass = row
            .get("Mass")
            .and_then(Value::as_f64)
            .ok_or("Thiếu khối lượng tầng")?;
        if id <= 0 || name.is_empty() || !mass.is_finite() || mass < 0. || !story_ids.insert(id) {
            return Err("Dữ liệu tầng không hợp lệ hoặc trùng mã".into());
        }
        stories.push(StructuralStory { id, name, mass });
    }
    stories.sort_by_key(|s| s.id);
    let mut shapes: HashMap<i64, HashMap<i64, f64>> = HashMap::new();
    for row in raw_shapes {
        let mode = number(&row, "mode_id")?;
        let story = number(&row, "order_id")?;
        let value = row
            .get("u")
            .and_then(Value::as_f64)
            .ok_or("Thiếu dạng dao động")?;
        if !value.is_finite()
            || !story_ids.contains(&story)
            || shapes
                .entry(mode)
                .or_default()
                .insert(story, value)
                .is_some()
        {
            return Err("Dạng dao động không hợp lệ hoặc bị trùng".into());
        }
    }
    let mut modes = Vec::new();
    let mut mode_ids = HashSet::new();
    for row in raw_modes {
        let id = number(&row, "mode_id")?;
        let direction = match row.get("dir") {
            Some(Value::String(s)) if s.eq_ignore_ascii_case("X") => "X",
            Some(Value::String(s)) if s.eq_ignore_ascii_case("Y") => "Y",
            Some(v) if v.as_i64() == Some(1) => "X",
            Some(v) if v.as_i64() == Some(2) => "Y",
            _ => return Err("Phương dao động không hợp lệ".into()),
        }
        .to_owned();
        let period = row
            .get("period")
            .and_then(Value::as_f64)
            .ok_or("Thiếu chu kỳ")?;
        let shape = shapes.remove(&id).ok_or("Thiếu dạng dao động")?;
        if id <= 0
            || !mode_ids.insert(id)
            || !period.is_finite()
            || period <= 0.
            || shape.len() != stories.len()
        {
            return Err("Mode hoặc dạng dao động không hợp lệ".into());
        }
        modes.push(StructuralMode {
            id,
            direction,
            period,
            shapes: shape,
        });
    }
    if !shapes.is_empty() {
        return Err("Dạng dao động không có mode tương ứng".into());
    }
    modes.sort_by_key(|m| m.id);
    Ok(Some(StructuralModel { stories, modes }))
}
fn set_excel_cell(
    xml: &mut String,
    address: &str,
    text: &str,
    numeric: bool,
) -> Result<(), String> {
    let pattern = format!(
        r#"<c\s+r="{}"([^>]*?)(?:/>|>.*?</c>)"#,
        regex::escape(address)
    );
    let re = regex::Regex::new(&pattern).map_err(|e| e.to_string())?;
    let caps = re
        .captures(xml)
        .ok_or_else(|| format!("Mẫu thiếu ô {address}"))?;
    let mut attrs = caps[1].to_owned();
    let type_re = regex::Regex::new(r#"\s+t="[^"]*""#).unwrap();
    attrs = type_re.replace_all(&attrs, "").into_owned();
    let escaped = text
        .replace('&', "&amp;")
        .replace('<', "&lt;")
        .replace('>', "&gt;");
    let replacement = if numeric {
        format!("<c r=\"{address}\"{attrs}><v>{escaped}</v></c>")
    } else {
        format!(
            "<c r=\"{address}\"{attrs} t=\"inlineStr\"><is><t xml:space=\"preserve\">{escaped}</t></is></c>"
        )
    };
    *xml = re
        .replacen(xml, 1, regex::NoExpand(&replacement))
        .into_owned();
    Ok(())
}
impl App {
    fn load(&mut self, path: PathBuf) -> Result<(), String> {
        let content = fs::read_to_string(&path).map_err(|e| e.to_string())?;
        let tables = parse_tables(&content)?;
        let model = parse_structural_model(&tables)?;
        let parse_table = |name: &str| -> Result<Value, String> {
            let rows: Vec<_> = tables.iter().filter(|t| t.0 == name).collect();
            if rows.len() != 1 || rows[0].1.len() != 1 {
                return Err(format!("Bảng {name} không hợp lệ"));
            }
            serde_json::from_str(&rows[0].1[0]).map_err(|e| e.to_string())
        };
        let design = parse_table("DESIGN CONFIG")?;
        let general = parse_table("PROJECT CONFIG")?;
        let loc = design.get("Building_Location").ok_or("Thiếu địa điểm")?;
        let province = number(loc, "TinhThanh_ID")?;
        let district = number(loc, "QuanHuyen_ID")?;
        if !self.provinces.iter().any(|p| p.id == province)
            || !self
                .districts
                .iter()
                .any(|d| d.id == district && d.province == province)
        {
            return Err("Không tìm thấy địa điểm trong QC02".into());
        }
        let soil = id_index(number(&general, "C_LoaiNenDat_ID")?, &[1, 2, 3, 4, 5])?;
        let consequence = id_index(number(&general, "D_Gamma_ID")?, &[0, 1, 2, 3])?;
        let ductility = id_index(number(&general, "E_CapDeo_ID")?, &[3, 1, 2])?;
        let structural = id_index(number(&general, "F_DacDiemKetCau_ID")?, &[1, 2, 5, 3, 4])?;
        let method = id_index(number(&general, "K_Method_ID")?, &[0, 1, 2])?;
        let kw = general
            .get("G_Kw")
            .and_then(Value::as_f64)
            .ok_or("Thiếu hệ số kw")?
            .to_string();
        let option = general
            .get("L_TuyChonGiaToc")
            .ok_or("Thiếu tùy chọn gia tốc")?;
        let acceleration_g = if option
            .get("A_isDefault")
            .and_then(Value::as_bool)
            .unwrap_or(true)
        {
            None
        } else {
            let v = option
                .get("C_Value")
                .and_then(Value::as_f64)
                .ok_or("Thiếu gia tốc")?;
            Some(
                if option
                    .get("B_isRealValue")
                    .and_then(Value::as_bool)
                    .unwrap_or(false)
                {
                    v / 9.81
                } else {
                    v
                },
            )
        };
        self.province = province;
        self.district = district;
        self.soil = soil;
        self.consequence = consequence;
        self.ductility = ductility;
        self.structural = structural;
        self.method = method;
        self.kw = kw;
        self.regular_elevation = general
            .get("H_Deudantheomatdung")
            .and_then(Value::as_bool)
            .unwrap_or(true);
        self.regular_plan = general
            .get("I_Deudantheomatbang")
            .and_then(Value::as_bool)
            .unwrap_or(true);
        self.acceleration_g = acceleration_g;
        self.tables = Some(tables);
        self.model = model;
        self.path = Some(path);
        self.results.clear();
        self.notify(format!("Đã mở file\n{}", dotnet_now()), ToastKind::Success);
        if self.method == 0 {
            self.calculate()?;
        }
        Ok(())
    }
    fn save(&mut self, path: PathBuf) -> Result<(), String> {
        self.parameters()?;
        let mut tables = match &self.tables {
            Some(t) => t.clone(),
            None => parse_tables(EMPTY_PROJECT)?,
        };
        for (name, rows) in &mut tables {
            if name != "DESIGN CONFIG" && name != "PROJECT CONFIG" {
                continue;
            }
            if rows.len() != 1 {
                return Err(format!("Bảng {name} không hợp lệ"));
            }
            let mut value: Value = serde_json::from_str(&rows[0]).map_err(|e| e.to_string())?;
            if name == "DESIGN CONFIG" {
                let location = value
                    .get_mut("Building_Location")
                    .and_then(Value::as_object_mut)
                    .ok_or("Thiếu địa điểm")?;
                location.insert("TinhThanh_ID".into(), self.province.into());
                location.insert("QuanHuyen_ID".into(), self.district.into());
            } else {
                let fields = value.as_object_mut().ok_or("Cấu hình không hợp lệ")?;
                fields.insert("C_LoaiNenDat_ID".into(), [1, 2, 3, 4, 5][self.soil].into());
                fields.insert("D_Gamma_ID".into(), [0, 1, 2, 3][self.consequence].into());
                fields.insert("E_CapDeo_ID".into(), [3, 1, 2][self.ductility].into());
                fields.insert(
                    "F_DacDiemKetCau_ID".into(),
                    [1, 2, 5, 3, 4][self.structural].into(),
                );
                let kw: f64 = self.kw.parse().map_err(|_| "Hệ số kw không hợp lệ")?;
                fields.insert("G_Kw".into(), serde_json::json!(kw));
                fields.insert("K_Method_ID".into(), self.method.into());
                fields.insert("H_Deudantheomatdung".into(), self.regular_elevation.into());
                fields.insert("I_Deudantheomatbang".into(), self.regular_plan.into());
                let option = fields
                    .get_mut("L_TuyChonGiaToc")
                    .and_then(Value::as_object_mut)
                    .ok_or("Thiếu tùy chọn gia tốc")?;
                option.insert("A_isDefault".into(), self.acceleration_g.is_none().into());
                if let Some(v) = self.acceleration_g {
                    option.insert("B_isRealValue".into(), false.into());
                    option.insert("C_Value".into(), serde_json::json!(v));
                }
            }
            rows[0] = serde_json::to_string(&value).map_err(|e| e.to_string())?;
        }
        let mut data = String::new();
        for (name, rows) in &tables {
            data.push_str("TABLE*");
            data.push_str(name);
            data.push('\n');
            for row in rows {
                data.push_str(row);
                data.push('\n');
            }
        }
        let directory = path.parent().ok_or("Đường dẫn không hợp lệ")?;
        let mut temporary =
            tempfile::NamedTempFile::new_in(directory).map_err(|e| e.to_string())?;
        temporary
            .write_all(data.as_bytes())
            .and_then(|_| temporary.as_file().sync_all())
            .map_err(|e| e.to_string())?;
        temporary.persist(&path).map_err(|e| e.to_string())?;
        self.tables = Some(tables);
        self.path = Some(path);
        Ok(())
    }
    fn parameters(&self) -> Result<(f64, f64, f64, f64, f64, f64, f64), String> {
        let p = self
            .provinces
            .iter()
            .find(|x| x.id == self.province)
            .ok_or("Chưa chọn tỉnh")?;
        let d = self
            .districts
            .iter()
            .find(|x| x.id == self.district && x.province == self.province)
            .ok_or("Chưa chọn huyện")?;
        let (s, tb, tc, td) = match (p.spectrum, self.soil) {
            (1, 0) => (1., 0.15, 0.4, 2.),
            (1, 1) => (1.2, 0.15, 0.5, 2.),
            (1, 2) => (1.15, 0.2, 0.6, 2.),
            (1, 3) => (1.35, 0.2, 0.8, 2.),
            (1, 4) => (1.4, 0.15, 0.5, 2.),
            (2, 0) => (1., 0.05, 0.25, 1.2),
            (2, 1) => (1.35, 0.05, 0.25, 1.2),
            (2, 2) => (1.5, 0.1, 0.25, 1.2),
            (2, 3) => (1.8, 0.1, 0.3, 1.2),
            (2, 4) => (1.6, 0.05, 0.25, 1.2),
            _ => return Err("Thiếu thông số phổ".into()),
        };
        let kw: f64 = self.kw.parse().map_err(|_| "Hệ số kw không hợp lệ")?;
        if !kw.is_finite() || kw <= 0. {
            return Err("Hệ số kw không hợp lệ".into());
        }
        let mut alpha = match (self.ductility, self.structural) {
            (1 | 2, 0) => 1.3,
            (1, 1) => 1.2,
            (2, 1 | 3) => 1.1,
            _ => 1.,
        };
        if self.ductility > 0 && !self.regular_plan {
            alpha = (1. + alpha) / 2.;
        }
        let mut q: f64 = match (self.ductility, self.structural) {
            (0, _) => 1.5,
            (1, 0 | 1) => 3. * alpha,
            (1, 2) => 1.5,
            (1, 3) => 3.,
            (1, 4) => 2.,
            (2, 0 | 1) => 4.5 * alpha,
            (2, 2) => 2.,
            (2, 3) => 4. * alpha,
            (2, 4) => 3.,
            _ => return Err("Hệ kết cấu không hợp lệ".into()),
        };
        if self.ductility > 0 && !self.regular_elevation {
            q *= 0.8;
        }
        q = (q * kw).max(1.5);
        let ag = self.acceleration_g.unwrap_or(d.ag) * 9.81;
        let gamma = [0.8, 1., 1.2, 1.4][self.consequence];
        Ok((ag, gamma, s, tb, tc, td, q))
    }
    fn calculate(&mut self) -> Result<(), String> {
        if self.method != 0 {
            return Err("Phương pháp này chưa được hỗ trợ".into());
        }
        let (ag, gamma, s, tb, tc, td, q) = self.parameters()?;
        let a = ag * gamma;
        self.results = (0..=100)
            .map(|i| {
                let t = i as f64 / 10.;
                let v = if t < tb {
                    a * s * (2. / 3. + t / tb * (2.5 / q - 2. / 3.))
                } else if t < tc {
                    a * s * 2.5 / q
                } else if t < td {
                    (a * s * 2.5 / q * tc / t).max(0.2 * a)
                } else {
                    (a * s * 2.5 / q * tc * td / (t * t)).max(0.2 * a)
                };
                (t, v)
            })
            .collect();
        Ok(())
    }
    fn export_spectrum(&mut self, path: &Path) -> Result<(), String> {
        self.calculate()?;
        let stem = path
            .file_stem()
            .and_then(|v| v.to_str())
            .ok_or("Tên tệp không hợp lệ")?;
        let txt_path = path.with_file_name(format!("{stem} Pho.txt"));
        if txt_path.exists() {
            return Err(format!(
                "Tệp phổ đã tồn tại: {}. Hãy chọn tên khác.",
                txt_path.display()
            ));
        }
        let (ag, gamma, s, tb, tc, td, q) = self.parameters()?;
        let province = self
            .provinces
            .iter()
            .find(|p| p.id == self.province)
            .ok_or("Thiếu tỉnh")?;
        let district = self
            .districts
            .iter()
            .find(|d| d.id == self.district)
            .ok_or("Thiếu huyện")?;
        let mut archive =
            zip::ZipArchive::new(Cursor::new(SPECTRUM_TEMPLATE)).map_err(|e| e.to_string())?;
        let mut output = Cursor::new(Vec::new());
        {
            let mut writer = zip::ZipWriter::new(&mut output);
            for index in 0..archive.len() {
                let mut file = archive.by_index(index).map_err(|e| e.to_string())?;
                let name = file.name().to_owned();
                if name == "xl/calcChain.xml" {
                    continue;
                }
                let mut bytes = Vec::new();
                file.read_to_end(&mut bytes).map_err(|e| e.to_string())?;
                if name == "xl/_rels/workbook.xml.rels" {
                    let xml = String::from_utf8(bytes).map_err(|e| e.to_string())?;
                    let re =
                        regex::Regex::new(r#"<Relationship\b[^>]*Type="[^"]*/calcChain"[^>]*/>"#)
                            .unwrap();
                    if !re.is_match(&xml) {
                        return Err("Không tìm thấy liên kết chuỗi tính toán".into());
                    }
                    bytes = re.replace(&xml, "").into_owned().into_bytes();
                } else if name == "[Content_Types].xml" {
                    let xml = String::from_utf8(bytes).map_err(|e| e.to_string())?;
                    let re =
                        regex::Regex::new(r#"<Override\b[^>]*PartName="/xl/calcChain.xml"[^>]*/>"#)
                            .unwrap();
                    if !re.is_match(&xml) {
                        return Err("Không tìm thấy khai báo chuỗi tính toán".into());
                    }
                    bytes = re.replace(&xml, "").into_owned().into_bytes();
                } else if name == "xl/worksheets/sheet1.xml" {
                    let mut xml = String::from_utf8(bytes).map_err(|e| e.to_string())?;
                    let texts = [
                        ("F5", province.name.as_str()),
                        ("F6", district.name.as_str()),
                        ("F7", SOILS[self.soil]),
                        ("F10", DUCTILITIES[self.ductility]),
                        ("F11", STRUCTURES[self.structural]),
                    ];
                    for (cell, value) in texts {
                        set_excel_cell(&mut xml, cell, value, false)?;
                    }
                    set_excel_cell(
                        &mut xml,
                        "F8",
                        &format!("Loại {}", province.spectrum),
                        false,
                    )?;
                    set_excel_cell(
                        &mut xml,
                        "F12",
                        &format!(
                            "Đứng: {}; Mặt bằng: {}",
                            if self.regular_elevation {
                                "Có"
                            } else {
                                "Không"
                            },
                            if self.regular_plan { "Có" } else { "Không" }
                        ),
                        false,
                    )?;
                    for (cell, value) in [
                        ("F9", gamma),
                        ("F13", self.kw.parse().map_err(|_| "kw không hợp lệ")?),
                        ("E17", ag / 9.81),
                        ("E18", ag),
                        ("E19", ag * gamma),
                        ("E20", s),
                        ("E21", tb),
                        ("E22", tc),
                        ("E23", td),
                        ("E24", q),
                    ] {
                        set_excel_cell(&mut xml, cell, &value.to_string(), true)?;
                    }
                    for i in 0..21 {
                        set_excel_cell(
                            &mut xml,
                            &format!("C{}", 39 + i),
                            &self.results[i].1.to_string(),
                            true,
                        )?;
                    }
                    for i in 21..41 {
                        set_excel_cell(
                            &mut xml,
                            &format!("F{}", 39 + i - 21),
                            &self.results[i].1.to_string(),
                            true,
                        )?;
                    }
                    set_excel_cell(&mut xml, "F59", &self.results[100].1.to_string(), true)?;
                    bytes = xml.into_bytes();
                } else if name == "xl/worksheets/sheet3.xml" {
                    let mut xml = String::from_utf8(bytes).map_err(|e| e.to_string())?;
                    for i in 0..41 {
                        set_excel_cell(
                            &mut xml,
                            &format!("B{}", i + 1),
                            &self.results[i].1.to_string(),
                            true,
                        )?;
                    }
                    bytes = xml.into_bytes();
                } else if name == "xl/charts/chart1.xml" {
                    let mut xml = String::from_utf8(bytes).map_err(|e| e.to_string())?;
                    let start = xml.find("<c:yVal>").ok_or("Thiếu dữ liệu biểu đồ")?;
                    let end = xml[start..]
                        .find("</c:yVal>")
                        .ok_or("Thiếu dữ liệu biểu đồ")?
                        + start;
                    let mut segment = xml[start..end].to_owned();
                    for i in 0..41 {
                        let re = regex::Regex::new(&format!(
                            r#"(<c:pt idx="{}"><c:v>)[^<]*(</c:v></c:pt>)"#,
                            i
                        ))
                        .unwrap();
                        if !re.is_match(&segment) {
                            return Err(format!("Thiếu điểm biểu đồ {i}"));
                        }
                        segment = re
                            .replace(&segment, format!("${{1}}{}${{2}}", self.results[i].1))
                            .into_owned();
                    }
                    xml.replace_range(start..end, &segment);
                    bytes = xml.into_bytes();
                }
                let options =
                    zip::write::SimpleFileOptions::default().compression_method(file.compression());
                writer
                    .start_file(name, options)
                    .map_err(|e| e.to_string())?;
                writer.write_all(&bytes).map_err(|e| e.to_string())?;
            }
            writer.finish().map_err(|e| e.to_string())?;
        }
        let mut temporary =
            tempfile::NamedTempFile::new_in(path.parent().ok_or("Đường dẫn không hợp lệ")?)
                .map_err(|e| e.to_string())?;
        temporary
            .write_all(output.get_ref())
            .and_then(|_| temporary.as_file().sync_all())
            .map_err(|e| e.to_string())?;
        let text = self
            .results
            .iter()
            .enumerate()
            .map(|(i, (t, v))| {
                format!(
                    "{}\t{}",
                    if i == 100 {
                        "10".to_owned()
                    } else {
                        format!("{t:.4}")
                    },
                    spectrum_display(*v)
                )
            })
            .collect::<Vec<_>>()
            .join("\r\n")
            + "\r\n";
        let mut txt =
            tempfile::NamedTempFile::new_in(path.parent().ok_or("Đường dẫn không hợp lệ")?)
                .map_err(|e| e.to_string())?;
        txt.write_all(text.as_bytes())
            .and_then(|_| txt.as_file().sync_all())
            .map_err(|e| e.to_string())?;
        txt.persist_noclobber(&txt_path)
            .map_err(|e| e.to_string())?;
        if let Err(e) = temporary.persist(path) {
            let _ = fs::remove_file(&txt_path);
            return Err(e.to_string());
        }
        Ok(())
    }
}

fn combo_style(ui: &mut egui::Ui) {
    ui.spacing_mut().button_padding.x = 10.0;
    let widgets = &mut ui.style_mut().visuals.widgets;
    widgets.inactive.bg_fill = Color32::WHITE;
    widgets.inactive.bg_stroke = egui::Stroke::new(1.0, Color32::from_rgb(85, 85, 85));
    widgets.inactive.corner_radius = egui::CornerRadius::same(6);
    widgets.hovered.bg_fill = Color32::WHITE;
    widgets.hovered.bg_stroke = egui::Stroke::new(1.0, Color32::from_rgb(85, 85, 85));
    widgets.hovered.corner_radius = egui::CornerRadius::same(6);
    widgets.active.bg_fill = Color32::WHITE;
    widgets.active.bg_stroke = egui::Stroke::new(1.0, Color32::from_rgb(85, 85, 85));
    widgets.active.corner_radius = egui::CornerRadius::same(6);
    widgets.noninteractive.bg_fill = Color32::from_rgb(238, 238, 238);
    widgets.noninteractive.bg_stroke = egui::Stroke::new(1.0, Color32::from_rgb(187, 187, 187));
    widgets.noninteractive.corner_radius = egui::CornerRadius::same(6);
}

fn text_edit_style(ui: &mut egui::Ui) {
    let style = ui.style_mut();
    style.visuals.text_edit_bg_color = Some(Color32::WHITE);
    style.visuals.widgets.inactive.bg_stroke =
        egui::Stroke::new(1.0, Color32::from_rgb(51, 51, 51));
    style.visuals.widgets.hovered.bg_stroke =
        egui::Stroke::new(1.0, Color32::from_rgb(51, 51, 51));
    style.visuals.widgets.active.bg_stroke =
        egui::Stroke::new(1.0, Color32::from_rgb(51, 51, 51));
    style.visuals.widgets.noninteractive.bg_fill = Color32::from_rgb(238, 238, 238);
    style.visuals.widgets.noninteractive.bg_stroke =
        egui::Stroke::new(1.0, Color32::from_rgb(51, 51, 51));
}

// Combo and text box text at 12 px, as in the original (the +1 global size made them wider than the original fields).
fn box_font_12(ui: &mut egui::Ui) {
    ui.style_mut().text_styles.insert(egui::TextStyle::Body, egui::FontId::proportional(12.0));
    ui.style_mut().text_styles.insert(egui::TextStyle::Button, egui::FontId::proportional(12.0));
}
fn checkbox_style(ui: &mut egui::Ui) {
    let widgets = &mut ui.style_mut().visuals.widgets;
    widgets.inactive.bg_fill = Color32::WHITE;
    widgets.inactive.bg_stroke = egui::Stroke::new(1.0, Color32::from_rgb(146, 146, 146));
    widgets.inactive.corner_radius = egui::CornerRadius::same(2);
    widgets.hovered.bg_fill = Color32::WHITE;
    widgets.hovered.bg_stroke = egui::Stroke::new(1.0, Color32::from_rgb(146, 146, 146));
    widgets.hovered.corner_radius = egui::CornerRadius::same(2);
    widgets.active.bg_fill = Color32::WHITE;
    widgets.active.bg_stroke = egui::Stroke::new(1.0, Color32::from_rgb(22, 143, 255));
    widgets.active.corner_radius = egui::CornerRadius::same(2);
    widgets.noninteractive.bg_fill = Color32::from_rgb(238, 238, 238);
    widgets.noninteractive.bg_stroke = egui::Stroke::new(1.0, Color32::from_rgb(197, 197, 197));
    widgets.noninteractive.corner_radius = egui::CornerRadius::same(2);
}

fn combo(ui: &mut egui::Ui, id: &str, idx: &mut usize, labels: &[&str]) -> bool {
    let mut changed = false;
    ui.scope(|ui| {
        combo_style(ui);
        egui::ComboBox::from_id_salt(id)
            .selected_text(labels[*idx])
            .width(178.)
            .height(25.)
            .truncate()
            .show_ui(ui, |ui| {
                for (i, label) in labels.iter().enumerate() {
                    changed |= ui.selectable_value(idx, i, *label).changed();
                }
            });
    });
    changed
}
fn icon_button(
    ui: &mut egui::Ui,
    icons: &[egui::TextureHandle],
    index: usize,
    label: &str,
) -> egui::Response {
    if let Some(icon) = icons.get(index) {
        let icon_size = if index == 7 { 22.0 } else { 24.0 };
        ui.scope(|ui| {
            let visuals = &mut ui.style_mut().visuals.widgets;
            visuals.inactive.bg_fill = Color32::TRANSPARENT;
            visuals.inactive.bg_stroke = egui::Stroke::NONE;
            visuals.hovered.bg_stroke = egui::Stroke::NONE;
            visuals.active.bg_stroke = egui::Stroke::NONE;
            visuals.hovered.bg_fill = Color32::from_rgb(221, 235, 247);
            visuals.active.bg_fill = Color32::from_rgb(191, 215, 234);
            visuals.inactive.corner_radius = egui::CornerRadius::same(2);
            visuals.hovered.corner_radius = egui::CornerRadius::same(2);
            visuals.active.corner_radius = egui::CornerRadius::same(2);
            ui.add_sized(
                [36.0, 32.0],
                egui::Button::image(
                    egui::Image::new(icon).fit_to_exact_size(egui::vec2(icon_size, icon_size)),
                ),
            )
            .on_hover_text(label)
        })
        .inner
    } else {
        ui.button(label)
    }
}

fn open_export_location(path: &Path) -> Result<(), String> {
    let directory = path.parent().ok_or("Đường dẫn xuất không hợp lệ")?;
    Command::new("explorer.exe")
        .arg(directory)
        .spawn()
        .map(|_| ())
        .map_err(|error| format!("Không thể mở thư mục kết quả: {error}"))
}

fn menu_button(ui: &mut egui::Ui, icon: Option<&egui::TextureHandle>, label: &str, shortcut: &str) -> egui::Response {
    let button = match icon {
        Some(icon) => egui::Button::image_and_text(
            egui::Image::new(icon).fit_to_exact_size(egui::vec2(16., 16.)),
            label,
        ),
        None => egui::Button::new(label),
    };
    ui.add(button.shortcut_text(shortcut))
}

fn info_button(ui: &mut egui::Ui, icons: &[egui::TextureHandle], url: &str, tip: &str) {
    if let Some(icon) = icons.get(9) {
        if ui
            .add_sized(
                // Original info button: 20x20 at x=401, 3px after the 178px control.
                [23.0, 20.0],
                egui::Button::image(egui::Image::new(icon).fit_to_exact_size(egui::vec2(16., 16.)))
                    .frame(false),
            )
            .on_hover_text(tip)
            .clicked()
        {
            ui.ctx().open_url(egui::OpenUrl::new_tab(url));
        }
    }
}
fn label_cell(ui: &mut egui::Ui, text: &str) {
    label_cell_h(ui, text, 27.0);
}
// Row height per original Auto row of the location grid (measured: pitch 30/28/26/28).
fn label_cell_h(ui: &mut egui::Ui, text: &str, height: f32) {
    // Label column: content starts at x=27, combo must start at x=220 (measured) => 193 wide.
    let (_, rect) = ui.allocate_space(egui::vec2(193.0, height));
    let mut child = ui.new_child(
        egui::UiBuilder::new()
            .max_rect(rect.translate(egui::vec2(5.0, 0.0)))
            .layout(egui::Layout::left_to_right(egui::Align::Center)),
    );
    child.add(egui::Label::new(text).truncate());
}
// Label that must show in full: 12 px, same as original (183.4 px fits the 188 px slot; 13 px does not).
fn label_cell_fit(ui: &mut egui::Ui, text: &str, height: f32) {
    let (_, rect) = ui.allocate_space(egui::vec2(193.0, height));
    let mut child = ui.new_child(
        egui::UiBuilder::new()
            .max_rect(rect.translate(egui::vec2(5.0, 0.0)))
            .layout(egui::Layout::left_to_right(egui::Align::Center)),
    );
    child.add(egui::Label::new(egui::RichText::new(text).size(12.0)));
}
fn table_cell(ui: &mut egui::Ui, rect: egui::Rect, text: impl Into<egui::WidgetText>) {
    let mut child = ui.new_child(
        egui::UiBuilder::new()
            .max_rect(rect.translate(egui::vec2(5.0, 0.0)))
            .layout(egui::Layout::left_to_right(egui::Align::Center)),
    );
    child.add(egui::Label::new(text).truncate());
}
// Header cell: 1px border on each column, like the original DataGridColumnHeader template.
fn header_cell(ui: &mut egui::Ui, rect: egui::Rect, text: &str) {
    table_cell(ui, rect, text);
    ui.painter().rect_stroke(
        rect,
        0,
        egui::Stroke::new(1.0, Color32::from_rgb(51, 51, 51)),
        egui::StrokeKind::Inside,
    );
}
fn group_box(ui: &mut egui::Ui, width: f32, title: &str, contents: impl FnOnce(&mut egui::Ui)) {
    group_box_h(ui, width, 0.0, title, contents);
}
// min_height = outer box height (0 = content height). Original: left-column "Tổng hợp" is a "*" row, so it fills the rest.
fn group_box_h(ui: &mut egui::Ui, width: f32, min_height: f32, title: &str, contents: impl FnOnce(&mut egui::Ui)) {
    // Frame stroke is painted by hand at the column width: egui's Frame stroke drew
    // about 16px wider than the frame rect, overlapping the right column.
    // Measured in original MainWindow: group content starts 27px below box top, ends 11px above box bottom.
    let frame = egui::Frame::new().inner_margin(egui::Margin {
        left: 11,
        right: 11,
        top: 27,
        bottom: 11,
    });
    let response = frame
        .show(ui, |ui| {
            ui.set_min_width((width - 22.0).max(0.0));
            ui.set_min_height((min_height - 38.0).max(0.0));
            contents(ui);
        })
        .response;
    let box_rect = egui::Rect::from_min_max(
        response.rect.min,
        egui::pos2(response.rect.min.x + width, response.rect.max.y),
    );
    ui.painter().rect_stroke(
        box_rect,
        0,
        egui::Stroke::new(1.0, Color32::from_rgb(203, 213, 225)),
        egui::StrokeKind::Inside,
    );
    let pos = response.rect.left_top() + egui::vec2(8.0, 0.0);
    let galley = ui.painter().layout_no_wrap(
        title.to_owned(),
        egui::FontId::proportional(13.0),
        Color32::from_gray(34),
    );
    let rect = egui::Rect::from_min_size(
        pos - egui::vec2(3.0, galley.size().y / 2.0),
        galley.size() + egui::vec2(6.0, 0.0),
    );
    ui.painter().rect_filled(rect, 0, Color32::WHITE);
    ui.painter().galley(
        rect.min + egui::vec2(3.0, 0.0),
        galley,
        Color32::from_gray(34),
    );
    // Measured gap between stacked boxes in original MainWindow: 5px (e.g. 280 -> 285, 484 -> 489).
    if title != "Tổng hợp các thông số" && title != "Kết quả tính toán" {
        ui.add_space(5.0);
    }
}
// Exact path data from MaterialDesignThemes.Wpf.PackIconDataFactory used by the archived WPF view.
fn wpf_icon(ctx: &egui::Context, name: &str, path: &str, color: &str) -> egui::TextureHandle {
    let svg = format!(
        "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"48\" height=\"48\" viewBox=\"0 0 24 24\"><path fill=\"{color}\" d=\"{path}\"/></svg>"
    );
    let tree = resvg::usvg::Tree::from_str(&svg, &resvg::usvg::Options::default())
        .expect("WPF icon geometry");
    let mut pixmap = resvg::tiny_skia::Pixmap::new(48, 48).expect("icon size");
    resvg::render(
        &tree,
        resvg::tiny_skia::Transform::identity(),
        &mut pixmap.as_mut(),
    );
    ctx.load_texture(
        name,
        egui::ColorImage::from_rgba_premultiplied([48, 48], pixmap.data()),
        egui::TextureOptions::LINEAR,
    )
}
fn original_bitmap(ctx: &egui::Context, name: &str, data: &[u8]) -> egui::TextureHandle {
    let image = image::load_from_memory(data)
        .expect("original EQL resource")
        .to_rgba8();
    ctx.load_texture(
        name,
        egui::ColorImage::from_rgba_unmultiplied(
            [image.width() as usize, image.height() as usize],
            image.as_raw(),
        ),
        egui::TextureOptions::LINEAR,
    )
}
impl eframe::App for App {
    fn ui(&mut self, ui: &mut egui::Ui, _: &mut eframe::Frame) {
        if self.icons.is_empty() {
            let ctx = ui.ctx();
            self.icons.push(wpf_icon(ctx,"new","M13,9V3.5L18.5,9M6,2C4.89,2 4,2.89 4,4V20A2,2 0 0,0 6,22H18A2,2 0 0,0 20,20V8L14,2H6Z","#388e3c"));
            self.icons.push(wpf_icon(ctx,"open","M19,20H4C2.89,20 2,19.1 2,18V6C2,4.89 2.89,4 4,4H10L12,6H19A2,2 0 0,1 21,8H21L4,8V18L6.14,10H23.21L20.93,18.5C20.7,19.37 19.92,20 19,20Z","#ff8c00"));
            self.icons.push(wpf_icon(ctx,"save","M15,9H5V5H15M12,19A3,3 0 0,1 9,16A3,3 0 0,1 12,13A3,3 0 0,1 15,16A3,3 0 0,1 12,19M17,3H5C3.89,3 3,3.9 3,5V19A2,2 0 0,0 5,21H19A2,2 0 0,0 21,19V7L17,3Z","#094bac"));
            self.icons.push(wpf_icon(
                ctx,
                "run",
                "M8,5.14V19.14L19,12.14L8,5.14Z",
                "#094bac",
            ));
            self.icons.push(wpf_icon(ctx,"excel","M14,2H6A2,2 0 0,0 4,4V20A2,2 0 0,0 6,22H18A2,2 0 0,0 20,20V8L14,2M15.8,20H14L12,16.6L10,20H8.2L11.1,15.5L8.2,11H10L12,14.4L14,11H15.8L12.9,15.5L15.8,20M13,9V3.5L18.5,9H13Z","#388e3c"));
            self.icons.push(wpf_icon(ctx,"copy","M19,21H8V7H19M19,5H8A2,2 0 0,0 6,7V21A2,2 0 0,0 8,23H19A2,2 0 0,0 21,21V7A2,2 0 0,0 19,5M16,1H4A2,2 0 0,0 2,3V17H4V3H16V1Z","#388e3c"));
            self.icons.push(original_bitmap(
                ctx,
                "logo",
                include_bytes!(
                    "../../Resources/HA_EQL/Assets/embedded/assets/logo/icon_eql_2026.ico"
                ),
            ));
            self.icons.push(original_bitmap(
                ctx,
                "etabs",
                include_bytes!(
                    "../../Resources/HA_EQL/Assets/embedded/assets/images/button/load_etabs_sap.png"
                ),
            ));
            self.icons.push(wpf_icon(ctx,"mdb","M12,3C7.58,3 4,4.79 4,7C4,9.21 7.58,11 12,11C16.42,11 20,9.21 20,7C20,4.79 16.42,3 12,3M4,9V12C4,14.21 7.58,16 12,16C16.42,16 20,14.21 20,12V9C20,11.21 16.42,13 12,13C7.58,13 4,11.21 4,9M4,14V17C4,19.21 7.58,21 12,21C16.42,21 20,19.21 20,17V14C20,16.21 16.42,18 12,18C7.58,18 4,16.21 4,14Z","#388e3c"));
            self.icons.push(original_bitmap(
                ctx,
                "info",
                include_bytes!(
                    "../../Resources/HA_EQL/Assets/embedded/assets/images/button/info-32.png"
                ),
            ));
            // Menu-only icon: original MenuItem Kind ContentSaveAdd, path data read from MaterialDesignThemes.Wpf.dll.
            self.icons.push(wpf_icon(ctx,"save_as","M17 3H5C3.89 3 3 3.9 3 5V19C3 20.11 3.9 21 5 21H12.81C12.45 20.38 12.2 19.7 12.08 19L12 19C10.34 19 9 17.66 9 16S10.34 13 12 13C12.68 13 13.34 13.23 13.87 13.65C15 12.59 16.46 12 18 12C19.05 12 20.09 12.28 21 12.81V7L17 3M15 9H5V5H15V9M17 14V17H14V19H17V22H19V19H22V17H19V14H17Z","#094bac"));
        }
        egui::Panel::top("top").show(ui, |ui| {
            egui::Frame::new()
                .fill(Color32::from_rgb(56, 142, 60))
                .inner_margin(egui::Margin::symmetric(0, 0))
                .show(ui, |ui| {
                    ui.set_min_height(26.0);
                    ui.set_min_width(ui.available_width());
                    ui.horizontal(|ui| {
                        ui.spacing_mut().item_spacing.x = 0.0;
                        ui.add_space(6.0);
                        if let Some(logo) = self.icons.get(6) {
                            ui.add(egui::Image::new(logo).fit_to_exact_size(egui::vec2(18., 18.)));
                        }
                        ui.add_space(6.0);
                        let title = self
                            .path
                            .as_ref()
                            .and_then(|p| p.file_name())
                            .map(|n| n.to_string_lossy().into_owned())
                            .unwrap_or_else(|| "Unsaved File".into());
                        // add_sized centers the label; allocate a left-aligned slot instead, as in the original title bar.
                        let title_width = (ui.available_width() - 56.0).max(0.0);
                        let response = ui
                            .allocate_ui_with_layout(
                                egui::vec2(title_width, 26.0),
                                egui::Layout::left_to_right(egui::Align::Center),
                                |ui| {
                                    ui.add(
                                        egui::Label::new(
                                            egui::RichText::new(format!("HA EQL - File := [{title}]"))
                                                .color(Color32::WHITE),
                                        )
                                        .truncate()
                                        .sense(egui::Sense::click_and_drag()),
                                    )
                                },
                            )
                            .inner;
                        if response.is_pointer_button_down_on()
                            && ui.input(|i| i.pointer.primary_pressed())
                        {
                            ui.ctx().send_viewport_cmd(egui::ViewportCommand::StartDrag);
                        }
                        ui.with_layout(egui::Layout::right_to_left(egui::Align::Center), |ui| {
                            ui.spacing_mut().item_spacing.x = 0.0;
                            if ui
                                .add_sized(
                                    [28.0, 30.0],
                                    egui::Button::new(
                                        egui::RichText::new("✕")
                                            .color(Color32::WHITE)
                                            .font(egui::FontId::new(
                                                14.0,
                                                egui::FontFamily::Name("Segoe UI Symbol".into()),
                                            )),
                                    )
                                    .frame(false),
                                )
                                .clicked()
                            {
                                ui.ctx().send_viewport_cmd(egui::ViewportCommand::Close);
                            }
                            if ui
                                .add_sized(
                                    [28.0, 30.0],
                                    egui::Button::new(
                                        egui::RichText::new("—")
                                            .color(Color32::WHITE)
                                            .font(egui::FontId::new(
                                                14.0,
                                                egui::FontFamily::Name("Segoe UI Symbol".into()),
                                            )),
                                    )
                                    .frame(false),
                                )
                                .clicked()
                            {
                                ui.ctx()
                                    .send_viewport_cmd(egui::ViewportCommand::Minimized(true));
                            }
                        });
                    });
                });
            let menu_response = egui::Frame::new()
                .fill(Color32::from_rgb(250, 250, 250))
                .inner_margin(egui::Margin::symmetric(4, 0))
                .show(ui, |ui| {
                    ui.set_min_height(30.0);
                    egui::MenuBar::new().ui(ui, |ui| {
                    ui.menu_button("File", |ui| {
                    if menu_button(ui, self.icons.first(), "New", "Ctrl+N").clicked() {
                        *self = Self::default();
                        self.notify(format!("Đã tạo mới\n{}", dotnet_now()), ToastKind::Success);
                        ui.close();
                    }
                    if menu_button(ui, self.icons.get(1), "Open", "Ctrl+O").clicked() {
                        if let Some(p) = rfd::FileDialog::new()
                            .add_filter("EQL 2026", &["eql26"])
                            .pick_file()
                        {
                            if let Err(e) = self.load(p) {
                                self.notify(format!("Lỗi mở file\n{e}"), ToastKind::Error);
                            }
                        }
                        ui.close();
                    }
                    ui.separator();
                    if menu_button(ui, self.icons.get(2), "Save", "Ctrl+S").clicked() {
                        let path = self.path.clone().or_else(|| {
                            rfd::FileDialog::new()
                                .add_filter("EQL 2026", &["eql26"])
                                .set_file_name("Untitled.eql26")
                                .save_file()
                        });
                        if let Some(path) = path {
                            match self.save(path) {
                                Ok(()) => self.notify(format!("Đã lưu\n{}", dotnet_now()), ToastKind::Success),
                                Err(e) => self.notify(e, ToastKind::Error),
                            }
                        }
                        ui.close();
                    }
                    if menu_button(ui, self.icons.get(10), "Save As", "Ctrl+Shift+S").clicked() {
                        if let Some(path) = rfd::FileDialog::new()
                            .add_filter("EQL 2026", &["eql26"])
                            .set_file_name("Untitled.eql26")
                            .save_file()
                        {
                            match self.save(path) {
                                Ok(()) => self.notify(format!("Đã lưu\n{}", dotnet_now()), ToastKind::Success),
                                Err(e) => self.notify(e, ToastKind::Error),
                            }
                        }
                        ui.close();
                    }
                    ui.separator();
                    if ui.add(egui::Button::new("Exit").shortcut_text("Alt+F4")).clicked() {
                        ui.ctx().send_viewport_cmd(egui::ViewportCommand::Close);
                    }
                });
                    ui.menu_button("Trợ giúp", |ui| {
                    if ui.button("Hướng dẫn sử dụng").clicked() {
                        let guide = std::env::current_exe().ok().and_then(|p| {
                            p.parent().map(|p| {
                                p.join("Assets/original/data/docs/EQL- Huong dan su dung.pdf")
                            })
                        });
                        match guide {
                            Some(path) if path.is_file() => {
                                if let Err(e) =
                                    std::process::Command::new("explorer.exe").arg(path).spawn()
                                {
                                    self.status = format!("Không thể mở hướng dẫn sử dụng: {e}");
                                }
                            }
                            _ => self.status = "Không tìm thấy tài liệu hướng dẫn sử dụng.".into(),
                        }
                        ui.close();
                    }
                    if ui.button("Giới thiệu").clicked() {
                        rfd::MessageDialog::new()
                            .set_title("Giới thiệu")
                            .set_description("HA EQL\n\nCông cụ tính toán phổ phản ứng công trình.")
                            .show();
                        ui.close();
                    }
                    });
                })
                .response
            })
            .response;
            ui.painter().line_segment(
                [menu_response.rect.left_bottom(), menu_response.rect.right_bottom()],
                egui::Stroke::new(1.0, Color32::from_rgb(215, 221, 229)),
            );
            let toolbar_response = egui::Frame::new()
                .fill(Color32::from_rgb(238, 244, 251))
                .show(ui, |ui| {
                    ui.set_min_height(35.0);
                    ui.set_min_width(ui.available_width());
                    ui.add_space(1.0);
                    ui.horizontal(|ui| {
                        ui.spacing_mut().item_spacing.x = 0.0;
                        ui.add_space(10.0);
                        if icon_button(ui, &self.icons, 0, "New").clicked() {
                            *self = Self::default();
                        }
                        if icon_button(ui, &self.icons, 1, "Open").clicked() {
                            if let Some(p) = rfd::FileDialog::new()
                                .add_filter("EQL 2026", &["eql26"])
                                .pick_file()
                            {
                                if let Err(e) = self.load(p) {
                                    self.notify(format!("Lỗi mở file\n{e}"), ToastKind::Error);
                                }
                            }
                        }
                        if icon_button(ui, &self.icons, 2, "Save").clicked() {
                            let path = self.path.clone().or_else(|| {
                                rfd::FileDialog::new()
                                    .add_filter("EQL 2026", &["eql26"])
                                    .set_file_name("Untitled.eql26")
                                    .save_file()
                            });
                            if let Some(path) = path {
                                match self.save(path) {
                                    Ok(()) => self.notify(format!("Đã lưu\n{}", dotnet_now()), ToastKind::Success),
                                    Err(e) => self.notify(e, ToastKind::Error),
                                }
                            }
                        }
                        ui.add_space(4.0);
                        ui.separator();
                        ui.add_space(4.0);
                        if icon_button(ui, &self.icons, 3, "Run").clicked() {
                            // Spectrum method (GIA_TRI_PHO) needs no structural model; archive RunCalculation_Click does not check it.
                            if self.method != 0 && self.model.is_none() {
                                self.notify("Vui lòng đọc dữ liệu từ ETABS hoặc MDB", ToastKind::Error);
                            } else if Self::kw_below_half(&self.kw) {
                                self.kw_confirm = true;
                            } else {
                                self.run_calculation();
                            }
                        }
                        if icon_button(ui, &self.icons, 4, "Xuất thuyết minh").clicked() {
                            if let Some(path) = rfd::FileDialog::new()
                                .add_filter("Excel", &["xlsx"])
                                .set_file_name("10 04 Dong Dat.xlsx")
                                .save_file()
                            {
                                match self.export_spectrum(&path) {
                                    Ok(()) => match open_export_location(&path) {
                                        Ok(()) => self.notify(format!("Xuất dữ liệu thành công\n{}", dotnet_now()), ToastKind::Success),
                                        Err(_) => self.notify(format!("Có lỗi trong quá trình xuất\n{}", dotnet_now()), ToastKind::Error),
                                    },
                                    Err(e) => self.notify(e, ToastKind::Error),
                                }
                            }
                        }
                        if icon_button(ui, &self.icons, 5, "Copy số liệu").clicked() {
                            if self.results.len() >= 41 {
                                ui.ctx().copy_text(
                                    self.results
                                        .iter()
                                        .take(41)
                                        .map(|(t, v)| format!("{t:.4}\t{}", spectrum_display(*v)))
                                        .collect::<Vec<_>>()
                                        .join("\n"),
                                );
                                self.notify(format!("Copy xong\n{}", dotnet_now()), ToastKind::Success);
                            } else {
                                self.notify("Chưa có kết quả tính toán để copy. Vui lòng tính toán trước.", ToastKind::Error);
                            }
                        }
                    })
                    .response;
                })
                .response;
            ui.painter().line_segment(
                [toolbar_response.rect.left_bottom(), toolbar_response.rect.right_bottom()],
                egui::Stroke::new(1.0, Color32::from_rgb(215, 225, 236)),
            );
        });
        egui::CentralPanel::default()
            .frame(
                egui::Frame::central_panel(&ui.style()).inner_margin(egui::Margin {
                    left: 15,
                    right: 15,
                    top: 15,
                    bottom: 15,
                }),
            )
            .show(ui, |ui| {
            let content_width = ui.available_width();
            let content_height = ui.available_height();
            let left_width = content_width - 380.0;
            let right_width = 370.0;
            let origin = ui.cursor().min;
            ui.allocate_space(egui::vec2(content_width, content_height));
            let mut left = ui.new_child(
                egui::UiBuilder::new()
                    .max_rect(egui::Rect::from_min_size(origin, egui::vec2(left_width, content_height)))
                    .layout(egui::Layout::top_down_justified(egui::Align::LEFT)),
            );
            {
                group_box(&mut left, left_width, "Địa điểm xây dựng công trình", |ui| {
                    ui.spacing_mut().item_spacing.y = 0.0;
                    egui::Grid::new("location")
                        .num_columns(3)
                        .spacing([0., 0.])
                        .show(ui, |ui| {
                            label_cell_h(ui, "Tỉnh, thành phố", 30.0);
                            let title = self
                                .provinces
                                .iter()
                                .find(|p| p.id == self.province)
                                .map(|p| p.name.as_str())
                                .unwrap_or("Chọn tỉnh");
                            ui.scope(|ui| {
                                combo_style(ui);
                                egui::ComboBox::from_id_salt("province")
                                    .selected_text(title)
                                    .width(178.)
                                    .height(25.)
                                    .show_ui(ui, |ui| {
                                    for p in &self.provinces {
                                        if ui
                                            .selectable_value(&mut self.province, p.id, &p.name)
                                            .changed()
                                        {
                                            self.district = self
                                                .districts
                                                .iter()
                                                .find(|d| d.province == p.id)
                                                .map(|d| d.id)
                                                .unwrap_or(0);
                                            self.results.clear();
                                        }
                                    }
                                    });
                            });
                            ui.label(""); ui.end_row();
                            label_cell_h(ui, "Quận, Huyện", 28.0);
                            let title = self
                                .districts
                                .iter()
                                .find(|d| d.id == self.district)
                                .map(|d| d.name.as_str())
                                .unwrap_or("Chọn huyện");
                            ui.scope(|ui| {
                                combo_style(ui);
                                egui::ComboBox::from_id_salt("district")
                                    .selected_text(title)
                                    .width(178.)
                                    .height(25.)
                                    .show_ui(ui, |ui| {
                                    for d in self
                                        .districts
                                        .iter()
                                        .filter(|d| d.province == self.province)
                                    {
                                        if ui
                                            .selectable_value(&mut self.district, d.id, &d.name)
                                            .changed()
                                        {
                                            self.results.clear();
                                        }
                                    }
                                    });
                            });
                            ui.label(""); ui.end_row();
                            label_cell_h(ui, "Loại phổ áp dụng", 26.0);
                            let mut spectrum = self.provinces
                                    .iter()
                                    .find(|p| p.id == self.province)
                                    .map(|p| p.spectrum.to_string())
                                    .unwrap_or_default();
                            ui.scope(|ui| {
                                text_edit_style(ui);
                                ui.add_enabled_ui(false, |ui| {
                                    ui.add_sized([178.0, 24.0], egui::TextEdit::singleline(&mut spectrum));
                                });
                            });
                            info_button(ui,&self.icons,"https://www.ketcausoft.com/huong-dan/posts/danh-sach-tinh-thanh-moi","Danh sách tỉnh, thành phố");
                            ui.end_row();
                            label_cell_h(ui, "Loại nền đất", 28.0);
                            if combo(ui, "soil", &mut self.soil, &SOILS) {
                                self.results.clear();
                            }
                            info_button(ui,&self.icons,"https://ketcausoft.com/huong-dan/posts/loai-nen-dat-trong-thiet-ke-khang-chan?soft=3","Loại nền đất");
                            ui.end_row();
                            label_cell_h(ui, "Gia tốc nền", 25.0);
                            if ui
                                .link(
                                    self.acceleration_g
                                        .map(|x| format!("{x:.4} g"))
                                        .unwrap_or_else(|| "Theo địa danh".into()),
                                )
                                .clicked()
                            {
                                self.acceleration_custom = self.acceleration_g.is_some();
                                self.acceleration_real = false;
                                self.acceleration_input =
                                    self.acceleration_g.unwrap_or(0.1).to_string();
                                self.acceleration_dialog = true;
                            }
                            info_button(ui,&self.icons,"https://ketcausoft.com/huong-dan/posts/gia-tri-gia-toc-tuy-chinh?soft=3","Giá trị gia tốc tùy chỉnh");
                            ui.end_row();
                        });
                });
                group_box(&mut left, left_width, "Đặc điểm công trình", |ui| {
                    ui.spacing_mut().item_spacing.y = 0.0;
                    ui.spacing_mut().icon_width = 14.0;
                    ui.spacing_mut().icon_spacing = 5.0;
                    egui::Grid::new("building")
                        .num_columns(3)
                        .spacing([0., 0.])
                        .show(ui, |ui| {
                            // Measured original Đặc điểm grid: combo tops 314/344/374/404, pitch 30 (not 27).
                            label_cell_h(ui, "Cấp hậu quả công trình", 30.0);
                            ui.allocate_ui_with_layout(egui::vec2(189.,30.),egui::Layout::left_to_right(egui::Align::Center),|ui| {
                                // Measured original: cboGamma 220 w86.5, txt_gamma 311.5 w86.5 (gap 5).
                                ui.spacing_mut().item_spacing.x = 5.0;
                                ui.scope(|ui| {
                                    combo_style(ui);
                                    box_font_12(ui);
                                    egui::ComboBox::from_id_salt("consequence").selected_text(CONSEQUENCES[self.consequence]).width(86.5).height(25.).show_ui(ui,|ui|{for (i,label) in CONSEQUENCES.iter().enumerate(){if ui.selectable_value(&mut self.consequence,i,*label).changed(){self.results.clear();}}});
                                });
                                let mut factor = [0.8, 1.0, 1.2, 1.4][self.consequence].to_string();
                                ui.scope(|ui| {
                                    text_edit_style(ui);
                                    box_font_12(ui);
                                    ui.add_enabled_ui(false, |ui| {
                                        ui.add_sized([86.5, 27.0], egui::TextEdit::singleline(&mut factor));
                                    });
                                });
                            });
                            info_button(ui,&self.icons,"https://www.ketcausoft.com/huong-dan/posts/cap-hau-qua-cong-trinh-xay-dung","Cấp hậu quả công trình xây dựng");
                            ui.end_row();
                            label_cell_h(ui, "Cấp dẻo công trình", 30.0);
                            if ui.scope(|ui| { box_font_12(ui); combo(ui, "ductility", &mut self.ductility, &DUCTILITIES) }).inner {
                                self.results.clear();
                            }
                            ui.label("");
                            ui.end_row();
                            label_cell_h(ui, "Đặc điểm hệ kết cấu", 30.0);
                            ui.allocate_ui_with_layout(egui::vec2(189.,30.),egui::Layout::left_to_right(egui::Align::Center),|ui| {
                                ui.add_enabled_ui(self.ductility > 0, |ui| {
                                    if ui.scope(|ui| { box_font_12(ui); combo(ui, "structural", &mut self.structural, &STRUCTURES) }).inner {self.results.clear();}
                                });
                            });
                            ui.label("");
                            ui.end_row();
                            label_cell_fit(ui, "Hệ số phản ánh dạng phá hoại, kw", 30.0);
                            let kw_changed = ui
                                .scope(|ui| {
                                    text_edit_style(ui);
                                    box_font_12(ui);
                                    ui.add_enabled_ui(self.ductility > 0, |ui| {
                                        ui.add_sized([178.0, 24.0], egui::TextEdit::singleline(&mut self.kw))
                                    })
                                })
                                .inner
                                .inner
                                .changed();
                            if kw_changed {
                                self.results.clear();
                            }
                            ui.label("");
                            ui.end_row();
                        });
                    let elevation_changed = ui
                        .scope(|ui| {
                            checkbox_style(ui);
                            // Measured original: checkboxes at y=436 and 457 (pitch 21), x=32, left-aligned.
                            ui.add_space(4.0);
                            ui.add_enabled_ui(self.ductility > 0, |ui| {
                                ui.allocate_ui_with_layout(
                                    egui::vec2(ui.available_width(), 21.0),
                                    egui::Layout::left_to_right(egui::Align::Min),
                                    |ui| {
                                        ui.add(egui::Checkbox::new(
                                            &mut self.regular_elevation,
                                            "Công trình đều đặn theo mặt đứng",
                                        ))
                                    },
                                )
                                .inner
                            })
                        })
                        .inner
                        .inner
                        .changed();
                    if elevation_changed {
                        self.results.clear();
                    }
                    let plan_changed = ui
                        .scope(|ui| {
                            checkbox_style(ui);
                            ui.add_enabled_ui(self.ductility > 0, |ui| {
                                ui.allocate_ui_with_layout(
                                    egui::vec2(ui.available_width(), 21.0),
                                    egui::Layout::left_to_right(egui::Align::Min),
                                    |ui| {
                                        ui.add(egui::Checkbox::new(
                                            &mut self.regular_plan,
                                            "Công trình đều đặn theo mặt bằng",
                                        ))
                                    },
                                )
                                .inner
                            })
                        })
                        .inner
                        .inner
                        .changed();
                    if plan_changed {
                        self.results.clear();
                    }
                });
                let summary_height = left.available_height();
                group_box_h(&mut left, left_width, summary_height, "Tổng hợp các thông số", |ui| {
                    ui.spacing_mut().item_spacing.y = 0.0;
                    // Cells are placed by exact width; item_spacing.x would add 16px per row.
                    ui.spacing_mut().item_spacing.x = 0.0;
                    if let Ok((ag, g, s, tb, tc, td, q)) = self.parameters() {
                        let rows = [
                            ("Gia tốc nền quy đổi", ag / 9.81, "g"),
                            ("Gia tốc nền", ag, "m/s²"),
                            ("Hệ số tầm quan trọng", g, "-"),
                            ("Gia tốc nền thiết kế", ag * g, "m/s²"),
                            ("Thông số xác định phổ, S", s, "-"),
                            ("Thông số xác định phổ, TB", tb, "s"),
                            ("Thông số xác định phổ, TC", tc, "s"),
                            ("Thông số xác định phổ, TD", td, "s"),
                            ("Hệ số ứng xử, q", q, "-"),
                        ];
                        // Original DataGrid sits at x=32 (5px right of the group content edge) and is 391 wide.
                        egui::Frame::new()
                            .inner_margin(egui::Margin { left: 5, right: 0, top: 0, bottom: 0 })
                            .show(ui, |ui| {
                        // Measured original DataGrid width 391 (fixed, not available width: the table overflowed the box by 18px).
                        let width: f32 = 391.0;
                        let column = width - 200.0;
                        let value_width: f32 = 120.0;
                        let unit_width: f32 = 80.0;
                        // Original DataGrid: BorderThickness 0; each header cell has its own 1px border (kcs_datagridstyle.xaml).
                        egui::Frame::new()
                            .fill(Color32::from_rgb(235, 236, 240))
                            .show(ui, |ui| {
                            ui.set_min_width(width);
                            ui.horizontal(|ui| {
                                let (_, rect) = ui.allocate_space(egui::vec2(column, 30.0));
                                header_cell(ui, rect, "Thông số");
                                let (_, rect) = ui.allocate_space(egui::vec2(value_width, 30.0));
                                header_cell(ui, rect, "Giá trị");
                                let (_, rect) = ui.allocate_space(egui::vec2(unit_width, 30.0));
                                header_cell(ui, rect, "Đơn vị");
                            });
                        });
                        // Original DataGridRow: Height 30, Margin 0,2 => pitch 32.
                        for (name, value, unit) in rows {
                            ui.add_space(2.0);
                            egui::Frame::new().fill(Color32::from_rgb(200, 230, 200)).corner_radius(5).show(ui, |ui| {
                                ui.set_min_width(width);
                                ui.horizontal(|ui| {
                                    let (_, rect) = ui.allocate_space(egui::vec2(column, 30.0));
                                    table_cell(ui, rect, name);
                                    let text = format!("{value:.4}").trim_end_matches('0').trim_end_matches('.').to_owned();
                                    let (_, rect) = ui.allocate_space(egui::vec2(value_width, 30.0));
                                    table_cell(ui, rect, text);
                                    let (_, rect) = ui.allocate_space(egui::vec2(unit_width, 30.0));
                                    table_cell(ui, rect, unit);
                                });
                            });
                        }
                            });
                    }
                });
            }
            let mut right = ui.new_child(
                egui::UiBuilder::new()
                    .max_rect(egui::Rect::from_min_size(
                        origin + egui::vec2(left_width + 10.0, 0.0),
                        egui::vec2(right_width, content_height),
                    ))
                    .layout(egui::Layout::top_down_justified(egui::Align::LEFT)),
            );
            {
                group_box(&mut right, right_width, "Phương pháp tính toán", |ui| {
                    ui.spacing_mut().item_spacing.y = 0.0;
                    ui.spacing_mut().icon_width = 16.0;
                    ui.spacing_mut().icon_spacing = 5.0;
                    // Methods 2 and 3 (static force, modal analysis) dropped by user choice; they need the ETABS import.
                    ui.horizontal(|ui| {
                        ui.set_min_height(30.0);
                        if ui.radio_value(&mut self.method, 0, "Tính giá trị phổ phản ứng").changed() {
                            self.results.clear();
                        }
                    });
                });
                group_box(&mut right, right_width, "Kết quả tính toán", |ui| {
                    ui.spacing_mut().item_spacing.y = 0.0;
                    let available_height = ui.available_height();
                    ui.set_min_height(available_height);
                    if self.method == 0 { egui::ScrollArea::vertical()
                        .max_height(available_height.max(0.0))
                        .show(ui, |ui| {
                            let col = (ui.available_width() - 12.0).max(120.0) / 2.0;
                            let header_response = egui::Frame::new()
                                .fill(Color32::from_rgb(235, 236, 240))
                                .show(ui, |ui| {
                                    ui.horizontal(|ui| {
                                        let (_, rect) = ui.allocate_space(egui::vec2(col, 30.0));
                                        table_cell(ui, rect, "Chu kỳ (s)");
                                        let (_, rect) = ui.allocate_space(egui::vec2(col, 30.0));
                                        table_cell(ui, rect, "Sd (m/s2)");
                                    });
                                })
                                .response;
                            let header_stroke = egui::Stroke::new(1.0, Color32::from_gray(33));
                            ui.painter().line_segment(
                                [header_response.rect.left_bottom(), header_response.rect.right_bottom()],
                                header_stroke,
                            );
                            ui.painter().line_segment(
                                [
                                    egui::pos2(header_response.rect.left() + col, header_response.rect.top()),
                                    egui::pos2(header_response.rect.left() + col, header_response.rect.bottom()),
                                ],
                                header_stroke,
                            );
                            for (t, v) in &self.results {
                                ui.add_space(2.0);
                                egui::Frame::new().fill(Color32::from_rgb(200, 230, 200))
                                    .corner_radius(5).show(ui, |ui| {
                                        ui.horizontal(|ui| {
                                            let (_, rect) = ui.allocate_space(egui::vec2(col, 28.0));
                                            table_cell(ui, rect, format!("{t:.1}"));
                                            let (_, rect) = ui.allocate_space(egui::vec2(col, 28.0));
                                            ui.put(
                                                rect.translate(egui::vec2(8.0, 0.0)),
                                                egui::Label::new(spectrum_display(*v))
                                                    .halign(egui::Align::Center),
                                            );
                                        });
                                    });
                                ui.add_space(2.0);
                            }
                        }); } else {
                        let width = ui.available_width();
                        let fixed = 70.0 + 60.0 + 100.0 + 100.0;
                        let columns = [
                            (width - fixed).max(0.0),
                            70.0,
                            60.0,
                            100.0,
                            100.0,
                        ];
                        let header_response = egui::Frame::new()
                            .fill(Color32::from_rgb(235, 236, 240))
                            .show(ui, |ui| {
                                ui.horizontal(|ui| {
                                    for (name, column) in [
                                        "Tầng", "Phương", "Mode", "Khối lượng", "Lực tầng",
                                    ]
                                    .into_iter()
                                    .zip(columns)
                                    {
                                        let (_, rect) = ui.allocate_space(egui::vec2(column, 30.0));
                                        table_cell(ui, rect, name);
                                    }
                                });
                            })
                            .response;
                        let header_stroke = egui::Stroke::new(1.0, Color32::from_gray(33));
                        ui.painter().line_segment(
                            [header_response.rect.left_bottom(), header_response.rect.right_bottom()],
                            header_stroke,
                        );
                        let mut offset = header_response.rect.left();
                        for column in columns.iter().take(columns.len() - 1) {
                            offset += *column;
                            ui.painter().line_segment(
                                [
                                    egui::pos2(offset, header_response.rect.top()),
                                    egui::pos2(offset, header_response.rect.bottom()),
                                ],
                                header_stroke,
                            );
                        }
                    }
                });
            }
        });
        if self.status != self.toast_seen {
            self.toast_seen.clone_from(&self.status);
            self.toast_started = Some(Instant::now());
        }
        let toast_active = self
            .toast_started
            .map(|started| started.elapsed() < Duration::from_secs(3))
            .unwrap_or(false);
        let (toast_fill, toast_glyph) = match self.toast_kind {
            ToastKind::Success => (Color32::from_rgb(40, 167, 69), "✓"),
            ToastKind::Error => (Color32::from_rgb(220, 53, 69), "✕"),
            ToastKind::Warning => (Color32::from_rgb(255, 193, 7), "!"),
        };
        if toast_active && !self.status.is_empty() {
            ui.ctx().request_repaint_after(Duration::from_millis(100));
            egui::Area::new(egui::Id::new("toast_stack"))
                .order(egui::Order::Foreground)
                .anchor(egui::Align2::RIGHT_TOP, egui::vec2(-5.0, 37.0))
                .show(ui.ctx(), |ui| {
                    egui::Frame::new()
                        .fill(toast_fill)
                        .corner_radius(5)
                        .inner_margin(egui::Margin {
                            left: 8,
                            right: 8,
                            top: 5,
                            bottom: 5,
                        })
                        .show(ui, |ui| {
                            ui.set_min_width(200.0);
                            ui.set_min_height(48.0);
                            ui.horizontal(|ui| {
                                ui.label(egui::RichText::new(toast_glyph).strong().size(16.0).color(Color32::WHITE));
                                ui.add_space(10.0);
                                ui.add_sized(
                                    [150.0, 38.0],
                                    egui::Label::new(egui::RichText::new(&self.status)
                                        .size(12.0)
                                        .color(Color32::WHITE))
                                        .wrap(),
                                );
                            });
                        });
                });
        }
        if self.kw_confirm {
            egui::Window::new("EQL 2026")
                .title_bar(false)
                .collapsible(false)
                .resizable(false)
                .default_width(400.0)
                .anchor(egui::Align2::CENTER_CENTER, egui::Vec2::ZERO)
                .show(ui.ctx(), |ui| {
                    ui.set_min_width(384.0);
                    ui.label("Giá trị Kw đang nhập bé hơn 0.5, bạn có muốn tiếp tục ?");
                    ui.horizontal(|ui| {
                        if ui.button("Có").clicked() {
                            self.kw_confirm = false;
                            self.run_calculation();
                        }
                        if ui.button("Không").clicked() {
                            self.kw_confirm = false;
                            self.notify("Kiểm tra lại giá trị Kw", ToastKind::Error);
                        }
                    });
                });
        }
        if self.acceleration_dialog {
            egui::Window::new("Tùy chọn gia tốc nền tham chiếu")
                .title_bar(false)
                .collapsible(false)
                .resizable(false)
                // Measured original vSet_Agr: 400x304 window.
                .fixed_size([400.0, 304.0])
                .anchor(egui::Align2::CENTER_CENTER, egui::Vec2::ZERO)
                .show(ui.ctx(), |ui| {
                    egui::Frame::new()
                        .fill(Color32::from_rgb(56, 142, 60))
                        .inner_margin(egui::Margin::symmetric(8, 0))
                        .show(ui, |ui| {
                            ui.set_min_width(384.0);
                            // Original title row: Height=26, StackPanel VerticalAlignment=Center.
                            ui.allocate_ui_with_layout(
                                egui::vec2(384.0, 26.0),
                                egui::Layout::left_to_right(egui::Align::Center),
                                |ui| {
                                ui.label(
                                    egui::RichText::new("Tùy chọn gia tốc nền tham chiếu")
                                        .color(Color32::WHITE)
                                        .size(13.0),
                                );
                                ui.with_layout(
                                    egui::Layout::right_to_left(egui::Align::Center),
                                    |ui| {
                                        if ui
                                            .add(
                                                egui::Button::new(
                                                    egui::RichText::new("✕").color(Color32::WHITE),
                                                )
                                                .frame(false),
                                            )
                                            .clicked()
                                        {
                                            self.acceleration_dialog = false;
                                        }
                                    },
                                );
                                },
                            );
                        });
                    // Measured: radios at y=45 and y=73 (pitch 28), group box at y=99, height 109.
                    ui.add_space(13.0);
                    ui.radio_value(
                        &mut self.acceleration_custom,
                        false,
                        "Mặc định theo địa danh hành chính",
                    );
                    ui.add_space(12.0);
                    ui.radio_value(&mut self.acceleration_custom, true, "Giá trị tuỳ chỉnh");
                    ui.add_space(10.0);
                    group_box_h(ui, 368.0, 109.0, "Giá trị tuỳ chỉnh", |ui| {
                        ui.spacing_mut().item_spacing.y = 5.0;
                        ui.add_enabled_ui(self.acceleration_custom, |ui| {
                            ui.radio_value(&mut self.acceleration_real, true, "Giá trị thực");
                            ui.radio_value(
                                &mut self.acceleration_real,
                                false,
                                "Giá trị quy đổi (đã chia cho g)",
                            );
                            ui.horizontal(|ui| {
                                // Measured: label x=32 (w 32), textbox x=69, 100x24.
                                ui.add_sized([37.0, 24.0], egui::Label::new("Giá trị"));
                                ui.add_sized(
                                    [100.0, 24.0],
                                    egui::TextEdit::singleline(&mut self.acceleration_input),
                                );
                            });
                        });
                    });
                    // Measured: buttons at y=240 (72x36 at x=131, 60x36 at x=209, 6px gap).
                    ui.add_space(32.0);
                    ui.horizontal(|ui| {
                        ui.spacing_mut().item_spacing.x = 6.0;
                        ui.add_space(125.0);
                        if ui
                            .add_sized(
                                [72.0, 36.0],
                                egui::Button::new(
                                    egui::RichText::new("Hoàn thành").color(Color32::WHITE),
                                )
                                .fill(Color32::from_rgb(22, 119, 242)),
                            )
                            .clicked()
                        {
                            if !self.acceleration_custom {
                                self.acceleration_g = None;
                                self.acceleration_dialog = false;
                                self.results.clear();
                            } else if let Ok(value) = self.acceleration_input.parse::<f64>() {
                                if value.is_finite() && value >= 0. {
                                    self.acceleration_g = Some(if self.acceleration_real {
                                        value / 9.81
                                    } else {
                                        value
                                    });
                                    self.acceleration_dialog = false;
                                    self.results.clear();
                                } else {
                                    self.notify("Gia tốc không hợp lệ", ToastKind::Warning);
                                }
                            } else {
                                self.notify("Gia tốc không hợp lệ", ToastKind::Warning);
                            }
                        }
                        if ui
                            .add_sized(
                                [60.0, 36.0],
                                egui::Button::new(
                                    egui::RichText::new("Hủy bỏ").color(Color32::WHITE),
                                )
                                .fill(Color32::from_rgb(237, 28, 36)),
                            )
                            .clicked()
                        {
                            self.acceleration_dialog = false;
                        }
                    });
                });
        }
    }
}
fn main() -> eframe::Result {
    let icon = image::load_from_memory(include_bytes!(
        "../../Resources/HA_EQL/Assets/embedded/assets/logo/icon_eql_2026.ico"
    ))
    .ok()
    .map(|image| {
        let image = image.to_rgba8();
        egui::IconData {
            width: image.width(),
            height: image.height(),
            rgba: image.into_raw(),
        }
    });
    let mut viewport = egui::ViewportBuilder::default()
        .with_inner_size([830., 866.])
        .with_min_inner_size([820., 850.])
        .with_decorations(false);
    if let Some(icon) = icon {
        viewport = viewport.with_icon(icon);
    }
    eframe::run_native(
        "HA EQL",
        eframe::NativeOptions {
            viewport,
            ..Default::default()
        },
        Box::new(|cc| {
            cc.egui_ctx.set_theme(egui::Theme::Light);
            let mut style = (*cc.egui_ctx.style_of(egui::Theme::Light)).clone();
            style.visuals.panel_fill = Color32::WHITE;
            style.visuals.extreme_bg_color = Color32::WHITE;
            style.visuals.widgets.inactive.bg_fill = Color32::WHITE;
            style.visuals.widgets.inactive.weak_bg_fill = Color32::WHITE;
            style.visuals.widgets.inactive.bg_stroke =
                egui::Stroke::new(1.0, Color32::from_gray(85));
            style.visuals.selection.bg_fill = Color32::from_rgb(22, 143, 255);
            style
                .text_styles
                .insert(egui::TextStyle::Body, egui::FontId::proportional(13.));
            style
                .text_styles
                .insert(egui::TextStyle::Button, egui::FontId::proportional(13.));
            cc.egui_ctx.set_style_of(egui::Theme::Light, style);
            if let Some(root) = std::env::var_os("SystemRoot").map(PathBuf::from) {
                if let Ok(bytes) = fs::read(root.join("Fonts/segoeui.ttf")) {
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
                    if let Ok(symbol_bytes) = fs::read(root.join("Fonts/seguisym.ttf")) {
                        fonts.font_data.insert(
                            "windows-ui-symbol".into(),
                            egui::FontData::from_owned(symbol_bytes).into(),
                        );
                        fonts.families.insert(
                            egui::FontFamily::Name("Segoe UI Symbol".into()),
                            vec!["windows-ui-symbol".into()],
                        );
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
    fn evidence_path(relative: &str) -> PathBuf {
        PathBuf::from(r"D:\hackaton-kcs\.ai-context\evidence-by-project\HA_TOOLS\evidence")
            .join(relative)
    }
    #[test]
    fn original_eql26_spectrum_matches_observed_values() {
        let mut app = App::default();
        app.load(evidence_path("kcs-eql-new-20261128.eql26"))
            .unwrap();
        app.calculate().unwrap();
        assert_eq!(app.results.len(), 101);
        let expected_values = [
            1.0529, 1.8426, 2.6324, 2.6324, 2.6324, 2.6324, 2.6324, 2.2563, 1.9743, 1.7549, 1.5794,
            1.4358, 1.3162, 1.2149, 1.1282, 1.0529, 0.9871, 0.9291, 0.8774, 0.8313, 0.7897, 0.7163,
            0.6526, 0.5971, 0.5484, 0.5054, 0.4673, 0.4333, 0.4029, 0.3756, 0.3510, 0.3287, 0.3085,
            0.2901, 0.2747, 0.2747, 0.2747, 0.2747, 0.2747, 0.2747, 0.2747,
        ];
        for (index, expected) in expected_values.into_iter().enumerate() {
            assert!(
                spectrum_display(app.results[index].1) == format!("{expected:.4}"),
                "index {index}: {}",
                app.results[index].1
            );
        }
    }
    #[test]
    fn eql26_save_preserves_unrelated_tables_and_custom_acceleration() {
        let dir = tempfile::tempdir().unwrap();
        let target = dir.path().join("roundtrip.eql26");
        let mut app = App::default();
        app.load(evidence_path("kcs-eql-new-20261128.eql26"))
            .unwrap();
        app.tables
            .as_mut()
            .unwrap()
            .push(("OTHER DATA".into(), vec!["keep-this-row".into()]));
        app.acceleration_g = Some(0.2);
        app.save(target.clone()).unwrap();
        let mut reopened = App::default();
        reopened.load(target).unwrap();
        assert!((reopened.acceleration_g.unwrap() - 0.2).abs() < 1e-12);
        assert!(
            reopened
                .tables
                .unwrap()
                .iter()
                .any(|(name, rows)| name == "OTHER DATA" && rows == &["keep-this-row"])
        );
    }
    #[test]
    fn real_and_normalized_acceleration_load_equivalently() {
        let input = evidence_path("kcs-eql-new-20261128.eql26");
        let mut base = App::default();
        base.load(input).unwrap();
        let directory = tempfile::tempdir().unwrap();
        let saved = directory.path().join("custom.eql26");
        base.acceleration_g = Some(0.2);
        base.save(saved.clone()).unwrap();
        let mut content = fs::read_to_string(&saved).unwrap();
        content = content.replace(
            "\"B_isRealValue\":false,\"C_Value\":0.2",
            "\"B_isRealValue\":true,\"C_Value\":1.962",
        );
        assert!(content.contains("\"B_isRealValue\":true,\"C_Value\":1.962"));
        fs::write(&saved, content).unwrap();
        let mut reopened = App::default();
        reopened.load(saved).unwrap();
        assert!((reopened.acceleration_g.unwrap() - 0.2).abs() < 1e-12);
        assert!((reopened.parameters().unwrap().0 - 1.962).abs() < 1e-12);
    }
    #[test]
    fn spectrum_export_contains_current_values_and_chart() {
        let dir = tempfile::tempdir().unwrap();
        let path = dir.path().join("report.xlsx");
        let mut app = App::default();
        app.export_spectrum(&path).unwrap();
        let output_txt = fs::read_to_string(dir.path().join("report Pho.txt")).unwrap();
        let original_txt =
            fs::read_to_string(evidence_path("kcs-eql-export/10 04 Dong Dat Pho.txt")).unwrap();
        assert_eq!(
            output_txt.lines().collect::<Vec<_>>(),
            original_txt.lines().collect::<Vec<_>>()
        );
        let mut zip = zip::ZipArchive::new(fs::File::open(path).unwrap()).unwrap();
        let mut sheet = String::new();
        zip.by_name("xl/worksheets/sheet1.xml")
            .unwrap()
            .read_to_string(&mut sheet)
            .unwrap();
        assert!(sheet.contains("Thành phố Hà Nội"));
        let cell = regex::Regex::new(r#"<c r="C39"[^>]*><v>([^<]+)</v></c>"#)
            .unwrap()
            .captures(&sheet)
            .unwrap();
        assert!((cell[1].parse::<f64>().unwrap() - 1.05294).abs() < 1e-10);
        let mut chart = String::new();
        zip.by_name("xl/charts/chart1.xml")
            .unwrap()
            .read_to_string(&mut chart)
            .unwrap();
        let y = chart.split("<c:yVal>").nth(1).unwrap();
        let point = regex::Regex::new(r#"<c:pt idx="0"><c:v>([^<]+)</c:v>"#)
            .unwrap()
            .captures(y)
            .unwrap();
        assert!((point[1].parse::<f64>().unwrap() - 1.05294).abs() < 1e-10);
        if let Some(target) = std::env::var_os("HA_EQL_REPORT_EVIDENCE") {
            fs::copy(dir.path().join("report.xlsx"), PathBuf::from(target)).unwrap();
        }
    }
    #[test]
    fn structural_tables_validate_complete_mode_shapes() {
        let tables = vec![
            (
                "cSTR_Story_byMass".into(),
                vec![
                    r#"{"id":1,"label":"T1","Mass":100.0}"#.into(),
                    r#"{"id":2,"label":"T2","Mass":80.0}"#.into(),
                ],
            ),
            (
                "cSTR_Mode_Info".into(),
                vec![r#"{"mode_id":1,"dir":1,"period":0.8}"#.into()],
            ),
            (
                "cSTR_Building_Mode".into(),
                vec![
                    r#"{"mode_id":1,"order_id":1,"u":0.4}"#.into(),
                    r#"{"mode_id":1,"order_id":2,"u":1.0}"#.into(),
                ],
            ),
        ];
        let model = parse_structural_model(&tables).unwrap().unwrap();
        assert_eq!(model.stories.len(), 2);
        assert_eq!(model.modes[0].shapes.len(), 2);
        let mut incomplete = tables;
        incomplete[2].1.pop();
        assert!(parse_structural_model(&incomplete).is_err());
    }
}
