using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_2
{
    public partial class Form1 : Form
    {
        int num1;
        int num2;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void length_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClaclate_Click(object sender, EventArgs e)
        {
            int num;
            if(int.TryParse(length.Text, out num))
            {
                int area = num * num;
                string result = area.ToString();
                MessageBox.Show($"result Square = {result} ");

            }
            else
            {
                MessageBox.Show("wrong number", "warning", MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPerimeter_Click(object sender, EventArgs e)
        {
            int.TryParse(length.Text, out int num);
            int area = num * 4;
            string result = area.ToString();
            MessageBox.Show($"result Square = {result} ");
        }

        private void btnArea_Click(object sender, EventArgs e)
        {
            double.TryParse(Base.Text, out double baseLenght);
            double.TryParse(Height.Text, out double heightLenght);

            double area = (0.5 * baseLenght) * heightLenght;
            string result = area.ToString();

            MessageBox.Show($"result Triangle = {result} ");
        }

        private void Base_TextChanged(object sender, EventArgs e)
        {

        }

  
    }
}
