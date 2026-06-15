using Microsoft.Data.SqlClient;
using PlanMyTrip.Domain.Models;
using PlanMyTrip.Domain.Interfaces; 

namespace PlanMyTrip.DAL.Repositories
{
    public class TripRepository : ITripRepository

    {
       
        
        private readonly string _connectionString;
        public TripRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public Trip? GetById(int id) // System looks for the trip, if the trip is found, it returns a Trip object. if not, it returns null.
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT id, user_id , title, start_date, end_date, budget  FROM Trip WHERE id = @id", connection);
            command.Parameters.AddWithValue("@id", id); //Fill the id parameter with the id value 
            using var reader = command.ExecuteReader();// Execute the command and get a reader to read the results
            while (reader.Read()) //use while and not if because we want to read all the results, if we put if , it will only read the first result
            {
                var userId = (int)reader["user_id"];
                var title = reader["title"].ToString();
                var startDate = DateOnly.FromDateTime((DateTime)reader["start_date"]);
                var endDate = DateOnly.FromDateTime((DateTime)reader["end_date"]);
                var budget = (decimal)reader["budget"];
                return new Trip (id, userId, title, startDate, endDate, budget);

            }
            return null;

        }
    
       public void Add(Trip trip)
        { 
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("INSERT INTO Trip (user_id, title, start_date, end_date, budget) VALUES (@user_id, @title, @start_date, @end_date, @budget)", connection);
            command.Parameters.AddWithValue("@user_id", trip.UserId);
            
            command.Parameters.AddWithValue("@title", trip.Title);
            command.Parameters.AddWithValue("@start_date", trip.StartDate);
            command.Parameters.AddWithValue("@end_date", trip.EndDate);
            command.Parameters.AddWithValue("@budget", trip.Budget);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)

        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM Trip WHERE id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();

        }

        public void Update(Trip trip)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("UPDATE Trip SET user_id = @user_id, title = @title, start_date = @start_date, end_date = @end_date, budget = @budget WHERE id = @id", connection);
            command.Parameters.AddWithValue("@user_id", trip.UserId);
            command.Parameters.AddWithValue("@id", trip.Id);
            command.Parameters.AddWithValue("@title", trip.Title);
            command.Parameters.AddWithValue("@start_date", trip.StartDate);
            command.Parameters.AddWithValue("@end_date", trip.EndDate);
            command.Parameters.AddWithValue("@budget", trip.Budget);
            command.ExecuteNonQuery();
        }


        public List<Trip> GetAllByUserId(int userId)
        {
            var trips = new List<Trip>();
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT id , user_id, title, start_date, end_date, budget FROM Trip WHERE user_id = @user_id", connection);
            command.Parameters.AddWithValue("@user_id", userId);
            using var reader = command.ExecuteReader();
            while (reader.Read()) //while because they are multiple trips
            {
                var id = (int)reader["id"];
                var title = reader["title"].ToString();
                var startDate = DateOnly.FromDateTime((DateTime)reader["start_date"]);
                var endDate = DateOnly.FromDateTime((DateTime)reader["end_date"]);
                var budget = (decimal)reader["budget"];
                trips.Add(new Trip(id, userId, title, startDate, endDate, budget));
            }
            return trips;
        }


        }
    }
