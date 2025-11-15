using Helpers;

namespace BO;

/// <summary>
/// Represents an open call in the system, containing details about the call type, location, timing, and volunteer distance.
/// </summary>
public class OpenCallInList
{
    /// <summary>
    /// The unique identifier of the open call.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// The type of the call (e.g., Injured Animal, Abandoned Animal, etc.).
    /// </summary>
    public CallType CallType { get; init; }

    /// <summary>
    /// A verbal description of the call. Can be null if not provided.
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
    /// The maximum time allowed to finish reading the call, if applicable.
    /// </summary>
    public DateTime? MaxTimeFinishCall { get; init; }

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
