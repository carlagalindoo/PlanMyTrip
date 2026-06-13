using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class CreateActivityModel : PageModel
    {
        private readonly IActivityRepository _activityRepository;

        [BindProperty] public int DestinationId { get; set; }
        [BindProperty] public string Name { get; set; } = "";
        [BindProperty] public string Place { get; set; } = "";
        [BindProperty] public string Notes { get; set; } = "";
        [BindProperty] public decimal Price { get; set; }
        [BindProperty] public DateTime Date { get; set; }
        [BindProperty] public TimeOnly Time { get; set; }

        public CreateActivityModel(IActivityRepository activityRepository)
        {
            _activityRepository = activityRepository;
        }

        public IActionResult OnGet(int destinationId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            DestinationId = destinationId;
            Date = DateTime.Today;
            Time = TimeOnly.FromDateTime(DateTime.Now);
            return Page();
        }

        public IActionResult OnPost()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            var activity = new Activity
            {
                DestinationId = DestinationId,
                Name = Name,
                Place = Place,
                Notes = Notes,
                Price = Price,
                Date = Date,
                Time = Time
            };
            _activityRepository.Add(activity);

            return RedirectToPage("/TotalDestination");
        }
    }
}