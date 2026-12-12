using SupermarketPOS.BusinessLogic.Services;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.WinForms;

public sealed class LoginForm : Form
{
    private readonly IAuthenticationService _authenticationService;
    private readonly ILicenseService _licenseService;
    private readonly TextBox _username = UiHelpers.TextBox();
    private readonly TextBox _password = UiHelpers.TextBox(true);
    private readonly Label _status = UiHelpers.Label(string.Empty, 10);

    public User? AuthenticatedUser { get; private set; }

    public LoginForm(IAuthenticationService authenticationService, ILicenseService licenseService)
    {
        _authenticationService = authenticationService;
        _licenseService = licenseService;
        UiHelpers.ConfigureForm(this, "تسجيل الدخول - SupermarketPOS", 560, 420);
        BuildUi();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(55),
            BackColor = Color.FromArgb(245, 248, 250)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var title = UiHelpers.Label("نظام إدارة السوبر ماركت", 23, FontStyle.Bold);
        title.Dock = DockStyle.Fill;
        root.Controls.Add(title, 0, 0);

        var fields = UiHelpers.FormGrid();
        UiHelpers.AddRow(fields, "اسم المستخدم", _username);
        UiHelpers.AddRow(fields, "كلمة المرور", _password);
        root.Controls.Add(fields, 0, 1);

        var login = UiHelpers.Button("دخول", async (_, _) => await AuthenticateAsync());
        login.DialogResult = DialogResult.None;
        var cancel = UiHelpers.Button("خروج", (_, _) => Close(), Color.FromArgb(120, 50, 50));
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
        buttons.Controls.Add(login);
        buttons.Controls.Add(cancel);
        root.Controls.Add(buttons, 0, 2);

        _status.Dock = DockStyle.Fill;
        _status.ForeColor = Color.DarkRed;
        root.Controls.Add(_status, 0, 3);
        Controls.Add(root);
        AcceptButton = login;
    }

    private async Task AuthenticateAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_username.Text) || string.IsNullOrWhiteSpace(_password.Text))
            {
                _status.Text = "أدخل اسم المستخدم وكلمة المرور";
                return;
            }

            var user = await _authenticationService.AuthenticateAsync(_username.Text.Trim(), _password.Text);
            if (user is null)
            {
                _status.Text = "بيانات الدخول غير صحيحة أو المستخدم غير نشط";
                _password.Clear();
                return;
            }

            if (!_licenseService.IsLicenseValid())
            {
                _status.Text = "الترخيص غير صالح";
                return;
            }

            AuthenticatedUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelpers.ShowError(ex);
        }
    }
}
