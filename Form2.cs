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

namespace relational
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
            LoadStudentData(); // Load data when the form opens
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadStudentData(); // Refresh data on form load
        }

        private void LoadStudentData()
        {
            string connectionString = "Data Source=DESKTOP-OUKTO7J\\SQLEXPRESS;Initial Catalog=relationaldbms;Integrated Security=True;";
            string query = "SELECT * FROM Student"; // Ensure the correct table name

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt; // Bind the data to DataGridView
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-OUKTO7J\\SQLEXPRESS;Initial Catalog=relationaldbms;Integrated Security=True;"))
            {
                // Open connection
                con.Open();

                // Prepare command to call stored procedure
                SqlCommand cmd = new SqlCommand("InsertStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters
                cmd.Parameters.AddWithValue("@StudentID", txtstuid.Text);
                cmd.Parameters.AddWithValue("@Name", txtn.Text);
                cmd.Parameters.AddWithValue("@Age", Convert.ToInt32(txta.Text)); // Ensure age is an integer

                // Execute
                cmd.ExecuteNonQuery();

                // Close connection
                con.Close();

                // Notify user and reload data
                MessageBox.Show("Student added successfully!");
                LoadStudentData();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
