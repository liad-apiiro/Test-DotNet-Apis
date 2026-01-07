var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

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

// Minimal API endpoints with various HTTP methods
app.MapGet("/minimal/get", () => new { message = "Minimal API GET", method = "GET" });
app.MapPost("/minimal/post", (object data) => new { message = "Minimal API POST", data });
app.MapPut("/minimal/put/{id}", (int id, object data) => new { message = "Minimal API PUT", id, data });
app.MapDelete("/minimal/delete/{id}", (int id) => new { message = "Minimal API DELETE", id });

// Minimal API with OPTIONS
app.MapMethods("/minimal/options", new[] { "OPTIONS" }, () => 
{
    return Results.Ok(new { message = "Minimal API OPTIONS" });
});

// Minimal API with non-standard method
app.MapMethods("/minimal/custom", new[] { "CUSTOM-METHOD" }, () => 
{
    return Results.Ok(new { message = "Minimal API with custom method", method = "CUSTOM-METHOD" });
});

// Minimal API with multiple methods
app.MapMethods("/minimal/multi", new[] { "GET", "POST", "PUT" }, (HttpContext context) => 
{
    return Results.Ok(new { message = "Minimal API multi-method", method = context.Request.Method });
});

// Problematic: Minimal API with no error handling
app.MapGet("/minimal/no-handling/{divisor}", (int divisor) => 
{
    var result = 100 / divisor; // Will throw if divisor is 0
    return Results.Ok(new { result });
});

// Problematic: Minimal API that returns sensitive data
app.MapGet("/minimal/sensitive", () => 
{
    return Results.Ok(new { 
        apiKey = "secret-key-exposed",
        password = "password123",
        message = "Sensitive data exposed"
    });
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
