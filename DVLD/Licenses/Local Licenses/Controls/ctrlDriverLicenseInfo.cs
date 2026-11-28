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

namespace DVLD.Licenses.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        int _LicenseID = -1;
        clsLicense _License;
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        public int LicenseID
        {
            get
            {
                return _LicenseID;
            }
        }
        public clsLicense SelectedLicenseInfo
        {
            get { return _License; }
        }


        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gender == 0)
                pbPersonalImage.Image = Resources.Man;
            else
                pbPersonalImage.Image = Resources.woman;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;
            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonalImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);




        }
        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.FindLicense(LicenseID);

            if (_License == null)
            {
                MessageBox.Show("Could not find License ID = " + _LicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lbClass.Text = _License.LicenseClassesInfo.ClassName;
            lbName.Text = _License.DriverInfo.PersonInfo.FullName;
            lbLicenseID.Text = _License.LicenseID.ToString();
            lbNatioanlNo.Text = _License.DriverInfo.PersonInfo.NationalNo.ToString();
            lbSex.Text = (_License.DriverInfo.PersonInfo.Gender == 0 ? "Male" : "Female");
            pbGendor.Image = _License.DriverInfo.PersonInfo.Gender == 0 ? Resources.Man : Resources.woman;
            lbIssueDate.Text = clsFormat.DateToShort(_License.IssueDate);
            lbIssueReason.Text = _License.IssueReasonText;
            lbNotes.Text = _License.Notes == "" ? "لا يوجد ملاحظات" : _License.Notes;
            if (_License.IsActive)
            {
                lbIsActive.Text = "نشيط";
                lbIsActive.ForeColor = Color.Green;
            }
            else
            {
                lbIsActive.Text = "غير نشيط";
                lbIsActive.ForeColor = Color.DarkRed;
            }

            lbDateOfBirthdate.Text = clsFormat.DateToShort(_License.DriverInfo.PersonInfo.DateOfBirth);
            lbDriverID.Text = _License.DriverID.ToString();
            lbExpirationDate.Text = clsFormat.DateToShort(_License.ExpirationDate);
            lbIsDetained.Text = "Unknown yet";
            _LoadPersonImage();

        }

    }
}
