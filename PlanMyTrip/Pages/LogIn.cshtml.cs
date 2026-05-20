using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.Domain.Interfaces;

namespace PlanMyTrip.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IUserRepository _userRepository;

        public LoginModel(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            var user = _userRepository.GetByEmail(Email);

            if (user == null)
            {
                return Content("USER NOT FOUND");
            }

            HttpContext.Session.SetInt32("UserId", user.Id);

            return RedirectToPage("/Index");

        }
    }
}