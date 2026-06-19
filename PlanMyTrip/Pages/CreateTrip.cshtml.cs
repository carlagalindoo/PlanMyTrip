using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Models;
using PlanMyTrip.Domain.Interfaces;

namespace PlanMyTrip.Pages
{
    public class CreateTripModel : PageModel
    {
        private readonly ITripRepository _tripRepository;

        [BindProperty]
        public string Title { get; set; }

        [BindProperty]
        public DateTime StartDate { get; set; }

        [BindProperty]
        public DateTime EndDate { get; set; }

        [BindProperty]
        public decimal Budget { get; set; }

        public CreateTripModel(ITripRepository tripRepository)
        {
            _tripRepository = tripRepository;
        }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            StartDate = DateTime.Today;
            EndDate = DateTime.Today;
            return Page();
        }

        public IActionResult OnPost()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            var trip = new Trip(
                id: 0,
                userId: userId.Value,
                title: Title,
                startDate: DateOnly.FromDateTime(StartDate),
                endDate: DateOnly.FromDateTime(EndDate),
                budget: Budget
            );

            _tripRepository.Add(trip);

            return RedirectToPage("/TotalTrip");
        }
    }
}