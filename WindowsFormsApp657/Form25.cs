using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form25 : Form
    {
        string conn6 = "";
        public Form25(string conn5)
        {
            conn6 = conn5;
            InitializeComponent();
        }
        private void Form25_Load(object sender, EventArgs e)
        {
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "") { Application.OpenForms[5].Close(); Form6 Form6 = new Form6("Некорректно введены данные"); Form6.Show(); }
            else
            {
                try
                {
                    Convert.ToInt32(textBox6.Text);
                    try
                    {
                        NpgsqlConnection conn = new NpgsqlConnection(conn6);
                        conn.Open();
                        NpgsqlCommand comm = new NpgsqlCommand();
                        comm.Connection = conn;
                        comm.CommandType = CommandType.Text;
                        comm.CommandText = "CALL delete_view_raspisanie (" + textBox6.Text + ")";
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
    }
}
