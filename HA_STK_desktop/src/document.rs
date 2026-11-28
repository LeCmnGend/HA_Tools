use crate::stk::{Decimal, Record};

#[derive(Default, Debug)]
pub struct Document {
    pub rows: Vec<Record>,
    pub selected: Option<usize>,
}

impl Document {
    /// During Power Insert, keep the hidden suffix intact and insert before it.
    pub fn insert_before_hidden(&mut self, row: Record, boundary: &mut Option<usize>) {
        let at = boundary.unwrap_or(self.rows.len()).min(self.rows.len());
        self.rows.insert(at, row);
        self.selected = Some(at);
        if boundary.is_some() {
            *boundary = Some(at + 1);
        }
    }
    pub fn selected_component(&self) -> Option<usize> {
        let i = self.selected.filter(|i| *i < self.rows.len())?;
        (0..=i).rev().find(|&n| self.rows[n].kind == 1)
    }

    fn group_end(&self, start: usize) -> usize {
        (start + 1..self.rows.len())
            .find(|&n| self.rows[n].kind == 1)
            .unwrap_or(self.rows.len())
    }

    pub fn copy_component(&mut self) -> Result<(), &'static str> {
        let start = self.selected_component().ok_or("Chưa chọn cấu kiện")?;
        let end = self.group_end(start);
        let mut copy = self.rows[start..end].to_vec();
        let original = copy[0].label.trim();
        let base = if original.is_empty() {
            "Cấu kiện"
        } else {
            original
        };
        let mut name = format!("{base} (Copy)");
        let mut suffix = 2;
        while self
            .rows
            .iter()
            .any(|r| r.kind == 1 && r.label.eq_ignore_ascii_case(&name))
        {
            name = format!("{base} (Copy {suffix})");
            suffix += 1;
        }
        copy[0].label = name;
        self.rows.splice(end..end, copy);
        self.selected = Some(end);
        Ok(())
    }

    pub fn delete_component(&mut self) -> Result<(), &'static str> {
        let start = self.selected_component().ok_or("Chưa chọn cấu kiện")?;
        let end = self.group_end(start);
        self.rows.drain(start..end);
        self.selected = None;
        Ok(())
    }

    pub fn next_label(&self) -> i32 {
        let range = self
            .selected_component()
            .map(|s| s + 1..self.group_end(s))
            .unwrap_or(0..self.rows.len());
        self.rows[range]
            .iter()
            .filter(|r| r.kind == 2)
            .filter_map(|r| r.label.parse::<i32>().ok())
            .max()
            .unwrap_or(0)
            .saturating_add(1)
    }
}

impl std::fmt::Display for Decimal {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        let negative = self.coefficient < 0;
        let mut digits = self.coefficient.unsigned_abs().to_string();
        let scale = self.scale as usize;
        if scale > 0 {
            if digits.len() <= scale {
                digits = format!("{}{}", "0".repeat(scale + 1 - digits.len()), digits);
            }
            digits.insert(digits.len() - scale, '.');
            while digits.ends_with('0') {
                digits.pop();
            }
            if digits.ends_with('.') {
                digits.pop();
            }
        }
        if negative {
            write!(f, "-{digits}")
        } else {
            write!(f, "{digits}")
        }
    }
}

fn csv_label(label: &str) -> String {
    format!("\"{}\"", label.replace('"', "\"\""))
}
fn fields(r: &Record, label: String) -> Vec<String> {
    vec![
        r.kind.to_string(),
        label,
        r.type_id.to_string(),
        r.quantity.to_string(),
        r.mass.to_string(),
        r.sizes[0].to_string(),
        r.sizes[1].to_string(),
        r.sizes[2].to_string(),
        r.sizes[3].to_string(),
        r.length.to_string(),
    ]
}
pub fn export_csv(rows: &[Record]) -> String {
    let mut out = String::from("\u{feff}DataType,Label,TypeId,SL,Mo,S1,S2,S3,S4,L\r\n");
    for r in rows {
        out.push_str(&fields(r, csv_label(&r.label)).join(","));
        out.push_str("\r\n");
    }
    out
}
pub fn export_text(rows: &[Record]) -> String {
    let mut out =
        String::from("\u{feff}# HA STK data\r\n# DataType|Label|TypeId|SL|Mo|S1|S2|S3|S4|L\r\n");
    for r in rows {
        let label = r.label.replace('|', "/").replace(['\r', '\n'], " ");
        out.push_str(&fields(r, label).join("|"));
        out.push_str("\r\n");
    }
    out
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn copies_and_removes_selected_group() {
        let mut doc = Document {
            rows: crate::stk::read(include_bytes!("../../Resources/HA_STK/Samples/sss.stk"))
                .unwrap(),
            selected: Some(1),
        };
        let original = doc.rows.clone();
        let end = doc.group_end(0);
        doc.copy_component().unwrap();
        assert_eq!(doc.rows.len(), original.len() + end);
        assert_eq!(doc.rows[end].label, format!("{} (Copy)", original[0].label));
        doc.delete_component().unwrap();
        assert_eq!(doc.rows, original);
    }
    #[test]
    fn export_escapes_labels_and_decimals() {
        let mut rows =
            crate::stk::read(include_bytes!("../../Resources/HA_STK/Samples/sss.stk")).unwrap();
        rows[0].label = "a\"b|c".into();
        assert!(export_csv(&rows).contains("\"a\"\"b|c\""));
        assert!(export_text(&rows).contains("a\"b/c"));
        assert_eq!(
            Decimal {
                coefficient: -123400,
                scale: 4
            }
            .to_string(),
            "-12.34"
        );
    }

    #[test]
    fn power_insert_preserves_hidden_rows_and_order() {
        let rows =
            crate::stk::read(include_bytes!("../../Resources/HA_STK/Samples/sss.stk")).unwrap();
        let mut doc = Document {
            rows: rows.clone(),
            selected: Some(1),
        };
        let mut boundary = Some(1);
        let mut inserted = rows[1].clone();
        inserted.label = "new".into();
        doc.insert_before_hidden(inserted, &mut boundary);
        assert_eq!(boundary, Some(2));
        assert_eq!(doc.rows[1].label, "new");
        assert_eq!(&doc.rows[2..], &rows[1..]);
    }
}
