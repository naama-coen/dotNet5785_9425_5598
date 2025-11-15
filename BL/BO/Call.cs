using Helpers;

namespace BO;

/// <summary>
/// Represents a service call with details such as location, status, and assignments.
/// </summary>
public class Call
{
    /// <summary>
    /// Unique identifier for the call.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// The type of call being made.
    /// </summary>
    public CallType CallType { get; init; }

    /// <summary>
    /// A verbal description of the call, can be null if not provided.
    /// </summary>
    public string? VerbalDescription { get; set; } = null;

    /// <summary>
    /// The address where the call is located.
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// The latitude coordinate of the call location.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// The longitude coordinate of the call location.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// The date and time when the call was opened.
    /// </summary>
    public DateTime OpenTime { get; set; }

    /// <summary>
    /// The maximum allowed time to finish reading the call, if applicable.
    /// </summary>
    public DateTime? MaxTimeFinishCall { get; set; }

    /// <summary>
    /// The current status of the call.
    /// </summary>
    public Status Status { get; init; }

    /// <summary>
    /// List of assignments related to the call, contains past and current assignments.
    /// Null if no assignments exist.
    /// </summary>
    public List<CallAssignInList>? callAssignInList { get; set; }

    /// <summary>
    /// Returns a string representation of the current object by calling the <see cref="ToStringProperty"/> method.
    /// </summary>
    /// <returns>
    /// A string that represents the current object, based on the custom implementation in the <see cref="ToStringProperty"/> method.
    /// </returns>
    public override string ToString() => this.ToStringProperty();
}
