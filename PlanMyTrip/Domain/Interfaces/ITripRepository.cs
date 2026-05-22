using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Domain.Interfaces
{
    public interface ITripRepository
    {
        Trip? GetById(int id);
        void Add (Trip trip);
        void Update (Trip trip);
        void Delete (int id);
        List<Trip> GetAllByUserId(int userId);

    }
}
