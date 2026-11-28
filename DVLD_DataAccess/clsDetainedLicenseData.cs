using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsDetainedLicenseData
    {

        static public bool GetDetainedLicenseInfoByID(int DetainID,
            ref int LicenseID, ref DateTime DetainDate, ref float FineFees, ref int CreatedByUserID,
            ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleaseByUserID, ref int ReleaseApplicationID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM DetainedLicenses WHERE DetainID = @DetainID"; 


            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@DetainID", DetainID);

            bool Is_Found = false;
            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    Is_Found = true;

                    LicenseID = (int)reader["LicenseID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = (float)reader["FineFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];

                    if (reader["ReleaseDate"] == DBNull.Value)
                        ReleaseDate = DateTime.MaxValue;
                    else
                        ReleaseDate = (DateTime)reader["ReleaseDate"];

                    if (reader["ReleasedByUserID"] == DBNull.Value)
                        ReleaseByUserID = -1;
                    else
                        ReleaseByUserID = (int)reader["ReleasedByUserID"];

                    if (reader["ReleaseApplicationID"] == DBNull.Value)
                        ReleaseApplicationID = -1;
                    else
                        ReleaseApplicationID = (int)reader["ReleaseApplicationID"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return Is_Found;
        }
        static public bool GetDetainedLicenseInfoByLicenseID(int LicenseID,
            ref int DetainID, ref DateTime DetainDate, ref float FineFees, ref int CreatedByUserID,
            ref bool IsReleased, ref DateTime ReleaseDate, ref int ReleaseByUserID, ref int ReleaseApplicationID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT top 1 * FROM DetainedLicenses WHERE LicenseID = @LicenseID order by DetainID desc";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            bool Is_Found = false;
            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    Is_Found = true;

                    DetainID = (int)reader["DetainID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = Convert.ToSingle(reader["FineFees"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];

                    if (reader["ReleaseDate"] == DBNull.Value)
                        ReleaseDate = DateTime.MaxValue;
                    else
                        ReleaseDate = (DateTime)reader["ReleaseDate"];

                    if (reader["ReleasedByUserID"] == DBNull.Value)
                        ReleaseByUserID = -1;
                    else
                        ReleaseByUserID = (int)reader["ReleasedByUserID"];

                    if (reader["ReleaseApplicationID"] == DBNull.Value)
                        ReleaseApplicationID = -1;
                    else
                        ReleaseApplicationID = (int)reader["ReleaseApplicationID"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return Is_Found;
        }
        static public DataTable GetAllDetainedLicenses()
        {
            DataTable _DT = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from detainedLicenses_View order by IsReleased ,DetainID";
            SqlCommand Command = new SqlCommand(Query, Connection);


            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                    _DT.Load(reader);

                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return _DT;
        }
        static public int AddNewDetainedLicense(int LicenseID, DateTime DetainDate, float FineFees, int CreatedByUserID)
        {
            int DetainID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO DetainedLicenses(LicenseID,DetainDate,FineFees,CreatedByUserID,IsReleased)
VALUES(@LicenseID,@DetainDate,@FineFees,@CreatedByUserID,0);
SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);
            Command.Parameters.AddWithValue("@DetainDate", DetainDate);
            Command.Parameters.AddWithValue("@FineFees", FineFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsetedID))
                {
                    DetainID = InsetedID;
                }

            }
            catch { }
            finally { Connection.Close(); }


            return DetainID;
        }
        static public bool UpdateDetainedLicense(int DetainID, int LicenseID, DateTime DetainDate, float FineFees, int CreatedByUserID)
        {
            int RowAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"UPDATE dbo.DetainedLicenses
                 SET LicenseID = @LicenseID,
                     DetainDate = @DetainDate,
                     FineFees = @FineFees,
                     CreatedByUserID = @CreatedByUserID
                 WHERE DetainID = @DetainID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);
            Command.Parameters.AddWithValue("@DetainDate", DetainDate);
            Command.Parameters.AddWithValue("@FineFees", FineFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@DetainID", DetainID);

            try
            {
                Connection.Open();
                RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }

            return (RowAffected > 0);
        }
        static public bool ReleaseDetainedLicense(int DetaindID, int ReleaseByUseID, int ReleaseApplicationID)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"UPDATE dbo.DetainedLicenses
                              SET IsReleased = 1, 
                              ReleaseDate = @ReleaseDate, 
                              ReleaseApplicationID = @ReleaseApplicationID   
                              WHERE DetainID=@DetainID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);
            Command.Parameters.AddWithValue("@ReleasedByUserID", ReleaseByUseID);
            Command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
            Command.Parameters.AddWithValue("@DetainID", DetaindID);

            try
            {
                Connection.Open();
                RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }


            return (RowAffected > 0);
        }
        static public bool IsLicenseDetained(int LicenseID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select IsDetained = 1 from DetainedLicenses  
                            Where IsReleased = 0 and LicenseID = @LicenseID";

            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            bool IsDetained = false;
            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if(result!= null)
                {
                    IsDetained = Convert.ToBoolean(result);
                }
            }
            catch { }
            finally { Connection.Close(); }

            return IsDetained;



        }
    }
}
