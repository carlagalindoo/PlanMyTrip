using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Domain.Interfaces
{
    public interface IActivityRepository
    {
        void Add(Activity activity);

        void Delete(int id);

        void Update( Activity activity);

        List<Activity> GetByDestinationId(int destinationId);
    }
}