using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Domain.Interfaces
{
    public interface IDestinationRepository
    {
        public void Add(destination destination);
        public void Update( destination destination);
        public void Delete(int id);
        List<destination> GetByTripId(int tripId);
    }
}
