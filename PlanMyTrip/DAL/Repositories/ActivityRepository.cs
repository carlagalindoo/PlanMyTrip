using Microsoft.Data.SqlClient;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.DAL.Repositories
{
    public class ActivityRepository : IActivityRepository
    {
        private readonly string _connectionString;

        public ActivityRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(Activity activity)
        {
            using var connection = new SqlConnection(_connectionString);

            connection.Open();

            using var command = new SqlCommand(
                @"INSERT INTO Activity
                (destination_id, name, place, price, date, time, notes)
                VALUES
                (@destination_id, @name, @place, @price, @date, @time, @notes)",
                connection);

            command.Parameters.AddWithValue("@destination_id", activity.DestinationId);
            command.Parameters.AddWithValue("@name", activity.Name);
            command.Parameters.AddWithValue("@place", activity.Place);
            command.Parameters.AddWithValue("@price", activity.Price);
            command.Parameters.AddWithValue("@date", activity.Date);
            command.Parameters.AddWithValue("@time", activity.Time);
            command.Parameters.AddWithValue("@notes", activity.Notes);

            command.ExecuteNonQuery();
        }

        public List<Activity> GetByDestinationId(int DestinationId)
        {
            var activities = new List<Activity>();

            using var connection = new SqlConnection(_connectionString);

            connection.Open();

            using var command = new SqlCommand(
                "SELECT * FROM Activity WHERE destination_id = @destination_id",
                connection);

            command.Parameters.AddWithValue("@destination_id", DestinationId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var id = (int)reader["id"];
                var destinationId = (int)reader["destination_id"];
                var name = (string)reader["name"];
                var place = (string)reader["place"];
                var price = (decimal)reader["price"];
                var date = (DateTime)reader["date"];
                var time = TimeOnly.FromTimeSpan((TimeSpan)reader["time"]);
                var notes = (string)reader["notes"];

                var activity = new Activity
                {
                    Id = id,
                    DestinationId = destinationId,
                    Name = name,
                    Place = place,
                    Price = price,
                    Date = date,
                    Time = time,
                    Notes = notes
                };

                activities.Add(activity);
            }

            return activities;
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            connection.Open();

            using var command = new SqlCommand(
                "DELETE FROM Activity WHERE id = @id",
                connection);

            command.Parameters.AddWithValue("@id", id);

            command.ExecuteNonQuery();
        }

        public void Update( Activity activity)
        {
            using var connection = new SqlConnection(_connectionString);

            connection.Open();

            using var command = new SqlCommand(
                @"UPDATE Activity
                SET
                    destination_id = @destination_id,
                    name = @name,
                    place = @place,
                    price = @price,
                    date = @date,
                    time = @time,
                    notes = @notes
                WHERE id = @id",
                connection);
            command.Parameters.AddWithValue("@id", activity.Id);
            command.Parameters.AddWithValue("@destination_id", activity.DestinationId);
            command.Parameters.AddWithValue("@name", activity.Name);
            command.Parameters.AddWithValue("@place", activity.Place);
            command.Parameters.AddWithValue("@price", activity.Price);
            command.Parameters.AddWithValue("@date", activity.Date);
            command.Parameters.AddWithValue("@time", activity.Time);
            command.Parameters.AddWithValue("@notes", activity.Notes);

            command.ExecuteNonQuery();
        }
    }
}