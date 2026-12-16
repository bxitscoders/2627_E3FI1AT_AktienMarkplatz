using System.Globalization;
using AktienMarkplatz.API;
using AktienMarkplatz.API.Finnhub;
using AktienMarkplatz.API.Massive;
using AktienMarkplatz.Data;
using AktienMarkplatz.Models;
using AktienMarkplatz.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using IdentitaetsSeeder = AktienMarkplatz.Classes.IdentitaetsSeeder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRazorPages();

builder.Services.AddDbContext<ApplicationDbContext>(options =>

    options.UseSqlite(builder.Configuration.GetConnectionString("AktienMarkplatzDB")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>

{

    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(45);
    options.User.RequireUniqueEmail = true;

})
    .AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Ohne Login auf eine [Authorize]-Seite -> auf die Identity-Login-Seite umleiten.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddSingleton<IEmailSender, EmailSender>();

// Interface -> Klasse: Die Seiten bekommen ueber den Konstruktor nur das Interface.
// Soll eine andere API genutzt werden, wird nur diese Zeile geaendert.
builder.Services.AddScoped<IAktienDatenService, FinnhubVerbindung>();
builder.Services.AddScoped<IMarktDatenService, MassiveVerbindung>();
builder.Services.AddScoped<IDepotService, DepotService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{ 
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var user in userManager.Users.ToList())
    {
        var roles = await userManager.GetRolesAsync(user);
        if (roles.Count == 0)
        {
            await userManager.AddToRoleAsync(user, "User");
        }
    }
    var email = builder.Configuration["AdminSettings:Email"];
    var password = builder.Configuration["AdminSettings:InitialPassword"];
    if(!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password) && (await roleManager.RoleExistsAsync("Admin")))
    {
        var admin1 = await userManager.FindByEmailAsync(email);
        if(admin1 == null)
        {
             admin1 = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin1, password);
            if (!result.Succeeded) 
                return;
        }
        await userManager.AddToRoleAsync(admin1, "Admin");
    }
    await IdentitaetsSeeder.SeedRolesAsync(scope.ServiceProvider);
}
// Configure the HTTP request pipeline.

if (!app.Environment.IsDevelopment())

{

    app.UseExceptionHandler("/Error");

    app.UseHsts();

}

// Feste deutsche Kultur, damit "10,50" auf jedem Rechner als 10,50 ankommt.
// Waehrung ist ueberall Dollar ($), weil die Kurse von der API in Dollar kommen.
var deutsch = new CultureInfo("de-DE");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(deutsch),
    SupportedCultures = new[] { deutsch },
    SupportedUICultures = new[] { deutsch }
});

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages()

   .WithStaticAssets();

app.MapGet("/", context =>
{
    context.Response.Redirect("/Identity/Account/Login?returnUrl=/Aktienmarkt");
    return Task.CompletedTask;
});

app.Run();
