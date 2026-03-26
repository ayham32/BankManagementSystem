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

namespace BankManagementSystem.clients
{
    public partial class frmManagementClients : Form
    {

        private DataTable dtClients = Clients.GetAllClients();


        public frmManagementClients()
        {
            InitializeComponent();
        }

        private void RefreshClients()
        {
            dtClients = Clients.GetAllClients();
            dataGridView1.DataSource = dtClients;
            labRecord.Text = dtClients.Rows.Count.ToString();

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

        private void frmManagementClients_Load(object sender, EventArgs e)
        {
            RefreshClients();

            if (dataGridView1.Rows.Count > 0) 
            {
                dataGridView1.Columns[0].HeaderText = "Client ID";
                dataGridView1.Columns[0].Width = 30;

                dataGridView1.Columns[1].HeaderText = "Name";
                dataGridView1.Columns[1].Width = 50;

                dataGridView1.Columns[2].HeaderText = "Bank Card";
                dataGridView1.Columns[2].Width = 50;

                dataGridView1.Columns[3].HeaderText = "Is Active";
                dataGridView1.Columns[3].Width = 20;


            }

        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditClient frm = new frmAddEditClient();
            frm.ShowDialog();
            RefreshClients();

        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditClient frm = new frmAddEditClient();
            frm.ShowDialog();
            RefreshClients();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditClient frm = new frmAddEditClient((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshClients();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmClientInfo frm = new frmClientInfo((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
           
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if(MessageBox.Show("Are You Sure To Delete This Clients?" , "Are You Sure" , MessageBoxButtons.YesNo  , MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Clients.DeleteClient((int)dataGridView1.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Deleted Is Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshClients();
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
                case "Client ID":
                    FilterColumn = "ClientID";
                    break;
                case "Name":
                    FilterColumn = "Name";
                    break;
                case "Bank Card":
                    FilterColumn = "BankCard";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFilter.Text.Trim() == "" || FilterColumn == "None")
            {
                dtClients.DefaultView.RowFilter = "";
                labRecord.Text = dataGridView1.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "ClientID")
                dtClients.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());
            else
                dtClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());

            labRecord.Text = dataGridView1.Rows.Count.ToString();


        }

        private void cbActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbActive.Text == "All")
                dtClients.DefaultView.RowFilter = "";
            else if (cbActive.Text == "Yes")
                dtClients.DefaultView.RowFilter = "[IsActive] = true";
            else if (cbActive.Text == "No")
                dtClients.DefaultView.RowFilter = "[IsActive] = false";

            labRecord.Text = dtClients.DefaultView.Count.ToString();

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Client ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)
            {
                cbActive.Visible = false;
                txtFilter.Visible = false;
                RefreshClients();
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
