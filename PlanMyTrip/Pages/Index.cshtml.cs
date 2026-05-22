using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ITripRepository _tripRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IFlightRepository _flightRepository;

        public List<Trip> Trips { get; set; } = new();

        public Dictionary<int, List<Expense>> ExpensesByTrip { get; set; } = new();//Stores the expenses for each trip
        public Dictionary<int, List<Flight>> FlightsByTrip { get; set; } = new();

        public IndexModel(
            ITripRepository tripRepository,
            IExpenseRepository expenseRepository,
            IFlightRepository flightRepository)
        {
            _tripRepository = tripRepository;
            _expenseRepository = expenseRepository;
            _flightRepository = flightRepository;
        }

        public int FoodTotal { get; set; }
        public int AccommodationTotal { get; set; }
        public int TransportationTotal { get; set; }
        public int OtherTotal { get; set; }


        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToPage("/LogIn");
            }

            Trips = _tripRepository.GetAllByUserId(userId.Value);

            ExpensesByTrip.Clear();
            FlightsByTrip.Clear();

            foreach (var trip in Trips)
            {
                ExpensesByTrip[trip.Id] =
                    _expenseRepository.GetByTripId(trip.Id).ToList();

                FlightsByTrip[trip.Id] =
                    _flightRepository.GetByTripId(trip.Id).ToList();
            }

            var expenses = ExpensesByTrip.Values
                .SelectMany(x => x)
                .ToList();

            FoodTotal = (int)expenses
                .Where(e => e.Category == Category.Food)
                .Sum(e => e.Amount);

            AccommodationTotal = (int)expenses
                .Where(e => e.Category == Category.Accommodation)
                .Sum(e => e.Amount);

            TransportationTotal = (int)expenses
                .Where(e => e.Category == Category.Transportation)
                .Sum(e => e.Amount);

            OtherTotal = (int)expenses
                .Where(e => e.Category == Category.Other)
                .Sum(e => e.Amount);

            return Page();
        }
    }
}