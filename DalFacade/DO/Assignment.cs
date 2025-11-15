namespace DO;

public record Assignment
(
    int Id,
    int CallId,
    int VolunteerId,
    DateTime EntryTimeForTreatment,
    DateTime? ActualTreatmentEndTime = null,
    TreatmentFinishType? TreatmentFinishType = null
)
{
    public Assignment() : this(0, 0, 0, DateTime.MinValue) { }  
}
