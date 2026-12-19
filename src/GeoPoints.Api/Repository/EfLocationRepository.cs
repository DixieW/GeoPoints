using GeoPoints.Api.Data;
using Microsoft.EntityFrameworkCore;
using GeoPoints.Api.Models;

namespace GeoPoints.Api.Repository;

public class EfLocationRepository : ILocationRepository
{
    private readonly GeoPointsDbContext _db;

    public EfLocationRepository(GeoPointsDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Location>> ListLocationsAsync()
    {
        return await _db.Locations.AsNoTracking().ToListAsync();
    }

    public async Task<Location?> GetLocationAsync(int id)
    {
        return await _db.Locations.FindAsync(id);
    }

    public async Task<Location> AddLocationAsync(CreateLocationRequest request)
    {
        var location = new Location
        {
            Name = request.Name,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };
        _db.Locations.Add(location);
        await _db.SaveChangesAsync();
        return location;
    }
    public async Task<Location?> UpdateLocationAsync(Location location)
    {
        var exists = await _db.Locations.AnyAsync(l => l.Id == location.Id);
        if (!exists)
        {
            return null;
        }
        _db.Locations.Update(location);
        await _db.SaveChangesAsync();
        return location;
    }
    public async Task<bool> DeleteLocationAsync(int id)
    {
        var deletedRows = await _db.Locations
            .Where(l => l.Id == id)
            .ExecuteDeleteAsync();
        return deletedRows > 0;
    }
}