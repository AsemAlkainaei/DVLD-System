using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsTestAppointment
    {
        enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode = enMode.AddNew;


        public int TestAppointmentID { get; set; }
        public clsTestTypes.enTestTypes TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public clsApplications RetakeTestAppInfo { get; set; }
        public int TestID
        {
            get { return _GetTestID(); }
        }

        public clsTestAppointment()
        {
            this.TestAppointmentID = -1;
            this.TestTypeID = clsTestTypes.enTestTypes.VisionTest;
            this.LocalDrivingLicenseApplicationID = -1;
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.RetakeTestApplicationID = -1;
            _Mode = enMode.AddNew;
        }

        private clsTestAppointment(int TestAppointmentID, clsTestTypes.enTestTypes TestTypeID, DateTime AppointmentDate, int LocalDrivingLicenseApplicationID, decimal PaidFees
            , int CreatedByUser, bool IsLocked, int RetakeTestApplicationID)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypeID = TestTypeID;
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;
            this.RetakeTestAppInfo = clsApplications.FindBaseApplication(RetakeTestApplicationID);

            _Mode = enMode.Update;

        }


        static public clsTestAppointment GetLastTestAppointment(int LocalDrivingLicenseApplicationID, clsTestTypes.enTestTypes TestTypeID)
        {
            int TestAppointmentID = -1;
            DateTime AppointmentDate = DateTime.Now; decimal PaidFees = 0;
            int CreatedByUserID = -1; bool IsLocked = false; int RetakeTestApplicationID = -1;

            bool IsFound = clsTestAppointmentData.GetLastTestAppointment(LocalDrivingLicenseApplicationID, (int)TestTypeID, ref TestAppointmentID, ref AppointmentDate, ref PaidFees,
              ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID);

            if (IsFound)
            {
                return new clsTestAppointment(TestAppointmentID, (clsTestTypes.enTestTypes)TestTypeID, AppointmentDate, LocalDrivingLicenseApplicationID,
                   PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID)
                {

                };
            }
            else
                return null;
        }

        private bool _AddNewTestAppointment()
        {
            this.TestAppointmentID = clsTestAppointmentData.AddNewTestAppointment((int)this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees,
               this.CreatedByUserID, this.RetakeTestApplicationID);
            return (this.TestAppointmentID != -1);
        }
        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentData.UpdateTestAppointment(this.TestAppointmentID, (int)this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees,
                this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewTestAppointment())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
                case enMode.Update:
                    return _UpdateTestAppointment();
            }
            return false;
        }
        static public DataTable GetAllTestAppointments()
        { return clsTestAppointmentData.GetAllTestAppointments(); }
        public static clsTestAppointment FindTestAppointment(int TestAppointmentID)
        {
            int TestTypeID = -1, LocalDrivingLicenseApplicationID = -1, RetakeAppointmentID = -1, CreatedByUser = -1;
            decimal PaidFees = 0; bool IsLocked = false;
            DateTime AppointmentDate = DateTime.Now;


            bool isFound = clsTestAppointmentData.GetTestAppointmentInfoByID(TestAppointmentID, ref TestTypeID, ref LocalDrivingLicenseApplicationID, ref AppointmentDate,
                ref PaidFees, ref CreatedByUser, ref IsLocked, ref RetakeAppointmentID);

            if (isFound)
            {
                return new clsTestAppointment(TestAppointmentID, (clsTestTypes.enTestTypes)TestTypeID, AppointmentDate, LocalDrivingLicenseApplicationID,
                    PaidFees, CreatedByUser, IsLocked, RetakeAppointmentID);
            }
            else
                return null;
        }
        public static DataTable GetApplicationTestAppointmentsPerTestType(clsTestTypes.enTestTypes TestTypeID, int LocalDrivingLicenseApplication)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType((int)TestTypeID, LocalDrivingLicenseApplication);
        }
        private int _GetTestID()
        {
            return clsTestAppointmentData.GetTestID(TestAppointmentID);
        }

    }
}
