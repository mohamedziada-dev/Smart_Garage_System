using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_3
{
    public partial class Form1 : Form
    {
        int age = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHello_Click(object sender, EventArgs e)
        {
            msg.Text = "Welcome To class";
            msg.ForeColor = Color.Red;
            this.BackColor = Color.Pink;
            int a = 10, b = 5;
            msg.Text = $"a= {a} \nb= {b}\na+b = {a + b}";
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            age++;
            msg.Text = $"your age is : {age}";
        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {
            age = int.Parse(txtAge.Text);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            age--;
            msg.Text = $"your age is : {age}";
        }

        private void msgCheck_Click(object sender, EventArgs e)
        {
            msg.Text = age.ToString();
        }
    }
}
