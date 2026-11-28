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

namespace DVLD.Users
{
    public partial class frmListUsers : Form
    {
        DataTable _dtAllUsers;
        public frmListUsers()
        {
            InitializeComponent();
        }

        private void _UpdateNumberOfUsers()
        {
            tsslCountUsers.Text = dgvUsers.RowCount.ToString() + " |Users";
        }
        private void frmListUsers_Load(object sender, EventArgs e)
        {
            _dtAllUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _dtAllUsers;
            cbFilterBy.SelectedIndex = 0;
            _UpdateNumberOfUsers();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Active")
            {
                txtFilterBy.Visible = false;
                cbActive.Visible = true;
                cbActive.Focus();
                cbActive.SelectedIndex = 0;
            }
            else
            {
                txtFilterBy.Enabled = (cbFilterBy.Text != "None");
                cbActive.Visible = false;
                if (cbFilterBy.Text == "None")
                {
                    txtFilterBy.Enabled = false;
                    _dtAllUsers.DefaultView.RowFilter = "";
                }
                else
                {
                    txtFilterBy.Enabled = true;
                    txtFilterBy.Visible = true;
                }
            }

            txtFilterBy.Clear();
            txtFilterBy.Focus();

            _UpdateNumberOfUsers();
        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "User ID" || cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn;

            switch (cbFilterBy.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "User Name":
                    FilterColumn = "UserName";
                    break;
                case "Name":
                    FilterColumn = "FullName";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }


            if (txtFilterBy.Text.Trim() == "" || txtFilterBy.Text == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                _UpdateNumberOfUsers();
                return;
            }

            if (FilterColumn == "PersonID" || FilterColumn == "UserID")
            {
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterBy.Text.Trim());
            }
            else
            {
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterBy.Text.Trim());
            }

            _UpdateNumberOfUsers();
        }

        private void cbActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbActive.Text == "All")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
            }
            else if (cbActive.Text == "Yes")
            {
                _dtAllUsers.DefaultView.RowFilter = "IsActive = 1";
            }
            else
            {
                _dtAllUsers.DefaultView.RowFilter = "IsActive = 0";
            }
            _UpdateNumberOfUsers();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            Form frmAddUser = new frmAddUpdateUsers();
            frmAddUser.ShowDialog();
            frmListUsers_Load(null, null);
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmAddUser = new frmAddUpdateUsers();
            frmAddUser.ShowDialog();
            frmListUsers_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmEditUser = new frmAddUpdateUsers((int)dgvUsers.CurrentRow.Cells["cUserID"].Value);
            frmEditUser.ShowDialog();
            frmListUsers_Load(null, null);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string UserName = (string)dgvUsers.CurrentRow.Cells["cUsername"].Value;
            if (MessageBox.Show($"Are You Sure You Want To Delete this User [{UserName}]", "User Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsUser.DeleteUser((int)dgvUsers.CurrentRow.Cells["cUserID"].Value))
                {
                    MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmListUsers_Load(null, null);
                }
                else
                    MessageBox.Show("User is not deleted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sendByWhatsAppToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmShowUserInfo = new frmShowUserInfo((int)dgvUsers.CurrentRow.Cells["cUserID"].Value);
            frmShowUserInfo.ShowDialog();
            frmListUsers_Load(null, null);
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmShowUserInfo = new frmChangePassword((int)dgvUsers.CurrentRow.Cells["cUserID"].Value);
            frmShowUserInfo.ShowDialog();
        }
    }
}
