using BankManagementSystem.clients;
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

namespace BankManagementSystem.accounts
{
    public partial class frmAddEditAccount : Form
    {


        private enum enMode { Add = 0 , Update = 1}
        private enMode Mode;
        private int AccountID = -1;
        private Accounts Account;


        public frmAddEditAccount()
        {
            InitializeComponent();
            Mode = enMode.Add;
        }
        public frmAddEditAccount(int AccountID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            this.AccountID = AccountID;
        }

        private void RefreshAccount()
        {
            if(Mode == enMode.Add)
            {
                this.Text = "Add Account";
                lalTitle.Text = "Add New Account";
                Account = new Accounts();
                llClientInfo.Enabled = false;

            }

            else
            {
                this.Text = "Edit Account";
                lalTitle.Text = "Edit Account";
                llClientInfo.Enabled = true;

            }

            txtClientID.Text = "";
            txtBalance.Text = "";
            checkIsActive.Checked = true;
            lalCreationDate.Text = DateTime.Now.ToShortDateString();


        }

        private void LoadData()
        {
            Account = Accounts.Find(AccountID);
            if(Account == null)
            {
                MessageBox.Show("Account is not exist" , "Not Found" , MessageBoxButtons.OK  , MessageBoxIcon.Error);
                this.Close();
                return;
            }
            lalAccountID.Text = Account.AccountID.ToString();
            txtClientID.Text = Account.ClientID.ToString();
            txtClientID.Enabled = false;
            txtBalance.Text = Account.Balance.ToString();
            checkIsActive.Checked = Account.isActive;
            lalCreationDate.Text = Account.CreationDate.ToShortDateString();

            llAddClient.Enabled = false;
            llClientInfo.Enabled = true;

        }

        private void frmAddEditAccount_Load(object sender, EventArgs e)
        {
            RefreshAccount();
            if (Mode == enMode.Update)
                LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llAddClient_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditClient frm = new frmAddEditClient();
            frm.ShowDialog();
            if (frm.Save)
            {
                txtClientID.Text = frm.ClientID.ToString();
                llClientInfo.Enabled = true;
                Account.ClientID = frm.ClientID;
            }
        }

        private void llClientInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmClientInfo frm = new frmClientInfo(Account.ClientID);
            frm.ShowDialog();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Account.ClientID = Convert.ToInt32( txtClientID.Text);
            Account.Balance = Convert.ToDouble(txtBalance.Text);
            Account.isActive = checkIsActive.Checked;
            Account.CreationDate = DateTime.Now;

            if (Account.Save())
            {
                Mode = enMode.Update;
                this.Text = "Edit Account";
                lalTitle.Text = "Edit Account";
                llClientInfo.Enabled = true;
                lalAccountID.Text = Account.AccountID.ToString();
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
                MessageBox.Show("Data Was Not Saved Successfully", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Error);

       

    }

    private void txtClientID_KeyPress(object sender, KeyPressEventArgs e)
    {
        e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
    }

    private void txtBalance_KeyPress(object sender, KeyPressEventArgs e)
    {
        e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
    }

    private void txtClientID_Validating(object sender, CancelEventArgs e)
    {
        if (string.IsNullOrEmpty(txtClientID.Text))
        {
            e.Cancel = true;
            errorProvider1.SetError(txtClientID, " You cann`t leave it empty");
            txtClientID.Focus();
        }

        else
        {
            e.Cancel = false;
            errorProvider1.SetError(txtClientID, "");

        }

        if (!Clients.isClientExistByClientID(int.Parse(txtClientID.Text)))
        {
            e.Cancel = true;
            errorProvider1.SetError(txtClientID, "Client is not exist");
            txtClientID.Focus();
        }

        else
        {
            e.Cancel = false;
            errorProvider1.SetError(txtClientID, "");
        }


    }

    private void txtBalance_Validating(object sender, CancelEventArgs e)
    {
        if (string.IsNullOrEmpty(txtBalance.Text))
        {
            e.Cancel = true;
            errorProvider1.SetError(txtBalance, " You cann`t leave it empty");
            txtBalance.Focus();
        }

        else
        {
            e.Cancel = false;
            errorProvider1.SetError(txtBalance, "");

        }
        }
    }
}
