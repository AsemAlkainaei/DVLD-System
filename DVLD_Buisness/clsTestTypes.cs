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
    public class clsTestTypes
    {
        enum enMode { Add = 1, Update = 0 };
        enMode _MODE = enMode.Add;

        public enum enTestTypes { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };
        public clsTestTypes.enTestTypes ID { set; get; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Fees { get; set; }


        public clsTestTypes()
        {
            this.Title = "";
            this.Description = "";
            this.Fees = 0;
            _MODE = enMode.Add;
        }
        private clsTestTypes(clsTestTypes.enTestTypes ID, string Title, string Description, decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
            _MODE = enMode.Update;
        }

        static public DataTable GetAllTestTypes()
        { return clsTestTypesData.GetAllTestsTypes(); }



        private bool _AddNewTestTypes()
        {
            this.ID = (clsTestTypes.enTestTypes)clsApplicationTypesData.AddNewApplicationTypes(this.Title, this.Fees);
            return (this.Title != "");
        }
        private bool _UpdateTestTypes()
        {
            return clsTestTypesData.UpdateTestType((int)this.ID, this.Title, this.Description, this.Fees);
        }

        static public clsTestTypes FindTestTypes(clsTestTypes.enTestTypes ID)
        {
            string title = "", Decription = ""; decimal Fee = 0;

            if (clsTestTypesData.FindTestTypesByID((int)ID, ref title, ref Decription, ref Fee))
            {
                return new clsTestTypes(ID, title, Decription, Fee);
            }
            else
                return null;
        }


        public bool Save()
        {
            switch (_MODE)
            {
                case enMode.Add:
                    {
                        if (_AddNewTestTypes())
                        {
                            _MODE = enMode.Update;
                            return true;
                        }
                        else { return false; }

                    }

                case enMode.Update:
                    return _UpdateTestTypes();
            }
            return false;
        }


    }
}
