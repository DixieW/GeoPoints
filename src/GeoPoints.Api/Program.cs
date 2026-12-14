using GeoPoints.Api.Services;
using GeoPoints.Api.Repository;
using GeoPoints.Api.Models;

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

