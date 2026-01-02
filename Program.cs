var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

var temperatures = new Dictionary<string, int>
{
    { "California", 72 },
    { "Texas", 85 },
    { "Florida", 88 },
    { "New York", 65 },
    { "Washington", 60 },
    { "Illinois", 70 },
    { "Arizona", 90 }
};

app.MapGet("/api/temperature", () =>
{
    return Results.Ok(temperatures);
});

app.MapGet("/api/temperature/{state}", (string state) =>
{
    if (temperatures.TryGetValue(state, out var temp))
    {
        return Results.Ok(new
        {
            State = state,
            TemperatureF = temp
        });
    }

    return Results.NotFound(new { Message = "State not found" });
});

app.Run();