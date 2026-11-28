using DVLD.Global_Classes;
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

namespace DVLD.Applications.Application_Types
{
    public partial class frmUpdateApplicationTypes : Form
    {
        int _ApplicationTypesID = -1;
        clsApplicationTypes _AppTypes;
        public frmUpdateApplicationTypes(int ID)
        {
            InitializeComponent();
            _ApplicationTypesID = ID;
        }

        private void _FillApplicationTypesInfo()
        {
            lbID.Text = _AppTypes.ID.ToString();
            lbTitle.Text = _AppTypes.Title;
            lbFees.Text = _AppTypes.Fees.ToString();


            txtTitle.Text = _AppTypes.Title;
            txtFees.Text = _AppTypes.Fees.ToString();
        }
        private void frmUpdateApplicationTypes_Load(object sender, EventArgs e)
        {
            _AppTypes = clsApplicationTypes.FindAppTypes(_ApplicationTypesID);

            if (_AppTypes != null)
            {
                _FillApplicationTypesInfo();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _AppTypes.Title = txtTitle.Text.Trim();
            _AppTypes.Fees = Convert.ToDecimal(txtFees.Text);

            if (_AppTypes.Save())
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text))
            {
                errorProvider1.SetError(txtTitle, "Title cannot by empty");
                e.Cancel = true;
                return;
            }
            else
                errorProvider1.SetError(txtTitle, null);
        }
        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFees.Text))
            {
                errorProvider1.SetError(txtFees, "Fees cannot by empty");
                e.Cancel = true;
                return;
            }
            else
                errorProvider1.SetError(txtFees, "");


            if (!clsValidation.IsNumber(txtFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Invalid Number.");
            }
            else
                errorProvider1.SetError(txtFees, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
