using Microsoft.Data.SqlClient;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString; //readonly means that the value of this field can only be set in the constructor and cannot be changed afterwards.
        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
       

        public User? GetByEmail(string email) //System looks for the user, if the user is found, it returns a User object; if not, it returns null.   The "?" means that the user object can be nullable.
        {
            
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT id, name, email, role, password_hash FROM [User] WHERE email = @email", connection);
            command.Parameters.AddWithValue("@email", email); //Fill the email parameter with the email value
            using var reader = command.ExecuteReader();// Execute the command and get a reader to read the results
            if (reader.Read())
            {
                var id = (int)reader["id"];
                var name = reader["name"].ToString();
                var password_hash = reader["password_hash"].ToString();
                return new User(id, name, email, password_hash);
            }
            return null; //In this last part system reads the data from the database and if it finds a user with the given email, it creates a new User object and returns it. If no user is found, it returns null.

        }


        public void Add(User user)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("INSERT INTO [User] ( name, email, password_hash, role) VALUES ( @name, @email, @password_hash, @role)", connection);
            
            command.Parameters.AddWithValue("@name", user.Name);
            command.Parameters.AddWithValue("@email", user.Email);
            command.Parameters.AddWithValue("@password_hash", user.PasswordHash);
            command.Parameters.AddWithValue("@role", user.Role);    
            command.ExecuteNonQuery();
        }
    }
}


