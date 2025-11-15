using Helpers;

namespace BO;

/// <summary>
/// Represents a volunteer involved in the system, including personal information, location, and call handling statistics.
/// </summary>
public class Volunteer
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
    /// The phone number of the volunteer.
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// The email address of the volunteer.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// The password for the volunteer's account, can be null if not set.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// The address of the volunteer, can be null if not provided.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// The latitude of the volunteer's location. Can be null if not set.
    /// </summary>
    public double? Latitude { get; set; } = null;

    /// <summary>
    /// The longitude of the volunteer's location. Can be null if not set.
    /// </summary>
    public double? Longitude { get; set; } = null;

    /// <summary>
    /// The position of the volunteer (e.g., Volunteer or Management).
    /// </summary>
    public Position Position { get; set; }

    /// <summary>
    /// A flag indicating whether the volunteer is active or not.
    /// </summary>
    public bool  IsActive { get; set; }

    /// <summary>
    /// The maximum distance in kilometers the volunteer is willing to travel for calls. Can be null if not set.
    /// </summary>
    public double? MaxDistance { get; set; } = null;

    /// <summary>
    /// The type of distance measurement used for volunteer's location (e.g., air, walking, or driving).
    /// </summary>
    public DistanceType DistanceType { get; set; }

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
    /// The call that is currently in progress for the volunteer. Can be null if no call is in progress.
    /// </summary>
    public BO.CallInProgress? CallInProgress { get; init; }

    /// <summary>
    /// Returns a string representation of the current object by calling the <see cref="ToStringProperty"/> method.
    /// </summary>
    /// <returns>
    /// A string that represents the current object, based on the custom implementation in the <see cref="ToStringProperty"/> method.
    /// </returns>
    public override string ToString() => this.ToStringProperty();
}
