using BO;
namespace BlTest;

internal class Program
{
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    /// <summary>
    /// The entry point of the application.
    /// Manages the main menu and user interactions in a loop until the user chooses to exit.
    /// Handles different submenus based on user input.
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    static void Main(string[] args)

    {
        try
        {
            bool exit = false;
            while (!exit)
            {
                DisplayMainMenu();
                Console.Write("Enter your choice: ");
                int mainChoice = int.Parse(Console.ReadLine()!);

                switch (mainChoice)
                {
                    case (int)BO.MainMenuOptions.Exit:
                        exit = true;
                        break;
                    case (int)BO.MainMenuOptions.VolunteerSubMenu:
                        HandleVolunteerSubMenu();
                        break;
                    case (int)BO.MainMenuOptions.CallSubMenu:
                        HandleCallSubMenu();
                        break;
                    case (int)BO.MainMenuOptions.AdminSubMenu:
                        HandleAdminSubMenu();
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    /// <summary>
    /// Handles the volunteer submenu, allowing the user to perform various actions 
    /// such as login, retrieving volunteer details, updating, deleting, and creating volunteers.
    /// </summary>
    private static void HandleVolunteerSubMenu()
    {
        while (true)
        {
            DisplayVolunteerSubMenu();
            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine()!);
            switch (choice)
            {
                case (int)BO.VolunteerOptions.Exit:
                    return;
                case (int)BO.VolunteerOptions.Login:
                    Console.Write("Enter your Id and your password: ");
                    int Id = int.Parse(Console.ReadLine());
                    string pass = Console.ReadLine();
                    try
                    {
                        BO.Position position = s_bl.Volunteer.LoginSystem(Id, pass);
                        Console.WriteLine($"The user's position in the system is: {position}");
                    }
                    catch (BO.BlLoginException ex)
                    {
                        Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                        Console.WriteLine($"Message: {ex.Message}");

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Inner Exception:");
                            Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                            Console.WriteLine($"  Message: {ex.InnerException.Message}");
                        }

                        throw new BO.BlLoginException($"Login failed for volunteer: {Id}");
                    }
                    break;
                case (int)BO.VolunteerOptions.ReadAll:
                    Console.Write("Enter active of volunteer(true/false): ");
                    BO.VolunteerStatus isActive = bool.Parse(Console.ReadLine())?BO.VolunteerStatus.Active:BO.VolunteerStatus.Inactive;
                    Console.Write("Enter a field to sort the calls(0:id, 1: fullName, 2: totalHanledCalls, 3: totalCanceledCalls, 4: totalExpiredCalls):");
                    int volunteerSortField = int.Parse(Console.ReadLine());
                    
                    IEnumerable<BO.VolunteerInList> volunteerInList = s_bl.Volunteer.GetVolunteerList(isActive, (BO.VolunteerSortField)volunteerSortField);
                    foreach (var item in volunteerInList)
                    {
                        Console.WriteLine(item);
                    }
                    break;
                case (int)BO.VolunteerOptions.ReadById:
                    Console.Write("Enter Id of volunteer to read: ");
                    int id = int.Parse(Console.ReadLine());
                    try
                    {
                        BO.Volunteer volunteer = s_bl.Volunteer.GetVolunteerDetails(id);
                        Console.WriteLine($"Volunteer details for ID {id}: {volunteer}");
                    }
                    catch (BO.BlDoesNotExistException ex)
                    {
                        Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                        Console.WriteLine($"Message: {ex.Message}");

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Inner Exception:");
                            Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                            Console.WriteLine($"  Message: {ex.InnerException.Message}");
                        }

                        throw new BO.BlDoesNotExistException($"Failed to retrieve volunteer details for Id {id}");
                    }
                    break;
                case (int)BO.VolunteerOptions.Update:
                    UpdateById("Volunteer");
                    break;
                case (int)BO.VolunteerOptions.Delete:
                    DeleteById("Volunteer");
                    break;
                case (int)BO.VolunteerOptions.Create:
                    Create("Volunteer");
                    break;
            }
        }
    }

    /// <summary>
    /// Handles the call submenu, allowing the user to perform various actions 
    /// such as retrieving call details, updating, deleting, and creating calls.
    /// </summary>
    private static void HandleCallSubMenu()
    {
        while (true)
        {
            DisplayCallSubMenu();
            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine()!);
            switch (choice)
            {
                case (int)BO.CallOptions.Exit:
                    return;
                case (int)BO.CallOptions.GetCallQuatities:
                    try
                    {
                        int[] callsQuantities = s_bl.Call.GetCallsQuantities();
                        foreach (var item in callsQuantities)
                        {
                            Console.WriteLine(item);
                        }
                    }
                    catch (BO.BlDoesNotExistException ex)
                    {
                        Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                        Console.WriteLine($"Message: {ex.Message}");

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Inner Exception:");
                            Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                            Console.WriteLine($"  Message: {ex.InnerException.Message}");
                        }

                        throw new BO.BlDoesNotExistException($"Failed to get call details");
                    }
                    break;
                case (int)BO.CallOptions.ReadAll:
                    try
                    {
                        Console.WriteLine("Enter a field to filter the calls (0:id, 1: callId, 2: callType, 3: openTime, 4: totaalTimeFinishCall, 5:lastVolunteer, 6:totalCopmletionTime): ");
                        string? callFilterField = Console.ReadLine();
                        BO.CallFields? fieldFilter = !string.IsNullOrEmpty(callFilterField) ? (BO.CallFields)Enum.Parse(typeof(BO.CallFields), callFilterField) : null;
                        object? filterObj = null;
                        if (fieldFilter != null)
                        {
                            Console.WriteLine("Enter a value to the filter field: ");
                            filterObj = Console.ReadLine();
                        }
                        Console.WriteLine("Enter a field to sort the calls (0:id, 1: callId, 2: callType, 3: openTime, 4: totaalTimeFinishCall, 5:lastVolunteer, 6:totalCopmletionTime): ");
                        string? callSortField = Console.ReadLine();
                        BO.CallFields? sortFieldOC = !string.IsNullOrEmpty(callSortField) ? (BO.CallFields)Enum.Parse(typeof(BO.CallFields), callSortField) : null;
                        IEnumerable<BO.CallInList> callsInList = s_bl.Call.GetCallList(fieldFilter, filterObj, sortFieldOC);
                        foreach (var item in callsInList)
                        {
                            Console.WriteLine(item);
                        }
                        Console.WriteLine("");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    break;
                case (int)BO.CallOptions.ReadById:
                    Console.Write("Enter Id of volunteer to read: ");
                    int id = int.Parse(Console.ReadLine());
                    try
                    {
                        Call call = s_bl.Call.GetCallDetails(id);
                        Console.WriteLine($"call details for ID {id}: {call}");
                    }
                    catch (BO.BlDoesNotExistException ex)
                    {
                        Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                        Console.WriteLine($"Message: {ex.Message}");

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Inner Exception:");
                            Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                            Console.WriteLine($"  Message: {ex.InnerException.Message}");
                        }

                        throw new BO.BlDoesNotExistException($"Failed to retrieve volunteer details for Id {id}");
                    }
                    break;
                case (int)BO.CallOptions.Update:
                    UpdateById("Call");
                    break;
                case (int)BO.CallOptions.Delete:
                    DeleteById("Call");
                    break;
                case (int)BO.CallOptions.Create:
                    Create("Call");
                    break;
                case (int)BO.CallOptions.GetClosedCalls:
                    Console.Write("Enter Id of volunteer to read the closed calls: ");
                    int idVolunteerClosed = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Call Type(0: InjuredAnimal, 1: AbandonedAnimal, 2: AnimalInDistress, 3: WildlifeAssistance, 4: FarmAnimalAssistance, 5: InjuredPredator, 6: AnimalFood):");
                    string? callTypeField = Console.ReadLine();
                    BO.CallType? callTypeClosed = !string.IsNullOrEmpty(callTypeField) ? (BO.CallType)Enum.Parse(typeof(BO.CallType), callTypeField) : null;
                    Console.WriteLine("Enter a field to sort the calls(0:id, 1: callType, 2: address, 3: openTime, 4: entryTimeForTreatment, 5: actualTreatmentEndTime, 6: treatmentFinishType):");
                    int sortFieldClosed = int.Parse(Console.ReadLine());
                    IEnumerable<ClosedCallInList> closedCallInList = s_bl.Call.GetClosedCallsByVolunteer(idVolunteerClosed, callTypeClosed, (BO.ClosedCallFields)sortFieldClosed);
                    foreach (var item in closedCallInList)
                    {
                        Console.WriteLine(item);
                    }
                    if(!closedCallInList.Any())
                    {
                        Console.WriteLine($"No closed calls found with Call Type {callTypeClosed} for volunteer with Id {idVolunteerClosed}");
                    }
                    break;
                case (int)BO.CallOptions.GetOpenCalls:
                    Console.WriteLine("Enter Id of volunteer to read the open calls: ");
                    int idVolunteerOpen = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Call Type(0: InjuredAnimal, 1: AbandonedAnimal, 2: AnimalInDistress, 3: WildlifeAssistance, 4: FarmAnimalAssistance, 5: InjuredPredator, 6: AnimalFood):");
                    string? callTypeOpenField = Console.ReadLine();
                    BO.CallType? callTypeOpen = !string.IsNullOrEmpty(callTypeOpenField) ? (BO.CallType)Enum.Parse(typeof(BO.CallType), callTypeOpenField) : null;
                    Console.WriteLine("Enter a field to sort the calls(0:id, 1: callType, 2: verbalDescription, 3: address, 4: openTime, 5: distanceFromVolunteer, 6: maxTimeFinishCall):");
                    int sortFieldOpen = int.Parse(Console.ReadLine());
                    IEnumerable<BO.OpenCallInList> openCallInList = s_bl.Call.GetOpenCallsByVolunteer(idVolunteerOpen, callTypeOpen, (BO.OpenCallFields)sortFieldOpen);
                    foreach (var item in openCallInList)
                    {
                        Console.WriteLine(item);
                    }
                    break;
                case (int)BO.CallOptions.UpdateEndOfTreatment:
                    Console.Write("Enter Id of volunteer to update end of treatment: ");
                    int idVolunteerUpdateEndOfTreatment = int.Parse(Console.ReadLine());
                    Console.Write("Enter Id of call to update end of treatment: ");
                    int idCallUpdateEndOfTreatment = int.Parse(Console.ReadLine());
                    try
                    {
                        s_bl.Call.EndOfTreatmentUpdate(idVolunteerUpdateEndOfTreatment, idCallUpdateEndOfTreatment);
                    }
                    catch (BO.BlDoesNotExistException ex)
                    {
                        Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                        Console.WriteLine($"Message: {ex.Message}");

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Inner Exception:");
                            Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                            Console.WriteLine($"  Message: {ex.InnerException.Message}");
                        }

                        throw new BO.BlDoesNotExistException($"Failed to get call details");
                    }
                    break;
                case (int)BO.CallOptions.UpdateCanceledTreatment:
                    Console.Write("Enter Id of volunteer to update canceled treatment: ");
                    int idVolunteerUpdateCanceledTreatment = int.Parse(Console.ReadLine());
                    Console.Write("Enter Id of assignment to update canceled treatment: ");
                    int idAssignmentUpdateCanceledTreatment = int.Parse(Console.ReadLine());
                    try
                    {
                        s_bl.Call.CancelTreatmentUpdate(idVolunteerUpdateCanceledTreatment, idAssignmentUpdateCanceledTreatment);
                    }
                    catch (BO.BlDoesNotExistException ex)
                    {
                        Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                        Console.WriteLine($"Message: {ex.Message}");

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Inner Exception:");
                            Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                            Console.WriteLine($"  Message: {ex.InnerException.Message}");
                        }

                        throw new BO.BlDoesNotExistException($"Failed to get call details");
                    }
                    break;
                case (int)BO.CallOptions.ChooseCallForTreatment:
                    Console.Write("Enter Id of volunteer to choose call for treatment: ");
                    int idVolunteerChooseCallForTreatment = int.Parse(Console.ReadLine());
                    Console.Write("Enter Id of call to choose call for treatment: ");
                    int idCallChooseCallForTreatment = int.Parse(Console.ReadLine());
                    try
                    { 
                       s_bl.Call.ChoosingCallForTreatment(idVolunteerChooseCallForTreatment, idCallChooseCallForTreatment);
                    }
                    catch (BO.BlDoesNotExistException ex)
{
                        Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                        Console.WriteLine($"Message: {ex.Message}");

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Inner Exception:");
                            Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                            Console.WriteLine($"  Message: {ex.InnerException.Message}");
                        }

