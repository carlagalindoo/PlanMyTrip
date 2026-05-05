using System.ComponentModel.DataAnnotations;

namespace PlanMyTrip.Domain.Models
{
    public class Flight 
    {
        public int Id { get; private set; }
        public int TripId { get; set; }
        public string FlightNumber { get; set; }
        [Required]
        public string Origin { get; set; }
        [Required]
        public string Destination { get; set; }
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
    }
}
