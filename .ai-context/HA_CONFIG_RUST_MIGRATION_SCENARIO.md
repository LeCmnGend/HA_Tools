# Kịch bản chuyển HA_CONFIG sang Rust

Trạng thái **đề xuất để duyệt**. Các chi tiết hiện trạng bên dưới được đối chiếu với source và tài nguyên hiện có. Mốc giao diện **≥95%** là yêu cầu nghiệm thu. Kết quả chỉ được xác nhận sau khi so sánh ảnh chụp hai bản đang chạy bằng quy trình đã chốt.

## 1. Mục tiêu và phạm vi

| Nhãn | Nội dung |
| --- | --- |
| USER_DECISION | Chuyển toàn bộ HA_CONFIG sang Rust, gồm cửa sổ, trạng thái form, quy tắc nhập liệu và luồng đọc/ghi. |
| USER_DECISION | Giữ định dạng và khả năng tương thích của config TXT hiện có. Không đổi schema, đổi tên khóa hoặc chuyển đổi dữ liệu. |
| USER_DECISION | Giữ giao diện WPF giống tối thiểu 95%. Giao diện mặc định của egui không đáp ứng yêu cầu thiết kế. |
| PROPOSAL | Dùng egui/eframe, dựng lại giao diện bằng Rust với style và phần vẽ riêng. Gói logo và ảnh UI bên trong EXE nếu thử nghiệm đóng gói xác nhận phù hợp. |
| ASSUMPTION | Windows là nền tảng ban đầu, theo app gốc. Phiên bản Windows, kiến trúc CPU và môi trường phân phối tối thiểu còn cần chốt. |

Lý do chọn Rust là để UI và xử lý config cùng nằm trong một ứng dụng Windows, bỏ phụ thuộc runtime .NET/WPF của HA_CONFIG. Source hiện khai báo ba đích `net10.0-windows`, `net8.0-windows`, `net48`, dùng WPF và chọn tường minh ba file C# cùng các trang/dictionary XAML. Code đọc được xử lý UI và cấu hình bằng API hệ thống tệp, không thấy lời gọi API AutoCAD trong các entry point này. Chưa có số liệu đối chiếu kích thước EXE, tốc độ khởi động hoặc mức tiêu thụ bộ nhớ. [HA_CONFIG.csproj](../archive/HA_CONFIG/HA_CONFIG.csproj#L1) · [App.xaml.cs](../archive/HA_CONFIG/App.xaml.cs#L9) · [MainWindow.xaml.cs](../archive/HA_CONFIG/MainWindow.xaml.cs#L18)

Ngoài phạm vi gồm thiết kế lại màn hình, thêm luồng đăng nhập/đồng bộ, thay logic của các app đọc config, cần có AutoCAD để mở form, tự sửa dữ liệu cũ hoặc ghi giá trị mặc định đè lên config của người dùng. WPF được giữ làm chuẩn so sánh và đường quay lại cho đến khi bản Rust được duyệt.

## 2. Hiện trạng giao diện và luồng làm việc

