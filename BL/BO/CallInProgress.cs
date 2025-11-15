namespace BO;
using Helpers;

/// <summary>
/// Represents a call that is currently in progress, including details such as location, timing, and volunteer distance.
/// </summary>
public class CallInProgress
{
    /// <summary>
    /// The unique identifier of the call in progress.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// The unique identifier of the call associated with this record.
    /// </summary>
    public int CallId { get; init; }

    /// <summary>
    /// The type of the call.
    /// </summary>
    public CallType CallType { get; init; }

    /// <summary>
    /// A verbal description of the call, can be null if not provided.
    /// </summary>
    public string? VerbalDescription { get; init; }

    /// <summary>
    /// The address where the call is located.
    /// </summary>
    public string Address { get; init; }

    /// <summary>
    /// The date and time when the call was opened.
    /// </summary>
    public DateTime OpenTime { get; init; }

    /// <summary>
    /// The maximum allowed time to finish reading the call, if applicable.
    /// </summary>
    public DateTime? MaxTimeFinishCall { get; init; }

    /// <summary>
    /// The current status of the call.
    /// </summary>
    public Status Status { get; init; }

    /// <summary>
    /// The distance in kilometers from the volunteer to the call location.
    /// </summary>
    public double DistanceFromVolunteer { get; init; }

    /// <summary>
    /// Returns a string representation of the current object by calling the <see cref="ToStringProperty"/> method.
    /// </summary>
    /// <returns>
    /// A string that represents the current object, based on the custom implementation in the <see cref="ToStringProperty"/> method.
    /// </returns>
    public override string ToString() => this.ToStringProperty();
}
