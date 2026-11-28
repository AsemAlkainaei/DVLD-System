using DVLD.Global_Classes;
using DVLD.People;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        int _ApplicationID = -1;
        clsApplications _Application;

        public int ApplicationID
        {
            get { return _ApplicationID; }

        }



        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public void ResetApplicationInfo()
        {
            _ApplicationID = -1;

            lbApplicationID.Text = "? ? ?";
            lbApplicationStatus.Text = "? ? ?";
            lbApplicationFees.Text = "? ? ?";
            lbApplicationType.Text = "? ? ?";
            lbApplicant.Text = "? ? ?";

            lbApplicationDate.Text = "? ? ?";
            lbStatusDate.Text = "? ? ?";
            lbCreatedByUser.Text = "? ? ?";
        }
        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = clsApplications.FindBaseApplication(ApplicationID);

            if (_Application == null)
            {
                ResetApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
                _FillApplicationInfo();


        }
        private void _FillApplicationInfo()
        {
            _ApplicationID = _Application.ApplicationID;

            lbApplicationID.Text = _Application.ApplicationID.ToString();
            lbApplicationStatus.Text = _Application.StatusText;
            lbApplicationFees.Text = _Application.PaidFee.ToString(); ;
            lbApplicationType.Text = _Application.ApplicationTypeInfo.Title;
            lbApplicant.Text = _Application.ApplicationFullName;

            lbApplicationDate.Text = clsFormat.DateToShort(_Application.ApplicationDate);
            lbStatusDate.Text = clsFormat.DateToShort(_Application.LastStatusDate);
            lbCreatedByUser.Text = _Application.CreatedByUserInfo.UserName;
        }

        private void llbViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo frmPersonInfo = new frmShowPersonInfo(_Application.ApplicationPersonID);
            frmPersonInfo.ShowDialog();
            LoadApplicationInfo(_ApplicationID);
        }
    }
}
