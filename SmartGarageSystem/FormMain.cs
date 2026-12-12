using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class FormMain : Form
    {
        MenuStrip menuStrip1;
        ToolStripMenuItem mnuGarage, mnuSpots, mnuCalc, mnuLogout, mnuExit, mnuHelp, mnuAbout;
        StatusStrip statusStrip1;
        ToolStripStatusLabel lblStatus;
        Label lblWelcome, lblSubTitle;
        Button btnOpenSpots, btnOpenCalc, btnExitApp;

        string currentUser;

        public FormMain(string userName)
        {
            InitializeComponent();
            currentUser = userName;
            BuildMainUI();
        }

        public FormMain()
        {
            InitializeComponent();
            currentUser = "Admin";
            BuildMainUI();
        }

        private void BuildMainUI()
        {
            this.Text = "Smart Garage System - Dashboard";
            this.Size = new Size(520, 360);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormClosed += FormMain_FormClosed;

            // بناء شريط القوائم MenuStrip
            menuStrip1 = new MenuStrip();

            mnuSpots = CreateMenuItem("Parking Spots", btnOpenSpots_Click);
            mnuCalc = CreateMenuItem("Subscription Calculator", btnOpenCalc_Click);
            mnuLogout = CreateMenuItem("Logout", mnuLogout_Click);
            mnuExit = CreateMenuItem("Exit", mnuExit_Click);

            mnuGarage = new ToolStripMenuItem("&Garage");
            mnuGarage.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuSpots, mnuCalc, new ToolStripSeparator(), mnuLogout, mnuExit
            });

            mnuAbout = CreateMenuItem("About", mnuAbout_Click);
            mnuHelp = new ToolStripMenuItem("&Help");
            mnuHelp.DropDownItems.Add(mnuAbout);

            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuGarage, mnuHelp });
            this.MainMenuStrip = menuStrip1;

            // شريط الحالة StatusStrip
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel($"Logged in as {currentUser} | {DateTime.Today:dd/MM/yyyy}");
            statusStrip1.Items.Add(lblStatus);

            // الترحيب والأزرار
            lblWelcome = CreateLabel($"Welcome, {currentUser}!", new Point(35, 50), 15, FontStyle.Bold, Color.DarkBlue);
            lblSubTitle = CreateLabel("Select a service from below or from the top menu:", new Point(35, 90), 10, FontStyle.Regular);

            btnOpenSpots = CreateButton("Manage Parking Spots", new Point(35, 135), new Size(200, 55), 10, FontStyle.Bold, btnOpenSpots_Click);
            btnOpenCalc = CreateButton("Subscription Calculator", new Point(260, 135), new Size(200, 55), 10, FontStyle.Bold, btnOpenCalc_Click);
            btnExitApp = CreateButton("Exit System", new Point(350, 225), new Size(110, 35), 9, FontStyle.Regular, mnuExit_Click);

            //Background color application
            Button btnBackground = CreateButton("Change Background", new Point( 35, 225), new Size(200, 35), 9, FontStyle.Regular, btnBackground_Click );


            this.Controls.AddRange(new Control[]
            {
                lblWelcome ,lblSubTitle, 
                btnOpenSpots, btnOpenCalc, btnExitApp, btnBackground,menuStrip1, statusStrip1
            });
        }

        // Helper Functions لتقليل التكرار
        private ToolStripMenuItem CreateMenuItem(string text, EventHandler handler)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text);
            item.Click += handler;
            return item;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private Label CreateLabel(string text, Point loc, float size, FontStyle style, Color? color = null)
        {
            return new Label
            {
                Text = text,
                Location = loc,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color ?? SystemColors.ControlText,
                AutoSize = true
            };
        }

        private Button CreateButton(string text, Point loc, Size size, float fontSize, FontStyle style, EventHandler handler)
        {
            Button btn = new Button
            {
                Text = text,
                Location = loc,
                Size = size,
                Font = new Font("Segoe UI", fontSize, style)
            };
            btn.Click += handler;
            return btn;
        }

        private void OpenChildForm<TForm>(string statusText) where TForm : Form, new()
        {
            lblStatus.Text = statusText;
            using (TForm childForm = new TForm())
            {
                childForm.ShowDialog();
            }
        }

        private void btnOpenSpots_Click(object sender, EventArgs e)
        {
            OpenChildForm<FormSpots>("Opened Parking Spots Manager");
        }

        private void btnOpenCalc_Click(object sender, EventArgs e)
        {
            OpenChildForm<FormCalculator>("Opened Subscription Calculator");
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Smart Garage System v1.0\nCS311 - OOP 2 Project", "About",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnBackground_Click(object sender, EventArgs e)
        {
            ThemeManager.ChangeBackground(this);
        }



    }
}