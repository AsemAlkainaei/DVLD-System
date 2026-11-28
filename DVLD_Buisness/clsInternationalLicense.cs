using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsInternationalLicense : clsApplications
    {
        enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode = enMode.AddNew;


        public clsDriver DriverInfo;

        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }

        public clsInternationalLicense()
        {

            this.ApplicationTypeID = (int)clsApplications.enApplicationType.NewInternationalLicense;


            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;

            _Mode = enMode.AddNew;

        }
        private clsInternationalLicense(int ApplicationID, int ApplicationPersonID, DateTime ApplicationDate, enApplicationStatus ApplicadtionStatus,
            DateTime LastStatusDate, decimal FeesPaid, int CreatedByUserID,
            int InternationalLicenseID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive)
        {
            base.ApplicationID = ApplicationID;
            base.ApplicationPersonID = ApplicationPersonID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationTypeID = (int)clsApplications.enApplicationType.NewInternationalLicense;
            base.ApplicadtionStatus = ApplicadtionStatus;
            base.LastStatusDate = LastStatusDate;
            base.PaidFee = PaidFee;
            base.CreatedByUserID = CreatedByUserID;


            this.InternationalLicenseID = InternationalLicenseID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;

            this.DriverInfo = clsDriver.FindDriverByDriverID(this.DriverID);

            _Mode = enMode.Update;


        }
        private bool _AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsInternationalLicenseData.AddNewInternationalLicense(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
                this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
            return (this.InternationalLicenseID != -1);
        }
        private bool _UpdatenternationalLicense()
        {
            return clsInternationalLicenseData.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
                this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
        }
        public bool Save()
        {

            base.Mode = (clsApplications.enMode)_Mode;
            if (!base.Save())
                return false;

            switch (_Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewInternationalLicense())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
                case enMode.Update:
                    return _UpdatenternationalLicense();
            }

            return false;
        }

        static public clsInternationalLicense FindInternationalLicenseByID(int InternationalID)
        {
            int ApplicationID = -1, DriverID = -1, IssuedUsingLocalLicense = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            bool IsActive = false;

            if (clsInternationalLicenseData.GetInternationalLicenseInfoByID(InternationalID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicense, ref IssueDate, ref ExpirationDate,
                ref IsActive, ref CreatedByUserID))
            {

                clsApplications Application = clsApplications.FindBaseApplication(ApplicationID);

                return new clsInternationalLicense(ApplicationID, Application.ApplicationPersonID, Application.ApplicationDate, Application.ApplicadtionStatus,
                    Application.LastStatusDate, Application.PaidFee, Application.CreatedByUserID,
                    InternationalID, DriverID, IssuedUsingLocalLicense, IssueDate, ExpirationDate, IsActive);
            }
            else
                return null;
        }


        static public DataTable GetAllInternationalLicenses()
        { return clsInternationalLicenseData.GetAllInternationalLicenses(); }
        static public int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }

        static public DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID);
        }

    }
}
