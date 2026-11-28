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
    public partial class frmShowUserInfo : Form
    {
        int _UserID = -1;

        public frmShowUserInfo(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            ctrlUserCard1.LoadUserInformation(UserID);
        }
    }
}
