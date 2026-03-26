using BankManagementSystem.People.Controls;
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
    public partial class ctrAccountInfoWithFilter : UserControl
    {

        private int accountID = -1;
        public int AccountID { get { return accountID; } set { accountID = value; } }
        public ctrAccountInfoWithFilter()
        {
            InitializeComponent();
        }
        public event Action<int> OnAccountSelected;
        protected virtual void PersonSelcted(int PersonID)
        {
            Action<int> handler = OnAccountSelected;

            if (handler != null)
            {
                handler(PersonID);
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon");

                return;
            }
            accountID = int.Parse(txtFilter.Text);
            ctrAccountInfo1.LoadAccountInfo(int.Parse(txtFilter.Text));
            if (OnAccountSelected != null)
                OnAccountSelected(ctrAccountInfo1.AccountID);
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        public void FilterFocuse()
        {
            txtFilter.Text = "";
            txtFilter.Focus();
        }
    }
}
