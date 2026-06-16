using System.ComponentModel.DataAnnotations;
using PlanMyTrip.Domain.Interfaces;

namespace PlanMyTrip.Domain.Models
{
    public class Flight : TripItem
    {
        public string FlightNumber { get; set; }
        [Required]
        public string Origin { get; set; }
        [Required]
        public string Destination { get; set; }
        public DateTime Date { get; set; }
        public decimal Price { get; set; }

        public Flight(int id, int tripId, string flightNumber, string origin, string destination, DateTime date, decimal price)
        {
            this.Id = id;
            this.TripId = tripId;
            this.FlightNumber = flightNumber;
            this.Origin = origin;
            this.Destination = destination;
            this.Date = date;
            this.Price = price;
        }

        public override decimal GetCost()
        {
            return Price;
        }
    }
}