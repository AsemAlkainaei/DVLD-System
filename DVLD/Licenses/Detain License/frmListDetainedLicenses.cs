using DVLD.Applications.Rlease_Detailed_License;
using DVLD.Licenses.Local_Licenses;
using DVLD.People;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Licenses.Detain_License
{
    public partial class frmListDetainedLicenses : Form
    {
        DataTable _dtAllDetainedLicens;
        public frmListDetainedLicenses()
        {
            InitializeComponent();
        }

        private void _UpdateNumberOfDetainLicenses()
        {
            tsslNumberOfDetainedLicenese.Text = dgvListDetainLicenses.Rows.Count.ToString() + " Recores|";
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "None")
            {
                txtFilterBy.Enabled = false;
                cbReleased.Visible = false;
                txtFilterBy.Clear();
                _dtAllDetainedLicens.DefaultView.RowFilter = "";
            }
            else if (cbFilterBy.Text == "Is Released")
            {
                txtFilterBy.Visible = false;
                cbReleased.Visible = true;
            }
            else
            {
                txtFilterBy.Enabled = true;
                cbReleased.Visible = false;
                txtFilterBy.Visible = true;
                txtFilterBy.Clear();
                txtFilterBy.Focus();
            }

            _UpdateNumberOfDetainLicenses();

        }
        private void frmListDetainedLicenses_Load(object sender, EventArgs e)
        {
            _dtAllDetainedLicens = clsDetainedLicense.GetAllDetainedLicenses();
            dgvListDetainLicenses.DataSource = _dtAllDetainedLicens;
            cbFilterBy.SelectedIndex = 0;
            cbReleased.SelectedIndex = 0;

            _UpdateNumberOfDetainLicenses();

            if (dgvListDetainLicenses.Rows.Count > 0)
            {
                dgvListDetainLicenses.Columns[0].Width = 90;
                dgvListDetainLicenses.Columns[1].Width = 90;
                dgvListDetainLicenses.Columns[2].Width = 160;
                dgvListDetainLicenses.Columns[3].Width = 110;
                dgvListDetainLicenses.Columns[4].Width = 110;
                dgvListDetainLicenses.Columns[5].Width = 160;
                dgvListDetainLicenses.Columns[6].Width = 90;
                dgvListDetainLicenses.Columns[7].Width = 330;
                dgvListDetainLicenses.Columns[8].Width = 150;
            }




        }
        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Detain ID" || cbFilterBy.Text == "Release Application ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn;
            switch (cbFilterBy.Text)
            {
                case "Detain ID":
                    FilterColumn = "DetainID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Release Application ID":
                    FilterColumn = "ReleaseApplicationID";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterBy.Text == "" || FilterColumn == "None")
            {
                _dtAllDetainedLicens.DefaultView.RowFilter = "";
                _UpdateNumberOfDetainLicenses();
                return;
            }

            if (FilterColumn == "ReleaseApplicationID" || FilterColumn == "DetainID")
            {
                _dtAllDetainedLicens.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterBy.Text.Trim());
            }
            else
            {
                _dtAllDetainedLicens.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterBy.Text.Trim());
            }


            _UpdateNumberOfDetainLicenses();


        }
        private void cbReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsReleased";
            string FilterValue = cbReleased.Text;

            switch (FilterValue)
            {
                case "All":
                    break;

                case "Yes":
                    FilterValue = "1";
                    break;

                case "No":
                    FilterValue = "0";
                    break;
            }


            if (FilterValue == "All")
                _dtAllDetainedLicens.DefaultView.RowFilter = "";
            else
                _dtAllDetainedLicens.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            _UpdateNumberOfDetainLicenses();
        }
        private void PesonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvListDetainLicenses.CurrentRow.Cells["cLicenseID"].Value;
            int PersonID = clsLicense.FindLicense(LicenseID).DriverInfo.PersonID;

            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();
        }
        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvListDetainLicenses.CurrentRow.Cells["cLicenseID"].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }
        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvListDetainLicenses.CurrentRow.Cells["cLicenseID"].Value;
            int PersonID = clsLicense.FindLicense(LicenseID).DriverInfo.PersonID;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }
        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
            frmListDetainedLicenses_Load(null, null);
        }
        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication((int)dgvListDetainLicenses.CurrentRow.Cells["cLicenseID"].Value);
            frm.ShowDialog();
            frmListDetainedLicenses_Load(null, null);
        }
        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication((int)dgvListDetainLicenses.CurrentRow.Cells["cLicenseID"].Value);
            frm.ShowDialog();
            frmListDetainedLicenses_Load(null, null);
        }
        private void cmsListDetainedLicenes_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLicenseToolStripMenuItem.Enabled = !(bool)dgvListDetainLicenses.CurrentRow.Cells["cIsReleased"].Value;
        }





    }
}
