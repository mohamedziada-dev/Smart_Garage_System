namespace Project_1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            btnPlus = new Button();
            btnMulti = new Button();
            btnMinus = new Button();
            button0 = new Button();
            btnEqual = new Button();
            btnDiv = new Button();
            txtDisplay = new TextBox();
            btnClear = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 20F);
            button1.Location = new Point(29, 498);
            button1.Name = "button1";
            button1.Size = new Size(130, 80);
            button1.TabIndex = 0;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Number_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 20F);
            button2.Location = new Point(181, 498);
            button2.Name = "button2";
            button2.Size = new Size(130, 80);
            button2.TabIndex = 1;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Number_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 20F);
            button3.Location = new Point(337, 498);
            button3.Name = "button3";
            button3.Size = new Size(130, 80);
            button3.TabIndex = 2;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Number_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 20F);
            button4.Location = new Point(29, 394);
            button4.Name = "button4";
            button4.Size = new Size(130, 80);
            button4.TabIndex = 3;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Number_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 20F);
            button5.Location = new Point(181, 394);
            button5.Name = "button5";
            button5.Size = new Size(130, 80);
            button5.TabIndex = 4;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += Number_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 20F);
            button6.Location = new Point(337, 394);
            button6.Name = "button6";
            button6.Size = new Size(130, 80);
            button6.TabIndex = 5;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += Number_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI", 20F);
            button7.Location = new Point(29, 289);
            button7.Name = "button7";
            button7.Size = new Size(130, 80);
            button7.TabIndex = 6;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += Number_Click;
            // 
            // button8
            // 
            button8.Font = new Font("Segoe UI", 20F);
            button8.Location = new Point(181, 289);
            button8.Name = "button8";
            button8.Size = new Size(130, 80);
            button8.TabIndex = 7;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += Number_Click;
            // 
            // button9
            // 
            button9.Font = new Font("Segoe UI", 20F);
            button9.Location = new Point(337, 289);
            button9.Name = "button9";
            button9.Size = new Size(130, 80);
            button9.TabIndex = 8;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += Number_Click;
            // 
            // btnPlus
            // 
            btnPlus.Font = new Font("Segoe UI", 20F);
            btnPlus.Location = new Point(337, 601);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(130, 80);
            btnPlus.TabIndex = 9;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += btnPlus_Click;
            // 
            // btnMulti
            // 
            btnMulti.Font = new Font("Segoe UI", 20F);
            btnMulti.Location = new Point(488, 498);
            btnMulti.Name = "btnMulti";
            btnMulti.Size = new Size(90, 80);
            btnMulti.TabIndex = 10;
            btnMulti.Text = "*";
            btnMulti.UseVisualStyleBackColor = true;
            btnMulti.Click += btnMulti_Click;
            // 
            // btnMinus
            // 
            btnMinus.Font = new Font("Segoe UI", 26F);
            btnMinus.Location = new Point(488, 394);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(90, 80);
            btnMinus.TabIndex = 11;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = true;
            btnMinus.Click += btnMinus_Click;
            // 
            // button0
            // 
            button0.Font = new Font("Segoe UI", 20F);
            button0.Location = new Point(29, 601);
            button0.Name = "button0";
            button0.Size = new Size(130, 80);
            button0.TabIndex = 12;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = true;
            button0.Click += Number_Click;
            // 
            // btnEqual
            // 
            btnEqual.Font = new Font("Segoe UI Black", 25F, FontStyle.Bold);
            btnEqual.Location = new Point(181, 601);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(130, 80);
            btnEqual.TabIndex = 15;
            btnEqual.Text = "=";
            btnEqual.UseVisualStyleBackColor = true;
            btnEqual.Click += btnEqual_Click;
            // 
            // btnDiv
            // 
            btnDiv.Font = new Font("Segoe UI", 20F);
            btnDiv.Location = new Point(488, 601);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(90, 80);
            btnDiv.TabIndex = 16;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += btnDiv_Click;
            // 
            // txtDisplay
            // 
            txtDisplay.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            txtDisplay.Location = new Point(29, 27);
            txtDisplay.Multiline = true;
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(549, 234);
            txtDisplay.TabIndex = 17;
            txtDisplay.TextChanged += txtDisplay_TextChanged;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 16F);
            btnClear.Location = new Point(488, 289);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 80);
            btnClear.TabIndex = 18;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(594, 693);
            Controls.Add(btnClear);
            Controls.Add(txtDisplay);
            Controls.Add(btnDiv);
            Controls.Add(btnEqual);
            Controls.Add(button0);
            Controls.Add(btnMinus);
            Controls.Add(btnMulti);
            Controls.Add(btnPlus);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Calculator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button btnPlus;
        private Button btnMulti;
        private Button btnMinus;
        private Button button0;
        private Button btnEqual;
        private Button btnDiv;
        private TextBox txtDisplay;
        private Button btnClear;
    }
}
