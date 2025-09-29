using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using wordleProject.Data;
using wordleProject.Models;

var builder = WebApplication.CreateBuilder(args);

// Database context registreren
builder.Services.AddDbContext<wordleProjectContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("wordleProjectContext")
        ?? throw new InvalidOperationException("Connection string 'wordleProjectContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

// HttpContext + Session registreren (MOET voor builder.Build())
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

var app = builder.Build();

// Seeder
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Session moet vóór Routing
app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
