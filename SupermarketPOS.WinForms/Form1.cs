namespace SupermarketPOS.WinForms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        this.Text = "SupermarketPOS - نظام إدارة السوبر ماركت";
        this.Size = new Size(1200, 800);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        // Create main layout
        var mainPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SystemColors.Control
        };

        // Header
        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 80,
            BackColor = Color.DarkBlue
        };

        var titleLabel = new Label
        {
            Text = "نظام إدارة السوبر ماركت - SupermarketPOS",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            Dock = DockStyle.Top,
            TextAlign = ContentAlignment.MiddleCenter,
            Height = 80
        };
        headerPanel.Controls.Add(titleLabel);

        // Content area with welcome message
        var contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            BackColor = SystemColors.Control
        };

        var welcomeLabel = new Label
        {
            Text = "مرحباً بك في نظام إدارة السوبر ماركت\n\nSystem Successfully Initialized\n\nThe database has been created and seed data has been loaded.\n\nThis is a placeholder for the main POS interface.",
            Font = new Font("Segoe UI", 14),
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 200,
            TextAlign = ContentAlignment.TopCenter,
            Padding = new Padding(10)
        };

        contentPanel.Controls.Add(welcomeLabel);

        mainPanel.Controls.Add(contentPanel);
        mainPanel.Controls.Add(headerPanel);

        this.Controls.Add(mainPanel);
    }
}
