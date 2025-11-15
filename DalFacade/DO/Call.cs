namespace DO;

public record Call
(
    int Id,
    CallType CType,
    string Address,
    double Latitude,
    double Longitude,
    DateTime OpenTime,
    string? VerbalDescription = null,
    DateTime? MaxTimeFinishCall = null
)
{
    public Call() : this(0, default(CallType), string.Empty, 0.0, 0.0, DateTime.MinValue) { }  
}