using System;
using System.Windows.Forms;

namespace WindowsFormsApp657
{
    public partial class Form21 : Form
    {
        string conn3="";
        public Form21(string conn2)
        {
            conn3 = conn2;
            InitializeComponent();
        }
        private void Form21_Load(object sender, EventArgs e)
        {
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[2].Show();
            Application.OpenForms[3].Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form22 Form22 = new Form22(conn3);
            this.Hide();
            Form22.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form26 Form26 = new Form26(conn3);
            this.Hide();
            Form26.Show();
        }
    }
}
