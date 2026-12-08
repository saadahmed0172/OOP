
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using OOP_PROJECT.COMMON;
using Microsoft.Data.SqlClient;

namespace OOP_PROJECT.ADMIN
{
    internal class REPOSITORY
    {
        string DBConnection = @"Server=DESKTOP-I1LU93L;Database=saad;Integrated Security=True;TrustServerCertificate=True;";


        // SAVE DATA INTO DATABASE
        public bool Create(MODEL data)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection))
            {
                string query = "INSERT INTO dbo.admin_model1 (Name, Address, Phone, CNIC) " +
                               "VALUES (@Name, @Address, @Phone, @CNIC)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", data.name);
                cmd.Parameters.AddWithValue("@Address", data.address);
                cmd.Parameters.AddWithValue("@Phone", data.phone);
                cmd.Parameters.AddWithValue("@CNIC", data.cnic);

                conn.Open();

                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }


        // DELETE RECORD ON THE BASIS OF NAME
        public bool Delete(string name)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection))
            {
                string query = "DELETE FROM admin_model1 WHERE Name = @Name";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", name);

                conn.Open();

                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }


        // UPDATE RECORD ON THE BASIS OF NAME
        public bool Update( MODEL data)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection))
            {
                string query = "UPDATE dbo.admin_model1 SET Name=@NewName, " +
                               "Address=@Address, Phone=@Phone, CNIC=@CNIC " +
                               "WHERE CNIC=@CNIC" ;

                SqlCommand cmd = new SqlCommand(query, conn);

                
                cmd.Parameters.AddWithValue("@NewName", data.name);
                cmd.Parameters.AddWithValue("@Address", data.address);
                cmd.Parameters.AddWithValue("@Phone", data.phone);
                cmd.Parameters.AddWithValue("@CNIC", data.cnic);

                conn.Open();

                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }


        // GET ALL RECORDS FROM DATABASE
        public List<MODEL> GetAll()
        {
            List<MODEL> all = new List<MODEL>();

            using (SqlConnection conn = new SqlConnection(DBConnection))
            {
                string query = "SELECT Name, Address, Phone, CNIC FROM dbo.admin_model1";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string name = reader["Name"].ToString();
                    string add = reader["Address"].ToString();
                    string phone = reader["Phone"].ToString();
                    string cnic = reader["CNIC"].ToString();

                    MODEL data = new MODEL(name, add, phone, cnic);

                    all.Add(data);
                }

                reader.Close();
            }

            return all;
        }


        // SEARCH RECORD ON THE BASIS OF NAME
        public MODEL GetByName(string name)
        {
            MODEL data = null;

            using (SqlConnection conn = new SqlConnection(DBConnection))
            {
                string query = "SELECT Name, Address, Phone, CNIC " +
                               "FROM dbo.admin_model1 WHERE Name = @Name";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", name);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string n = reader["Name"].ToString();
                    string add = reader["Address"].ToString();
                    string phone = reader["Phone"].ToString();
                    string cnic = reader["CNIC"].ToString();

                    data = new MODEL(n, add, phone, cnic);
                }

                reader.Close();
            }

            return data;
        }
    }
}

