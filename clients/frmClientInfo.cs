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
    public partial class frmClientInfo : Form
    {
        int clientID = -1;

        public frmClientInfo(int ClientID)
        {
            InitializeComponent();
            this.clientID = ClientID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmClientInfo_Load(object sender, EventArgs e)
        {
            ctrClientCard1.LoadClientInfo(clientID);
        }
    }
}
