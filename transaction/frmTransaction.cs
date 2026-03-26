using BankManagementSystem.accounts;
using BankManagementSystem.Global_Classes;
using BankManagementSystem.People.Controls;
using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem.transaction
{
    public partial class frmTransaction : Form
    {

        enum enTransactionType { deposit = 1 , withdraw = 2 ,transfer = 3 }
        enTransactionType TransactionType;

        Transactions Transaction;
        TransactionType transactionType;


        public frmTransaction(int transactionType)
        {
            InitializeComponent();

            if (transactionType == 1)
                TransactionType = enTransactionType.deposit;
            else if (transactionType == 2)
                TransactionType = enTransactionType.withdraw;
            else
                TransactionType = enTransactionType.transfer;

        }
      
        void SetGroupBoxReadOnly(GroupBox groupBox, bool isReadOnly)
        {
            foreach (Control ctrl in groupBox.Controls)
            {
                if (ctrl is TextBox)
                    ((TextBox)ctrl).ReadOnly = isReadOnly;

                else if (ctrl is ComboBox)
                    ((ComboBox)ctrl).Enabled = !isReadOnly;

                else if (ctrl is Button)         
                    if(ctrl!=btnClose)
                        ctrl.Enabled = !isReadOnly;
            
                else
                    ctrl.Enabled = !isReadOnly;
            }
        }
     
        private void LoadDeposit()
        {
            lalTitle.Text = "Deposit";
            lalToAccount.Visible = false;
            txtToAccount.Visible = false;

            llAccountInfo.Visible = false;
            
        }
        private void LoadWithdraw()
        {
            lalTitle.Text = "Withdraw";
            lalToAccount.Visible = false;
            txtToAccount.Visible = false;
            llAccountInfo.Visible = false;

        }
        private void LoadTransfer()
        {
            lalTitle.Text = "Transfer";
            llAccountInfo.Visible = true;
            llAccountInfo.Enabled = false;
            txtToAccount.Visible = true;

        }

        private void frmTransaction_Load(object sender, EventArgs e)
        {
            
                
            Transaction = new Transactions();

            lalTransactionDate.Text = DateTime.Now.ToShortDateString();

            switch (TransactionType)
            {
                case enTransactionType.deposit:
                    LoadDeposit();
                    break;
                case enTransactionType.withdraw:
                    LoadWithdraw();
                    break;
                case enTransactionType.transfer:
                    LoadTransfer();
                    break;
                default:
                    break;
            }

            SetGroupBoxReadOnly(gbTrsnsaction, true);


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    

       

       
       
        private void llAccountInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAccountDetails frm = new frmAccountDetails(int.Parse(txtToAccount.Text));
            frm.ShowDialog();
        }

        private void ctrAccountInfoWithFilter1_OnAccountSelected(int obj)
        {
            if (ctrAccountInfoWithFilter1.AccountID == -1)
            {
                MessageBox.Show("Please Select a Acccount", "Select a Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ctrAccountInfoWithFilter1.FilterFocuse();
                return;
            }

            SetGroupBoxReadOnly(gbTrsnsaction, false);

        }


        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Accounts.Find(ctrAccountInfoWithFilter1.AccountID).isActive)
            {
                MessageBox.Show("Account is not active, you are not making any transaction.", "Not Active", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetGroupBoxReadOnly(gbTrsnsaction, true);
                btnClose.Enabled = true;
                return;
            }

            Transaction.Amount = double.Parse(txtAmount.Text);
           
            Transaction.TransactionDate = DateTime.Now;
            Transaction.TransactionTypeID = (int)TransactionType;
            if (TransactionType == enTransactionType.transfer)
            {
                Transaction.ToAccountID = int.Parse(txtToAccount.Text);

            }
           // Transaction.CreatedByUserID = 1;
            Transaction.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            Transaction.AccountID = ctrAccountInfoWithFilter1.AccountID;

            if (Transaction.Save())
            {
                SetGroupBoxReadOnly(gbTrsnsaction, true);
                btnClose.Enabled = true;
                lalTransactionID.Text = Transaction.TransactionID.ToString();
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }

            else
                MessageBox.Show("Data Saved Not Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void txtAmount_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAmount.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAmount, "This field is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAmount, "");

            }
        }

        private void txtToAccount_Validating(object sender, CancelEventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtToAccount.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtToAccount, "This field is required!");
                llAccountInfo.Enabled = false;

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtToAccount, "");
                llAccountInfo.Enabled = true;
            }
            if (TransactionType != enTransactionType.transfer)
                return;

            if (!Accounts.isExistAccount(int.Parse(txtToAccount.Text.Trim())))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtToAccount, "This account is not exist, select another one!");
                llAccountInfo.Enabled = false;

            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtToAccount, "");
                llAccountInfo.Enabled = true;
            }

            if (!Accounts.Find(int.Parse(txtToAccount.Text.Trim())).isActive)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtToAccount, "This account is not active, select another one!");
                llAccountInfo.Enabled = false;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtToAccount, "");
                llAccountInfo.Enabled = true;
            }
        }

        private void txtToAccount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
                return;
            if (e.KeyChar == '.' && !txtAmount.Text.Contains('.'))
                return;
            if (e.KeyChar == (char)Keys.Back)
                return;
            e.Handled = true;
        }
    }
}
