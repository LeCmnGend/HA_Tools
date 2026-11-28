//! VB Random-file records, as used by the Windows desktop and CAD importer.
use encoding_rs::WINDOWS_1258;

const RECORD_SIZE: usize = 146;

#[derive(Clone, Debug, PartialEq, Eq)]
pub struct Decimal {
    pub coefficient: i128,
    pub scale: u8,
}

impl std::str::FromStr for Decimal {
    type Err = &'static str;
    fn from_str(text: &str) -> Result<Self, Self::Err> {
        let text = text.trim();
        let (negative, text) = match text.strip_prefix('-') {
            Some(rest) => (true, rest),
            None => (false, text.strip_prefix('+').unwrap_or(text)),
        };
        let mut parts = text.split('.');
        let whole = parts.next().ok_or("Invalid decimal")?;
        let fraction = parts.next().unwrap_or("");
        if parts.next().is_some()
            || (whole.is_empty() && fraction.is_empty())
            || !whole
                .chars()
                .chain(fraction.chars())
                .all(|c| c.is_ascii_digit())
            || fraction.len() > 28
        {
            return Err("Invalid decimal");
        }
        let digits = format!("{whole}{fraction}");
        let value: i128 = digits.parse().map_err(|_| "Invalid decimal")?;
        if value >= (1i128 << 96) {
            return Err("Decimal out of range");
        }
        Ok(Self {
            coefficient: if negative { -value } else { value },
            scale: fraction.len() as u8,
        })
    }
}

#[derive(Clone, Debug, PartialEq, Eq)]
pub struct Record {
    pub kind: i32,
    pub label: String,
    pub type_id: i32,
    pub quantity: i32,
    pub mass: Decimal,
    pub sizes: [Decimal; 4],
    pub length: i32,
}

fn read_int(bytes: &[u8], offset: usize) -> i32 {
    i32::from_le_bytes(bytes[offset..offset + 4].try_into().unwrap())
}

fn read_decimal(bytes: &[u8], offset: usize) -> Result<Decimal, String> {
    let scale = bytes[offset + 2];
    if bytes[offset] != 14 || bytes[offset + 1] != 0 || scale > 28 || bytes[offset + 3] & 0x7f != 0
    {
        return Err("Invalid VB decimal".into());
    }
    let high = u32::from_le_bytes(bytes[offset + 4..offset + 8].try_into().unwrap());
    let low = u64::from_le_bytes(bytes[offset + 8..offset + 16].try_into().unwrap());
    let magnitude = ((high as i128) << 64) | low as i128;
    Ok(Decimal {
        coefficient: if bytes[offset + 3] & 0x80 != 0 {
            -magnitude
        } else {
            magnitude
        },
        scale,
    })
}

fn write_decimal(out: &mut [u8], offset: usize, value: &Decimal) -> Result<(), String> {
    let magnitude = value.coefficient.unsigned_abs();
    if value.scale > 28 || magnitude >= (1u128 << 96) {
        return Err("VB decimal out of range".into());
    }
    out[offset] = 14;
    out[offset + 2] = value.scale;
    out[offset + 3] = if value.coefficient < 0 { 0x80 } else { 0 };
    out[offset + 4..offset + 8].copy_from_slice(&((magnitude >> 64) as u32).to_le_bytes());
    out[offset + 8..offset + 16].copy_from_slice(&(magnitude as u64).to_le_bytes());
    Ok(())
}

pub fn read(bytes: &[u8]) -> Result<Vec<Record>, String> {
    if bytes.len() % RECORD_SIZE != 0 {
        return Err("Invalid STK record length".into());
    }
    bytes
        .chunks_exact(RECORD_SIZE)
        .map(|row| {
            let (name, _, invalid) = WINDOWS_1258.decode(&row[4..54]);
            if invalid {
                return Err("Invalid STK label".into());
            }
            Ok(Record {
                kind: read_int(row, 0),
                label: name.trim_end_matches([' ', '\0']).to_owned(),
                type_id: read_int(row, 54),
                quantity: read_int(row, 58),
                mass: read_decimal(row, 62)?,
                sizes: [
                    read_decimal(row, 78)?,
                    read_decimal(row, 94)?,
                    read_decimal(row, 110)?,
                    read_decimal(row, 126)?,
                ],
                length: read_int(row, 142),
            })
        })
        .collect()
}

pub fn write(rows: &[Record]) -> Result<Vec<u8>, String> {
    let mut bytes = vec![
        0;
        rows.len()
            .checked_mul(RECORD_SIZE)
            .ok_or("STK file too large")?
    ];
    for (row, out) in rows.iter().zip(bytes.chunks_exact_mut(RECORD_SIZE)) {
        out[0..4].copy_from_slice(&row.kind.to_le_bytes());
        let (name, _, invalid) = WINDOWS_1258.encode(&row.label);
        if invalid || name.len() > 50 {
            return Err("STK label cannot be represented in 50 Windows-1258 bytes".into());
        }
        out[4..54].fill(b' ');
        out[4..4 + name.len()].copy_from_slice(&name);
        out[54..58].copy_from_slice(&row.type_id.to_le_bytes());
        out[58..62].copy_from_slice(&row.quantity.to_le_bytes());
        write_decimal(out, 62, &row.mass)?;
        for (index, value) in row.sizes.iter().enumerate() {
            write_decimal(out, 78 + 16 * index, value)?;
        }
        out[142..146].copy_from_slice(&row.length.to_le_bytes());
    }
    Ok(bytes)
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn original_sample_round_trips_byte_for_byte() {
        let bytes = include_bytes!("../../Resources/HA_STK/Samples/sss.stk");
        let rows = read(bytes).unwrap();
        assert_eq!(rows.len(), 15);
        assert_eq!(write(&rows).unwrap(), bytes);
    }
    #[test]
    fn rejects_invalid_size_and_decimal() {
        assert!(read(&[0; 145]).is_err());
        assert!(read(&[0; 146]).is_err());
    }
}
