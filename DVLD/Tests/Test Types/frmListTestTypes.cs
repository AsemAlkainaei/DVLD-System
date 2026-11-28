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

namespace DVLD.Tests.Test_Types
{
    public partial class frmListTestTypes : Form
    {
        DataTable _dtAllTestTypes;



        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void _UpdateNumberOfRecords()
        {
            tsslNumberOfRecords.Text = dgvTestTypes.RowCount.ToString() + " Records";
        }
        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            _dtAllTestTypes = clsTestTypes.GetAllTestTypes();

            dgvTestTypes.DataSource = _dtAllTestTypes;


            _UpdateNumberOfRecords();

        }

        private void editTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form frmEdit = new frmEditTestTypes((clsTestTypes.enTestTypes)dgvTestTypes.CurrentRow.Cells["cID"].Value);
            frmEdit.ShowDialog();
            frmListTestTypes_Load(null, null);


        }
    }
}
