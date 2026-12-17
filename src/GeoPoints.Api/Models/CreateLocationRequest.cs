namespace GeoPoints.Api.Models;

// What the client sends when adding a new location. No Id on purpose, the server makes that one.
// Validate() checks the basics (name filled in, lat/lon within range) and returns a list of errors, empty = all good.
// Kept separate from Location so clients can't mess with stuff they shouldn't touch.


public record CreateLocationRequest
{
    public string Name { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }



    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(Name))
        {
            errors.Add("Name is required.");
        }
        else if (Name.Length > 50)
        {
            errors.Add("Name must be 50 characters or less.");
        }

        if (Latitude < -90 || Latitude > 90 || double.IsInfinity(Latitude) || double.IsNaN(Latitude))
        {
            errors.Add("Latitude must be between -90 and 90.");
        }

        if (Longitude < -180 || Longitude > 180 || double.IsInfinity(Longitude) || double.IsNaN(Longitude))
        {
            errors.Add("Longitude must be between -180 and 180.");
        }

        return errors;
    }

}