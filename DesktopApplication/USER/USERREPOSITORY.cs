using Microsoft.Data.SqlClient;
using OOP_PROJECT.ADMIN;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_PROJECT.USER
{
    internal class USERREPOSITORY
    {
        string DBConnection =
            @"Server=DESKTOP-I1LU93L;Database=saad;Integrated Security=True;TrustServerCertificate=True;";

        // ADD USER
        public void AddUser(USERMODEL data)
        {
            using (SqlConnection con = new SqlConnection(DBConnection))
            {
                string query = @"
                INSERT INTO dbo.Users
                (Name, Address, Phone, CNIC)
                VALUES
                (@Name, @Address, @Phone, @CNIC)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", data.name);
                cmd.Parameters.AddWithValue("@Address", data.address);
                cmd.Parameters.AddWithValue("@Phone", data.phone);
                cmd.Parameters.AddWithValue("@CNIC", data.cnic);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // SHOW ALL USERS / READ USER LIST
        public List<USERMODEL> ReadAllUsers()
        {
            List<USERMODEL> all = new List<USERMODEL>();

            using (SqlConnection con = new SqlConnection(DBConnection))
            {
                string query = "SELECT * FROM dbo.Users";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    USERMODEL user = new USERMODEL(
                        reader["Name"].ToString(),
                        reader["Address"].ToString(),
                        reader["Phone"].ToString(),
                        reader["CNIC"].ToString()
                    );

                    all.Add(user);
                }

                reader.Close();
            }

            return all;
        }

        // UPDATE USER
        public void UpdateUser(USERMODEL data)
        {
            using (SqlConnection con = new SqlConnection(DBConnection))
            {
                string query = @"
                UPDATE dbo.Users
                SET
                    Name = @Name,
                    Address = @Address,
                    Phone = @Phone
                WHERE CNIC = @CNIC";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", data.name);
                cmd.Parameters.AddWithValue("@Address", data.address);
                cmd.Parameters.AddWithValue("@Phone", data.phone);
                cmd.Parameters.AddWithValue("@CNIC", data.cnic);

                con.Open();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new Exception("User not found!");
                }
            }
        }
    }
}