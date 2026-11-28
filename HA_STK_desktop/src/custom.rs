use std::path::Path;

#[derive(Clone, Debug, PartialEq)]
pub struct CustomSection {
    pub id: i32,
    pub name: String,
    pub mass: f64,
}

pub fn parse(data: &str) -> Vec<CustomSection> {
    data.trim_start_matches('\u{feff}')
        .lines()
        .filter_map(|line| {
            let fields: Vec<_> = line.trim().split('$').collect();
            if fields.len() < 3 {
                return None;
            }
            let id = fields[0].parse::<i32>().ok()?;
            let mass = fields[2].parse::<f64>().ok()?;
            let name = fields[1].trim();
            if id < 1 || name.is_empty() || !mass.is_finite() {
                return None;
            }
            Some(CustomSection {
                id,
                name: name.into(),
                mass,
            })
        })
        .collect()
}

pub fn serialize(rows: &[CustomSection]) -> Result<String, String> {
    let mut result = String::from("\u{feff}");
    for row in rows {
        if row.id < 1
            || row.name.trim().is_empty()
            || row.name.contains(['$', '\r', '\n'])
            || !row.mass.is_finite()
        {
            return Err("Dữ liệu tùy chỉnh không hợp lệ".into());
        }
        result.push_str(&format!(
            "{}${}${:.2}\r\n",
            row.id,
            row.name.trim(),
            row.mass
        ));
    }
    Ok(result)
}

pub fn load(path: &Path) -> Result<(Vec<CustomSection>, Option<Vec<u8>>), String> {
    match std::fs::read(path) {
        Ok(bytes) => {
            let data = std::str::from_utf8(&bytes).map_err(|e| e.to_string())?;
            Ok((parse(data), Some(bytes)))
        }
        Err(e) if e.kind() == std::io::ErrorKind::NotFound => Ok((Vec::new(), None)),
        Err(e) => Err(e.to_string()),
    }
}

pub fn save(
    path: &Path,
    original: Option<&[u8]>,
    rows: &[CustomSection],
) -> Result<Vec<u8>, String> {
    use std::io::Write;
    let actual = match std::fs::read(path) {
        Ok(v) => Some(v),
        Err(e) if e.kind() == std::io::ErrorKind::NotFound => None,
        Err(e) => return Err(e.to_string()),
    };
    if actual.as_deref() != original {
        return Err("Dữ liệu tùy chỉnh đã thay đổi từ ứng dụng khác".into());
    }
    let bytes = serialize(rows)?.into_bytes();
    let parent = path.parent().ok_or("Không xác định được thư mục")?;
    std::fs::create_dir_all(parent).map_err(|e| e.to_string())?;
    let mut temp = tempfile::NamedTempFile::new_in(parent).map_err(|e| e.to_string())?;
    temp.write_all(&bytes).map_err(|e| e.to_string())?;
    temp.persist(path).map_err(|e| e.error.to_string())?;
    Ok(bytes)
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn original_custom_data_and_external_change() {
        let data = include_str!("../../Resources/HA_STK/Data/user_define.txt");
        let rows = parse(data);
        assert_eq!(parse(&serialize(&rows).unwrap()), rows);
        let dir = tempfile::tempdir().unwrap();
        let p = dir.path().join("user_define.txt");
        let original = save(&p, None, &rows).unwrap();
        std::fs::write(&p, "changed").unwrap();
        assert!(save(&p, Some(&original), &rows).is_err());
        assert_eq!(std::fs::read_to_string(p).unwrap(), "changed");
    }
}
