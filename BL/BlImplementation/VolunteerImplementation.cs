using BlApi;
using Helpers;
using System;
using System.Collections.Generic;

namespace BlImplementation;
internal class VolunteerImplementation : IVolunteer
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;
    private static readonly Random s_rand = new();

    /// <summary>
    /// Creates a new volunteer after validating their details (email, ID, address, phone, etc.).
    /// </summary>
    /// <param name="boVolunteer">The business object representing the volunteer to be created.</param>
    /// <exception cref="BO.BlValidationException">Thrown if any of the volunteer's data is invalid.</exception>
    /// <exception cref="BO.BlAlreadyExistsException">Thrown if a volunteer with the same ID already exists in the database.</exception>
    public void Create(BO.Volunteer boVolunteer)
    {
        AdminManager.ThrowOnSimulatorIsRunning();  
        if (!VolunteerManager.IsValidEmail(boVolunteer.Email))
            throw new BO.BlValidationException("Invalid email format.");
        if (!VolunteerManager.IsValidId(boVolunteer.Id.ToString()))
            throw new BO.BlValidationException("Invalid ID format.");
        if (string.IsNullOrWhiteSpace(boVolunteer.Address) || boVolunteer.Address.Length < 5)
            throw new BO.BlValidationException("Address must be at least 5 characters long.");
        if (!VolunteerManager.IsValidPhone(boVolunteer.Phone))
            throw new BO.BlValidationException("Invalid phone number format.");
        if (!VolunteerManager.IsNumeric(boVolunteer.MaxDistance.ToString()) && !VolunteerManager.IsNumeric(boVolunteer.Latitude.ToString()) && !VolunteerManager.IsNumeric(boVolunteer.Longitude.ToString()))
            throw new BO.BlValidationException("Invalid number format.");
       
        boVolunteer.Password = PasswordHelper.HashPassword(PasswordHelper.GenerateRandomPassword());
        DO.Volunteer doVolunteer = new(boVolunteer.Id, boVolunteer.FullName, boVolunteer.Phone, boVolunteer.Email, (DO.Position)boVolunteer.Position, (DO.DistanceType)boVolunteer.DistanceType, boVolunteer.IsActive, boVolunteer.MaxDistance, boVolunteer.Address, boVolunteer.Password, boVolunteer.Latitude, boVolunteer.Longitude);
        try
        {
            lock (AdminManager.BlMutex)
                _dal.Volunteer.Create(doVolunteer);
            VolunteerManager.Observers.NotifyListUpdated();
            VolunteerManager.Observers.NotifyItemUpdated(doVolunteer.Id);
            _ = updateCoordinatesForVolunteerAddressAsync(doVolunteer, _dal);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Volunteer with ID={boVolunteer.Id} already exists", ex);
        }

    }

    /// <summary>
    /// Authenticates the volunteer based on their name and retrieves their position in the system.
    /// </summary>
    /// <param name="VolunteerName">The full name of the volunteer attempting to log in.</param>
    /// <returns>The position of the volunteer in the system (e.g., management, volunteer).</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if no volunteer with the given name is found in the database.</exception>
    public BO.Position LoginSystem(int VolunteerId, string VolunteerPassword)
    {
        try
        {
            DO.Volunteer doVolunteer;
            lock (AdminManager.BlMutex)
                doVolunteer = _dal.Volunteer.Read(Volunteer => Volunteer.Id == VolunteerId);

            if (doVolunteer == null)
                throw new DO.DalDoesNotExistException($"User with Id '{VolunteerId}' does not exist");
            string hashedInput = PasswordHelper.HashPassword(VolunteerPassword);
            if (doVolunteer.PasswordHash != hashedInput)
                throw new BO.BlLoginException("Incorrect password");

            return (BO.Position)doVolunteer.p;
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"User with Id '{VolunteerId}' does not exist", ex);
        }
    }

    /// <summary>
    /// Deletes a volunteer from the system if they are not currently assigned to an active call.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer to delete.</param>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if no volunteer with the given ID exists.</exception>
    /// <exception cref="BO.BlInvalidOperationException">Thrown if the volunteer is assigned to an active call and cannot be deleted.</exception>
    public void Delete(int idVolunteer)
    {
        try
        {
            IEnumerable<DO.Assignment> assignments;
            DO.Volunteer volunteer;
            lock (AdminManager.BlMutex)
            {
                assignments = from assignment in _dal.Assignment.ReadAll()
                              where assignment.VolunteerId == idVolunteer
                              select assignment;

                volunteer = (from a in _dal.Volunteer.ReadAll()
                             where a.Id == idVolunteer
                             select a).FirstOrDefault();

                if (volunteer.p == DO.Position.Management)
                {
                    int adminCount = _dal.Volunteer.ReadAll().Count(v => v.p == DO.Position.Management);
                    if (adminCount <= 1)
                    {
                        throw new BO.BlInvalidOperationException("Cannot delete the manager because they are the only manager in the system.");
                    }
                }

            }
            if (assignments.Any())
            {
                throw new BO.BlInvalidOperationException($"Cannot delete volunteer with ID {idVolunteer} because they are assigned to call.");
            }
            else
            {
                lock (AdminManager.BlMutex)
                    _dal.Volunteer.Delete(idVolunteer);
                VolunteerManager.Observers.NotifyListUpdated();
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Volunteer with ID {idVolunteer} does not exist.", ex);
        }
    }

    /// <summary>
    /// Retrieves the detailed information of a volunteer, including their active call (if any), and statistics on their handled, canceled, and expired calls.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer whose details are to be fetched.</param>
    /// <returns>A <see cref="BO.Volunteer"/> object containing the volunteer's details, or null if the volunteer does not exist.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if no volunteer with the given ID exists.</exception>
    public BO.Volunteer? GetVolunteerDetails(int idVolunteer)
    {
        try
        {
            DO.Volunteer doVolunteer;
            IEnumerable<DO.Assignment> assignments;
            DO.Call activeCall;
            DO.Assignment activeAssignment;
            lock (AdminManager.BlMutex)
            {
                doVolunteer = _dal.Volunteer.Read(idVolunteer);
                assignments = _dal.Assignment.ReadAll().Where(a => a.VolunteerId == idVolunteer);
                activeAssignment = _dal.Assignment.ReadAll()
                    .LastOrDefault(a => a.VolunteerId == idVolunteer && a.ActualTreatmentEndTime == null);

                activeCall = activeAssignment == null ? null :
                    _dal.Call.Read(c => c.Id == activeAssignment.CallId &&
                                        CallManager.CallStatus(c.Id, activeAssignment.VolunteerId) == BO.Status.InTreatment);
            }
            BO.CallInProgress? callInProgress = null;
            if (activeCall != null)
            {
                callInProgress = new BO.CallInProgress
                {
                    Id = activeAssignment.Id,
                    CallId = activeCall.Id,
                    CallType = (BO.CallType)activeCall.CType,
                    VerbalDescription = activeCall.VerbalDescription,
                    Address = activeCall.Address,
                    OpenTime = activeCall.OpenTime,
                    MaxTimeFinishCall = activeCall.MaxTimeFinishCall,

                    Status = CallManager.CallStatus(activeCall.Id),
                    DistanceFromVolunteer = Tools.CalculateDistance(doVolunteer.Latitude, doVolunteer.Longitude, activeCall.Latitude, activeCall.Longitude, doVolunteer.DType)
                };
            }
            return new()
            {
                Id = idVolunteer,
                FullName = doVolunteer.FullName,
                CallInProgress = callInProgress,
                Phone = doVolunteer.Phone,
                Email = doVolunteer.Email,
                Address = doVolunteer.Address,
                Latitude = doVolunteer.Latitude,
                Longitude = doVolunteer.Longitude,
                Position = (BO.Position)doVolunteer.p,
                IsActive = doVolunteer.IsActive,
                MaxDistance = doVolunteer.MaxDistance,
                DistanceType = (BO.DistanceType)doVolunteer.DType,
                TotalCallsHandled = assignments.Count(),
                TotalCallsCanceled = assignments.Count(a => a.TreatmentFinishType == DO.TreatmentFinishType.SelfCancellation),
                TotalExpiredCalls = assignments.Count(a => a.TreatmentFinishType == DO.TreatmentFinishType.Expired)
            };
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Volunteer with ID={idVolunteer} does Not exist", ex);
        }
    }

    /// <summary>
    /// Updates the details of an existing volunteer in the system.
    /// </summary>
    /// <param name="idVolunteer">The ID of the volunteer to update.</param>
    /// <param name="volunteer">A <see cref="BO.Volunteer"/> object containing the updated volunteer details.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown if the user is not authorized to update the volunteer (e.g., a non-manager trying to update a volunteer's position).</exception>
    /// <exception cref="BO.BlValidationException">Thrown if any of the volunteer's details are invalid (e.g., invalid email, phone, or address).</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if the volunteer with the given ID does not exist in the system.</exception>
    /// <exception cref="BO.BlUpdateFailedException">Thrown if the update operation fails.</exception>
    public void Update(int idVolunteer, BO.Volunteer volunteer)
    {
        try
        {
            AdminManager.ThrowOnSimulatorIsRunning(); 
            if (volunteer.CallInProgress != null && volunteer.IsActive == false)
                throw new BO.BlCanNotUpdateException("You can not update volunteer with an active call to unactive.");
            if (volunteer.Id != idVolunteer && volunteer.Position != BO.Position.Management)
                throw new BO.BlAuthorizationException("You are not authorized to update this volunteer.");
            if (string.IsNullOrWhiteSpace(volunteer.FullName) || volunteer.FullName.Length < 5)
                throw new BO.BlValidationException("Name must be at least 5 characters long.");
            if (!VolunteerManager.IsValidEmail(volunteer.Email))
                throw new BO.BlValidationException("Invalid email format.");
            if (!VolunteerManager.IsValidId(volunteer.Id.ToString()))
                throw new BO.BlValidationException("Invalid ID format.");
            if (string.IsNullOrWhiteSpace(volunteer.Address) || volunteer.Address.Length < 5)
                throw new BO.BlValidationException("Address must be at least 5 characters long.");
            if (!VolunteerManager.IsValidPhone(volunteer.Phone))
                throw new BO.BlValidationException("Invalid phone number format.");
            if (!VolunteerManager.IsNumeric(volunteer.MaxDistance.ToString()) && !VolunteerManager.IsNumeric(volunteer.Latitude.ToString()) && !VolunteerManager.IsNumeric(volunteer.Longitude.ToString()))
                throw new BO.BlValidationException("Invalid number format.");
           
            if (volunteer.Password != null)
            {
                if (!PasswordHelper.IsStrongPassword(volunteer.Password))
                    throw new BO.BlValidationException("Password is not strong enough.");
                volunteer.Password = PasswordHelper.HashPassword(volunteer.Password);
            }
                DO.Volunteer existingVolunteer;
            lock (AdminManager.BlMutex)
                existingVolunteer = _dal.Volunteer.Read(idVolunteer);
            if (volunteer.Position != (BO.Position)existingVolunteer.p && volunteer.Position != BO.Position.Management)
                throw new BO.BlAuthorizationException("Only a manager can update the volunteer's position.");
            var updatedVolunteer = new DO.Volunteer
            {
                Id = volunteer.Id,
                FullName = volunteer.FullName,
                Email = volunteer.Email,
                Address = volunteer.Address,
                Phone = volunteer.Phone,
                Latitude = volunteer.Latitude,
                Longitude = volunteer.Longitude,
                p = (DO.Position)volunteer.Position,
                PasswordHash = volunteer.Password ?? existingVolunteer.PasswordHash,
                DType = (DO.DistanceType)volunteer.DistanceType,
                MaxDistance = volunteer.MaxDistance,
                IsActive = volunteer.IsActive
            };
            try
            {
                lock (AdminManager.BlMutex)
                    _dal.Volunteer.Update(updatedVolunteer);
                VolunteerManager.Observers.NotifyListUpdated();
                VolunteerManager.Observers.NotifyItemUpdated(updatedVolunteer.Id);
                _ = updateCoordinatesForVolunteerAddressAsync(updatedVolunteer, _dal);
            }
            catch
            {
                throw new BO.BlUpdateFailedException("Failed to update the volunteer.");
            }
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Volunteer with ID {idVolunteer} does not exist.", ex);
        }
    }

    /// <summary>
    /// Retrieves a list of volunteers with optional filters and sorting.
    /// </summary>
    /// <param name="isActive">Filter for volunteer's active status (optional). If null, all volunteers are returned.</param>
    /// <param name="sortField">The field by which to sort the results (optional).</param>
    /// <returns>An enumerable collection of <see cref="BO.VolunteerInList"/> representing the volunteers.</returns>
    /// <exception cref="BO.BlDoesNotExistException">Thrown if any of the database records cannot be retrieved.</exception>
    public IEnumerable<BO.VolunteerInList> GetVolunteerList(BO.VolunteerStatus isActive, BO.VolunteerSortField sortField)
    {
        IEnumerable<DO.Volunteer> volunteers;
        IEnumerable<BO.VolunteerInList> volunteerList;
        lock (AdminManager.BlMutex)
        {
            volunteers = _dal.Volunteer.ReadAll();
            volunteerList = volunteers.Select(volunteer =>
            {
                var assignments = _dal.Assignment.ReadAll().Where(a => a.VolunteerId == volunteer.Id);
                var totalCallsHandled = assignments.Count();
                var totalCallsCanceled = assignments.Count(a => a.TreatmentFinishType == DO.TreatmentFinishType.SelfCancellation);
                var totalExpiredCalls = assignments.Count(a => a.TreatmentFinishType == DO.TreatmentFinishType.Expired);
                var currentAssignment = assignments.FirstOrDefault(a => a.ActualTreatmentEndTime == null);

                return new BO.VolunteerInList
                {
                    Id = volunteer.Id,
                    FullName = volunteer.FullName,
                    IsActive = volunteer.IsActive,
                    TotalCallsHandled = totalCallsHandled,
                    TotalCallsCanceled = totalCallsCanceled,
                    TotalExpiredCalls = totalExpiredCalls,
                    CurrentCallId = currentAssignment?.CallId,
                    CurrentCallType = currentAssignment != null ? (BO.CallType)_dal.Call.Read(currentAssignment.CallId)!.CType : BO.CallType.None
                };
            }).ToList();
        }
        volunteerList = sortField switch
        {
            BO.VolunteerSortField.Id => volunteerList.OrderBy(v => v.Id),
            BO.VolunteerSortField.FullName => volunteerList.OrderBy(v => v.FullName),
            BO.VolunteerSortField.TotalHandledCalls => volunteerList.OrderByDescending(v => v.TotalCallsHandled),
            BO.VolunteerSortField.TotalCanceledCalls => volunteerList.OrderByDescending(v => v.TotalCallsCanceled),
            BO.VolunteerSortField.TotalExpiredCalls => volunteerList.OrderByDescending(v => v.TotalExpiredCalls),
            _ => volunteerList.OrderBy(v => v.Id)
        };

        if (isActive == BO.VolunteerStatus.All)
        {
            return volunteerList;
        }

        if (isActive == BO.VolunteerStatus.Active)
            volunteerList = volunteerList.Where(v => v.IsActive == true);
        else
            volunteerList = volunteerList.Where(v => v.IsActive == false);

        return volunteerList;
    }

    /// <summary>
    /// Updates the latitude and longitude of a volunteer's address using external geocoding.
    /// </summary>
    /// <param name="doVolunteer">The data object representing the volunteer, containing the address.</param>
    /// <param name="_dal">The data access layer used to update the volunteer in the database.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task updateCoordinatesForVolunteerAddressAsync(DO.Volunteer doVolunteer, DalApi.IDal _dal)
    {
        try
        {
            if (doVolunteer.Address is not null)
            {
                var loc = await Tools.GetCoordinates(doVolunteer.Address);
                if (loc is not null)
                {
                    doVolunteer = doVolunteer with { Latitude = loc.Value.Latitude, Longitude = loc.Value.Longitude };
                    lock (AdminManager.BlMutex)
                        _dal.Volunteer.Update(doVolunteer);

                    VolunteerManager.Observers.NotifyListUpdated();
                    VolunteerManager.Observers.NotifyItemUpdated(doVolunteer.Id);
                }
            }
        }
        catch { }
    }

    /// <summary>
    /// Adds a general observer to the volunteer list, which will be notified on list updates.
    /// </summary>
    /// <param name="listObserver">The action to invoke when the volunteer list is updated.</param>
    public void AddObserver(Action listObserver) =>
VolunteerManager.Observers.AddListObserver(listObserver);

    /// <summary>
    /// Adds an observer for a specific volunteer, identified by their ID.
    /// </summary>
    /// <param name="id">The ID of the specific volunteer to observe.</param>
    /// <param name="observer">The action to invoke when the specific volunteer is updated.</param>
    public void AddObserver(int id, Action observer) =>
VolunteerManager.Observers.AddObserver(id, observer);

    /// <summary>
    /// Removes a previously added general observer for the volunteer list.
    /// </summary>
    /// <param name="listObserver">The action to remove from the volunteer list observers.</param>
    public void RemoveObserver(Action listObserver) =>
VolunteerManager.Observers.RemoveListObserver(listObserver);

    /// <summary>
    /// Removes a previously added observer for a specific volunteer.
    /// </summary>
    /// <param name="id">The ID of the specific volunteer.</param>
    /// <param name="observer">The action to remove from the volunteer's observers.</param>
    public void RemoveObserver(int id, Action observer) =>
VolunteerManager.Observers.RemoveObserver(id, observer);
}