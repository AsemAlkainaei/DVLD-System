using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DVLD_DataAccess
{
    public class clsTestAppointmentData
    {

        static public bool GetTestAppointmentInfoByID(int TestAppointmentID,
            ref int TestTypeID, ref int LocalDriningLicenseApplicationID, ref DateTime AppoitmentDate,
            ref decimal PaisFee, ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestAppoitmentID)
        {
            bool _isFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from TestAppointments Where TestAppointmentID = @TestAppointmentID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;

                    TestTypeID = (int)reader["TestTypeID"];
                    LocalDriningLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    AppoitmentDate = (DateTime)reader["AppointmentDate"];
                    PaisFee = (decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsLocked = (bool)reader["IsLocked"];

                    if (reader["RetakeTestApplicationID"] == DBNull.Value)
                        RetakeTestAppoitmentID = -1;
                    else
                        RetakeTestAppoitmentID = (int)reader["RetakeTestApplicationID"];
                }
                reader.Close();


            }
            catch
            {

            }
            finally { Connection.Close(); }


            return _isFound;

        }
        static public DataTable GetAllTestAppointments()
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from TestAppointments_View  order by AppointmentDate desc";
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
            return _dt;
        }
        static public int AddNewTestAppointment(int TestTypeID, int LocalDriningLicenseApplicationID, DateTime AppoitmentDate,
             decimal PaisFee, int CreatedByUserID, int RetakeTestAppoitmentID)
        {
            int _TestAppointmentID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO TestAppointments(TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID,IsLocked,RetakeTestApplicationID)
VALUES(@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,@PaidFees,@CreatedByUserID,0,@RetakeTestApplicationID);
 SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDriningLicenseApplicationID);
            Command.Parameters.AddWithValue("@AppointmentDate", AppoitmentDate);
            Command.Parameters.AddWithValue("@PaidFees", PaisFee);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            if (RetakeTestAppoitmentID == -1)
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestAppoitmentID);


            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                { _TestAppointmentID = insertedID; }

            }
            catch { }
            finally { Connection.Close(); }

            return _TestAppointmentID;
        }
        static public bool UpdateTestAppointment(int AppoitmentTestID, int TestTypeID, int LocalDriningLicenseApplicationID, DateTime AppoitmentDate,
             decimal PaisFee, int CreatedByUserID, bool IsLocked, int RetakeTestAppoitmentID)
        {

            int _RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Update  TestAppointments
                            set TestTypeID = @TestTypeID,
                                LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                                AppointmentDate = @AppointmentDate,
                                PaidFees = @PaidFees,
                                CreatedByUserID = @CreatedByUserID,
                                IsLocked = @IsLocked,
                                RetakeTestApplicationID = @RetakeTestApplicationID
                                where TestAppointmentID = @TestAppointmentID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDriningLicenseApplicationID);
            Command.Parameters.AddWithValue("@AppointmentDate", AppoitmentDate);
            Command.Parameters.AddWithValue("@PaidFees", PaisFee);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            Command.Parameters.AddWithValue("@IsLocked", IsLocked);
            Command.Parameters.AddWithValue("@TestAppointmentID", TestTypeID);

            if (RetakeTestAppoitmentID == -1)
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestAppoitmentID);


            try
            {
                Connection.Open();

                _RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }

            return (_RowAffected > 0);
        }
        static public int GetTestID(int TestAppoitmentID)
        {
            int _TestID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select TestID from Tests where TestAppointmentID=@TestAppoitmentID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestAppoitmentID", TestAppoitmentID);
            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    _TestID = insertedID;
                }

            }
            catch { }
            finally { Connection.Close(); }
            return _TestID;

        }

        static public bool GetLastTestAppointment(
             int LocalDrivingLicenseApplicationID, int TestTypeID,
            ref int TestAppointmentID, ref DateTime AppointmentDate,
            ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestApplicationID)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT       top 1 *
                FROM            TestAppointments
                WHERE        (TestTypeID = @TestTypeID) 
                AND (LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                order by TestAppointmentID Desc";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            bool _isFound = false;
            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;

                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    AppointmentDate = (DateTime)reader["AppointmentDate"];
                    PaidFees = (decimal)(reader["PaidFees"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsLocked = (bool)reader["IsLocked"];

                    if (reader["RetakeTestApplicationID"] == DBNull.Value)
                        RetakeTestApplicationID = -1;
                    else
                        RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
                }
            }
            catch { }
            finally { Connection.Close(); }

            return (_isFound);

        }


        static public DataTable GetApplicationTestAppointmentsPerTestType(int TestTypeID, int LocalDrivingLicenseApplication)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT TestAppointmentID, AppointmentDate,PaidFees, IsLocked  FROM TestAppointments
                            WHERE  
                            (TestTypeID = @TestTypeID) 
                            AND (LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)
                            order by TestAppointmentID desc";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplication);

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
            return _dt;

        }






    }
}
