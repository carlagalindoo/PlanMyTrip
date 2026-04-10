using System.ComponentModel.DataAnnotations;

namespace PlanMyTrip.Models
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
	
		public List <Trip> Trips {  get; private set; } = new List<Trip>();

    }
	
	
}