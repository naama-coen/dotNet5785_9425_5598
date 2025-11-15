using Helpers;

namespace BO;

/// <summary>
/// Represents an assignment of a volunteer to a specific call.
/// </summary>
public class CallAssignInList
{
    /// <summary>
    /// The unique identifier of the assigned volunteer. Can be null if not assigned yet.
    /// </summary>
    public int? VolunteerId { get; init; }

    /// <summary>
    /// The full name of the assigned volunteer. Can be null if not assigned yet.
    /// </summary>
    public string? FullName { get; init; }

    /// <summary>
    /// The date and time when the volunteer started treatment.
    /// </summary>
    public DateTime EntryTimeForTreatment { get; init; }

    /// <summary>
    /// The actual time when the treatment was completed. Can be null if still in progress.
    /// </summary>
    public DateTime? ActualTreatmentEndTime { get; init; }

    /// <summary>
    /// The type of treatment finish, indicating how the case was resolved. Can be null if not yet completed.
    /// </summary>
    public TreatmentFinishType? TreatmentFinishType { get; init; }

    /// <summary>
    /// Returns a string representation of the current object by calling the <see cref="ToStringProperty"/> method.
    /// </summary>
    /// <returns>
    /// A string that represents the current object, based on the custom implementation in the <see cref="ToStringProperty"/> method.
    /// </returns>
    public override string ToString() => this.ToStringProperty();
}
