using PlanMyTrip.Domain.Models;


namespace PlanMyTrip.Domain.Interfaces
{
    public interface IFlightRepository
    {
        List<Flight> GetByTripId(int tripId);   
            void Add(Flight flight);
            void Update(Flight flight);
            void Delete(int id);

    }
}
