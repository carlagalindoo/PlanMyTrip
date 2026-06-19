using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;

namespace PlanMyTrip.Pages
{
    public class TotalDestinationModel : PageModel
    {
        private readonly ITripRepository _tripRepository;
        private readonly IDestinationRepository _destinationRepository;
        private readonly IActivityRepository _activityRepository;

        public List<Trip> Trips { get; set; } = new();
        public Dictionary<int, List<destination>> DestinationsByTrip { get; set; } = new();
        public Dictionary<int, List<Activity>> ActivitiesByDestination { get; set; } = new();

        // Destination edit
        [BindProperty] public int EditDestId { get; set; }
        [BindProperty] public string EditDestName { get; set; } = "";
        [BindProperty] public string EditDestCountry { get; set; } = "";
        [BindProperty] public DateTime EditDestArrival { get; set; }
        [BindProperty] public DateTime EditDestDeparture { get; set; }
        [BindProperty] public int EditDestTripId { get; set; }

        // Activity edit
        [BindProperty] public int EditActId { get; set; }
        [BindProperty] public string EditActName { get; set; } = "";
        [BindProperty] public string EditActPlace { get; set; } = "";
        [BindProperty] public string EditActNotes { get; set; } = "";
        [BindProperty] public decimal EditActPrice { get; set; }
        [BindProperty] public DateTime EditActDate { get; set; }
        [BindProperty] public TimeOnly EditActTime { get; set; }
        [BindProperty] public int EditActDestinationId { get; set; }

        public TotalDestinationModel(ITripRepository tripRepository, IDestinationRepository destinationRepository, IActivityRepository activityRepository)
        {
            _tripRepository = tripRepository;
            _destinationRepository = destinationRepository;
            _activityRepository = activityRepository;
        }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToPage("/LogIn");

            LoadData(userId.Value);
            return Page();
        }

        public IActionResult OnPostDeleteDestination(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/LogIn");

            _destinationRepository.Delete(id);
            return RedirectToPage();
        }

        public IActionResult OnPostEditDestination()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/LogIn");

            var dest = new destination(EditDestId, EditDestTripId, EditDestName, EditDestCountry,
                DateOnly.FromDateTime(EditDestArrival), DateOnly.FromDateTime(EditDestDeparture));
            _destinationRepository.Update(dest);
            return RedirectToPage();
        }

        public IActionResult OnPostDeleteActivity(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/LogIn");

            _activityRepository.Delete(id);
            return RedirectToPage();
        }

        public IActionResult OnPostEditActivity()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/LogIn");

            var activity = new Activity
            {
                Id = EditActId,
                DestinationId = EditActDestinationId,
                Name = EditActName,
                Place = EditActPlace,
                Notes = EditActNotes,
                Price = EditActPrice,
                Date = EditActDate,
                Time = EditActTime
            };
            _activityRepository.Update(activity);
            return RedirectToPage();
        }

        private void LoadData(int userId)
        {
            Trips = _tripRepository.GetAllByUserId(userId);
            foreach (var trip in Trips)
            {
                var destinations = _destinationRepository.GetByTripId(trip.Id);
                DestinationsByTrip[trip.Id] = destinations;
                foreach (var dest in destinations)
                    ActivitiesByDestination[dest.Id] = _activityRepository.GetByDestinationId(dest.Id);
            }
        }
    }
}