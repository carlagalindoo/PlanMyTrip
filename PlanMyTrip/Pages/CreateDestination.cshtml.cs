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

            var dest = new destination(0, TripId, Name, Country,
                DateOnly.FromDateTime(ArrivalDate),
                DateOnly.FromDateTime(DepartureDate));
            dest.TripId = TripId;
            _destinationRepository.Add(dest);

            return RedirectToPage("/TotalDestination");
        }
    }
}