using DVLD.Licenses;
using DVLD.Licenses.International_Licenses;
using DVLD.People;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.International_License
{
    public partial class frmListInternationalLicesnseApplications : Form
    {
        DataTable _dtAllInternationalLicense;
        public frmListInternationalLicesnseApplications()
        {
            InitializeComponent();
        }

        private void _UpdateNumberOfInternationalLicenses()
        {
            tsslNumberOfInternationalLicenses.Text = dgvInternationalLicense.Rows.Count.ToString() + " International Licenses|";
        }
        private void frmListInternationalLicesnseApplications_Load(object sender, EventArgs e)
        {

            _dtAllInternationalLicense = clsInternationalLicense.GetAllInternationalLicenses();
            dgvInternationalLicense.DataSource = _dtAllInternationalLicense;
            cbFilterBy.SelectedIndex = 0;
            cbIsActive.SelectedIndex = 0;
            _UpdateNumberOfInternationalLicenses();
            if (dgvInternationalLicense.Rows.Count > 0)
            {
                dgvInternationalLicense.Columns[0].Width = 160;
                dgvInternationalLicense.Columns[1].Width = 150;
                dgvInternationalLicense.Columns[2].Width = 130;
                dgvInternationalLicense.Columns[3].Width = 130;
                dgvInternationalLicense.Columns[4].Width = 180;
                dgvInternationalLicense.Columns[5].Width = 180;
                dgvInternationalLicense.Columns[6].Width = 120;
            }


        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "None")
            {
                txtFilterBy.Enabled = false;
                cbIsActive.Visible = false;
                txtFilterBy.Clear();
                _dtAllInternationalLicense.DefaultView.RowFilter = "";
            }
            else if (cbFilterBy.Text == "Is Active")
            {
                txtFilterBy.Visible = false;
                cbIsActive.Visible = true;
            }
            else
            {
                txtFilterBy.Enabled = true;
                cbIsActive.Visible = false;
                txtFilterBy.Visible = true;
                txtFilterBy.Clear();
                txtFilterBy.Focus();
            }
        }
        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            string FilterValue = cbFilterBy.Text;

            switch (FilterValue)
            {
                case "International License ID":
                    FilterColumn = "InternationalLicenseID";
                    break;
                case "Application ID":
                    FilterColumn = "ApplicationID";
                    break;
                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;
                case "Local License ID":
                    FilterColumn = "IssuedUsingLocalLicenseID";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }


            if (txtFilterBy.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllInternationalLicense.DefaultView.RowFilter = "";
                _UpdateNumberOfInternationalLicenses();
                return;
            }

            _dtAllInternationalLicense.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterBy.Text.Trim());
            _UpdateNumberOfInternationalLicenses();

        }
        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;

            switch (FilterValue)
            {
                case "All":
                    return;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }

            if (FilterValue == "All")
                _dtAllInternationalLicense.DefaultView.RowFilter = "";
            else
                _dtAllInternationalLicense.DefaultView.RowFilter = $"{FilterColumn} = {FilterValue}";

            _UpdateNumberOfInternationalLicenses();

        }

        private void PesonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dgvInternationalLicense.CurrentRow.Cells["cDriverID"].Value;
            int PersonID = clsDriver.FindDriverByDriverID(DriverID).PersonID;

            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo((int)dgvInternationalLicense.CurrentRow.Cells["cInterLID"].Value);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dgvInternationalLicense.CurrentRow.Cells["cDriverID"].Value;
            int PersonID = clsDriver.FindDriverByDriverID(DriverID).PersonID;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void btnAddNewInternationalLicens_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please, Go To Application / Add New Internatinal License", "Go to Applications", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
