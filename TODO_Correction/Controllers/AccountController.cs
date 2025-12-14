using Microsoft.AspNetCore.Mvc;

namespace TODO_Correction.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl ?? "/Todos/Index";
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password, string returnUrl = null)
        {
            // Simple authentication - admin/admin
            if (username == "admin" && password == "admin")
            {
                // Set authentication in SESSION
                HttpContext.Session.SetString("IsAuthenticated", "true");
                HttpContext.Session.SetString("Username", username);

                // Redirect to return URL or default to Todos/Index
                return Redirect(returnUrl ?? "/Todos/Index");
            }

            ViewBag.Error = "Invalid username or password";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAuthenticated");
            HttpContext.Session.Remove("Username");
            return RedirectToAction("Login");
        }
    }
}