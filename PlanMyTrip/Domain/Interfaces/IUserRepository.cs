using PlanMyTrip.Domain.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;

namespace PlanMyTrip.Domain.Interfaces
{
    public interface IUserRepository
    {
        User? GetByEmail(string email);
        
        void Add (User user); 
    }
}
