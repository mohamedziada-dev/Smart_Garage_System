using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartGarageSystem
{
    internal class ThemeManager
    {
        public static ColorDialog colorDialog = new ColorDialog();

        public static Color SelectedColor = Color.WhiteSmoke;

        public static void ChangeBackground(Form form)
        {
            colorDialog.Color = SelectedColor;

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                SelectedColor = colorDialog.Color;
                form.BackColor = SelectedColor;
            }
        }

        public static void ApplyBackground(Form form)
        {
            form.BackColor = SelectedColor;
        }
    }
}
