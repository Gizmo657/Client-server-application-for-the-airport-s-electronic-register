using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form13 : Form
    {
        string conn3 = "";
        public Form13(string conn2)
        {
            conn3 = conn2;
            InitializeComponent();
        }

        private void Form13_Load(object sender, EventArgs e)
        {
            NpgsqlConnection conn = new NpgsqlConnection(conn3);
            conn.Open();
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = conn;
            comm.CommandType = CommandType.Text;
            comm.CommandText = "SELECT gate_id as id_гейта, airplane_id as id_самолёта FROM gates";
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
            Application.OpenForms[2].Show();
            Application.OpenForms[3].Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form14 Form14 = new Form14(conn3);
            Form14.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form15 Form15 = new Form15(conn3);
            Form15.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            Form16 Form16 = new Form16(conn3);
            Form16.Show();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (conn3.Contains("user;"))
            {
                Form6 Form6 = new Form6("Недостаточно прав доступа");
                Form6.Show();
            }
            else
            {
                NpgsqlConnection conn = new NpgsqlConnection(conn3);
                conn.Open();
                NpgsqlCommand comm = new NpgsqlCommand();
                comm.Connection = conn;
                comm.CommandType = CommandType.Text;
                comm.CommandText = "CALL kur_trig()";
                comm.ExecuteReader();
                comm.Dispose();
                conn.Close();
                Application.OpenForms[3].Close();
                Form13 Form13 = new Form13(conn3);
                Form13.Show();
            }
        }
    }
}
