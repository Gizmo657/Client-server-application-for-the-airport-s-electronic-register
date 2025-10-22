using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form15 : Form
    {
        string conn4 = "";
        public Form15(string conn3)
        {
            conn4 = conn3;
            InitializeComponent();
        }
        private void Form15_Load(object sender, EventArgs e)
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
                if ((textBox3.Text.Length < 1) & (textBox3.Text.Length > 4)) { Application.OpenForms[4].Close(); Form6 Form6 = new Form6("Некорректно введены данные"); Form6.Show(); }
                try
                {
                    string text4 = "'";
                    if (textBox4.Text == "") { }
                    else { text4 = "'," + Convert.ToString(textBox4.Text); }
                    Convert.ToString(textBox3.Text);
                    try
                    {
                        NpgsqlConnection conn = new NpgsqlConnection(conn4);
                        conn.Open();
                        NpgsqlCommand comm = new NpgsqlCommand();
                        comm.Connection = conn;
                        comm.CommandType = CommandType.Text;
                        comm.CommandText = "CALL update_gates ('" + Convert.ToString(textBox3.Text) + text4 + ")";
                        NpgsqlDataReader dr = comm.ExecuteReader();
                        Application.OpenForms[4].Close();
                        Application.OpenForms[3].Close();
                        Form13 Form13 = new Form13(conn4);
                        Form13.Show();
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
