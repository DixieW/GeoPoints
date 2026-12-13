using System.Collections.Concurrent;
using GeoPoints.Api.Models;

namespace GeoPoints.Api.Repository;

public class InMemoryLocationRepository : ILocationRepository
{
    private readonly ConcurrentDictionary<int, Location> _locations = new ConcurrentDictionary<int, Location>();
    private int _nextId;

    public Task<IEnumerable<Location>> ListLocationsAsync()
    {
        return Task.FromResult<IEnumerable<Location>>(_locations.Values);
    }

    public Task<Location?> GetLocationAsync(int id)
    {
        var location = _locations.GetValueOrDefault(id);
        return Task.FromResult(location);
    }

    public Task<Location> AddLocationAsync(CreateLocationRequest request)
    {
        // Implementation for adding location from create request
        var location = new Location
        {
            Id = Interlocked.Increment(ref _nextId),
            Name = request.Name,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };
        _locations[location.Id] = location;
        return Task.FromResult(location);
    }

    public Task<Location?> UpdateLocationAsync(Location location)
    {
        var existingLocation = _locations.GetValueOrDefault(location.Id);
        if (existingLocation != null)
        {
            _locations[location.Id] = location;
        }else
        {
            return Task.FromResult<Location?>(null);
        }
        return Task.FromResult<Location?>(location);
    }
    
    public Task<bool> DeleteLocationAsync(Location location)
    {
        var result = _locations.TryRemove(location.Id, out _);
        return Task.FromResult(result);
    }
}
