using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsUserData
    {
        static public bool FindUserByUserID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool isActive)
        {
            bool _isFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM Users Where UserID = @UserID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];
                }
                reader.Close();

            }
            catch { }
            finally { Connection.Close(); }

            return _isFound;
        }
        static public bool FindUserByPersonID(int PersonID, ref int UserID, ref string UserName, ref string Password, ref bool isActive)
        {
            bool _isFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM Users Where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;
                    UserID = (int)reader["UserID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];
                }
                reader.Close();

            }
            catch { }
            finally { Connection.Close(); }

            return _isFound;
        }
        static public bool GetUserInfoByUsernameAndPassword(string Username, string Password,
            ref int UserID,ref int PersonID, ref bool IsActive)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM Users WHERE UserName = @Username and Password = @Password";
            SqlCommand Command  = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@Username", Username);
            Command.Parameters.AddWithValue("@Password",Password);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    Username = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return (_isFound);
        }
        static public int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
        {
            int UserIDInserted = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO Users
values(@PersonID,@UserName,@Password,@IsActive)
 SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@UserName", UserName);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    UserIDInserted = InsertedID;
                }

            }
            catch { }
            finally { Connection.Close(); }

            return UserIDInserted;
        }
        static public bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Update Users
                            SET PersonID = @PersonID, 
                                UserName = @UserName, 
                                Password = @Password, 
                                IsActive = @IsActive 
                            Where UserID = @UserID;";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@UserName", UserName);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@UserID", UserID);

            int RowAffected = 0;
            try
            {
                Connection.Open();
                RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }


            return (RowAffected > 0);
        }
        static public DataTable GetAllUsers()
        {
            DataTable _dtUsers = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from Users_View";
            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                {
                    _dtUsers.Load(reader);
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return _dtUsers;
        }
        public static bool DeleteUser(int UserID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessString.ConnectionString);

            string query = @"Delete Users 
                                where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public static bool IsUserExist(int UserID)
        { 
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select foud=1 from Users Where UserID = @UserID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                _isFound = reader.HasRows;
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return (_isFound);
        }
        public static bool IsUserExist(string UserName)
        { 
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select foud=1 from Users Where UserName = @UserName";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                _isFound = reader.HasRows;
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return (_isFound);
        }

        static public bool IsUserExistForPersonID(int PersonID)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT Found=1 From Users WHERE PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                _isFound = reader.HasRows;
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return _isFound;
        }
        public static bool ChangePassword(int UserID,string NewPassword)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Update Users SET Password = @Password Where UserID = @UserID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@Password", NewPassword);
            Command.Parameters.AddWithValue("@UserID", UserID);

            int _RowAffected = 0;
            try
            {
                Connection.Open();
                _RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { return false; }

            return (_RowAffected > 0);
        }



    }
}
