using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using RestaurantAPIs.Extensions;
using RestaurantAPIs;
using RestaurantAPIs.Endpoints;
using RestaurantAPIs.Models;
using RestaurantAPIs.Services;
using RestaurantReservation.Db;
using RestaurantReservation.Db.Validators;
using RestaurantReservation.Db.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RestaurantReservationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddJwtRestaurantAPIs(builder.Configuration);
builder.Services.AddAppServices();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<ReservationRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<MenuItemRepository>();

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// Automatically register all validators in the current assembly
builder.Services.AddValidatorsFromAssemblyContaining<ReservationValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ReservationValidator>();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt")
);

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Restaurant Reservation API",
        Version = "v1",
        Description = "API for managing restaurant reservations, employees, and orders.",
        Contact = new OpenApiContact
        {
            Name = "Name",
            Email = "your@email.com"
        }
    });

    // Example of describing common response codes globally
    options.MapType<decimal>(() => new OpenApiSchema { Type = "number", Format = "decimal" });

    // Include XML comments (optional but great for docs)
    var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Enable Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Restaurant Reservation API v1");
        options.RoutePrefix = string.Empty; // Swagger at root URL
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.MapAuthEndpoints();
app.MapCustomerEndpoints();
app.MapReservationEndpoints();
app.MapEmployeeEndpoints();

app.Run();