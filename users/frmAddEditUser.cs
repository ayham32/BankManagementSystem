using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem.users
{
    public partial class frmAddEditUser : Form
    {

        private enum enMode { Add =  0, Update = 1 }
        private enMode Mode;
        private int userID = -1;
        private Users User;
        
        public frmAddEditUser()
        {
            InitializeComponent();
            Mode = enMode.Add;
        }

        public frmAddEditUser(int UserID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            userID = UserID;
        }

        private void RestDefualtValues()
        {
            if (Mode == enMode.Add)
            {
                this.Text = "Add User";
                lalTitle.Text = "Add New User";
                User = new Users();
                tpLoginInfo.Enabled = false;
                ctrlPersonCardWithFilter1.FilterFocuse();
            
            }

            else
            {
                this.Text = "Edit User";
                lalTitle.Text = "Edit User";
                tpLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }
            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            checkActive.Checked = true;
            
        }

        private void LoadData()
        {
            User =Users.Find(userID);
            if( User == null)
            {
                MessageBox.Show($"No User With ID: {userID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            
            }

            labUserID.Text = userID.ToString();
            txtUserName.Text = User.UserName;
            txtPassword.Text = User.Password;
            txtConfirmPassword.Text = User.Password;
            checkActive.Checked = User.isActive;
            ctrlPersonCardWithFilter1.LoadPersonInfo(User.PersonID);
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            

        }

        private void Validating(TextBox text, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(text.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(text, " You cann`t leave it empty");
                text.Focus();
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(text, "");

            }
        }

 


        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            RestDefualtValues();
            if (Mode == enMode.Update)
                LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true; 
                tpUserInfo.SelectedTab = tpUserInfo.TabPages["tpLoginInfo"];
                return;
            }

            if(ctrlPersonCardWithFilter1.PersonID != -1)
            {
                if (Users.isUserExistForPersonID(ctrlPersonCardWithFilter1.PersonID))
                {
                    MessageBox.Show("Selected Person Already Has a User, Choose Another One.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ctrlPersonCardWithFilter1.FilterFocuse();
                }
                else
                {
                    btnSave.Enabled = true;
                    tpLoginInfo.Enabled = true;
                    tpUserInfo.SelectedTab = tpUserInfo.TabPages["tpLoginInfo"]; 
                }

            }
            else
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ctrlPersonCardWithFilter1.FilterFocuse();
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User .UserName = txtUserName.Text;
            User.Password = txtPassword.Text;
            User.PersonID = ctrlPersonCardWithFilter1.PersonID;
            User.isActive = checkActive.Checked;

            if (User.Save())
            {
                labUserID.Text = User.UserID.ToString();
                Mode = enMode.Update;
                this.Text = "Edit User";
                lalTitle.Text = "Edit User";
                tpLoginInfo.Enabled = false;
                btnSave.Enabled = false;
                ctrlPersonCardWithFilter1.FilterEnabled = false;
                btnClose.Focus();
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
                MessageBox.Show("Data Was Not Saved Successfully", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void txtUserName_Validating_1(object sender, CancelEventArgs e)
        {
            Validating(txtUserName, e);
        }
 
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            Validating(txtPassword, e);
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
           Validating(txtConfirmPassword, e);

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Not Matching");
                txtConfirmPassword.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, "");

            }
        }
    }
}
