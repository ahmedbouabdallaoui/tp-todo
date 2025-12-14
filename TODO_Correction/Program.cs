using TODO_Correction.Filters;
using TODO_Correction.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();
builder.Services.AddSingleton<ILoggerService, FileLoggerService>();
builder.Services.AddScoped<IThemeService, CookieThemeService>();
builder.Services.AddScoped<AuthenticationFilter>();
builder.Services.AddScoped<LoggingFilter>();
builder.Services.AddScoped<ThemeFilter>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SimpleThemeFilter>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// CHANGE THIS: Default to Login page first
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();