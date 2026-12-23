# BÁO CÁO KIỂM CHỨNG DỮ LIỆU DEMO – HELLO BOOKS (25/12/2026)

**Cơ sở dữ liệu:** `BookstoreDB` trên `.\SQLEXPRESS`  
**Ngày thực hiện:** 23/12/2026  
**Script bàn giao:** `Database/Seed_HelloBooks_Demo_2026.sql`  
**Bản sao lưu trước khi nạp (đã kiểm chứng bằng `RESTORE VERIFYONLY`):**  
`D:\SQLServer\MSSQL16.SQLEXPRESS\MSSQL\Backup\BookstoreDB_BeforeDemo_20261223_181137.bak` (`7.34 MB` – `The backup set on file 1 is valid.`)

---

## A. Tổng quan dữ liệu

| Chỉ tiêu | Trước khi nạp | Sau khi nạp |
|---|---:|---:|
| Tổng số đầu sách | 5 | **14** |
| Số sách có giá vốn (`CostPrice > 0`) | 0 | **14** |
| Tổng số lượng tồn khả dụng (`AvailableCopies`) | 72 | **264** |
| Tổng số khách hàng | 3 | **7** |
| Tổng số đơn hàng đã thanh toán | 8 | **30** |
| Tổng số đơn hàng ghi công nợ (`Chờ thanh toán`) | 0 | **2** |
| Tổng số phiếu nhập (`COMPLETED`) | 0 | **3** |
| Tổng số phiếu xuất (`COMPLETED`) | 0 | **2** |
| Tổng số lần kiểm kê | 0 | **1** |

*(Ghi chú: 5 đầu sách cũ `S0001`–`S0005` chỉ được cập nhật `CostPrice = ROUND(Price * 0.6 / 1000.0, 0) * 1000`; giữ nguyên giá bán, mã sách, tồn kho và toàn bộ thông tin khác. 3 khách hàng cũ `KH001`–`KH003` giữ nguyên điểm và `TotalSpent`.)*

---

## B. Doanh thu theo tháng (các đơn `Đã thanh toán`)

| Tháng | Số đơn | Tiền mặt | QR | Doanh thu |
|---|---:|---:|---:|---:|
| 07/2026 | 4 | 2 | 2 | 1.019.000 đ |
| 08/2026 | 4 | 3 | 1 | 889.000 đ |
| 09/2026 | 4 | 2 | 2 | 971.000 đ |
| 10/2026 | 5 | 4 | 1 | 1.261.000 đ |
| 11/2026 | 5 | 4 | 1 | 1.625.000 đ |
| 12/2026 (≤ 23/12/2026) | 8 | 7 | 1 | 2.455.000 đ |
| **Tổng cộng H2/2026** | **30** | **22** | **8** | **8.220.000 đ** |

*(8 đơn cũ có `PaymentMethod = NULL` được Repository quy ước là Tiền mặt qua `ISNULL(PaymentMethod, N'CASH')`. Trong 22 đơn mới: 14 Tiền mặt + 8 QR VietinBank.)*

---

## C. Kế toán (kỳ 01/07/2026 – 31/12/2026)

| Chỉ tiêu | Giá trị |
|---|---:|
| Công nợ phải thu (`RECEIVABLE`) | **630.000 đ** |
| Công nợ phải trả (`PAYABLE`) | **2.768.000 đ** |
| Chi phí hoạt động tháng 12/2026 (loại trừ `CHI_NHAPHANG`) | **2.880.000 đ** |
| Chi thanh toán nhập hàng NCC (`CHI_NHAPHANG`, không tính vào chi phí HĐ) | **1.870.000 đ** |
| Doanh thu (`07–12/2026`) | **8.220.000 đ** |
| Giá vốn hàng bán (`COGS`, `07–12/2026`) | **5.052.000 đ** |
| Lợi nhuận ước tính (`Doanh thu − COGS − Chi phí HĐ`) | **288.000 đ** |
| Số dòng bán thiếu giá vốn (`MissingCostSoldItems`) | **0** |

### Chi tiết công nợ hiện hành (`DebtRecords`)

