using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class FormSpots : Form
    {
        Label lblTitle, lblSpot, lblDriver, lblPlate, lblPhone, lblDateOccupied, lblDateAvailable, lblPrice, lblInfo;
        ComboBox cboSpot;
        TextBox txtDriver, txtPlate, txtPhone, txtSearch;
        DateTimePicker dtpOccupied, dtpAvailable;
        NumericUpDown nudPrice;
        Button btnBook, btnUpdate, btnLeave, btnFind, btnClose;
        DataGridView dgvSpots;

        // Delegate لتطبيق منطق مشترك على صفوف الجدول (حجز / تعديل / إخلاء)
        private delegate void SpotRowAction(DataGridViewRow row);

        public FormSpots()
        {
            InitializeComponent();

            BuildSpotsUI();
            LoadInitialSpots();
        }

        private void BuildSpotsUI()
        {
            this.Text = "Smart Garage - Parking Spots Manager";
            this.Size = new Size(840, 510);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            lblTitle = CreateLabel("Parking Spots & Live Availability", new Point(25, 15), 13, FontStyle.Bold, Color.DarkBlue);

            // الصف الأول: Spot, Driver Name, Car Plate, Phone Number
            lblSpot = CreateLabel("Spot:", new Point(25, 52));
            cboSpot = new ComboBox { Name = "cboSpot", DropDownStyle = ComboBoxStyle.DropDownList, Size = new Size(85, 25), Location = new Point(25, 72) };
            cboSpot.Items.AddRange(new object[] { "A1", "A2", "A3", "B1", "B2", "B3" });
            cboSpot.SelectedIndex = 0;

            lblDriver = CreateLabel("Driver Name:", new Point(125, 52));
            txtDriver = CreateTextBox("txtDriver", new Point(125, 72), 175);

            lblPlate = CreateLabel("Car Plate:", new Point(315, 52));
            txtPlate = CreateTextBox("txtPlate", new Point(315, 72), 145);

            lblPhone = CreateLabel("Phone Number:", new Point(475, 52));
            txtPhone = CreateTextBox("txtPhone", new Point(475, 72), 165);

            // الصف الثاني: Date Occupied, Date Available, Price
            lblDateOccupied = CreateLabel("Date Occupied:", new Point(25, 107));
            dtpOccupied = CreateDatePicker("dtpOccupied", new Point(25, 127), 135);

            lblDateAvailable = CreateLabel("Date Available:", new Point(175, 107));
            dtpAvailable = CreateDatePicker("dtpAvailable", new Point(175, 127), 135);

            lblPrice = CreateLabel("Price (EGP):", new Point(325, 107));
            nudPrice = new NumericUpDown
            {
                Name = "nudPrice",
                Minimum = 0,
                Maximum = 100000,
                DecimalPlaces = 2,
                Increment = 10,
                Value = 0,
                Size = new Size(115, 25),
                Location = new Point(325, 127)
            };

            // أزرار التحكم
            btnBook = CreateButton("Book Spot", new Point(25, 167), new Size(95, 30), FontStyle.Bold, btnBook_Click);
            btnUpdate = CreateButton("Update", new Point(130, 167), new Size(85, 30), FontStyle.Regular, btnUpdate_Click);
            btnLeave = CreateButton("Empty Spot", new Point(225, 167), new Size(95, 30), FontStyle.Regular, btnLeave_Click);

            // البحث
            txtSearch = CreateTextBox("txtSearch", new Point(540, 170), 165);
            btnFind = CreateButton("Find", new Point(715, 168), new Size(80, 28), FontStyle.Bold, btnFind_Click);

            // الجدول
            dgvSpots = new DataGridView
            {
                Name = "dgvSpots",
                Location = new Point(25, 210),
                Size = new Size(770, 195),
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvSpots.CellClick += dgvSpots_CellClick;

            string[] columns = { "Spot", "Driver Name", "Car Plate", "Phone Number", "Date Occupied", "Date Available", "Price", "Status" };
            foreach (string col in columns)
            {
                dgvSpots.Columns.Add("col" + col.Replace(" ", ""), col);
            }

            lblInfo = CreateLabel("", new Point(25, 422), 10, FontStyle.Bold, Color.DarkGreen);
            btnClose = CreateButton("Back", new Point(710, 417), new Size(85, 30), FontStyle.Regular, btnClose_Click);

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblSpot, cboSpot, lblDriver, txtDriver, lblPlate, txtPlate,
                lblPhone, txtPhone, lblDateOccupied, dtpOccupied, lblDateAvailable, dtpAvailable,
                lblPrice, nudPrice, btnBook, btnUpdate, btnLeave, txtSearch, btnFind,
                dgvSpots, lblInfo, btnClose
            });
        }

        // Helper Functions لبناء الأدوات وتقليل التكرار
        private Label CreateLabel(string text, Point loc, float size = 9f, FontStyle style = FontStyle.Bold, Color? color = null)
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

        private TextBox CreateTextBox(string name, Point loc, int width)
        {
            return new TextBox { Name = name, Location = loc, Size = new Size(width, 25) };
        }

        private void FormSpots_Load(object sender, EventArgs e)
        {

        }

        private DateTimePicker CreateDatePicker(string name, Point loc, int width)
        {
            return new DateTimePicker
            {
                Name = name,
                Location = loc,
                Size = new Size(width, 25),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy"
            };
        }

        private Button CreateButton(string text, Point loc, Size size, FontStyle style, EventHandler handler)
        {
            Button btn = new Button
            {
                Text = text,
                Location = loc,
                Size = size,
                Font = new Font("Segoe UI", 9, style)
            };
            btn.Click += handler;
            return btn;
        }

        private void LoadInitialSpots()
        {
            dgvSpots.Rows.Add("A1", "Ahmed Ali", "س م ر 123", "01012345678", "12/12/2026", "13/12/2026", "50.00 EGP", "Occupied");
            dgvSpots.Rows.Add("A2", "-", "-", "-", "-", "-", "-", "Available");
            dgvSpots.Rows.Add("A3", "Mona Hassan", "ق ن ا 456", "01198765432", "11/12/2026", "13/12/2026", "100.00 EGP", "Occupied");
            dgvSpots.Rows.Add("B1", "-", "-", "-", "-", "-", "-", "Available");
            dgvSpots.Rows.Add("B2", "Omar Khaled", "أ ب ج 789", "01255443322", "10/12/2026", "17/12/2026", "300.00 EGP", "Occupied");
            dgvSpots.Rows.Add("B3", "-", "-", "-", "-", "-", "-", "Available");

            UpdateInfo();
        }

        private void UpdateInfo()
        {
            int available = 0, occupied = 0;
            foreach (DataGridViewRow r in dgvSpots.Rows)
            {
                if (r.Cells[7].Value.ToString() == "Available") available++;
                else occupied++;
            }

            lblInfo.Text = $"Total Spots: {dgvSpots.Rows.Count} | Available: {available} | Occupied: {occupied}";
        }

        private void ParseDateToPicker(string dateText, DateTimePicker picker)
        {
            picker.Value = DateTime.TryParseExact(dateText, "dd/MM/yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime parsed)
                ? parsed
                : DateTime.Today;
        }

        private string CleanDash(string val) => val == "-" ? "" : val;

        private void dgvSpots_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvSpots.Rows[e.RowIndex];
            cboSpot.SelectedItem = r.Cells[0].Value.ToString();
            txtDriver.Text = CleanDash(r.Cells[1].Value.ToString());
            txtPlate.Text = CleanDash(r.Cells[2].Value.ToString());
            txtPhone.Text = CleanDash(r.Cells[3].Value.ToString());

            ParseDateToPicker(r.Cells[4].Value.ToString(), dtpOccupied);
            ParseDateToPicker(r.Cells[5].Value.ToString(), dtpAvailable);

            string priceText = r.Cells[6].Value.ToString().Replace(" EGP", "");
            nudPrice.Value = decimal.TryParse(priceText, out decimal price)
                ? Math.Min(nudPrice.Maximum, Math.Max(nudPrice.Minimum, price))
                : 0;
        }

        private bool ValidateBookingInputs(out string driver, out string plate, out string phone)
        {
            driver = txtDriver.Text.Trim();
            plate = txtPlate.Text.Trim();
            phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(driver) || string.IsNullOrEmpty(plate) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Please enter driver name, car plate, and phone number.", "Missing Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpAvailable.Value.Date < dtpOccupied.Value.Date)
            {
                MessageBox.Show("Date Available cannot be earlier than Date Occupied.", "Invalid Date",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void SetRowValues(DataGridViewRow r, string driver, string plate, string phone, string occupied, string available, string price, string status)
        {
            r.Cells[1].Value = driver;
            r.Cells[2].Value = plate;
            r.Cells[3].Value = phone;
            r.Cells[4].Value = occupied;
            r.Cells[5].Value = available;
            r.Cells[6].Value = price;
            r.Cells[7].Value = status;
        }

        private void ApplyToRow(DataGridViewRow row, SpotRowAction action)
        {
            if (row == null) return;
            action(row);
            UpdateInfo();
        }

        private void ClearInputs()
        {
            txtDriver.Clear();
            txtPlate.Clear();
            txtPhone.Clear();
            dtpOccupied.Value = DateTime.Today;
            dtpAvailable.Value = DateTime.Today;
            nudPrice.Value = 0;
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (!ValidateBookingInputs(out string driver, out string plate, out string phone)) return;

            string spot = cboSpot.SelectedItem.ToString();
            foreach (DataGridViewRow r in dgvSpots.Rows)
            {
                if (r.Cells[0].Value.ToString() != spot) continue;

                if (r.Cells[7].Value.ToString() == "Occupied")
                {
                    MessageBox.Show($"Spot {spot} is already occupied!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ApplyToRow(r, row => SetRowValues(
                    row, driver, plate, phone,
                    dtpOccupied.Value.ToString("dd/MM/yyyy"),
                    dtpAvailable.Value.ToString("dd/MM/yyyy"),
                    $"{nudPrice.Value:F2} EGP",
                    "Occupied"
                ));

                ClearInputs();
                MessageBox.Show($"Spot {spot} booked successfully!", "Done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateBookingInputs(out string driver, out string plate, out string phone)) return;

            ApplyToRow(dgvSpots.CurrentRow, row => SetRowValues(
                row, driver, plate, phone,
                dtpOccupied.Value.ToString("dd/MM/yyyy"),
                dtpAvailable.Value.ToString("dd/MM/yyyy"),
                $"{nudPrice.Value:F2} EGP",
                "Occupied"
            ));
        }

        private void btnLeave_Click(object sender, EventArgs e)
        {
            DataGridViewRow current = dgvSpots.CurrentRow;
            if (current == null) return;

            if (current.Cells[7].Value.ToString() == "Available")
            {
                MessageBox.Show("This spot is already empty.");
                return;
            }

            if (MessageBox.Show($"Empty spot {current.Cells[0].Value}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ApplyToRow(current, row =>
                {
                    SetRowValues(row, "-", "-", "-", "-", "-", "-", "Available");
                    ClearInputs();
                });
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string key = txtSearch.Text.Trim().ToLower();
            int found = 0;

            foreach (DataGridViewRow r in dgvSpots.Rows)
            {
                bool match = false;
                if (!string.IsNullOrEmpty(key))
                {
                    for (int i = 0; i < r.Cells.Count; i++)
                    {
                        if (r.Cells[i].Value?.ToString().ToLower().Contains(key) == true)
                        {
                            match = true;
                            break;
                        }
                    }
                }

                r.DefaultCellStyle.BackColor = match ? Color.Yellow : Color.White;
                if (match) found++;
            }

            lblInfo.Text = $"{found} match(es) found for \"{txtSearch.Text}\"";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}