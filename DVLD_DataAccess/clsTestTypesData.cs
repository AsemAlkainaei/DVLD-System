using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsTestTypesData
    {
        static public DataTable GetAllTestsTypes()
        {
            DataTable _dtAllTestsTypes = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from TestTypes";
            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                {
                    _dtAllTestsTypes.Load(reader);
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }
            return _dtAllTestsTypes;
        }
        static public bool UpdateTestType(int TestTypeID,string title,string Description, decimal Fees)
        {
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"Update  TestTypes  
                            set TestTypeTitle = @TestTypeTitle,
                                TestTypeDescription=@TestTypeDescription,
                                TestTypeFees = @TestTypeFees
                                where TestTypeID = @TestTypeID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@TestTypeFees", Fees);
            Command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            Command.Parameters.AddWithValue("@TestTypeDescription", Description);
            Command.Parameters.AddWithValue("@TestTypeTitle", title);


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
        static public int AddNewTestTypes(string Description,string Title,decimal Fees)
        {
            int TestTypeID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO TestTypes(TestTypeTitle,TestTypeDescription,TestTypeFees)
VALUES(@Title,@Description,@Fees)
SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@Title", Title);
            Command.Parameters.AddWithValue("@Fees", Fees);
            Command.Parameters.AddWithValue("@Description", Description);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    TestTypeID = ID;
                }
                Connection.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return TestTypeID;


        }
        static public bool FindTestTypesByID(int ID, ref string Title, ref string Description, ref decimal fees)
        {
            bool _IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"SELECT * FROM TestTypes WHERE TestTypeID = @ID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ID", ID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _IsFound = true;
                    Title = (string)reader["TestTypeTitle"];
                    Description = (string)reader["TestTypeDescription"];
                    fees = (decimal)reader["TestTypeFees"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }
            return _IsFound;

        }
    }
}
