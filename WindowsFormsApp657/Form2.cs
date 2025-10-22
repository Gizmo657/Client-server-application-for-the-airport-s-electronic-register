using System;
using System.Windows.Forms;

namespace WindowsFormsApp657
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();
            Application.OpenForms[1].Hide();
            textBox4.Text = "";
            textBox2.Text = "";
            textBox5.Text = "";
        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox5.Text = "";
            if (textBox2.Text == "admin")
            {
                if (textBox4.Text=="PPL041")
                {
                    string conn1 = "Server = localhost; Port = 5432; Database = bd657; User ID = admin; Password = PPL041";
                    Form3 Form3 = new Form3(conn1);
                    this.Hide();
                    Form3.Show();
                } 
                else { textBox5.Text = "Некорректно введены данные"; }  
            }
            else 
            { 
                if (textBox2.Text == "user") 
                { 
                    if (textBox4.Text == "user") 
                    {
                        string conn1 = "Server = localhost; Port = 5432; Database = bd657; User ID = user; Password = user";
                        Form3 Form3 = new Form3(conn1);
                        this.Hide();
                        Form3.Show();
                    }
                    else { textBox5.Text = "Некорректно введены данные"; }
                }
                else { textBox5.Text = "Некорректно введены данные"; }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
