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
    public class clsLicenseClasses
    {
        enum enMode { add = 0, update = 1 }

        enMode _Mode = enMode.add;

        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public byte MinimumAllowedAge { get; set; }
        public byte DefaultValidyLength { get; set; }
        public decimal ClassFees { get; set; }

        clsLicenseClasses()
        {
            this.LicenseClassID = -1;
            this.ClassName = "";
            this.ClassDescription = "";
            this.MinimumAllowedAge = 18;
            this.DefaultValidyLength = 10;
            this.ClassFees = 0;

            _Mode = enMode.add;
        }
        public clsLicenseClasses(int LicenseClassID, string ClassName, string ClassDescription, byte MinimumAllowedAge, byte DefaultValidyLength, decimal ClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidyLength = DefaultValidyLength;
            this.ClassFees = ClassFees;

            _Mode = enMode.update;
        }

        public static clsLicenseClasses FindLicenseClass(int LicenseClassID)
        {
            string ClassName = "", ClassDescription = "";
            byte MinimumAllowedAge = 0, DefaultValidyLength = 0;
            decimal ClassFees = 0;

            bool _isFound = clsLicenseClassesData.GetLicenseClassInfoByID(LicenseClassID, ref ClassName, ref ClassDescription,
                ref MinimumAllowedAge, ref DefaultValidyLength, ref ClassFees);

            if (_isFound)
                return new clsLicenseClasses(LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidyLength, ClassFees);
            return null;
        }
        public static clsLicenseClasses FindLicenseClass(string ClassName)
        {
            int LicenseClassID = -1; string ClassDescription = "";
            byte MinimumAllowedAge = 0, DefaultValidyLength = 0;
            decimal ClassFees = 0;

            bool _isFound = clsLicenseClassesData.GetLicenseClassInfoByClassName(ClassName, ref LicenseClassID, ref ClassDescription,
                ref MinimumAllowedAge, ref DefaultValidyLength, ref ClassFees);

            if (_isFound)
                return new clsLicenseClasses(LicenseClassID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidyLength, ClassFees);
            return null;

        }
        private bool _AddNewLicenseClass()
        {
            this.LicenseClassID = clsLicenseClassesData.AddNewLicenseClass(this.ClassName, this.ClassDescription, this.MinimumAllowedAge, this.DefaultValidyLength, this.ClassFees);
            return (this.LicenseClassID != -1);
        }
        private bool _UpdateLicenseClass()
        {
            return clsLicenseClassesData.UpdateLicenseClass(this.LicenseClassID, this.ClassName, this.ClassDescription, this.MinimumAllowedAge, this.DefaultValidyLength, this.ClassFees);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.add:
                    {
                        if (_AddNewLicenseClass())
                        {
                            _Mode = enMode.update;
                            return true;
                        }
                        else { return false; }
                    }
                case enMode.update:
                    return _UpdateLicenseClass();

            }
            return false;
        }
        static public DataTable GetAllLicenseClass()
        { return clsLicenseClassesData.GetAllLicenseClasses(); }

    
    
    }
}
