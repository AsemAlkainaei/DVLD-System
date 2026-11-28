using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public  class clsApplicationTypes
    {
        enum enMode { Add = 1, Update = 3 };
        enMode _MODE = enMode.Add;


        public int ID { get; set; }
        public string Title { get; set; }
        public decimal Fees { get; set; }



        public clsApplicationTypes()
        {
            this.ID = -1;
            this.Title = "";
            this.Fees = 0;
            _MODE = enMode.Add;
        }
        private clsApplicationTypes(int ID, string Title, decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
            _MODE = enMode.Update;
        }



        private bool _AddNewApplicationTypes()
        {
            this.ID = clsApplicationTypesData.AddNewApplicationTypes(this.Title, this.Fees);
            return (this.ID != -1);
        }
        private bool _UpdateApplicationTypes()
        {
            return clsApplicationTypesData.UpdateApplicationTypes(this.ID, this.Title, this.Fees);
        }

        static public clsApplicationTypes FindAppTypes(int AppTypesID)
        {
            string title = ""; decimal fees = 0;
            if (clsApplicationTypesData.FindApplicationTypesByID(AppTypesID, ref title, ref fees))
                return new clsApplicationTypes(AppTypesID, title, fees);
            else
                return null;
        }
        static public DataTable GetAllApplicationTypes()
        { return clsApplicationTypesData.GetAllApplicationTypes(); }

        public bool Save()
        {
            switch (_MODE)
            {
                case enMode.Add:
                    {
                        if (_AddNewApplicationTypes())
                        {
                            _MODE = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
                case enMode.Update:
                    return _UpdateApplicationTypes();
            }
            return false;
        }


    }
}
