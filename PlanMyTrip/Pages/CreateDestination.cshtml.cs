using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class CreateDestinationModel : PageModel
    {
        private readonly IDestinationRepository _destinationRepository;
        private readonly ITripRepository _tripRepository;

        public List<Trip> Trips { get; set; } = new();

        [BindProperty] public int TripId { get; set; }
        [BindProperty] public string Name { get; set; } = "";
        [BindProperty] public string Country { get; set; } = "";
        [BindProperty] public DateTime ArrivalDate { get; set; }
        [BindProperty] public DateTime DepartureDate { get; set; }

        public CreateDestinationModel(IDestinationRepository destinationRepository, ITripRepository tripRepository)
        {
            _destinationRepository = destinationRepository;
            _tripRepository = tripRepository;
        }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            Trips = _tripRepository.GetAllByUserId(userId.Value);
            ArrivalDate = DateTime.Today;
            DepartureDate = DateTime.Today;
            return Page();
        }

        public IActionResult OnPost()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            var trip = _tripRepository.GetById(TripId);
            if (trip == null)
                return RedirectToPage("/TotalDestination");

            DateOnly arrivalDate = DateOnly.FromDateTime(ArrivalDate);
            DateOnly departureDate = DateOnly.FromDateTime(DepartureDate);

            if (arrivalDate < trip.StartDate || arrivalDate > trip.EndDate)
            {
                TempData["DateError"] = $"Arrival date must be between {trip.StartDate:dd MMM yyyy} and {trip.EndDate:dd MMM yyyy}.";
                return RedirectToPage();
            }

            if (departureDate < trip.StartDate || departureDate > trip.EndDate)
            {
                TempData["DateError"] = $"Departure date must be between {trip.StartDate:dd MMM yyyy} and {trip.EndDate:dd MMM yyyy}.";
                return RedirectToPage();
            }

            if (departureDate < arrivalDate)
            {
                TempData["DateError"] = "Departure date cannot be before arrival date.";
                return RedirectToPage();
            }

            var dest = new destination(0, TripId, Name, Country, arrivalDate, departureDate);
            dest.TripId = TripId;
            _destinationRepository.Add(dest);

            return RedirectToPage("/TotalDestination");
        }
    }
}