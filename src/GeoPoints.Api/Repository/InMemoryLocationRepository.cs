using System.Collections.Concurrent;
using GeoPoints.Api.Models;

namespace GeoPoints.Api.Repository;

public class InMemoryLocationRepository : ILocationRepository
{
    private readonly ConcurrentDictionary<int, Location> _locations = new ConcurrentDictionary<int, Location>();

    public Task<IEnumerable<Location>> ListLocationsAsync()
    {
        return Task.FromResult<IEnumerable<Location>>(_locations.Values);
    }

    public Task<Location?> GetLocationAsync(int id)
    {
        var location = _locations.GetValueOrDefault(id);
        return Task.FromResult(location);
    }

    public Task AddLocationAsync(Location location)
    {
        _locations[location.Id] = location;
        return Task.CompletedTask;
    }

    public Task UpdateLocationAsync(Location location)
    {
        var existingLocation = _locations.GetValueOrDefault(location.Id);
        if (existingLocation != null)
        {
            _locations[location.Id] = location;
        }
        return Task.CompletedTask;
    }

    public Task DeleteLocationAsync(Location location)
    {
        _locations.TryRemove(location.Id, out _);
        return Task.CompletedTask;
    }
}
