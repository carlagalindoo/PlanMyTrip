using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models; 
using System.Linq;


namespace PlanMyTrip.BLL.Services
{
    public class ExpenseService
    {
        private readonly IExpenseRepository _expenseRepository; 
        public ExpenseService(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }           
         
        public decimal GetTotalByCategory(int tripId, Category category)
        {
            var expenses = _expenseRepository.GetByTripId(tripId);
            return expenses.Where(e => e.Category == category).Sum(e => e.Amount);
        }





    }
}
