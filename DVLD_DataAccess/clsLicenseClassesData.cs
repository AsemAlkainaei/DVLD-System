using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsLicenseClassesData
    {
        public static bool GetLicenseClassInfoByID(int LicenseClassInfoByID,
            ref string ClassName, ref string ClassDescription, ref byte MinimumAllowedAge, ref byte DefaultValidityLength, ref decimal ClassFees)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from LicenseClasses Where LicenseClassID = @LicenseClassID";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassInfoByID);

            bool _IsFound = false;
            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _IsFound = true;

                    ClassName = (string)reader["ClassName"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];
                    ClassFees = (decimal)reader["ClassFees"];

                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }
            return _IsFound;
        }
        public static bool GetLicenseClassInfoByClassName(string ClassName,
            ref int LicenseClassInfoByID, ref string ClassDescription, ref byte MinimumAllowedAge, ref byte DefaultValidityLength, ref decimal ClassFees)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from LicenseClasses Where ClassName = @ClassName";



            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ClassName", ClassName);

            bool _IsFound = false;
            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _IsFound = true;

                    LicenseClassInfoByID = (int)reader["LicenseClassID"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];
                    ClassFees = (decimal)reader["ClassFees"];

                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }
            return _IsFound;

        }
        public static DataTable GetAllLicenseClasses()
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from LicenseClasses order by ClassName ";
            SqlCommand Command = new SqlCommand(Query, Connection);

            DataTable _dt = new DataTable();
            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                {
                    _dt.Load(reader);
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }


            return (_dt);

        }
        static public int AddNewLicenseClass(string ClassName, string ClassDescription, byte MinAllowedAge, byte DefaultValidyLength, decimal ClassFees)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO LicenseClasses(ClassName,ClassDescription,MinimumAllowedAge,DefaultValidityLength,ClassFees)
VALUES(@ClassName,@ClassDescription,@MinAllowedAge,@DefaultValidyLength,@ClassFees)
SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
            Command.Parameters.AddWithValue("@MinAllowedAge", MinAllowedAge);
            Command.Parameters.AddWithValue("@DefaultValidyLength", DefaultValidyLength);
            Command.Parameters.AddWithValue("@ClassName", ClassName);
            Command.Parameters.AddWithValue("@ClassFees", ClassFees);
            int _LicenseClassID = -1;
            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    _LicenseClassID = InsertedID;
                }

            }
            catch { }
            finally { Connection.Close(); }

            return _LicenseClassID;

        }
        static public bool UpdateLicenseClass(int LicenseClassID, string ClassName, string ClassDescription, byte MinAllowedAge, byte DefaultValidyLength, decimal ClassFees)
        {
            int _RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"UPDATE LicenseClasses
                                SET 
                                ClassName = @ClassName,
                                ClassDescription = @ClassDescription,
                                MinimumAllowedAge = @MinimumAllowdAge,
                                DefaultValidityLength = @DefaultValidyLength,
                                ClassFees = @ClassFees
                                WHERE LicenseClassID  = @LicenseClassID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            Command.Parameters.AddWithValue("@ClassDescription", ClassDescription);
            Command.Parameters.AddWithValue("@MinAllowedAge", MinAllowedAge);

            Command.Parameters.AddWithValue("@DefaultValidyLength", DefaultValidyLength);
            Command.Parameters.AddWithValue("@ClassName", ClassName);
            Command.Parameters.AddWithValue("@ClassFees", ClassFees);

            try
            {
                Connection.Open();
                _RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }


            return (_RowAffected > 0);

        }
    }
}
