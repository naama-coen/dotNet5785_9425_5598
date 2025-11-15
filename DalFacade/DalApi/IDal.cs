namespace DalApi;

/// <summary>
/// Defines the interface for the Data Access Layer (DAL), providing access to core data entities and operations.
/// </summary>
public interface IDal
{
    IVolunteer Volunteer { get; }
    ICall Call { get; }
    IAssignment Assignment { get; }
    IConfig Config { get; }
    void ResetDB();
}

