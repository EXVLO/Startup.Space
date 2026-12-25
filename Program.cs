using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using StartupLab.Controllers.Admin;
using StartupLab.Data;
using StartupLab.Data.DemoData;
using StartupLab.Extensions;
using StartupLab.Models.Entities;
using StartupLab.Services.Account;
using StartupLab.Services.Admin;
using StartupLab.Services.Admin.Interfaces;
using StartupLab.Services.FileStorage;
using StartupLab.Services.FileStorage.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        .UseSnakeCaseNamingConvention());

builder.Services.AddIdentityCore<User>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedEmail = true;
        options.Tokens.EmailConfirmationTokenProvider = EmailConfirmationTokenProvider.ProviderName;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddTokenProvider<DataProtectorTokenProvider<User>>(TokenOptions.DefaultProvider)
    .AddTokenProvider<EmailConfirmationTokenProvider>(EmailConfirmationTokenProvider.ProviderName)
    .AddTokenProvider<EmailCodeTokenProvider>(EmailCodeTokenProvider.ProviderName);

// Password reset links use the default provider.
builder.Services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromMinutes(10));

// How often a login cookie is checked against the user's security stamp. A password reset changes the stamp,
// so other devices are logged out within this time.
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(1));

var authentication = builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme);
authentication.AddIdentityCookies(cookies =>
{
    cookies.ApplicationCookie?.Configure(options => options.LoginPath = "/Login");
    cookies.TwoFactorRememberMeCookie?.Configure(options =>
    {
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = false;
    });
});

// "Continue with Google" only shows when both values are set (user secrets locally, environment variables in production).
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    authentication.AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.SignInScheme = IdentityConstants.ExternalScheme;
        // Google sends whether it checked the email. Only a checked email may link to or create an account.
        options.ClaimActions.MapJsonKey(AccountService.GoogleEmailVerifiedClaim, "email_verified");
        // The check cookie set before going to Google. By default it is "Secure; SameSite=None", which Safari drops on
        // http://localhost, so the login failed there. Lax is enough because Google comes back with a normal redirect,
        // and SameAsRequest keeps it Secure on https.
        options.CorrelationCookie.SameSite = SameSiteMode.Lax;
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        // Cancelling on Google's page, or any other error there, goes back to the login page with a message.
        options.Events.OnRemoteFailure = context =>
        {
            context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>()
                .LogWarning(context.Failure, "Google sign-in failed: {Reason}", context.Failure?.Message);
            context.Response.Redirect("/Login?google=failed");
            context.HandleResponse();
            return Task.CompletedTask;
        };
    });
}

// Limits per IP address. "account-email" is for forms that send an email, "account-code" for forms that check a code or link.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("account-email", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(15) }));
    options.AddPolicy("account-code", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(15) }));
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType = "text/plain";
        await context.HttpContext.Response.WriteAsync("Too many tries. Wait a few minutes and try again.", cancellationToken);
    };
});

builder.Services.AddEmail(builder.Configuration);
builder.Services.Configure<AdminOptions>(builder.Configuration.GetSection(AdminOptions.SectionName));

builder.Services.AddApplicationServices();
builder.Services.AddScoped<AdminOnlyFilter>();

var app = builder.Build();

// The EF tools run this file to read the model. Skip the database then, so adding a migration doesn't need PostgreSQL.
var commandLine = Environment.CommandLine;
if (!commandLine.Contains("ef.dll", StringComparison.OrdinalIgnoreCase) && !commandLine.Contains("dotnet-ef", StringComparison.OrdinalIgnoreCase))
{
    await using var scope = app.Services.CreateAsyncScope();
    var admin = scope.ServiceProvider.GetRequiredService<IAdminService>();
    await admin.EnsureBootstrapAdminAsync(app.Configuration["Admin:BootstrapEmail"], CancellationToken.None);
    await SeedFiles.CopyAsync(scope.ServiceProvider.GetRequiredService<IFileStorageService>(), app.Environment.ContentRootPath, CancellationToken.None);

    // Made-up content for trying the pages locally: dotnet run -- --DemoData:Seed=true (or --DemoData:Remove=true).
    if (app.Environment.IsDevelopment())
    {
        if (app.Configuration.GetValue<bool>("DemoData:Remove"))
        {
            await DemoDataSeeder.RemoveAsync(scope.ServiceProvider, CancellationToken.None);
        }
        else if (app.Configuration.GetValue<bool>("DemoData:Seed"))
        {
            await DemoDataSeeder.SeedAsync(scope.ServiceProvider, CancellationToken.None);
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
