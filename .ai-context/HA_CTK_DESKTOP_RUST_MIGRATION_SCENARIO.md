# Kịch bản chuyển HA_CTK_desktop sang Rust

**Trạng thái** Đề xuất triển khai, đối chiếu tĩnh với Git `ba13d99dc9af82f8e4481a0f79b50d661e2f2dae`. Chưa chạy app, build, đo giao diện hoặc kiểm thử dữ liệu thực.

**Phạm vi** Chuyển ứng dụng desktop lập thống kê thép. Duy trì khả năng mở hồ sơ cũ, xuất Excel và chuyển dữ liệu sang AutoCAD. `HA_CTK_lisp` và `HA_CONFIG` là các app liên quan dùng để đối chứng. Thay đổi các app này cần được duyệt riêng.

**Tiền lệ** HA_CONFIG đã dùng Rust với `eframe` và tùy biến giao diện. Mức tương đồng 95% đã được Đại ca xác nhận cho riêng HA_CONFIG. Kịch bản CTK mượn cách lập hồ sơ dữ liệu, chụp chuẩn và chạy song song từ dự án đó. [Kịch bản HA_CONFIG](HA_CONFIG_RUST_MIGRATION_SCENARIO.md) · [Cargo.toml](../HA_CONFIG/Cargo.toml) · [Quyết định dự án](DECISIONS.md)

**Nhãn** **VERIFIED** là sự kiện đọc được từ mã hoặc tệp. **PROPOSAL** là phương án đề xuất. **ASSUMPTION** là giả định hoặc điểm cần kiểm bằng app và dữ liệu thực.

## 1. Hiện trạng và đường đi dữ liệu

