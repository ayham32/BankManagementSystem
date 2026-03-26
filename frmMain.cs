using BankManagementSystem.accounts;
using BankManagementSystem.clients;
using BankManagementSystem.Global_Classes;
using BankManagementSystem.Login;
using BankManagementSystem.People;
using BankManagementSystem.People.Controls;
using BankManagementSystem.transaction;
using BankManagementSystem.users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem
{
    public partial class frmMain : Form
    {

        public frmMain()
        {
            InitializeComponent();
        }

   

        private void managementPeopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagmentPeople frm = new frmManagmentPeople();
            frm.ShowDialog();
        }

        private void addPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
        }

        private void findPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFindPerson frm = new frmFindPerson();
            frm.ShowDialog();
        }

        private void managementUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagementUsers frm = new frmManagementUsers();
            frm.ShowDialog();
        }

        private void addUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialog();
        }

        private void currentUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void clientsManagementToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmManagementClients frm = new frmManagementClients();
            frm.ShowDialog();
        }

        private void addClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditClient frm = new frmAddEditClient();
            frm.ShowDialog();
        }

        private void findClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Soon....", "Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void manaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagementAccounts frm = new frmManagementAccounts();
            frm.ShowDialog();

        }

        private void addAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditAccount frm = new frmAddEditAccount();
            frm.ShowDialog();
        }

        private void dipostToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTransaction frm = new frmTransaction(1);
            frm.ShowDialog();
        }

        private void withdrawToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTransaction frm = new frmTransaction(2);
            frm.ShowDialog();
        }

        private void transferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTransaction frm = new frmTransaction(3);
            frm.ShowDialog();
        }
    }
}
