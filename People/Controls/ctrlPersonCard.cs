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

namespace BankManagementSystem.People.Controls
{
    public partial class ctrlPersonCard : UserControl
    {
        private int personID= -1;
        public int PersonID
        {
            get { return personID; }
        }

        private people person;

        public people Person
        {
            get { return person; }
        }

        public ctrlPersonCard()
        {
            InitializeComponent();

            
        }

        private void loadPersonImage()
        {
            if (person.Gendor == people.enGendor.Male)
                pbPersonImage.Image = Resources.male;
            else
                pbPersonImage.Image = Resources.female;

            string imagePath = person.ImagePath;
            if(imagePath != "")
            {
                if (File.Exists(imagePath))
                    pbPersonImage.ImageLocation = imagePath;
                else
                    MessageBox.Show("Colud not find this image = " + imagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } 
        }

        private void fillPersonInfo()
        {
            lalPersonID.Text = person.ID.ToString();
            lalName.Text = person.FirstName + " " + Person.SecondName + " " + person.ThirdName + " " + person.LastName;
            lalNationalNo.Text = person.NationalNo.ToString();
            lalDateOfBirth.Text = person.DateOfBirth.ToString();
            lalEmail.Text = person.Email.ToString();
            lalGendor.Text = person.Gendor.ToString();
            lalPhone.Text = person.NumberPhone;
            lalCountry.Text = person.CountryName;
            loadPersonImage();
        }

        public void refreshPersonInfo()
        {
            lalPersonID.Text = "[???]";
            lalName.Text = "[???]";
            lalNationalNo.Text ="[???]";
            lalDateOfBirth.Text = "[???]";
            lalEmail.Text = "[???]";
            lalGendor.Text = "[???]";
            lalPhone.Text = "[???]";
            lalCountry.Text = "[???]";
            pbPersonImage.Image = Resources.male;

        }

        public void LoadPersonInfo(int personID)
        {
            this.personID = personID;
            person = people.Find(personID);
            if(person == null)
            {
                refreshPersonInfo();
                MessageBox.Show("No person with ID: " + personID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            fillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            person = people.Find(NationalNo);
            if (person == null)
            {
                refreshPersonInfo();
                MessageBox.Show("No person with NationalNo: " + NationalNo, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.personID = person.ID;
            fillPersonInfo();
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(personID);
            frm.ShowDialog();

        }
    }
}
