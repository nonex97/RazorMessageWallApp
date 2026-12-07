using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorMessageWall.Pages
{
    public class GreetingModel : PageModel
    {
        [BindProperty]
        public string FirstName { get; set; }
        [BindProperty]
        public string LastName { get; set; }
        [BindProperty]
        public string GreetingMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {

            if (string.IsNullOrWhiteSpace(FirstName))
            {
                GreetingMessage = "Please enter a valid first name.";
            }
            else if (string.IsNullOrWhiteSpace(LastName))
            {
                GreetingMessage = "Please enter a valid last name.";
            }
            else
            {
                GreetingMessage = $"Hi {FirstName} {LastName}";
            }

                return Page();
            
        }
    }
}
