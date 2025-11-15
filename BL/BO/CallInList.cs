using Helpers;

namespace BO;

/// <summary>
/// Represents a summary of a call, including key details such as status, timings, and allocations.
/// </summary>
public class CallInList
{
    /// <summary>
    /// The unique identifier of the call record. Can be null if not assigned yet.
    /// </summary>
    public int? Id { get; init; } = null;

    /// <summary>
    /// The unique identifier of the call.
    /// </summary>
    public int CallId { get; init; }

    /// <summary>
    /// The type of the call.
    /// </summary>
    public CallType CallType { get; init; }

    /// <summary>
    /// The date and time when the call was opened.
    /// </summary>
    public DateTime OpenTime { get; init; }

    /// <summary>
    /// The total time taken to complete the call. Can be null if the call is not yet completed.
    /// </summary>
    public TimeSpan? TotalTimeFinishCall { get; init; }

    /// <summary>
    /// The name of the last volunteer assigned to the call. Can be null if no volunteer was assigned.
    /// </summary>
    public string? LastVolunteer { get; init; } = null;

    /// <summary>
    /// The total time required to fully complete the call process. Can be null if the process is ongoing.
    /// </summary>
    public TimeSpan? TotalCompletionTime { get; init; }

    /// <summary>
    /// The current status of the call.
    /// </summary>
    public Status Status { get; init; }

    /// <summary>
    /// The total number of allocations made for the call.
    /// </summary>
    public int TotalAllocations { get; init; }

    /// <summary>
    /// Returns a string representation of the current object by calling the <see cref="ToStringProperty"/> method.
    /// </summary>
    /// <returns>
    /// A string that represents the current object, based on the custom implementation in the <see cref="ToStringProperty"/> method.
    /// </returns>
    public override string ToString() => this.ToStringProperty();
}
