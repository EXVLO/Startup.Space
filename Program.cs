using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StartupLab.Controllers.Admin;
using StartupLab.Data;
using StartupLab.Extensions;
using StartupLab.Models.Entities;
using StartupLab.Services.Admin.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        .UseSnakeCaseNamingConvention());

builder.Services.AddIdentityCore<User>(options => options.User.RequireUniqueEmail = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager();

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
