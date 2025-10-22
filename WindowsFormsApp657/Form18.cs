using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form18 : Form
    {
        string conn4 = "";
        public Form18(string conn3)
        {
            conn4 = conn3;
            InitializeComponent();
        }
        private void Form18_Load(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (conn4.Contains("user;"))
            {
                Application.OpenForms[4].Close();
                Form6 Form6 = new Form6("Недостаточно прав доступа");
                Form6.Show();
            }
            else
            {
                if (textBox6.Text == "" | textBox3.Text == "" | textBox5.Text == "" | textBox10.Text == "" | comboBox1.Text == "" | comboBox2.Text == "" | textBox9.Text == "" | textBox9.Text.Length != 2 | textBox4.Text == "" | textBox4.Text.Length < 1 | textBox4.Text.Length > 4) { Application.OpenForms[4].Close(); Form6 Form6 = new Form6("Некорректно введены данные"); Form6.Show(); }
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
                            NpgsqlConnection conn = new NpgsqlConnection(conn4);
                            conn.Open();
                            NpgsqlCommand comm = new NpgsqlCommand();
                            comm.Connection = conn;
                            comm.CommandType = CommandType.Text;
                            comm.CommandText = "CALL insert_schedule (" + textBox6.Text + ",'" + textBox5.Text + "','" + textBox10.Text + "','" + textBox9.Text + "'," + textBox3.Text + ",'" + textBox4.Text + "','" + comboBox1.Text + "'," + comboBox2.Text + ")";
                            NpgsqlDataReader dr = comm.ExecuteReader();
                            Application.OpenForms[4].Close();
                            Application.OpenForms[3].Close();
                            Form17 Form17 = new Form17(conn4);
                            Form17.Show();
                        }
                        catch
                        {
                            Application.OpenForms[4].Close();
                            Form6 Form6 = new Form6("Некорректно введены данные");
                            Form6.Show();
                        }
                    }
                    catch (FormatException)
                    {
                        Application.OpenForms[4].Close();
                        Form6 Form6 = new Form6("Некорректно введены данные");
                        Form6.Show();
                    }
                }
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e){}
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e){}
    }
}
