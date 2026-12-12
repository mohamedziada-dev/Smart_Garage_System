using SupermarketPOS.BusinessLogic.Services;
using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace SupermarketPOS.WinForms;

public sealed class MainDashboardForm : Form
{
    private readonly IServiceProvider _services;
    private readonly User _user;
    private readonly IShiftService _shiftService;
    private readonly Label _status = UiHelpers.Label(string.Empty, 11, FontStyle.Bold);
    private readonly Panel _content = new() { Dock = DockStyle.Fill, Padding = new Padding(20) };
    private Button? _licensingButton;

    public MainDashboardForm(IServiceProvider services, User user, IShiftService shiftService)
    {
        _services = services;
        _user = user;
        _shiftService = shiftService;
        UiHelpers.ConfigureForm(this, "لوحة التحكم - SupermarketPOS", 1280, 800);
        BuildUi();
        Shown += async (_, _) => await RefreshStatusAsync();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(0, 94, 148) };
        var title = UiHelpers.Label($"SupermarketPOS | {_user.FullName} | {_user.Role}", 20, FontStyle.Bold);
        title.ForeColor = Color.White;
        title.Dock = DockStyle.Fill;
        header.Controls.Add(title);
        root.Controls.Add(header, 0, 0);

        var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, AutoScroll = true };
        menu.Controls.Add(UiHelpers.Button("تسجيل الخروج", (_, _) => Close(), Color.FromArgb(120, 50, 50)));
        _licensingButton = UiHelpers.Button("الترخيص", (_, _) => OpenLicense());
        _licensingButton.Visible = _user.Role == UserRole.Admin;
        _licensingButton.Enabled = _user.Role == UserRole.Admin;
        menu.Controls.Add(_licensingButton);
        if (_user.Role is UserRole.Admin or UserRole.Supervisor)
        {
            menu.Controls.Add(UiHelpers.Button("المصروفات", (_, _) => Open<ManagementForm>(ManagementMode.Expenses)));
            menu.Controls.Add(UiHelpers.Button("المشتريات", (_, _) => Open<ManagementForm>(ManagementMode.Purchases)));
            menu.Controls.Add(UiHelpers.Button("المخزون", (_, _) => Open<ManagementForm>(ManagementMode.Inventory)));
            menu.Controls.Add(UiHelpers.Button("الموردون", (_, _) => Open<ManagementForm>(ManagementMode.Suppliers)));
        }
        menu.Controls.Add(UiHelpers.Button("العملاء", (_, _) => Open<ManagementForm>(ManagementMode.Customers)));
        menu.Controls.Add(UiHelpers.Button("نقطة البيع F1", (_, _) => OpenPos()));
        menu.Controls.Add(UiHelpers.Button("الوردية / Z", (_, _) => OpenShift()));
        root.Controls.Add(menu, 0, 1);

        _content.Controls.Add(UiHelpers.Label("مرحباً بك في لوحة التحكم", 24, FontStyle.Bold));
        _status.Dock = DockStyle.Bottom;
        _status.Height = 45;
        root.Controls.Add(_content, 0, 2);
        Controls.Add(root);
    }

    private void OpenLicense()
    {
        if (_user.Role != UserRole.Admin)
            return;

        Open<LicenseForm>();
    }

    private async void OpenPos()
    {
        try
        {
            using var scope = _services.CreateScope();
            var shift = await scope.ServiceProvider.GetRequiredService<IShiftService>().GetCurrentShiftAsync(_user.Id);
            using var form = new PosForm(
                scope.ServiceProvider.GetRequiredService<IPosService>(),
                scope.ServiceProvider.GetRequiredService<IInventoryService>(),
                scope.ServiceProvider.GetRequiredService<IBarcodeParsingService>(),
                scope.ServiceProvider.GetRequiredService<IPaymentService>(),
                scope.ServiceProvider.GetRequiredService<IUnitOfWork>(),
                _user,
                shift);
            form.ShowDialog(this);
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private void OpenShift()
    {
        try
        {
            using var scope = _services.CreateScope();
            using var form = new ShiftForm(scope.ServiceProvider.GetRequiredService<IShiftService>(), _user);
            form.ShowDialog(this);
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private async Task RefreshStatusAsync()
    {
        try
        {
            var shift = await _shiftService.GetCurrentShiftAsync(_user.Id);
            _status.Text = shift is null ? "الحالة: لا توجد وردية مفتوحة" : $"الحالة: الوردية المفتوحة {shift.ShiftNumber}";
            _content.Controls.Add(_status);
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private void Open<T>() where T : Form
    {
        try
        {
            using var scope = _services.CreateScope();
            var form = (T)scope.ServiceProvider.GetRequiredService<T>();
            form.ShowDialog(this);
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }

    private void Open<T>(ManagementMode mode) where T : Form
    {
        try
        {
            using var scope = _services.CreateScope();
            var form = new ManagementForm(scope.ServiceProvider.GetRequiredService<IUnitOfWork>(), mode, _user);
            form.ShowDialog(this);
        }
        catch (Exception ex) { UiHelpers.ShowError(ex); }
    }
}
