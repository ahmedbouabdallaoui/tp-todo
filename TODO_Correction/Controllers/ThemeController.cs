using Microsoft.AspNetCore.Mvc;
using TODO_Correction.Services;

namespace TODO_Correction.Controllers
{
    public class ThemeController : Controller
    {
        private readonly IThemeService _themeService;

        public ThemeController(IThemeService themeService)
        {
            _themeService = themeService;
        }

        [HttpPost]
        public IActionResult Toggle()
        {
            _themeService.ToggleTheme();

            // Return to previous page
            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}