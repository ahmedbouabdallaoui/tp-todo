using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using TODO_Correction.Services;

namespace TODO_Correction.Filters
{
    public class LoggingFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var loggerService = context.HttpContext.RequestServices.GetService<ILoggerService>();

            if (loggerService != null)
            {
                // 1. Date/Heure
                var dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // 2. Login User - FIXED: Check session instead of cookie
                var user = "Anonymous";
                var isAuthenticated = context.HttpContext.Session.GetString("IsAuthenticated");

                if (!string.IsNullOrEmpty(isAuthenticated) && isAuthenticated == "true")
                {
                    user = context.HttpContext.Session.GetString("Username") ?? "AuthenticatedUser";
                }

                // 3. Nom Contrôleur
                var controllerName = context.Controller.GetType().Name.Replace("Controller", "");

                // 4. Nom Action
                var actionName = context.ActionDescriptor.RouteValues["action"];

                // Format: Date/Heure – Login User – Nom Contrôleur – Nom Action
                var logMessage = $"{dateTime} – {user} – {controllerName} – {actionName}";

                // Log to file
                loggerService.Log(logMessage);
            }

            base.OnActionExecuted(context);
        }
    }
}