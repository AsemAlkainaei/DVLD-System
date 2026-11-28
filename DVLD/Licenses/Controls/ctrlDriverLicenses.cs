using DVLD.Licenses.International_Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Licenses.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        int _DriverID;
        clsDriver _Driver;
        DataTable _dtDriverLocalLicensesHistory;
        DataTable _dtDriverInternationalLicensesHistory;
        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }


        private void _UpdateNumberOfLcoalLicenseHistoryRecords()
        {
            tsslNumberOfLcoalRecrods.Text = dgvLocalLicensesHistory.Rows.Count.ToString() + " Records";
        }
        private void _LaoutTheTable()
        {
            dgvLocalLicensesHistory.Columns[0].Width = 110;
            dgvLocalLicensesHistory.Columns[1].Width = 110;
            dgvLocalLicensesHistory.Columns[2].Width = 270;
            dgvLocalLicensesHistory.Columns[3].Width = 170;
            dgvLocalLicensesHistory.Columns[4].Width = 170;
            dgvLocalLicensesHistory.Columns[5].Width = 110;
        }
        private void _LoadLocalLicenseInfo()
        {
            _dtDriverLocalLicensesHistory = clsDriver.GetLicenses(_DriverID);
            dgvLocalLicensesHistory.DataSource = _dtDriverLocalLicensesHistory;
            _UpdateNumberOfLcoalLicenseHistoryRecords();
            if (dgvLocalLicensesHistory.Rows.Count > 0)
                _LaoutTheTable();
        }

        private void _LoadInternationalLicenseInfo()
        {
            _dtDriverInternationalLicensesHistory = clsDriver.GetInternationalLicenses(_DriverID);
            dgvInternationalHistory.DataSource = _dtDriverInternationalLicensesHistory;
            _UpdateNumberOfLcoalLicenseHistoryRecords();
            if (dgvInternationalHistory.Rows.Count > 0)
                _LaoutTheTable();
        }



        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDriver.FindDriverByDriverID(_DriverID);

            if (_Driver == null)
            {
                MessageBox.Show("No driver found with the given ID.", "Driver Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _LoadLocalLicenseInfo();
            //_LoadInternationalLicenseInfo()
        }

        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindDriverByPersonID(PersonID);

            if (_Driver == null)
            {
                MessageBox.Show("No driver found with the given Person ID.", "Driver Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _DriverID = _Driver.DriverID;

            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvLocalLicensesHistory.CurrentRow.Cells["cLID"].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }

        public void Clear()
        {
            _dtDriverLocalLicensesHistory.Clear();
            _dtDriverInternationalLicensesHistory.Clear();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int InternationalLicenseId = (int)dgvInternationalHistory.CurrentRow.Cells["cInterLID"].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseId);
            frm.ShowDialog();
        }

    }
}
