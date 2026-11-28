use serde::Deserialize;

#[derive(Debug, Deserialize, PartialEq)]
pub struct Section {
    pub label: String,
    pub typeid: i32,
    pub mo: f64,
    pub size1: f64,
    pub size2: f64,
    pub size3: f64,
    pub size4: f64,
}

/// The supplied catalog is newline-delimited JSON, one section per line.
pub fn read(data: &str) -> Result<Vec<Section>, String> {
    data.trim_start_matches('\u{feff}')
        .lines()
        .enumerate()
        .filter(|(_, line)| !line.trim().is_empty())
        .map(|(index, line)| {
            serde_json::from_str(line).map_err(|e| format!("Catalog line {}: {e}", index + 1))
        })
        .collect()
}

/// Generate the UTF-8 catalog text produced by KCS STK's data-text command.
pub fn steel_text(sections: &[Section]) -> String {
    let mut out = String::from("\u{feff}");
    for s in sections {
        let size = |n: f64| {
            if n == 0.0 {
                String::new()
            } else {
                n.to_string()
            }
        };
        out.push_str(&format!(
            "{}${}${}${}${}${}${}\r\n",
            s.label,
            s.typeid,
            s.mo,
            size(s.size1),
            size(s.size2),
            size(s.size3),
            size(s.size4)
        ));
    }
    out
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn loads_original_catalog() {
        let data = include_str!("../../Resources/HA_STK/Data/KCS Steel v2.txt");
        let sections = read(data).unwrap();
        assert!(sections.len() > 1000);
        assert_eq!(sections[0].typeid, 1);
        assert_eq!(sections[0].mo, 1.85);
        assert_eq!((sections[0].size1, sections[0].size2), (40.0, 3.0));
    }

    #[test]
    fn generated_text_matches_original_catalog_byte_for_byte() {
        let sections = read(include_str!("../../Resources/HA_STK/Data/KCS Steel v2.txt")).unwrap();
        assert_eq!(
            steel_text(&sections).as_bytes(),
            include_bytes!("../../Resources/HA_STK/Data/steel.txt")
        );
    }
}
