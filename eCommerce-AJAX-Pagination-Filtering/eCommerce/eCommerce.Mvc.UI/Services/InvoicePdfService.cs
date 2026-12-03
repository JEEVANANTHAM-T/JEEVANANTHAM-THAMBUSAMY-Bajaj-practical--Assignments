
using eCommerce.Domain.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace eCommerce.Mvc.UI.Services;

public class InvoicePdfService
{
    public byte[] GenerateInvoicePdf(OrderReceiptViewModel receipt)
    {
        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(35);
                page.DefaultTextStyle(x => x.FontSize(10));

                // HEADER
                page.Header().Column(column =>
                {
                    column.Item()
                        .Text("eCommerce.")
                        .FontSize(25)
                        .Bold()
                        .FontColor(Colors.DeepPurple.Medium);

                    column.Item()
                        .Text("INVOICE / PAYMENT RECEIPT")
                        .FontSize(16)
                        .Bold();
                });

                // CONTENT
                page.Content()
                    .PaddingVertical(20)
                    .Column(column =>
                    {
                        column.Spacing(12);

                        // ORDER INFORMATION
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(info =>
                            {
                                info.Item().Text("BILL TO").Bold();
                                info.Item().Text(receipt.CustomerName);
                                info.Item().Text(receipt.CustomerEmail);
                            });

                            row.RelativeItem().AlignRight().Column(info =>
                            {
                                info.Item().Text("INVOICE DETAILS").Bold();
                                info.Item().Text(
                                    $"Invoice No: {receipt.OrderNumber}");

                                info.Item().Text(
                                    $"Date: {receipt.CreatedAtUtc:dd MMM yyyy}");

                                info.Item().Text(
                                    $"Payment ID: {receipt.RazorpayPaymentId}");
                            });
                        });

                        column.Item()
                            .LineHorizontal(1)
                            .LineColor(Colors.Grey.Lighten2);

                        // PRODUCT TABLE
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1.5f);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle)
                                    .Text("Product").Bold();

                                header.Cell().Element(CellStyle)
                                    .AlignRight().Text("Qty").Bold();

                                header.Cell().Element(CellStyle)
                                    .AlignRight().Text("Size").Bold();

                                header.Cell().Element(CellStyle)
                                    .AlignRight().Text("Total").Bold();
                            });

                            foreach (var item in receipt.Items)
                            {
                                table.Cell().Element(CellStyle)
                                    .Text(item.ProductName);

                                table.Cell().Element(CellStyle)
                                    .AlignRight()
                                    .Text(item.Quantity.ToString());

                                table.Cell().Element(CellStyle)
                                    .AlignRight()
                                    .Text(item.Size.ToString());

                                table.Cell().Element(CellStyle)
                                    .AlignRight()
                                    .Text($"{receipt.Currency} {item.LineTotal:N2}");
                            }
                        });

                        // AMOUNT SUMMARY
                        column.Item().AlignRight().Column(summary =>
                        {
                            summary.Spacing(6);

                            summary.Item().Text(
                                $"Subtotal: {receipt.Currency} {receipt.Subtotal:N2}");

                            summary.Item().Text(
                                $"Discount: {receipt.Currency} {receipt.DiscountAmount:N2}");

                            summary.Item()
                                .Text(
                                    $"Grand Total: {receipt.Currency} {receipt.TotalAmount:N2}")
                                .FontSize(15)
                                .Bold()
                                .FontColor(Colors.Green.Darken2);
                        });

                        column.Item()
                            .LineHorizontal(1)
                            .LineColor(Colors.Grey.Lighten2);

                        column.Item()
                            .AlignCenter()
                            .Text("Payment successfully received. Thank you for shopping with us!")
                            .Bold();
                    });

                // FOOTER
                page.Footer()
                    .AlignCenter()
                    .Text("This is a computer-generated invoice.")
                    .FontSize(8)
                    .FontColor(Colors.Grey.Medium);
            });
        }).GeneratePdf();
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container
            .PaddingVertical(8)
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2);
    }
}
