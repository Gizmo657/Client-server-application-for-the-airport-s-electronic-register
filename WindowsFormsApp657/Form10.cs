using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form10 : Form
    {
        string conn4="";
        public Form10(string conn3)
        {
            conn4 = conn3;
            InitializeComponent();
        }
        private void Form10_Load(object sender, EventArgs e)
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
                if ((textBox3.Text == "" | textBox4.Text == "")&(textBox3.Text.Length != 2)) { Application.OpenForms[4].Close(); Form6 Form6 = new Form6("Некорректно введены данные"); Form6.Show(); }
                try
                {
                    Convert.ToString(textBox3.Text);
                    Convert.ToString(textBox4.Text);
                    try
                    {
                        NpgsqlConnection conn = new NpgsqlConnection(conn4);
                        conn.Open();
                        NpgsqlCommand comm = new NpgsqlCommand();
                        comm.Connection = conn;
                        comm.CommandType = CommandType.Text;
                        comm.CommandText = "CALL insert_airlines ('" + textBox3.Text + "','" + textBox4.Text + "')";
                        NpgsqlDataReader dr = comm.ExecuteReader();
                        Application.OpenForms[4].Close();
                        Application.OpenForms[3].Close();
                        Form9 Form9 = new Form9(conn4);
                        Form9.Show();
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
