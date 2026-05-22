using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Models;
using PlanMyTrip.Domain.Interfaces;

namespace PlanMyTrip.Pages
{
    public class CreateTripModel : PageModel
    {
        private readonly ITripRepository _tripRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IFlightRepository _flightRepository;

        [BindProperty]
        public Trip trip { get; set; }
        
    
        [BindProperty]
        public string Title { get; set; }

        [BindProperty]
        public DateTime StartDate { get; set; }

        
        [BindProperty]
        public DateTime? EndDate { get; set; }

        [BindProperty]
        public decimal? Budget { get; set; }

        public CreateTripModel(ITripRepository tripRepository, IExpenseRepository expenseRepository, IFlightRepository flightRepository)
        {
            _tripRepository = tripRepository;
            _expenseRepository = expenseRepository;
            _flightRepository = flightRepository;
        }

        public IActionResult OnPost()
        {
            trip.UserId = HttpContext.Session.GetInt32("UserId").Value;

            _tripRepository.Add(trip);

            return RedirectToPage("/Index");
        }
        public void OnGet()
        {
        }
    }
}
