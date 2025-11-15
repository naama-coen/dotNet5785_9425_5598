using Helpers;

namespace BO;

/// <summary>
/// Represents a volunteer in the system, including their status, call handling statistics, and the current call they are working on.
/// </summary>
public class VolunteerInList
{

    /// <summary>
    /// The unique identifier of the volunteer.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// The full name of the volunteer.
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// A flag indicating whether the volunteer is active or not.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// The total number of calls handled by the volunteer.
    /// </summary>
    public int TotalCallsHandled { get; init; }

    /// <summary>
    /// The total number of calls that the volunteer has canceled.
    /// </summary>
    public int TotalCallsCanceled { get; init; }

    /// <summary>
    /// The total number of expired calls the volunteer was involved in.
    /// </summary>
    public int TotalExpiredCalls { get; init; }

    /// <summary>
    /// The ID of the current call that the volunteer is working on. Can be null if no call is in progress.
    /// </summary>
    public int? CurrentCallId { get; init; }

    /// <summary>
    /// The type of the current call the volunteer is working on. Defaults to None if no call is in progress.
    /// </summary>
    public CallType CurrentCallType { get; init; } = CallType.None;

    /// <summary>
    /// Returns a string representation of the current object by calling the <see cref="ToStringProperty"/> method.
    /// </summary>
    /// <returns>
    /// A string that represents the current object, based on the custom implementation in the <see cref="ToStringProperty"/> method.
    /// </returns>
    public override string ToString() => this.ToStringProperty();
}