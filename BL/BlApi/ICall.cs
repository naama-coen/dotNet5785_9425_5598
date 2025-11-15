namespace BlApi;

public interface ICall : IObservable
{
    /// <summary>
    /// Requests the readable quantities for calls, such as their statuses or other relevant data.
    /// </summary>
    /// <returns>An array of call statuses that are available for reading.</returns>
    int[] GetCallsQuantities();

    /// <summary>
    /// Retrieves a list of calls by status with optional filtering.
    /// </summary>
    /// <param name="statusFilter">The status to filter calls by.</param>
    /// <returns>A list of calls matching the given status.</returns>
    IEnumerable<BO.CallInList> GetCallsByStatus(BO.Status? statusFilter);

    /// <summary>
    /// Requests a list of calls based on specific filter criteria and sorting.
    /// </summary>
    /// <param name="filterField">The field by which the calls should be filtered.</param>
    /// <param name="filterValue">The value to filter the calls by (based on filterField).</param>
    /// <param name="sortField">The field by which the calls should be sorted.</param>
    /// <returns>A collection of calls matching the filter and sort criteria.</returns>
    IEnumerable<BO.CallInList> GetCallList(BO.CallFields? filterField, object? filterValue, BO.CallFields? sortField);

    /// <summary>
    /// Requests the details of a specific call by its ID.
    /// </summary>
    /// <param name="idCall">The unique identifier of the call.</param>
    /// <returns>The details of the specified call.</returns>
    BO.Call? GetCallDetails(int idCall);

    /// <summary>
    /// Updates the details of a specific call in the system.
    /// </summary>
    /// <param name="idCall">The unique identifier of the call to be updated.</param>
    /// <param name="call">The updated call details.</param>
    void Update(int idCall, BO.Call call);

    /// <summary>
    /// Deletes a call from the system based on its ID.
    /// </summary>
    /// <param name="idCall">The unique identifier of the call to be deleted.</param>
    void Delete(int idCall);

    /// <summary>
    /// Adds a new call to the system.
    /// </summary>
    /// <param name="call">The details of the new call to be added.</param>
    void Create(BO.Call call);

    /// <summary>
    /// Retrieves the closed calls assigned to a specific volunteer.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer.</param>
    /// <param name="callType">Optional filter by call type.</param>
    /// <param name="sortFields">Fields to sort the closed calls by.</param>
    /// <returns>A list of closed calls for the specified volunteer.</returns>
    IEnumerable<BO.ClosedCallInList> GetClosedCallsByVolunteer(int idVolunteer, BO.CallType? callType, BO.ClosedCallFields? sortFields);

    /// <summary>
    /// Retrieves the open calls assigned to a specific volunteer.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer.</param>
    /// <param name="callType">Optional filter by call type.</param>
    /// <param name="sortFields">Fields to sort the open calls by.</param>
    /// <returns>A list of open calls for the specified volunteer.</returns>
    IEnumerable<BO.OpenCallInList> GetOpenCallsByVolunteer(int idVolunteer, BO.CallType? callType, BO.OpenCallFields? sortFields);

    /// <summary>
    /// Updates the status of a treatment assignment when it is completed.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer completing the treatment.</param>
    /// <param name="idAssignment">The ID of the treatment assignment being updated.</param>
    void EndOfTreatmentUpdate(int idVolunteer, int idAssignment, bool isFromSimulator = false);

    /// <summary>
    /// Updates the status of a treatment assignment when it is canceled.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer canceling the treatment.</param>
    /// <param name="idAssignment">The ID of the treatment assignment being canceled.</param>
    public void CancelOfTreatment(int CancellerId, int callId, bool isFromSimulator = false);
    //void CancelTreatmentUpdate(int idVolunteer, int idAssignment);

    /// <summary>
    /// Allows a volunteer to choose a call for treatment.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer choosing the call.</param>
    /// <param name="idAssignment">The ID of the treatment assignment to be chosen.</param>
    void ChoosingCallForTreatment(int idVolunteer, int idCall, bool isFromSimulator = false);


}
