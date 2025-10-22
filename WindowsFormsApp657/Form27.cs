using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form27 : Form
    {
        string conn5 = "";
        public Form27(string conn4)
        {
            conn5 = conn4;
            InitializeComponent();
        }
        private void Form27_Load(object sender, EventArgs e)
        {
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (conn5.Contains("user;"))
            {
                Application.OpenForms[5].Close();
                Form6 Form6 = new Form6("Недостаточно прав доступа");
                Form6.Show();
            }
            else
            {
                try
                {
                    Convert.ToInt32(textBox3.Text);
                    NpgsqlConnection conn = new NpgsqlConnection(conn5);
                    conn.Open();
                    NpgsqlCommand comm = new NpgsqlCommand();
                    comm.Connection = conn;
                    comm.CommandType = CommandType.Text;
                    comm.CommandText = "CALL history_try_del (" + textBox3.Text + ")";
                    NpgsqlDataReader dr = comm.ExecuteReader();
                    Application.OpenForms[5].Close();
                    Application.OpenForms[4].Close();
                    Form26 Form26 = new Form26(conn5);
                    Form26.Show();
                }
                catch (FormatException)
                {
                    Application.OpenForms[5].Close();
                    Form6 Form6 = new Form6("Некорректно введены данные");
                    Form6.Show();
                }
            }
        }
    }
}
