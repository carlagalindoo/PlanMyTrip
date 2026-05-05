using System.ComponentModel.DataAnnotations;

namespace PlanMyTrip.Domain.Models
{
    public class Destination 
    {
        public int Id { get; private set; }
        public int TripId { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        public string Country { get; set; }
        public DateOnly ArrivalDate { get; set; }
        public DateOnly DepartureDate { get; set; }

    }
}
