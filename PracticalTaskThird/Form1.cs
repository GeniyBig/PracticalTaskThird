using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace PracticalTaskThird
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            double x = Convert.ToDouble(textBoxX.Text);
            double y = Convert.ToDouble(textBoxY.Text);
            double c;

            if (x - y == 0)
            {
                c = Math.Pow(Math.Sin(x), 2) + Math.Sin(y);
            }
            else if (x - y > 0)
            {
                c = Math.Cos(x) + Math.Cos(y);
            }
            else
            {
                c = Math.Pow(y - Math.Tan(x), 2) + Math.Tan(y);
            }

            if (radioButtonSin.Checked)
            {
                c = Math.Sin(c);
            }
            else if (radioButtonCos.Checked)
            {
                c = Math.Cos(c);
            }
            else if (radioButtonTan.Checked)
            {
                c = Math.Tan(c);
            }


            textBoxOutput.Text = "Выполнил Николаев Г. Варинат 15" + Environment.NewLine +
                "При x = " + x + Environment.NewLine +
                "При y = " + y + Environment.NewLine +
                "c = " + c;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxX.Clear();
            textBoxY.Clear();
            textBoxOutput.Clear();
        }
    }
}
