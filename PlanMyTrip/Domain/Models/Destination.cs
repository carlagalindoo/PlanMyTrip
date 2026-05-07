using System.ComponentModel.DataAnnotations;
using PlanMyTrip.Domain.Interfaces;

namespace PlanMyTrip.Domain.Models
{
    public class Destination : TripItem
    {
        public int Id { get; private set; }
        public int TripId { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string Country { get; set; }
        public DateOnly ArrivalDate { get; set; }
        public DateOnly DepartureDate { get; set; }
        public override decimal GetCost()
        {
            return 0; // Destinations themselves don't have a cost, but this method is required by the ITripItem interface
        }



    }
}
