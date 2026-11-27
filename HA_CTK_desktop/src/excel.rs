use crate::{
    Row,
    calculation::{Dimensions, export_length, normalize_for_export},
};
use std::path::Path;

fn num(row: &Row, i: usize) -> Result<i32, String> {
    row.fields[i]
        .parse()
        .map_err(|_| format!("{} không phải số nguyên", crate::KEYS[i]))
}

pub fn export(
    rows: &[Row],
    template: &Path,
    images: &Path,
    destination: &Path,
    lap_factor: i32,
    mut progress: impl FnMut(usize, usize),
) -> Result<(), String> {
    let mut book = umya_spreadsheet::reader::xlsx::read(template)
        .map_err(|e| format!("Không đọc được mẫu Excel: {e}"))?;
    let sheet = book
        .sheet_by_name_mut("CTK")
        .map_err(|e| format!("Không có sheet CTK trong mẫu: {e}"))?;
    let mut line: u32 = 2;
    let mut group_quantity = 0i32;
    for (index, row) in rows.iter().enumerate() {
        progress(index + 1, rows.len());
        if row.fields[0] == "1" {
            group_quantity = num(row, 4)?;
            sheet.cell_mut((1, line)).set_value(format!(
                "{}{}",
                row.fields[1].trim(),
                group_quantity
            ));
            continue;
        }
        if row.fields[0] != "2" || group_quantity <= 0 {
            return Err("Dòng thép không thuộc cấu kiện hợp lệ".into());
        }
        let mut d = Dimensions {
            kind: num(row, 2)?,
            l: [
                num(row, 5)?,
                num(row, 6)?,
                num(row, 7)?,
                num(row, 8)?,
                num(row, 9)?,
                num(row, 10)?,
                num(row, 11)?,
            ],
            m: num(row, 12)?,
            r: num(row, 13)?,
            d: num(row, 14)?,
            quantity: num(row, 4)?,
        };
        let mut h = num(row, 15)?;
        normalize_for_export(&mut d, &mut h);
        let fi = num(row, 3)?;
        let length = export_length(&d, fi, lap_factor)?;
        let total = f64::from(group_quantity) * f64::from(d.quantity);
        let total_length = f64::from(length) * total / 1000.0;
        let mass =
            total_length * std::f64::consts::PI * f64::from(fi).powi(2) / 4.0 * 0.00000785 * 1000.0;
        sheet.cell_mut((2, line)).set_value(row.fields[1].clone());
        sheet.cell_mut((4, line)).set_value_number(fi);
        for (column, value) in [
            (5, d.l[0]),
            (6, d.l[1]),
            (7, d.l[2]),
            (8, d.l[3]),
            (9, d.l[4]),
            (10, d.l[5]),
            (11, d.l[6]),
            (12, d.m),
            (13, h),
            (14, d.d),
            (15, d.r),
        ] {
            if value != 0 {
                sheet.cell_mut((column, line)).set_value_number(value);
            }
        }
        sheet.cell_mut((16, line)).set_value_number(length);
        sheet.cell_mut((17, line)).set_value_number(d.quantity);
        sheet.cell_mut((18, line)).set_value_number(total);
        sheet.cell_mut((19, line)).set_value_number(total_length);
        sheet.cell_mut((20, line)).set_value_number(mass);
        let bitmap = images.join(format!("T{}.bmp", d.kind));
        let image = image::ImageReader::open(&bitmap)
            .map_err(|e| format!("Không đọc được ảnh {}: {e}", bitmap.display()))?
            .with_guessed_format()
            .map_err(|e| e.to_string())?
            .decode()
            .map_err(|e| format!("Không giải mã được ảnh {}: {e}", bitmap.display()))?;
        let mut png = std::io::Cursor::new(Vec::new());
        image
            .write_to(&mut png, image::ImageFormat::Png)
            .map_err(|e| e.to_string())?;
        let mut marker = umya_spreadsheet::structs::drawing::spreadsheet::MarkerType::default();
        marker.set_coordinate(format!("C{line}"));
        let mut embedded = umya_spreadsheet::structs::Image::default();
        embedded.new_image_with_dimensions(
            50,
            150,
            &format!("T{}.png", d.kind),
            png.into_inner(),
            marker,
        );
        sheet.add_image(embedded);
        line += 1;
    }
    let parent = destination
        .parent()
        .ok_or("Không xác định được thư mục xuất")?;
    let tmp = tempfile::NamedTempFile::new_in(parent).map_err(|e| e.to_string())?;
    umya_spreadsheet::writer::xlsx::write(&book, tmp.path())
        .map_err(|e| format!("Không ghi được Excel: {e}"))?;
    tmp.persist(destination).map_err(|e| e.error.to_string())?;
    Ok(())
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn exports_supplied_sample_when_configured() {
        let (Some(sample), Some(template), Some(images)) = (
            std::env::var_os("CTK_TK6_SAMPLE"),
            std::env::var_os("CTK_TEMPLATE"),
            std::env::var_os("CTK_IMAGES"),
        ) else {
            return;
        };
        let rows = crate::parse_tk6(&std::fs::read(sample).unwrap()).unwrap();
        let dir = tempfile::tempdir().unwrap();
        let output = dir.path().join("result.xlsx");
        export(
            &rows,
            Path::new(&template),
            Path::new(&images),
            &output,
            40,
            |_, _| {},
        )
        .unwrap();
        let book = umya_spreadsheet::reader::xlsx::read(&output).unwrap();
        let sheet = book.sheet_by_name("CTK").unwrap();
        assert_eq!(sheet.value("B2"), "1");
        assert_eq!(sheet.value("D2"), "18");
        assert_eq!(sheet.value("P2"), "4000");
    }
}
