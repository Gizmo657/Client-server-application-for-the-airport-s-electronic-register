using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form5 : Form
    {
        string conn4 = "";
        public Form5(string conn3)
        {
            conn4 = conn3;
            InitializeComponent();
        }
        private void Form5_Load(object sender, EventArgs e)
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
                if (textBox4.Text == "" | textBox3.Text == "") { Application.OpenForms[4].Close(); Form6 Form6 = new Form6("Некорректно введены данные"); Form6.Show(); }
                try
                {
                    Convert.ToInt32(textBox3.Text);
                    Convert.ToString(textBox4.Text);
                    try
                    {
                        NpgsqlConnection conn = new NpgsqlConnection(conn4);
                        conn.Open();
                        NpgsqlCommand comm = new NpgsqlCommand();
                        comm.Connection = conn;
                        comm.CommandType = CommandType.Text;
                        comm.CommandText = "CALL insert_air_fleet (" + textBox3.Text + ",'" + textBox4.Text + "')";
                        NpgsqlDataReader dr = comm.ExecuteReader();
                        Application.OpenForms[4].Close();
                        Application.OpenForms[3].Close();
                        Form4 Form4 = new Form4(conn4);
                        Form4.Show();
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
}
