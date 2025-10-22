using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form22 : Form
    {
        string conn5="";
        public Form22(string conn4)
        {
            conn5 = conn4;
            InitializeComponent();
        }
        private void Form22_Load(object sender, EventArgs e)
        {
            NpgsqlConnection conn = new NpgsqlConnection(conn5);
            conn.Open();
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = conn;
            comm.CommandType = CommandType.Text;
            comm.CommandText = "SELECT * FROM raspisanie";
            NpgsqlDataReader dr = comm.ExecuteReader();
            if (dr.HasRows)
            {
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
            }
            comm.Dispose();
            conn.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[3].Show();
            Application.OpenForms[4].Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (conn5.Contains("user;"))
            {
                Form6 Form6 = new Form6("Недостаточно прав доступа");
                Form6.Show();
            }
            else
            {
                Form23 Form23 = new Form23(conn5);
                Form23.Show();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (conn5.Contains("user;"))
            {
                Form6 Form6 = new Form6("Недостаточно прав доступа");
                Form6.Show();
            }
            else
            {
                Form24 Form24 = new Form24(conn5);
                Form24.Show();
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (conn5.Contains("user;"))
            {
                Form6 Form6 = new Form6("Недостаточно прав доступа");
                Form6.Show();
            }
            else
            {
                Form25 Form25 = new Form25(conn5);
                Form25.Show();
            }
        }
    }
}
