using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Library_Management_System
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }
        string connectionString = @"Server=MSI\DBSERVER; Database=LibraryDB; Trusted_Connection=True;";
        public void LoadBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Books";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dataGridView1.DataSource = dt;

                // Force BookID to show as first column
                if (dataGridView1.Columns.Contains("BookID"))
                {
                    dataGridView1.Columns["BookID"].DisplayIndex = 0;
                }
            }
        }

        private void Home_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtStudentID.Text = row.Cells["StudentID"].Value?.ToString();
                txtBookID.Text = row.Cells["BookID"].Value.ToString();
                txtBookName.Text = row.Cells["Title"].Value.ToString();

                string status = row.Cells["Status"].Value.ToString();

                if (status == "Borrowed")
                    radioBorrow.Checked = true;
                else
                    radioAvailable.Checked = true;
            }
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Books SET StudentID=@StudentID, Title=@Title, Status=@Status WHERE BookID=@BookID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@StudentID", string.IsNullOrEmpty(txtStudentID.Text) ? (object)DBNull.Value : txtStudentID.Text);
                cmd.Parameters.AddWithValue("@Title", txtBookName.Text);
                cmd.Parameters.AddWithValue("@BookID", txtBookID.Text);
                cmd.Parameters.AddWithValue("@Status", radioBorrow.Checked ? "Borrowed" : "Available");

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Book updated successfully!");

                // Refresh grid
                LoadBooks();
            }
        }
    }
}
