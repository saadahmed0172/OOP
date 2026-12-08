using Microsoft.Data.SqlClient;
using OOP_PROJECT.ADMIN;
using OOP_PROJECT.COMMON;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_PROJECT.TRAIN
{
    internal class TrainRepository
    {
        string DBConnection =
            "Server=DESKTOP-I1LU93L;Database=saad;Integrated Security=True;TrustServerCertificate=True;";

        // ADD TRAIN
        public void AddTrain(TrainModel data)
        {
            using (SqlConnection con = new SqlConnection(DBConnection))
            {
                string query = @"INSERT INTO dbo.Trains
                (Name, Starting, Ending, Seats, Fare)
                VALUES
                (@Name, @Starting, @Ending, @Seats, @Fare)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", data.trainName);
                cmd.Parameters.AddWithValue("@Starting", data.startingTerminal);
                cmd.Parameters.AddWithValue("@Ending", data.destinationterminal);
                cmd.Parameters.AddWithValue("@Seats", data.seats);
                cmd.Parameters.AddWithValue("@Fare", data.fare);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE / REMOVE TRAIN
        public void DeleteTrain(string name)
        {
            using (SqlConnection con = new SqlConnection(DBConnection))
            {
                string query = "DELETE FROM dbo.Trains WHERE Name = @TrainId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TrainId", name);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // UPDATE TRAIN
        public void UpdateTrain(TrainModel data)
        {
            using (SqlConnection con = new SqlConnection(DBConnection))
            {
                string query = @"UPDATE dbo.Trains SET
                Name = @Name,
                Starting = @Starting,
                Ending = @Ending,
                Seats = @Seats,
                Fare = @Fare
                WHERE Name = @Name";

                SqlCommand cmd = new SqlCommand(query, con);

                
                cmd.Parameters.AddWithValue("@Name", data.trainName);
                cmd.Parameters.AddWithValue("@Starting", data.startingTerminal);
                cmd.Parameters.AddWithValue("@Ending", data.destinationterminal);
                cmd.Parameters.AddWithValue("@Seats", data.seats);
                cmd.Parameters.AddWithValue("@Fare", data.fare);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        
        // GET ALL TRAINS / LIST
        public List<TrainModel> GetAllTrains()
        {
            List<TrainModel> all = new List<TrainModel>();

            using (SqlConnection con = new SqlConnection(DBConnection))
            {
                string query = "SELECT * FROM dbo.Trains";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    TrainModel train = new TrainModel(
                        reader["Name"].ToString(),
                        reader["Starting"].ToString(),
                        reader["Ending"].ToString(),
                        Convert.ToInt32(reader["Seats"]),
                        Convert.ToInt32(reader["Fare"])
                    );

                    

                    all.Add(train);
                }
            }

            return all;
        }
    }
}



