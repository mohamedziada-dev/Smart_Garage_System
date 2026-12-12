using SupermarketPOS.BusinessLogic.Services;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.WinForms;

public sealed class ShiftForm : Form
{
    private readonly IShiftService _shiftService;
    private readonly User _user;
    private readonly TextBox _opening = UiHelpers.TextBox();
    private readonly TextBox _actual = UiHelpers.TextBox();
    private readonly Label _current = UiHelpers.Label(string.Empty, 12, FontStyle.Bold);
    private readonly Label _report = UiHelpers.Label(string.Empty, 11);
    private Shift? _shift;

    public ShiftForm(IShiftService shiftService, User user)
    {
        _shiftService = shiftService;
        _user = user;
        UiHelpers.ConfigureForm(this, "الوردية والتقرير Z", 720, 560);
        BuildUi();
        Shown += async (_, _) => await LoadCurrentAsync();
    }

    private void BuildUi()
    {
        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), AutoScroll = true };
        var title = UiHelpers.Label("إدارة الوردية والتقرير اليومي", 20, FontStyle.Bold);
        title.Dock = DockStyle.Top;
        title.Height = 50;
        root.Controls.Add(title);

        var grid = UiHelpers.FormGrid();
        UiHelpers.AddRow(grid, "الرصيد الافتتاحي", _opening);
        UiHelpers.AddRow(grid, "النقدية الفعلية عند الإغلاق", _actual);
        root.Controls.Add(grid);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
        buttons.Controls.Add(UiHelpers.Button("فتح الوردية", async (_, _) => await OpenAsync()));
        buttons.Controls.Add(UiHelpers.Button("إغلاق الوردية وإصدار Z", async (_, _) => await CloseAsync(), Color.FromArgb(150, 75, 35)));
        root.Controls.Add(buttons);

        _current.Dock = DockStyle.Top;
        _current.Height = 55;
        root.Controls.Add(_current);
        _report.Dock = DockStyle.Top;
        _report.AutoSize = false;
        _report.Height = 220;
        _report.TextAlign = ContentAlignment.TopRight;
        root.Controls.Add(_report);
        Controls.Add(root);
    }

    private async Task LoadCurrentAsync()
    {
        try
        {
            _shift = await _shiftService.GetCurrentShiftAsync(_user.Id);
            _current.Text = _shift is null ? "لا توجد وردية مفتوحة" : $"الوردية الحالية: {_shift.ShiftNumber} - بدأت {_shift.OpenedAt.ToLocalTime():g}";
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private async Task OpenAsync()
    {
        if (!decimal.TryParse(_opening.Text, out var amount) || amount < 0)
        {
            UiHelpers.ShowInfo("أدخل رصيداً افتتاحياً صحيحاً");
            return;
        }
        try
        {
            _shift = await _shiftService.OpenShiftAsync(_user.Id, amount);
            _current.Text = $"الوردية الحالية: {_shift.ShiftNumber}";
            UiHelpers.ShowInfo("تم فتح الوردية بنجاح");
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private async Task CloseAsync()
    {
        if (_shift is null)
        {
            UiHelpers.ShowInfo("لا توجد وردية مفتوحة لهذا المستخدم");
            return;
        }
        if (!decimal.TryParse(_actual.Text, out var amount) || amount < 0)
        {
            UiHelpers.ShowInfo("أدخل النقدية الفعلية بشكل صحيح");
            return;
        }
        try
        {
            var closed = await _shiftService.CloseShiftAsync(_shift.Id, amount);
            _report.Text = $"تقرير Z\n\nرقم الوردية: {closed.ShiftNumber}\nعدد المعاملات: {closed.TotalTransactions}\nإجمالي المبيعات: {closed.TotalSales:N2}\nالخصومات: {closed.TotalDiscounts:N2}\nالضريبة: {closed.TotalTax:N2}\nالنقدية المتوقعة: {closed.ExpectedCashBalance:N2}\nالنقدية الفعلية: {closed.ActualCashBalance:N2}\nالفرق: {closed.CashVariance:N2}";
            _shift = null;
            _current.Text = "تم إغلاق الوردية";
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }
}
