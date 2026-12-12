//Mohamed elsayed updated 2024-06-10
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class Form1 : Form
    {
        Label lblTitle, lblUser, lblPass, lblAttempts;
        TextBox txtUser, txtPass;
        Button btnLogin;

        int attempts = 3;

        public static List<string> usersList = new List<string>() { "admin" };
        public static List<string> passList = new List<string>() { "1234" };

        // Delegate للتحقق من صحة بيانات الدخول
        private delegate bool CredentialValidator(string username, string password);

        public Form1()
        {
            InitializeComponent();
            BuildLoginUI();
        }

        private void BuildLoginUI()
        {
            this.Text = "Smart Garage - Login";
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            lblTitle = CreateLabel("Smart Garage System", new Point(95, 20), 14, FontStyle.Bold, Color.DarkBlue);

            AddInputRow("Username:", 75, "txtUser", out lblUser, out txtUser);
            AddInputRow("Password:", 120, "txtPass", out lblPass, out txtPass, '*');

            btnLogin = new Button
            {
                Name = "btnLogin",
                Text = "Login",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(95, 35),
                Location = new Point(140, 165)
            };
            btnLogin.Click += btnLogin_Click;

            lblAttempts = CreateLabel("", new Point(140, 215), 9, FontStyle.Bold, Color.Red);
            lblAttempts.Name = "lblAttempts";

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblUser, txtUser, lblPass, txtPass, btnLogin, lblAttempts
            });
        }

        // Helper Functions لتقليل التكرار في بناء الواجهة
        private Label CreateLabel(string text, Point loc, float size = 10f, FontStyle style = FontStyle.Regular, Color? color = null)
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void AddInputRow(string labelText, int y, string txtName, out Label lbl, out TextBox txt, char? pwdChar = null)
        {
            lbl = CreateLabel(labelText, new Point(40, y));
            txt = new TextBox
            {
                Name = txtName,
                Font = new Font("Segoe UI", 10),
                Size = new Size(200, 25),
                Location = new Point(140, y - 3)
            };
            if (pwdChar.HasValue) txt.PasswordChar = pwdChar.Value;
        }

        private bool IsValidUser(string username, string password)
        {
            for (int i = 0; i < usersList.Count; i++)
            {
                if (usersList[i] == username && passList[i] == password)
                    return true;
            }
            return false;
        }

        private void HandleFailedLogin()
        {
            attempts--;
            lblAttempts.Text = $"Attempts left: {attempts}";
            txtPass.Clear();
            txtPass.Focus();

            if (attempts == 0)
            {
                btnLogin.Enabled = false;
                MessageBox.Show("Too many attempts. Login locked.", "Locked",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim().ToLower();
            string pass = txtPass.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter username and password.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CredentialValidator validator = IsValidUser;

            if (validator(user, pass))
            {
                MessageBox.Show("Login successful!", "Welcome",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormMain main = new FormMain(txtUser.Text.Trim());
                main.Show();
                this.Hide();
            }
            else
            {
                HandleFailedLogin();
            }
        }



       

    }
}