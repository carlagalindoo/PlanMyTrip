using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanMyTrip.BLL.Services;
using System.ComponentModel.DataAnnotations;

namespace PlanMyTrip.Pages
{
    public class RegisterModel : PageModel
    {

        [BindProperty][Required] public string Name { get; set; } = string.Empty;
        [BindProperty][Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [BindProperty][Required][DataType(DataType.Password)] public string Password { get; set; } = string.Empty;


        private readonly AuthService _authService;
        public RegisterModel(AuthService authService)
        {
            _authService = authService;
        }
        public void OnGet()
        {
            
        }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _authService.Register(Name, Email, Password);
            return RedirectToPage("/Login");
        }
    }
}
