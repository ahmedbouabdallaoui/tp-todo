using Microsoft.AspNetCore.Http;

namespace TODO_Correction.Services
{
    public class CookieThemeService : IThemeService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string ThemeCookieName = "dark_mode";

        public CookieThemeService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsDarkMode
        {
            get
            {
                var themeCookie = _httpContextAccessor.HttpContext.Request.Cookies[ThemeCookieName];
                return themeCookie == "true";
            }
        }

        public void ToggleTheme()
        {
            SetDarkMode(!IsDarkMode);
        }

        public void SetDarkMode(bool isDark)
        {
            _httpContextAccessor.HttpContext.Response.Cookies.Append(
                ThemeCookieName,
                isDark.ToString().ToLower(),
                new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    SameSite = SameSiteMode.Lax
                }
            );
        }
    }
}