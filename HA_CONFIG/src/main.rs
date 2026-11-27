#![cfg_attr(target_os = "windows", windows_subsystem = "windows")]

mod ui;

use std::path::PathBuf;
use std::sync::Arc;

use eframe::egui;

mod config;
mod schema;

const APP_TITLE: &str = "HA CONFIG";

fn main() -> eframe::Result {
    let config_path = config_path().unwrap_or_else(|error| {
        eprintln!("{error}");
        std::process::exit(2);
    });

    let icon = ui::window_icon();
    let options = eframe::NativeOptions {
        viewport: egui::ViewportBuilder::default()
            .with_title(APP_TITLE)
            .with_inner_size(ui::WINDOW_SIZE)
            .with_resizable(false)
            .with_decorations(false)
            .with_transparent(true)
            .with_icon(Arc::new(icon)),
        centered: true,
        ..Default::default()
    };

    eframe::run_native(
        "HA_CONFIG",
        options,
        Box::new(move |cc| Ok(Box::new(ui::ConfigApp::new(cc, config_path)))),
    )
}

fn config_path() -> std::io::Result<PathBuf> {
    let mut args = std::env::args_os().skip(1);
    while let Some(arg) = args.next() {
        if arg == "--config" {
            return args.next().map(PathBuf::from).ok_or_else(|| {
                std::io::Error::new(std::io::ErrorKind::InvalidInput, "--config requires a path")
            });
        }
    }
    if let Some(path) = std::env::var_os("HA_CONFIG_FILE").filter(|path| !path.is_empty()) {
        return Ok(PathBuf::from(path));
    }
    Ok(std::env::current_exe()?.with_file_name("HA_Config.txt"))
}
