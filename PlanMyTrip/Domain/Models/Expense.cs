namespace PlanMyTrip.Domain.Models
{
    public class Expense
    {
        public int Id { get; private set; }
        public int TripId { get; set; }
        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
        public Category Category { get; set; }


    }
    public enum Category
    {
        Food,
        Accommodation,
        Activities,
        Transportation,

    }
}
