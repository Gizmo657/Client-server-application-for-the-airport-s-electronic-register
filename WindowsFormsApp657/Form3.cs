using System;
using System.Windows.Forms;

namespace WindowsFormsApp657
{
    public partial class Form3 : Form
    {
        string conn2 = "";
        public Form3(string conn1)
        {
            conn2 = conn1;
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[1].Show();
            Application.OpenForms[2].Close();
        }
        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 Form4 = new Form4(conn2);
            this.Hide();
            Form4.Show();
        }
        private void Form3_Load(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form9 Form9 = new Form9(conn2);
            this.Hide();
            Form9.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form13 Form13 = new Form13(conn2);
            this.Hide();
            Form13.Show();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            Form17 Form17 = new Form17(conn2);
            this.Hide();
            Form17.Show();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            Form21 Form21 = new Form21(conn2);
            this.Hide();
            Form21.Show();
        }
    }
}
