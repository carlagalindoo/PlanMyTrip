using Microsoft.Data.SqlClient;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;



namespace PlanMyTrip.DAL.Repositories

{
    public class FlightRepository : IFlightRepository
    {
        private readonly string _connectionString;
        public FlightRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(Flight flight)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("INSERT INTO Flight (trip_id, flight_number, origin, destination, date, price) VALUES (@trip_id, @flight_number, @origin, @destination, @date, @price)", connection);
                command.Parameters.AddWithValue("@trip_id", flight.TripId);
                command.Parameters.AddWithValue("@flight_number", flight.FlightNumber);
                command.Parameters.AddWithValue("@origin", flight.Origin);
                command.Parameters.AddWithValue("@destination", flight.Destination);
                command.Parameters.AddWithValue("@date", flight.Date);
                command.Parameters.AddWithValue("@price", flight.Price);
                command.ExecuteNonQuery();

            
        }

        public void Delete(int id)
        {

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM Flight WHERE Id = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            
        }

        public List<Flight> GetByTripId(int tripId)
        {
            var list = new List<Flight>();
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT id, trip_id, flight_number, origin, destination, date, price FROM Flight WHERE Trip_id = @trip_id", connection);
            command.Parameters.AddWithValue("@trip_id", tripId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = (int)reader["id"];
                var flightNumber = (string)reader["flight_number"];
                var origin = (string)reader["origin"];
                var destination = (string)reader["destination"];
                var date = (DateTime)reader["date"];
                var price = (decimal)reader["price"];
                var flight = new Flight(id,flightNumber, origin, destination, date, price);
                flight.TripId = (int)reader["Trip_Id"];
                list.Add(flight);
            }
                return list;
        }

        public void Update(Flight flight)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("UPDATE Flight SET trip_id = @trip_id, flight_number = @flight_number, origin = @origin, destination = @destination, date = @date, price = @price WHERE id = @id", connection);
            command.Parameters.AddWithValue("@trip_id", flight.TripId);
            command.Parameters.AddWithValue("@id", flight.Id);
            command.Parameters.AddWithValue("@flight_number", flight.FlightNumber);
            command.Parameters.AddWithValue("@origin", flight.Origin);
            command.Parameters.AddWithValue("@destination", flight.Destination);
            command.Parameters.AddWithValue("@date", flight.Date);
            command.Parameters.AddWithValue("@price", flight.Price);
            command.ExecuteNonQuery();
        }
    }
}
