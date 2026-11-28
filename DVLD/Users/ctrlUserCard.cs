using DVLD.Properties;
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

namespace DVLD.Users
{
    public partial class ctrlUserCard : UserControl
    {
        clsUser _User;
        int _UserID = -1;
        public int UserID { get { return _UserID; } }


        public ctrlUserCard()
        {
            InitializeComponent();
        }

        private void _ResetUserInfo()
        {
            lbUserID.Text = "A/N";
            lbUsername.Text = "? ? ?";
            lbActive.Text = "? ? ?";
            ctrlPersonCard1.ResetPersonInfo();
        }
        private void _FillUserInfo()
        {
            ctrlPersonCard1.LoadPersonInfo(_User.PersonID);
            _UserID = _User.UserID;

            lbUserID.Text = _User.PersonID.ToString();
            lbUsername.Text = _User.UserName;
            if (_User.IsActive)
            {
                lbActive.Text = "Yes";
            }
            else
            {
                lbActive.Text = "No";
                lbActive.ForeColor = Color.DarkRed;
            }


            if (ctrlPersonCard1.Selected_PersonInfo.ImagePath != "")
            {
                pbImagePerson.ImageLocation = ctrlPersonCard1.Selected_PersonInfo.ImagePath;
            }
            else
            {
                if (ctrlPersonCard1.Selected_PersonInfo.Gender == 0)
                    pbImagePerson.Image = Resources.Man;
                else
                    pbImagePerson.Image = Resources.woman;
            }

        }
        public void LoadUserInformation(int UserID)
        {
            _User = clsUser.FindByUserID(UserID);
            if (_User == null)
            {
                _ResetUserInfo();
                MessageBox.Show("No User with UserID = " + UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillUserInfo();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // This Timer for refersh the image in group box user information if I press Edit Person Info the Image refresh in user control also 
            if (ctrlPersonCard1.IsEdited)
            {
                ctrlPersonCard1.IsEdited = false;
                LoadUserInformation(UserID);
            }
        }
    }
}
