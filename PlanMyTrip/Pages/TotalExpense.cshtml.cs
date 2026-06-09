using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class TotalExpenseModel : PageModel
    {
        private readonly ITripRepository _tripRepository;
        private readonly IExpenseRepository _expenseRepository;

        public List<Trip> Trips { get; set; } = new();
        public Dictionary<int, List<Expense>> ExpensesByTrip { get; set; } = new();
        public decimal TotalExpenseCost { get; set; }
        public int TotalExpenseCount { get; set; }
        public Dictionary<string, decimal> ExpensesByCategory { get; set; } = new();

        public TotalExpenseModel(ITripRepository tripRepository, IExpenseRepository expenseRepository)
        {
            _tripRepository = tripRepository;
            _expenseRepository = expenseRepository;
        }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            Trips = _tripRepository.GetAllByUserId(userId.Value);

            foreach (var trip in Trips)
            {
                ExpensesByTrip[trip.Id] = _expenseRepository.GetByTripId(trip.Id).ToList();
            }

            var allExpenses = ExpensesByTrip.Values.SelectMany(e => e).ToList();

            TotalExpenseCount = allExpenses.Count;
            TotalExpenseCost = allExpenses.Sum(e => e.Amount);

            ExpensesByCategory = allExpenses
                .GroupBy(e => e.Category.ToString())
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

            return Page();
        }
    }
}