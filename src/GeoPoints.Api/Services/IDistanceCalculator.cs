using GeoPoints.Api.Models;
namespace GeoPoints.Api.Services;


public interface IDistanceCalculator
{
    double CalculateDistance(Location location1, Location location2);
}

