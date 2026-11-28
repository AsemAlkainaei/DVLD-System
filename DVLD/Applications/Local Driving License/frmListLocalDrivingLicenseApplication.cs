using DVLD.Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD.Tests;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmListLocalDrivingLicenseApplication : Form
    {
        DataTable _dtLoclDrivingLicenseApplication;
        public frmListLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void btnAddLocalApplication_Click(object sender, EventArgs e)
        {
            Form frmAddLocalLicenseApp = new frmAddUpdateLocalDrivingLicenseApplication();
            frmAddLocalLicenseApp.ShowDialog();
            frmListLocalDrivingLicenseApplication_Load(null, null);
        }

        private void _UpdateNumberOfLocalDrivingLicenseApplication()
        {
            tsslNumberOfLocalApplication.Text = dgvLocalApplication.RowCount.ToString() + " Records";
        }
        private void frmListLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _dtLoclDrivingLicenseApplication = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvLocalApplication.DataSource = _dtLoclDrivingLicenseApplication;
            _UpdateNumberOfLocalDrivingLicenseApplication();

            cbFilterBy.SelectedIndex = 0;


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Enabled = !(cbFilterBy.Text == "None");

            if (cbFilterBy.Text == "None")
            {

                _dtLoclDrivingLicenseApplication.DefaultView.RowFilter = "";
                _UpdateNumberOfLocalDrivingLicenseApplication();
                txtFilterBy.Text = "";
            }
            if (txtFilterBy.Enabled)
            {
                txtFilterBy.Text = "";
                txtFilterBy.Focus();
            }

        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "L.D.L Application ID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Status":
                    FilterColumn = "Status";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }



            if (txtFilterBy.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtLoclDrivingLicenseApplication.DefaultView.RowFilter = "";
                _UpdateNumberOfLocalDrivingLicenseApplication();
                return;
            }

            if (FilterColumn == "LocalDrivingLicenseApplicationID")
            {
                _dtLoclDrivingLicenseApplication.DefaultView.RowFilter = $"[{FilterColumn}] = {txtFilterBy.Text.Trim()}";
            }
            else
            {
                _dtLoclDrivingLicenseApplication.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterBy.Text.Trim());
            }

            _UpdateNumberOfLocalDrivingLicenseApplication();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frmEdit = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value);
            frmEdit.ShowDialog();
            frmListLocalDrivingLicenseApplication_Load(null, null);
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmShowDeitals = new frmLocalDrivingLicenseApplicationInfo((int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value);
            frmShowDeitals.ShowDialog();
            frmListLocalDrivingLicenseApplication_Load(null, null);
        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "L.D.L Application ID")
            {
                // Allow only digits and control characters (like backspace)
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to delete this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;


            clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication =
                clsLocalDrivingLicenseApplication.FindByApplicationID((int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value);

            if (_LocalDrivingLicenseApplication != null)
            {
                if (_LocalDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmListLocalDrivingLicenseApplication_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to delete application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure do want to cancel this application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;


            clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication =
    clsLocalDrivingLicenseApplication.FindByApplicationID((int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value);

            if (_LocalDrivingLicenseApplication != null)
            {
                if (_LocalDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmListLocalDrivingLicenseApplication_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Could not cancel applicatoin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void _ScheduleTest(clsTestTypes.enTestTypes TestTypeID)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value;

            frmListTestAppointments frm = new frmListTestAppointments(LocalDrivingLicenseApplicationID, TestTypeID);
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplication_Load(null, null);
        }

        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestTypes.VisionTest);
        }

        private void writtenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestTypes.WrittenTest);
        }
        private void streetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypes.enTestTypes.StreetTest);
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            int LocalDrivingLicensApplicationID = (int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value;
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(LocalDrivingLicensApplicationID);

            int TotalPassedTests = (int)dgvLocalApplication.CurrentRow.Cells["cPassedTests"].Value;

            bool LicenseExists = LocalDrivingLicenseApplication.IsLicenseIssued();



            issueDrivingLicenseFirstToolStripMenuItem.Enabled = (TotalPassedTests == 3) && !LicenseExists;
            showLicenseToolStripMenuItem.Enabled = LicenseExists;
            editApplicationToolStripMenuItem.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.ApplicadtionStatus == clsApplications.enApplicationStatus.New);
            ScheduleTestsMenue.Enabled = !LicenseExists;

            cancelApplicationToolStripMenuItem.Enabled = (LocalDrivingLicenseApplication.ApplicadtionStatus == clsApplications.enApplicationStatus.New);

            deleteApplicationToolStripMenuItem.Enabled = (LocalDrivingLicenseApplication.ApplicadtionStatus == clsApplications.enApplicationStatus.New);

            bool PassedVisionTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypes.enTestTypes.VisionTest);
            bool PassedWrittenTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypes.enTestTypes.WrittenTest);
            bool PassedStreetTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypes.enTestTypes.StreetTest);

            ScheduleTestsMenue.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest)
                && LocalDrivingLicenseApplication.ApplicadtionStatus == clsApplications.enApplicationStatus.New;


            if (ScheduleTestsMenue.Enabled)
            {
                visionTestToolStripMenuItem.Enabled = !PassedVisionTest;
                writtenTestToolStripMenuItem.Enabled = !PassedWrittenTest && PassedVisionTest;
                streetTestToolStripMenuItem.Enabled = !PassedStreetTest && PassedWrittenTest && PassedVisionTest;
            }
        }

        private void issueDrivingLicenseFirstToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value;

            frmIssueDriverLicenseFirstTime frmIssueDrivingLiceFT = new frmIssueDriverLicenseFirstTime(LocalDrivingLicenseApplicationID);
            frmIssueDrivingLiceFT.ShowDialog();
            frmListLocalDrivingLicenseApplication_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value;
            int LicenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingApplicationLicense(LocalDrivingLicenseApplicationID).GetActiveLicenseID();
            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


        }

        private void showPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalApplication.CurrentRow.Cells["cLDLAppID"].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(LocalDrivingLicenseApplicationID);
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(LocalDrivingLicenseApplication.ApplicationPersonID);
            frm.ShowDialog();
        }
    }

}
