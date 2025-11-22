using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RPM_LABA_17
{
    public partial class Form1 : Form
    {
        int len = 0;
        int minLen = 5;
        int maxLen = 200;
        double[] arr;
        public Form1()
        {
            InitializeComponent();
        }
        private void buttonInputArray_Click(object sender, EventArgs e)
        {
            listBoxArrayInput.Items.Clear();

            if (maskedTextBoxLength.Text == "")
            {
                MessageBox.Show("Введите число от 5 до 200", "Не задана длина массива", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            len = Convert.ToInt32(maskedTextBoxLength.Text);
            if (len < 5 || len > 200)
            {
                MessageBox.Show("Введите число от 5 до 200", "Некорректная длина массива", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            arr = new double[len];
            Random rand = new Random();
            for (int i = 0; i < len; i++)
            {
                arr[i] = rand.Next(1000);
                listBoxArrayInput.Items.Add($"{i}  -  {arr[i]}");
            }
        }

        private void buttonProcessing_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < len; i++)
            {
                if (i % 3 == 0)
                {
                    arr[i] = arr[i] * 3;
                }
            }
        }

        private void buttonOutputArray_Click(object sender, EventArgs e)
        {
            listBoxArrayOutput.Items.Clear();

            for (int i = 0; i < len; i++)
            {
                listBoxArrayOutput.Items.Add($"{i}  -  {arr[i]}");
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}