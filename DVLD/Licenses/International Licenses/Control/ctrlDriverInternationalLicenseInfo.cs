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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Licenses.International_Licenses.Control
{
    public partial class ctrlDriverInternationalLicenseInfo : UserControl
    {
        int _InternationalLicenseID = -1;
        clsInternationalLicense _InternationalLicense;
        public ctrlDriverInternationalLicenseInfo()
        {
            InitializeComponent();
        }


        private void _LoadPersonalImage()
        {
            if (_InternationalLicense.DriverInfo.PersonInfo.Gender == 0)
            {
                pbPersonalImage.Image = Resources.Man;
                pbGendor.Image = Resources.Man;
            }
            else
            {
                pbPersonalImage.Image = Resources.woman;
                pbGendor.Image = Resources.woman;
            }

            string ImagePath = _InternationalLicense.DriverInfo.PersonInfo.ImagePath;
            if (ImagePath != "")
            {
                if (File.Exists(ImagePath))
                    pbPersonalImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        public void LoadInfo(int InternationalLicenseID)
        {
            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = clsInternationalLicense.FindInternationalLicenseByID(_InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                MessageBox.Show("Could not find Internationa License ID = " + _InternationalLicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            lbName.Text = _InternationalLicense.DriverInfo.PersonInfo.FullName;
            lbInterLID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lbLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lbNationalNo.Text = _InternationalLicense.DriverInfo.PersonInfo.NationalNo;
            lbSex.Text = (_InternationalLicense.DriverInfo.PersonInfo
                .Gender == 0) ? "Male" : "Female";
            lbIssueDate.Text = clsFormat.DateToShort(_InternationalLicense.IssueDate);
            lbApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            if (_InternationalLicense.IsActive)
            {
                lbIsActive.Text = "نشيط";
                lbIsActive.ForeColor = Color.Green;
            }
            else
            {
                lbIsActive.Text = "غير نشيط";
                lbIsActive.ForeColor = Color.Red;
            }
            lbDateOfBirth.Text = clsFormat.DateToShort(_InternationalLicense.DriverInfo.PersonInfo.DateOfBirth);
            lbDriverID.Text = _InternationalLicense.DriverID.ToString();
            lbExpirationDate.Text = clsFormat.DateToShort(_InternationalLicense.ExpirationDate);
            _LoadPersonalImage();
        }


    }
}
