using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsPersonData
    {
        static public bool GetPersonInfoByID(int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
          ref DateTime DateOfBirth, ref short Gender, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM People WHERE PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;

                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];

                    if (reader["ThirdName"] != System.DBNull.Value)
                        ThirdName = (string)reader["ThirdName"];
                    else
                        ThirdName = "";

                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gender = Convert.ToInt16(reader["Gendor"]);
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];

                    if (reader["Email"] != System.DBNull.Value)
                        Email = (string)reader["Email"];
                    else
                        Email = "";

                    NationalityCountryID = (int)reader["NationalityCountryID"];

                    if (reader["ImagePath"] != System.DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];
                    else
                        ImagePath = "";
                }
                else
                { _isFound = false; }
            }
            catch { }
            finally { Connection.Close(); }
            return _isFound;
        }
        static public bool GetPersonInfoByNationalNo(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
           ref DateTime DateOfBirth, ref short Gender, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM People WHERE NationalNo = @NationalNo";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;

                    PersonID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];

                    if (reader["ThirdName"] != System.DBNull.Value)
                        ThirdName = (string)reader["ThirdName"];
                    else
                        ThirdName = "";

                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gender = Convert.ToInt16(reader["Gendor"]);
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];

                    if (reader["Email"] != System.DBNull.Value)
                        Email = (string)reader["Email"];
                    else
                        Email = "";

                    NationalityCountryID = (int)reader["NationalityCountryID"];

                    if (reader["ImagePath"] != System.DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];
                    else
                        ImagePath = "";
                }

            }
            catch { }
            finally { Connection.Close(); }
            return _isFound;
        }
        static public int AddNewPerson(string nationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth,
          int Gender, string Address, string Phone, string Email, int nationalityCountryID, string imagePath)
        {
            int _InsertedIDPerson = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO People
VALUES(@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOfBirth,@Gendor,@Address,@Phone,@Email,
@NationalityCountryID,@ImagePath)
 SELECT SCOPE_IDENTITY();";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@NationalityCountryID", nationalityCountryID);

            if (imagePath != "")

                Command.Parameters.AddWithValue("@ImagePath", imagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            Command.Parameters.AddWithValue("@NationalNo", nationalNo);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@SecondName", SecondName);

            if (ThirdName != "")
                Command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                Command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            Command.Parameters.AddWithValue("@LastName", LastName);

            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Gendor", Gender);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@Phone", Phone);

            if (Email != "")
                Command.Parameters.AddWithValue("@Email", Email);
            else
                Command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    _InsertedIDPerson = InsertedID; // focus if I return here the connection does not close for example => reutrn InsertedID
                }
            }
            catch { }
            finally { Connection.Close(); }

            return _InsertedIDPerson;
        }
        static public bool UpdatePerson(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirthDay,
         int Gender, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Update People
                        Set NationalNo = @NationalNo, 
                            FirstName=@FirstName,
                            SecondName=@SecondName, 
                            ThirdName=@ThirdName,  
                            LastName=@LastName,
                            DateOfBirth=@DateOfBirth,
                            Gendor=@Gender, 
                            Address=@Address,
                            Phone=@Phone,  
                            Email=@Email,  
                            NationalityCountryID=@NationalityCountryID,     
                            ImagePath=@ImagePath
                            WHERE PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@SecondName", SecondName);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirthDay);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (ThirdName != "")
                Command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                Command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            if (Email != "")
                Command.Parameters.AddWithValue("@Email", Email);
            else
                Command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            if (ImagePath != "")
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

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
        static public DataTable GetAllPeople()
        {
            DataTable _dtPeople = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT People.PersonID, People.NationalNo,People.FirstName,People.SecondName,People.ThirdName,People.LastName, Sex = 
case 
	when People.Gendor = 0 then 'Male'
	WHEN People.Gendor = 1 then 'Female'
	else 'Unknown'
end, People.DateOfBirth, Countries.CountryName as 'Nationality',People.Phone, People.Email 

FROM People join Countries 
On People.NationalityCountryID = Countries.CountryID
order by FirstName";
            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                {
                    _dtPeople.Load(reader);
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return _dtPeople;
        }

        static public bool DeletePerson(int PersonID)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"DELETE FROM People WHERE PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {
                Connection.Open();
                RowAffected = Command.ExecuteNonQuery();
                Connection.Close();

            }
            catch { }

            return (RowAffected > 0);
        }


        // overloading method NOT overriding method 
        static public bool IsPersonExist(int PersonID)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Select found=1 From People Where PersonID = @PersonID";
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
        static public bool IsPersonExist(string NationalNo)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Select found=1 From People Where NationalNo = @NationalNo";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@NationalNo", NationalNo);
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

    }
}
