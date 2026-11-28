using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmListPeople : Form
    {
        private DataTable _dtAllPeople = clsPerson.GetAllPeople();
        public frmListPeople()
        {
            InitializeComponent();
        }

        private void _RefershPeopleList()
        {
            _dtAllPeople = clsPerson.GetAllPeople();
            dgvPeople.DataSource = _dtAllPeople;
            _UpdateNumberOfRecordsOfPeople();
        }
        private void frmListPeople_Load(object sender, EventArgs e)
        {

            dgvPeople.DataSource = _dtAllPeople;
            _UpdateNumberOfRecordsOfPeople();
            cbFilterBy.SelectedIndex = 0;
            cbSex.SelectedIndex = 0;

        }

        private void _UpdateNumberOfRecordsOfPeople()
        {
            tsslNumberOfRecords_People.Text = dgvPeople.RowCount.ToString() + " Records";
        }
        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            Form frmAdd = new frmAddUpdatePerson();
            frmAdd.ShowDialog();
            _RefershPeopleList();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frmAdd = new frmAddUpdatePerson();
            frmAdd.ShowDialog();
            _RefershPeopleList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells["cPersonID"].Value;
            Form frmShowPerson = new frmShowPersonInfo(PersonID);
            frmShowPerson.ShowDialog();
            _RefershPeopleList();
        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvPeople.CurrentRow.Cells["cPersonID"].Value;
            Form frmEditPerson = new frmAddUpdatePerson(PersonID);
            frmEditPerson.ShowDialog();
            _RefershPeopleList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsPerson _PERSON;
            int PersonID = (int)dgvPeople.CurrentRow.Cells["cPersonID"].Value;
            if (MessageBox.Show("Are you sure you want to delete this person?", "Delete Person", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _PERSON = clsPerson.FindPerson(PersonID);
                if (_PERSON.ImagePath != "")
                    File.Delete(_PERSON.ImagePath);

                if (clsPerson.DeletePerson(PersonID))
                {
                    MessageBox.Show("Person Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefershPeopleList();
                }
                else
                {
                    MessageBox.Show("Failed to delete person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

        private void sendWhatsAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterdColumn = "";
            switch (cbFilterBy.Text)
            {
                case "Person ID":
                    FilterdColumn = "PersonID";
                    break;

                case "National No":
                    FilterdColumn = "NationalNo";
                    break;

                case "Phone":
                    FilterdColumn = "Phone";
                    break;
                case "First Name":
                    FilterdColumn = "FirstName";
                    break;
                case "Second Name":
                    FilterdColumn = "SecondName";
                    break;
                case "Third Name":
                    FilterdColumn = "ThirdName";
                    break;
                case "Last Name":
                    FilterdColumn = "LastName";
                    break;
                case "Email":
                    FilterdColumn = "Email";
                    break;
                case "Nationality":
                    FilterdColumn = "Nationality";
                    break;
                default:
                    FilterdColumn = "None";
                    return;
            }


            if (txtFilterBy.Text.Trim() == "" || FilterdColumn == "None")
            {
                _dtAllPeople.DefaultView.RowFilter = "";
                _UpdateNumberOfRecordsOfPeople();
                return;
            }

            if (FilterdColumn == "PersonID")
            {
                _dtAllPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterdColumn, txtFilterBy.Text.Trim());
            }
            else
            {
                _dtAllPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterdColumn, txtFilterBy.Text.Trim());
            }
            _UpdateNumberOfRecordsOfPeople();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Sex")
            {
                txtFilterBy.Visible = false;
                cbSex.Visible = true;
                cbSex.SelectedIndex = 0;
                return;
            }
            else
            {
                cbSex.Visible = false;
                if (cbFilterBy.Text == "Person ID")
                {
                    txtFilterBy.Clear();
                    _dtAllPeople.DefaultView.RowFilter = "";
                    txtFilterBy.Visible = true;
                    txtFilterBy.Enabled = true;
                    return;
                }

                if (cbFilterBy.Text == "None")
                {
                    txtFilterBy.Enabled = false;
                    cbSex.Visible = false;
                    _dtAllPeople.DefaultView.RowFilter = "";
                    txtFilterBy.Clear();

                }
                else
                {
                    txtFilterBy.Visible = true;
                    txtFilterBy.Enabled = true;
                }
            }

            _UpdateNumberOfRecordsOfPeople();
        }

        private void cbSex_SelectedIndexChanged(object sender, EventArgs e)
        {
            string WhatIsChoose = cbSex.Text;

            if (WhatIsChoose == "All")
            {
                _dtAllPeople.DefaultView.RowFilter = "";
            }
            else if (WhatIsChoose == "Male")
            {
                _dtAllPeople.DefaultView.RowFilter = $"[Sex] = 'Male'";
            }
            else if (WhatIsChoose == "Female")
            {
                _dtAllPeople.DefaultView.RowFilter = $"[Sex] = 'Female'";
            }


            _UpdateNumberOfRecordsOfPeople();
        }
    }
}
