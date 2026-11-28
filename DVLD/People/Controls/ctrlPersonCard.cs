using DVLD.Properties;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People.Controls
{
    public partial class ctrlPersonCard : UserControl
    {
        clsPerson _Person;
        int _PersonID = -1;

        private bool _isEdited = false;
        public bool IsEdited
        {
            get 
            {
                return _isEdited;
            }
            set
            { 
                _isEdited = value;
            }
        }

        public int PersonID
        {
            get
            {
                return _PersonID;
            }
        }
        public clsPerson Selected_PersonInfo
        {
            get
            {
                return _Person;
            }
        }

        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        public void ResetPersonInfo()
        {
            _PersonID = -1;
            lbPersonID.Text = "? ? ?";
            lbName.Text = "? ? ?";
            lbNationalNo.Text = "? ? ?";
            lbSex.Text = "? ? ?";
            lbEmail.Text = "? ? ?";
            lbPhone.Text = "? ? ?";
            lbDateOfBirth.Text = "? ? ?";
            lbCountry.Text = "? ? ?";
            lbAddress.Text = "? ? ?";
            pbPersonImage.Image = Resources.woman;

        }
        public void LoadPersonInfo(string NationalNo) // National No
        {
            _Person = clsPerson.FindPerson(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with PersonID = " + NationalNo.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillFiledsPersonInfo();
        }
        public void LoadPersonInfo(int PersonID) // Person ID
        {
            _Person = clsPerson.FindPerson(PersonID);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with PersonID = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillFiledsPersonInfo();
        }

        private void _LoadPersonImage()
        {
            if (_Person.Gender == 0)
                pbPersonImage.Image = Resources.Man;
            else
                pbPersonImage.Image = Resources.woman;

            string ImagePath = _Person.ImagePath;
            if (ImagePath != "")
            {
                if (File.Exists(ImagePath))
                    pbPersonImage.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void _FillFiledsPersonInfo()
        {
            llbEdit.Enabled = true;
            _PersonID = _Person.PersonID;

            lbPersonID.Text = _Person.PersonID.ToString();
            lbName.Text = _Person.FullName.ToString();
            lbNationalNo.Text = _Person.NationalNo.ToString();
            lbSex.Text = (_Person.Gender == 0) ? "Male" : "Female";
            lbEmail.Text = _Person.Email.ToString();
            lbAddress.Text = _Person.Address.ToString();
            lbDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lbPhone.Text = _Person.Phone.ToString();
            lbCountry.Text = _Person.CountryInfo.CountryName.ToString();
            _LoadPersonImage();
        }

        private void ctrlPersonCard_Load(object sender, EventArgs e)
        {

        }

        private void llbEdit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frmEidt = new frmAddUpdatePerson(_PersonID);
            frmEidt.ShowDialog();

            //refersh
            _isEdited = true;
            LoadPersonInfo(_PersonID);
        }
    }
}
