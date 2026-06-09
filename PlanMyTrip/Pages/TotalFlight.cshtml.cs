using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class TotalFlightModel : PageModel
    {
        private readonly ITripRepository _tripRepository;
        private readonly IFlightRepository _flightRepository;

        public List<Trip> Trips { get; set; } = new();
        public Dictionary<int, List<Flight>> FlightsByTrip { get; set; } = new();
        public decimal TotalFlightCost { get; set; }
        public decimal AvgFlightCost { get; set; }
        public int TotalFlightCount { get; set; }

        public TotalFlightModel(ITripRepository tripRepository, IFlightRepository flightRepository)
        {
            _tripRepository = tripRepository;
            _flightRepository = flightRepository;
        }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            Trips = _tripRepository.GetAllByUserId(userId.Value);

            foreach (var trip in Trips)
            {
                FlightsByTrip[trip.Id] = _flightRepository.GetByTripId(trip.Id).ToList();
            }

            var allFlights = FlightsByTrip.Values.SelectMany(f => f).ToList();

            TotalFlightCount = allFlights.Count;
            TotalFlightCost = allFlights.Sum(f => f.Price);
            AvgFlightCost = TotalFlightCount > 0 ? TotalFlightCost / TotalFlightCount : 0;

            return Page();
        }
    }
}