| Mã công nợ | Loại | Chứng từ | Gốc | Đã trả | Còn lại | Hạn thanh toán | Trạng thái |
|---|---|---|---:|---:|---:|---|---|
| `CNNCC-20261110-01` | Phải trả NCC | `PN-20261110-01` | 1.370.000 đ | 1.370.000 đ | 0 đ | 25/11/2026 | `PAID` |
| `CNNCC-20261204-01` | Phải trả NCC | `PN-20261204-01` | 1.855.000 đ | 500.000 đ | 1.355.000 đ | 31/12/2026 | `PARTIAL` |
| `CNNCC-20261215-01` | Phải trả NCC | `PN-20261215-01` | 1.413.000 đ | 0 đ | 1.413.000 đ | 10/01/2027 | `UNPAID` |
| `CNPT-20261219-01` | Phải thu KH | `HD20261219CN01` | 330.000 đ | 0 đ | 330.000 đ | 30/12/2026 | `UNPAID` |
| `CNPT-20261221-01` | Phải thu KH | `HD20261221CN01` | 443.000 đ | 143.000 đ | 300.000 đ | 05/01/2027 | `PARTIAL` |

---

## D. Khách hàng theo hạng thành viên

| Hạng thẻ | Số lượng | Khoảng điểm |
|---|---:|---|
| Đồng (0–499) | **3** | 72 – 372 điểm |
| Bạc (500–999) | **2** | 606 – 915 điểm |
| Vàng (1.000–1.999) | **1** | 1.111 điểm |
| Kim cương (≥ 2.000) | **1** | 2.158 điểm |

---

## E. Kiểm tra nhất quán & chạy lại (Idempotency)

| Tiêu chí | Kết quả | Chi tiết |
|---|---|---|
| Không trùng mã sách (`DUP_BOOKCODE`) | **PASS** | `0` bản ghi trùng |
| Không trùng mã đơn hàng (`DUP_ORDERCODE`) | **PASS** | `0` bản ghi trùng |
| Không trùng SĐT khách hàng (`DUP_PHONE`) | **PASS** | `0` bản ghi trùng |
| Không bán vượt tồn / tồn kho hợp lệ (`INVALID_STOCK`) | **PASS** | `0` sách vi phạm `0 <= AvailableCopies <= TotalCopies` |
| Tổng hóa đơn khớp chi tiết & giảm giá (`ORDER_TOTAL_MISMATCH`) | **PASS** | `0` hóa đơn lệch |
| Mọi đơn đã thanh toán đều có phiếu thu (`PAID_ORDER_MISSING_RECEIPT`) | **PASS** | `0` đơn thiếu phiếu thu |
| Công nợ phải thu không vượt hóa đơn (`DEBT_EXCEEDS_ORDER`) | **PASS** | `0` bản ghi sai |
| Công nợ phải trả không vượt phiếu nhập (`DEBT_EXCEEDS_IMPORT`) | **PASS** | `0` bản ghi sai |
| Không có đơn hàng sau ngày 23/12/2026 (`FUTURE_ORDERS_AFTER_DEC23`) | **PASS** | `0` đơn |
| Hạng thành viên khớp ngưỡng điểm (`TIER_MISMATCH`) | **PASS** | `0` khách hàng sai hạng |
| Chi phí hoạt động không chứa `CHI_NHAPHANG` | **PASS** | `2.880.000 đ` tách biệt hoàn toàn với `1.870.000 đ` trả NCC |
| Lợi nhuận ước tính có sử dụng giá vốn | **PASS** | `MissingCostSoldItems = 0` |
| Chạy lại script lần 2 không trùng dữ liệu | **PASS** | Số dòng của cả 14 bảng trước/sau lần chạy 2 giống nhau 100% |
| Không sửa `appsettings.json`, không đổi tài khoản/mật khẩu, không xóa dữ liệu | **PASS** | Đã giữ nguyên tuyệt đối |

---

## F. Lưu ý đối chiếu với Repository Dashboard

- Truy vấn **Doanh thu**, **Tồn kho**, **Chi phí hoạt động**, **Công nợ phải thu/phải trả**, **Lợi nhuận ước tính** trong `ManagerReportRepository` và `AccountingRepository` khớp 100% với số liệu báo cáo trên.
- Riêng trong `Seed_HelloBooks_Demo_2026.sql` đã thêm sẵn `SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON;` ở đầu file để tương thích với filtered unique index `UX_CashReceipts_RelatedOrderId` của bảng `CashReceipts` khi chạy bằng `sqlcmd`.
