using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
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

        [BindProperty] public int EditTripId { get; set; }
        [BindProperty] public string EditTitle { get; set; } = string.Empty;
        [BindProperty] public DateTime EditStartDate { get; set; }
        [BindProperty] public DateTime EditEndDate { get; set; }
        [BindProperty] public decimal EditBudget { get; set; }

        [BindProperty] public int DeleteTripId { get; set; }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            Trips = _tripRepository.GetAllByUserId(userId.Value);
            return Page();
        }

        public IActionResult OnPostEdit()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            var existing = _tripRepository.GetById(EditTripId);
            if (existing == null || existing.UserId != userId.Value)
                return RedirectToPage("/TotalTrip");

            var updated = new Trip(
                id: EditTripId,
                userId: userId.Value,
                title: EditTitle,
                startDate: DateOnly.FromDateTime(EditStartDate),
                endDate: DateOnly.FromDateTime(EditEndDate),
                budget: EditBudget
            );

            _tripRepository.Update(updated);
            return RedirectToPage("/TotalTrip");
        }

        public IActionResult OnPostDelete()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            var trip = _tripRepository.GetById(DeleteTripId);
            if (trip != null && trip.UserId == userId.Value)
                _tripRepository.Delete(DeleteTripId);

            return RedirectToPage("/TotalTrip");
        }
    }
}