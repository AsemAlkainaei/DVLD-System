using DVLD.Global_Classes;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmAddUpdatePerson : Form
    {

        public delegate void DataBackEventHandler(object sender, int personID);
        public event DataBackEventHandler DataBack;

        enum enMode { Add = 0, Update = 2 };
        enum enSex { Male = 0, Female = 1 };

        enMode _Mode = enMode.Add;
        int _personID = -1;
        clsPerson _Person;


        public frmAddUpdatePerson()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }
        public frmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _personID = PersonID;
        }

        private void _FillCountriesInComboBox()
        {
            DataTable _dtAllCountries = clsCountry.GetAllCountries();
            foreach (DataRow row in _dtAllCountries.Rows)
            {
                cbCountries.Items.Add(row["CountryName"]);
            }
        }
        private void _RestDefaultValues()
        {
            _FillCountriesInComboBox();

            if (_Mode == enMode.Add)
            {
                lbTitle.Text = "Add New Person";
                this.Text = "Add New Person";
                _Person = new clsPerson();
            }
            else
            {
                lbTitle.Text = "Update Person";
                this.Text = "Update Person";
            }

            if (rbFemale.Checked)
                pbPersonImage.Image = Resources.woman;
            else
                pbPersonImage.Image = Resources.Man;

            llbRemove.Visible = (pbPersonImage.ImageLocation != null);

            dtpDateOfBirth.Value = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);

            cbCountries.SelectedIndex = cbCountries.FindString("Yemen");

            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            rbMale.Checked = true;
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";

        }
        private void _LoadData()
        {
            _Person = clsPerson.FindPerson(_personID);

            if (_Person == null)
            {
                MessageBox.Show("No person found with the given ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            lbPersonID.Text = _Person.PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            dtpDateOfBirth.Value = _Person.DateOfBirth;

            if (_Person.Gender == 0)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;

            txtAddress.Text = _Person.Address;
            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;
            cbCountries.SelectedIndex = cbCountries.FindString(_Person.CountryInfo.CountryName);


            if (_Person.ImagePath != "")
                pbPersonImage.ImageLocation = _Person.ImagePath;


            llbRemove.Visible = (_Person.ImagePath != "");

        }
        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            _RestDefaultValues();
            if (_Mode == enMode.Update)
                _LoadData();
        }


        private bool _HandlePersonImage()
        {
            if (_Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {
                        // we could not delete the file 
                    }
                }
            }

            if (pbPersonImage.ImageLocation != null && _Person.ImagePath == "") // here is changed the condition && 
            {
                string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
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


            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (!_HandlePersonImage())
                return;

            int NationalityCountryID = clsCountry.FindCountry(cbCountries.Text).CountryID;


            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();

            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;

            if (rbFemale.Checked)
                _Person.Gender = (short)enSex.Female;
            else
                _Person.Gender = (short)enSex.Male;

            _Person.NationalityCountryID = NationalityCountryID;

            if (pbPersonImage.ImageLocation != null)
                _Person.ImagePath = pbPersonImage.ImageLocation;
            else
                _Person.ImagePath = "";

            if (_Person.Save())
            {
                lbPersonID.Text = _Person.PersonID.ToString();
                _Mode = enMode.Update;
                lbTitle.Text = "Update Person";
                MessageBox.Show("Person saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DataBack?.Invoke(this, _Person.PersonID);

            }
            else
            {
                MessageBox.Show("Failed to save person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.Man;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.woman;
        }

        private void llbSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pbPersonImage.Load(selectedFilePath);
                llbRemove.Visible = true;
            }
        }
        private void llbRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;

            if (rbFemale.Checked)
                pbPersonImage.Image = Resources.woman;
            else
                pbPersonImage.Image = Resources.Man;

            llbRemove.Visible = false;
        }


        private void _ValidateTextBoxNotEmpty(object sender, CancelEventArgs e)
        {
            TextBox txtBox = ((TextBox)sender);

            if (string.IsNullOrEmpty(txtBox.Text.Trim()))
            {
                if (string.IsNullOrWhiteSpace(txtBox.Text))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtBox, "This field cannot be empty.");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(txtBox, "");
                }
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {

        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "هذا الرقم الوطني مطلوب!");
                return;
            }


            if (txtNationalNo.Text.Trim() != _Person.NationalNo && clsPerson.IsPersonExist(txtNationalNo.Text.Trim())) // Wow
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "هذا الرقم الوطني مستخدم لشخص آخر!");
            }
            else
                errorProvider1.SetError(txtNationalNo, null);





        }



        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errorProvider1.SetError(txtPhone, "you should enter value");
                e.Cancel = true;
                return;
            }

            if (txtPhone.Text.Length != 9)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "Phone Number Must Contain 9 Digits");
                return;
            }

            e.Cancel = false;
            errorProvider1.SetError(txtPhone, "");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtEmail_Validating_1(object sender, CancelEventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
                return;
            }

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Please enter a valid Email Address: example@domain.com)");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
            }
        }
    }
}
