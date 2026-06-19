using System.ComponentModel.DataAnnotations;

namespace PlanMyTrip.Domain.Models
{
	public enum Role
	{
		Admin,
		User,
	}

	public class User
	{
		public int Id { get; private set; }

		[Required]
		public string Name { get; private set; }

		[Required]
		[EmailAddress]
		public string Email { get; private set; }
		
		public Role Role { get; private set; }

		[Required]
		public string PasswordHash { get; private set; }

		public List<Trip> Trips { get; private set; } = new List<Trip>();



		public User(int id, string name, string email, string passwordHash)
		{
			Id = id;
			Name = name;
			Email = email;
			Role = Role.User;//Every new user is a regular user by default, if I want to create an Admin, I will do it from my db
			PasswordHash = passwordHash;
		}

        public User(string name, string email, string passwordHash)
        {
            Name = name;
            Email = email;
            Role = Role.User;
            PasswordHash = passwordHash;
        }
    }
}