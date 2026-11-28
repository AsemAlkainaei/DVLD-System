using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DVLD_Buisness
{
    public class clsApplications
    {
        public enum enMode { Add = 0, Update = 1 };
        public enMode Mode = enMode.Add;
        public enum enApplicationType
        {
            NewLocalDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };

        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 };

        public int ApplicationID { get; set; }
        public int ApplicationPersonID { get; set; }
        public clsPerson PersonInfo { get; set; }
        public string ApplicationFullName
        {
            get
            {
                return clsPerson.FindPerson(ApplicationPersonID).FullName;
            }
        }

        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public clsApplicationTypes ApplicationTypeInfo { get; set; }

        public enApplicationStatus ApplicadtionStatus { get; set; }
        public string StatusText
        {
            get
            {
                switch (ApplicadtionStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }
        }

        public DateTime LastStatusDate { get; set; }
        public decimal PaidFee { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUserInfo { get; set; }


        public clsApplications()
        {
            this.ApplicationID = -1;
            this.ApplicationPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicadtionStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFee = 0;
            this.CreatedByUserID = -1;
            Mode = enMode.Add;
        }
        private clsApplications(int ApplicationID, int ApplicationPersonID, DateTime ApplicationDate, int ApplicationTypeID, enApplicationStatus ApplicadtionStatus,
           DateTime LastStatusDate, decimal PaidFee, int CreatedByUserID)
        {
            this.ApplicationID = ApplicationID;
            this.ApplicationPersonID = ApplicationPersonID;
            this.PersonInfo = clsPerson.FindPerson(ApplicationPersonID);
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeInfo = clsApplicationTypes.FindAppTypes(ApplicationTypeID);

            this.ApplicadtionStatus = ApplicadtionStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFee = PaidFee;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUserInfo = clsUser.FindByUserID(CreatedByUserID);


            Mode = enMode.Update;
        }
        static public clsApplications FindBaseApplication(int ApplicationID)
        {
            decimal PaidFees = 0;
            int CreatedByUser = 0, AppStatus = 0, AppPersonID = 0, AppTypeID = 0;
            DateTime LastStatusDate = DateTime.Now, AppDate = DateTime.Now;


            bool _IsFound = clsApplicationsData.GetApplicationInfoByID(ApplicationID, ref AppPersonID, ref AppDate, ref AppTypeID,
                ref AppStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUser);

            if (_IsFound)
            {
                return new clsApplications(ApplicationID, AppPersonID, AppDate, AppTypeID, (enApplicationStatus)AppStatus, LastStatusDate, PaidFees, CreatedByUser);
            }
            else
                return null;

        }
        private bool _AddNewApplications()
        {
            this.ApplicationID = clsApplicationsData.AddNewApplication(this.ApplicationPersonID, this.ApplicationDate, this.ApplicationTypeID, (int)this.ApplicadtionStatus,
                this.LastStatusDate, this.PaidFee, this.CreatedByUserID);
            return (this.ApplicationID != -1);
        }
        private bool _UpdateApplication()
        {
            return clsApplicationsData.UpdateApplication(this.ApplicationID, this.ApplicationPersonID, this.ApplicationDate, this.ApplicationTypeID, (int)this.ApplicadtionStatus
                , this.LastStatusDate, this.PaidFee, this.CreatedByUserID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Update:
                    return _UpdateApplication();
                case enMode.Add:
                    {
                        if (_AddNewApplications())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
            }

            return false;
        }
        public bool IsApplicatinExist(int AppID)
        {
            return clsApplicationsData.IsApplicationExist(AppID);
        }
        public bool DeleteApplication()
        {
            return clsApplicationsData.DeleteApplication(this.ApplicationID);
        }
        public bool Cancel()
        {
            return clsApplicationsData.UpdateStatus(ApplicationID, (int)enApplicationStatus.Cancelled);
        }
        public bool SetComplete()
        {
            return clsApplicationsData.UpdateStatus(ApplicationID, (int)enApplicationStatus.Completed);
        }



        public static int GetActiveApplicationIDForLicenseClass(int PersonID,clsApplications.enApplicationType ApplicationTypeID,int LicenseClassID)
        {
            return clsApplicationsData.GetActiveApplicationIDForLicenseClass(PersonID,(int) ApplicationTypeID, LicenseClassID);
        }
    }
}
