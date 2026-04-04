using Microsoft.EntityFrameworkCore;
using PlanMyTrip.Models;

namespace PlanMyTrip.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Trip> Trips { get; set; }
    }
}