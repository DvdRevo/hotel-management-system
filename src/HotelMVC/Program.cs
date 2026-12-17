using HotelMVC.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Address of HotelAPI. Change it in appsettings.json or with the
// ApiSettings__BaseUrl environment variable (no code changes needed).
var apiBaseUrl = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5190/");

// One configured HttpClient for all controllers (avoids creating a new
// HttpClient per request, which can exhaust sockets under load).
builder.Services.AddHttpClient("HotelApi", client => client.BaseAddress = apiBaseUrl);
builder.Services.AddHttpClient<ExportarService>(client => client.BaseAddress = apiBaseUrl);

// Cookie login: every page requires a signed-in user except the login page.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddControllersWithViews(options =>
{
    var requireLogin = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    options.Filters.Add(new AuthorizeFilter(requireLogin));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
