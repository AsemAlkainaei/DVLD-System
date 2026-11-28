using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsApplicationTypesData
    {
        static public DataTable GetAllApplicationTypes()
        {
            DataTable _dtAllApplicationTypes = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from ApplicationTypes order by ApplicationTypeTitle";
            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if (reader.HasRows)
                {
                    _dtAllApplicationTypes.Load(reader);
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return _dtAllApplicationTypes;
        }
        static public bool FindApplicationTypesByID(int ID, ref string Title, ref decimal Fees)
        {
            bool _isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"select * from ApplicationTypes Where ApplicationTypeID = @ID";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@ID", ID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();
                if (reader.Read())
                {
                    _isFound = true;

                    Title = (string)reader["ApplicationTypeTitle"];
                    Fees = (decimal)reader["ApplicationFees"];
                }
                reader.Close();
            }
            catch { }
            finally { Connection.Close(); }

            return _isFound;
        }
        static public bool UpdateApplicationTypes(int ID, string title, decimal fees)
        {
            int RowAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string query = @"UPDATE  ApplicationTypes
                                    SET ApplicationTypeTitle = @Titl,
                                        ApplicationFees = @Fees
                                            Where ApplicationTypeID = @ID";
            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@Titl", title);
            Command.Parameters.AddWithValue("@Fees", fees);
            Command.Parameters.AddWithValue("@ID", ID);

            try
            {
                Connection.Open();
                RowAffected = Command.ExecuteNonQuery();
                Connection.Close();
            }
            catch { }

            return (RowAffected > 0);

        }

        static public int AddNewApplicationTypes(string Title,decimal Fees)
        {
            int AppTypesID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessString.ConnectionString);
            string Query = @"INSERT INTO ApplicationTypes(ApplicationTypeTitle,ApplicationFees)
                                    VALUES(@Title,@Fees)     SELECT SCOPE_IDENTITY();";
            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@Title", Title);
            Command.Parameters.AddWithValue("@Fees", Fees);
            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    AppTypesID = InsertedID;
                }
            }
            catch { }
            finally { Connection.Close(); }



            return AppTypesID;
        }


    }
}
