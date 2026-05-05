 
using PlanMyTrip.Domain.Models;
using PlanMyTrip.Domain.Interfaces;

namespace PlanMyTrip.DAL.Repositories
    
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly string _connectionString;
        public ExpenseRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public IEnumerable<Expense> GetByTripId(int tripId)
        {
            // Implementation for fetching expenses by tripId
            throw new NotImplementedException();
        }

        public void Add(Expense expense)
        {
            // Implementation for adding a new expense
            throw new NotImplementedException();
        }
        public void Update(Expense expense) 
        {
            throw new NotImplementedException();
         }
        public void Delete(Expense expense)
        {
            throw new NotImplementedException();
        }
    }
}
