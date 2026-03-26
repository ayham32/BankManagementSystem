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
    public partial class frmAccountDetails : Form
    {
        private int AccountID = -1;
        public frmAccountDetails(int accountID)
        {
            InitializeComponent();

            this.AccountID = accountID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAccountDetails_Load(object sender, EventArgs e)
        {
            ctrAccountInfo1.LoadAccountInfo(AccountID);
        }
    }
}
