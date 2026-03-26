using BankManagementSystem.Properties;
using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BankManagementSystem.users
{
    public partial class frmChangePassword : Form
    {
        int UserID;
        Users User; 
        public frmChangePassword(int userID)
        {
            InitializeComponent();
            UserID = userID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            User = Users.Find(UserID);

            if (User == null) 
            {
                MessageBox.Show("User is not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctrlUserCard1.LoadUserInfo(UserID);
            txtCurrentPass.Focus();



        }
        private void Validating(System.Windows.Forms.TextBox text, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(text.Text))
            {
                errorProvider1.SetError(text, "The Value Cannot Be Left Blank");
                text.Focus();
                e.Cancel = true;

            }
            else
            {
                errorProvider1.SetError(text, "");
                e.Cancel = false;
            }
        }

        private void txtCurrentPass_Validating(object sender, CancelEventArgs e)
        {
            
            Validating(txtCurrentPass, e);


            if (!Users.CurrentPassword(UserID, txtCurrentPass.Text))
            {
                errorProvider1.SetError(txtCurrentPass, "The Value Cannot Be Left Blank");
                txtCurrentPass.Focus();
                e.Cancel = true;
            }

            else
            {
                errorProvider1.SetError(txtCurrentPass, "");
                e.Cancel = false;
            }

        }

        private void txtNewPass_Validating(object sender, CancelEventArgs e)
        {
            Validating(txtNewPass,e);
        }

        private void txtConfirmPass_Validating(object sender, CancelEventArgs e)
        {
            Validating(txtConfirmPass, e);
            if (txtNewPass.Text != txtConfirmPass.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPass, "Not Matching");
                txtConfirmPass.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPass, "");

            }

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (pbHide.Image == Resources.eye__1_)
            {
                pbHide.Image = Resources.hidden;
                txtConfirmPass.PasswordChar = '*';
                txtCurrentPass.PasswordChar = '*';
                txtNewPass.PasswordChar = '*';
            }
            else 
            {
                pbHide.Image = Resources.eye__1_;
                txtConfirmPass.PasswordChar = default;
                txtCurrentPass.PasswordChar =default ;
                txtNewPass.PasswordChar = default;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if (Users.ChangePassword(UserID, txtConfirmPass.Text))
                MessageBox.Show("Change Password Successfully", "Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Change Password Not Successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }
    }
    
}


