using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BusinessApp.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        // Prevent registration via GET or POST by returning NotFound or redirecting.
        public IActionResult OnGet() => NotFound();

        public IActionResult OnPost() => NotFound();
    }
}