using Microsoft.EntityFrameworkCore;
using OrderDelivery.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// Temporary endpoint to verify PostgreSQL connectivity
app.MapGet("/db-check", async (AppDbContext dbContext) =>
{
    try
    {
        var canConnect = await dbContext.Database.CanConnectAsync();
        if (canConnect)
        {
            return Results.Ok(new
            {
                status = "connected",
                message = "Successfully connected to PostgreSQL."
            });
        }

        return Results.Json(
            new
            {
                status = "disconnected",
                message = "Unable to connect to PostgreSQL."
            },
            statusCode: StatusCodes.Status503ServiceUnavailable
        );
    }
    catch (Exception)
    {
        return Results.Json(
            new
            {
                status = "error",
                message = "An error occurred while checking the database connection."
            },
            statusCode: StatusCodes.Status500InternalServerError
        );
    }
})
.WithName("CheckDatabaseConnection");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
