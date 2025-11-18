using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Library_Management_System
{
    public partial class Search : Form
    {
        public Search()
        {
            InitializeComponent();
        }
        string connectionString = @"Server=MSI\DBSERVER; Database=LibraryDB; Trusted_Connection=True;";
        public void LoadAllBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Books";   // show everything
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        public void SearchBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string title = txtSearchBookID.Text.Trim();

                string query = (title == "")
                    ? "SELECT * FROM Books"
                    : "SELECT * FROM Books WHERE Title LIKE @Title";

                SqlCommand cmd = new SqlCommand(query, con);

                if (title != "")
                    cmd.Parameters.AddWithValue("@Title", "%" + title + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                // Move BookID to first column
                if (dataGridView1.Columns.Contains("BookID"))
                {
                    dataGridView1.Columns["BookID"].DisplayIndex = 0;
                }
            }
        }


        private void Search_Load(object sender, EventArgs e)
        {
            SearchBooks();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            SearchBooks();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
