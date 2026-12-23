# WINFORMS DESIGNER MIGRATION REPORT – NHÀ SÁCH D&D

**Cập nhật:** 23/12/2026  
**Giải pháp:** `BookstoreManagementSystem.sln` (.NET 8 Windows Forms C#)  
**Mẫu tham chiếu:** `UI/Forms/FormDangNhap.cs` và `UI/Forms/FormDangNhap.Designer.cs` (`LoginForm`)

---

## 1. Tổng quan kiểm kê toàn bộ dự án

| Hạng mục | Số lượng | Ghi chú |
|---|---:|---|
| **Tổng số Form** | **24** | Đầy đủ `.cs` + `.Designer.cs` + `.resx` |
| **Tổng số UserControl** | **35** | Đầy đủ `.cs` + `.Designer.cs` (34 có `.resx`; `ManHinhHoaDonBanHangKeToan` không có tài nguyên nhúng) |
| **Tổng cộng Form + UserControl** | **59** | Gồm cả `ConfirmCancelDialog` (`HopThoaiXacNhanHuy`) đã tách từ hộp thoại code trong `ManHinhSoChiTien.cs` |
| **Helper vẽ `Panel` dùng chung** | **5** | Trong `UI/Theme/DieuKhienHienDai.cs` (`CardPanel`, `KpiCard`, `BarChartPanel`, `DonutChartPanel`, `PaginationBar`) |
| **File điều phối khung vỏ** | **1** | `UI/Forms/KhungLamViecDieuPhoi.cs` (`IRoleWorkspaceForm`, `RoleWorkspaceShellController`) |

---

## 2. Kết quả chuẩn hóa cấu trúc Designer

- **Cấu trúc `.cs` + `.Designer.cs` + `partial class` + `InitializeComponent()` + `Dispose()` + DesignMode guard:** **59 / 59 (100%)**
- **Số file `.Designer.cs` có 2 khối khai báo trường bị tách (gây crash `RoslynCodeDomService` – `Sequence contains more than one element` khi lưu trong Visual Studio Designer):** **0 / 59** (`REMAINING_SPLIT_DESIGNERS=0`)
- **Số lỗi trùng đăng ký sự kiện trong `.Designer.cs`:** **0**
- **Số tham chiếu runtime (`SessionContext`, `Repository`, `SqlConnection`, `DbConnectionFactory`, `AppTheme.`) bên trong `.Designer.cs`:** **0**
- **Số màn hình đã kiểm tra `DesignSurface` (`IDesignerHost`) tự động (`VerifyDesigner`):** **58 / 59** (**267 passed** phần Design-Time: `DesignMode`, `StandardControls`, `DesignSurface`, `Theme`)
- **Màn hình chưa nằm trong danh sách cứng của script `VerifyDesigner` cũ:** **1** (`ConfirmCancelDialog` / `HopThoaiXacNhanHuy`)
- **Số màn hình đã xác minh kéo-thả bằng chuột thực tế trong cửa sổ Visual Studio IDE:** **0** (cần người dùng mở kiểm tra thủ công ở mục 7)

---

## 3. Lỗi đã phát hiện và khắc phục trực tiếp (đến 23/12/2026)

1. **5 lỗi biên dịch `CS0103` trong `ManHinhTongQuanQuanLy.cs` & `.Designer.cs`:**
   - **Lỗi:** `_lblSubTitles`, `_lblSubStockValue`, `_lblSubReceipts`, `_lblSubPayments`, `_btnApply` không còn trong `ManHinhTongQuanQuanLy.Designer.cs`.
   - **Khắc phục:**
     - Khôi phục nút **`_btnApply` (`Xem tổng`)** bên trong `_filterFlow` và nhãn **`_lblSubStockValue`** (hiển thị `"Vốn: ..."`) bên trong `_kpiStockValue` ở `ManHinhTongQuanQuanLy.Designer.cs`.
     - Cập nhật 3 lời gọi không truyền text phụ (`_lblSubTitles`, `_lblSubReceipts`, `_lblSubPayments`) thành `null` trong `ManHinhTongQuanQuanLy.cs`.

2. **5 file `.Designer.cs` bị tách 2 khối khai báo trường (nguyên nhân lỗi `RoslynCodeDomService` – `Sequence contains more than one element`):**
   - **Khắc phục:** Gom toàn bộ trường control về **1 khối duy nhất** ở cuối lớp với định dạng chuẩn `private System.Windows.Forms.<Loại> <Tên> = null!;`:
     - `FormDangNhap.Designer.cs` (`12` trường)
     - `ManHinhChamSocKhachHang.Designer.cs` (`16` trường)
     - `ManHinhQuanLyThuChi.Designer.cs` (`34` trường)
     - `ManHinhTongQuanKeToan.Designer.cs` (`58` trường)
     - `ManHinhTongQuanQuanLy.Designer.cs` (`112` trường gồm `_btnApply` và `_lblSubStockValue`)
   - Quét kiểm tra lại toàn bộ 59 file `.Designer.cs`: **`REMAINING_SPLIT_DESIGNERS=0`**.

3. **Hộp thoại dựng bằng code thuần (`ManHinhSoChiTien.cs` – `PromptReason`):**
   - Tách thành bộ 3 file chuẩn Designer: `UI/Forms/HopThoaiXacNhanHuy.cs`, `HopThoaiXacNhanHuy.Designer.cs`, `HopThoaiXacNhanHuy.resx` (`ConfirmCancelDialog`).

---

## 4. Thành phần giao diện tạo động hợp lệ tại runtime (giữ nguyên)

- `ManHinhBanHangPos.cs` (`CreateBookCard`): thẻ sách POS sinh động từ dữ liệu SQL trong `_bookCardsPanel` (đã có trong Designer).
- `ManHinhTongQuanKeToan.cs` (`RebuildAllowedKpiCards`, `RebuildAllowedCharts`): thẻ KPI & biểu đồ đều khai báo trong Designer; chỉ sắp xếp lại hàng khi chạy theo quyền RBAC.
- `ManHinhTongQuanQuanLy.cs` (`ReflowGroupCard`, `ReflowChartsGrid`): tất cả 26 thẻ KPI và 2 biểu đồ đều khai báo trong Designer; chỉ sắp xếp lại số cột theo kích thước cửa sổ.
- `_loadingState` overlay ở 5 view (tạm thời hiển thị khi tải SQL bất đồng bộ).
- `FormKhungLamViecTheoVaiTro.cs`: form nền cũ giữ tương thích ngược (5 form chính đều kế thừa trực tiếp `Form, IRoleWorkspaceForm`).

---

## 5. Kết quả Build (23/12/2026)

| Cấu hình | Kết quả | Errors | Warnings | Thời gian |
|---|---|---:|---:|---:|
| **Release** (`BookstoreManagementSystem.sln`) | Thành công (exit 0) | **0** | **3** | 14.05s |
| **Debug** (`BookstoreManagementSystem.sln`) | Thành công (exit 0) | **0** | **3** | 5.38s |

---

## 6. Kết quả kiểm thử tự động (23/12/2026)

- **`VerifyDesigner` (`-c Release`):**
  - **267 passed** toàn bộ phần Design-Time (`DesignMode`, `StandardControls`, `DesignSurface`/`IDesignerHost`, `Theme`), bao gồm cả 5 file vừa gom khối khai báo trường (`LoginForm`, `CustomerCareView`, `ManagerDashboardView`, `AccountingDashboardView`, `CashbookView`).
  - **1 failed (`[FAIL] Runtime: Admin authenticated`)**: script test không đăng nhập được bằng tài khoản/mật khẩu `admin` mặc định trong `BookstoreDB` hiện tại (không tự ý sửa hay reset mật khẩu DB của người dùng).

---

## 7. Những phần cần mở Visual Studio xác minh thủ công

1. Đóng các tab `[Design]` cũ đang mở sẵn (nếu hỏi lưu hãy chọn **No / Don't Save**), chạy **Build → Rebuild Solution**.
2. Mở kiểm tra kéo thả bằng chuột trên **`ManHinhTongQuanQuanLy.cs [Design]`** (đảm bảo nút `Xem tổng` và `_lblSubStockValue` hiển thị và lưu lại không còn lỗi `Sequence contains more than one element`).
3. Mở kiểm tra **`FormDangNhap.cs`**, **`ManHinhChamSocKhachHang.cs`**, **`ManHinhQuanLyThuChi.cs`**, **`ManHinhTongQuanKeToan.cs`** và **`HopThoaiXacNhanHuy.cs`** (`ConfirmCancelDialog`).
4. Đăng nhập bằng tài khoản thực tế để kiểm tra nhanh các luồng nghiệp vụ: Đăng nhập → Điều hướng theo vai trò → POS → Kế toán → CSKH.
