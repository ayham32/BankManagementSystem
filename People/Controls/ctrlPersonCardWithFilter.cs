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

namespace BankManagementSystem.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {

        public event Action<int> OnPersonSelected;
        protected virtual void PersonSelcted(int PersonID)
        {
            Action<int> handler = OnPersonSelected;

            if(handler != null)
            {
                handler(PersonID);
            }
        }

        private bool showAddPerson = true;

        public bool ShowAddPerson
        {
            get { return showAddPerson; }
            set { showAddPerson = value; btnAddPerson.Visible = showAddPerson; }
        }

        private bool filterEnabled = true;
        public bool FilterEnabled
        {
            get { return filterEnabled; }
            set { filterEnabled = value; groupBox1.Enabled = filterEnabled; }
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        private int personID = -1;

        public int PersonID
        {
            get { return personID; }
        }
        public people SelectedPersonInfo
        {
            get { return ctrlPersonCard1.Person; }
        }

        public void LoadPersonInfo(int PersonID)  
        {
            cbFilter.SelectedIndex = 0;
            txtFilter.Text = PersonID.ToString();
            FindNow();
        }

        private void FindNow()
        {
            switch (cbFilter.Text)
            {
                case "Person ID":
                    if(txtFilter.Text == "")
                    {
                        personID = -1;
                        break;
                    }
                    personID = int.Parse(txtFilter.Text);
                    ctrlPersonCard1.LoadPersonInfo(int.Parse(txtFilter.Text));
                    break;
                case "National No":
                    ctrlPersonCard1.LoadPersonInfo(txtFilter.Text);
                    break;
            }

            if (OnPersonSelected != null && FilterEnabled)
                OnPersonSelected(ctrlPersonCard1.PersonID);
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)13)
                btnSearch.PerformClick();   

            if (cbFilter.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
           

            

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Text = "";
            txtFilter.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon");

                return;
            }
            FindNow(); 
            txtFilter.Text = "";
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            txtFilter.Focus();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }

        private void DataBackEvent(object sender,int personID)
        {
            cbFilter.SelectedIndex = 0;
            txtFilter.Focus();
            ctrlPersonCard1.LoadPersonInfo(personID);

        }

        public void FilterFocuse()
        {
            txtFilter.Text = "";
            txtFilter.Focus();
        }

        public void RefreshData()
        {
            ctrlPersonCard1.refreshPersonInfo();
        }
    }
}
