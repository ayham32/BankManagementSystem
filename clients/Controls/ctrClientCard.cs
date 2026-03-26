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

namespace BankManagementSystem.clients.Controls
{
    public partial class ctrClientCard : UserControl
    {
        private int clientID = -1;
        public int ClientID
        {
            get { return clientID; }
            set { clientID = value; }
        }

        private Clients client;
        

        public ctrClientCard()
        {
            InitializeComponent();
        }

        public void LoadClientInfo(int clientID) 
        {
            this.clientID = clientID;
            client = Clients.FindByClientID(clientID); 
            if(client == null)
            {
                MessageBox.Show("Client is not exist" , "Error" , MessageBoxButtons.OK , MessageBoxIcon.Error);

                return;
            }

            lalClientID.Text = clientID.ToString();
            lalBankCard.Text = client.BankCard.ToString();
            cheackIsActive.Checked = client.isActive;
            cheackIsActive.Enabled = false;
            lalCreatedBy.Text = client.User.UserName;
            ctrlPersonCardWithFilter1.LoadPersonInfo(client.PersonID);
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            
        }

    }
}
