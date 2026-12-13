namespace GeoPoints.Api.Services;
using GeoPoints.Api.Models;


public interface IDistanceCalculator
{
    double CalculateDistance(Location location1, Location location2);
}

