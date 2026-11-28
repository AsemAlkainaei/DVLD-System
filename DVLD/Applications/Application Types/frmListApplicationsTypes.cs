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

namespace DVLD.Applications.Application_Types
{
    public partial class frmListApplicationsTypes : Form
    {
        private DataTable _dtAllApplicatonTypes;
        public frmListApplicationsTypes()
        {
            InitializeComponent();
        }


        private void _UpdateRecordsNumber()
        {
            tsslNumberOfRecords.Text = dgvApplicationTypes.RowCount.ToString() + " |Records";
        }
        private void frmListApplicationsTypes_Load(object sender, EventArgs e)
        {
            _dtAllApplicatonTypes = clsApplicationTypes.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtAllApplicatonTypes;
            _UpdateRecordsNumber();

        }

        private void editTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmEdit = new frmUpdateApplicationTypes((int)dgvApplicationTypes.CurrentRow.Cells["cID"].Value);
            frmEdit.ShowDialog();
            frmListApplicationsTypes_Load(null, null);
        }
    }
}
