using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Domain.Models
    
{
    public abstract class TripItem : ITripItem
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        
        public abstract decimal GetCost();
    }
}
