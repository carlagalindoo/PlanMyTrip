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

        [BindProperty] public int EditId { get; set; }
        [BindProperty] public int EditTripId { get; set; }
        [BindProperty] public string EditFlightNumber { get; set; } = "";
        [BindProperty] public string EditOrigin { get; set; } = "";
        [BindProperty] public string EditDestination { get; set; } = "";
        [BindProperty] public DateTime EditDate { get; set; }
        [BindProperty] public decimal EditPrice { get; set; }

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

            LoadData(userId.Value);
            return Page();
        }

        public IActionResult OnPostDelete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            _flightRepository.Delete(id);
            return RedirectToPage();
        }

        public IActionResult OnPostEdit()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            var flight = new Flight(EditId, EditTripId, EditFlightNumber, EditOrigin, EditDestination, EditDate, EditPrice);
            _flightRepository.Update(flight);
            TempData["SuccessMessage"] = "Flight updated successfully.";
            return RedirectToPage();
        }
        private void LoadData(int userId)
        {
            Trips = _tripRepository.GetAllByUserId(userId);
            foreach (var trip in Trips)
                FlightsByTrip[trip.Id] = _flightRepository.GetByTripId(trip.Id).ToList();

            var allFlights = FlightsByTrip.Values.SelectMany(f => f).ToList();
            TotalFlightCount = allFlights.Count;
            TotalFlightCost = allFlights.Sum(f => f.Price);
            AvgFlightCost = TotalFlightCount > 0 ? TotalFlightCost / TotalFlightCount : 0;
        }
    }
}