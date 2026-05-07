using System.ComponentModel.DataAnnotations;
using System.Linq;
namespace PlanMyTrip.Domain.Models
{
    public class Trip
    {
        [Required] 
        private DateOnly _endDate;
        private decimal _budget;

        public int Id { get; private set; }
        public int UserId { get; set; }

        [Required]
        public string? Title { get; set; }


        [Required]
        public DateOnly StartDate { get; set; }
        public List<TripItem> Items { get; set; } = new List<TripItem>();
        public DateOnly EndDate
        {
            get { return _endDate; }
            set
            {
                if (value < StartDate)
                {
                    throw new ArgumentException("End date cannot be earlier than start date.");
                }
                _endDate = value;
            }
        }

        public decimal Budget
        {
            get { return _budget; }
            set
            {
                if (value < 0) throw new ArgumentException("Budget cannot be negative");
                _budget = value;
            }
        }
        public decimal GetTotalSpent()
        {
           
            return Items.Sum(item => item.GetCost());
        }

        public Trip(int id, int userId, string title, DateOnly startDate, DateOnly endDate, decimal budget)
        {
            Id = id;
            UserId = userId;
            Title = title;
            StartDate = startDate;
            EndDate = endDate;
            Budget = budget;
        }
    }
}