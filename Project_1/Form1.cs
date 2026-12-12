using System;
using System.Windows.Forms;
namespace Project_1
{
     public partial class Form1 : Form
     {
        private void button10_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtDisplay_TextChanged(object sender, EventArgs e)
        {
        }
        double num1 = 0;
            double num2 = 0;
            string operation = "";
            bool isOperationClicked = false;

            public Form1()
            {
                InitializeComponent();
            }

            private void Number_Click(object sender, EventArgs e)
            {
                Button btn = (Button)sender;
                
                if (txtDisplay.Text == "0" || isOperationClicked)
                    txtDisplay.Clear();

                isOperationClicked = false;
                if (isClickedBtnEqual) 
                { 
                    txtDisplay.Clear();
                    isClickedBtnEqual = false;
                }
                    txtDisplay.Text += btn.Text;
            }

            private void btnPlus_Click(object sender, EventArgs e)
            {
                SetOperation("+");
                txtDisplay.Text += btnPlus.Text;
            }

            private void btnMinus_Click(object sender, EventArgs e)
            {
                SetOperation("-");
                txtDisplay.Text += btnMinus.Text;
            }

            private void btnMulti_Click(object sender, EventArgs e)
            {
                SetOperation("*");
                txtDisplay.Text += btnMulti.Text;
            }

            private void btnDiv_Click(object sender, EventArgs e)
            {
                SetOperation("/");
                txtDisplay.Text += btnDiv.Text;
            }

            private void SetOperation(string op)
            {
                if (double.TryParse(txtDisplay.Text, out num1))
                {
                    operation = op;
                    isOperationClicked = true;
                }
            }
        bool isClickedBtnEqual = false;
            private void btnEqual_Click(object sender, EventArgs e)
            {
                if (double.TryParse(txtDisplay.Text, out num2))
                {
                    double result = 0;

                    switch (operation)
                    {
                        case "+":
                            result = num1 + num2;
                            break;
                        case "-":
                            result = num1 - num2;
                            break;
                        case "*":
                            result = num1 * num2;
                            break;
                        case "/":
                            if (num2 != 0)
                                result = num1 / num2;
                            else
                            {
                                MessageBox.Show("لا يمكن القسمة على الصفر!");
                                return;
                            }
                            break;
                    }

                    txtDisplay.Text = result.ToString();
                isClickedBtnEqual = true;
                    operation = "";
                }
            }

            private void btnClear_Click(object sender, EventArgs e)
            {
                txtDisplay.Text = "0";
                num1 = 0;
                num2 = 0;
                operation = "";
            }
     }
}