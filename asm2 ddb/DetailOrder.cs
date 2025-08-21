using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace asm2_ddb
{
    public partial class DetailOrder : Form
    {
        string connectionString = @"Data Source=LAPTOP-25TBG3RP\SQLEXPRESS;Initial Catalog=QLBH;Integrated Security=True";
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter adt;
        DataTable dt = new DataTable();

        public DetailOrder()
        {
            InitializeComponent();
        }

        
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

      
        private void floadDetailOrder(object sender, EventArgs e)
        {
            con = new SqlConnection(connectionString);
            con.Open();

            string query = "SELECT * FROM Invoice";
            cmd = new SqlCommand(query, con);
            adt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adt.Fill(dt);
            detailGridView.DataSource = dt;
            con.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            var user=new fUser();
            user.ShowDialog();
            this.Close();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            con = new SqlConnection(connectionString);
            con.Open();

            string query = "SELECT * FROM Invoice";
            cmd = new SqlCommand(query, con);
            adt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adt.Fill(dt);
            detailGridView.DataSource = dt;
            con.Close();
        }

        private void Load_detail(object sender, EventArgs e)
        {
            con = new SqlConnection(connectionString);
            con.Open();

            string query = "SELECT * FROM Invoice";
            cmd = new SqlCommand(query, con);
            adt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adt.Fill(dt);
            detailGridView.DataSource = dt;
            con.Close();

        }
    }
}
