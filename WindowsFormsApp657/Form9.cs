using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form9 : Form
    {
        string conn3 = "";
        public Form9(string conn2)
        {
            conn3 = conn2;
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            NpgsqlConnection conn = new NpgsqlConnection(conn3);
            conn.Open();
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = conn;
            comm.CommandType = CommandType.Text;
            comm.CommandText = "SELECT airline_id as id_авиакомпании, airline_name as название_авиакомпании FROM airlines";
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
        private void Form9_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[2].Show();
            Application.OpenForms[3].Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form10 Form10 = new Form10(conn3);
            Form10.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form11 Form11 = new Form11(conn3);
            Form11.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form12 Form12 = new Form12(conn3);
            Form12.Show();
        }
    }
}
