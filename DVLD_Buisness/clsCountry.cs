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
    public class clsCountry
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }

        public clsCountry()
        {
            this.CountryID = -1;
            this.CountryName = "";
        }
        private clsCountry(int CountryID, string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        }


        // overloading
        static public clsCountry FindCountry(int ID)
        {
            string CountryName = "";
            bool _IsFound = clsCountryData.GetCountryInfoByID(ID, ref CountryName);

            if (_IsFound)
                return new clsCountry(ID, CountryName);
            else
                return null;
        }
        static public clsCountry FindCountry(string CountryName)
        {
            int CountryID = 0;
            bool _IsFound = clsCountryData.GetCountryInfoByName(CountryName, ref CountryID);

            if (_IsFound)
                return new clsCountry(CountryID, CountryName);
            else
                return null;
        }

        static public DataTable GetAllCountries()
        { return clsCountryData.GetAllCountries(); }


    }
}
