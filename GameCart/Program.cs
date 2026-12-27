
using GameCart.Data;
using GameCart.Exceptions;
using GameCart.Models;
using GameCart.Services;
using GameCart.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database configuration
builder.Services.AddDbContext<GameCartContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConnString")));

// Controller configuration
builder.Services.AddControllers();

// Global Exception Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Service Layer - Dependency Injection
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IGameProfileService, GameProfileService>();
builder.Services.AddScoped<IOperatingSystemService, OperatingSystemService>();
builder.Services.AddScoped<ISystemRequirementService, SystemRequirementService>();

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Global Exception Handling middleware
app.UseExceptionHandler();

app.UseCors("AngularClient");

// Swagger configuration
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS redirection
app.UseHttpsRedirection();

// Map controller endpoints
app.MapControllers();

app.Run();
