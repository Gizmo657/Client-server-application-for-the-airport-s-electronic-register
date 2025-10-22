using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WindowsFormsApp657
{
    public partial class Form26 : Form
    {
        string conn4 = "";
        public Form26(string conn3)
        {
            conn4 = conn3;
            InitializeComponent();
        }
        private void Form26_Load(object sender, EventArgs e)
        {
            NpgsqlConnection conn = new NpgsqlConnection(conn4);
            conn.Open();
            NpgsqlCommand comm = new NpgsqlCommand();
            comm.Connection = conn;
            comm.CommandType = CommandType.Text;
            comm.CommandText = "SELECT old_flight_id as ID_рейса, time_ as Время, direction as Направление, airline_id as ID_авиакомпании, airplane_id as ID_самолёта, gate_id as ID_гейта, status as Статус, departure_arrival as Вылет☐_Прилёт☑ FROM history";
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
            if (conn4.Contains("user;"))
            {
                Form6 Form6 = new Form6("Недостаточно прав доступа");
                Form6.Show();
            }
            else
            {
                Form27 Form27 = new Form27(conn4);
                Form27.Show();
            }
        }
    }
}
