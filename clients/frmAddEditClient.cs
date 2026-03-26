using BankManagementSystem.Global_Classes;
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
using static System.Net.Mime.MediaTypeNames;

namespace BankManagementSystem.clients
{
    public partial class frmAddEditClient : Form
    {

        private enum enMode { Add = 0  ,Updat = 1 }
        private enMode Mode;
        public int ClientID = -1;
        private Clients Client;
        private bool save= false;
        public bool Save
        {
            get { return save; }
        }
        public frmAddEditClient()
        {
            InitializeComponent();
            Mode = enMode.Add;
        }
        
        public frmAddEditClient(int clientID)
        {
            InitializeComponent();
            Mode =enMode.Updat;
            ClientID = clientID;

        }

        private void RestDefualtValues()
        {
            if(Mode == enMode.Add)
            {
                lalTitle.Text = "Add New Client";
                this.Text = "Add Client";
                ctrlPersonCardWithFilter1.FilterFocuse();
                Client = new Clients();
                
            }

            else
            {
                lalTitle.Text = "Edit Client";
                this.Text = "Edit Client";
                ctrlPersonCardWithFilter1.FilterEnabled = false;

            }

            txtBankCard.Text = "";
            checkActive.Checked = true;
            
        }


        private void LoadData()
        {
            Client = Clients.FindByClientID(ClientID);
            if(Client == null)
            {
                MessageBox.Show("Client is not exist with ID: " + ClientID, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtBankCard.Text = Client.BankCard;
            checkActive.Checked = Client.isActive;

            ctrlPersonCardWithFilter1.LoadPersonInfo(Client.PersonID);
            ctrlPersonCardWithFilter1.FilterEnabled = false;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddEditClient_Load(object sender, EventArgs e)
        {
            RestDefualtValues();
            if (Mode == enMode.Updat)
                LoadData();
        }

        private void txtBankCard_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtBankCard.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtBankCard, " You cann`t leave it empty");
                txtBankCard.Focus();
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtBankCard, "");

            }

            if (Clients.isBankCradExist(txtBankCard.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtBankCard, "Selected Bank Card Already Has a Client, Choose Atoher One.");
                txtBankCard.Focus();
            }

            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtBankCard, "");

            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            Client.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            Client.BankCard = txtBankCard.Text;
            Client.isActive = checkActive.Checked;
            Client.PersonID = ctrlPersonCardWithFilter1.PersonID;

            if (Client.Save())
            {
                Mode = enMode.Updat;
                lalTitle.Text = "Edit Client";
                this.Text = "Edit Client";
                lalClientID.Text = Client.ClientID.ToString();
                btnSave.Enabled = false;
                ClientID = Client.ClientID;
                ctrlPersonCardWithFilter1.FilterEnabled = false;
                btnClose.Focus();
                save = true;
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            else
                MessageBox.Show("Data Was Not Saved Successfully", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            if(ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ctrlPersonCardWithFilter1.FilterFocuse();
            }

            if (Clients.isClientExistByPersonID(obj)) 
            {
                
                MessageBox.Show("Selected Person Already Has a Client, Choose Another One.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                ctrlPersonCardWithFilter1.RefreshData();
                ctrlPersonCardWithFilter1.FilterFocuse();
            }
        }
    }
}
