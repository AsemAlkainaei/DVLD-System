using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsUser
    {
        public enum enMode { Add = 1, Update = 2 };
        enMode Mode = enMode.Add;
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public clsPerson PersonInfo;


        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.Password = "";
            this.UserName = "";
            this.IsActive = true;
            Mode = enMode.Add;
        }
        private clsUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.FindPerson(PersonID);
            this.Password = Password;
            this.UserName = UserName;
            this.IsActive = IsActive;

            Mode = enMode.Update;
        }


        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }
        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (this.UserID != -1);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Update:
                    {
                        return _UpdateUser();
                    }
                case enMode.Add:
                    {
                        if (_AddNewUser())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        return false;
                    }
            }
            return false;
        }


        static public clsUser FindByUserID(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;
            if (clsUserData.FindUserByUserID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;
        }
        static public clsUser FindUserByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (clsUserData.FindUserByPersonID(PersonID, ref UserID, ref UserName, ref Password, ref IsActive))
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;
        }
        static public clsUser FindByUsernameAndPassword(string Username, string Password)
        {
            bool IsActive = false;
            int UserID = -1, PersonID = -1;
            if (clsUserData.GetUserInfoByUsernameAndPassword(Username, Password, ref UserID, ref PersonID, ref IsActive))
                return new clsUser(UserID, PersonID, Username, Password, IsActive);
            else
                return null;
        }
        static public DataTable GetAllUsers()
        { return clsUserData.GetAllUsers(); }

        static public bool DeleteUser(int UserID)
        { return clsUserData.DeleteUser(UserID); }

        static public bool IsUserExist(int UserId)
        { return clsUserData.IsUserExist(UserId); }
        static public bool IsUserExist(string UserName)
        { return clsUserData.IsUserExist(UserName); }

        static public bool IsUserExistForPersonID(int PersonID)
        { return clsUserData.IsUserExistForPersonID(PersonID); }







    }
}
