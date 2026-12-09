// Embed the EQL 2026 application icon into the Windows executable (Explorer / taskbar icon).
fn main() {
    println!("cargo:rerun-if-changed=../Resources/HA_EQL/Assets/embedded/assets/logo/icon_eql_2026.ico");
    if std::env::var("CARGO_CFG_TARGET_OS").as_deref() == Ok("windows") {
        let mut res = winresource::WindowsResource::new();
        res.set_icon("../Resources/HA_EQL/Assets/embedded/assets/logo/icon_eql_2026.ico");
        res.set("ProductName", "HA EQL");
        res.set("FileDescription", "HA EQL");
        res.compile().expect("failed to embed Windows icon resource");
    }
}
