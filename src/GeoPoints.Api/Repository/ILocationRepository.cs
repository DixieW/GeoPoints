using GeoPoints.Api.Models;
using System.IO;
namespace GeoPoints.Api.Repository;

public interface ILocationRepository
{
    Task<IEnumerable<Location>> ListLocationsAsync();
    Task<Location?> GetLocationAsync(int id);
    Task<Location> AddLocationAsync(CreateLocationRequest request);
    Task<Location?> UpdateLocationAsync(Location location);
    Task<bool> DeleteLocationAsync(Location location);
}
