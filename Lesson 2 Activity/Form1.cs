using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lesson_2_Activity
{
    public partial class Form1 : Form
    {
       
        double miscellaneousFee = 5000;

        public Form1()
        { 
            InitializeComponent();
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = ofd.FileName;
            }
        }

        private void txtUnitLecture_TextChanged(object sender, EventArgs e)
        {
            ComputeCreditUnits();
        }

        private void txtUnitLab_TextChanged(object sender, EventArgs e)
        {
            ComputeCreditUnits();
        }

        private void ComputeCreditUnits()
        {
            int lec = 0;
            int lab = 0;

            int.TryParse(txtUnitLecture.Text, out lec);
            int.TryParse(txtUnitLab.Text, out lab);

            txtCreditUnits.Text = (lec + lab).ToString();
        }

        
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            dgvCourses.Rows.Add(
                dgvCourses.Rows.Count + 1,
                txtCourseCode.Text,
                txtCourseDesc.Text,
                txtUnitLecture.Text,
                txtUnitLab.Text,
                txtCreditUnits.Text,
                txtTime.Text,
                txtDay.Text
            );

            ComputeTotalUnits();
            ComputeFees();
    
        }

        private void ComputeTotalUnits()
        {
            int totalUnits = 0;

            foreach (DataGridViewRow row in dgvCourses.Rows)
            {
                if (row.Cells[5].Value != null)
                {
                    int units;
                    if (int.TryParse(row.Cells[5].Value.ToString(), out units))
                    {
                        totalUnits += units;
                    }
                }
            }

            txtTotalUnits.Text = totalUnits.ToString();
        }

        private void ComputeFees()
        {
            int totalUnits = 0;
            int.TryParse(txtTotalUnits.Text, out totalUnits);

            double tuition = totalUnits;

            txtTuitionFee.Text = tuition.ToString("N2");
            txtMiscFeee.Text = miscellaneousFee.ToString("N2");

            double labFee = 0;
            double ciscoFee = 0;
            double examFee = 0;

            double.TryParse(txtLabFee.Text, out labFee);
            double.TryParse(txtCiscoFee.Text, out ciscoFee);
            double.TryParse(txtExamFee.Text, out examFee);

            double totalAll = tuition + miscellaneousFee + labFee + ciscoFee + examFee;

            txtTotalAll.Text = totalAll.ToString("N2");
        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtCourseCode.Clear();
            txtCourseDesc.Clear();
            txtUnitLecture.Clear();
            txtUnitLab.Clear();
            txtCreditUnits.Clear();
            txtTime.Clear();
            txtDay.Clear();

            txtTotalUnits.Clear();
            txtTuitionFee.Clear();
            txtMiscFeee.Clear();
            txtLabFee.Clear();
            txtCiscoFee.Clear();
            txtExamFee.Clear();
            txtTotalAll.Clear();

            pictureBox1.Image = null;
            txtCourseCode.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            btnNew.PerformClick();
        }
    }
}
