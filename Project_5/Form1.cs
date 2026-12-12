using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if(double.TryParse(height.Text, out double h) && double.TryParse(width.Text, out double w))
            {
                double sum = h + w;
                MessageBox.Show($"sum = {sum}");
            }
            else
            {
                MessageBox.Show("error number !");
            }
        }



        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void height_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
