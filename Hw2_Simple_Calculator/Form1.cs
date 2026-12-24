using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hw2_Simple_Calculator
{
    public partial class Form1 : Form
    {
        private double First_Number;
        private double Second_Number;
        private double Result;
         
        public Form1()
        {
            InitializeComponent();
        }
        //This Division Action Button Method
        private void btnDivide_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";
            if (!ValidateData())
            {
                MessageBox.Show("Entered data is incorrect!", "Wrong Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Here we test if the second number is Zero which it is Wrong Matmetically
                if (Second_Number == 0)
                {
                    MessageBox.Show("Cannot Divide By Zero", "Warning Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            Result = First_Number / Second_Number;
            lblResult.Text = Result.ToString();
            ClearInputs();
        }
        //This Multiplication Action Button Method
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";
            if (!ValidateData()) 
            {
                MessageBox.Show("Entered data is incorrect!", "Wrong Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Result = First_Number * Second_Number;
            lblResult.Text = Result.ToString();
            ClearInputs();

        }
        //This Substruct Action Button Method
        private void btnSubstruct_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";
            if (!ValidateData()) 
            {
                MessageBox.Show("Entered data is incorrect!", "Wrong Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Result = First_Number - Second_Number;
            lblResult.Text = Result.ToString();
            ClearInputs();

        }
        //This Substract Action Button Method
        private void btnAdd_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";
            if (!ValidateData()) 
            {
                MessageBox.Show("Entered data is incorrect!", "Wrong Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Result = First_Number + Second_Number;
            lblResult.Text = Result.ToString();
            ClearInputs();
        }
        //This Function To Check The Validation Of Entered Data
        private bool ValidateData() 
        {
            errorProvider1.Clear();
            bool isValdate = true;
            if (!double.TryParse(txtboxFnum.Text.Trim(), out double Fnumber))
            {
                errorProvider1.SetError(txtboxFnum, "Only numbers are accepted!");
                txtboxFnum.Focus();
                isValdate = false;
            }
            else 
            {
                First_Number = Fnumber;
            }
            if (!double.TryParse(txtBoxSecNum.Text.Trim(), out double Snumber))
            {
                errorProvider1.SetError(txtBoxSecNum, "Only numbers are accepted!");
                txtBoxSecNum.Focus();
                isValdate = false;
            }
            else 
            {
                Second_Number = Snumber;
            }
            return isValdate;
        }
        //This Function To Clear The Controls
        private void ClearInputs() 
        {
            errorProvider1.Clear();
            txtboxFnum.Text = "";
            txtBoxSecNum.Text = "";
        }

 
    }
}
