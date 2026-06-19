using PlanMyTrip.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Xml.Linq;

namespace PlanMyTrip.Domain.Models
{
    public class destination : TripItem
    {
        

        [Required]
        public string Name { get; set; }
        [Required]
        public string Country { get; set; }
        public DateOnly ArrivalDate { get; set; }
        public DateOnly DepartureDate { get; set; }
        public List<Activity> Activities { get; set; } = new();
        public override decimal GetCost()
        {
            return 0; // Destinations themselves don't have a cost, but this method is required by the ITripItem interface
        }

        public destination(int id, int tripId, string name, string country, DateOnly arrival_Date    , DateOnly departure_Date)
        {
            this.Id= id;    
            this.TripId = tripId;
            this.Name = name;
            this.Country = country;
            this.ArrivalDate = arrival_Date;
            this.DepartureDate = departure_Date;

        }

    }
}
