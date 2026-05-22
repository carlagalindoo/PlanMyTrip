using PlanMyTrip.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace PlanMyTrip.Domain.Models
{
    public class Expense : TripItem
    {
       
        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
        public Category Category { get; set; }
        public string Description { get; set; }

        public Expense(int id, decimal amount, DateOnly date, Category category, string description) 
        {
            this.Id = id;
        
            this.Amount = amount;
            this.Date = date;
            this.Description = description;
            this.Category = category;
        }// constructor to initialize the properties of the Expense class, we dont include tripid because it will be set when we add the expense to a trip
  

        public override decimal GetCost()
        {
            return Amount;
        }
    }
    public enum Category
    {
        Food,
        Accommodation,
        Other,
        Transportation,

    }

 
  
   
}
