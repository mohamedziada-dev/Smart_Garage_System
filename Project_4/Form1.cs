using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Project_4
{
    public partial class Form1 : Form
    {
        private List<Product> products = new List<Product>();
        private BindingList<CartItem> cart = new BindingList<CartItem>();

        private DataGridView dgvCart;
        private Label lblTotal;
        private Button btnCheckout;
        private Button btnDecrease;
        private Button btnRemove;
        private FlowLayoutPanel pnlProducts;

        public Form1()
        {
            InitializeComponent();

            InitProducts();
            BuildUI();

            dgvCart.DataSource = cart;
            StyleColumns();
            UpdateTotal();
        }

        private void InitProducts()
        {
            // استبدل Properties.Resources.X بأسماء الصور المستوردة عندك في Resources.resx
            var data = new[]
            {
                new { Name = "حليب المراعي 1 لتر",   Price = 42,  Img = Properties.Resources.Milk },
                new { Name = "جبنة رومي (كيلو)",     Price = 220, Img = Properties.Resources.Butter },
                new { Name = "بسكويت أولكر",         Price = 5,   Img = Properties.Resources.pesquete },
                new { Name = "مسحوق أريال 2.5 كيلو", Price = 160, Img = Properties.Resources.Ariel },
                new { Name = "شاي ليبتون 250 جم",   Price = 60,  Img = Properties.Resources.Tea },
                new { Name = "صلصة طماطم 360جم",  Price = 8,   Img = Properties.Resources.Concentrated_Tomato },
                new { Name = "أرز مصري 1 كيلو",      Price = 35,  Img = Properties.Resources.Rice },
                new { Name = "مياه معدنيه صغيرة",         Price = 7,   Img = Properties.Resources.bottle_water },
            };

            products = new List<Product>();
            for (int i = 0; i < data.Length; i++)
            {
                int id = i + 1;
                // إذا لم توجد صورة للمنتج في الـ Resources يتم إنشاء صورة افتراضية بالحرّف الأول
                Image img = data[i].Img != null ? MakeThumb(data[i].Img, 56) : MakePlaceholder(data[i].Name);

                products.Add(new Product
                {
                    Id = id,
                    Name = data[i].Name,
                    Price = data[i].Price,
                    Image = img
                });
            }
        }

        private static Bitmap MakeThumb(Image src, int size)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.Clear(Color.White);
                float scale = Math.Max((float)size / src.Width, (float)size / src.Height);
                float w = src.Width * scale, h = src.Height * scale;
                g.DrawImage(src, (size - w) / 2, (size - h) / 2, w, h);
            }
            return bmp;
        }

        private static Bitmap MakePlaceholder(string name)
        {
            var bmp = new Bitmap(56, 56);
            using (var g = Graphics.FromImage(bmp))
            using (var f = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(100, 116, 139)))
            {
                g.Clear(Color.FromArgb(226, 232, 240));
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(name.Substring(0, 1), f, brush, new RectangleF(0, 0, 56, 56), sf);
            }
            return bmp;
        }

        private void BuildUI()
        {
            Color primaryDark = Color.FromArgb(30, 41, 59);
            Color successGreen = Color.FromArgb(22, 163, 74);
            Color bgLight = Color.FromArgb(248, 250, 252);

            Text = "سيستم سوبر ماركت ";
            Size = new Size(1000, 700);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = bgLight;
            Font = new Font("Segoe UI", 10F);

            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            // 1. Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = primaryDark
            };

            var lblTitle = new Label
            {
                Text = "🛒    الكاشير",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 0, 20, 0)
            };
            header.Controls.Add(lblTitle);

            // 2. Sidebar Products
            var sidePanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 280,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var lblProductsTitle = new Label
            {
                Text = "قائمة المنتجات السريعة",
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = primaryDark,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlProducts = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(5)
            };

            foreach (var prod in products)
            {
                var btnProd = new Button
                {
                    Text = $"{prod.Name}\n{prod.Price:N2} ج.م",
                    Width = 228,
                    Height = 75,
                    BackColor = Color.White,
                    ForeColor = primaryDark,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 0, 8),
                    Tag = prod,
                    Image = prod.Image,
                    ImageAlign = ContentAlignment.MiddleRight,
                    TextAlign = ContentAlignment.MiddleLeft,
                    TextImageRelation = TextImageRelation.ImageBeforeText
                };
                btnProd.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                btnProd.Click += (s, e) => AddProductToCart(prod);
                pnlProducts.Controls.Add(btnProd);
            }

            sidePanel.Controls.Add(pnlProducts);
            sidePanel.Controls.Add(lblProductsTitle);

            // 3. DataGridView Cart
            dgvCart = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = bgLight,
                BorderStyle = BorderStyle.None,
                ReadOnly = false,
                EditMode = DataGridViewEditMode.EditOnEnter,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(226, 232, 240),
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 45
            };

            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = primaryDark;
            dgvCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvCart.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvCart.RowTemplate.Height = 55;
            dgvCart.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            dgvCart.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCart.DefaultCellStyle.SelectionForeColor = primaryDark;
            dgvCart.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);

            dgvCart.CellValidating += dgvCart_CellValidating;
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;

            // 4. Bottom Controls Panel
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 85,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            lblTotal = new Label
            {
                Dock = DockStyle.Left,
                Width = 250,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = primaryDark,
                Text = "الإجمالي: 0.00 ج.م"
            };

            btnDecrease = MakeButton("➖ تقليل العدد", Color.FromArgb(217, 119, 6));
            btnDecrease.Width = 130;
            btnDecrease.Dock = DockStyle.Right;
            btnDecrease.Click += btnDecrease_Click;

            btnRemove = MakeButton("🗑 حذف الصنف", Color.FromArgb(220, 38, 38));
            btnRemove.Width = 130;
            btnRemove.Dock = DockStyle.Right;
            btnRemove.Margin = new Padding(0, 0, 10, 0);
            btnRemove.Click += btnRemove_Click;

            btnCheckout = MakeButton("✔ إتمام البيع", successGreen);
            btnCheckout.Width = 160;
            btnCheckout.Dock = DockStyle.Right;
            btnCheckout.Margin = new Padding(0, 0, 10, 0);
            btnCheckout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCheckout.Click += btnCheckout_Click;

            bottomPanel.Controls.Add(lblTotal);
            bottomPanel.Controls.Add(btnCheckout);
            bottomPanel.Controls.Add(btnRemove);
            bottomPanel.Controls.Add(btnDecrease);

            var gridPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15)
            };
            gridPanel.Controls.Add(dgvCart);

            Controls.Add(gridPanel);
            Controls.Add(bottomPanel);
            Controls.Add(sidePanel);
            Controls.Add(header);
        }

        private Button MakeButton(string text, Color color)
        {
            var b = new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void StyleColumns()
        {
            SetColumn("Image", "الصورة");
            SetColumn("Name", "اسم المنتج");
            SetColumn("Price", "السعر", "N2");
            SetColumn("Quantity", "الكمية");
            SetColumn("Total", "الإجمالي", "N2");

            foreach (DataGridViewColumn col in dgvCart.Columns)
                col.ReadOnly = true;

            if (dgvCart.Columns["Quantity"] != null)
            {
                dgvCart.Columns["Quantity"].ReadOnly = false;
                dgvCart.Columns["Quantity"].DefaultCellStyle.BackColor = Color.FromArgb(254, 252, 232);
            }

            if (dgvCart.Columns["Image"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.Width = 70;
            }

            if (dgvCart.Columns["Total"] != null)
                dgvCart.Columns["Total"].DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        }

        private void SetColumn(string name, string header, string format = null)
        {
            var col = dgvCart.Columns[name];
            if (col == null) return;

            col.HeaderText = header;
            if (format != null)
                col.DefaultCellStyle.Format = format;
        }

        private void AddProductToCart(Product product)
        {
            var existing = cart.FirstOrDefault(c => c.Name == product.Name);
            if (existing != null)
            {
                existing.Quantity += 1;
                dgvCart.Refresh();
            }
            else
            {
                cart.Add(new CartItem
                {
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    Image = product.Image
                });
            }
            UpdateTotal();
        }

        private void dgvCart_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvCart.Columns[e.ColumnIndex].Name != "Quantity") return;

            string text = (e.FormattedValue ?? "").ToString().Trim();
            if (!int.TryParse(text, out int qty) || qty < 1 || qty > 9999)
            {
                e.Cancel = true;
                MessageBox.Show("اكتب رقم صحيح من 1 إلى 9999\nولو عايز تمسح الصنف استخدم زر حذف الصنف.\n(اضغط Esc للرجوع للقيمة القديمة)",
                    "كمية غير صحيحة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCart.Columns[e.ColumnIndex].Name == "Quantity")
            {
                dgvCart.Refresh();
                UpdateTotal();
            }
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItem item)
            {
                item.Quantity -= 1;
                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
                dgvCart.Refresh();
                UpdateTotal();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItem item)
            {
                cart.Remove(item);
                UpdateTotal();
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("السلة فارغة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string receiptText = GenerateReceiptText();

            var dialogResult = MessageBox.Show(receiptText + "\n\nهل تريد حفظ الفاتورة وطباعتها؟",
                "إتمام البيع - الفاتورة", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (dialogResult == DialogResult.Yes)
            {
                SaveReceiptToFile(receiptText);
                PrintReceipt(receiptText);
            }

            cart.Clear();
            UpdateTotal();
        }

        private string GenerateReceiptText()
        {
            StringBuilder receipt = new StringBuilder();
            receipt.AppendLine("🧾 سوبر ماركت زيادة");
            receipt.AppendLine("----------------------------------------");
            receipt.AppendLine($"التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            receipt.AppendLine("----------------------------------------\n");

            int i = 1;
            foreach (var item in cart)
            {
                receipt.AppendLine($"{i++}. {item.Name} (العدد: {item.Quantity}) - الإجمالي: {item.Total:N2} ج.م");
            }

            receipt.AppendLine("\n----------------------------------------");
            receipt.AppendLine($"💰 إجمالي المبلغ الكلي: {cart.Sum(c => c.Total):N2} ج.م");

            return receipt.ToString();
        }

        private void SaveReceiptToFile(string text)
        {
            try
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Receipts");
                Directory.CreateDirectory(folder);

                string fileName = $"Receipt_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string path = Path.Combine(folder, fileName);

                File.WriteAllText(path, text, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ الفاتورة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintReceipt(string text)
        {
            try
            {
                PrintDocument pd = new PrintDocument();
                pd.PrintPage += (s, e) =>
                {
                    using (Font printFont = new Font("Segoe UI", 10F))
                    {
                        e.Graphics.DrawString(text, printFont, Brushes.Black, 10, 10);
                    }
                };

                PrintDialog printDlg = new PrintDialog { Document = pd };
                if (printDlg.ShowDialog() == DialogResult.OK)
                {
                    pd.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الطباعة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTotal()
        {
            lblTotal.Text = "الإجمالي: " + cart.Sum(c => c.Total).ToString("N2") + " ج.م";
        }
    }
}