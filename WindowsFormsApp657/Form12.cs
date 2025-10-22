using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form12 : Form
    {
        string conn4 = "";
        public Form12(string conn3)
        {
            conn4 = conn3;
            InitializeComponent();
        }
        private void Form12_Load(object sender, EventArgs e)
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
                if ((textBox3.Text == "") & (textBox3.Text.Length != 2)) { Application.OpenForms[4].Close(); Form6 Form6 = new Form6("Некорректно введены данные"); Form6.Show(); }
                try
                {
                    Convert.ToString(textBox3.Text);
                    NpgsqlConnection conn = new NpgsqlConnection(conn4);
                    conn.Open();
                    NpgsqlCommand comm = new NpgsqlCommand();
                    comm.Connection = conn;
                    comm.CommandType = CommandType.Text;
                    comm.CommandText = "CALL delete_airlines ('" + textBox3.Text + "')";
                    NpgsqlDataReader dr = comm.ExecuteReader();
                    Application.OpenForms[4].Close();
                    Application.OpenForms[3].Close();
                    Form9 Form9 = new Form9(conn4);
                    Form9.Show();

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
