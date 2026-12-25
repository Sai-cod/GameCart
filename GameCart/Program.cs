
using GameCart.Data;
using GameCart.Exceptions;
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

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Global Exception Handling middleware
app.UseExceptionHandler(); 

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
