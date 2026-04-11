using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.BLL.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void Register(string name, string email, string password)
        {
            var existingUser = _userRepository.GetByEmail(email);// Check if email is already registered
            if (existingUser != null)
            {
                throw new ArgumentException("Email already registered");
            }
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);// Hash the password
            var user = new User(name, email, passwordHash);// Create a new user object
            _userRepository.Add(user);// Save the user to the database
        }

        public User? Login(string email, string password)
        {
            var ExistingUser = _userRepository.GetByEmail(email);// Retrieve the user by email
            if (ExistingUser == null)
            {
                return null;
                throw new ArgumentException("Invalid email or password");
            }

            if (!BCrypt.Net.BCrypt.Verify(password, ExistingUser.PasswordHash)) // Verify the password, if it doesn't match, return null
            {
                return null;
            }
            return ExistingUser; //Return the user object if the password matches with the stored hash
        }
    }
}
