using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PlanMyTrip.Pages
{
    public class LogOutModel : PageModel
    {
        public IActionResult OnGet()
        {
            return RedirectToPage("/LogIn");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync("Cookies");
            return RedirectToPage("/LogIn");
        }
    }
}