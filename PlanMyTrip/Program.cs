using PlanMyTrip.BLL.Services;
using PlanMyTrip.DAL.Repositories;
using PlanMyTrip.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

#region Services

// MVC / Razor Pages
builder.Services.AddRazorPages();

// Session (CORRECTO)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new Exception("DefaultConnection is missing in appsettings.json");
}

// DAL
builder.Services.AddScoped<IUserRepository>(_ => new UserRepository(connectionString));
builder.Services.AddScoped<ITripRepository>(_ => new TripRepository(connectionString));
builder.Services.AddScoped<IExpenseRepository>(_ => new ExpenseRepository(connectionString));
builder.Services.AddScoped<IFlightRepository>(_ => new FlightRepository(connectionString));
builder.Services.AddScoped<IDestinationRepository>(_ => new Destinationrepository(connectionString));
builder.Services.AddScoped<IActivityRepository>(_ => new ActivityRepository(connectionString));

// BLL
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TripService>();
builder.Services.AddScoped<ExpenseService>();

// Authentication (Cookies)
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Login";
    });

#endregion

var app = builder.Build();

#region Middleware

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// ❌ NO DeveloperExceptionPage en producción
// app.UseDeveloperExceptionPage();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

#endregion

app.Run();