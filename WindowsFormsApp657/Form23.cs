using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form23 : Form
    {
        string conn6 = "";
        public Form23(string conn5)
        {
            conn6 = conn5;
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "" | textBox3.Text == "" | textBox5.Text == "" | textBox10.Text == "" | comboBox1.Text == "" | comboBox2.Text == "" | textBox9.Text == "" | textBox9.Text.Length != 2 | textBox4.Text == "" | textBox4.Text.Length < 1 | textBox4.Text.Length > 4) { Application.OpenForms[5].Close(); Form6 Form6 = new Form6("Некорректно введены данные"); Form6.Show(); }
            else
            {
                try
                {
                    Convert.ToInt32(textBox6.Text);
                    Convert.ToInt32(textBox3.Text);
                    Convert.ToString(textBox5.Text);
                    Convert.ToString(textBox10.Text);
                    Convert.ToString(comboBox1.Text);
                    Convert.ToString(textBox9.Text);
                    Convert.ToString(textBox4.Text);
                    Convert.ToBoolean(comboBox2.Text);
                    try
                    {
                        NpgsqlConnection conn = new NpgsqlConnection(conn6);
                        conn.Open();
                        NpgsqlCommand comm = new NpgsqlCommand();
                        comm.Connection = conn;
                        comm.CommandType = CommandType.Text;
                        comm.CommandText = "CALL insert_view_raspisanie (" + textBox6.Text + ",'" + textBox5.Text + "','" + textBox10.Text + "','" + textBox9.Text + "'," + textBox3.Text + ",'" + textBox4.Text + "','" + comboBox1.Text + "'," + comboBox2.Text + ")";
                        NpgsqlDataReader dr = comm.ExecuteReader();
                        Application.OpenForms[5].Close();
                        Application.OpenForms[4].Close();
                        Form22 Form22 = new Form22(conn6);
                        Form22.Show();
                    }
                    catch
                    {
                        Application.OpenForms[5].Close();
                        Form6 Form6 = new Form6("Некорректно введены данные");
                        Form6.Show();
                    }
                    
                }
                catch (FormatException)
                {
                    Application.OpenForms[5].Close();
                    Form6 Form6 = new Form6("Некорректно введены данные");
                    Form6.Show();
                }
            }
        }

        private void Form23_Load(object sender, EventArgs e)
        {
        }
    }
}
