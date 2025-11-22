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
        int length = 0;
        int minLength = 5;
        int maxLength = 200;
        double[] array;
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

            length = Convert.ToInt32(maskedTextBoxLength.Text);
            if (length < 5 || length > 200)
            {
                MessageBox.Show("Введите число от 5 до 200", "Некорректная длина массива", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            array = new double[length];
            Random random = new Random();
            for (int i = 0; i < length; i++)
            {
                array[i] = random.Next(1000);
                listBoxArrayInput.Items.Add($"{i}  -  {array[i]}");
            }
        }

        private void buttonProcessing_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < length; i++)
            {
                if (i % 3 == 0)
                {
                    array[i] = array[i] * 3;
                }
            }
        }

        private void buttonOutputArray_Click(object sender, EventArgs e)
        {
            listBoxArrayOutput.Items.Clear();

            for (int i = 0; i < length; i++)
            {
                listBoxArrayOutput.Items.Add($"{i}  -  {array[i]}");
            }
        }


    }
}
