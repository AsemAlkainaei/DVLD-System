using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsCountryData
    {
        static public DataTable GetAllCountries()
        {
            DataTable _dtCountries = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from Countries order by CountryName";
            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                {
                    _dtCountries.Load(reader);
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }
            return _dtCountries;
        }
        static public bool GetCountryInfoByID(int CountryID, ref string CountryName)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM Countries WHERE CountryID = @CountryID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;
                    CountryName = (string)reader["CountryName"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }
            return _isFound;
        }
        static public bool GetCountryInfoByName(string CountryName, ref int CountryID)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM Countries WHERE CountryName = @CountryName";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;
                    CountryID = (int)reader["CountryID"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }
            return _isFound;
        }

    }
}
