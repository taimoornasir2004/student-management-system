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
    public partial class EnrollmentForm : Form
    {
        public EnrollmentForm()
        {
            InitializeComponent();
            LoadEnrollmentData();
        }

        private void LoadEnrollmentData()
        {
            loadtable();
        }
        private void loadtable()
        {
            string connectionString = "Data Source=DESKTOP-OUKTO7J\\SQLEXPRESS;Initial Catalog=relationaldbms;Integrated Security=True;";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetEnrollmentDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt; // Bind the data to DataGridView
            }
        }

        
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void EnrollmentForm_Load(object sender, EventArgs e)
        {
            LoadEnrollmentData();
            LoadStudents();
            LoadCourses();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-OUKTO7J\\SQLEXPRESS;Initial Catalog=relationaldbms;Integrated Security=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("InsertEnrollment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentID", cbsid.Text);
                cmd.Parameters.AddWithValue("@CourseID", cbcid.Text);
                cmd.Parameters.AddWithValue("@EnrollmentDate", dtp.Value);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Enrollment added successfully!");
                loadtable();
            }
        }

        private void LoadStudents()
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-OUKTO7J\\SQLEXPRESS;Initial Catalog=relationaldbms;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("GetStudentIDs", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cbsid.Items.Add(reader["StudentID"].ToString());
                }
            }
        }

        private void LoadCourses()
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-OUKTO7J\\SQLEXPRESS;Initial Catalog=relationaldbms;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("GetCourseIDs", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cbcid.Items.Add(reader["CourseID"].ToString());
                }
            }

        }

        private void cbsid_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
