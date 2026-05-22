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
            using var command = new SqlCommand("INSERT INTO Flight (Trip_id, Flight_number, Origin, Destination, Date, Price) VALUES (@trip_id, @FlightNumber, @Origin, @Destination, @Date, @Price)", connection);
                command.Parameters.AddWithValue("@trip_id", flight.TripId);
                command.Parameters.AddWithValue("@Flight_number", flight.FlightNumber);
                command.Parameters.AddWithValue("@Origin", flight.Origin);
                command.Parameters.AddWithValue("@Destination", flight.Destination);
                command.Parameters.AddWithValue("@Date", flight.Date);
                command.Parameters.AddWithValue("@Price", flight.Price);
                command.ExecuteNonQuery();

            
        }

        public void Delete(int id)
        {

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM Flight WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            
        }

        public List<Flight> GetByTripId(int tripId)
        {
            var list = new List<Flight>();
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT Id, Trip_id, Flight_number, Origin, Destination, Date, Price FROM Flight WHERE Trip_id = @trip_id", connection);
            command.Parameters.AddWithValue("@trip_id", tripId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = (int)reader["Id"];
                var flightNumber = (string)reader["Flight_number"];
                var origin = (string)reader["Origin"];
                var destination = (string)reader["Destination"];
                var date = (DateTime)reader["Date"];
                var price = (decimal)reader["Price"];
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
            using var command = new SqlCommand("UPDATE Flight SET Trip_id = @trip_id, Flight_number = @Flight_number, Origin = @Origin, Destination = @Destination, Date = @Date, Price = @Price WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@trip_id", flight.TripId);
            command.Parameters.AddWithValue("@Flight_number", flight.FlightNumber);
            command.Parameters.AddWithValue("@Origin", flight.Origin);
            command.Parameters.AddWithValue("@Destination", flight.Destination);
            command.Parameters.AddWithValue("@Date", flight.Date);
            command.Parameters.AddWithValue("@Price", flight.Price);
            command.ExecuteNonQuery();
        }
    }
}
