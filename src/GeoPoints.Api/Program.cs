using GeoPoints.Api.Services;
using GeoPoints.Api.Repository;
using GeoPoints.Api.Models;
using Microsoft.EntityFrameworkCore;
using GeoPoints.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IDistanceCalculator, HaversineDistanceCalculator>();
builder.Services.AddSingleton<ILocationRepository, InMemoryLocationRepository>();
builder.Services.AddDbContext<GeoPointsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("GeoPoints")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Get requests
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

app.MapGet(
    "/locations/closest", 
    async (double latitude, 
    double longitude, 
    ILocationRepository repository, 
    IDistanceCalculator distanceCalculator
    ) =>
{
    var locations = await repository.ListLocationsAsync();
    var center = new Location { Latitude = latitude, Longitude = longitude };
    var closestLocation = locations
        .OrderBy(location => distanceCalculator.CalculateDistance(center, location))
        .FirstOrDefault();

    return closestLocation is not null ? Results.Ok(closestLocation) : Results.NotFound();
});

app.MapGet("/locations/nearby", async (
    double latitude, 
    double longitude, 
    double radiusKm, 
    ILocationRepository repository, 
    IDistanceCalculator distanceCalculator
    ) =>
{
    var locations = await repository.ListLocationsAsync();
    var center = new Location { Latitude = latitude, Longitude = longitude };
    var nearbyLocations = locations
        .Where(location => distanceCalculator.CalculateDistance(center, location) <= radiusKm)
        .ToList();

    return Results.Ok(nearbyLocations);
});

// Post requests
app.MapPost("/locations", async (CreateLocationRequest request, ILocationRepository repository) =>
{
    var validationErrors = request.Validate();
    if (validationErrors.Any())
    {
        return Results.BadRequest(validationErrors);
    }

    var location = await repository.AddLocationAsync(request);
    return Results.Created($"/locations/{location.Id}", location);
});

// Delete requests
app.MapDelete("/locations/{id}", async (int id, ILocationRepository repository) =>
{
    var deleted = await repository.DeleteLocationAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();

