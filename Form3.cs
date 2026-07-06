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
    public partial class CourseForm : Form
    {
        public CourseForm()
        {
            InitializeComponent();
            LoadCourseData();
        }

        private void LoadCourseData()
        {
            string connectionString = "Data Source=DESKTOP-OUKTO7J\\SQLEXPRESS;Initial Catalog=relationaldbms;Integrated Security=True;";
            string query = "SELECT * FROM Course"; // Ensure the correct table name

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt; // Bind the data to DataGridView
            }
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            LoadCourseData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-OUKTO7J\\SQLEXPRESS;Initial Catalog=relationaldbms;Integrated Security=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("InsertCourse", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CourseID", txtcid.Text);
                cmd.Parameters.AddWithValue("@CourseName", txtcn.Text);
                cmd.Parameters.AddWithValue("@Credits", Convert.ToInt32(txtc.Text)); // Make sure it's an int

                cmd.ExecuteNonQuery();
                MessageBox.Show("Course added successfully!");
                LoadCourseData();
            }
        }
    }
}
