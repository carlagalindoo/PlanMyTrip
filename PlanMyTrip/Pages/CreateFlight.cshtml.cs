using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class CreateFlightModel : PageModel
    {
        private readonly IFlightRepository _flightRepository;
        private readonly ITripRepository _tripRepository;

        public List<Trip> Trips { get; set; } = new();

        [BindProperty] public int TripId { get; set; }
        [BindProperty] public string FlightNumber { get; set; } = "";
        [BindProperty] public string Origin { get; set; } = "";
        [BindProperty] public string Destination { get; set; } = "";
        [BindProperty] public DateTime Date { get; set; }
        [BindProperty] public decimal Price { get; set; }

        public CreateFlightModel(IFlightRepository flightRepository, ITripRepository tripRepository)
        {
            _flightRepository = flightRepository;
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

            // Validate the trip exists
            var trip = _tripRepository.GetById(TripId);
            if (trip == null)
            {
                ModelState.AddModelError("", "The selected trip does not exist.");
                Trips = _tripRepository.GetAllByUserId(userId.Value);
                Date = DateTime.Today;
                return Page();
            }

            // Validate the trip belongs to the current user
            if (trip.UserId != userId)
            {
                ModelState.AddModelError("", "You cannot add flights to trips that don't belong to you.");
                Trips = _tripRepository.GetAllByUserId(userId.Value);
                Date = DateTime.Today;
                return Page();
            }

            var flight = new Flight(0, TripId, FlightNumber, Origin, Destination, Date, Price);
            _flightRepository.Add(flight);

            return RedirectToPage("/TotalFlight");
        }
    }
}