using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        int a = 0;
        int b = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button_Plus_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(textBox1.Text.ToString());
            b = Convert.ToInt32(textBox2.Text.ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int res = a + b;
            label_Res.Text = res.ToString();
        }
    }
}
