using System.Drawing.Printing;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.WinForms;

public sealed class ReceiptPrinter
{
    public bool Print(Invoice invoice, string storeName = "SupermarketPOS")
    {
        using var document = new PrintDocument();
        document.DefaultPageSettings.PaperSize = new PaperSize("Receipt80mm", 315, 1000);
        document.DefaultPageSettings.Margins = new Margins(8, 8, 8, 8);
        document.PrintPage += (_, e) => DrawReceipt(e.Graphics!, invoice, storeName);
        try
        {
            document.Print();
            return true;
        }
        catch (InvalidPrinterException)
        {
            return false;
        }
    }

    private static void DrawReceipt(Graphics graphics, Invoice invoice, string storeName)
    {
        using var titleFont = new Font("Tahoma", 11, FontStyle.Bold);
        using var bodyFont = new Font("Tahoma", 8);
        var width = graphics.VisibleClipBounds.Width;
        var y = 0f;
        void Center(string text, Font font)
        {
            var size = graphics.MeasureString(text, font);
            graphics.DrawString(text, font, Brushes.Black, Math.Max(0, (width - size.Width) / 2), y);
            y += size.Height + 3;
        }
        Center(storeName, titleFont);
        Center("فاتورة مبيعات", bodyFont);
        Center(invoice.InvoiceNumber, bodyFont);
        y += 4;
        foreach (var line in invoice.Lines)
        {
            var name = line.Product?.NameArabic ?? $"صنف {line.ProductId}";
            var text = $"{name}  {line.Quantity:0.###} × {line.UnitPrice:N2} = {line.LineTotal:N2}";
            graphics.DrawString(text, bodyFont, Brushes.Black, 0, y);
            y += bodyFont.GetHeight(graphics) + 2;
        }
        y += 5;
        graphics.DrawString($"الإجمالي: {invoice.TotalAmount:N2}", titleFont, Brushes.Black, 0, y);
        y += titleFont.GetHeight(graphics) + 5;
        graphics.DrawString($"التاريخ: {invoice.InvoiceDate.ToLocalTime():g}", bodyFont, Brushes.Black, 0, y);
    }
}
