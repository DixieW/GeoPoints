using GeoPoints.Api.Models;
namespace GeoPoints.Api.Services;

// using the Haversine formula to calculate the distance between two points on the Earth given their latitude and longitude.

public class HaversineDistanceCalculator : IDistanceCalculator
{
    private const double EarthRadiusKm = 6371.0;

    public double CalculateDistance(Location location1, Location location2)
    {
        var lat1Rad = DegreesToRadians(location1.Latitude);
        var lat2Rad = DegreesToRadians(location2.Latitude);
        var deltaLatRad = DegreesToRadians(location2.Latitude - location1.Latitude);
        var deltaLonRad = DegreesToRadians(location2.Longitude - location1.Longitude);

        var a = Math.Sin(deltaLatRad / 2) * Math.Sin(deltaLatRad / 2) +
                Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                Math.Sin(deltaLonRad / 2) * Math.Sin(deltaLonRad / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EarthRadiusKm * c;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * (Math.PI / 180);
    }
}
 