                        throw new BO.BlDoesNotExistException($"Failed to get call details");
                    }
                    catch (BO.BlAlreadyExistsException ex)
                    {
                        Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                        Console.WriteLine($"Message: {ex.Message}");

                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Inner Exception:");
                            Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                            Console.WriteLine($"  Message: {ex.InnerException.Message}");
                        }

                        throw new BO.BlDoesNotExistException($"Failed to get call details");
                    }


                    break;
            }
        }
    }

    /// <summary>
    /// Handles the admin submenu, allowing the user to perform administrative actions
    /// such as managing the system clock, risk time frame, and database operations.
    /// </summary>
    private static void HandleAdminSubMenu()
    {
        while (true)
        {
            DisplayAdminSubMenu();
            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine()!);
            switch (choice)
            {
                case (int)BO.AdminOptions.Exit:
                    return;
                case (int)BO.AdminOptions.GetClock:
                    DateTime clock = s_bl.Admin.GetClock();
                    Console.WriteLine(clock);
                    break;
                case (int)BO.AdminOptions.UpdateClock:
                    Console.Write("Enter a field in clock to update(0:minute, 1: hour, 2: day, 3: month, 4: year):");
                    int fieldClockToUpdate = int.Parse(Console.ReadLine());
                    s_bl.Admin.ForwardClock((BO.TimeUnit)fieldClockToUpdate);
                    break;
                case (int)BO.AdminOptions.GetRiskTimeFrame:
                    TimeSpan getRiskTimeFrame = s_bl.Admin.GetRiskTimeFrame();
                    Console.WriteLine(getRiskTimeFrame);
                    break;
                case (int)BO.AdminOptions.SetRiskTimeFrame:
                    Console.Write("Enter risk time frame:");
                    TimeSpan setRiskTimeFrame = TimeSpan.Parse(Console.ReadLine());
                    s_bl.Admin.SetRiskTimeFrame(setRiskTimeFrame);
                    break;
                case (int)BO.AdminOptions.ResetDB:
                    s_bl.Admin.ResetDB();
                    break;
                case (int)BO.AdminOptions.InitializeDB:
                    s_bl.Admin.InitializeDB();
                    break;
            }
        }
    }

    /// <summary>
    /// Updates an entity (Volunteer or Call) by its ID.
    /// </summary>
    /// <param name="name">The type of entity to update ("Volunteer" or "Call").</param>
    private static void UpdateById(string name)
    {
        if (name == "Volunteer")
        {
            Console.WriteLine("Enter ID of Volunteer to update: ");
            int id = int.Parse(Console.ReadLine());
            Volunteer existingVolunteer = s_bl.Volunteer.GetVolunteerDetails(id);
            if (existingVolunteer == null)
            {
                throw new BO.BlDoesNotExistException($"volunteer with Id {id} does not exist");
            }

            Console.WriteLine("Enter Full Name (leave empty to keep existing):");
            string fullName = Console.ReadLine();
            fullName = string.IsNullOrWhiteSpace(fullName) ? existingVolunteer.FullName : fullName;

            Console.WriteLine("Enter Phone (leave empty to keep existing):");
            string phone = Console.ReadLine();
            phone = string.IsNullOrWhiteSpace(phone) ? existingVolunteer.Phone : phone;

            Console.WriteLine("Enter Email (leave empty to keep existing):");
            string email = Console.ReadLine();
            email = string.IsNullOrWhiteSpace(email) ? existingVolunteer.Email : email;

            Console.WriteLine("Enter Position (0: volunteer, 1: management, leave empty to keep existing):");
            string positionInput = Console.ReadLine();
            Position position = string.IsNullOrWhiteSpace(positionInput) ? existingVolunteer.Position : (Position)int.Parse(positionInput);

            Console.WriteLine("Enter Distance Type (0: airDistance, 1: walkingDistance, 2: drivingDistance, leave empty to keep existing):");
            string distanceTypeInput = Console.ReadLine();
            DistanceType distanceType = string.IsNullOrWhiteSpace(distanceTypeInput) ? existingVolunteer.DistanceType : (DistanceType)int.Parse(distanceTypeInput);

            Console.WriteLine("Enter IsActive (true/false, leave empty to keep existing):");
            string isActiveInput = Console.ReadLine();
            bool isActive = string.IsNullOrWhiteSpace(isActiveInput) ? existingVolunteer.IsActive : bool.Parse(isActiveInput);

            Console.WriteLine("Enter Max Distance (leave empty to keep existing):");
            string maxDistanceInput = Console.ReadLine();
            double? maxDistance = string.IsNullOrWhiteSpace(maxDistanceInput) ? existingVolunteer.MaxDistance : double.Parse(maxDistanceInput);

            Console.WriteLine("Enter Address (leave empty to keep existing):");
            string address = Console.ReadLine();
            address = string.IsNullOrWhiteSpace(address) ? existingVolunteer.Address : address;

            Console.WriteLine("Enter Password (leave empty to keep existing):");
            string password = Console.ReadLine();
            password = string.IsNullOrWhiteSpace(password) ? existingVolunteer.Password : password;

            Console.WriteLine("Enter Latitude (leave empty to keep existing):");
            string latitudeInput = Console.ReadLine();
            double? latitude = string.IsNullOrWhiteSpace(latitudeInput) ? existingVolunteer.Latitude : double.Parse(latitudeInput);

            Console.WriteLine("Enter Longitude (leave empty to keep existing):");
            string longitudeInput = Console.ReadLine();
            double? longitude = string.IsNullOrWhiteSpace(longitudeInput) ? existingVolunteer.Longitude : double.Parse(longitudeInput);

            Console.WriteLine("Enter Call In Progress ID (leave empty to keep existing, enter -1 to remove):");
            string callInProgressInput = Console.ReadLine();
            BO.CallInProgress? callInProgress;

            if (string.IsNullOrWhiteSpace(callInProgressInput))
            {
                callInProgress = existingVolunteer.CallInProgress;
            }
            else if (int.TryParse(callInProgressInput, out int callId) && callId >= 0)
            {
                Console.WriteLine("Enter Call Type (0: Emergency, 1: Routine, etc.):");
                CallType callType = (CallType)int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Verbal Description (leave empty if not needed):");
                string verbalDescription = Console.ReadLine();
                verbalDescription = string.IsNullOrWhiteSpace(verbalDescription) ? null : verbalDescription;

                Console.WriteLine("Enter Address:");
                string callAddress = Console.ReadLine();

                Console.WriteLine("Enter Open Time (yyyy-MM-dd HH:mm:ss):");
                DateTime openTime = DateTime.Parse(Console.ReadLine());

                Console.WriteLine("Enter Max Time to Finish Call (yyyy-MM-dd HH:mm:ss, leave empty if not applicable):");
                string maxTimeInput = Console.ReadLine();
                DateTime? maxTimeFinishCall = string.IsNullOrWhiteSpace(maxTimeInput) ? null : DateTime.Parse(maxTimeInput);

                Console.WriteLine("Enter Call Status (0: Pending, 1: InProgress, 2: Completed):");
                Status status = (Status)int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Distance From Volunteer:");
                double distanceFromVolunteer = double.Parse(Console.ReadLine());

                callInProgress = new BO.CallInProgress
                {
                    Id = callId,
                    CallId = callId,
                    CallType = callType,
                    VerbalDescription = verbalDescription,
                    Address = callAddress,
                    OpenTime = openTime,
                    MaxTimeFinishCall = maxTimeFinishCall,
                    Status = status,
                    DistanceFromVolunteer = distanceFromVolunteer
                };
            }
            else
            {
                callInProgress = null;
            }

            Volunteer updatedVolunteer = new BO.Volunteer
            {
                Id = id,
                FullName = fullName,
                Phone = phone,
                Email = email,
                Position = position,
                DistanceType = distanceType,
                IsActive = isActive,
                MaxDistance = maxDistance,
                Address = address,
                Password = password,
                Latitude = latitude,
                Longitude = longitude,
                CallInProgress = callInProgress
            };

            try
            {
                s_bl.Volunteer.Update(updatedVolunteer.Id, updatedVolunteer);
            }
            catch (BO.BlCanNotUpdateException ex)
            {
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine("Inner Exception:");
                    Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                    Console.WriteLine($"  Message: {ex.InnerException.Message}");
                }

                throw new BO.BlCanNotUpdateException($"Can not update volunteer with Id {id}");
            }
        }

        if (name == "Call")
        {
            Console.WriteLine("Enter ID of Call to update: ");
            int id = (int.TryParse(Console.ReadLine(), out int cid)) ? cid : throw new BO.BlDoesNotExistException($"invalied id");

            Call existingCall = s_bl.Call.GetCallDetails(id);
            if (existingCall == null)
            {
                throw new BO.BlDoesNotExistException($"Call with id {id} does not exist");
            }

            Console.WriteLine("Enter Call Type(0: InjuredAnimal, 1: AbandonedAnimal, 2: AnimalInDistress, 3: WildlifeAssistance, 4: FarmAnimalAssistance, 5: InjuredPredator, 6: AnimalFood) (leave empty to keep existing):");
            string ctypeInput = Console.ReadLine();
            int? cType = string.IsNullOrWhiteSpace(ctypeInput) ? (int?)existingCall.CallType : int.Parse(ctypeInput);

            Console.WriteLine("Enter address (leave empty to keep existing):");
            string address = Console.ReadLine();
            string Address = string.IsNullOrWhiteSpace(address) ? existingCall.Address : address;

            Console.WriteLine("Enter latitude (leave empty to keep existing):");
            string latitudeInput = Console.ReadLine();
            double? Latitude = string.IsNullOrWhiteSpace(latitudeInput) ? (double?)existingCall.Latitude : double.Parse(latitudeInput);

            Console.WriteLine("Enter longitude (leave empty to keep existing):");
            string longitudeInput = Console.ReadLine();
            double? Longitude = string.IsNullOrWhiteSpace(longitudeInput) ? (double?)existingCall.Longitude : double.Parse(longitudeInput);

            Console.WriteLine("Enter openTime (leave empty to keep existing):");
            string openTimeInput = Console.ReadLine();
            DateTime? OpenTime = string.IsNullOrWhiteSpace(openTimeInput) ? (DateTime?)existingCall.OpenTime : DateTime.Parse(openTimeInput);

            Console.WriteLine("Enter verbalDescription (leave empty to keep existing):");
            string verbalDescription = Console.ReadLine();
            string VerbalDescription = string.IsNullOrWhiteSpace(verbalDescription) ? existingCall.VerbalDescription : verbalDescription;

            Console.WriteLine("Enter maxTimeFinishCall (leave empty to keep existing):");
            string maxTimeFinishCallInput = Console.ReadLine();
            DateTime? MaxTimeFinishCall = string.IsNullOrWhiteSpace(maxTimeFinishCallInput) ? existingCall.MaxTimeFinishCall : DateTime.Parse(maxTimeFinishCallInput);

            Console.WriteLine("Enter status (leave empty to keep existing):");
            string statusInput = Console.ReadLine();
            int? Status = string.IsNullOrWhiteSpace(statusInput) ? (int?)existingCall.Status : int.Parse(statusInput);

            List<CallAssignInList> updatedAssignments = new List<CallAssignInList>();

            if (existingCall.callAssignInList != null && existingCall.callAssignInList.Any())
            {
                foreach (var assignment in existingCall.callAssignInList)
                {
                    Console.WriteLine($"Updating assignment for Volunteer ID: {assignment.VolunteerId}");

                    Console.WriteLine("Enter new volunteerId (leave empty to keep existing):");
                    string volunteerIdInput = Console.ReadLine();
                    int? VolunteerId = volunteerIdInput == null ? assignment.VolunteerId : Convert.ToInt32(volunteerIdInput);

                    Console.WriteLine("Enter new fullName (leave empty to keep existing):");
                    string fullName = Console.ReadLine();
                    string FullName = string.IsNullOrWhiteSpace(fullName) ? assignment.FullName : fullName;

                    Console.WriteLine("Enter new entryTimeForTreatment (leave empty to keep existing):");
                    DateTime entryTimeForTreatment = DateTime.Parse(Console.ReadLine());
                    DateTime? EntryTimeForTreatment = entryTimeForTreatment == null ? assignment.EntryTimeForTreatment : entryTimeForTreatment;

                    Console.WriteLine("Enter new actualTreatmentEndTime (leave empty to keep existing):");
                    string actualTreatmentEndTimeInput = Console.ReadLine();
                    DateTime? ActualTreatmentEndTime = string.IsNullOrWhiteSpace(actualTreatmentEndTimeInput) ? assignment.ActualTreatmentEndTime : DateTime.Parse(actualTreatmentEndTimeInput);

                    Console.WriteLine("Enter new TreatmentFinishType (leave empty to keep existing):");
                    string treatmentFinishTypeInput = Console.ReadLine();
                    int? TreatmentFinishType = string.IsNullOrWhiteSpace(treatmentFinishTypeInput) ? (int)assignment.TreatmentFinishType : int.Parse(treatmentFinishTypeInput);

                    updatedAssignments.Add(new CallAssignInList
                    {
                        VolunteerId = VolunteerId,
                        FullName = FullName,
                        EntryTimeForTreatment = (DateTime)EntryTimeForTreatment,
                        ActualTreatmentEndTime = ActualTreatmentEndTime,
                        TreatmentFinishType = (BO.TreatmentFinishType)TreatmentFinishType
                    });
                }
            }

            BO.Call updateEntity = new BO.Call
            {
                Id = id,
                CallType = (CallType)cType,
                Address = Address,
                Latitude = Latitude ?? existingCall.Latitude,
                Longitude = Longitude ?? existingCall.Longitude,
                OpenTime = OpenTime ?? existingCall.OpenTime,
                VerbalDescription = VerbalDescription,
                MaxTimeFinishCall = MaxTimeFinishCall,
                Status = (Status)Status,
                callAssignInList = updatedAssignments.Any() ? updatedAssignments : existingCall.callAssignInList
            };

            try
            {
                s_bl.Call.Update(updateEntity.Id, updateEntity);
            }
            catch (BO.BlCanNotUpdateException e)
            {
                throw new BO.BlCanNotUpdateException("can not update this call");
            }
        }
    }

    /// <summary>
    /// Deletes an entity (Volunteer or Call) by its ID.
    /// </summary>
    /// <param name="name">The type of entity to delete ("Volunteer" or "Call").</param>
    private static void DeleteById(string name)
    {
        Console.WriteLine($"enter id of {name} to delete: ");
        int id = int.Parse(Console.ReadLine());
        try
        {
            if (name == "Volunteer")
                s_bl.Volunteer.Delete(id);
            else if (name == "Call")
                s_bl.Call.Delete(id);
        }
        catch (BO.BlCanNotDeleteException e)
        {
            Console.WriteLine($"Exception Type: {e.GetType().Name}");
            Console.WriteLine($"Message: {e.Message}");

            if (e.InnerException != null)
            {
                Console.WriteLine("Inner Exception:");
                Console.WriteLine($"  Type: {e.InnerException.GetType().Name}");
                Console.WriteLine($"  Message: {e.InnerException.Message}");
            }

            throw new BO.BlCanNotDeleteException($"Can not delete {name} with Id {id}");
        }

    }

    /// <summary>
    /// Creates a new entity (Volunteer or Call) based on user input.
    /// </summary>
    /// <param name="name">The type of entity to create ("Volunteer" or "Call").</param>
    private static void Create(string name)
    {
        if (name == "Volunteer")
        {
            Console.WriteLine($"Enter Volunteer details:");
            Console.WriteLine("Enter ID (integer):");
            int id = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Full Name (string):");
            string FullName = Console.ReadLine()!;

            Console.WriteLine("Enter Phone (string):");
            string Phone = Console.ReadLine()!;

            Console.WriteLine("Enter Email (string):");
            string Email = Console.ReadLine()!;

            Console.WriteLine("Enter Position (integer):");
            int pInput = int.Parse(Console.ReadLine()!);
            Position p = (Position)pInput;  

            Console.WriteLine("Enter Distance Type (integer):");
            int DTypeInput = int.Parse(Console.ReadLine()!);
            DistanceType DType = (DistanceType)DTypeInput;  
            
            Console.WriteLine("Is Active (true/false):");
            bool IsActive = bool.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Max Distance (double):");
            double MaxDistance = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Address (string):");
            string address = Console.ReadLine()!;

            Console.WriteLine("Enter Password (string):");
            string password = Console.ReadLine()!;

            Console.WriteLine("Enter Latitude (double):");
            double latitude = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Longitude (double):");
            double lontitute = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Current Call (true/false):");
            bool hasCall = bool.Parse(Console.ReadLine()!);
            BO.CallInProgress? CallInProgress = hasCall ? new BO.CallInProgress() : null;

            Volunteer newEntity = new Volunteer {
                Id=id,
                FullName= FullName,
                Phone= Phone,
                Email = Email,
                Position= (BO.Position)p,
                DistanceType = (BO.DistanceType)DType,
                IsActive = IsActive,
                MaxDistance = MaxDistance,
                Address= address,
                Password= password,
                Latitude= latitude,
                Longitude= lontitute,
                CallInProgress = CallInProgress
            };
            try
            {
                s_bl.Volunteer.Create(newEntity);
            }
            catch (BO.BlCanNotCreateException ex)
            {
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine("Inner Exception:");
                    Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                    Console.WriteLine($"  Message: {ex.InnerException.Message}");
                }

                throw new BO.BlCanNotCreateException($"Can not create {name}");
            }

        }

        if (name == "Call")
        {
            Console.WriteLine($"Enter Call details:");
            Random s_rand = new Random();
            int id = s_rand.Next(100000000, 400000000);

            Console.WriteLine("Enter Call Type(0: InjuredAnimal, 1: AbandonedAnimal, 2: AnimalInDistress, 3: WildlifeAssistance, 4: FarmAnimalAssistance, 5: InjuredPredator, 6: AnimalFood) (leave empty to keep existing):");
            int CType = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Address (string):");
            string address = Console.ReadLine()!;

            Console.WriteLine("Enter Latitude (double):");
            double latitude = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Longitude (double):");
            double lontitute = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Open Time (DateTime, e.g., 'YYYY-MM-DD HH:MM:SS'):");
            DateTime OpenTime = DateTime.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Verbal Description (string, or leave empty for null):");
            string? VerbalDescription = Console.ReadLine();

            Console.WriteLine("Enter Max Time Finish Call (DateTime, or leave empty for null):");
            string? maxTimeInput = Console.ReadLine();
            DateTime? MaxTimeFinishCall = string.IsNullOrWhiteSpace(maxTimeInput) ? null : DateTime.Parse(maxTimeInput);

            Call newCall = new Call
            {
                Id = id,
                CallType = (CallType)CType,
                VerbalDescription = VerbalDescription,
                Address = address,
                Latitude = latitude,
                Longitude = lontitute,
                OpenTime = OpenTime,
                MaxTimeFinishCall = MaxTimeFinishCall,
                Status = BO.Status.Open,
                callAssignInList = null
            };
            try
            {
                s_bl.Call.Create(newCall);
            }
            catch (BO.BlCanNotCreateException ex)
            {
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine("Inner Exception:");
                    Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                    Console.WriteLine($"  Message: {ex.InnerException.Message}");
                }

                throw new BO.BlCanNotCreateException("Can not create Call");
            }

        }
    }

    /// <summary>
    /// Displays the Volunteer sub-menu options to the user.
    /// </summary>
    private static void DisplayVolunteerSubMenu()
    {
        Console.WriteLine("Volunteer Sub-Menu:");
        Console.WriteLine("0. Exit:");
        Console.WriteLine("1. Login:");
        Console.WriteLine("2. Read all:");
        Console.WriteLine("3. Read by id:");
        Console.WriteLine("4. Update:");
        Console.WriteLine("5. Delete:");
        Console.WriteLine("6. Create:");
    }

    /// <summary>
    /// Displays the Call sub-menu options to the user.
    /// </summary>
    private static void DisplayCallSubMenu()
    {
        Console.WriteLine("Call Sub-Menu:");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Get calls quantities:");
        Console.WriteLine("2. Read all:");
        Console.WriteLine("3. Read by id:");
        Console.WriteLine("4. Update:");
        Console.WriteLine("5. Delete:");
        Console.WriteLine("6. Create:");
        Console.WriteLine("7. Get closed calls:");
        Console.WriteLine("8. Get open calls:");
        Console.WriteLine("9. Update end of treatment:");
        Console.WriteLine("10. Update cancel treatment:");
        Console.WriteLine("11. Choose call for treatment:");
    }

    /// <summary>
    /// Displays the Admin sub-menu options to the user.
    /// </summary>
    private static void DisplayAdminSubMenu()
    {
        Console.WriteLine("Admin Sub-Menu:");
        Console.WriteLine("0. Exit:");
        Console.WriteLine("1. Get clock:");
        Console.WriteLine("2. Update clock:");
        Console.WriteLine("3. Get risk time frame:");
        Console.WriteLine("4. Set risk time frame:");
        Console.WriteLine("5. Reset DB:");
        Console.WriteLine("6. Initialize DB:");
    }

    /// <summary>
    /// Displays the main menu options to the user, allowing them to choose between different sub-menus.
    /// </summary>
    private static void DisplayMainMenu()
    {
        Console.WriteLine("Main Menu:");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Volunteer Sub-Menu");
        Console.WriteLine("2. Call Sub-Menu");
        Console.WriteLine("3. Admin Sub-Menu");
    }
}