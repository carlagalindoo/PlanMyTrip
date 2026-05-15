using PlanMyTrip.Domain.Models;
using PlanMyTrip.Domain.Interfaces;


namespace PlanMyTrip.DAL.Repositories

{
    public class FlightRepository : IFlightRepository
    {
        private readonly string _connectionString;
        public FlightRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

               


    }
}
