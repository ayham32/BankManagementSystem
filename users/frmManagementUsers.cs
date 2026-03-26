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

namespace BankManagementSystem.users
{
    public partial class frmManagementUsers : Form
    {
        public frmManagementUsers()
        {
            InitializeComponent();
        }

        DataTable dtUsers = Users.GetAllUsers();

        private void RefreshUsers()
        {
            dtUsers = Users.GetAllUsers();
            dataGridView1.DataSource = dtUsers;
            labRecord.Text = dataGridView1.Rows.Count.ToString();
            if (dataGridView1.Rows.Count == 0)
            {
                cbFilter.Enabled = false;

            }
            else
                cbFilter.Enabled = true;

            cbFilter.Text = "None";
            txtFilter.Visible = (cbFilter.Text != "None");
        


        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialog();
            RefreshUsers();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManagementUsers_Load(object sender, EventArgs e)
        {
            RefreshUsers();

            if (dataGridView1.Rows.Count > 0) 
            {
                dataGridView1.Columns[0].HeaderText = "User ID";
                dataGridView1.Columns[0].Width = 10;

                dataGridView1.Columns[1].HeaderText = "Username";
                dataGridView1.Columns[1].Width = 20;

                dataGridView1.Columns[2].HeaderText = "Name";
                dataGridView1.Columns[2].Width = 40;

                dataGridView1.Columns[3].HeaderText = "NationalNo";
                dataGridView1.Columns[3].Width = 20;

                dataGridView1.Columns[4].HeaderText = "Is Active";
                dataGridView1.Columns[4].Width = 40;




            }
        
        
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialog();
            RefreshUsers();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshUsers();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if( MessageBox.Show("Are you sure to delete this?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Users.DeleteUser((int)dataGridView1.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Deleted User is Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshUsers();
                }
                else
                    MessageBox.Show("Deleted User isn`t Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshUsers();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.SelectedIndex == 0)
            {
                cbActive.Visible = false;
                txtFilter.Visible = false;
                RefreshUsers();
            }
            else if(cbFilter.SelectedIndex == 5)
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

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilter.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;

                case "National No":
                    FilterColumn = "NationalNumber";
                    break;

                case "Name":
                    FilterColumn = "Name";
                    break;
                case "Username":
                    FilterColumn = "Username";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFilter.Text.Trim() == "" || FilterColumn == "None")
            {
                dtUsers.DefaultView.RowFilter = "";
                labRecord.Text = dataGridView1.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "UserID")
                dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());
            else
                dtUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());

            labRecord.Text = dataGridView1.Rows.Count.ToString();

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "User ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cbActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbActive.Text == "All")
                dtUsers.DefaultView.RowFilter = "";
            else if (cbActive.Text == "Yes")
                dtUsers.DefaultView.RowFilter = "[IsActive] = true";
            else if (cbActive.Text == "No")
                dtUsers.DefaultView.RowFilter = "[IsActive] = false";

            labRecord.Text = dtUsers.DefaultView.Count.ToString();
        }
    }
}
