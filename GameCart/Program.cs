
using GameCart.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GameCartContext>(options
    => options.UseSqlServer(builder.Configuration.GetConnectionString("ConnString")));

builder.Services.AddControllers();


// Register services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Temporary endpoint to test Swagger

app.MapControllers();

app.Run();
