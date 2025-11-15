using BlApi;
using Helpers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;


namespace BlImplementation;

internal class CallImplementation : ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    private static readonly Random s_rand = new();

    /// <summary>
    /// Creates a new call entry in the system after validating the provided details.
    /// </summary>
    /// <param name="boCall">The business object representing the call to be created.</param>
    /// <exception cref="BO.BlValidationException">
    /// Thrown if the ID format is invalid, the address is too short, 
    /// the latitude or longitude is not numeric, the open time is after the finish time, 
    /// or if the address cannot be validated.
    /// </exception>
    /// <exception cref="BO.BlAlreadyExistsException">
    /// Thrown if a call with the same ID already exists in the system.
    /// </exception>
    public void Create(BO.Call boCall)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  
        DO.Call doCall = new(boCall.Id, (DO.CallType)boCall.CallType, boCall.Address, boCall.Latitude, boCall.Longitude, AdminManager.Now, boCall.VerbalDescription, boCall.MaxTimeFinishCall);
        if (boCall.CallType == BO.CallType.None)
            throw new BO.BlValidationException("CallType must have a value(not None).");
        if (string.IsNullOrWhiteSpace(boCall.Address) || boCall.Address.Length < 5)
            throw new BO.BlValidationException("Address must be at least 5 characters long.");
        if (!VolunteerManager.IsNumeric(boCall.Latitude.ToString()) && !VolunteerManager.IsNumeric(boCall.Longitude.ToString()))
            throw new BO.BlValidationException("Invalid number format.");
        if (boCall.OpenTime > boCall.MaxTimeFinishCall)
            throw new BO.BlValidationException("Open time must be before finish time.");
        try
        {
            lock (AdminManager.BlMutex)
                _dal.Call.Create(doCall);
            CallManager.Observers.NotifyListUpdated();
            CallManager.Observers.NotifyItemUpdated(doCall.Id);
            _ = updateCoordinatesForCallAddressAsync(doCall, _dal);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Call with ID={boCall.Id} already exists", ex);
        }
    }

    /// <summary>
    /// Deletes a call from the system if it meets the required conditions.
    /// </summary>
    /// <param name="idCall">The ID of the call to be deleted.</param>
    /// <exception cref="BO.BlCanNotDeleteException">
    /// Thrown if the call is not in an open status or if it is assigned to a volunteer.
    /// </exception>
    /// <exception cref="BO.BlDoesNotExistException">
    /// Thrown if the call with the specified ID does not exist.
    /// </exception>
    public void Delete(int idCall)
    {
        try
        {
            AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
            DO.Call callToDelete;
            bool isAssign;
            lock (AdminManager.BlMutex)
            {
                callToDelete = (from c in _dal.Call.ReadAll()
                                where c.Id == idCall
                                select c).FirstOrDefault();
                isAssign = (from a in _dal.Assignment.ReadAll()
                            where a.CallId == idCall
                            select a).Any();
            }
            if (CallManager.CallStatus(idCall) != BO.Status.Open)
            {
                throw new BO.BlCanNotDeleteException("A call in this status cannot be deleted. Only a call in the open status can be deleted.");
            }

            if (isAssign)
            {
                throw new BO.BlCanNotDeleteException("A call assigned to a volunteer cannot be deleted.");
            }
            lock (AdminManager.BlMutex)
                _dal.Call.Delete(idCall);
            CallManager.Observers.NotifyListUpdated();

        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call with ID {idCall} does not exist.", ex);
        }
    }

    /// <summary>
    /// Updates an existing call with new details after performing necessary validations.
    /// </summary>
    /// <param name="idCall">The ID of the call to be updated.</param>
    /// <param name="call">The updated call details.</param>
    /// <exception cref="BO.BlValidationException">
    /// Thrown if the ID format is invalid, the address is too short, 
    /// the latitude or longitude is not numeric, the open time is after the finish time, 
    /// or if the address cannot be validated.
    /// </exception>
    /// <exception cref="BO.BlDoesNotExistException">
    /// Thrown if the call with the specified ID does not exist.
    /// </exception>
    /// <exception cref="BO.BlUpdateFailedException">
    /// Thrown if the update operation fails.
    /// </exception>
    public void Update(int idCall, BO.Call call)
    {
        try
        {
            AdminManager.ThrowOnSimulatorIsRunning();  
            if (string.IsNullOrWhiteSpace(call.Address) || call.Address.Length < 5)
                throw new BO.BlValidationException("Address must be at least 5 characters long.");
            if (!VolunteerManager.IsNumeric(call.Latitude.ToString()) && !VolunteerManager.IsNumeric(call.Longitude.ToString()))
                throw new BO.BlValidationException("Invalid number format.");
            if (call.OpenTime > call.MaxTimeFinishCall)
                throw new BO.BlValidationException("Open time must be before finish time.");
            
            DO.Call callToUpdate;
            lock (AdminManager.BlMutex)
                callToUpdate = (from c in _dal.Call.ReadAll()
                                where c.Id == idCall
                                select c).FirstOrDefault();

            var updatedCall = new DO.Call
            {
                Id = call.Id,
                CType = (DO.CallType)call.CallType,
                Address = call.Address,
                Longitude = call.Longitude,
                Latitude = call.Latitude,
                VerbalDescription = call.VerbalDescription,
                OpenTime = call.OpenTime,
                MaxTimeFinishCall = call.MaxTimeFinishCall
            };
            try
            {
                lock (AdminManager.BlMutex)
                    _dal.Call.Update(updatedCall);
                CallManager.Observers.NotifyListUpdated();
                CallManager.Observers.NotifyItemUpdated(updatedCall.Id);
                _ = updateCoordinatesForCallAddressAsync(updatedCall, _dal);
            }
            catch
            {
                throw new BO.BlUpdateFailedException("Failed to update the call.");
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call with ID {idCall} does not exist.", ex);
        }
    }

    /// <summary>
    /// Retrieves the details of a specific call, including its assignments.
    /// </summary>
    /// <param name="idCall">The ID of the call to retrieve.</param>
    /// <returns>A <see cref="BO.Call"/> object containing the call details.</returns>
    /// <exception cref="BO.BlDoesNotExistException">
    /// Thrown if the call or an assigned volunteer does not exist.
    /// </exception>
    public BO.Call? GetCallDetails(int callId)
    {
        try
        {
            DO.Call doCall;
            IEnumerable<BO.CallAssignInList> assignmentsListForCall;
            lock (AdminManager.BlMutex)
            {
                var allAssignments = _dal.Assignment.ReadAll();
                doCall = _dal.Call.Read(callId);
                IEnumerable<DO.Assignment> doCallAsign = _dal.Assignment.ReadAll(a => a.CallId == callId);
                assignmentsListForCall = doCallAsign.Select(doCallAsign =>
                {
                    var volunteer = _dal.Volunteer.Read(doCallAsign.VolunteerId);
                    var call = _dal.Call.Read(doCallAsign.CallId);
                    return new BO.CallAssignInList
                    {
                        VolunteerId = volunteer.Id,
                        FullName = volunteer.FullName,
                        EntryTimeForTreatment = doCallAsign.EntryTimeForTreatment,
                        ActualTreatmentEndTime = doCallAsign.ActualTreatmentEndTime ?? null,
                        TreatmentFinishType = (BO.TreatmentFinishType)doCallAsign.TreatmentFinishType
                    };
                }).ToList();
            }
            BO.Status callStatus = CallManager.CallStatus(callId);
            if (doCall != null)
            {
                BO.Call boCall =
            new BO.Call
            {
                Id = doCall.Id,
                CallType = (BO.CallType)doCall.CType,
                VerbalDescription = doCall.VerbalDescription,
                Address = doCall.Address,
                Latitude = doCall.Latitude,
                Longitude = doCall.Longitude,
                OpenTime = doCall.OpenTime,
                MaxTimeFinishCall = doCall.MaxTimeFinishCall,
                Status = callStatus,
                callAssignInList = assignmentsListForCall.ToList()
            };
                return boCall;
            }
            else
            {
                throw new BO.BlDoesNotExistException($"call with ID={callId} isn't exists");

            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"call with ID={callId} isn't exists", ex);
        }
    }

    /// <summary>
    /// Retrieves a list of calls with optional filtering and sorting based on the provided parameters.
    /// </summary>
    /// <param name="filterField">The field to filter the calls by.</param>
    /// <param name="filterValue">The value to filter the calls by.</param>
    /// <param name="sortField">The field to sort the calls by.</param>
    /// <returns>An IEnumerable of <see cref="BO.CallInList"/> objects representing the filtered and sorted list of calls.</returns>
    public IEnumerable<BO.CallInList> GetCallList(BO.CallFields? filterField, object? filterValue, BO.CallFields? sortField)
    {
        IEnumerable<DO.Call> doCalls;
        lock (AdminManager.BlMutex)
            doCalls = _dal.Call.ReadAll();

        if (filterField != null && filterValue is string strValue)
        {
            filterValue = filterField switch
            {
                BO.CallFields.Id or BO.CallFields.CallId =>
                    int.TryParse(strValue, out var i) ? i : null,

                BO.CallFields.CType =>
                    Enum.TryParse(typeof(BO.CallType), strValue, out var ct) ? ct : null,

                BO.CallFields.OpenTime =>
                    DateTime.TryParseExact(strValue, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) ? dt : null,

                BO.CallFields.TotalCompletionTime or BO.CallFields.TotalTimeFinishCall =>
                    TimeSpan.TryParse(strValue, out var ts) ? ts : null,

                BO.CallFields.LastVolunteer =>
                    strValue,

                _ => filterValue
            };
        }

        IEnumerable<BO.CallInList> boCallsList;
        lock (AdminManager.BlMutex)
        {
            boCallsList = doCalls.Select(call =>
            {
                var assignments = _dal.Assignment.ReadAll(a => a.CallId == call.Id);
                var lastAssignment = assignments.OrderByDescending(a => a.EntryTimeForTreatment).FirstOrDefault();
                var lastVolunteer = lastAssignment != null
                    ? _dal.Volunteer.ReadAll().FirstOrDefault(v => v.Id == lastAssignment.VolunteerId)
                    : null;
                TimeSpan? totalCompletionTime = (call.MaxTimeFinishCall != null && call.OpenTime != null)
                    ? call.MaxTimeFinishCall - call.OpenTime
                    : null;

                return new BO.CallInList
                {
                    Id = call.Id,
                    CallId = call.Id,
                    CallType = (BO.CallType)call.CType,
                    OpenTime = call.OpenTime,
                    TotalTimeFinishCall = call.MaxTimeFinishCall - AdminManager.Now,
                    LastVolunteer = lastVolunteer?.FullName,
                    TotalCompletionTime = totalCompletionTime,
                    Status = CallManager.CallStatus(call.Id),
                    TotalAllocations = assignments.Count()
                };
            }).ToList();
        }
        if (filterField != null && filterValue != null)
        {
            boCallsList = filterField switch
            {
                BO.CallFields.Id => boCallsList.Where(v => filterValue is int id && v.Id == id),
                BO.CallFields.CallId => boCallsList.Where(c => filterValue is int callId && c.CallId == callId),
                BO.CallFields.CType => boCallsList.Where(c => filterValue is BO.CallType callType && c.CallType == callType),
                BO.CallFields.OpenTime => boCallsList.Where(c => filterValue is DateTime openTime && c.OpenTime == openTime),
                BO.CallFields.TotalCompletionTime => boCallsList.Where(c => filterValue is TimeSpan totalCompletionTime && c.TotalCompletionTime == totalCompletionTime),
                BO.CallFields.LastVolunteer => boCallsList.Where(c => filterValue is string volunteer && c.LastVolunteer == volunteer),
                BO.CallFields.TotalTimeFinishCall => boCallsList.Where(c => filterValue is TimeSpan totalTimeFinishCall && c.TotalTimeFinishCall == totalTimeFinishCall),
                _ => boCallsList
            };
        }

        if (sortField != null)
        {
            boCallsList = sortField switch
            {
                BO.CallFields.Id => boCallsList.OrderBy(c => c.Id),
                BO.CallFields.CallId => boCallsList.OrderBy(c => c.CallId),
                BO.CallFields.CType => boCallsList.OrderBy(c => c.CallType),
                BO.CallFields.OpenTime => boCallsList.OrderBy(c => c.OpenTime),
                BO.CallFields.TotalCompletionTime => boCallsList.OrderBy(c => c.TotalCompletionTime),
                BO.CallFields.LastVolunteer => boCallsList.OrderBy(c => c.LastVolunteer),
                BO.CallFields.TotalTimeFinishCall => boCallsList.OrderBy(c => c.TotalTimeFinishCall),
                _ => boCallsList
            };
        }
        else
        {
            boCallsList = boCallsList.OrderBy(c => c.Id);
        }

        return boCallsList;
    }

    /// <summary>
    /// Cancels the treatment update for a specific assignment by a volunteer, based on their authorization and the assignment's status.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer attempting to cancel the treatment.</param>
    /// <param name="idAssignment">The ID of the assignment to be updated.</param>
    /// <exception cref="BO.BlAuthorizationException">
    /// Thrown if the volunteer is not authorized to cancel the treatment (e.g., not the assigned volunteer or not in the correct position).
    /// </exception>
    /// <exception cref="BO.BlInvalidOperationException">
    /// Thrown if the assignment has already been completed and cannot be canceled.
    /// </exception>
    /// <exception cref="BO.BlDoesNotExistException">
    /// Thrown if either the assignment or volunteer does not exist.
    /// </exception>
    public void CancelOfTreatment(int CancellerId, int callId, bool isFromSimulator = false)
    {
        if (!isFromSimulator)
            AdminManager.ThrowOnSimulatorIsRunning();
        DO.Assignment? doAssignment;
        DO.Volunteer doVolunteer;
        lock (AdminManager.BlMutex)
            doAssignment = _dal.Assignment.ReadAll(a => a.CallId == callId).LastOrDefault();
        if (doAssignment.TreatmentFinishType != DO.TreatmentFinishType.None)
        {
            return;
        }
        lock (AdminManager.BlMutex)
            doVolunteer = _dal.Volunteer.Read(CancellerId)!;
        try
        {
            if (doAssignment == null)
                throw new BO.BlDoesNotExistException($"Assignment with ID={doAssignment.Id} does not exist.");
            if (doAssignment.VolunteerId != CancellerId && doVolunteer.p != DO.Position.Management || doAssignment.ActualTreatmentEndTime != null || doAssignment.TreatmentFinishType != DO.TreatmentFinishType.None)
            {
                throw new BO.BlCanNotDeleteException($"Assignment with ID={doAssignment.Id} cannot be completed.");
            }
            else
            {
                DO.TreatmentFinishType finishType = doVolunteer.p == DO.Position.Volunteer ? DO.TreatmentFinishType.SelfCancellation : DO.TreatmentFinishType.AdministratorCancellation;
                DO.Assignment copyAssignment = doAssignment with { ActualTreatmentEndTime = AdminManager.Now, TreatmentFinishType = finishType };
                lock (AdminManager.BlMutex)
                    _dal.Assignment.Update(copyAssignment);
            }
        }
        catch (BO.BlDoesNotExistException)
        {
            throw;
        }
        catch (BO.BlCanNotDeleteException)
        {
            throw;
        }
    }

    /// <summary>
    /// Assigns a volunteer to a call for treatment, ensuring no existing open assignments and that the call is still valid.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer selecting the call for treatment.</param>
    /// <param name="idCall">The ID of the call to be assigned.</param>
    /// <exception cref="BO.BlInvalidOperationException">
    /// Thrown if the call is already being handled by another volunteer or if the call has expired.
    /// </exception>
    /// <exception cref="BO.BlDoesNotExistException">
    /// Thrown if either the call or volunteer does not exist.
    /// </exception>
    public void ChoosingCallForTreatment(int idVolunteer, int idCall, bool isFromSimulator = false)
    {
        try
        {
            if (!isFromSimulator)
                AdminManager.ThrowOnSimulatorIsRunning();
            DO.Call call;
            DO.Volunteer volunteer;
            IEnumerable<DO.Assignment> existingAssignments;
            lock (AdminManager.BlMutex)
            {
                call = _dal.Call.Read(idCall);
                volunteer = _dal.Volunteer.Read(idVolunteer);
                existingAssignments = _dal.Assignment.ReadAll(a => a.CallId == idCall);
            }
            bool volunteerTakedAssignment = existingAssignments.Any(a => a.VolunteerId == idVolunteer);
            if (volunteerTakedAssignment)
            {
                throw new BO.BlAlreadyExistsException($"This call is already taken by volunteer with ID {idVolunteer}.");
            }
            if (CallManager.CallStatus(idCall) == BO.Status.Expired)
            {
                throw new BO.BlInvalidOperationException("This call has expired and cannot be assigned.");
            }
            DO.Assignment newAssignment = new DO.Assignment
            {
                VolunteerId = idVolunteer,
                CallId = idCall,
                EntryTimeForTreatment = AdminManager.Now,
                ActualTreatmentEndTime = null,
                TreatmentFinishType = null
            };
            lock (AdminManager.BlMutex)
                _dal.Assignment.Create(newAssignment);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call with ID {idCall} or Volunteer with ID {idVolunteer} does not exist.", ex);
        }
    }

    /// <summary>
    /// Updates the assignment to mark the treatment as completed by the volunteer, ensuring that the assignment is in an open state and not already closed.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer completing the treatment.</param>
    /// <param name="idAssignment">The ID of the assignment to be updated.</param>
    /// <exception cref="BO.BlCanNotUpdateException">
    /// Thrown if the volunteer does not have permission to close the assignment.
    /// </exception>
    /// <exception cref="BO.BlInvalidOperationException">
    /// Thrown if the assignment is already closed or not in an open state.
    /// </exception>
    /// <exception cref="BO.BlDoesNotExistException">
    /// Thrown if the assignment does not exist.
    /// </exception>
    public void EndOfTreatmentUpdate(int idVolunteer, int idCall, bool isFromSimulator = false)
    {
        try
        {
            if (!isFromSimulator)
                AdminManager.ThrowOnSimulatorIsRunning();
            DO.Assignment? assignment;
            lock (AdminManager.BlMutex)
                assignment = _dal.Assignment.Read(a => a.VolunteerId == idVolunteer && a.CallId == idCall);

            if (assignment == null)
            {
                throw new BO.BlDoesNotExistException($"Assignment for Call ID {idCall} and Volunteer ID {idVolunteer} does not exist.");
            }

            if (assignment.VolunteerId != idVolunteer)
            {
                throw new BO.BlAuthorizationException("The volunteer does not have permission to close this assignment.");
            }

            if (assignment.ActualTreatmentEndTime != null)
            {
                throw new BO.BlInvalidOperationException("This assignment has already been closed.");
            }

            assignment = assignment with
            {
                ActualTreatmentEndTime = AdminManager.Now,
                TreatmentFinishType = DO.TreatmentFinishType.Treated
            };
            lock (AdminManager.BlMutex)
                _dal.Assignment.Update(assignment);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating assignment: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Retrieves a list of closed calls assigned to a specific volunteer, with optional filtering by call type and sorting by specified fields.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer whose closed calls are being retrieved.</param>
    /// <param name="callType">Optional filter for the call type (e.g., emergency, routine).</param>
    /// <param name="sortFields">The field by which to sort the returned list of closed calls.</param>
    /// <returns>An IEnumerable of <see cref="BO.ClosedCallInList"/> objects representing the closed calls assigned to the volunteer.</returns>
    public IEnumerable<BO.ClosedCallInList> GetClosedCallsByVolunteer(int idVolunteer, BO.CallType? callType, BO.ClosedCallFields? sortFields)
    {
        IEnumerable<DO.Assignment> myAssignments;
        IEnumerable<DO.Call> closedCalls;
        lock (AdminManager.BlMutex)
        {
            myAssignments = _dal.Assignment.ReadAll(a => a.VolunteerId == idVolunteer);

            closedCalls = myAssignments
                .Select(a => _dal.Call.Read(a.CallId))
                .Where(call => CallManager.CallStatus(call.Id) == BO.Status.Closed);
        }
        if (callType != BO.CallType.None)
        {
            closedCalls = closedCalls.Where(c => (BO.CallType)c.CType == callType);
        }
        IEnumerable<BO.ClosedCallInList> myClosedCalls;
        lock (AdminManager.BlMutex)
        {
            myClosedCalls = closedCalls.Select(call =>
            new BO.ClosedCallInList
            {
                Id = call.Id,
                CallType = (BO.CallType)call.CType,
                Address = call.Address,
                OpenTime = call.OpenTime,
                EntryTimeForTreatment = myAssignments.FirstOrDefault(a => a.CallId == call.Id)?.EntryTimeForTreatment ?? default(DateTime),
                ActualTreatmentEndTime = call.MaxTimeFinishCall ?? default(DateTime),
                TFType = (BO.TreatmentFinishType?)myAssignments.FirstOrDefault(a => a.CallId == call.Id)?.TreatmentFinishType ?? default(BO.TreatmentFinishType)
            }).ToList();
        }
        if (sortFields != BO.ClosedCallFields.None)
        {
            myClosedCalls = sortFields switch
            {
                BO.ClosedCallFields.Id => myClosedCalls.OrderBy(c => c.Id),
                BO.ClosedCallFields.CallType => myClosedCalls.OrderBy(c => c.CallType),
                BO.ClosedCallFields.Address => myClosedCalls.OrderBy(c => c.Address),
                BO.ClosedCallFields.OpenTime => myClosedCalls.OrderBy(c => c.OpenTime),
                BO.ClosedCallFields.EntryTimeForTreatment => myClosedCalls.OrderBy(c => c.EntryTimeForTreatment),
                BO.ClosedCallFields.ActualTreatmentEndTime => myClosedCalls.OrderBy(c => c.ActualTreatmentEndTime),
                BO.ClosedCallFields.TFType => myClosedCalls.OrderBy(c => c.TFType),
                _ => myClosedCalls
            };
        }
        else
        {
            myClosedCalls = myClosedCalls.OrderBy(c => c.Id);
        }

        return myClosedCalls;
    }

    /// <summary>
    /// Retrieves a list of open calls assigned to a specific volunteer, with optional filtering by call type and sorting by specified fields.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer whose open calls are being retrieved.</param>
    /// <param name="callType">Optional filter for the call type (e.g., emergency, routine).</param>
    /// <param name="sortFields">The field by which to sort the returned list of open calls.</param>
    /// <returns>An IEnumerable of <see cref="BO.OpenCallInList"/> objects representing the open calls assigned to the volunteer.</returns>
    public IEnumerable<BO.OpenCallInList> GetOpenCallsByVolunteer(int idVolunteer, BO.CallType? callType, BO.OpenCallFields? sortFields)
    {
        DO.Volunteer volunteer;
        IEnumerable<DO.Call> openCalls;
        IEnumerable<BO.OpenCallInList> myOpenCalls;
        lock (AdminManager.BlMutex)
        {
            volunteer = _dal.Volunteer.Read(idVolunteer); 

            openCalls = _dal.Call.ReadAll()
                .Select(call => new { Call = call, Status = CallManager.CallStatus(call.Id) })
                .Where(c => c.Status == BO.Status.Open || c.Status == BO.Status.OpenAtRisk)
                .Select(c => c.Call);

            if (callType != BO.CallType.None)
            {
                openCalls = openCalls.Where(c => (BO.CallType)c.CType == callType);
            }

            myOpenCalls = openCalls.Select(call =>
                {
                    double distance = Tools.CalculateDistance(volunteer.Latitude, volunteer.Longitude, call.Latitude, call.Longitude, volunteer.DType);

                    return new BO.OpenCallInList
                    {
                        Id = call.Id,
                        CallType = (BO.CallType)call.CType,
                        VerbalDescription = call.VerbalDescription,
                        Address = call.Address,
                        OpenTime = call.OpenTime,
                        MaxTimeFinishCall = call.MaxTimeFinishCall,
                        DistanceFromVolunteer = distance
                    };
                })
                .Where(call => call.DistanceFromVolunteer <= volunteer.MaxDistance);
        }
        myOpenCalls = sortFields switch
        {
            BO.OpenCallFields.CallType => myOpenCalls.OrderBy(c => c.CallType),
            BO.OpenCallFields.VerbalDescription => myOpenCalls.OrderBy(c => c.VerbalDescription),
            BO.OpenCallFields.Address => myOpenCalls.OrderBy(c => c.Address),
            BO.OpenCallFields.OpenTime => myOpenCalls.OrderBy(c => c.OpenTime),
            BO.OpenCallFields.DistanceFromVolunteer => myOpenCalls.OrderBy(c => c.DistanceFromVolunteer),
            BO.OpenCallFields.MaxTimeFinishCall => myOpenCalls.OrderBy(c => c.MaxTimeFinishCall),
            _ => myOpenCalls.OrderBy(c => c.Id)
        };

        return myOpenCalls.ToList();
    }

    /// <summary>
    /// Retrieves a list of calls with detailed information, optionally filtered by a specific status.
    /// </summary>
    /// <param name="statusFilter">
    /// Optional filter for the call status (e.g., Open, Closed, InTreatment, etc.).
    /// If null, all calls will be returned regardless of status.
    /// </param>
    /// <returns>
    /// An <see cref="IEnumerable{BO.CallInList}"/> containing calls matching the status filter,
    /// with enriched details such as last volunteer, total treatment time, status, and number of allocations.
    /// </returns>
    public IEnumerable<BO.CallInList> GetCallsByStatus(BO.Status? statusFilter)
    {
        IEnumerable<DO.Call> doCalls;
        IEnumerable<BO.CallInList> boCallsList;
        lock (AdminManager.BlMutex)
        {
            doCalls = _dal.Call.ReadAll();

            boCallsList = doCalls
            .Where(call => statusFilter == null || CallManager.CallStatus(call.Id) == statusFilter)
            .Select(call =>
            {
                var assignments = _dal.Assignment.ReadAll(a => a.CallId == call.Id);
                var lastAssignment = assignments.OrderByDescending(a => a.EntryTimeForTreatment).FirstOrDefault();
                var lastVolunteer = lastAssignment != null
                    ? _dal.Volunteer.ReadAll().FirstOrDefault(v => v.Id == lastAssignment.VolunteerId)
                    : null;

                TimeSpan? totalCompletionTime = (call.MaxTimeFinishCall != null && call.OpenTime != null)
                    ? call.MaxTimeFinishCall - call.OpenTime
                    : null;

                return new BO.CallInList
                {
                    Id = call.Id,
                    CallId = call.Id,
                    CallType = (BO.CallType)call.CType,
                    OpenTime = call.OpenTime,
                    TotalTimeFinishCall = call.MaxTimeFinishCall - AdminManager.Now,
                    LastVolunteer = lastVolunteer?.FullName,
                    TotalCompletionTime = totalCompletionTime,
                    Status = CallManager.CallStatus(call.Id),
                    TotalAllocations = assignments.Count()
                };
            }).ToList();
        }
        return boCallsList;
    }

    /// <summary>
    /// Retrieves the quantity of calls grouped by their status (e.g., open, closed, etc.).
    /// </summary>
    /// <returns>An array of integers representing the count of calls for each status, where the index corresponds to the status code.</returns>
    public int[] GetCallsQuantities()
    {
        try
        {
            IEnumerable<DO.Call> calls;
            lock (AdminManager.BlMutex)
                calls = _dal.Call.ReadAll();

            var groupedCalls = from call in calls
                               group call by CallManager.CallStatus(call.Id) into statusGroup
                               select new { Status = (int)statusGroup.Key, Count = statusGroup.Count() };


            int[] statusQuantities = new int[6];

            foreach (var call in groupedCalls)
            {
                statusQuantities[call.Status] = call.Count;
            }
            return statusQuantities;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException(ex.Message);
        }
    }

    /// <summary>
    /// Updates the latitude and longitude of a call's address using external geocoding.
    /// </summary>
    /// <param name="doCall">The data object representing the call, containing the address.</param>
    /// <param name="_dal">The data access layer used to update the call in the database.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task updateCoordinatesForCallAddressAsync(DO.Call doCall, DalApi.IDal _dal)
    {
        try
        {
            if (doCall.Address is not null)
            {
                var loc = await Tools.GetCoordinates(doCall.Address);
                if (loc is not null)
                {
                    var updatedCall = doCall with { Latitude = loc.Value.Latitude, Longitude = loc.Value.Longitude };
                    lock (AdminManager.BlMutex)
                        _dal.Call.Update(updatedCall);

                    CallManager.Observers.NotifyListUpdated();
                    CallManager.Observers.NotifyItemUpdated(updatedCall.Id);
                }
            }
        }
        catch { }
    }

    /// <summary>
    /// Adds a general observer to the call list, which will be notified on list updates.
    /// </summary>
    /// <param name="listObserver">The action to invoke when the call list is updated.</param>
    public void AddObserver(Action listObserver) =>
CallManager.Observers.AddListObserver(listObserver);

    /// <summary>
    /// Adds a general observer to the call list, which will be notified on list updates.
    /// </summary>
    /// <param name="listObserver">The action to invoke when the call list is updated.</param>
    public void AddObserver(int id, Action observer) =>
CallManager.Observers.AddObserver(id, observer);

    /// <summary>
    /// Removes a previously added general observer for the call list.
    /// </summary>
    /// <param name="listObserver">The action to remove from the call list observers.</param>
    public void RemoveObserver(Action listObserver) =>
CallManager.Observers.RemoveListObserver(listObserver);

    /// <summary>
    /// Removes a previously added observer for a specific call.
    /// </summary>
    /// <param name="id">The ID of the specific call.</param>
    /// <param name="observer">The action to remove from the call's observers.</param>
    public void RemoveObserver(int id, Action observer) =>
CallManager.Observers.RemoveObserver(id, observer);
}