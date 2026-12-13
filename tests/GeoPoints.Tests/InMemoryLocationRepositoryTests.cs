using GeoPoints.Api.Models;
using GeoPoints.Api.Services;
using GeoPoints.Api.Repository;

public class InMemoryLocationRepositoryTests
{
    private readonly ILocationRepository _repository;
    private readonly IDistanceCalculator _distanceCalculator;

    public InMemoryLocationRepositoryTests()
    {
        _repository = new InMemoryLocationRepository();
        _distanceCalculator = new HaversineDistanceCalculator();
    }

    [Fact]
    public async Task AddLocationAsync_ShouldAddLocation()
    {
        // Arrange
        var request = new CreateLocationRequest
        {
            Name = "Test Location",
            Latitude = 52.2296756,
            Longitude = 21.0122287
        };

        // Act
        var addedLocation = await _repository.AddLocationAsync(request);

        // Assert
        Assert.NotNull(addedLocation);
        Assert.Equal(request.Name, addedLocation.Name);
        Assert.Equal(request.Latitude, addedLocation.Latitude);
        Assert.Equal(request.Longitude, addedLocation.Longitude);
    }
    [Fact]
    public async Task ListLocationsAsync_ShouldReturnAllLocations()
    {
        // Arrange
        var request1 = new CreateLocationRequest
        {
            Name = "Test Location 1",
            Latitude = 52.2296756,
            Longitude = 21.0122287
        };
        var request2 = new CreateLocationRequest
        {
            Name = "Test Location 2",
            Latitude = 52.2296756,
            Longitude = 21.0122287
        };
        await _repository.AddLocationAsync(request1);
        await _repository.AddLocationAsync(request2);

        // Act
        var locations = await _repository.ListLocationsAsync();

        // Assert
        Assert.NotNull(locations);
        Assert.Equal(2, locations.Count());
    }

    [Fact]
    public async Task AddTwoLocations_GetsDifferentIds_AndReturnsCorrectLocation()
    {
      // Arrange
      var request = new CreateLocationRequest
      {
          Name = "Test Location",
          Latitude = 52.2296756,
          Longitude = 21.0122287
      };
      var request2 = new CreateLocationRequest
      {
          Name = "Test Location 2",
          Latitude = 52.2296756,
          Longitude = 21.0122287
      };

        var addedLocation1 = await _repository.AddLocationAsync(request);  
        var addedLocation2 = await _repository.AddLocationAsync(request2); 

        // Act
        var retrievedLocation1 = await _repository.GetLocationAsync(addedLocation1.Id);
        var retrievedLocation2 = await _repository.GetLocationAsync(addedLocation2.Id);

        // Assert
        Assert.NotNull(retrievedLocation1);
        Assert.NotNull(retrievedLocation2);
        Assert.Equal(addedLocation1.Id, retrievedLocation1?.Id);
        Assert.Equal(addedLocation2.Id, retrievedLocation2?.Id); 
        Assert.Equal(addedLocation1.Name, retrievedLocation1?.Name);
        Assert.NotEqual(addedLocation1.Id, retrievedLocation2?.Id);
    }
}