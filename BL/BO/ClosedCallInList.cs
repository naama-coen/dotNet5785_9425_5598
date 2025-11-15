using DO;
using Helpers;

namespace BO;

/// <summary>
/// Represents a closed call, containing details about its type, location, and treatment timeline.
/// </summary>
public class ClosedCallInList
{
    /// <summary>
    /// The unique identifier of the closed call.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// The type of the call.
    /// </summary>
    public CallType CallType { get; init; }

    /// <summary>
    /// The address where the call was handled.
    /// </summary>
    public string Address { get; init; }

    /// <summary>
    /// The date and time when the call was opened.
    /// </summary>
    public DateTime OpenTime { get; init; }

    /// <summary>
    /// The date and time when treatment for the call started.
    /// </summary>
    public DateTime EntryTimeForTreatment { get; init; }

    /// <summary>
    /// The actual date and time when treatment was completed. 
    /// Can be null if completion time is unknown.
    /// </summary>
    public DateTime? ActualTreatmentEndTime { get; init; }

    /// <summary>
    /// The type of treatment completion, indicating how the call was resolved. 
    /// Can be null if not specified.
    /// </summary>
    public TreatmentFinishType? TFType { get; init; }

    /// <summary>
    /// Returns a string representation of the current object by calling the <see cref="ToStringProperty"/> method.
    /// </summary>
    /// <returns>
    /// A string that represents the current object, based on the custom implementation in the <see cref="ToStringProperty"/> method.
    /// </returns>
    public override string ToString() => this.ToStringProperty();
}
