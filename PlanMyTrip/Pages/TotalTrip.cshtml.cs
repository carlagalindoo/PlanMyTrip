using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.DAL.Repositories;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class TotalTripModel : PageModel
    {
        private readonly ITripRepository _tripRepository;

        public TotalTripModel(ITripRepository tripRepository)
        {
            _tripRepository = tripRepository;
        }

        public List<Trip> Trips { get; set; } = new();

        

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            Trips = _tripRepository.GetAllByUserId(userId.Value);
            return Page();
        }
    }
}