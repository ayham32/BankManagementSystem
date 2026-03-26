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
    public partial class frmManagementAccounts : Form
    {
        public frmManagementAccounts()
        {
            InitializeComponent();
        }

        DataTable dtAccounts = Accounts.GetAllAccounts();

        private void RefreshData()
        {
            dtAccounts = Accounts.GetAllAccounts();
            dataGridView1.DataSource = dtAccounts;
            labRecord.Text = dtAccounts.Rows.Count.ToString();
          
            if (dataGridView1.Rows.Count == 0)
            {
                cbFilter.Enabled = false;

            }
            else
                cbFilter.Enabled = true;

            cbFilter.Text = "None";
            txtFilter.Visible = (cbFilter.Text != "None");


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManagementAccounts_Load(object sender, EventArgs e)
        {
            RefreshData();

            if(dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "Account ID";
                dataGridView1.Columns[0].Width = 30;

                dataGridView1.Columns[1].HeaderText = "Client ID";
                dataGridView1.Columns[1].Width = 30;

                dataGridView1.Columns[2].HeaderText = "Creation Date";
                dataGridView1.Columns[2].Width = 60;

                dataGridView1.Columns[3].HeaderText = "Balnce";
                dataGridView1.Columns[3].Width = 50;


                dataGridView1.Columns[4].HeaderText = "Is Active";
                dataGridView1.Columns[4].Width = 20;

            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditAccount frm = new frmAddEditAccount();
            frm.ShowDialog();
            RefreshData();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditAccount frm = new frmAddEditAccount();
            frm.ShowDialog();
            RefreshData();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditAccount frm = new frmAddEditAccount((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshData();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAccountDetails frm = new frmAccountDetails((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure To Delete This Clients?", "Are You Sure", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Accounts.Delete((int)dataGridView1.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Deleted Is Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshData();
                }
                else
                    MessageBox.Show("Deleted Is Not Successfully.", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case"Account ID":
                    FilterColumn = "AccountID";
                    break;
                case "Client ID":
                    FilterColumn = "ClientID";
                    break;
                case "Creation Date":
                    FilterColumn = "CreationDate";
                    break;
                case "Balance":
                    FilterColumn = "Balance";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFilter.Text.Trim() == "" || FilterColumn == "None")
            {
                dtAccounts.DefaultView.RowFilter = "";
                labRecord.Text = dataGridView1.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "AccountID" || FilterColumn == "Balance")
                dtAccounts.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());
            else
                dtAccounts.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());

            labRecord.Text = dataGridView1.Rows.Count.ToString();


        }

        private void cbActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbActive.Text == "All")
                dtAccounts.DefaultView.RowFilter = "";
            else if (cbActive.Text == "Yes")
                dtAccounts.DefaultView.RowFilter = "[IsActive] = true";
            else if (cbActive.Text == "No")
                dtAccounts.DefaultView.RowFilter = "[IsActive] = false";

            labRecord.Text = dtAccounts.DefaultView.Count.ToString();


        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Account ID" || cbFilter.Text == "Balance")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)
            {
                cbActive.Visible = false;
                txtFilter.Visible = false;
                RefreshData();
            }
            else if (cbFilter.SelectedIndex == 4)
            {
                cbActive.Visible = true;
                txtFilter.Visible = false;
                cbActive.Text = "All";
                cbActive.Focus();
            }
            else
            {
                cbActive.Visible = false;
                txtFilter.Visible = true;
                txtFilter.Text = "";
                txtFilter.Focus();
            }

        }
    }
}
