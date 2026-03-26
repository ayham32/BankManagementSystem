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

namespace BankManagementSystem.users.Controls
{
    public partial class ctrlUserCard : UserControl
    {

        private int userID = -1;
        public int UserID
        {
            get { return userID; }
        }

        private Users user;

     

        public ctrlUserCard()
        {
            InitializeComponent();
        }

        public void LoadUserInfo(int UserID)
        {
            user = Users.Find(UserID);
            if(user == null)
            {
                
                MessageBox.Show("User is not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            userID = UserID;

            ctrlPersonCard1.LoadPersonInfo(user.PersonID);
            lalUserID.Text = user.UserID.ToString();
            lalUsername.Text = user.UserName;
            checkIsActive.Checked = user.isActive;
            
        }

        private void lalUserID_Click(object sender, EventArgs e)
        {

        }
    }
}
