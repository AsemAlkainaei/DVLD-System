using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsLocalDrivingLicenseApplicationData
    {
        static public bool GetLocalDrivingLicenseApplicationInfoByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID, ref int LicenseClassID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Select * From LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalAppID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalAppID", LocalDrivingLicenseApplicationID);
            bool _isFound = false;

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                }
                reader.Close();

            }
            catch { }
            finally { Connection.Close(); }

            return _isFound;

        }
        static public bool GetLocalDrivingLicenseApplicationInfoByApplicationID(int ApplicationID, ref int LocalDrivingLicenseApplicationID, ref int LicenseClassID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Select * From LocalDrivingLicenseApplications WHERE ApplicationID = @ApplicationID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            bool _isFound = false;

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;
                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                }
                reader.Close();

            }
            catch { }
            finally { Connection.Close(); }

            return _isFound;

        }

        static public DataTable GetAllLocalDrivingLicenseApplications()
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM LocalDrivingLicenseApplications_View order by  ApplicationDate DESC";
            SqlCommand Command = new SqlCommand(Query, Connection);


            DataTable _dt = new DataTable();
            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                    _dt.Load(reader);

                reader.Close();



            }
            catch { }
            finally { Connection.Close(); }
            return (_dt);

        }
        static public int AddNewLocalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO LocalDrivingLicenseApplications(ApplicationID,LicenseClassID)
VALUES(@ApplicationID,@LicenseClassID) 
SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            int _LocalDrivingLicenseApplicationID = -1;
            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    _LocalDrivingLicenseApplicationID = InsertedID;
                }


            }
            catch { }
            finally { Connection.Close(); }

            return _LocalDrivingLicenseApplicationID;

        }
        static public bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplication, int ApplicationID, int LicenseClassID)
        {
            int _rowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"UPDATE LocalDrivingLicenseApplications
                        SET ApplicationID = @AppID,
                            LicenseClassID = @LicenseClassID
                        WHERE  LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicatinID";

            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("@AppID", ApplicationID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicatinID", LocalDrivingLicenseApplication);


            try
            {
                Connection.Open();
                _rowAffected = Command.ExecuteNonQuery();
                Connection.Close();

            }
            catch { }

            return (_rowAffected > 0);





        }

        static public bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplication)
        {

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = "DELETE LocalDrivingLicenseApplications\r\nWHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplication);
            int _rowAffected = 0;
            try
            {
                Connection.Open();
                _rowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }

            return (_rowAffected > 0);



        }

        public static bool DoesAttendTestType(int LocalDrivingLicenseApplication, int TestTypeID)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplication);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                Connection.Open();
                object reslut = Command.ExecuteScalar();
                if (reslut != null)
                {
                    _isFound = true;
                }

            }
            catch { }
            finally
            {
                Connection.Close();
            }
            return _isFound;
        }

        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplication, int TestTypeID)
        {
            byte _TotalTrialsPerTest = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT TotalTrialsPerTest = count(TestID)
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID`) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplication);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && byte.TryParse(result.ToString(), out byte totalTrials))
                {
                    _TotalTrialsPerTest = totalTrials;
                }
            }
            catch { }
            finally
            {
                Connection.Close();
            }
            return _TotalTrialsPerTest;
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplication, int TestType)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT top 1 TestResult
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplication);
            Command.Parameters.AddWithValue("@TestTypeID", TestType);
            bool _Result = false;
            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && bool.TryParse(result.ToString(), out bool returnedResult))
                {
                    _Result = returnedResult;
                }
            }
            catch { }
            finally { Connection.Close(); }
            return _Result;
        }
        static public bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplication, int TestTypeID)
        {
            bool _Result = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)  
                            AND(TestAppointments.TestTypeID = @TestTypeID) and isLocked=0
                            ORDER BY TestAppointments.TestAppointmentID desc";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplication);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                Connection.Open();
                object reslut = Command.ExecuteScalar();
                if(reslut != null)
                {
                    _Result = true;
                }

            }
            catch { }
            finally { Connection.Close(); }

            return _Result;
        }



    }
}
