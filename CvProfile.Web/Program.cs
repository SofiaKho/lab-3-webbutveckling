using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

using CvProfile.Web.Components;
using CvProfile.Web.Components.Account;
using CvProfile.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// -------------------- SERVICES --------------------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddIdentityCookies();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// -------------------- SEED DATA --------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    db.Database.Migrate();

    if (!db.CvProfiles.Any())
    {
        var cv = new CvProfile.Web.Models.CvProfile
        {
            FullName = "Sofia",
            Title = ".NET Cloud Developer",
            Summary = "Fullstackutvecklare med fokus på Blazor, EF Core och Azure."
        };

        cv.Skills.Add(new CvProfile.Web.Models.Skill
        {
            Name = "C#",
            Level = 4
        });

        cv.Skills.Add(new CvProfile.Web.Models.Skill
        {
            Name = "ASP.NET / Blazor",
            Level = 4
        });

        cv.Skills.Add(new CvProfile.Web.Models.Skill
        {
            Name = "Entity Framework Core",
            Level = 3
        });

        cv.Projects.Add(new CvProfile.Web.Models.ProjectItem
        {
            Title = "Fullstack CV-profil",
            Description = "En Blazor-applikation med admin-vy, EF Core och SQLite.",
            TechStack = ".NET, Blazor, EF Core, SQLite"
        });

        db.CvProfiles.Add(cv);
        db.SaveChanges();
    }
}

// -------------------- PIPELINE --------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

app.Run();


