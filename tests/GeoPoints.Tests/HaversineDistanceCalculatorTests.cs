using GeoPoints.Api.Models;
using GeoPoints.Api.Services;

// Static for now, will move behind an interface once the endpoints need DI
public class HaversineDistanceCalculatorTests
{
    private readonly HaversineDistanceCalculator _sut = new();
    [Fact]
    public void CalculateDistance_ReturnsCorrectDistance()
    {
        // Arrange
        var location1 = new Location { Latitude = 52.2296756, Longitude = 21.0122287 }; // Warsaw
        var location2 = new Location { Latitude = 41.8919300, Longitude = 12.5113300 }; // Rome

        // Act
        var distance = HaversineDistanceCalculator.CalculateDistance(location1, location2);

        // Assert
        Assert.InRange(distance, 1315, 1316); // The distance should be approximately 1315 km
    }

    [Fact]
    public void CalculateDistance_SameLocation_ReturnsZero()
    {
        // Arrange
        var location = new Location { Latitude = 52.2296756, Longitude = 21.0122287 }; // Warsaw

        // Act
        var distance = HaversineDistanceCalculator.CalculateDistance(location, location);

        // Assert
        Assert.Equal(0, distance);
    }

    [Fact]
    public void CalculateDistance_Double_No_NaN()
    {
        // Arrange
        var location1 = new Location { Latitude = 52.2296756, Longitude = 21.0122287 }; // Warsaw
        var location2 = new Location { Latitude = 41.8919300, Longitude = 12.5113300 }; // Rome

        // Act
        var distance = HaversineDistanceCalculator.CalculateDistance(location1, location2);

        // Assert
        Assert.False(double.IsNaN(distance));
    }
}