using Microsoft.Data.SqlClient;
using PlanMyTrip.Domain.Models;
using PlanMyTrip.Domain.Interfaces;
using System.Reflection.Metadata;

namespace PlanMyTrip.DAL.Repositories
{
    public class Destinationrepository : IDestinationRepository
    {

        private readonly string _connectionString;

        public Destinationrepository(string connectionString)
        {

            _connectionString = connectionString;
        }

        public void Add(destination destination)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using var command = new SqlCommand("INSERT INTO Destination (trip_id, name, country, arrival_date, departure_date) VALUES (@trip_id, @name, @country, @arrival_date, @departure_date)", connection);
                command.Parameters.AddWithValue("@trip_id", destination.TripId);
                command.Parameters.AddWithValue("@name", destination.Name);
                command.Parameters.AddWithValue("@country", destination.Country);
                command.Parameters.AddWithValue("@arrival_date", destination.ArrivalDate.ToDateTime(TimeOnly.MinValue));
                command.Parameters.AddWithValue("@departure_date", destination.DepartureDate.ToDateTime(TimeOnly.MinValue));
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM Destination WHERE Id = @id", connection);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        public List<destination> GetByTripId(int TripId)
        {
            var destinations = new List<destination>();
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT * FROM Destination WHERE trip_id = @trip_id", connection);
            command.Parameters.AddWithValue("@trip_id", TripId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt32(reader.GetOrdinal("id"));
                var tripId = reader.GetInt32(reader.GetOrdinal("trip_id"));
                var name = reader.GetString(reader.GetOrdinal("name"));
                var country = reader.GetString(reader.GetOrdinal("country"));
                var arrivalDate = reader.GetDateTime(reader.GetOrdinal("arrival_date"));
                var departureDate = reader.GetDateTime(reader.GetOrdinal("departure_date"));

                var destination = new destination(id, tripId, name, country, DateOnly.FromDateTime(arrivalDate), DateOnly.FromDateTime(departureDate));

                destinations.Add((destination)destination);

            }

            return destinations;
        }

        public void Update(destination destination)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("UPDATE Destination SET name = @name, country = @country, arrival_date = @arrival_date, departure_date = @departure_date WHERE id = @id", connection);

            //command.Parameters.AddWithValue("@trip_id", destination.TripId);
            command.Parameters.AddWithValue("@id", destination.Id);
            command.Parameters.AddWithValue("@name", destination.Name);
            command.Parameters.AddWithValue("@country", destination.Country);  
            command.Parameters.AddWithValue("@arrival_date", destination.ArrivalDate.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@departure_date", destination.DepartureDate.ToDateTime(TimeOnly.MinValue));
            command.ExecuteNonQuery();
        }
    }
}
