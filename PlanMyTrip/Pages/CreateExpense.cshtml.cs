using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class CreateExpenseModel : PageModel
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ITripRepository _tripRepository;

        public List<Trip> Trips { get; set; } = new();

        [BindProperty] public int TripId { get; set; }
        [BindProperty] public string Description { get; set; } = "";
        [BindProperty] public decimal Amount { get; set; }
        [BindProperty] public DateTime Date { get; set; }
        [BindProperty] public Category Category { get; set; }

        public CreateExpenseModel(IExpenseRepository expenseRepository, ITripRepository tripRepository)
        {
            _expenseRepository = expenseRepository;
            _tripRepository = tripRepository;
        }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            Trips = _tripRepository.GetAllByUserId(userId.Value);
            Date = DateTime.Today;
            return Page();
        }

        public IActionResult OnPost()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            var trip = _tripRepository.GetById(TripId);
            if (trip == null)
                return RedirectToPage("/TotalExpense");

            DateOnly expenseDate = DateOnly.FromDateTime(Date);
            if (expenseDate < trip.StartDate || expenseDate > trip.EndDate)
            {
                TempData["DateError"] = $"Date must be between {trip.StartDate:dd MMM yyyy} and {trip.EndDate:dd MMM yyyy}.";
                return RedirectToPage();
            }

            var expense = new Expense(0, Amount, DateOnly.FromDateTime(Date), Category, Description);
            expense.TripId = TripId;
            _expenseRepository.Add(expense);

            return RedirectToPage("/TotalExpense");
        }

    }
  }
