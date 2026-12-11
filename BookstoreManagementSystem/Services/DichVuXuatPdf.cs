using BookstoreManagementSystem.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Data;

namespace BookstoreManagementSystem.Services;

public static class PdfExportService
{
    public static void ExportReportPdf(DataTable table, string reportTitle, SystemSettingsModel settings, string filePath)
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Segoe UI"));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text(settings.StoreName).Bold().FontSize(13).FontColor(Colors.Pink.Darken3);
                            c.Item().Text($"{settings.StoreAddress} · ĐT: {settings.StorePhone}").FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                        row.ConstantItem(180).AlignRight().Text($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                    col.Item().PaddingTop(8).Text(reportTitle).Bold().FontSize(15).FontColor(Colors.Pink.Darken4);
                    col.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Pink.Medium);
                });

                page.Content().PaddingTop(10).Table(t =>
                {
                    t.ColumnsDefinition(cols =>
                    {
                        foreach (DataColumn _ in table.Columns)
                            cols.RelativeColumn();
                    });

                    t.Header(header =>
                    {
                        foreach (DataColumn col in table.Columns)
                        {
                            header.Cell().Background(Colors.Pink.Darken2).Padding(5)
                                .Text(col.ColumnName).Bold().FontColor(Colors.White);
                        }
                    });

                    for (int r = 0; r < table.Rows.Count; r++)
                    {
                        var bg = r % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                        foreach (DataColumn col in table.Columns)
                        {
                            object raw = table.Rows[r][col];
                            string text = raw switch
                            {
                                DBNull => string.Empty,
                                DateTime dt => dt.TimeOfDay == TimeSpan.Zero ? dt.ToString("dd/MM/yyyy") : dt.ToString("dd/MM/yyyy HH:mm"),
                                decimal dec => dec.ToString("N0"),
                                _ => raw?.ToString() ?? string.Empty
                            };
                            t.Cell().Background(bg).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Padding(4).Text(text);
                        }
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Trang ");
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf(filePath);
    }

    public static void ExportOrderInvoicePdf(
        OrderSummary order,
        List<OrderDetailItem> details,
        SystemSettingsModel settings,
        string filePath)
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Segoe UI"));

                page.Header().Column(col =>
                {
                    col.Item().Text(settings.StoreName).Bold().FontSize(14).FontColor(Colors.Pink.Darken3);
                    col.Item().Text($"{settings.StoreAddress} · ĐT: {settings.StorePhone}").FontSize(9).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(10).AlignCenter().Text("HÓA ĐƠN BÁN HÀNG").Bold().FontSize(16).FontColor(Colors.Pink.Darken4);
                    col.Item().AlignCenter().Text($"Mã hóa đơn: {order.OrderCode}").SemiBold().FontSize(11);
                });

                page.Content().PaddingTop(14).Column(col =>
                {
                    col.Item().Border(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(info =>
                    {
                        info.Item().Text($"Khách hàng: {order.CustomerName} ({order.CustomerCode})");
                        info.Item().Text($"Điện thoại: {order.CustomerPhone}");
                        info.Item().Text($"Thời gian: {order.OrderDate:dd/MM/yyyy HH:mm}");
                        info.Item().Text($"Phương thức thanh toán: {order.PaymentMethod switch
                        {
                            "CASH" => "Tiền mặt",
                            "BANK_TRANSFER_QR" => "QR chuyển khoản",
                            _ => "Không xác định"
                        }}");
                        info.Item().Text($"Trạng thái thanh toán: {order.PaymentStatus}");
                        info.Item().Text($"Số tiền đã nhận: {order.AmountReceived:N0} đ · Tiền thừa: {order.ChangeAmount:N0} đ");
                        info.Item().Text($"Điểm tích lũy nhận: +{order.PointsEarned} điểm (Đã dùng: {order.PointsUsed} điểm)");
                    });

                    col.Item().PaddingTop(12).Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(32);
                            c.ConstantColumn(75);
                            c.RelativeColumn();
                            c.ConstantColumn(50);
                            c.ConstantColumn(80);
                            c.ConstantColumn(90);
                        });

                        t.Header(h =>
                        {
                            h.Cell().Background(Colors.Pink.Darken2).Padding(5).Text("STT").Bold().FontColor(Colors.White);
                            h.Cell().Background(Colors.Pink.Darken2).Padding(5).Text("Mã sách").Bold().FontColor(Colors.White);
                            h.Cell().Background(Colors.Pink.Darken2).Padding(5).Text("Tên sách").Bold().FontColor(Colors.White);
                            h.Cell().Background(Colors.Pink.Darken2).Padding(5).Text("SL").Bold().FontColor(Colors.White);
                            h.Cell().Background(Colors.Pink.Darken2).Padding(5).Text("Đơn giá").Bold().FontColor(Colors.White);
                            h.Cell().Background(Colors.Pink.Darken2).Padding(5).Text("Thành tiền").Bold().FontColor(Colors.White);
                        });

                        int idx = 1;
                        foreach (var d in details)
                        {
                            t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(idx++.ToString());
                            t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.BookCode);
                            t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.BookTitle);
                            t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.Quantity.ToString());
                            t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.UnitPrice.ToString("N0"));
                            t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.TotalPrice.ToString("N0"));
                        }
                    });

                    col.Item().PaddingTop(12).AlignRight().Column(sum =>
                    {
                        sum.Item().Text($"Tổng tiền hàng: {order.TotalAmount:N0} đ");
                        if (order.DiscountAmount > 0)
                            sum.Item().Text($"Giảm giá (Điểm tích lũy): -{order.DiscountAmount:N0} đ").FontColor(Colors.Red.Medium);
                        sum.Item().PaddingTop(4).Text($"Thanh toán: {order.FinalAmount:N0} đ").Bold().FontSize(12).FontColor(Colors.Pink.Darken4);
                    });
                });

                page.Footer().PaddingTop(16).AlignCenter().Text("Cảm ơn quý khách và hẹn gặp lại!").Italic().FontColor(Colors.Grey.Darken1);
            });
        }).GeneratePdf(filePath);
    }

    public static void ExportAccountingVoucherPdf(
        string title,
        string voucherCode,
        DateTime voucherDate,
        string partnerLabel,
        string partnerName,
        string categoryName,
        string paymentMethod,
        decimal amount,
        string staffName,
        string? notes,
        SystemSettingsModel settings,
        string filePath)
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Segoe UI"));

                page.Header().Column(col =>
                {
                    col.Item().Text(settings.StoreName).Bold().FontSize(13).FontColor(Colors.Pink.Darken3);
                    col.Item().Text($"{settings.StoreAddress} · ĐT: {settings.StorePhone}").FontSize(8.5f).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(6).AlignCenter().Text(title.ToUpperInvariant()).Bold().FontSize(15).FontColor(Colors.Pink.Darken4);
                    col.Item().AlignCenter().Text($"Số chứng từ: {voucherCode}  |  Ngày: {voucherDate:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Darken2);
                });

                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Spacing(6);
                    col.Item().Text($"{partnerLabel}: {partnerName}").Bold();
                    col.Item().Text($"Khoản mục kế toán: {categoryName}");
                    col.Item().Text($"Hình thức thanh toán: {paymentMethod}");
                    col.Item().Text($"Số tiền: {amount:N0} VNĐ").Bold().FontSize(13).FontColor(Colors.Pink.Darken3);
                    if (!string.IsNullOrWhiteSpace(notes))
                        col.Item().Text($"Diễn giải / Ghi chú: {notes}");
                    col.Item().PaddingTop(12).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().Text("Người lập phiếu\n(Ký, ghi rõ họ tên)");
                        row.RelativeItem().AlignCenter().Text("Kế toán trưởng\n(Ký, ghi rõ họ tên)");
                        row.RelativeItem().AlignCenter().Text($"{partnerLabel}\n(Ký, ghi rõ họ tên)");
                    });
                    col.Item().PaddingTop(4).AlignLeft().Text($"Nhân viên lập: {staffName}").FontSize(8.5f).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf(filePath);
    }
}
