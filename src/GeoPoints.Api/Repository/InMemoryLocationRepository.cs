using GeoPoints.Api.Models;

namespace GeoPoints.Api.Repository;

public class InMemoryLocationRepository : ILocationRepository
{
    private readonly List<Location> _locations = new List<Location>();

    public Task<IEnumerable<Location>> ListLocationsAsync()
    {
        return Task.FromResult<IEnumerable<Location>>(_locations);
    }

    public Task<Location?> GetLocationAsync(int id)
    {
        var location = _locations.FirstOrDefault(l => l.Id == id);
        return Task.FromResult(location);
    }

    public Task AddLocationAsync(Location location)
    {
        _locations.Add(location);
        return Task.CompletedTask;
    }

    public Task UpdateLocationAsync(Location location)
    {
        var existingLocation = _locations.FirstOrDefault(l => l.Id == location.Id);
        if (existingLocation != null)
        {
            _locations.Remove(existingLocation);
            _locations.Add(location);
        }
        return Task.CompletedTask;
    }

    public Task DeleteLocationAsync(Location location)
    {
        _locations.Remove(location);
        return Task.CompletedTask;
    }
}
