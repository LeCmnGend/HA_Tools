use std::collections::HashSet;
use std::fs::{self, OpenOptions};
use std::io::{self, Write};
use std::path::{Path, PathBuf};
use std::sync::atomic::{AtomicU64, Ordering};

use crate::schema::{self, Group, KNOWN_KEYS};

static TEMP_ID: AtomicU64 = AtomicU64::new(0);

#[derive(Clone, Debug, Eq, PartialEq)]
pub struct ConfigDocument {
    entries: Vec<(String, String)>,
}

#[derive(Debug)]
pub enum ConfigError {
    Io(io::Error),
    InvalidUtf8,
    DuplicateKey(String),
    Invalid(String),
}

impl std::fmt::Display for ConfigError {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        match self {
            Self::Io(error) => write!(f, "{error}"),
            Self::InvalidUtf8 => write!(f, "Configuration is not valid UTF-8."),
            Self::DuplicateKey(key) => write!(f, "Duplicate configuration key: {key}"),
            Self::Invalid(message) => write!(f, "{message}"),
        }
    }
}

impl std::error::Error for ConfigError {}

impl From<io::Error> for ConfigError {
    fn from(value: io::Error) -> Self {
        Self::Io(value)
    }
}

impl ConfigDocument {
    pub fn parse(text: &str) -> Result<Self, ConfigError> {
        let text = text.strip_prefix('\u{feff}').unwrap_or(text);
        let mut entries = Vec::new();
        let mut seen = HashSet::new();
        let mut cursor = 0;

        while let Some(relative_open) = text[cursor..].find('{') {
            let open = cursor + relative_open;
            let Some(relative_close) = text[open + 1..].find('}') else {
                break;
            };
            let close = open + 1 + relative_close;
            let body = &text[open + 1..close];

            // The original loader's regex returns leaf {key:value} pairs and
            // ignores the outer section braces, which contain nested braces.
            if !body.contains('{') {
                if let Some((key, value)) = body.split_once(':') {
                    if !key.is_empty() && !key.contains(':') {
                        let key = key.to_owned();
                        if !seen.insert(key.clone()) {
                            return Err(ConfigError::DuplicateKey(key));
                        }
                        entries.push((key, value.to_owned()));
                    }
                }
            }

            cursor = open + 1;
        }

        Ok(Self { entries })
    }

    pub fn load(path: &Path) -> Result<Self, ConfigError> {
        let bytes = fs::read(path)?;
        let text = String::from_utf8(bytes).map_err(|_| ConfigError::InvalidUtf8)?;
        Self::parse(&text)
    }

    pub fn get(&self, key: &str) -> Option<&str> {
        self.entries
            .iter()
            .find(|(candidate, _)| candidate == key)
            .map(|(_, value)| value.as_str())
    }

    pub fn set(&mut self, key: &str, value: String) -> Result<(), ConfigError> {
        let Some((_, current)) = self.entries.iter_mut().find(|(candidate, _)| candidate == key)
        else {
            return Err(ConfigError::Invalid(format!("Missing configuration key: {key}")));
        };
        *current = value;
        Ok(())
    }

    pub fn entries(&self) -> &[(String, String)] {
        &self.entries
    }

    pub fn serialize(&self) -> Result<String, ConfigError> {
        self.validate_for_save()?;

        let groups = [
            (Group::Config, "CONFIG"),
            (Group::Layer, "LAYER"),
            (Group::TextStyle, "TextStyle"),
            (Group::HatchPattern, "HatchPattern"),
        ];
        let mut output = String::new();
        for (group, name) in groups {
            output.push('{');
            output.push_str(name);
            output.push(':');
            for (key, value) in &self.entries {
                if schema::group_for(key) == Some(group) {
                    output.push('{');
                    output.push_str(key);
                    output.push(':');
                    output.push_str(value);
                    output.push('}');
                }
            }
            output.push('}');
        }
        if cfg!(windows) {
            output.push_str("\r\n");
        } else {
            output.push('\n');
        }
        Ok(output)
    }

