use std::{env, fs, path::PathBuf, process::Command};

fn main() {
    if env::var("CARGO_CFG_TARGET_OS").as_deref() != Ok("windows") {
        return;
    }

    let project = PathBuf::from(env::var_os("CARGO_MANIFEST_DIR").expect("missing project path"));
    let icon = project.join("../Resources/HA_STK/Logo/HA_STK.ico");
    let output = PathBuf::from(env::var_os("OUT_DIR").expect("missing build output path"));
    let resource_script = output.join("ha_stk_icon.rc");
    let resource = output.join("ha_stk_icon.res");
    println!("cargo:rerun-if-changed={}", icon.display());

    let icon_path = icon.canonicalize().expect("missing HA STK icon");
    let icon_path = icon_path.to_string_lossy();
    let icon_path = icon_path.strip_prefix(r"\\?\").unwrap_or(&icon_path);
    let escaped_path = icon_path.replace('\\', "\\\\");
    fs::write(&resource_script, format!("1 ICON \"{escaped_path}\"\n"))
        .expect("cannot write icon resource script");

    let status = Command::new("rc.exe")
        .arg("/nologo")
        .arg(format!("/fo{}", resource.display()))
        .arg(&resource_script)
        .status()
        .expect("cannot start Windows resource compiler rc.exe");
    assert!(
        status.success(),
        "Windows resource compiler failed: {status}"
    );
    println!("cargo:rustc-link-arg-bin=ha_stk={}", resource.display());
}
