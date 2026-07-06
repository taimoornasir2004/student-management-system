using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace relational
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnstu_Click(object sender, EventArgs e)
        {
            
        }

        private void btncourse_Click(object sender, EventArgs e)
        {
           
        }

        private void btnenrollment_Click(object sender, EventArgs e)
        {
            EnrollmentForm enrollmentForm = new EnrollmentForm();
            enrollmentForm.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            studentForm.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            CourseForm courseForm = new CourseForm();
            courseForm.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            //EnrollmentForm enrollmentForm = new EnrollmentForm();
            EnrollmentForm enrollmentForm = new EnrollmentForm();
            enrollmentForm.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
