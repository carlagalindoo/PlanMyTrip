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

        [BindProperty] public int EditId { get; set; }
        [BindProperty] public string EditDescription { get; set; } = "";
        [BindProperty] public decimal EditAmount { get; set; }
        [BindProperty] public DateTime EditDate { get; set; }
        [BindProperty] public Category EditCategory { get; set; }
        [BindProperty] public int EditTripId { get; set; }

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

            LoadData(userId.Value);
            return Page();
        }

        public IActionResult OnPostDelete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            _expenseRepository.Delete(id);
            return RedirectToPage();
        }

        public IActionResult OnPostEditExpense()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            var expense = new Expense(EditId, EditAmount, DateOnly.FromDateTime(EditDate), EditCategory, EditDescription);
            expense.TripId = EditTripId;
            _expenseRepository.Update(expense);
            return RedirectToPage();
        }

        private void LoadData(int userId)
        {
            Trips = _tripRepository.GetAllByUserId(userId);
            foreach (var trip in Trips)
                ExpensesByTrip[trip.Id] = _expenseRepository.GetByTripId(trip.Id).ToList();

            var allExpenses = ExpensesByTrip.Values.SelectMany(e => e).ToList();
            TotalExpenseCount = allExpenses.Count;
            TotalExpenseCost = allExpenses.Sum(e => e.Amount);
            ExpensesByCategory = allExpenses
                .GroupBy(e => e.Category.ToString())
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
        }
    }
}