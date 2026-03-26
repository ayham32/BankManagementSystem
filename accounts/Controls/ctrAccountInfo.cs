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

namespace BankManagementSystem.accounts.Controls
{
    public partial class ctrAccountInfo : UserControl
    {

        public int AccountID { get; set; }
        public ctrAccountInfo()
        {
            InitializeComponent();
        }


        public void LoadAccountInfo(int AccountID)
        {
            this.AccountID = AccountID;
            Accounts Account = Accounts.Find(AccountID);
            if (Account == null)
            {
                MessageBox.Show("Account is not exist", "Not Exist", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctrClientCard1.LoadClientInfo(Account.ClientID);
            lalAccountID.Text = AccountID.ToString();
            lalBalance.Text = Account.Balance.ToString();
            cheackIsActive.Checked = Account.isActive;
            cheackIsActive.Enabled = false;
            lalCreationDate.Text = Account.CreationDate.ToShortDateString();


        }


    }
}
