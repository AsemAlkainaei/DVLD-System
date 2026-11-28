using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsDriver
    {
        enum enMode { AddNew = 0, Updaet = 1 }
        enMode _Mode = enMode.AddNew;


        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public clsPerson PersonInfo;
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }


        public clsDriver()
        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate = DateTime.Now;


            _Mode = enMode.AddNew;
        }

        clsDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedDate = CreatedDate;
            this.PersonInfo = clsPerson.FindPerson(PersonID);

            _Mode = enMode.Updaet;

        }


        private bool _AddNewDriver()
        {
            this.DriverID = clsDriversData.AddNewDriver(this.PersonID, this.CreatedByUserID);
            return (this.DriverID != -1);
        }
        private bool _UpdateDriver()
        {
            return clsDriversData.UpdateDriver(this.DriverID, this.PersonID, this.CreatedByUserID);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewDriver())
                        {
                            _Mode = enMode.Updaet;
                            return true;
                        }
                        else
                        { return false; }
                    }
                case enMode.Updaet:
                    return _UpdateDriver();
            }


            return false;
        }

        static public DataTable GetAllDrivers()
        { return clsDriversData.GetAllDrivers(); }

        static public clsDriver FindDriverByDriverID(int DriverID)
        {
            int personID = -1, createdbyuserid = -1;
            DateTime CreatedDate = DateTime.Now;
            if (clsDriversData.GetDriverInfoByDriverID(DriverID, ref personID, ref createdbyuserid, ref CreatedDate))
                return new clsDriver(DriverID, personID, createdbyuserid, CreatedDate);
            else
                return null;
        }
        static public clsDriver FindDriverByPersonID(int PersonID)
        {
            int driverid = -1, createdbyuserid = -1;
            DateTime CreatedDate = DateTime.Now;
            if (clsDriversData.GetDriverInfoByPersonID(PersonID, ref driverid, ref createdbyuserid, ref CreatedDate))
                return new clsDriver(driverid, PersonID, createdbyuserid, CreatedDate);
            else
                return null;
        }

        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicense.GetDriverLicenses(DriverID);
        }
        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsInternationalLicense.GetDriverInternationalLicenses(DriverID);
        }


    }
}
