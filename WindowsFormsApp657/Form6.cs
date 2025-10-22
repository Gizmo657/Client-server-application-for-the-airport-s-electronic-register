using System;
using System.Windows.Forms;

namespace WindowsFormsApp657
{
    public partial class Form6 : Form
    {
        string text2;
        public Form6(string text1)
        {
            text2 = text1;
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            textBox1.Text = text2;
        }
    }
}