- **VERIFIED** Bản hiện tại là Windows EXE, đích `net48`, dùng WPF và Windows Forms. `HA_Bootstrap.Main` ghi log rồi gọi `ctk_2024.Application.Main`. Bootstrap đọc `HA_Strings.tsv` cạnh EXE và đổi một số đường dẫn cũ. [Project C#](../archive/HA_CTK_desktop/CTK.resolved.analysis.csproj#L1) · [Bootstrap](../archive/HA_CTK_desktop/HA_Bootstrap.cs#L7)
- **VERIFIED** Form chính `HA CTK` khai báo 550 × 670 DIP, mở giữa màn hình, khung riêng trong suốt. DIP là đơn vị dùng để giữ kích thước logic khi Windows đổi DPI. Form có menu, vùng cấu kiện, vùng nhập thống kê và danh sách dòng cuộn. [Form chính](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml#L2)
- **VERIFIED** Form có thêm, sửa, xóa và di chuyển cấu kiện hoặc dòng thống kê. Chọn dạng thép mở form riêng. Menu mở dầm đơn giản, cài đặt, xuất Excel, Max Size và Mini Size. Trạng thái luôn nổi thay đổi khi mở một số hộp thoại. [Form chính](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml#L73) · [Handler](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml.cs#L964)
- **VERIFIED** Phím menu gồm Ctrl+N/O/S/Shift+S/I/E. Enter xử lý thêm hoặc sửa thống kê theo lựa chọn. Escape bỏ chọn trong danh sách. Delete và phím lên/xuống có handler tại vùng cuộn. Hành vi từng phím khi ô nhập có focus cần chụp hoặc ghi lại. [Handler phím](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml.cs#L1647)
- **VERIFIED** `BtnHoanThanh_Click` rỗng trong bản source này. Nút CAD lấy nhanh chiều dài được ẩn bằng `Collapsed`, handler cũng rỗng. Các thư viện AutoCAD vẫn được tham chiếu trong project. Chưa đủ căn cứ để kết luận mọi đường gọi AutoCAD đều không hoạt động. [Handler Hoàn thành](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml.cs#L903) · [Nút CAD](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml#L233) · [Handler CAD](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml.cs#L1623) · [Tham chiếu DLL](../archive/HA_CTK_desktop/CTK.resolved.analysis.csproj#L430)

```text
HA_Config.txt ──> thiết lập chung gắn với thống kê
config_setting.txt <──> tùy chọn CTK và tính nhanh
.tk5 ──> nhập VB Random ──> tài liệu CTK <──> .tk6
                                │
                                ├──> mẫu CTK_2024.xlsx + ảnh dạng thép ──> XLSX
                                └──> CTK Export.txt ──> plugin AutoCAD ──> DWG
.tk6 ──────────────────────────────────────────> plugin AutoCAD ──> DWG
```

## 2. Bối cảnh dữ liệu và hợp đồng tương thích

Các luồng sau có nguồn xác định trong repo. Một số tên tệp được đối chiếu qua bảng chuỗi. Mẫu workbook đã kiểm trực tiếp, còn `.tk5`, `.tk6` và kết quả chạy phải thu ở pha 0. Git tại mốc khảo sát không chứa tệp có đuôi `.tk5` hay `.tk6`.

| Dữ liệu | Hiện trạng có bằng chứng | Tiêu chí tương thích |
| --- | --- | --- |
| Hồ sơ `.tk6` | Open/Save dùng bộ lọc `.tk6`, xác nhận từ offset 3938. `CTK_Save_File_Ex` duyệt từ 1 đến `TK_Num`, ghi một bản ghi mỗi dòng. Reader nhận BOM và bỏ dòng rỗng. [Handler tệp](../archive/HA_CTK_desktop/ecgmOxHwE3I4aEbZ3Vp/oUUAyJHrZgwPovFONgH.cs#L33) · [Reader/writer](../archive/HA_CTK_desktop/kcs_common/clsCTK.cs#L912) · [Bảng chuỗi](../archive/HA_CTK_desktop/HA_Strings.tsv) | Mở hồ sơ tiếng Việt và lưu lại được cả hai chiều. Giữ tên, thứ tự dòng, tất cả trường và quan hệ cấu kiện. Ghi UTF-8 theo chuẩn chạy WPF. **ASSUMPTION** BOM và CRLF của bản thực tế cần khóa bằng mẫu byte. |
| Nhập cũ `.tk5` | Nhãn menu ghi `.ctk5`, nhưng bộ lọc thật ở offset 4296 là `.tk5`. Reader dùng VB `FileOpen(..., OpenMode.Random, ..., Strings.Len(record))`, `FileGet` và tên `VBFixedString(50)`. Handler đặt `xData` rỗng; không gán `J_L5` từ bản ghi nhập. [Menu](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml#L61) · [Struct cũ](../archive/HA_CTK_desktop/K9TBlY84ScViixGr0sh/A0rkBo8OFB7fHPOkTJs.cs#L15) · [Nhập cũ](../archive/HA_CTK_desktop/K9TBlY84ScViixGr0sh/A0rkBo8OFB7fHPOkTJs.cs#L386) | Thu tệp thật và đầu ra WPF với `J_L5` khác 0, tên có dấu và gần giới hạn 50. Đo kích thước bản ghi, encoding, đệm, dữ liệu đuôi và số có dấu. **ASSUMPTION** Không suy ra layout nhị phân chỉ từ struct C#. |
| `CTK Export.txt` | Export ghi cùng định dạng `.tk6` vào `C:\HA_TOOL\HA_CTK\CTK Export.txt`. Sau khi handler Save/Save As trả về, form gọi Export. Plugin `HA_CTK_IMPORT` đọc file bên cạnh DLL. `HA_CTK_MAIN` mở `.tk6` theo lựa chọn. [Bootstrap](../archive/HA_CTK_desktop/HA_Bootstrap.cs#L43) · [Save và Export](../archive/HA_CTK_desktop/ctk_2024/frmMain.xaml.cs#L920) · [Import CAD](../HA_CTK_lisp/CtkCommandHandlers.cs#L17) | Chạy cả `ITK` và `CTKK` trên DWG bản sao. Kiểm trường hợp Save As bị hủy, Save ít dữ liệu và lưu lỗi. Đóng băng thứ tự side effect sau đối chứng. Bản thử dùng thư mục riêng. |
| `HA_Config.txt` dùng chung | Desktop đổi đường dẫn cũ sang `C:\HA_TOOL\HA_CONFIG\HA_Config.txt`. Loader chính đọc dòng đầu, áp nhóm và dùng mặc định khi thiếu hoặc lỗi. Bảng rename ghi bốn nhóm liên quan. Writer CTK có 28 + 43 + 1 + 2 tag theo đối chiếu trước. HA_CONFIG quản lý 77 khóa. [Bootstrap](../archive/HA_CTK_desktop/HA_Bootstrap.cs#L32) · [Loader CTK](../archive/HA_CTK_desktop/ctk_2024/Helper_KCSConfig.cs#L18) · [Dấu vết config](RENAME_MAP_CONFIG_IO.md) · [Schema HA_CONFIG](../HA_CONFIG/src/schema.rs) | Lập ánh xạ tên khóa thực, mặc định và tiêu thụ theo tính năng. Xác minh caller của writer trước khi port. **PROPOSAL** Khởi đầu bằng đọc tương thích. Việc ghi config dùng chung cần chứng minh bảo toàn các khóa ngoài phạm vi CTK. |
| `config_setting.txt` riêng | Đường dẫn suy từ offset 10418, 2454, 12688 và phép đổi của bootstrap là `%LOCALAPPDATA%\HA_CTK\Config\CTK\config_setting.txt`. Tám dòng theo vị trí gồm bốn boolean, hai decimal, hai boolean. File thiếu hoặc lỗi đọc dùng mặc định. Form Cài đặt và Tính nhanh có đường ghi riêng này. [Định vị](../archive/HA_CTK_desktop/hBsxTsy13Gw4wSdjQpo/Y4GB6uyeWMjSojHxl5x.cs#L22) · [Tạo thư mục](../archive/HA_CTK_desktop/ctk_2024/Helper_Func.cs#L51) · [Tám dòng](../archive/HA_CTK_desktop/ctk_common/clsSYS_TYPE.cs#L76) · [Cài đặt](../archive/HA_CTK_desktop/ctk_common/vSetting.xaml.cs#L277) | **ASSUMPTION** Xác nhận path thực trong log trước khi làm I/O. Đối chiếu decimal theo locale, BOM, thứ tự, defaults, trường hợp file ngắn và khả năng đọc lại giữa hai bản. |
| `CTK_2024.xlsx` và ảnh `T*.bmp` | Source mở `Excel.Application` qua COM, sao chép workbook mẫu, rồi ghi giá trị và chèn ảnh. Mẫu 14.192 byte, có sheet `CTK`, không có formula, defined name hoặc drawing sẵn. Cột C chứa ảnh theo loại. [Ghi workbook](../archive/HA_CTK_desktop/ecgmOxHwE3I4aEbZ3Vp/oUUAyJHrZgwPovFONgH.cs#L89) · [Excel COM](../archive/HA_CTK_desktop/kcs_common/clsFunc_Excel.cs#L242) · [Workbook mẫu](../archive/HA_CTK_desktop/Form/CTK_2024.xlsx) | So sheet, hàng, ô, ảnh neo, style, số định dạng, vùng in và giá trị tổng. Kiểm đối chiếu workbook đã xuất, vì cấu trúc khác workbook mẫu. |
| `HA_Strings.tsv` và tài nguyên WPF | Bootstrap đọc cặp offset và UTF-8 mã hóa Base64. Project copy `Form/**` và TSV cạnh EXE, đồng thời dùng resource WPF. Có cây ảnh chung `Resources/HA_CTK/`. [Bootstrap](../archive/HA_CTK_desktop/HA_Bootstrap.cs#L18) · [Project](../archive/HA_CTK_desktop/CTK.resolved.analysis.csproj#L446) · [Tài nguyên CTK](../Resources/HA_CTK/) | Tra cứu chính xác nhãn, đường dẫn, ảnh và giá trị mặc định được các luồng đang dùng. Xác định mục nào cần thay bằng hằng hoặc catalog trong Rust. Đối chiếu ảnh bằng hash và theo type ID trước khi chọn nguồn canonical. |

### Bản ghi `.tk6` và `CTK Export.txt`

Serializer ghi 17 khóa theo thứ tự sau. Dấu `$` ngăn trường. Dấu `:` đầu tiên phân cách khóa với giá trị. Reader desktop ghép lại dấu hai chấm còn lại trong giá trị. [Struct và serializer](../archive/HA_CTK_desktop/kcs_common/clsCTK.cs#L12) · [Reader plugin](../HA_CTK_lisp/ThongKeInfo.cs#L94)

```text
A_Symbol B_Name C_Type D_Fi E_SL F_L1 G_L2 H_L3 I_L4
J_L5 K_L6 L_L7 M_M N_R P_D Q_H xData
```

| Trường | Vai trò và kiểm thử |
| --- | --- |
| `A_Symbol`, `B_Name` | `1` mở nhóm cấu kiện. `2` là dòng thép. Tên là tên cấu kiện hoặc số hiệu thép theo loại dòng. Số cấu kiện ở `E_SL` của dòng mở nhóm. Kiểm dòng lạc nhóm, tên trùng và tên tiếng Việt. |
| `C_Type`, `D_Fi`, `E_SL` | Mã dạng, đường kính và số lượng. Ghi đúng giá trị integer kể cả mã đặc biệt được xác nhận. Kiểm số lượng cấu kiện khác 1, để phát hiện nhân hai lần. |
| `F_L1` đến `L_L7`, `M_M`, `N_R`, `P_D`, `Q_H` | Kích thước L1–L7, M, R, D, H. Mỗi dạng cần bảng trường hiện, kiểm giá trị bắt buộc, giá trị 0 và phép chuẩn hóa. Không lấy thứ tự tên trường để suy đơn vị. |
| `xData` | Chuỗi bổ sung có thể rỗng. Plugin dùng nó làm tên block cho một số dòng type -1/0. Giữ nội dung dấu hai chấm và kiểm riêng dấu `$`, xuống dòng, khoảng trắng. [Dùng xData trong CAD](../HA_CTK_lisp/CtkBlockDrawing.cs#L37) |

**VERIFIED** Reader desktop bỏ qua khóa lạ và bắt lỗi chuyển kiểu bên trong dòng. Một phần giá trị có thể đã được gán tại thời điểm lỗi. Reader CAD phân tách tại dấu hai chấm đầu và có xử lý lỗi riêng. **PROPOSAL** Dùng bộ đối chứng để chốt quy tắc thiếu, trùng, lạ và lỗi. Báo dòng lỗi trước khi thay tài liệu đang mở nếu thay đổi này được duyệt. [Reader desktop](../archive/HA_CTK_desktop/kcs_common/clsCTK.cs#L68) · [Đọc lỗi trong CAD](../HA_CTK_lisp/CtkCommandHandlers.cs#L44)

### Đại lượng tính và workbook

- Tách chiều dài gia công, chiều dài để dựng hình, tổng chiều dài và khối lượng. `Get_SicmaL`, bộ tính desktop và plugin có thể phục vụ các mục đích khác nhau. Plugin ghi rõ khác biệt ở các type 15, 32, 35, 40, 66 và 67. Đây là danh sách ca cần đối chiếu, không tự áp công thức plugin vào desktop. [Tính chiều dài desktop](../archive/HA_CTK_desktop/kcs_common/clsCTK.cs#L126) · [Công thức plugin](../HA_CTK_lisp/ThongKeInfo.cs#L26)
- Export Excel khởi đầu ở hàng 2. Cột A chứa nội dung cấu kiện. Dòng thép ghi B là số hiệu, C là ảnh, D là đường kính. E–K là L1–L7. L–O lần lượt là M, H, D, R. P–T lần lượt là chiều dài tính, số thanh, tổng số thanh, tổng chiều dài và khối lượng. Source để trống kích thước bằng 0. [Ánh xạ cột và công thức](../archive/HA_CTK_desktop/ecgmOxHwE3I4aEbZ3Vp/oUUAyJHrZgwPovFONgH.cs#L150) · [Offset cột](../archive/HA_CTK_desktop/HA_Strings.tsv)
- Export chuẩn hóa nhiều trường qua tham chiếu trước khi ghi, rồi gán lại vào `TK_List`. Ca kiểm phải ghi snapshot trước và sau export. **ASSUMPTION** Tác động đến hồ sơ trên màn hình hoặc lần Save kế tiếp cần kiểm runtime. [Chuẩn hóa khi export](../archive/HA_CTK_desktop/ecgmOxHwE3I4aEbZ3Vp/oUUAyJHrZgwPovFONgH.cs#L109)
- Excel dùng độ dài bộ tính nhân số cấu kiện và số thanh, rồi chia 1.000 để xuất tổng chiều dài. Khối lượng lấy từ đường kính và hệ số hiện hành trong source. Khóa đơn vị, giới hạn và số lẻ bằng bảng đối chứng, gồm giá trị sát biên làm tròn. [Tổng chiều dài và khối lượng](../archive/HA_CTK_desktop/ecgmOxHwE3I4aEbZ3Vp/oUUAyJHrZgwPovFONgH.cs#L172)
- Hash SHA-256 của mẫu hiện tại là `8072097519cf6e8f3b4a5a8f89ce8c57f3517a2ba847bb820ebbeea5dd6a73b7`. Dùng hash này để xác định template tại thời điểm khảo sát. [Workbook mẫu](../archive/HA_CTK_desktop/Form/CTK_2024.xlsx)

## 3. Kiến trúc chuyển đổi đề xuất

**PROPOSAL** Dùng Rust native Windows và thử `eframe/egui` trước vì HA_CONFIG đã dùng hướng này. CTK cần thử thêm bảng nhiều dòng, ảnh dạng thép và cửa sổ phụ. Tách phép tính và dữ liệu khỏi GUI để có thể đối chiếu độc lập. Hướng kết nối mặc định với CAD là hợp đồng tệp đã tồn tại.

| Hướng | Ưu điểm và điều kiện chọn |
| --- | --- |
| **Rust + eframe/egui tùy biến** | Tận dụng cách xử lý khung, icon và theme ở HA_CONFIG. Thử bảng cuộn, IME tiếng Việt, vùng focus, DPI và hộp thoại phụ trước khi chốt. |
| Rust + GUI khác hoặc Win32 tùy biến | Phương án dự phòng nếu bảng hoặc hành vi cửa sổ trong prototype không đạt. Đo cùng bộ ảnh và thao tác để so chi phí dựng form. |
| Lõi Rust + WPF làm vỏ trong giai đoạn chuyển | Có thể đối chiếu lõi trước khi thay GUI. Cần quản lý ABI và hai runtime. Chỉ dùng nếu cổng GUI khiến lịch chuyển cần tách đợt. |

API egui có chế độ khung trong suốt và hỗ trợ nhiều viewport trên eframe native. Điều này chỉ xác nhận khả năng API. Prototype cần kiểm cụ thể trên Windows mục tiêu. [ViewportBuilder](https://docs.rs/egui/latest/egui/viewport/struct.ViewportBuilder.html) · [Viewport egui](https://github.com/emilk/egui/blob/main/crates/egui/src/viewport.rs)

### Phân ranh mã Rust

Các module dùng chung một mô hình tài liệu. Mỗi codec và đầu xuất có bộ đối chứng riêng để khoanh vùng sai khác.

| Thành phần đề xuất | Trách nhiệm |
| --- | --- |
| `domain/document`, `domain/shape` | Tài liệu có nhóm cấu kiện, dòng thống kê, thứ tự và catalog dạng thép. Giữ lớp chuyển giữa danh sách dòng cũ và cấu trúc nội bộ. |
| `domain/calc` | Chuẩn hóa và kiểm giá trị dạng thép, tính nhanh số thanh, dầm đơn giản, chiều dài, khối lượng. Mỗi phép tính trả lỗi rõ ràng và chạy độc lập với UI. |
| `formats/tk6`, `formats/tk5` | Codec văn bản chính và reader nhị phân cũ. Giữ logic BOM, ký tự và dòng riêng khỏi tầng lưu. |
| `settings` | Reader config chung, reader/writer config riêng, mặc định và đường dẫn ở một chỗ. Đối chiếu cả vùng không hiện trên form Cài đặt. |
| `export/excel`, `export/cad` | Dùng cùng snapshot tài liệu đã kiểm. Workbook qua adapter riêng. Export CAD dùng serializer `.tk6` và đường dẫn đúng theo bản chạy. |
| `app`, `ui`, `assets` | Trạng thái dự án, tệp đang mở, lựa chọn, focus, cuộn, modal, hotkey và xử lý thao tác. Catalog nối type ID với ảnh, trường và nhãn. |
| `platform/windows` | Hộp thoại tệp, thay file, đường dẫn hệ điều hành và tích hợp COM nếu được duyệt. Đo xử lý lỗi Windows thật với file bị khóa và quyền hạn. |

**PROPOSAL** Giữ một chương trình Rust, với các module trên theo vai trò. Tách crate khi có nhu cầu tái sử dụng đã chứng minh. Giữ tính toán khi chưa chốt thay đổi: phép cộng có kiểm tràn, quy tắc VB `Val`, chuyển đổi số và làm tròn tại đúng bước. Với Export, tạo hết dữ liệu trước khi ghi. Thay tệp bằng bản tạm cùng thư mục và kiểm hành vi khi file bị khóa. Quyết định riêng về cạnh tranh ghi và vị trí lưu bản thử.

### Excel và AutoCAD

- Excel có hai hướng cần đối chiếu. **PROPOSAL** Trước tiên thử tái tạo mẫu bằng Rust để giảm phụ thuộc Excel cài sẵn. `rust_xlsxwriter` tạo workbook mới. Nếu bắt buộc sửa nguyên template, đánh giá sửa OOXML có kiểm soát hoặc adapter COM gọi Excel. `calamine` dùng để trích ô đối chiếu. Cổng Excel yêu cầu file mở bình thường, có đúng hình và đúng bảng in. [rust_xlsxwriter](https://rustxlsxwriter.github.io/index.html) · [calamine](https://docs.rs/calamine/latest/calamine/)
- AutoCAD tiếp tục qua file và plugin đang chạy trong AutoCAD. Để nghiệm thu, dùng `ITK` với Export và `CTKK` với `.tk6`. So block, điểm chèn, layer, style, attribute, số lượng và tổng khối lượng. `HA_STYLE.dwg` runtime do plugin mở từ thư mục HA_CONFIG. Thử bản sao DWG và ghi vị trí style thực khi chạy. [Lệnh LISP](../HA_CTK_lisp/HA_CTK.lsp#L17) · [Mở style DWG](../HA_CTK_lisp/CtkBlockDrawing.cs#L23)
- Nếu kiểm thực tế tìm ra tính năng desktop đang gọi Managed .NET, ghi lại hành vi và phiên bản AutoCAD. Xem xét adapter trong AutoCAD hoặc ObjectARX C++ trước khi chọn ranh giới. Rust GUI không cần trực tiếp mang theo bản DLL Managed .NET cũ nếu cổng nghiệm thu xác nhận toàn bộ tính năng qua file. [Các API AutoCAD](https://help.autodesk.com/cloudhelp/2025/ENU/AutoCAD-Customization/files/GUID-D54B0935-1638-4F97-8B37-1EC3635A1E71.htm) · [ObjectARX](https://help.autodesk.com/cloudhelp/2025/ENU/AutoCAD-Customization/files/GUID-3FF72BD0-9863-4739-8A45-B14AF1B67B06.htm)

## 4. Pha triển khai và đầu ra nghiệm thu

Bắt đầu bằng một bộ đối chứng đủ cho nghiệp vụ, dữ liệu và giao diện. Mỗi pha kết thúc bằng một kiểm thử có đầu vào, đầu ra và phiên bản rõ ràng. Điểm giao diện chỉ có giá trị sau khi duyệt tiêu chí và ảnh chuẩn.

| Pha | Công việc và đầu ra | Cổng nghiệm thu |
| --- | --- | --- |
| 0. Chụp chuẩn WPF | Ghi hash EXE, source và assets; Windows, DPI, locale, Excel, AutoCAD và plugin. Thu hồ sơ công việc đã khử thông tin, ảnh các form, log đường dẫn, Excel mẫu và DWG kết quả. Lập danh sách chức năng đang dùng. | Xác định được bản đang làm chuẩn. Có tệp `.tk5` thật, `.tk6` thật, hai cấu hình và đầu ra Export. Chốt hành vi còn mơ hồ tại Save và Import. |
| 1. Thử GUI và tính khả thi | Dựng một cụm đại diện gồm khung, danh sách cuộn, ô tiếng Việt, ảnh dạng thép và một hộp thoại. Thử Max/Mini, chọn nhiều dòng, hotkey, focus, cửa sổ phụ và DPI. | So ảnh và thao tác với WPF. Chốt GUI trước khi dựng toàn bộ các màn hình. |
| 2. Lõi dữ liệu và tính toán | Dựng codec `.tk6`, reader `.tk5`, mô hình tài liệu, cấu hình và bộ tính. Đối chiếu với WPF theo dữ liệu từng dòng và biểu thức. Kiểm đọc lỗi, giới hạn kích thước và tràn số. | WPF → Rust → WPF giữ dữ liệu. Mỗi mã dạng đang dùng có ca kiểm. Toàn bộ chênh lệch định dạng và kết quả được giải thích hoặc sửa. |
| 3. Nối form và hành vi file | Dựng form chính, chọn dạng, tính nhanh, dầm, cài đặt, tiến độ. Nối thao tác chỉnh dữ liệu và Save/Open/Import/Export. | Chạy từ tình huống mở hồ sơ đến chỉnh sửa và lưu. So chọn, cuộn, focus, hotkey, cảnh báo và hành vi hủy. |
| 4. Đối chứng Excel và CAD | Xuất workbook từ cùng hồ sơ. Chạy ITK/CTKK trên DWG bản sao với plugin đang dùng. So worksheet, kết quả tính, block và layer. | Workbook mở không cần sửa chữa. Các bảng CAD khớp tiêu chí đã chốt. Thử lỗi đường dẫn, thiếu workbook/ảnh/DWG và file bị khóa. |
| 5. Phát hành thử và thay thế | Đóng gói Windows, kiểm trên máy thuộc phạm vi hỗ trợ, chạy song song. Lập manifest tệp, hash, cách quay lui và ghi kết quả nghiệm thu. | Đại ca duyệt kết quả thực tế. Xác nhận tên EXE so sánh, tài nguyên và thư mục phát hành trước khi thay bản chính. |

### Ma trận kiểm thử nên khóa ở pha 0

- **Ảnh và thao tác UI** Chụp form thường, Max/Mini, danh sách rỗng/dài, menu, focus, chọn dạng, Tính nhanh, dầm, Cài đặt, tiến độ và hộp thoại lỗi. So tại DPI 100%, 125%, 150% và 200% dự kiến. Xác nhận chữ tiếng Việt, clipboard, IME, điều hướng bàn phím, hiển thị ảnh đúng mã và cuộn đến dòng đang chọn.
- **Đo ảnh** **PROPOSAL** Dùng PNG cùng môi trường, vùng so sánh định trước, SSIM từng form hoặc vùng quan trọng, kèm ảnh chồng và sai khác. Bảng dữ liệu, nhãn, ảnh dạng, focus và khả năng thao tác có tiêu chí cứng riêng. **ASSUMPTION** Chưa có ngưỡng CTK được duyệt. Có thể lấy 95% làm mốc bàn ở pha 0.
- **Dữ liệu và phép tính** Lập fixture có hai cấu kiện trở lên, số cấu kiện khác 1, mã dạng thường, cung/tròn, type đặc biệt, `xData`, tiếng Việt và số sát biên. Ghi bản ghi gốc, bản ghi sau lưu, biểu thức, chiều dài, tổng số thanh và khối lượng theo cả hai bản.
- **Bảo toàn dữ liệu** Kiểm thiếu tệp, file hỏng, BOM, duplicate, khóa lạ, thiếu trường và dấu phân cách. Kiểm lỗi ghi, hủy hộp thoại, file chỉ đọc và file bị khóa. Sau lỗi, đọc lại bản đang dùng và so hash. Kiểm việc ghi tệp tạm không xuất hiện ở đích giữa chừng.
- **Excel và CAD** Nghiệm thu đầu ra trên cùng hồ sơ. Với XLSX, so bảng ô A–T, giá trị số, ảnh, định dạng và vùng in. Với DWG, ghi tọa độ, đơn vị, style, layer, block, attribute, số dòng và tổng. Đối chiếu lại sau khi lưu, đóng và mở DWG.
- **Tương thích phân phối** Đo thời gian mở tài liệu lớn, thời gian xuất, độ mượt cuộn và bộ nhớ so cùng WPF. Kiểm nền tảng, phiên bản Excel và AutoCAD đã duyệt. Để tránh lỗi do kiến trúc host, ghi rõ phiên bản plugin, .NET và AutoCAD của từng ca.

## 5. Tài nguyên, chạy song song và quay lui

- Protocol đặt nguồn tài nguyên canonical tại `F:\HA TOOLS\Resources`, tương ứng `Resources/` trong Git. Workbook hiện ở `HA_CTK_desktop/Form/`. `T*.bmp` hiện có cả trong `Form/Resources/` và `Resources/HA_CTK/RebarTypes/`. Chốt bảng type → ảnh, hash và nguồn từng file trước khi chỉnh hoặc đóng gói. [Protocol](PROTOCOL.md) · [Ảnh Form](../archive/HA_CTK_desktop/Form/Resources/) · [Ảnh chung](../Resources/HA_CTK/RebarTypes/)
- Đích CTK hiện hành là `C:\HA_TOOL\HA_CTK`, chung với plugin CTK. Bản thử nên nằm ở vị trí riêng. Thử xuất CAD cần bộ DLL/LSP trên môi trường thử hoặc thư mục thử do người thực hiện kiểm soát. Lập manifest tránh ghi đè `CTK Export.txt`, DLL/LSP, config và dữ liệu ngoài phạm vi. [Đích CTK](PROTOCOL.md) · [Project plugin](../HA_CTK_lisp/HA_CTK_lisp.csproj#L61)
- Trước thay bản chính, ghi hash và lưu bộ WPF chạy được gồm EXE, DLL cần thiết, `Form/` và `HA_Strings.tsv`. Xác minh bản WPF mở được tệp do Rust sinh trước khi phát hành. Khi quay lui, giữ bản hồ sơ người dùng mới nhất, trả lại bộ EXE/tài nguyên đã xác minh và thử lại Open, Excel, ITK. Khôi phục config từ bản sao chỉ khi cần và sau khi giữ bản hiện hành.
- Ca quay lui cần có bước kiểm tránh nhầm bản chạy. Log hoặc manifest ghi đường dẫn EXE, hash workbook, đường dẫn config, thư mục Export và phiên bản plugin.

## 6. Rủi ro và quyết định còn mở

Rủi ro lớn nhất là khác công thức và dữ liệu cũ dù giao diện trông đúng. DLL AutoCAD, workbook, định dạng VB và hành vi WPF phải có bằng chứng chạy trước khi thay bản chính.

| Điểm mở | Quyết định hoặc bằng chứng cần có |
| --- | --- |
| Chuẩn WPF và phạm vi tính năng đang dùng | Chọn bản đã chạy, rồi kiểm các nút ẩn hoặc handler rỗng. Tách yêu cầu sửa lỗi khỏi tiêu chí đối chiếu. |
| Quy tắc `.tk5` và tên bộ lọc | Xác nhận phần mở rộng thực, encoding và trường `J_L5` bằng mẫu gốc. Chốt tên hiển thị sau đối chứng. |
| Khác biệt WPF khi Save/Save As, lỗi parser và ghi đè | Ghi tình huống thực tế. Chốt thời điểm tự Export, có chấp nhận bản ghi lỗi một phần và cách báo lỗi. |
| Tính toán và làm tròn | Lập bảng theo dạng, cùng input và đơn vị. Xác nhận bên nào là chuẩn cho chiều dài gia công, chiều dài vẽ và khối lượng. |
| Template Excel | Chốt yêu cầu không cần Excel, yêu cầu giữ nguyên mẫu in và cách xử lý các file kẹt khóa. |
| Tỉ lệ giống UI và môi trường | Đại ca duyệt mốc ảnh, DPI, hành vi nhập và trạng thái bắt buộc của CTK. Chốt Windows, kiến trúc CPU và dải bản AutoCAD khi cần tích hợp. |
| Triển khai và rollback | Chốt tên bản so sánh, nơi đặt tài nguyên và thời điểm thay `HA_CTK.exe`. Duyệt mọi thay đổi tới plugin hoặc config dùng chung riêng. |

**Ràng buộc từ lần cleanup trước** Bỏ delegate và gộp type từng làm lệch metadata token, gây lỗi khởi động, rồi đã revert. Dùng bản Windows đang hoạt động làm chuẩn hành vi. Xác minh entry point và các đường phụ thuộc động trước khi phân loại code cũ theo tính năng. [Thiết kế và lần dừng cleanup](../docs/superpowers/specs/2026-11-25-ha-ctk-desktop-merge-rename-design.md#stop-decision-2026-11-25) · [Dấu vết API CAD](RENAME_MAP_DESKTOP_AUTOCAD.md)
