using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    public partial class FormCalculator : Form
    {
        Label lblTitle, lblStartDate, lblDuration, lblTotal, lblEndDate;
        DateTimePicker dtpStart;
        NumericUpDown nudDuration, nudWashCount, nudCoveredCount, nudEvChargeCount;
        GroupBox grpPlan, grpExtras;
        RadioButton rdoHourly, rdoDaily, rdoWeekly, rdoMonthly;
        CheckBox chkWash, chkCovered, chkEvCharge;

        private void FormCalculator_Load(object sender, EventArgs e)
        {

        }

        Button btnCalc, btnReset, btnBack;

        // Delegate لحساب تكلفة خدمة إضافية
        private delegate decimal ExtraCostCalculator(CheckBox chk, NumericUpDown nud, decimal unitPrice);

        public FormCalculator()
        {
            InitializeComponent();
            
            BuildCalculatorUI();
        }

        private void BuildCalculatorUI()
        {
            this.Text = "Smart Garage - Subscription Calculator";
            this.Size = new Size(560, 470);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            lblTitle = CreateLabel("Subscription & Services Calculator", new Point(25, 15), 13, FontStyle.Bold, Color.DarkBlue);

            lblStartDate = CreateLabel("Start Date:", new Point(25, 60), 10, FontStyle.Regular);
            dtpStart = new DateTimePicker
            {
                Name = "dtpStart",
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Size = new Size(125, 25),
                Location = new Point(105, 57)
            };

            lblDuration = CreateLabel("Plan Count (Hrs/Days/Wks/Mos):", new Point(255, 62), 9, FontStyle.Regular);
            nudDuration = CreateNumericUpDown("nudDuration", new Point(455, 58), new Size(55, 25), 1, 24, 1);

            // مجموعة نوع الاشتراك
            grpPlan = new GroupBox
            {
                Text = "Subscription Plan",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(215, 180),
                Location = new Point(25, 100)
            };

            rdoHourly = CreateRadioButton("Hourly (10 EGP)", new Point(15, 30));
            rdoDaily = CreateRadioButton("Daily (50 EGP)", new Point(15, 65));
            rdoWeekly = CreateRadioButton("Weekly (300 EGP)", new Point(15, 100));
            rdoMonthly = CreateRadioButton("Monthly (1000 EGP)", new Point(15, 135));
            rdoMonthly.Checked = true;

            grpPlan.Controls.AddRange(new Control[] { rdoHourly, rdoDaily, rdoWeekly, rdoMonthly });

            // مجموعة الخدمات الإضافية بعداد مستقل لكل خدمة
            grpExtras = new GroupBox
            {
                Text = "Extra Services",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(265, 180),
                Location = new Point(255, 100)
            };

            AddExtraServiceRow("Car Wash (+50 EGP)", "nudWashCount", 35, out chkWash, out nudWashCount);
            AddExtraServiceRow("Covered Spot (+100 EGP)", "nudCoveredCount", 80, out chkCovered, out nudCoveredCount);
            AddExtraServiceRow("EV Charging (+80 EGP)", "nudEvChargeCount", 125, out chkEvCharge, out nudEvChargeCount);

            // الأزرار
            btnCalc = CreateButton("Calculate", new Point(25, 295), new Size(110, 35), 10, FontStyle.Bold, btnCalc_Click);
            btnReset = CreateButton("Reset", new Point(150, 295), new Size(85, 35), 9, FontStyle.Regular, btnReset_Click);
            btnBack = CreateButton("Back", new Point(435, 295), new Size(85, 35), 9, FontStyle.Regular, btnBack_Click);

            // عرض النتيجة وتاريخ الانتهاء
            lblTotal = CreateLabel("Total: 0.00 EGP", new Point(25, 345), 12, FontStyle.Bold, Color.DarkGreen);
            lblEndDate = CreateLabel("Valid Until: -", new Point(25, 377), 10, FontStyle.Bold, Color.DimGray);

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblStartDate, dtpStart, lblDuration, nudDuration,
                grpPlan, grpExtras, btnCalc, btnReset, btnBack, lblTotal, lblEndDate
            });
        }

        // Helper Functions لبناء الأدوات وتقليل التكرار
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

        private NumericUpDown CreateNumericUpDown(string name, Point loc, Size size, int min, int max, int val)
        {
            return new NumericUpDown
            {
                Name = name,
                Location = loc,
                Size = size,
                Minimum = min,
                Maximum = max,
                Value = val,
                Font = new Font("Segoe UI", 9)
            };
        }

        private RadioButton CreateRadioButton(string text, Point loc)
        {
            return new RadioButton
            {
                Text = text,
                Location = loc,
                Font = new Font("Segoe UI", 9),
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

        private void AddExtraServiceRow(string text, string nudName, int yPos, out CheckBox chk, out NumericUpDown nud)
        {
            chk = new CheckBox
            {
                Text = text,
                Location = new Point(15, yPos),
                Font = new Font("Segoe UI", 9),
                AutoSize = true
            };

            nud = CreateNumericUpDown(nudName, new Point(190, yPos - 3), new Size(55, 25), 1, 50, 1);

            grpExtras.Controls.Add(chk);
            grpExtras.Controls.Add(nud);
        }

        private (decimal basePrice, string endText) GetSelectedPlan(int planCount, DateTime startDate)
        {
            if (rdoHourly.Checked)
                return (10, $"Duration: {planCount} Hour(s) on {startDate:dd/MM/yyyy}");
            if (rdoDaily.Checked)
                return (50, $"Valid Until: {startDate.AddDays(planCount):dd/MM/yyyy}");
            if (rdoWeekly.Checked)
                return (300, $"Valid Until: {startDate.AddDays(planCount * 7):dd/MM/yyyy}");

            return (1000, $"Valid Until: {startDate.AddMonths(planCount):dd/MM/yyyy}");
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            int planCount = (int)nudDuration.Value;
            DateTime startDate = dtpStart.Value.Date;

            var (basePrice, endText) = GetSelectedPlan(planCount, startDate);
            lblEndDate.Text = endText;

            ExtraCostCalculator calcExtra = (chk, nud, price) => chk.Checked ? price * nud.Value : 0;

            decimal extras =
                calcExtra(chkWash, nudWashCount, 50) +
                calcExtra(chkCovered, nudCoveredCount, 100) +
                calcExtra(chkEvCharge, nudEvChargeCount, 80);

            decimal total = (basePrice * planCount) + extras;
            lblTotal.Text = $"Total: {total:F2} EGP";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            rdoMonthly.Checked = true;
            chkWash.Checked = false;
            chkCovered.Checked = false;
            chkEvCharge.Checked = false;
            nudDuration.Value = 1;
            nudWashCount.Value = 1;
            nudCoveredCount.Value = 1;
            nudEvChargeCount.Value = 1;
            dtpStart.Value = DateTime.Today;
            lblTotal.Text = "Total: 0.00 EGP";
            lblEndDate.Text = "Valid Until: -";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}