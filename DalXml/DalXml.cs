using DalApi;
using System.Diagnostics;

namespace Dal;
/// <summary>
/// Singleton implementation of the data access layer (DAL) using XML storage.
/// Provides access to various entities such as Volunteer, Call, Assignment, and Config.
/// </summary>
sealed internal class DalXml : IDal
{
    /// <summary>
    /// Singleton instance of DalXml.
    /// </summary>
    public static IDal Instance { get; } = new DalXml();

    /// <summary>
    /// Private constructor to enforce the singleton pattern.
    /// </summary>
    private DalXml() { }

    /// <summary>
    /// Provides access to Volunteer-related operations.
    /// </summary>
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();

    /// <summary>
    /// Provides access to Call-related operations.
    /// </summary>
    public ICall Call { get; } =new CallImplementation();

    /// <summary>
    /// Provides access to Assignment-related operations.
    /// </summary>
    public IAssignment Assignment { get; } = new AssignmentImplementation();

    /// <summary>
    /// Provides access to configuration-related operations.
    /// </summary>
    public IConfig Config { get; } = new ConfigImplementation();
    
    /// <summary>
    /// Resets the database by deleting all data from Volunteer, Call, Assignment, and resetting Config.
    /// </summary>
    public void ResetDB()
    {
        Volunteer.DeleteAll();
        Call.DeleteAll();
        Assignment.DeleteAll();
        Config.Reset();
    }
}

