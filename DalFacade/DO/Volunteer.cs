namespace DO;
public record Volunteer
(
    int Id,
    string FullName,
    string Phone,
    string Email,
    Position p,
    DistanceType DType,
    bool IsActive,
    double? MaxDistance = null,
    string? Address = null,
    string? PasswordHash = null,
    double? Latitude = null,
    double? Longitude = null
)
{
    public Volunteer() : this(0, "", "", "", default(Position), default(DistanceType), false) { }
}



