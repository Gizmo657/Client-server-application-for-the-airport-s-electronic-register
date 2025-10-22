using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form4 : Form
    {
        string conn3 = "";
        public Form4(string conn2)
        {
            conn3 = conn2;
            InitializeComponent();
        }
        private void Form4_Load(object sender, EventArgs e)
        {
            NpgsqlConnection conn = new NpgsqlConnection(conn3);
            conn.Open();
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = conn;
            comm.CommandType = CommandType.Text;
            comm.CommandText = "SELECT airplane_id as id_самолёта, airplane_model_name as Название_модели_самолёта FROM air_fleet";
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
        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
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
            Form5 Form5 = new Form5(conn3);
            Form5.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form7 Form7 = new Form7(conn3);
            Form7.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form8 Form8 = new Form8(conn3);
            Form8.Show();
        }
    }
}
