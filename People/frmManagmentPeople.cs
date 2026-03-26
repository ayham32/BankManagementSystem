using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Business;
namespace BankManagementSystem.People
{
    public partial class frmManagmentPeople : Form
    {
        
        private static DataTable _dtAllPeople = people.GetAllPeople();

        
        private void RefreshPeople()
        {
            _dtAllPeople = people.GetAllPeople();

            dataGridView1.DataSource = _dtAllPeople;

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

        public frmManagmentPeople()
        {
            InitializeComponent();
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManagmentPeople_Load(object sender, EventArgs e)
        {
            RefreshPeople();
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "Person ID";
                dataGridView1.Columns[0].Width = 70;

               
                dataGridView1.Columns[1].HeaderText = "First Name";
                dataGridView1.Columns[1].Width = 80;

                dataGridView1.Columns[2].HeaderText = "Second Name";
                dataGridView1.Columns[2].Width = 80;

                dataGridView1.Columns[3].HeaderText = "Third Name";
                dataGridView1.Columns[3].Width = 80;

                dataGridView1.Columns[4].HeaderText = "Last Name";
                dataGridView1.Columns[4].Width = 80;

                dataGridView1.Columns[5].HeaderText = "National No";
                dataGridView1.Columns[5].Width = 50;

                dataGridView1.Columns[6].HeaderText = "Country";
                dataGridView1.Columns[6].Width = 90;

                dataGridView1.Columns[7].HeaderText = "Date Of Birth";
                dataGridView1.Columns[7].Width = 70;

                dataGridView1.Columns[8].HeaderText = "Email";
                dataGridView1.Columns[8].Width = 90;

                dataGridView1.Columns[9].HeaderText = "Phone";
                dataGridView1.Columns[9].Width = 80;

                dataGridView1.Columns[10].HeaderText = "Gendor";
                dataGridView1.Columns[10].Width = 40;



            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

            
            string FilterColumn = "";
            switch (cbFilter.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "National No":
                    FilterColumn = "NationalNumber";
                    break;

                case "First Name": 
                    FilterColumn = "FirstName";
                    break;

                case "Second Name":
                    FilterColumn = "SecondName";
                    break;

                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;

                case "Last Name":
                    FilterColumn = "LastName";
                    break;
             
                case "PhoneNumber":
                    FilterColumn = "NumberPhone";
                    break;

                case "Email":
                    FilterColumn = "Email";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFilter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllPeople.DefaultView.RowFilter = "";
                labRecord.Text = dataGridView1.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "PersonID")                 
                _dtAllPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());
          
            else
                _dtAllPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());

            labRecord.Text = dataGridView1.Rows.Count.ToString();

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.Text != "None");

            if (txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
            RefreshPeople();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshPeople();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
            RefreshPeople();
        }

        private void ShowDetails_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (people.DeletePerosn((int)dataGridView1.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("Person Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshPeople();
            }
            else
                MessageBox.Show("Person Deleted Not Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
    }


}
    

