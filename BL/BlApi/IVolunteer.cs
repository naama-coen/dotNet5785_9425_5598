namespace BlApi;

public interface IVolunteer : IObservable
{
    /// <summary>
    /// Logs in a volunteer to the system based on the provided username.
    /// </summary>
    /// <param name="userName">The username of the volunteer trying to log in.</param>
    /// <returns>The position of the volunteer in the system after successful login and the ID of the volunteer.</returns>
    
    // ???
    BO.Position LoginSystem(int userId,string userPassword);

    /// <summary>
    /// Requests a list of volunteers based on their active status and the sorting criteria.
    /// </summary>
    /// <param name="isActive">Optional parameter to filter by active status (null for no filter).</param>
    /// <param name="sortField">The field by which the volunteer list will be sorted.</param>
    /// <returns>A list of volunteers matching the request criteria.</returns>
    IEnumerable<BO.VolunteerInList> GetVolunteerList(BO.VolunteerStatus isActive, BO.VolunteerSortField sortField);

    /// <summary>
    /// Requests the details of a specific volunteer by their ID.
    /// </summary>
    /// <param name="idVolunteer">The unique identifier of the volunteer.</param>
    /// <returns>The details of the specified volunteer.</returns>
    BO.Volunteer? GetVolunteerDetails(int idVolunteer);

    /// <summary>
    /// Updates the details of a specific volunteer in the system.
    /// </summary>
    /// <param name="idVolunteer">The unique identifier of the volunteer to be updated.</param>
    /// <param name="volunteer">An object containing the updated details of the volunteer.</param>
    void Update(int idVolunteer, BO.Volunteer volunteer);

    /// <summary>
    /// Deletes a volunteer from the system based on their ID.
    /// </summary>
    /// <param name="idVolunteer">The unique identifier of the volunteer to be deleted.</param>
    void Delete(int idVolunteer);

    /// <summary>
    /// Adds a new volunteer to the system.
    /// </summary>
    /// <param name="volunteer">The volunteer object containing the details of the new volunteer.</param>
    void Create(BO.Volunteer volunteer);
}
