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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormTask3 form = new FormTask3();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormTask4 form = new FormTask4();
            form.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormTask5 form = new FormTask5();
            form.ShowDialog();
        }
    }
}
