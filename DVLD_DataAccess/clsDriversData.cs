using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsDriversData
    {

        static public bool GetDriverInfoByDriverID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from Drivers Where DriverID = @DriverID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;

                    PersonID = (int)reader["PersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return IsFound;

        }
        static public bool GetDriverInfoByPersonID(int PersonID, ref int DriverID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from Drivers Where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;

                    DriverID = (int)reader["DriverID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return IsFound;

        }
        static public DataTable GetAllDrivers()
        {
            DataTable _dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM Drivers_View Order by FullName";
            SqlCommand Command = new SqlCommand(Query, Connection);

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
            return _dt;
        }
        static public int AddNewDriver(int PersonID, int CreatedByUserID)
        {
            int DriverID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO Drivers(PersonID,CreatedByUserID,CreatedDate)
                                        VALUES(@PersonID,@CreatedByUseID,@CreatedDate);
                                        SELECT SCOPE_IDENTITY();";
            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@CreatedByUseID", CreatedByUserID);
            Command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    DriverID = InsertedID;
                }

            }
            catch { }
            finally { Connection.Close(); }
            return DriverID;
        }
        static public bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID)
        {
            int RowAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"UPDATE Drivers
                                SET PersonID = @PersonID, 
                                    CreatedByUseID = @CreatedByUseID
                                    Where DriverID = @DriverID";
            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("DriverID", DriverID);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@CreatedByUseID", CreatedByUserID);

            try
            {
                Connection.Open();
                RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }
            return (RowAffected > 0);
        }

    }
}
