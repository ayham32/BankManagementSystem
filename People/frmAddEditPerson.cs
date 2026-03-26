using BankManagementSystem.Global_Classes;
using BankManagementSystem.Properties;
using Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem.People
{
    public partial class frmAddEditPerson : Form
    {

        enum enMode { Add = 0 , Update = 1}
        enMode Mode;
        int PersonID;
        people Person;

        public delegate void DataBackEventHandler(object sender, int PersonID);

        public event DataBackEventHandler DataBack;

        public frmAddEditPerson(int personID)
        {
            InitializeComponent();

            if (personID == -1)
                Mode = enMode.Add;
            else
            {
                Mode = enMode.Update;
                PersonID = personID;
            }
           
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FillCountriesInComboBox()
        {
            DataTable dtCountries = Countries.GetAllCountries();
            foreach (DataRow row in dtCountries.Rows) {
                cbCountry.Items.Add(row["CountryName"]);
            }
        }

        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {

            FillCountriesInComboBox();
            if(Mode == enMode.Add)
            {
                this.Text = "Add Person";
                lalTitle.Text = "Add New Person";
                txtFirst.Focus();
                cbCountry.SelectedIndex = cbCountry.FindString("Palestine");
                Person = new people();
                return;
            }

            Person = people.Find(PersonID);

            if(Person == null)
            {
                MessageBox.Show( $"Person Is Not Exist With ID: {PersonID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            this.Text = "Edit Person";
            lalTitle.Text = "Edit Person";

            lalPersonID.Text = Person.ID.ToString();
            txtFirst.Text = Person.FirstName.ToString();
            txtSecond.Text = Person.SecondName;
            txtThird.Text = Person.ThirdName;
            txtLast.Text = Person.LastName;
            txtNationalNo .Text = Person.NationalNo;
            dtkDateOfBirth.Text = Person.DateOfBirth.ToString();
            if (Person.Gendor == people.enGendor.Male)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;
            txtPhone.Text = Person.NumberPhone;
            txtEmail.Text = Person.Email;

            cbCountry.Text = Person.CountryName;

            if (Person.ImagePath == "")
            {
                if (rbMale.Checked)
                    pbPersonImage.Image = Resources.male;
                else
                    pbPersonImage.Image = Resources.female;

            }

            else
                pbPersonImage.ImageLocation = Person.ImagePath;
        
            linRemove.Visible = (pbPersonImage.ImageLocation != null);

        
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if(pbPersonImage.ImageLocation == null)
                pbPersonImage.Image= Resources.male;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.female;
        }

        private void ValidateEmptyTextBox(object sender , CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);

            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(Temp, "");

            }
        }

        private bool _HandlePersonImage()
        {


            if (Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if (Person.ImagePath != "")
                {
            
                    try
                    {
                        File.Delete(Person.ImagePath);
                    }
                    catch (IOException)
                    {
                          
                    }
                }

                if (pbPersonImage.ImageLocation != null)
                {
                    string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                    if (Util.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }

        private void txtFirst_Validating(object sender, CancelEventArgs e)
        {
            ValidateEmptyTextBox(sender, e);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon");

                return;
            }

            if (!_HandlePersonImage())
                return;

            int CountryID = Countries.Find(cbCountry.Text).CountryID;

            Person.FirstName = txtFirst.Text;
            Person.SecondName = txtSecond.Text;
            Person.ThirdName = txtThird.Text;
            Person.LastName = txtLast.Text;
            Person.CountryID = CountryID;   
            Person.NationalNo = txtNationalNo.Text;
            Person.DateOfBirth = Convert.ToDateTime(dtkDateOfBirth.Value);
            Person.Email = txtEmail.Text;
            Person.NumberPhone = txtPhone.Text;
            Person.gendor = (short)(rbMale.Checked ? 0 : 1);
            Person.ImagePath = (pbPersonImage.ImageLocation != null ? pbPersonImage.ImageLocation : "");

            if (Person.Save())
            {
                lalPersonID.Text = Person.ID.ToString();
                Mode = enMode.Update;
                lalTitle.Text = "Edit Person";
                this.Text = "Edit Person";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DataBack?.Invoke(this, Person.ID);               
            }
            else
            {
                MessageBox.Show("Data Saved Not Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void linSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pbPersonImage.Load(selectedFilePath);
                linRemove.Visible = true;
                
            }

            
        }

        private void linRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;



            if (rbMale.Checked)
                pbPersonImage.Image = Resources.male;
            else
                pbPersonImage.Image = Resources.female;

            linRemove.Visible = false;
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }

           if (txtNationalNo.Text.Trim() != Person.NationalNo && people.isPersonExist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "National Number is used for another person!");

            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text.Trim() == "")
                return;

           if (!clsValidatoin.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);
            };
        }
    }
}
