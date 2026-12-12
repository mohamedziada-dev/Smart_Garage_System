using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.WinForms;

public enum ManagementMode
{
    Inventory,
    Purchases,
    Suppliers,
    Customers,
    Expenses
}

public sealed class ManagementForm : Form
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ManagementMode _mode;
    private readonly User _user;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly Label _status = UiHelpers.Label(string.Empty);

    public ManagementForm(IUnitOfWork unitOfWork, ManagementMode mode, User user)
    {
        _unitOfWork = unitOfWork;
        _mode = mode;
        _user = user;
        UiHelpers.ConfigureForm(this, Title(mode), 1200, 720);
        BuildUi();
        Shown += async (_, _) => await LoadDataAsync();
    }

    private static string Title(ManagementMode mode) => mode switch
    {
        ManagementMode.Inventory => "إدارة المخزون والأصناف",
        ManagementMode.Purchases => "المشتريات",
        ManagementMode.Suppliers => "الموردون",
        ManagementMode.Customers => "العملاء والحسابات",
        _ => "المصروفات"
    };

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var title = UiHelpers.Label(Title(_mode), 20, FontStyle.Bold);
        title.Dock = DockStyle.Fill;
        root.Controls.Add(title, 0, 0);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        actions.Controls.Add(UiHelpers.Button("تحديث", async (_, _) => await LoadDataAsync()))
