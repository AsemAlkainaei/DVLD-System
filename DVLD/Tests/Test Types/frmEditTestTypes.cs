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
    public partial class frmEditTestTypes : Form
    {
        clsTestTypes.enTestTypes _TestTypeID = clsTestTypes.enTestTypes.VisionTest;

        clsTestTypes _TestType;

        public frmEditTestTypes(clsTestTypes.enTestTypes ID)
        {
            InitializeComponent();
            _TestTypeID = ID;
        }

        private void _FillTheGroupBoxByTestTypesInfo()
        {
            lbTestTypeID.Text = ((int)_TestType.ID).ToString();
            lbTestTypeTitle.Text = _TestType.Title;
            lbFees.Text = _TestType.Fees.ToString();
            txtDescription.Text = _TestType.Description;

            txtFees.Text = _TestType.Fees.ToString();
            txtDescriptionForEdit.Text = _TestType.Description;
            txtTitle.Text = _TestType.Title;
        }
        private void frmEditTestTypes_Load(object sender, EventArgs e)
        {

            _TestType = clsTestTypes.FindTestTypes(_TestTypeID);

            if (_TestType != null)
                _FillTheGroupBoxByTestTypesInfo();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _TestType.Fees = Convert.ToDecimal(txtFees.Text);
            _TestType.Title = txtTitle.Text;
            _TestType.Description = txtDescriptionForEdit.Text;


            if (_TestType.Save())
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


        private void _ValidateTextBoxNotEmpty(object sender, CancelEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (string.IsNullOrEmpty(txt.Text))
            {
                errorProvider1.SetError(txt, "This field cannot be empty.");
                e.Cancel = true;
                return;
            }
            else
                errorProvider1.SetError(txt, null);
        }
    }
}
