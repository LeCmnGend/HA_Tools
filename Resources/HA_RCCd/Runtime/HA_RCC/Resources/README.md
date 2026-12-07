# Resources/ — Ghi chú tài nguyên HA RCC

- Thư mục này hiện **trống** (chưa có file tài nguyên thật). File sẽ thêm ở các đợt sau:
  - `language.klf` — klf riêng domain RCC, do **P1-07** viết. **KHÔNG bê 399 key RCB** (r-01 §3.2, r-24 §1: 400 dòng = 399 key duy nhất); phạm vi key chốt tên cuối trong Phase 1 theo r-38 (phác thảo); 9 lỗi klf RCB phải sửa trước khi reuse (DESIGN §5). Không hardcode đường dẫn tuyệt đối `D:\Dropbox\…` (r-01 §4).
  - `frmMain.ico` — icon app, placeholder, chờ **P1-01 Đợt 1.5** (sau khi Q-01 chốt). Nguồn ảnh/icon lấy từ RCB theo R-24 (đối chiếu trực tiếp file gốc, không bịa tên).
  - `*.png` / `*.bmp` — ảnh nhúng (nếu có): nguồn từ RCB theo R-24, chỉ lấy đúng ảnh form RCC dùng, ghi rõ nguồn từng file khi thêm.
  - `Original/` — resource form gốc làm đối chiếu, **không biên dịch vào app**, không đóng vào zip deliverable (r-26 §2, DESIGN §9).
- Trong `HA_RCC.csproj`, các mục `ApplicationIcon` / `EmbeddedResource frmMain.ico` / `Content language.klf` đang **comment out (HOLD)** cho tới khi file thật tồn tại — include tường minh file chưa có sẽ làm hỏng build.
