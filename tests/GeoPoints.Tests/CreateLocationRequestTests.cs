using GeoPoints.Api.Models;

public class CreateLocationRequestTests
{

    [Fact]
    public void Validate_NaNLatitude_ReturnsError()
    {
        // Arrange
        var request = new CreateLocationRequest
        {
            Name = "Test Location",
            Latitude = double.NaN,
            Longitude = 21.0122287
        };

        // Act
        var result = request.Validate();

        // Assert
        Assert.NotEmpty(result);
    }

}