    pub fn save_atomic(&self, path: &Path) -> Result<(), ConfigError> {
        let contents = self.serialize()?;
        let parent = path.parent().filter(|parent| !parent.as_os_str().is_empty()).unwrap_or(Path::new("."));
        fs::create_dir_all(parent)?;

        let mut temp_path = PathBuf::new();
        let mut temp_file = None;
        for _ in 0..32 {
            let id = TEMP_ID.fetch_add(1, Ordering::Relaxed);
            let name = format!(".ha-config-{}-{id}.tmp", std::process::id());
            let candidate = parent.join(name);
            match OpenOptions::new().write(true).create_new(true).open(&candidate) {
                Ok(file) => {
                    temp_path = candidate;
                    temp_file = Some(file);
                    break;
                }
                Err(error) if error.kind() == io::ErrorKind::AlreadyExists => continue,
                Err(error) => return Err(error.into()),
            }
        }
        let mut file = temp_file.ok_or_else(|| ConfigError::Invalid("Could not create a unique temporary file.".into()))?;
        let result = (|| -> Result<(), ConfigError> {
            file.write_all(contents.as_bytes())?;
            file.sync_all()?;
            drop(file);
            replace_file(&temp_path, path)?;
            Ok(())
        })();

        if result.is_err() {
            let _ = fs::remove_file(&temp_path);
        }
        result
    }

    fn validate_for_save(&self) -> Result<(), ConfigError> {
        if self.entries.len() != 77 {
            return Err(ConfigError::Invalid("Expected exactly 77 configuration keys.".into()));
        }

        let known: HashSet<&str> = KNOWN_KEYS.iter().copied().collect();
        let mut counts = [0usize; 4];
        for (key, value) in &self.entries {
            if key.is_empty()
                || key.chars().any(|c| matches!(c, '{' | '}' | ':'))
                || value.chars().any(|c| matches!(c, '{' | '}' | '\r' | '\n' | '\0'))
            {
                return Err(ConfigError::Invalid("Invalid configuration key or value.".into()));
            }
            if !known.contains(key.as_str()) {
                return Err(ConfigError::Invalid(format!("Unknown configuration key: {key}")));
            }
            let group = schema::group_for(key)
                .ok_or_else(|| ConfigError::Invalid(format!("Unknown configuration key: {key}")))?;
            let index = match group {
                Group::Config => 0,
                Group::Layer => 1,
                Group::TextStyle => 2,
                Group::HatchPattern => 3,
            };
            counts[index] += 1;
        }

        if counts != [31, 43, 1, 2] {
            return Err(ConfigError::Invalid("Configuration groups must contain 31, 43, 1 and 2 keys.".into()));
        }

        let required = |key: &str| {
            self.get(key)
                .ok_or_else(|| ConfigError::Invalid(format!("Missing configuration key: {key}")))
        };
        let lap = parse_integer(required("SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong")?)?;
        let rounding = parse_integer(required("SYS_KCS_CONFIG_THONGKE_Lamtron_TK")?)?;
        let scale = parse_integer(required("SYS_KCS_CONFIG_THONGKE_Scale")?)?;
        let _summary_type = parse_integer(required("SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type")?)?;
        let summary_enabled = required("SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien")?.trim();
        if lap < 0
            || !(0..=28).contains(&rounding)
            || scale <= 0
            || !(summary_enabled.eq_ignore_ascii_case("true") || summary_enabled.eq_ignore_ascii_case("false"))
        {
            return Err(ConfigError::Invalid("Invalid CTK settings: check lap factor, rounding, scale and summary settings.".into()));
        }
        Ok(())
    }
}

fn parse_integer(value: &str) -> Result<i64, ConfigError> {
    value
        .trim()
        .parse::<i64>()
        .map_err(|_| ConfigError::Invalid("Invalid CTK integer setting.".into()))
}

#[cfg(windows)]
fn replace_file(from: &Path, to: &Path) -> io::Result<()> {
    use std::os::windows::ffi::OsStrExt;
    use windows_sys::Win32::Storage::FileSystem::{
        MoveFileExW, MOVEFILE_REPLACE_EXISTING, MOVEFILE_WRITE_THROUGH,
    };

    let from: Vec<u16> = from.as_os_str().encode_wide().chain([0]).collect();
    let to: Vec<u16> = to.as_os_str().encode_wide().chain([0]).collect();
    let result = unsafe {
        MoveFileExW(
            from.as_ptr(),
            to.as_ptr(),
            MOVEFILE_REPLACE_EXISTING | MOVEFILE_WRITE_THROUGH,
        )
    };
    if result == 0 {
        Err(io::Error::last_os_error())
    } else {
        Ok(())
    }
}

#[cfg(not(windows))]
fn replace_file(from: &Path, to: &Path) -> io::Result<()> {
    fs::rename(from, to)
}
