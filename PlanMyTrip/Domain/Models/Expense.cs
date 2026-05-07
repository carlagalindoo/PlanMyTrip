using PlanMyTrip.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace PlanMyTrip.Domain.Models
{
    public class Expense : TripItem
    {
        public int Id { get; private set; }
        public int TripId { get; set; }
        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
        public Category Category { get; set; }

        public override decimal GetCost()
        {
            return Amount;
        }
    }
    public enum Category
    {
        Food,
        Accommodation,
        Activities,
        Transportation,

    }
}