- Cửa sổ tên `HA_CONFIG`, rộng **540 đơn vị độc lập DPI của WPF** (540 px ở 100%), chiều cao theo nội dung, mở giữa màn hình, không viền hệ thống, nền cửa sổ trong suốt. Panel trắng cách mép 5 đơn vị, viền xanh dày 1, bo góc 5, bóng mờ với `BlurRadius=8` và `ShadowDepth=2`. Header cao 26, màu `#31833C`, chữ trắng “Thiết lập chung”, logo HA cao 18, nút × 20×20 và kéo cửa sổ bằng chuột trái trên header. Vùng nội dung có padding 10. Hàng chân form cao 80, chứa hai nút căn giữa cao 42, padding 5, icon cao 16. [MainWindow.xaml](../archive/HA_CONFIG/MainWindow.xaml#L2) · [MainWindow.xaml.cs](../archive/HA_CONFIG/MainWindow.xaml.cs#L72)
- Form có sáu nhóm theo đúng nhãn và thứ tự trong bảng mục 5. Hai nhóm “Cấu tạo” và “Kích thước lớp bê tông lót móng” nằm cạnh nhau. TextBox thường rộng 60, riêng Fi dùng cột co giãn. Giá trị đặt sẵn trong XAML được thay bằng dữ liệu lúc mở thành công. [MainWindow.xaml](../archive/HA_CONFIG/MainWindow.xaml#L38) · [MainWindow.xaml.cs](../archive/HA_CONFIG/MainWindow.xaml.cs#L41)
- Theme đặt TextBox cao tối thiểu 24, viền dày 1, bo 3, margin `5,2.5,0,2.5`, padding khai báo `5,0,5,0`, căn trái và giữa theo chiều dọc. Chữ thường dùng `#212121`. Hover viền TextBox tham chiếu xanh `#388E3C` trong dictionary, khác xanh header `#31833C`. Radio dùng vòng 16, chấm 12, hiệu ứng lan khi nhấp dài 0,7 giây. Checkbox vuông 16, bo 3. Radio và checkbox dùng `#0D6EFD` cho trạng thái chọn/hover theo template. GroupBox có margin dưới 5 và padding `10,10,5,5`. Các file đọc được không chốt font cụ thể, kích thước chữ hoặc thứ tự Tab bằng thuộc tính riêng. Lấy các trị số hiển thị thực tế từ baseline WPF trước khi đặt font, tiêu điểm và khoảng cách trong Rust. [KCS_FormTemplete.xaml](../archive/HA_CONFIG/Themes/KCS_FormTemplete.xaml#L9) · [KCS_Colors.xaml](../archive/HA_CONFIG/Themes/KCS_Colors.xaml#L3)
- Lúc mở, app tải file vào bộ nhớ rồi gán control. Lỗi đọc hoặc lỗi diễn giải Fi/boolean hiện hộp thoại “Không đọc được cấu hình” và thoát với mã 1 sau khi đóng hộp thoại. “Hoàn thành” tạo bản sao đầy đủ của dữ liệu, áp giá trị từ form, kiểm tra và lưu. Thành công thì đóng. Lỗi lưu hiện hộp thoại “Không lưu được cấu hình”, giữ form và nội dung đang nhập. “Hủy bỏ” và × chỉ đóng. XAML đánh dấu `IsDefault` cho Hoàn thành, `IsCancel` cho Hủy bỏ. Cần ghi hành vi Enter/Escape và thứ tự Tab thực tế ở baseline. [App.xaml.cs](../archive/HA_CONFIG/App.xaml.cs#L34) · [MainWindow.xaml.cs](../archive/HA_CONFIG/MainWindow.xaml.cs#L41) · [MainWindow.xaml](../archive/HA_CONFIG/MainWindow.xaml#L207)
- Ngoài UI, `App.xaml.cs` có nhánh `--verify <path>`. Nó đọc config, lưu và đọc lại file tạm, so sánh số lượng/giá trị, ghi `<path>.verify.txt` với PASS/FAIL và thoát 0/1 trong luồng kiểm tra. Lần đọc đầu nằm ngoài khối `try`, nên lỗi tại đó không được nhánh này ghi FAIL. Xác nhận script/caller có dùng entry point này hay không trước khi chốt hợp đồng CLI Rust. [App.xaml.cs](../archive/HA_CONFIG/App.xaml.cs#L11)

## 3. Chọn GUI và phân ranh mã Rust

| Hướng | Khả năng giữ giao diện và chi phí |
| --- | --- |
| **egui/eframe với style và phần vẽ riêng** | **PROPOSAL.** Dùng eframe quản lý cửa sổ và vòng lặp sự kiện. Dùng egui cho nhập liệu, trạng thái widget và vẽ ngoài khung mặc định. Tự định nghĩa lưới, viền, bóng, radio, checkbox, nút và style. Cần kiểm chứng font tiếng Việt, IME, tiêu điểm, nền trong suốt và ảnh tại nhiều DPI. |
| iced với theme và widget riêng | Có thể tái tạo form bằng Rust. Vẫn cần tự dựng khung, điều khiển và đo lại cách bố trí. Chưa có bằng chứng rằng hướng này tái tạo bản WPF tốt hơn với ít công sức hơn. |
| Win32 qua Rust với control chuẩn | Control chuẩn mang style hệ thống, trong khi form gốc dùng template và khung riêng. Loại phương án dùng API Win32 trực tiếp để dựng cả UI vì cách này giảm khả năng giữ hình dáng gốc nếu dựa vào control mặc định. Phương án tự vẽ toàn bộ bằng Win32 có thể đạt hình dáng tương đương nhưng đòi hỏi tự xử lý nhiều hơn cho layout và nhập liệu. |

Có thể gọi API Windows qua Rust cho thao tác hệ thống như thay file hoặc icon cửa sổ nếu cần. Vẽ UI bằng Rust vẫn đi cùng các API hệ điều hành mà thư viện cửa sổ sử dụng. Tên module dưới đây là đề xuất, có thể gộp file nếu trách nhiệm vẫn rõ ràng.

| Source WPF | Module Rust đề xuất | Hợp đồng |
| --- | --- | --- |
| `App.xaml`, `App.xaml.cs` | `main.rs` | Khởi động Windows, chọn mode GUI/CLI nếu giữ CLI, tải dữ liệu và trả mã thoát theo hợp đồng đã chốt. |
| `HaConfigFile.Load` | `config/format.rs` | Giải mã input, nhận các cặp khóa/giá trị theo hành vi đã chốt, giữ thứ tự đọc. Dữ liệu lưu toàn bộ 77 giá trị dạng chuỗi trong tài liệu config, với chỉ mục tra theo khóa nếu cần. |
| `HaConfigFile.KnownKeys`, kiểm tra trong `Save` | `config/schema.rs` | Danh sách khóa phân biệt hoa/thường, nhóm, giới hạn cũ và quy tắc kiểm tra trước khi xuất. Không phụ thuộc GUI. |
| `ParseFi`, `ParseDecimal`, VB conversions | `form/validation.rs` | Chuyển dữ liệu nhập theo hợp đồng WPF. Tách kiểu nhập integer, decimal và Fi, bảo toàn locale/range/rounding đã đối chiếu. |
| Binding và handler trong `MainWindow.xaml.cs` | `form/state.rs` | Giữ bản gốc và bản nháp riêng. Ánh xạ khóa vào control, tạo bản lưu từ bản gốc và cập nhật 19 khóa hiện ra. Trả kết quả lưu hoặc lỗi cho cửa sổ. |
| `MainWindow.xaml`, hai theme XAML | `ui/form.rs`, `ui/theme.rs` | Cửa sổ, nhóm/lưới, font và palette, widget vẽ riêng, tiêu điểm, phím, kéo cửa sổ và hộp thoại. Giữ widget nhập chữ có hỗ trợ chọn chữ, clipboard và IME. |
| Tạo nội dung và thao tác tệp trong `HaConfigFile.Save` | `config/format.rs`, `config/store.rs` | Serializer sinh chuỗi ở bộ nhớ. Store nhận bytes đã hợp lệ, tạo tệp tạm cạnh file đích, thay file, dọn tệp tạm. Không quyết định schema hay hiển thị modal. |
| Tài nguyên XAML và deploy trong `HA_CONFIG.csproj` | `assets.rs`, cấu hình đóng gói Rust | Nạp bộ ảnh từ nguồn canonical đã xác nhận và khai báo icon EXE/cửa sổ. Lấy đường dẫn TXT từ chính sách runtime đã duyệt. Tách TXT đang được người dùng sửa khỏi ảnh nhúng và template phát hành. |

Luồng xử lý dự kiến là `load → giải mã → tài liệu config → bản nháp UI → chuẩn hóa các trường chỉnh được → kiểm tra bản đầy đủ → serialize → thay file → đóng`. Nếu lỗi trước hoặc trong lúc lưu, ứng dụng giữ bản nháp cho người dùng sửa hay thử lại. Thao tác huỷ không đi qua luồng ghi.

## 4. Hợp đồng tương thích file

| Chủ đề | Hành vi quan sát từ source và yêu cầu cho Rust |
| --- | --- |
| Cấu trúc | Từng cặp có dạng `{KEY:value}`. Khi ghi, bốn nhóm đi theo thứ tự `CONFIG` (31), `LAYER` (43), `TextStyle` (1), `HatchPattern` (2). Mỗi nhóm có dạng `{TÊN_NHÓM:{KEY:value}…}` và nằm nối nhau trên một dòng. Phân nhóm bằng tiền tố/tên khóa và kiểm tra whitelist, tổng đúng 77. |
| Thứ tự khóa | WPF đọc các kết quả regex theo vị trí gặp, rồi khi lưu duyệt dictionary và dồn vào từng nhóm. Không có bước sắp alphabet hoặc sắp theo whitelist. Thứ tự duyệt dictionary không được app khai báo thành hợp đồng. **PROPOSAL** dùng thứ tự gặp trong từng nhóm và cố định thứ tự bốn nhóm, đối chiếu bytes với bản WPF dùng làm chuẩn. |
| Encoding, BOM và xuống dòng | Ghi bằng `UTF8Encoding(false)` và thêm `Environment.NewLine` ở cuối (CRLF trên Windows). Đọc bằng `File.ReadAllText` mặc định (.NET tự nhận BOM). Hai bản TXT đọc được giống hash và có một CRLF cuối, không có BOM, chỉ chứa byte ASCII. Do đó mẫu này chưa chứng minh cách xử lý tiếng Việt hoặc các BOM đầu vào. **PROPOSAL** đóng băng hành vi giải mã có BOM/không BOM và byte lỗi bằng đối chứng WPF trước khi chọn chiến lược decoder. |
| Giá trị | Giá trị rỗng, dấu hai chấm và đường dẫn Windows được serializer chấp nhận. Khóa rỗng, khóa có `{`, `}`, `:`, giá trị null hoặc chứa ngoặc nhọn hay CR/LF bị từ chối khi ghi. Loader không trim giá trị. Giữ từng giá trị ẩn nguyên chuỗi, gồm khoảng trắng, chữ hoa/thường, dấu hai chấm và dấu gạch chéo. |
| Khóa ẩn | 19 khóa chỉnh được trên form gồm 17 TextBox và hai khóa điều khiển chọn. **58 khóa còn lại** đi nguyên từ tài liệu đã tải, kể cả `SYS_KCS_CONFIG_FILE_STYLE` và toàn bộ nhóm LAYER/TextStyle/HatchPattern. So sánh từng khóa trước/sau, không dựa riêng vào tổng số 77. |
| Đọc sai định dạng, duplicate, unknown | Loader dùng regex `\{([^{}:]+):([^{}]*)\}` để nhặt cặp không chứa ngoặc ở giá trị. Loader không xác thực đủ 77 khóa, nhãn nhóm, cân bằng cả tài liệu hoặc văn bản xen giữa. Trùng tên khóa chính xác làm `Dictionary.Add` ném lỗi lúc đọc. Khóa lạ có thể lọt vào dữ liệu tải và chỉ bị chặn khi lưu bởi số lượng hoặc whitelist. Khóa UI thiếu làm lỗi lúc gán form. Thiếu khóa ẩn có thể chỉ lộ khi lưu. Cần giữ thời điểm báo lỗi theo chuẩn đã đo hoặc xin duyệt nếu muốn siết parser. Không tự bỏ khóa lạ, tự thêm khóa thiếu hoặc chọn bản ghi cuối. |
| Lưu và lỗi I/O | WPF kiểm tra trước khi ghi, tạo thư mục nếu cần, tạo `.ha-config-<guid>.tmp` cùng thư mục, ghi xong rồi dùng `File.Replace` khi đích có sẵn, `File.Move` khi chưa có và dọn temp trong `finally`. **PROPOSAL** dùng primitive tương đương Windows từ Rust, đóng handle tệp tạm trước khi thay và kiểm tra hành vi khi đích bị khóa. Không dùng kiểu truncate/ghi trực tiếp hoặc xóa đích trước khi đổi tên. Việc chịu mất điện, giữ ACL/metadata và khả năng thay nguyên tử trên ổ mạng cần xác minh riêng nếu nằm trong phạm vi phát hành. |

Kiểm tra khi ghi trong `Save` yêu cầu chiều dài nối chồng ≥0, làm tròn thống kê từ 0 đến 28, scale >0, kiểu tổng hợp parse được như int và checkbox parse được như bool. Luồng UI bình thường ghi kiểu tổng hợp là `1` hoặc `2`. Hàm `Save` độc lập không giới hạn khóa đó vào hai giá trị. Dùng round-trip hai lớp: `load → serialize → load` cho trao đổi file và `mở form → lưu` cho hành vi UI. Mở rồi lưu có thể chuẩn hóa các trường hiển thị ngay cả khi không sửa gì, vì WPF xử lý lại các trường này ở mỗi lần lưu. Vì vậy byte giống tuyệt đối không phải mặc định để chấm mọi đầu vào. Dùng đối chứng WPF để phân biệt thay đổi định dạng, chuẩn hóa hợp lệ và mất dữ liệu. [HaConfigFile.cs](../archive/HA_CONFIG/HaConfigFile.cs#L94) · [MainWindow.xaml.cs](../archive/HA_CONFIG/MainWindow.xaml.cs#L76)

## 5. Bảng ánh xạ đầy đủ control

Giải thích cột “Xử lý khi lưu”:

- **Integer VB** dùng `Microsoft.VisualBasic.CompilerServices.Conversions.ToInteger` rồi `Conversions.ToString`. Chuyển sang Rust cần đối chứng cách WPF xử lý dấu, khoảng trắng, locale, giá trị thập phân, làm tròn và tràn số. Không thay thẳng bằng parse i32 nghiêm ngặt khi chưa chứng minh tương đương.
- **Decimal** dùng `NumberStyles.Float`, thử invariant trước rồi locale hiện tại, ghi dạng invariant. Cần giữ ngữ nghĩa decimal, xác nhận giới hạn và định dạng bằng fixture. Tránh đưa qua float nhị phân nếu làm khác kết quả serialize.
- **Nguyên văn** lấy `Text` của ô và để serializer kiểm tra ký tự cấm.
- **Fi** tách dấu phẩy, trim từng phần, bỏ phần rỗng, parse int32 kiểu Integer invariant, giữ thứ tự và phần tử trùng. Khi hiển thị nối bằng `, `, khi ghi nối bằng `,`. Code hiện không lọc dương hoặc ép phải có phần tử.

Tên khóa bên dưới là tên đầy đủ, phân biệt hoa/thường. [MainWindow.xaml](../archive/HA_CONFIG/MainWindow.xaml#L38) · [MainWindow.xaml.cs](../archive/HA_CONFIG/MainWindow.xaml.cs#L21)

| Nhóm / nhãn WPF | Control | Khóa file | Xử lý khi lưu |
| --- | --- | --- | --- |
| Tổng hợp / Phân theo nhóm đường kính (Dự toán) | `radTHCT_TheoNhomDK` | `SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type` | Khi chọn ghi `1`. Lúc mở chỉ chọn nếu giá trị đúng bằng chuỗi `1`. |
| Tổng hợp / Phân theo từng đường kính | `radTHCT_TheoDK` | `SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type` | Ghi `2` khi radio nhóm không được chọn. Lúc mở chọn với mọi giá trị khác chuỗi `1`. |
| Tổng hợp / Tổng hợp thép cho từng cấu kiện | `chkTHCT_TongHopTungCauKien` | `SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien` | Đọc `bool.Parse`, lưu `True`/`False`. |
| Tổng hợp / Mức độ làm tròn khối lượng thống kê | `txtLamtron_TK` | `SYS_KCS_CONFIG_THONGKE_Lamtron_TK` | Integer VB, 0–28. |
| Tổng hợp / Mức độ làm tròn khối lượng tổng hợp thép | `txtLamtron_THT` | `SYS_KCS_CONFIG_THONGKE_Lamtron_THT` | Integer VB. |
| Tổng hợp / Mức độ hao hụt cốt thép dự kiến (%) | `txtTHT_HaoHutThep` | `SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut` | Decimal. |
| Tổng hợp / Tỉ lệ scale bảng thống kê | `txtThongKe_Scale` | `SYS_KCS_CONFIG_THONGKE_Scale` | Integer VB, >0. |
| Ký hiệu đường kính và khoảng cách cốt thép / Ký hiệu đường kính | `txtKyHieuThep_DuongKinh` | `SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh` | Nguyên văn, ví dụ `%%c` từ file mẫu. |
| Ký hiệu / Ký hiệu khoảng cách | `txtKyHieuThep_KhoangCach` | `SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach` | Nguyên văn. |
| Cấu tạo / Chiều dài nối chồng (x D) | `txtDetail_ChieuDaiNoiChong` | `SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong` | Integer VB, ≥0. |
| Cấu tạo / Khoảng cách 2 đoạn nối (x D) | `txtDetail_KhoangCach2DoanNoi` | `SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi` | Integer VB. |
| Cấu tạo / Chiều dài neo mặc định (x D) | `txtDetail_ChieuDaiNeo` | `SYS_KCS_CONFIG_Detail_ChieuDaiNeo` | Integer VB. |
| Cấu tạo / Abv cốt thép phần thân | `txtDetail_Cover_PhanThan` | `SYS_KCS_CONFIG_Detail_Cover_PhanThan` | Integer VB. |
| Cấu tạo / Abv cốt thép phần móng | `txtDetail_Cover_PhanMong` | `SYS_KCS_CONFIG_Detail_Cover_PhanMong` | Integer VB. |
| Cấu tạo / Abv cốt thép sàn | `txtDetail_Cover_San` | `SYS_KCS_CONFIG_Detail_Cover_San` | Integer VB. |
| Cấu tạo / Chiều dài bẻ móc cốt đai (x D) | `txtDetail_StirrupHook` | `SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc` | Integer VB. |
| Kích thước lớp bê tông lót móng / T1 | `txtDetail_LotMong_T1` | `SYS_KCS_CONFIG_Detail_LotMong_T1` | Integer VB. |
| Kích thước lớp bê tông lót móng / T2 | `txtDetail_LotMong_T2` | `SYS_KCS_CONFIG_Detail_LotMong_T2` | Integer VB. |
| Đường kính cốt thép / Sử dụng trong tính toán và triển khai | `txtConfig_Fi` | `SYS_KCS_CONFIG_Fi_Array` | Fi. |
| Chiều cao chữ / Chiều cao chữ | `txtTextHeight` | `SYS_KCS_CONFIG_TEXT_HEIGHT` | Decimal. |

| Control không gắn khóa | Hành vi cần giữ hoặc ghi nhận |
| --- | --- |
| Logo, chữ “Thiết lập chung”, icon cửa sổ | Dùng HA icon. Header kéo cửa sổ; nút × đóng. |
| Ảnh bê tông lót, nhãn nhóm, nhãn trường và đơn vị “x D” | Giữ hình, văn bản, vị trí và kích thước từ baseline. |
| `gridConfigManager`, `lblWarning`, `strProfile`, `cboProfile`, nút + và ✎ | Grid bị vô hiệu hóa. Nhãn cảnh báo đăng nhập đặt `Hidden`, không phải `Collapsed`. Hàng “Tên dữ liệu online” và ComboBox rộng 150 vẫn được khai báo. Giữ diện mạo tắt và không gắn khóa/hành vi mới. |
| Hoàn thành và Hủy bỏ | Giữ icon, nhãn, hành vi nút mặc định và nút huỷ như ghi nhận ở baseline. |
| Hai hộp thoại lỗi | Lỗi đọc kết thúc phiên; lỗi lưu cho phép quay lại form. So khớp tiêu đề, thông tin lỗi cần thiết, icon lỗi, nút OK và điều khiển bàn phím. |

## 6. Tài nguyên và vị trí file cần chốt

[XAML](../archive/HA_CONFIG/MainWindow.xaml#L2) nạp logo và ba ảnh qua URI `file:///F:/Resources/...`. `HaConfigFile.DefaultPath` là `F:\Resources\HA_Config.txt`. `HA_CONFIG.csproj` deploy sang `F:\Resources`, ghi đè tài nguyên không phải TXT, chỉ seed TXT khi chưa có. EXE được copy bởi target đó với điều kiện `net48`. Bản TXT mẫu trong source và bản ở `F:\Resources` có cùng SHA-256 tại lúc kiểm tra. Khóa ẩn `SYS_KCS_CONFIG_FILE_STYLE` trong hai bản có giá trị `F:\Resources\HA_STYLE.dwg`. Không thấy file tại đường dẫn gốc `F:\HA TOOLS\Resources\HA_Config.txt` khi kiểm tra. [HaConfigFile.cs](../archive/HA_CONFIG/HaConfigFile.cs#L12) · [HA_CONFIG.csproj](../archive/HA_CONFIG/HA_CONFIG.csproj#L24) · [HA_Config.txt mẫu](../archive/HA_CONFIG/Assets/HA_CONFIG/HA_Config.txt)

[PROTOCOL.md](PROTOCOL.md) đặt `F:\HA TOOLS\Resources` làm nguồn canonical và ghi rõ xung đột deploy của HA_CONFIG. Protocol cũng yêu cầu xác nhận đích copy HA_CONFIG trước khi áp dụng quy tắc phân phối sang ổ C. Tách ba quyết định trước triển khai: nguồn tài nguyên build, file config nào là bản runtime có thể chỉnh, và đích phát hành EXE. Việc đổi giá trị khóa ẩn trỏ đến DWG có tác động đến app đọc file và cần quyết định riêng. Kịch bản này giữ hành vi và đường dẫn theo bằng chứng hiện tại cho đến khi có quyết định.

| Asset UI | Đối chiếu tĩnh | Đề xuất khi triển khai |
| --- | --- | --- |
| Logo HA | `Resources\Branding\HA icon.png`, 512×512, 230.012 byte, cùng kích thước và tiền tố SHA-256 với bản ở đường dẫn XAML. | Chốt một nguồn trong repo. Nhúng nội dung header và chuẩn bị icon cửa sổ/EXE từ cùng asset. Đối chiếu logo ở cửa sổ và biểu tượng Windows. |
| Hình bê tông lót | `Resources\Assets\Images\Config\concrete_lean.png`, 143×142, có bản trùng kích thước và tiền tố hash ở project và runtime cũ. | Chốt bản nguồn canonical và giữ alpha, tỷ lệ cùng cách lấy mẫu. |
| Hoàn thành/Hủy bỏ | Có hai cây `Resources\Images\Button` và `Resources\Assets\Images\Button`. Cặp `accept-16.png` và `cancel-16.png` đều 16×16, các bản so có cùng kích thước và tiền tố hash cho từng ảnh. | Chốt một cây làm nguồn. Mục tiêu là EXE hiển thị ảnh khi chạy ở thư mục khác và không cần đường dẫn ổ F cho ảnh. TXT đang dùng vẫn là file rời. |

## 7. Các pha triển khai và cổng duyệt

| Pha | Công việc và đầu ra | Điểm dừng |
| --- | --- | --- |
| 0. Chụp chuẩn WPF | Xác định đúng bản WPF tham chiếu. Chụp baseline từ app thực tế với config bản sao, ghi phiên bản Windows, DPI, màn hình, font và trạng thái control. Thu input/output config từ luồng gốc trên bản sao. Ghi đường dẫn config, nơi đặt asset, nơi phân phối và caller CLI cần chốt. | Chưa triển khai nếu thiếu ảnh chuẩn, không xác định được bản WPF tham chiếu hoặc xung đột đường dẫn chưa được quyết định. |
| 1. Xác nhận khả năng dựng cửa sổ | Prototype Rust gồm khung 540, trong suốt/bo góc/bóng, header xanh, logo, một TextBox tiếng Việt, radio và checkbox. Thử các DPI để kiểm tra cách vẽ và input. | Dừng để duyệt hướng GUI nếu text/IME, cửa sổ hoặc DPI không tái tạo được. |
| 2. Xây lõi config | Dựng loader, schema, validation, serializer và lưu thay thế. Đối chứng file chuẩn, ca biên, lỗi và raw value ẩn với WPF. Chốt những điểm khác biệt có chủ ý bằng quyết định riêng. | Không nối luồng ghi vào UI nếu còn sai khóa, schema, ngữ nghĩa giá trị hoặc có thể làm hỏng file cũ. |
| 3. Dựng đủ form | Dựng sáu nhóm theo XAML, bảng binding, trạng thái nhập và toàn bộ nút. Nối luồng đọc/ghi và hộp thoại, hỗ trợ phím và thao tác chọn/nhập. | Chỉ chuyển sang đóng gói khi hành vi chính và bảng đo ảnh đã qua các ca đã chốt. |
| 4. Đóng gói và chạy song song | Tạo bản Windows thử riêng, nhúng ảnh/icon, phân biệt TXT runtime và template phát hành. Thử trên máy sạch theo cấu hình được hỗ trợ với bản sao config. | Giữ bản WPF làm bản chính đến khi đủ bằng chứng tương thích, ảnh và đóng gói. |
| 5. Duyệt thay thế | Trình ảnh so sánh, bảng điểm, kết quả đọc tương hỗ, bài thử lỗi ghi và gói phục hồi. Xác nhận đích phát hành và cách chuyển phiên bản. | Chỉ thay bản chính sau quyết định phát hành. Giữ cách quay lại đã thử. |

### Phương pháp đo hình ảnh

**PROPOSAL** cần duyệt trước khi lấy điểm. Chụp PNG của WPF và Rust với cùng config, Windows, DPI, độ phân giải, nền sau cửa sổ, theme, thiết lập chữ và trạng thái tương ứng. Chụp toàn bộ khung gồm bóng, lấy vùng so sánh nhất quán theo gốc cửa sổ tại từng DPI, giữ độ phân giải gốc. Không co giãn ảnh, kéo lệch từng vùng hoặc bỏ vùng có sai khác sau khi xem kết quả. Dùng nền đồng nhất khi cần kiểm tra alpha và bóng.

- Ảnh tối thiểu gồm màn hình ban đầu, radio/checkbox ở hai trạng thái, hover và pressed, ô nhập có focus và vùng text selection, nút mặc định và nút huỷ, hàng online vô hiệu hóa, modal lỗi đọc và modal lỗi lưu. Với animation radio, chụp trạng thái ổn định và so sánh riêng tiến trình ở mốc thời gian tương ứng.
- Đề xuất dùng SSIM trên cặp ảnh vùng cửa sổ cho mỗi trạng thái tĩnh ở từng DPI được duyệt, và trên các vùng quan trọng đã định nghĩa trước như header, nhóm, điều khiển và nút. Điểm báo cáo là giá trị thấp nhất của các phép đo bắt buộc nhân 100. Đề xuất ngưỡng **≥95, tức SSIM ≥0,95**. Xuất thêm overlay và heatmap để phát hiện sai khác bị nền trắng che khi tính điểm toàn ảnh. So modal dưới dạng vùng riêng trong cùng môi trường. Trạng thái caret hoặc hiệu ứng theo thời gian cần cố định mốc chụp.
- Đề xuất dung sai độc lập tối đa 2 DIP cho biên khung, nhóm, ô nhập và các nút ở vùng quan trọng. Màu fill phẳng so với palette thực tế, font so theo family/size/weight và dấu tiếng Việt, icon so hình và vị trí. Bất kỳ nhãn nào bị cắt, dùng nhầm logo, sai thứ tự nhóm hoặc mất trạng thái focus đều cần sửa dù điểm SSIM cao.
- Kiểm bằng thao tác thật cho Tab/Shift+Tab, phím điều khiển radio/checkbox theo hành vi ghi nhận, Enter/Escape theo trạng thái, kéo cửa sổ, gõ tiếng Việt, chọn và dán văn bản, hành vi của modal. Đề xuất kiểm tại 100%, 125%, 150%, 200%, màn hình kép có DPI khác nhau và màn hình thấp nhất được hỗ trợ. Chốt DPI nào và trạng thái nào là điều kiện phát hành trước khi đo.

Chỉ xác nhận đạt 95% sau khi có ảnh thực tế, quy tắc đo đã duyệt và bảng điểm tái lập được. Không suy ra điểm từ XAML hoặc từ mức giống của riêng ảnh mặc định.

## 8. Checklist nghiệm thu cho giai đoạn thi công

- [ ] Đọc và ghi đối ứng WPF → Rust → WPF trên bản sao. Xác nhận tên, nhóm và thứ tự theo hợp đồng, đúng 77 khóa, UTF-8 không BOM, một CRLF cuối và không thêm schema.
- [ ] Mở/lưu không sửa và sửa từng control trên bản sao. Kiểm đủ 19 khóa hiển thị, 58 giá trị ẩn nguyên chuỗi, dấu hai chấm trong đường dẫn, chuỗi rỗng, khoảng trắng và tiếng Việt. Kiểm Fi, cận/range, round/locale của số, boolean và kiểu tổng hợp.
- [ ] Đối chứng BOM, encoding lỗi, file rỗng, thiếu file, duplicate, unknown, thiếu khóa hiển thị/ẩn, sai ngoặc/sai nhóm, ký tự cấm và lỗi parse. So thời điểm báo lỗi và kiểm file nguồn không đổi nếu không lưu được.
- [ ] Ghi thành công khi có/chưa có đích ở tầng lưu trữ. Mô phỏng mất quyền, file bị khóa và lỗi trước lúc replace. Bản cũ còn đọc được sau lỗi, không xuất hiện bản viết dở tại đích và xử lý tệp tạm đúng chính sách. Nếu có hai tiến trình, kiểm theo chính sách cạnh tranh ghi đã duyệt.
- [ ] So ảnh ở các trạng thái/DPI đã chốt, đạt ≥95% theo cách đo được duyệt và qua tiêu chí bố cục, font, logo, màu, focus. Hoàn thành, Hủy bỏ, ×, Enter/Escape, thứ tự Tab, IME/clipboard và modal hoạt động đúng chuẩn. Không mất nội dung khi lưu lỗi.
- [ ] Chạy EXE trên máy Windows sạch thuộc phạm vi hỗ trợ, khi không có .NET/WPF hoặc đường dẫn ảnh legacy. Icon EXE/cửa sổ/header đúng HA. EXE tìm đúng config theo hợp đồng đã duyệt, không overwrite TXT của người dùng khi phân phối. Xác nhận DLL hệ thống và điều kiện phần cứng/phần mềm thực tế của gói.
- [ ] Nếu duyệt giữ `--verify`, xác nhận cú pháp, mã thoát, file kết quả và vị trí thử nghiệm. Xác minh bản WPF đọc được cấu hình do bản Rust sinh và hướng quay lại hoạt động.

## 9. Rủi ro, chạy song song và quyết định mở

| Rủi ro | Cách xử lý đề xuất |
| --- | --- |
| Font WPF và font raster của egui sai dấu, lệch chiều rộng hoặc làm cao form | Chốt font theo bản chạy và điều kiện phân phối font. Đo chữ Việt, caret, clipping và kích thước control trước khi dựng đủ form. |
| Viền trong suốt, bóng, DPI hoặc modal khác WPF | Thử prototype và chụp trên Windows đúng môi trường. Đưa sai khác về cổng duyệt GUI nếu ảnh hoặc thao tác không đạt. |
| Khác nhau ở VB conversions, locale, encoding và parser lỗi | Dựng bảng đầu vào/đầu ra WPF cho các ca chưa rõ. Giữ dữ liệu ở dạng chuỗi cho đến bước kiểm tra/chuyển chính thức của từng trường. |
| Ghi đè dữ liệu do hai phiên cùng mở hoặc lưu từ ổ mạng | Dùng config thử riêng. Chốt phát hiện file đã đổi từ lúc tải, khóa giữa tiến trình hoặc giữ chính sách ghi của bản tham chiếu. Kiểm replace trên loại ổ đĩa được hỗ trợ. |
| Hai cây ảnh, đường dẫn config cũ và path DWG trong khóa ẩn | Chốt từng nguồn, đích runtime và đích phát hành. So tài nguyên thực tế và kiểm app đọc config trước khi chuyển. |
| Mất đường quay lại sau khi thay EXE | Giữ bản WPF đã chọn cùng tài nguyên cần thiết. Chuẩn bị bản sao config trước đợt chuyển và xác nhận hash vị trí trước khi thay. |

**PROPOSAL cho chạy song song và rollback.** Phát bản Rust thử ở thư mục riêng và dùng bản sao có cùng cấu trúc config để đối chiếu. Tránh cho hai bản cùng lưu vào một file khi chưa có chính sách cạnh tranh ghi. Khi rollback, dừng bản Rust, chuyển lại entry point WPF đã lưu và mở với config hiện tại nếu bản WPF vẫn đọc được. Chỉ khôi phục snapshot config khi thực sự cần và sau khi lưu lại bản hiện tại, để không làm mất những chỉnh sửa hợp lệ sau phát hành.

| Còn mở | Nhãn | Cần chốt trước |
| --- | --- | --- |
| Đường dẫn TXT runtime, seed khi thiếu, có giữ hay thay giá trị đường dẫn DWG ẩn, nguồn ảnh trùng và đích phát hành HA_CONFIG | USER_DECISION cần xác nhận | Trước khi triển khai thay đường dẫn hoặc setup phân phối. |
| Bản WPF làm chuẩn, bộ trạng thái/DPI bắt buộc, công thức SSIM và dung sai DIP | PROPOSAL cần duyệt | Trước khi chụp baseline dùng để chấm. |
| Hành vi byte đầu vào lỗi, BOM, locale và thứ tự file khi lưu, giữ hay siết parser | ASSUMPTION cần đối chứng | Đo WPF trước. Mọi sai khác có chủ ý cần được duyệt trước khi triển khai. |
| Giữ `--verify` và file kết quả hay thay cách kiểm nội bộ | PROPOSAL cần đối chiếu caller | Trước khi đóng hợp đồng CLI. |
| Windows/CPU được hỗ trợ, yêu cầu gói chạy độc lập và chính sách khi có hai tiến trình cùng ghi | PROPOSAL cần chốt | Trước khi đóng gói và phát hành. |
| Khi ngừng WPF, gói Rust có tiếp tục phân phối tài nguyên trong `Assets\HA_CONFIG` ngoài TXT và ảnh UI không; app khác có dùng các file đó không | USER_DECISION cần xác nhận qua inventory caller | Trước khi bỏ bước deploy tài nguyên cũ hoặc loại chúng khỏi gói phát hành. |

Kịch bản dựa trên đọc tĩnh các file đã nêu. Baseline ảnh chạy, đối chứng WPF/Rust, build, test và xác nhận phân phối thuộc các pha triển khai về sau.
