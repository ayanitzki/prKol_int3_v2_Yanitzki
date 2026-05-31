using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prKol_ind3_v2_Yanitzki
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ComplexNums.ComplexNumsList.Count < 2)
            {
                ComplexNums complexNum = new ComplexNums(double.Parse(textBox1.Text), double.Parse(textBox2.Text));
                ComplexNums.ComplexNumsList.Add(complexNum);
            }
            else
            {
                MessageBox.Show("Максимум 2 комплексных числа", "ВНИМАНИЕ!!!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ComplexNums.ComplexNumsList.Count < 2)
            {
                MessageBox.Show("Должно быть 2 комплексных числа", "ВНИМАНИЕ!!!");
            }
            else
            {
                ComplexNums num1 = (ComplexNums)ComplexNums.ComplexNumsList[0];
                ComplexNums num2 = (ComplexNums)ComplexNums.ComplexNumsList[1];

                ComplexNums result = num1.Plus(num2);
                label3.Text = result.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ComplexNums.ComplexNumsList.Count < 2)
            {
                MessageBox.Show("Должно быть 2 комплексных числа", "ВНИМАНИЕ!!!");
            }
            else
            {
                ComplexNums num1 = (ComplexNums)ComplexNums.ComplexNumsList[0];
                ComplexNums num2 = (ComplexNums)ComplexNums.ComplexNumsList[1];

                ComplexNums result = num1.Minus(num2);
                label3.Text = result.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (ComplexNums.ComplexNumsList.Count < 2)
            {
                MessageBox.Show("Должно быть 2 комплексных числа", "ВНИМАНИЕ!!!");
            }
            else
            {
                ComplexNums num1 = (ComplexNums)ComplexNums.ComplexNumsList[0];
                ComplexNums num2 = (ComplexNums)ComplexNums.ComplexNumsList[1];

                ComplexNums result = num1.Multiply(num2);
                label3.Text = result.ToString();
            }
        }
    }
}
