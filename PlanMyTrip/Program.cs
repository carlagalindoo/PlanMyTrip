

using PlanMyTrip.BLL.Services;
using PlanMyTrip.DAL.Repositories;
using PlanMyTrip.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSession();
// Add services to the container.
builder.Services.AddRazorPages();
//builder.Services.AddRazorPages(options =>
//{
  //  options.Conventions.AuthorizeFolder("/");
    //options.Conventions.AllowAnonymousToPage("/Login");
    //options.Conventions.AllowAnonymousToPage("/Register");
//});
// Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// DAL
builder.Services.AddScoped<IUserRepository>(x => new UserRepository(connectionString!));
builder.Services.AddScoped<ITripRepository>(x => new TripRepository(connectionString!));
builder.Services.AddScoped<IExpenseRepository>(x => new ExpenseRepository(connectionString!));
builder.Services.AddScoped<IFlightRepository>(x => new FlightRepository(connectionString!));
builder.Services.AddScoped<IDestinationRepository>(x => new Destinationrepository(connectionString!));
builder.Services.AddScoped<IActivityRepository>(x => new ActivityRepository(connectionString!));


// BLL
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TripService>();
builder.Services.AddScoped<ExpenseService>();


// Autenticación por cookies
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Login";
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.Run();