;
        actions.Controls.Add(UiHelpers.Button("إضافة", async (_, _) => await AddAsync(), Color.FromArgb(25, 125, 70)));
        if (_mode is ManagementMode.Inventory or ManagementMode.Customers or ManagementMode.Suppliers)
            actions.Controls.Add(UiHelpers.Button("تعطيل المحدد", async (_, _) => await DeactivateAsync(), Color.FromArgb(150, 75, 35)));
        root.Controls.Add(actions, 0, 1);
        root.Controls.Add(_grid, 0, 2);
        _status.Dock = DockStyle.Bottom;
        Controls.Add(root);
        Controls.Add(_status);
    }

    private async Task LoadDataAsync()
    {
        try
        {
            _grid.DataSource = _mode switch
            {
                ManagementMode.Inventory => (await _unitOfWork.ProductRepository.GetActiveProductsAsync()).Select(p => new { p.Id, Barcode = p.Barcode, الاسم = p.NameArabic, الفئة = p.Category, السعر = p.SellingPrice, المخزون = p.StockQuantity, الحد_الأدنى = p.MinimumStockLevel }).ToList(),
                ManagementMode.Suppliers => (await _unitOfWork.SupplierRepository.GetActiveSuppliesAsync()).Select(s => new { s.Id, الاسم = s.Name, المسؤول = s.ContactPerson, الهاتف = s.PhoneNumber, الرصيد = s.Balance }).ToList(),
                ManagementMode.Customers => (await _unitOfWork.CustomerRepository.GetActiveCustomersAsync()).Select(c => new { c.Id, الاسم = c.Name, الهاتف = c.PhoneNumber, الحد_الائتماني = c.CreditLimit, الرصيد = c.OutstandingBalance }).ToList(),
                ManagementMode.Purchases => (await _unitOfWork.PurchaseInvoices.GetAllAsync()).Select(p => new { p.Id, الرقم = p.PurchaseInvoiceNumber, التاريخ = p.PurchaseDate, المورد = p.SupplierId, الإجمالي = p.TotalAmount, الحالة = p.Status }).ToList(),
                _ => (await _unitOfWork.Expenses.GetAllAsync()).OrderByDescending(e => e.ExpenseDate).Select(e => new { e.Id, الوصف = e.Description, المبلغ = e.Amount, الفئة = e.Category, التاريخ = e.ExpenseDate, معتمد = e.IsApproved }).ToList()
            };
            _status.Text = $"عدد السجلات: {_grid.Rows.Count}";
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private async Task AddAsync()
    {
        try
        {
            switch (_mode)
            {
                case ManagementMode.Inventory:
                    var product = new Product
                    {
                        Barcode = Ask("الباركود"), NameArabic = Ask("اسم الصنف بالعربية"), NameEnglish = Ask("اسم الصنف بالإنجليزية"), Category = Ask("الفئة"),
                        SellingPrice = AskDecimal("سعر البيع"), CostPrice = AskDecimal("سعر التكلفة"), StockQuantity = AskInt("الرصيد"), MinimumStockLevel = AskInt("الحد الأدنى"), MaxStock = AskInt("الحد الأقصى"), SupplierId = AskInt("رقم المورد")
                    };
                    await _unitOfWork.Products.AddAsync(product); await _unitOfWork.Products.SaveChangesAsync(); break;
                case ManagementMode.Suppliers:
                    await _unitOfWork.Suppliers.AddAsync(new Supplier { Name = Ask("اسم المورد"), ContactPerson = Ask("مسؤول الاتصال"), PhoneNumber = Ask("الهاتف"), Email = Ask("البريد"), Address = Ask("العنوان"), TaxId = Ask("الرقم الضريبي") });
                    await _unitOfWork.Suppliers.SaveChangesAsync(); break;
                case ManagementMode.Customers:
                    await _unitOfWork.Customers.AddAsync(new Customer { Name = Ask("اسم العميل"), PhoneNumber = Ask("الهاتف"), Address = Ask("العنوان"), CreditLimit = AskDecimal("حد الائتمان") });
                    await _unitOfWork.Customers.SaveChangesAsync(); break;
                case ManagementMode.Expenses:
                    await _unitOfWork.Expenses.AddAsync(new Expense { Description = Ask("الوصف"), Amount = AskDecimal("المبلغ"), Category = (ExpenseCategory)AskInt("الفئة من 1 إلى 11"), ShiftId = null, Reference = Ask("المرجع") });
                    await _unitOfWork.Expenses.SaveChangesAsync(); break;
                case ManagementMode.Purchases:
                    var supplierId = AskInt("رقم المورد");
                    await _unitOfWork.PurchaseInvoices.AddAsync(new PurchaseInvoice { PurchaseInvoiceNumber = Ask("رقم فاتورة الشراء"), SupplierId = supplierId, TotalAmount = AskDecimal("الإجمالي"), SubTotal = AskDecimal("الإجمالي قبل الضريبة"), Status = PurchaseInvoiceStatus.Pending });
                    await _unitOfWork.PurchaseInvoices.SaveChangesAsync(); break;
            }
            await LoadDataAsync();
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private async Task DeactivateAsync()
    {
        if (_grid.CurrentRow?.Cells["Id"].Value is not int id) return;
        switch (_mode)
        {
            case ManagementMode.Inventory:
                var product = await _unitOfWork.Products.GetByIdAsync(id); if (product is not null) { product.IsActive = false; _unitOfWork.Products.Update(product); await _unitOfWork.Products.SaveChangesAsync(); } break;
            case ManagementMode.Suppliers:
                var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id); if (supplier is not null) { supplier.IsActive = false; _unitOfWork.Suppliers.Update(supplier); await _unitOfWork.Suppliers.SaveChangesAsync(); } break;
            case ManagementMode.Customers:
                var customer = await _unitOfWork.Customers.GetByIdAsync(id); if (customer is not null) { customer.IsActive = false; _unitOfWork.Customers.Update(customer); await _unitOfWork.Customers.SaveChangesAsync(); } break;
        }
        await LoadDataAsync();
    }

    private static string Ask(string caption)
    {
        using var form = new Form
        {
            Text = "إضافة سجل",
            Width = 430,
            Height = 170,
            StartPosition = FormStartPosition.CenterParent,
            RightToLeft = RightToLeft.Yes,
            RightToLeftLayout = true
        };
        var input = UiHelpers.TextBox();
        var ok = UiHelpers.Button("موافق", (_, _) => form.DialogResult = DialogResult.OK);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Padding = new Padding(12) };
        layout.Controls.Add(UiHelpers.Label(caption), 0, 0);
        var row = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        row.Controls.Add(input);
        row.Controls.Add(ok);
        layout.Controls.Add(row, 0, 1);
        form.Controls.Add(layout);
        return form.ShowDialog() == DialogResult.OK ? input.Text.Trim() : string.Empty;
    }

    private static decimal AskDecimal(string caption) => decimal.TryParse(Ask(caption), out var value) ? value : 0;
    private static int AskInt(string caption) => int.TryParse(Ask(caption), out var value) ? value : 0;
}
