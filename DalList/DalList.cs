namespace Dal;
using DalApi;

/// <summary>
/// Implementation of the IDal interface using an in-memory list-based storage.
/// This class provides access to data access objects for volunteers, calls, assignments, and configuration.
/// </summary>
sealed internal class DalList : IDal
{
    private static readonly Lazy<IDal> lazyInstance = new(() => new DalList());

    public static IDal Instance => lazyInstance.Value;

    private DalList() { }

    /// <summary>
    /// Gets the interface for managing volunteer-related operations.
    /// </summary>
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();

    /// <summary>
    /// Gets the interface for managing call-related operations.
    /// </summary>
    public ICall Call { get; } = new CallImplementation();

    /// <summary>
    /// Gets the interface for managing assignment-related operations.
    /// </summary>
    public IAssignment Assignment { get; } = new AssignmentImplementation();

    /// <summary>
    /// Gets the interface for accessing and managing configuration settings.
    /// </summary>
    public IConfig Config { get; } = new ConfigImplementation();

    /// <summary>
    /// Resets the database by clearing all data in the volunteer, call, assignment, and configuration objects.
    /// </summary>
    public void ResetDB()
    {
        Volunteer.DeleteAll();
        Call.DeleteAll();
        Assignment.DeleteAll();
        Config.Reset();
    }
}
