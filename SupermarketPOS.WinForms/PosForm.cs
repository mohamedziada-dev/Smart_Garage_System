using SupermarketPOS.BusinessLogic.Services;
using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;
using SupermarketPOS.Domain.ValueObjects;

namespace SupermarketPOS.WinForms;

public sealed class PosForm : Form
{
    private readonly IPosService _posService;
    private readonly IInventoryService _inventoryService;
    private readonly IBarcodeParsingService _barcodeService;
    private readonly IPaymentService _paymentService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly User _user;
    private readonly Shift? _shift;
    private readonly TextBox _barcode = UiHelpers.TextBox();
    private readonly NumericUpDown _quantity = new() { Minimum = 0.001m, Maximum = 100000, DecimalPlaces = 3, Value = 1, Width = 120, Height = 34 };
    private readonly DataGridView _lines = new() { Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    private readonly Label _total = UiHelpers.Label("الإجمالي: 0.00", 18, FontStyle.Bold);
    private readonly Label _message = UiHelpers.Label(string.Empty, 10);
    private Invoice? _invoice;

    public PosForm(IPosService posService, IInventoryService inventoryService, IBarcodeParsingService barcodeService, IPaymentService paymentService, IUnitOfWork unitOfWork, User user, Shift? shift = null)
    {
        _posService = posService;
        _inventoryService = inventoryService;
        _barcodeService = barcodeService;
        _paymentService = paymentService;
        _unitOfWork = unitOfWork;
        _user = user;
        _shift = shift;
        UiHelpers.ConfigureForm(this, "نقطة البيع السريعة - F1", 1250, 780);
        BuildUi();
        Shown += async (_, _) => await StartInvoiceAsync();
        KeyDown += PosForm_KeyDown;
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));

        var title = UiHelpers.Label("نقطة البيع - امسح الباركود ثم اضغط Enter", 20, FontStyle.Bold);
        title.Dock = DockStyle.Fill;
        root.Controls.Add(title, 0, 0);

