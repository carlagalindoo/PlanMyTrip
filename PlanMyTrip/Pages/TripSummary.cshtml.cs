using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class TripSummaryModel : PageModel
    {
        private readonly ITripRepository _tripRepository;
        private readonly IFlightRepository _flightRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IDestinationRepository _destinationRepository;
        private readonly IActivityRepository _activityRepository;

        public Trip Trip { get; set; }
        public List<Flight> Flights { get; set; } = new();
        public List<Expense> Expenses { get; set; } = new();
        public List<destination> Destinations { get; set; } = new();
        public Dictionary<int, List<Activity>> ActivitiesByDestination { get; set; } = new();

        public TripSummaryModel(
            ITripRepository tripRepository,
            IFlightRepository flightRepository,
            IExpenseRepository expenseRepository,
            IDestinationRepository destinationRepository,
            IActivityRepository activityRepository)
        {
            _tripRepository = tripRepository;
            _flightRepository = flightRepository;
            _expenseRepository = expenseRepository;
            _destinationRepository = destinationRepository;
            _activityRepository = activityRepository;
        }

        public IActionResult OnGet(int tripId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/LogIn");

            Trip = _tripRepository.GetById(tripId);
            if (Trip == null || Trip.UserId != userId) return RedirectToPage("/TotalTrip");

            Flights = _flightRepository.GetByTripId(tripId).ToList();
            Expenses = _expenseRepository.GetByTripId(tripId).ToList();
            Destinations = _destinationRepository.GetByTripId(tripId);

            foreach (var dest in Destinations)
            {
                ActivitiesByDestination[dest.Id] = _activityRepository.GetByDestinationId(dest.Id);
            }

            return Page();
        }
    }
}