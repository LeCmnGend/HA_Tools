//! Length formulas transcribed from the archived desktop's `Get_SicmaL`.
//! This module does not yet implement the separate Excel normalization path.

#[derive(Debug, Default)]
pub struct Dimensions {
    pub kind: i32,
    pub l: [i32; 7],
    pub m: i32,
    pub r: i32,
    pub d: i32,
    pub quantity: i32,
}

/// Match the desktop export's field clearing for each shape.
pub fn normalize_for_export(d: &mut Dimensions, h: &mut i32) {
    let cleared: &[usize] = match d.kind {
        0 | 1 => &[0, 2, 3, 4, 5, 6, 7, 8, 9, 10],
        3 => &[0, 2, 3, 4, 5, 6, 8, 9, 10],
        5 | 17 | 41 | 58 => &[2, 3, 4, 5, 6, 7, 8, 9, 10],
        11 | 14 | 22 | 26 | 30 | 34 | 57 | 59 => &[3, 4, 5, 6, 8, 9, 10],
        7 | 12 | 13 | 19 => &[2, 3, 4, 5, 6, 8, 9, 10],
        28 => &[1, 2, 3, 4, 5, 6, 8, 9, 10],
        40 => &[2, 3, 4, 5, 6, 7, 8, 10],
        32 => &[2, 3, 4, 5, 6, 8, 10],
        8 | 16 | 20 | 27 | 37 | 38 | 39 | 42 | 46 | 47 | 52 | 54 | 61 | 63 => {
            &[3, 4, 5, 6, 7, 8, 9, 10]
        }
        15 => &[0, 1, 2, 3, 4, 5, 6, 9, 10],
        29 => &[1, 2, 3, 4, 5, 6, 8, 9],
        23 | 24 | 33 | 36 | 49 | 64 => &[4, 5, 6, 7, 8, 9, 10],
        25 | 31 | 43 | 51 => &[4, 5, 6, 8, 9, 10],
        21 => &[5, 6, 7, 8, 9, 10],
        44 => &[6, 7, 8, 9, 10],
        45 => &[7, 8, 9, 10],
        67 => &[1, 2, 3, 4, 5, 6, 7, 9, 10],
        _ => &[],
    };
    for &field in cleared {
        match field {
            0..=6 => d.l[field] = 0,
            7 => d.m = 0,
            8 => d.d = 0,
            9 => d.r = 0,
            10 => *h = 0,
            _ => unreachable!(),
        }
    }
}

pub fn length(input: &Dimensions) -> Result<i32, &'static str> {
    let [a, b, c, d, e, f, g] = input.l.map(i64::from);
    let m = i64::from(input.m);
    let r = i64::from(input.r);
    let value = match input.kind {
        -1..=1 => b as f64,
        2..=4 => (b + 2 * m) as f64,
        5 | 17 | 58..=60 => (a + b) as f64,
        6 | 18 => (a + b + m) as f64,
        7 | 19 => (a + b + 2 * m) as f64,
        8..=9 | 16 | 20 | 38..=39 | 46..=47 | 52 | 54 | 61..=63 => (a + b + c) as f64,
        10 | 48 | 53 | 55..=56 => (a + b + c + m) as f64,
        11 | 22 | 26 | 30 | 35 | 57 => (a + b + c + 2 * m) as f64,
        12 => (a + 2 * b + 2 * m) as f64,
        13 => (2 * a + 2 * b + 2 * m) as f64,
        14 | 27 | 37 | 42 => (2 * a + 2 * b + c) as f64,
        15 => std::f64::consts::PI * f64::from(input.d) + (2 * m) as f64,
        21 => (a + b + 2 * c + d + e) as f64,
        23..=24 | 36 | 49 | 64 => (a + b + c + d) as f64,
        25 | 31 | 51 => (a + b + c + d + 2 * m) as f64,
        28 => (2 * a + 2 * m) as f64,
        29 => (4 * a + 2 * m) as f64,
        32 => (2 * a + 2 * b + 2 * m + r) as f64,
        33 => (2 * a + 2 * b + 2 * c + d) as f64,
        34 => (2 * a + 2 * b + c + 2 * m) as f64,
        40 => (2 * a + 2 * b) as f64 + std::f64::consts::PI * (r as f64),
        41 => (2 * a + b) as f64,
        43 | 50 | 65 => (a + b + c + d + m) as f64,
        44 => (a + b + 2 * c + 2 * d + e + f) as f64,
        45 => (a + b + c + 2 * d + 2 * e + f + g) as f64,
        67 => {
            ((f64::from(input.d) * std::f64::consts::PI).powi(2) + (a as f64).powi(2)).sqrt()
                * f64::from(input.quantity)
        }
        _ => return Err("Unsupported rebar type"),
    };
    let rounded = value.round_ties_even();
    if !rounded.is_finite() || rounded < i32::MIN as f64 || rounded > i32::MAX as f64 {
        return Err("Length overflow");
    }
    Ok(rounded as i32)
}

