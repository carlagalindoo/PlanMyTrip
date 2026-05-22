using System.ComponentModel.DataAnnotations;

namespace PlanMyTrip.Domain.Models
{
    public class Activity
    {
        public int Id { get;  set; }
        public int DestinationId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Notes { get; set; }
        public DateTime Date { get; set; }
        public TimeOnly Time { get; set; }
        [Required]
        public string Place { get; set; }
        public decimal Price { get; set; }

    }
}