        var input = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        input.Controls.Add(UiHelpers.Label("الباركود", 12, FontStyle.Bold));
        _barcode.Width = 300;
        _barcode.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AddBarcodeAsync(); } };
        input.Controls.Add(_barcode);
        input.Controls.Add(UiHelpers.Label("الكمية", 12, FontStyle.Bold));
        input.Controls.Add(_quantity);
        input.Controls.Add(UiHelpers.Button("إضافة F2", async (_, _) => await AddBarcodeAsync()));
        input.Controls.Add(UiHelpers.Button("حذف F3", async (_, _) => await RemoveSelectedAsync(), Color.FromArgb(150, 75, 35)));
        root.Controls.Add(input, 0, 1);

        ConfigureGrid();
        root.Controls.Add(_lines, 0, 2);

        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        footer.Controls.Add(UiHelpers.Button("دفع F4", async (_, _) => await PayAsync(PaymentMethod.Cash)));
        footer.Controls.Add(UiHelpers.Button("بطاقة F5", async (_, _) => await PayAsync(PaymentMethod.BankCard)));
        footer.Controls.Add(UiHelpers.Button("تقسيط/آجل F6", async (_, _) => await PayAsync(PaymentMethod.CustomerCredit)));
        footer.Controls.Add(UiHelpers.Button("تقسيم F7", async (_, _) => await SplitAsync()));
        footer.Controls.Add(UiHelpers.Button("تعليق F8", async (_, _) => await HoldAsync()));
        footer.Controls.Add(UiHelpers.Button("استرجاع F9", async (_, _) => await RecallAsync()));
        footer.Controls.Add(_total);
        footer.Controls.Add(_message);
        root.Controls.Add(footer, 0, 3);
        Controls.Add(root);
    }

    private void ConfigureGrid()
    {
        _lines.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الصنف", DataPropertyName = "Name", Width = 300 });
        _lines.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الكمية", DataPropertyName = "Quantity", Width = 100 });
        _lines.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "السعر", DataPropertyName = "Price", Width = 120 });
        _lines.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الإجمالي", DataPropertyName = "LineTotal", Width = 140 });
    }

    private async Task StartInvoiceAsync()
    {
        try
        {
            _invoice = await _posService.CreateNewInvoiceAsync(_user.Id, shiftId: _shift?.Id);
            _barcode.Focus();
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private async Task AddBarcodeAsync()
    {
        if (_invoice is null || string.IsNullOrWhiteSpace(_barcode.Text)) return;
        try
        {
            var code = _barcode.Text.Trim();
            var quantity = _quantity.Value;
            var product = await _inventoryService.GetProductByBarcodeAsync(code);
            if (product is null)
            {
                var parsed = _barcodeService.ParseElectronicScaleBarcode(code);
                if (!parsed.IsValid || string.IsNullOrWhiteSpace(parsed.ItemPluCode))
                {
                    _message.Text = "الصنف غير موجود أو باركود غير صالح";
                    return;
                }
                product = await _inventoryService.GetProductByBarcodeAsync(parsed.ItemPluCode);
                if (product is null)
                {
                    _message.Text = $"لم يتم العثور على PLU {parsed.ItemPluCode}";
                    return;
                }
                quantity = parsed.WeightOrPrice ?? 0;
                if (quantity <= 0)
                {
                    _message.Text = "قيمة الوزن أو السعر غير صالحة";
                    return;
                }
            }

            var unitPrice = product.SellingPrice;
            var selectedUnit = product.Units.FirstOrDefault(u => u.Barcode == code);
            if (selectedUnit is not null) unitPrice = selectedUnit.Price;
            await _posService.AddLineItemAsync(_invoice.Id, product.Id, quantity, unitPrice);
            await ReloadInvoiceAsync();
            _barcode.Clear();
            _quantity.Value = 1;
            _message.Text = "تمت الإضافة";
        }
        catch (Exception ex) { _message.Text = ex.Message; }
    }

    private async Task ReloadInvoiceAsync()
    {
        if (_invoice is null) return;
        _invoice = await _posService.GetInvoiceDraftAsync(_invoice.Id);
        if (_invoice is null) return;
        _lines.DataSource = _invoice.Lines.Select(line => new
        {
            Name = line.Product?.NameArabic ?? $"صنف #{line.ProductId}",
            line.Quantity,
            Price = line.UnitPrice,
            line.LineTotal
        }).ToList();
        _total.Text = $"الإجمالي: {_invoice.TotalAmount:N2}";
    }

    private async Task RemoveSelectedAsync()
    {
        if (_invoice is null || _lines.CurrentRow?.Index < 0) return;
        try
        {
            var line = _invoice.Lines.ElementAtOrDefault(_lines.CurrentRow!.Index);
            if (line is null) return;
            await _posService.RemoveLineItemAsync(line.Id);
            await ReloadInvoiceAsync();
        }
        catch (Exception ex) { _message.Text = ex.Message; }
    }

    private async Task PayAsync(PaymentMethod method)
    {
        if (_invoice is null) return;
        if (method == PaymentMethod.CustomerCredit)
        {
            var customerIdText = Prompt("رقم العميل", "الدفع الآجل");
            if (!int.TryParse(customerIdText, out var customerId)) return;
            var customer = await _unitOfWork.CustomerRepository.GetWithDetailsAsync(customerId);
            if (customer is null) { _message.Text = "العميل غير موجود"; return; }
            await _paymentService.ProcessCustomerCreditPaymentAsync(_invoice, customer);
        }
        else
        {
            var amountText = Prompt($"المبلغ ({_invoice.TotalAmount:N2})", "الدفع");
            if (!decimal.TryParse(amountText, out var amount)) return;
            await _paymentService.ProcessPaymentAsync(_invoice, new InvoicePayment { Method = method, Amount = amount });
        }
        await _posService.CompleteInvoiceAsync(_invoice.Id);
        UiHelpers.ShowInfo("تم إتمام الفاتورة");
        await StartInvoiceAsync();
    }

    private async Task SplitAsync()
    {
        if (_invoice is null) return;
        var cashText = Prompt("المبلغ النقدي", "دفع مقسم");
        var cardText = Prompt("المبلغ بالبطاقة", "دفع مقسم");
        if (!decimal.TryParse(cashText, out var cash) || !decimal.TryParse(cardText, out var card)) return;
        try
        {
            await _paymentService.ProcessSplitPaymentAsync(_invoice, cash, card);
            await _posService.CompleteInvoiceAsync(_invoice.Id);
            await StartInvoiceAsync();
        }
        catch (Exception ex) { _message.Text = ex.Message; }
    }

    private async Task HoldAsync()
    {
        if (_invoice is null) return;
        await _posService.HoldInvoiceAsync(_invoice.Id, "تعليق من شاشة البيع");
        UiHelpers.ShowInfo("تم تعليق الفاتورة");
        await StartInvoiceAsync();
    }

    private async Task RecallAsync()
    {
        var held = await _posService.GetPendingHeldInvoicesAsync();
        if (held.Count == 0) { _message.Text = "لا توجد فواتير معلقة"; return; }
        var choice = Prompt("أدخل رقم الفاتورة الداخلي: " + string.Join(", ", held.Select(x => x.Id)), "استرجاع فاتورة");
        if (!int.TryParse(choice, out var id)) return;
        var selected = held.FirstOrDefault(x => x.Id == id);
        if (selected is null) return;
        await _posService.RecallInvoiceAsync(selected.Id);
        _invoice = await _posService.GetInvoiceDraftAsync(selected.Id);
        await ReloadInvoiceAsync();
    }

    private void PosForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F1) _barcode.Focus();
        else if (e.KeyCode == Keys.F2) _ = AddBarcodeAsync();
        else if (e.KeyCode == Keys.F3) _ = RemoveSelectedAsync();
        else if (e.KeyCode == Keys.F4) _ = PayAsync(PaymentMethod.Cash);
        else if (e.KeyCode == Keys.F5) _ = PayAsync(PaymentMethod.BankCard);
        else if (e.KeyCode == Keys.F6) _ = PayAsync(PaymentMethod.CustomerCredit);
        else if (e.KeyCode == Keys.F7) _ = SplitAsync();
        else if (e.KeyCode == Keys.F8) _ = HoldAsync();
        else if (e.KeyCode == Keys.F9) _ = RecallAsync();
    }

    private static string? Prompt(string message, string title)
    {
        using var form = new Form { Text = title, Width = 420, Height = 170, StartPosition = FormStartPosition.CenterParent, RightToLeft = RightToLeft.Yes, RightToLeftLayout = true };
        var box = UiHelpers.TextBox();
        var ok = UiHelpers.Button("موافق", (_, _) => form.DialogResult = DialogResult.OK);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(12) };
        layout.Controls.Add(UiHelpers.Label(message), 0, 0);
        var row = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        row.Controls.Add(box); row.Controls.Add(ok); layout.Controls.Add(row, 0, 1);
        form.Controls.Add(layout);
        return form.ShowDialog() == DialogResult.OK ? box.Text : null;
    }
}
