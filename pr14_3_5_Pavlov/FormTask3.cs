using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr14_3_5_Pavlov
{
    public partial class FormTask3 : Form
    {
        public FormTask3()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNumber.Clear();
            lblResult.Text = "Готов к вычислению";
            txtNumber.Focus();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNumber.Text, out int n) || n <= 0)
            {
                lblResult.Text = "Ошибка: Введите положительное число!";
                return;
            }

           
            Queue<int> queue = new Queue<int>();

         
            for (int i = 1; i <= n; i++)
            {
                queue.Enqueue(i);
            }

           
            string result = "Извлеченные числа: ";
            while (queue.Count > 0)
            {
                result += queue.Dequeue();
                if (queue.Count > 0) result += ", ";
            }

            lblResult.Text = result;
        }

        private void FormTask3_Load(object sender, EventArgs e)
        {

        }

        private void txtNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
