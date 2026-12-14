using GeoPoints.Api.Services;
using GeoPoints.Api.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IDistanceCalculator, HaversineDistanceCalculator>();
builder.Services.AddSingleton<ILocationRepository, InMemoryLocationRepository>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapGet("/locations", async (ILocationRepository repository) =>
{
    var locations = await repository.ListLocationsAsync();
    return Results.Ok(locations);
});

app.MapGet("/locations/{id}", async (int id, ILocationRepository repository) =>
{
    var location = await repository.GetLocationAsync(id);
    return location is not null ? Results.Ok(location) : Results.NotFound();
});

app.Run();

