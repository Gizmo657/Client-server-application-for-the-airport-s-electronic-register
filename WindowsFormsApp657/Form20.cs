using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form20 : Form
    {
        string conn4 = "";
        public Form20(string conn3)
        {
            conn4 = conn3;
            InitializeComponent();
        }
        private void Form20_Load(object sender, EventArgs e)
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
                if (textBox6.Text == "" ) { Application.OpenForms[4].Close(); Form6 Form6 = new Form6("Некорректно введены данные"); Form6.Show(); }
                else
                {
                    try
                    {
                        Convert.ToInt32(textBox6.Text);
                        try
                        {
                            NpgsqlConnection conn = new NpgsqlConnection(conn4);
                            conn.Open();
                            NpgsqlCommand comm = new NpgsqlCommand();
                            comm.Connection = conn;
                            comm.CommandType = CommandType.Text;
                            comm.CommandText = "CALL delete_schedule (" + textBox6.Text + ")";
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
    }
}
