using GeoPoints.Api.Models;
namespace GeoPoints.Api.Repository;

public interface ILocationRepository
{
    Task<IEnumerable<Location>> ListLocationsAsync();
    Task<Location?> GetLocationAsync(int id);
    Task AddLocationAsync(Location location);
    Task UpdateLocationAsync(Location location);
    Task DeleteLocationAsync(Location location);
}
