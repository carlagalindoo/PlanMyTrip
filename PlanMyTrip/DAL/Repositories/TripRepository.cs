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
            using var command = new SqlCommand("SELECT Id, UserId, Title, StartDate, EndDate, Budget  FROM Trip WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id); //Fill the id parameter with the id value
            using var reader = command.ExecuteReader();// Execute the command and get a reader to read the results
            if (reader.Read())
            {
                var userId = (int)reader["UserId"];
                var title = reader["Title"].ToString();
                var startDate = DateOnly.FromDateTime((DateTime)reader["StartDate"]);
                var endDate = DateOnly.FromDateTime((DateTime)reader["EndDate"]);
                var budget = (decimal)reader["Budget"];
                return new Trip (id, userId, title, startDate, endDate, budget);

            }
            return null;

        }
    
       public void Add(Trip trip)
        { 
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("INSERT INTO Trip (UserId, Title, StartDate, EndDate, Budget) VALUES (@userId, @title, @startDate, @endDate, @budget)", connection);
            command.Parameters.AddWithValue("@userId", trip.UserId);
            command.Parameters.AddWithValue("@title", trip.Title);
            command.Parameters.AddWithValue("@startDate", trip.StartDate);
            command.Parameters.AddWithValue("@endDate", trip.EndDate);
            command.Parameters.AddWithValue("@budget", trip.Budget);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)

        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM Trip WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();

        }

        public void Update(Trip trip)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("UPDATE Trip SET UserId = @userId, Title = @title, StartDate = @startDate, EndDate = @endDate, Budget = @budget WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@userId", trip.UserId);
            command.Parameters.AddWithValue("@title", trip.Title);
            command.Parameters.AddWithValue("@startDate", trip.StartDate);
            command.Parameters.AddWithValue("@endDate", trip.EndDate);
            command.Parameters.AddWithValue("@budget", trip.Budget);
            command.Parameters.AddWithValue("@id", trip.Id);
            command.ExecuteNonQuery();
        }


    } 
}
