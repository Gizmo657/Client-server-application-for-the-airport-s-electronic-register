using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form17 : Form
    {
        string conn3 = "";
        public Form17(string conn2)
        {
            conn3 = conn2;
            InitializeComponent();
        }
        private void Form17_Load(object sender, EventArgs e)
        {
            NpgsqlConnection conn = new NpgsqlConnection(conn3);
            conn.Open();
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = conn;
            comm.CommandType = CommandType.Text;
            comm.CommandText = "SELECT flight_id as ID_рейса, time_ as Время, direction as Направление, airline_id as ID_авиакомпании, airplane_id as ID_самолёта, gate_id as ID_гейта, status as Статус, departure_arrival as Вылет☐_Прилёт☑ FROM schedule";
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
            Form18 Form18 = new Form18(conn3);
            Form18.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form19 Form19 = new Form19(conn3);
            Form19.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form20 Form20 = new Form20(conn3);
            Form20.Show();
        }
    }
}
