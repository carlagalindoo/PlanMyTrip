using PlanMyTrip.Domain.Models;
using System.Collections.Generic;

namespace PlanMyTrip.Domain.Interfaces
{
    public interface IExpenseRepository
    {
        IEnumerable<Expense> GetByTripId(int tripId);
        void Add(Expense expense);
        void Update(Expense expense);
        void Delete(Expense expense);
    }
}
