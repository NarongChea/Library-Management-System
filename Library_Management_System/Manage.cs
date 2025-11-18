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
    public partial class Manage : Form
    {
        public Manage()
        {
            InitializeComponent();
        }
        string connectionString = @"Server=MSI\DBSERVER; Database=LibraryDB; Trusted_Connection=True;";
        private void LoadBooks()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Books";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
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

        private void Manage_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int year;
            decimal price;

            if (!int.TryParse(txtYear.Text, out year))
            {
                MessageBox.Show("Year must be a number!");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Price must be a valid decimal number!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Books (Title, Author, YearPublished, Price) VALUES (@Title, @Author, @YearPublished, @Price)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", txtName.Text);
                cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@YearPublished", year);
                cmd.Parameters.AddWithValue("@Price", price);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Book Added!");
                LoadBooks();
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a book first.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                int bookID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["BookID"].Value);

                string query = "UPDATE Books SET Title=@Title, Author=@Author, YearPublished=@YearPublished, Price=@Price WHERE BookID=@BookID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookID", bookID);
                cmd.Parameters.AddWithValue("@Title", txtName.Text);
                cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@YearPublished", txtYear.Text);
                cmd.Parameters.AddWithValue("@Price", txtPrice.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Book Updated!");
                LoadBooks();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a book to delete.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                int bookID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["BookID"].Value);

                string query = "DELETE FROM Books WHERE BookID=@BookID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookID", bookID);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Book Removed!");
                LoadBooks();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtName.Text = row.Cells["Title"].Value.ToString();
                txtAuthor.Text = row.Cells["Author"].Value.ToString();
                txtYear.Text = row.Cells["YearPublished"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
            }
        }
    }
}
