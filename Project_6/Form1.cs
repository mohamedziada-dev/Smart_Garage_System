using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClacAge_Click(object sender, EventArgs e)
        {
            DateTime birth = dtpBirth.Value;
            //int resultBirth = DateTime.Today;
            MessageBox.Show($"result = {birth}");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dtpBirth.MaxDate = DateTime.Today;

        }

        private void dtpBirth_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
