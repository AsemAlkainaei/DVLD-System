using DVLD.Properties;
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

namespace DVLD.Tests
{
    public partial class frmListTestAppointments : Form
    {
        DataTable _dtLicenseTestAppointments;
        int _LocalDrivingLicenseApplicationID = -1;
        clsTestTypes.enTestTypes _TestTypeID = clsTestTypes.enTestTypes.VisionTest;
        public frmListTestAppointments(int LocalDrivingLicenseApplicationID, clsTestTypes.enTestTypes TestTypeID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestTypeID = TestTypeID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestTypeID)
            {
                case clsTestTypes.enTestTypes.VisionTest:
                    {
                        lbTitle.Text = "Vision Test Appoitment";
                        this.Text = lbTitle.Text;
                        pbTestTypeImage.Image = Resources.Vision_512;
                        break;
                    }
                case clsTestTypes.enTestTypes.WrittenTest:
                    {
                        lbTitle.Text = "Written Test Appoitment";
                        this.Text = lbTitle.Text;
                        pbTestTypeImage.Image = Resources.Written_Test_512;
                        break;
                    }
                case clsTestTypes.enTestTypes.StreetTest:
                    {
                        lbTitle.Text = "Street Test Appoitment";
                        this.Text = lbTitle.Text;
                        pbTestTypeImage.Image = Resources.driving_test_512;
                        break;
                    }
            }
        }
        private void _UpdateNumberOfRecords()
        {
            tsslNumberOfAppoitments.Text = dgvListAppoitments.RowCount.ToString() + " |Records";
        }
        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();

            ctrlLocalDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalDrivingLicenseApplicationID);
            _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_TestTypeID, _LocalDrivingLicenseApplicationID);

            dgvListAppoitments.DataSource = _dtLicenseTestAppointments;
            _UpdateNumberOfRecords();

        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(_LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (LocalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_TestTypeID))
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            clsTest LastTest = LocalDrivingLicenseApplication.GetLastTestPerTestType(_TestTypeID);
            if (LastTest == null)
            {
                frmScheduleTest frmST1 = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeID);
                frmST1.ShowDialog();
                frmListTestAppointments_Load(null, null);
                return;
            }

            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            frmScheduleTest frmST2 = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeID);
            frmST2.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppoitmentID = (int)dgvListAppoitments.CurrentRow.Cells["cAppoitmentID"].Value;

            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeID, TestAppoitmentID);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvListAppoitments.CurrentRow.Cells["cAppoitmentID"].Value;

            frmTakeTest frmtaketest = new frmTakeTest(TestAppointmentID, _TestTypeID);
            frmtaketest.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }
    }
}
