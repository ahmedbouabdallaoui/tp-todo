using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using TODO_Correction.Services;

namespace TODO_Correction.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var themeService = context.HttpContext.RequestServices.GetService<IThemeService>();

            if (themeService != null && context.Controller is Controller controller)
            {
                controller.ViewData["IsDarkMode"] = themeService.IsDarkMode;
                controller.ViewBag.IsDarkMode = themeService.IsDarkMode;

                context.HttpContext.Items["IsDarkMode"] = themeService.IsDarkMode;
            }

            base.OnActionExecuting(context);
        }
    }
}