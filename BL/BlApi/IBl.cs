namespace BlApi;

/// <summary>
/// Interface representing the business logic layer (BL) for the system.
/// It provides access to different services such as Volunteer, Call, and Admin.
/// </summary>
public interface IBl
{
    /// <summary>
    /// Provides access to volunteer-related operations and services.
    /// </summary>
    IVolunteer Volunteer { get; }

    /// <summary>
    /// Provides access to call-related operations and services.
    /// </summary>
    ICall Call { get; }

    /// <summary>
    /// Provides access to admin-related operations and services.
    /// </summary>
    IAdmin Admin { get; }
}
