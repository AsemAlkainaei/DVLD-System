using DVLD.Applications.Application_Types;
using DVLD.Applications.International_License;
using DVLD.Applications.Local_Driving_License;
using DVLD.Applications.Renew_Local_License;
using DVLD.Applications.ReplaceLostOrDamagedLicense;
using DVLD.Applications.Rlease_Detailed_License;
using DVLD.Drivers;
using DVLD.Global_Classes;
using DVLD.Licenses.Detain_License;
using DVLD.Login;
using DVLD.People;
using DVLD.Properties;
using DVLD.Tests.Test_Types;
using DVLD.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmMain : Form
    {
        frmLogin _frmLogin;
        private void _HidePicturesAndShow()
        {
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
        }
        private void _ShowPicturesAndShow()
        {
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
        }
        public frmMain(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;

        }
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmPeople = new frmListPeople();
            frmPeople.MdiParent = this;
            frmPeople.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frmPeople.Show();
        }
        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmListUsers = new frmListUsers();
            frmListUsers.MdiParent = this;
            frmListUsers.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frmListUsers.Show();
        }
        private void currentUserInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frmUserInfo = new frmShowUserInfo(clsGlobal.CurrentUser.UserID);
            frmUserInfo.ShowDialog();


        }
        private void changePasswordToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frmChangePass = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frmChangePass.ShowDialog();

        }
        private void signOutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            lbName.Text = clsGlobal.CurrentUser.PersonInfo.FirstName +" "+ clsGlobal.CurrentUser.PersonInfo.LastName;
            lbDate.Text = DateTime.Now.ToShortDateString();

            if (clsGlobal.CurrentUser.PersonInfo.ImagePath != "")
            {
                pbImage.ImageLocation = clsGlobal.CurrentUser.PersonInfo.ImagePath;
            }
            else
            {
                if (clsGlobal.CurrentUser.PersonInfo.Gender == 0)
                {
                    pbImage.Image = Resources.Man;
                }
                else
                    pbImage.Image = Resources.woman;
            }
            gbUser.Text = clsGlobal.CurrentUser.UserName;
        }
        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmAppTypes = new frmListApplicationsTypes();
            frmAppTypes.MdiParent = this;
            frmAppTypes.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frmAppTypes.Show();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmTestTypes = new frmListTestTypes();
            frmTestTypes.MdiParent = this;
            frmTestTypes.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frmTestTypes.Show();
        }

        private void localDrivingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmListLocalApp = new frmListLocalDrivingLicenseApplication();
            frmListLocalApp.MdiParent = this;
            frmListLocalApp.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frmListLocalApp.Show();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmAddNewLocalApp = new frmAddUpdateLocalDrivingLicenseApplication();
            frmAddNewLocalApp.ShowDialog();

        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmListLocalDrivingLicenseApplication frm = new frmListLocalDrivingLicenseApplication();
            frm.MdiParent = this;
            frm.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frm.Show();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.MdiParent = this;
            frm.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frm.Show();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmD = new frmListDrivers();
            frmD.MdiParent = this;
            frmD.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frmD.Show();
        }

        private void btnGoBackToHome_Click(object sender, EventArgs e)
        {
            _ShowPicturesAndShow();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication frm = new frmRenewLocalDrivingLicenseApplication();
            frm.MdiParent = this;
            frm.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frm.Show();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication frm = new frmReplaceLostOrDamagedLicenseApplication();
            frm.MdiParent = this;
            frm.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frm.Show();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
        }

        private void releaseDetainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();

        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }

        private void managedDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.MdiParent = this;
            frm.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frm.Show();
        }

        private void interactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicesnseApplications frm = new frmListInternationalLicesnseApplications();
            frm.MdiParent = this;
            frm.Dock = DockStyle.Fill;
            _HidePicturesAndShow();
            frm.Show();
        }
    }
}
