using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DVLD_DataAccess
{
    public class clsApplicationsData
    {
        static public bool GetApplicationInfoByID(int ApplicationID,
            ref int AppPersonID, ref DateTime AppDate, ref int AppTypesID, ref int AppSataus, ref DateTime LastStatusDate, ref decimal PaidFees, ref int CreatedByUserID)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from Applications
                            WHERE ApplicationID = @AppID"; 

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@AppID", ApplicationID);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;

                    AppPersonID = (int)reader["ApplicantPersonID"];
                    AppDate = (DateTime)reader["ApplicationDate"];
                    AppTypesID = (int)reader["ApplicationTypeID"];
                    AppSataus = (byte)reader["ApplicationStatus"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    PaidFees = (decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];

                }
                reader.Close();

            }
            catch { }
            finally { Connection.Close(); }


            return _isFound;

        }
        static public DataTable GetAllApplications()
        {
            DataTable _dtAllApplications = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from Applications ORDER BY ApplicationDate ";

            SqlCommand Command = new SqlCommand(Query, Connection);


            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                {
                    _dtAllApplications.Load(reader);
                }
                reader.Close();

            }
            catch { }
            finally { Connection.Close(); }


            return _dtAllApplications;


        }

        static public int AddNewApplication(int ApplicationPersonID, DateTime ApplicationDate, int ApplicationTypeID, int ApplicationStatus,
            DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            int _ApplicationID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO Applications(ApplicantPersonID,ApplicationDate,ApplicationTypeID,ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID)
                        VALUES(@AppPersonID,@AppDate,@AppTypeID,@AppStatus,@LastStatusDate,@PaidFees,@CreatedByUser)
                        SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@AppPersonID", ApplicationPersonID);
            Command.Parameters.AddWithValue("@AppDate", ApplicationDate);
            Command.Parameters.AddWithValue("@AppTypeID", ApplicationTypeID);
            Command.Parameters.AddWithValue("@AppStatus", ApplicationStatus);
            Command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@CreatedByUser", CreatedByUserID);


            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    _ApplicationID = ID;
                }
            }
            catch { }
            finally { Connection.Close(); }


            return _ApplicationID;

        }

        static public bool UpdateApplication(int ApplicationID, int ApplicationPersonID, DateTime ApplicationDate,
            int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            int _RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"UPDATE Applications
                            SET ApplicantPersonID = @ApplicantPersonID,
                                ApplicationDate   =@ApplicationDate,
                                ApplicationTypeID =@ApplicationTypeID,
                                ApplicationStatus =@ApplicationStatus,
                                 LastStatusDate = @LastStatusDate,
                                PaidFees          =@PaidFees,
                                CreatedByUserID   =@CreatedByUserID
                                WHERE ApplicationID = @ApplicationID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicantPersonID", ApplicationPersonID);
            Command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            Command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            Command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);


            try
            {
                Connection.Open();
                _RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }


            return (_RowAffected > 0);
        }
        static public bool DeleteApplication(int ApplicationID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"DELETE from Applications Where ApplicationID =  @AppID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@AppID", ApplicationID);

            int _RowAffected = 0;
            try
            {
                Connection.Open();
                _RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }
            return (_RowAffected > 0);
        }
        static public bool IsApplicationExist(int ApplicationID)
        {
            bool _IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT found=1 From Applications Where ApplicationID = @AppID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@AppID", ApplicationID);
            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                _IsFound = reader.HasRows;
                reader.Close();
                Connection.Close();
            }
            catch { }

            return _IsFound;

        }


        static public bool UpdateStatus(int ApplicationID, short NewStatus)
        {
            int _RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"UPDATE Applications
                            SET ApplicationStatus = @NewStatus,
                                LastStatusDate = @LastStatusDate
                            WHERE ApplicationID =  @ApplicationID";

            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@NewStatus", NewStatus);
            Command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);


            try
            {
                Connection.Open();
                _RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }

            return (_RowAffected > 0);
        }

        static public int GetActiveApplicationIDForLicenseClass(int ApplicationPersonID, int ApplicationTypeID, int LicenseClassID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT ActiveApplicationID=AP.ApplicationID  
                            From Applications AP INNER JOIN LocalDrivingLicenseApplications L_AP
                            ON AP.ApplicationID = L_AP.ApplicationID
                            WHERE ApplicantPersonID = @ApplicantPersonID 
                            and ApplicationTypeID=@ApplicationTypeID 
                            and L_AP.LicenseClassID = @LicenseClassID
                            and ApplicationStatus=1";
            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("@ApplicantPersonID", ApplicationPersonID);
            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            int _ActiveApplicationID = -1;
            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();
                if(result != null && int.TryParse(result.ToString(),out int AppID))
                {
                    _ActiveApplicationID = AppID;
                }

            }
            catch { }
            finally { Connection.Close(); }



            return _ActiveApplicationID;
        }


    }
}
