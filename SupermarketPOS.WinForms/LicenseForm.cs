using SupermarketPOS.BusinessLogic.Services;

namespace SupermarketPOS.WinForms;

public sealed class LicenseForm : Form
{
    private readonly ILicenseService _licenseService;
    private readonly TextBox _key = UiHelpers.TextBox();
    private readonly Label _hardware = UiHelpers.Label(string.Empty, 10);
    private readonly Label _status = UiHelpers.Label(string.Empty, 11, FontStyle.Bold);

    public LicenseForm(ILicenseService licenseService)
    {
        _licenseService = licenseService;
        UiHelpers.ConfigureForm(this, "تفعيل الترخيص", 650, 400);
        BuildUi();
    }

    private void BuildUi()
    {
        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
        var title = UiHelpers.Label("تفعيل ترخيص SupermarketPOS", 20, FontStyle.Bold);
        title.Dock = DockStyle.Top; title.Height = 55; root.Controls.Add(title);
        _hardware.Text = $"معرّف الجهاز: {_licenseService.GetHardwareId()}";
        _hardware.Dock = DockStyle.Top; _hardware.Height = 45; root.Controls.Add(_hardware);
        var grid = UiHelpers.FormGrid();
        UiHelpers.AddRow(grid, "مفتاح الترخيص", _key);
        root.Controls.Add(grid);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
        buttons.Controls.Add(UiHelpers.Button("تفعيل", (_, _) => ActivateLicense()));
        buttons.Controls.Add(UiHelpers.Button("نسخ معرّف الجهاز", (_, _) => Clipboard.SetText(_licenseService.GetHardwareId())));
        root.Controls.Add(buttons);
        _status.Dock = DockStyle.Bottom; _status.Height = 45; root.Controls.Add(_status);
        Controls.Add(root);
    }

    private void ActivateLicense()
    {
        var valid = _licenseService.ValidateLicense(_licenseService.GetHardwareId(), _key.Text.Trim());
        _status.Text = valid ? "تم تفعيل الترخيص بنجاح" : "مفتاح الترخيص غير صحيح";
        _status.ForeColor = valid ? Color.DarkGreen : Color.DarkRed;
    }
}