/// Desktop list/Excel calculator, including the configured splice allowance.
/// This is separate from `Get_SicmaL`: several shape formulas differ.
pub fn export_length(
    input: &Dimensions,
    diameter: i32,
    lap_factor: i32,
) -> Result<i32, &'static str> {
    let [a, b, c, d, e, f, g] = input.l.map(f64::from);
    let m = f64::from(input.m);
    let r = f64::from(input.r);
    let raw = match input.kind {
        0 | 1 => b,
        3 => b + 2.0 * m,
        5 | 17 | 58 | 59 => a + b,
        7 | 19 => a + b + 2.0 * m,
        8 | 16 | 20 | 38 | 39 | 46 | 47 | 52 | 54 | 61 | 63 => a + b + c,
        11 | 22 | 26 | 30 | 57 => a + b + c + 2.0 * m,
        12 => a + 2.0 * b + 2.0 * m,
        13 => 2.0 * a + 2.0 * b + 2.0 * m,
        14 => 2.0 * a + 2.0 * b + c + 2.0 * m,
        15 => std::f64::consts::PI * f64::from(input.d) + 2.0 * m,
        21 => a + b + 2.0 * c + d + e,
        23 | 24 | 36 | 49 | 64 => a + b + c + d,
        25 | 31 | 51 => a + b + c + d + 2.0 * m,
        27 | 37 | 42 => 2.0 * a + 2.0 * b + c,
        28 => 2.0 * a + 2.0 * m,
        29 => 4.0 * a + 2.0 * m,
        32 => 2.0 * a + 2.0 * b + std::f64::consts::PI * r + 2.0 * m,
        33 => 2.0 * a + 2.0 * b + 2.0 * c,
        34 => 2.0 * a + 2.0 * b + 2.0 * m,
        40 => 2.0 * a + 2.0 * b + std::f64::consts::PI * r,
        41 => 2.0 * a + b,
        43 => a + b + c + d + m,
        44 => a + b + 2.0 * c + 2.0 * d + e + f,
        45 => a + b + c + 2.0 * d + 2.0 * e + f + g,
        67 => {
            ((std::f64::consts::PI * f64::from(input.d)).powi(2) + a.powi(2)).sqrt()
                * f64::from(input.quantity)
        }
        _ => 0.0,
    };
    let adjusted = if raw <= 11700.0 || diameter < 10 {
        raw
    } else {
        let overlap = f64::from(lap_factor) * f64::from(diameter);
        let denominator = 11700.0 - overlap;
        if denominator == 0.0 {
            return Err("Invalid splice length");
        }
        raw + overlap * ((raw - overlap - 1.0) / denominator).floor()
    };
    let rounded = adjusted.round_ties_even();
    if !rounded.is_finite() || rounded < i32::MIN as f64 || rounded > i32::MAX as f64 {
        return Err("Length overflow");
    }
    Ok(rounded as i32)
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn sample_shape_23() {
        let dimensions = Dimensions {
            kind: 23,
            l: [1000, 4000, 1000, 1000, 0, 0, 0],
            ..Default::default()
        };
        assert_eq!(length(&dimensions), Ok(7000));
    }

    #[test]
    fn circle_and_spiral_follow_desktop_formula() {
        let circle = Dimensions {
            kind: 15,
            d: 500,
            m: 100,
            ..Default::default()
        };
        assert_eq!(length(&circle), Ok(1771));
        let spiral = Dimensions {
            kind: 67,
            d: 500,
            l: [1000, 0, 0, 0, 0, 0, 0],
            quantity: 2,
            ..Default::default()
        };
        assert_eq!(length(&spiral), Ok(3724));
    }

    #[test]
    fn export_calculation_differs_for_shape_32_and_splice() {
        let d = Dimensions {
            kind: 32,
            l: [1000, 2000, 0, 0, 0, 0, 0],
            r: 100,
            m: 50,
            ..Default::default()
        };
        assert_eq!(length(&d), Ok(6200));
        assert_eq!(export_length(&d, 18, 40), Ok(6414));
        let straight = Dimensions {
            kind: 1,
            l: [0, 12000, 0, 0, 0, 0, 0],
            ..Default::default()
        };
        assert_eq!(export_length(&straight, 20, 40), Ok(12800));
    }
}
