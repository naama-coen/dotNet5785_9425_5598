namespace DalTest;
using DalApi;
using DO;

internal class Program
{
    static readonly IDal s_dal = Factory.Get;
    private static readonly Random s_rand = new();
    /// <summary>
    /// The Main function serves as the entry point of the application. It initializes the data, 
    /// then enters a loop where it displays the main menu and prompts the user to choose an option. 
    /// Depending on the user's choice, it navigates to different submenus (Volunteer, Call, Assignment, etc.), 
    /// performs data operations (initialization, displaying data, resetting data), or exits the program. 
    /// The function also catches and prints any exceptions that occur during execution.
    /// </summary>
    /// <param name="args"></param>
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
                    case (int)MainMenuOptions.Exit:
                        exit = true;
                        break;
                    case (int)MainMenuOptions.VolunteerSubMenu:
                        HandleEntitySubMenu("Volunteer");
                        break;
                    case (int)MainMenuOptions.CallSubMenu:
                        HandleEntitySubMenu("Call");
                        break;
                    case (int)MainMenuOptions.AssignmentSubMenu:
                        HandleEntitySubMenu("Assignment");
                        break;
                    case (int)MainMenuOptions.InitializeData:
                        Initialization.Do();
                        break;
                    case (int)MainMenuOptions.DisplayAllData:
                        ReadAll("Volunteer");
                        ReadAll("Call");
                        ReadAll("Assignment");
                        break;
                    case (int)MainMenuOptions.ConfigSubMenu:
                        HandleConfigSubMenu();
                        break;
                    case (int)MainMenuOptions.ResetData:
                        ResetAllData();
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
    /// The HandleEntitySubMenu function manages a CRUD (Create, Read, Update, Delete) 
    /// submenu for a specific entity type. It displays the menu, processes user input 
    /// to select an action, and executes the corresponding CRUD operation based on the 
    /// selected entity type (e.g., Volunteer, Call, Assignment).
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="entityName"></param>
    /// <param name="dal"></param>
    private static void HandleEntitySubMenu(string entityName)
    {
        while (true)
        {
            DisplayCRUDSubMenu(entityName);

            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine()!);

            switch (choice)
            {
                case (int)CRUDOptions.Exit:
                    return;

                case (int)CRUDOptions.Create:
                    switch (entityName)
                    {
                        case "Volunteer":
                            Create("Volunteer");
                            break;
                        case "Call":
                            Create("Call");
                            break;
                        case "Assignment":
                            Create("Assignment");
                            break;
                    }
                    break;

                case (int)CRUDOptions.Read:
                    switch (entityName)
                    {
                        case "Volunteer":
                            ReadById("Volunteer");
                            break;
                        case "Call":
                            ReadById("Call");
                            break;
                        case "Assignment":
                            ReadById("Assignment");
                            break;
                    }
                    break;

                case (int)CRUDOptions.ReadAll:
                    switch (entityName)
                    {
                        case "Volunteer":
                            ReadAll("Volunteer");
                            break;
                        case "Call":
                            ReadAll("Call");
                            break;
                        case "Assignment":
                            ReadAll("Assignment");
                            break;
                    }
                    break;

                case (int)CRUDOptions.Update:
                    switch (entityName)
                    {
                        case "Volunteer":
                            UpdateById("Volunteer");
                            break;
                        case "Call":
                            UpdateById("Call");
                            break;
                        case "Assignment":
                            UpdateById("Assignment");
                            break;
                    }
                    break;

                case (int)CRUDOptions.Delete:
                    switch (entityName)
                    {
                        case "Volunteer":
                            DeleteById("Volunteer");
                            break;
                        case "Call":
                            DeleteById("Call");
                            break;
                        case "Assignment":
                            DeleteById("Assignment");
                            break;
                    }
                    break;

                case (int)CRUDOptions.DeleteAll:
                    switch (entityName)
                    {
                        case "Volunteer":
                            DeleteAll("Volunteer");
                            break;
                        case "Call":
                            DeleteAll("Call");
                            break;
                        case "Assignment":
                            DeleteAll("Assignment");
                            break;
                    }
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    /// <summary>
    /// Creates a new entity (Volunteer, Call, or Assignment) by prompting the user for the relevant details 
    /// and saving it to the corresponding data access layer (`s_dal`). The function adapts based on the entity type.
    /// </summary>
    /// <param name="name">The name of the entity type to create (e.g., "Volunteer", "Call", or "Assignment").</param>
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
            int p = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Distance Type (integer):");
            int DType = int.Parse(Console.ReadLine()!);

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

            Volunteer newEntity = new Volunteer(id, FullName, Phone, Email, (Position)p, (DistanceType)DType, IsActive, MaxDistance, address, password, latitude, lontitute);
            s_dal.Volunteer.Create(newEntity);
        }

        if (name == "Call")
        {
            Console.WriteLine($"Enter Call details:");
            int id = s_rand.Next(100000000, 400000000);

            Console.WriteLine("Enter Call Type(0: InjuredAnimal, 1: AbandonedAnimal, 2: AnimalInDistress, 3: WildlifeAssistance, 4: FarmAnimalAssistance, 5: InjuredPredator, 6: AnimalFood) (leave empty to keep existing):");
            int CType = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Address (string):");
            string address = Console.ReadLine()!;

            Console.WriteLine("Enter Latitude (double):");
            double latitude = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Longitude (double):");
            double lontitute = double.Parse(Console.ReadLine()!);
            Console.WriteLine("Enter Open Time (in format yyyy-mm-dd hh:mm:ss):");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime OpenTime))
                throw new FormatException("Open Time is invalid!");

            Console.WriteLine("Enter Verbal Description (string, or leave empty for null):");
            string? VerbalDescription = Console.ReadLine();

            Console.WriteLine("Enter Max Time Finish Reading (in format yyyy-mm-dd hh:mm:ss, or leave empty for null):");
            string? maxTimeInput = Console.ReadLine();
            DateTime? MaxTimeFinishReading = string.IsNullOrWhiteSpace(maxTimeInput)
                ? null
                : DateTime.TryParse(maxTimeInput, out var parsed)
                    ? parsed
                    : throw new FormatException("Max Time Finish Reading is invalid!");

            Call newEntity = new Call(id, (CallType)CType, address, latitude, lontitute, OpenTime, VerbalDescription, MaxTimeFinishReading);
            s_dal.Call.Create(newEntity);
        }

        if (name == "Assignment")
        {
            Console.WriteLine($"Enter Assignment details:");
            int id = s_rand.Next(100000000, 400000000);

            Console.WriteLine("Enter Call ID (integer):");
            int CallId = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Volunteer ID (integer):");
            int VolunteerId = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Entry Time for Treatment (DateTime, e.g., 'YYYY-MM-DD HH:MM:SS'):");
            DateTime EntryTimeForTreatment = DateTime.Parse(Console.ReadLine()!);

            Console.WriteLine("Enter Actual Treatment End Time (DateTime, or leave empty for null):");
            string? endTimeInput = Console.ReadLine();
            DateTime? ActualTreatmentEndTime = string.IsNullOrWhiteSpace(endTimeInput) ? null : DateTime.Parse(endTimeInput);

            Console.WriteLine("Enter Treatment Finish Type (integer, or leave empty for null):");
            string? tfTypeInput = Console.ReadLine();
            TreatmentFinishType? TFType = string.IsNullOrWhiteSpace(tfTypeInput) ? null : (TreatmentFinishType)int.Parse(tfTypeInput);

            Assignment newEntity = new Assignment(id, CallId, VolunteerId, EntryTimeForTreatment, ActualTreatmentEndTime, TFType);
            s_dal.Assignment.Create(newEntity);
        }
    }

    /// <summary>
    /// Retrieves and displays an entity (Volunteer, Call, or Assignment) based on its ID. The function prompts 
    /// the user to input an ID, reads the corresponding entity from the data source, and displays its details.
    /// </summary>
    /// <param name="name">The name of the entity type to read (e.g., "Volunteer", "Call", or "Assignment").</param>
    private static void ReadById(string name)
    {
        try
        {
            Console.WriteLine("enter id to read: ");
            int id = int.Parse(Console.ReadLine()!);
            if (name == "Volunteer")
            {
                Volunteer volunteer = new Volunteer();
                volunteer = s_dal.Volunteer.Read(id);
                if (volunteer == null)
                {
                    throw new DalDoesNotExistException($"An object of type Volunteer with such an ID not exists");
                }
                Console.WriteLine(volunteer.Id + " " + volunteer.FullName + " " + volunteer.Phone + " " + volunteer.Email + " " + volunteer.p + " " + volunteer.DType + " " + volunteer.IsActive + " " + volunteer.MaxDistance + " " + volunteer.Address + " " + volunteer.PasswordHash + " " + volunteer.Latitude + " " + volunteer.Longitude);
            }
            if (name == "Call")
            {
                Call call = new Call();
                call = s_dal.Call.Read(id);
                if (call == null)
                {
                    throw new DalDoesNotExistException($"An object of type Call with such an ID not exists");
                }
                Console.WriteLine(call.Id + " " + call.Address + " " + call.Latitude + " " + call.Longitude + " " + call.CType + " " + call.OpenTime + " " + call.VerbalDescription + " " + call.MaxTimeFinishCall);

            }
            if (name == "Assignment")
            {
                Assignment assignment = new Assignment();
                assignment = s_dal.Assignment.Read(id);
                if (assignment == null)
                {
                    throw new DalDoesNotExistException($"An object of type Assignment with such an ID not exists");
                }
                Console.WriteLine(assignment.Id + " " + assignment.CallId + " " + assignment.VolunteerId + " " + assignment.TreatmentFinishType + " " + assignment.EntryTimeForTreatment + " " + assignment.ActualTreatmentEndTime);

            }
        }
        catch (DalDoesNotExistException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Retrieves and displays all entities of a specific type (Volunteer, Call, or Assignment). It fetches all 
    /// records from the data source and prints each entity's details to the console.
    /// </summary>
    /// <param name="name">The name of the entity type to read (e.g., "Volunteer", "Call", or "Assignment").</param>
    private static void ReadAll(string name)
    {
        if (name=="Volunteer")
        {
            List<Volunteer> volunteers = s_dal!.Volunteer.ReadAll().ToList();
            foreach (Volunteer volunteer in volunteers)
            {
                Console.WriteLine(volunteer.Id + " " + volunteer.FullName + " " + volunteer.Phone + " " + volunteer.Email + " " + volunteer.p + " " + volunteer.DType + " " + volunteer.IsActive + " " + volunteer.MaxDistance + " " + volunteer.Address + " " + volunteer.PasswordHash + " " + volunteer.Latitude + " " + volunteer.Longitude);
            }
        }
        if (name == "Call")
        {
            List<Call> calls = s_dal!.Call.ReadAll().ToList();
            foreach (Call call in calls)
            {
                Console.WriteLine(call.Id + " " + call.Address + " " + call.Latitude + " " + call.Longitude + " " + call.CType + " " + call.OpenTime + " " + call.VerbalDescription + " " + call.MaxTimeFinishCall);
            }
        }
        if (name == "Assignment")
        {
            List<Assignment> assignments =  s_dal!.Assignment.ReadAll().ToList();
            foreach (Assignment assignment in assignments)
            {
                Console.WriteLine(assignment.Id + " " + assignment.CallId + " " + assignment.VolunteerId + " " + assignment.TreatmentFinishType + " " + assignment.EntryTimeForTreatment + " " + assignment.ActualTreatmentEndTime);
            }
        }
    }

    /// <summary>
    /// Updates an existing entity (Volunteer, Call, or Assignment) based on the provided ID. It allows the user 
    /// to modify the properties of the entity and saves the updated entity to the corresponding data access layer.
    /// </summary>
    /// <param name="name">The name of the entity type to update (e.g., "Volunteer", "Call", or "Assignment").</param>
    private static void UpdateById(string name)
    {
        if (name == "Volunteer")
        {
            Console.WriteLine("Enter ID of Volunteer to update: ");
            int id = int.Parse(Console.ReadLine());
            Volunteer existingVolunteer = s_dal.Volunteer.Read(id);
            if (existingVolunteer == null)
            {
                Console.WriteLine("Volunteer not found!");
                return;
            }

            Console.WriteLine("Enter Full Name (leave empty to keep existing):");
            string fullNameInput = Console.ReadLine();
            string fullName = fullNameInput == null ? existingVolunteer.FullName : fullNameInput;
            Console.WriteLine("Enter Phone (leave empty to keep existing):");
            string phoneInput = Console.ReadLine();
            string phone = phoneInput == null ? existingVolunteer.Phone : phoneInput;

            Console.WriteLine("Enter Email (leave empty to keep existing):");
            string emailInput = Console.ReadLine();
            string email = emailInput == null ? existingVolunteer.Email : emailInput;

            Console.WriteLine("Enter Position(0: volunteer, 1: management): (leave empty to keep existing):");
            int? positionInput = int.Parse(Console.ReadLine());
            int? position = positionInput == null ? (int)existingVolunteer.p : positionInput;

            Console.WriteLine("Enter Distance Type(0: airDistance, 1: walkingDistance, 2: drivingDistance): (leave empty to keep existing):");
            int? distanceTypeInput = int.Parse(Console.ReadLine());
            int? distanceType = distanceTypeInput == null ? (int)existingVolunteer.DType : distanceTypeInput;

            Console.WriteLine("Enter IsActive (true/false, leave empty to keep existing):");
            string input = Console.ReadLine();
            bool isActive = string.IsNullOrWhiteSpace(input)
                ? existingVolunteer.IsActive
                : bool.TryParse(input, out var parsed)
                    ? parsed
                    : throw new FormatException("Input is invalid! Please enter 'true', 'false', or leave empty.");
            

            Console.WriteLine("Enter Max Distance (leave empty to keep existing):");
            string maxDistanceInput = Console.ReadLine();
            double? maxDistance = maxDistanceInput == null ? existingVolunteer.MaxDistance : double.Parse(maxDistanceInput);

            Console.WriteLine("Enter Address (leave empty to keep existing):");
            string addressInput = Console.ReadLine();
            string? address = addressInput == null ? existingVolunteer.Address : addressInput;

            Console.WriteLine("Enter Password (leave empty to keep existing):");
            string passwordInput = Console.ReadLine();
            string? password = passwordInput == null ? existingVolunteer.PasswordHash : passwordInput;

            Console.WriteLine("Enter Latitude (leave empty to keep existing):");
            string latitudeInput = Console.ReadLine();
            double? latitude = latitudeInput == null ? existingVolunteer.Latitude : double.Parse(latitudeInput);

            Console.WriteLine("Enter Longitude (leave empty to keep existing):");
            string longitudeInput = Console.ReadLine();
            double? longitude = longitudeInput == null ? existingVolunteer.Longitude : double.Parse(longitudeInput);

            Volunteer updatedVolunteer = new Volunteer(
                id,
                fullName,
                phone,
                email,
                (Position)position,
                (DistanceType)distanceType,
                isActive,
                maxDistance,
                address,
                password,
                latitude,
                longitude
                );
            try
            {
                s_dal.Volunteer.Update(updatedVolunteer);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        if (name == "Call")
        {
            Console.WriteLine("Enter ID of Call to update: ");
            int id = int.Parse(Console.ReadLine()!);
            Call existingCall = s_dal.Call.Read(id);
            if (existingCall == null)
            {
                Console.WriteLine("Call not found!");
                return;
            }
            Console.WriteLine("Enter Call Type(0: InjuredAnimal, 1: AbandonedAnimal, 2: AnimalInDistress, 3: WildlifeAssistance, 4: FarmAnimalAssistance, 5: InjuredPredator, 6: AnimalFood) (leave empty to keep existing):");
            int ctype = int.Parse(Console.ReadLine());
            int? cType = ctype == null ? (int)existingCall.CType : ctype;
            Console.WriteLine("Enter address (leave empty to keep existing):");
            string address = Console.ReadLine();
            string Address = address == null ? existingCall.Address : address;
            Console.WriteLine("Enter latitude (leave empty to keep existing):");
            double latitude = double.Parse(Console.ReadLine());
            double Latitude = latitude == null ? existingCall.Latitude : latitude;
            Console.WriteLine("Enter longitude (leave empty to keep existing):");
            double longitude = double.Parse(Console.ReadLine());
            double Longitude = longitude == null ? existingCall.Longitude : longitude;
            Console.WriteLine("Enter openTime (in format dd/mm/yy hh:mm:ss, leave empty to keep existing):");
            string openTimeInput = Console.ReadLine();
            DateTime OpenTime = string.IsNullOrWhiteSpace(openTimeInput)
                ? existingCall.OpenTime
                : DateTime.TryParse(openTimeInput, out var openTimeParsed)
                    ? openTimeParsed
                    : throw new FormatException("openTime is invalid!");
            
            Console.WriteLine("Enter verbalDescription (leave empty to keep existing):");
            string verbalDescription = Console.ReadLine();
            string VerbalDescription = verbalDescription == null ? existingCall.VerbalDescription : verbalDescription;
            Console.WriteLine("Enter maxTimeFinishReading (in format dd/MM/yy HH:mm:ss, leave empty to keep existing):");
            string maxTimeInput = Console.ReadLine();
            DateTime? MaxTimeFinishReading = string.IsNullOrWhiteSpace(maxTimeInput)
                ? existingCall.MaxTimeFinishCall
                : DateTime.TryParse(maxTimeInput, out var maxTimeParsed)
                    ? maxTimeParsed
                    : throw new FormatException("maxTimeFinishReading is invalid!");
              Call updateEntity = new Call(
                id,
                (CallType)cType,
                Address,
                Latitude,
                Longitude,
                OpenTime,
                VerbalDescription,
                MaxTimeFinishReading
                );
            try
            {
                s_dal.Call.Update(updateEntity);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        if (name == "Assignment")
        {
            Console.WriteLine("Enter ID of Assignment to update: ");
            int id = int.Parse(Console.ReadLine());
            Assignment existingAssignment = s_dal.Assignment.Read(id);
            if (existingAssignment == null)
            {
                Console.WriteLine("Volunteer not found!");
                return;
            }

            Console.WriteLine("Enter ID of Call: (leave empty to keep existing):");
            int callIdInput = int.Parse(Console.ReadLine());
            int callId = callIdInput == null ? existingAssignment.CallId : callIdInput;

            Console.WriteLine("Enter ID of Volunteer: (leave empty to keep existing):");
            int volunteerIdInput = int.Parse(Console.ReadLine());
            int volunteerId = volunteerIdInput == null ? existingAssignment.VolunteerId : volunteerIdInput;

            Console.WriteLine("Enter entryTimeForTreatment (in format dd/mm/yy hh:mm:ss, leave empty to keep existing):");
            string entryInput = Console.ReadLine();
            DateTime entryTimeForTreatment = string.IsNullOrWhiteSpace(entryInput)
                ? existingAssignment.EntryTimeForTreatment
                : DateTime.TryParse(entryInput, out var parsedEntry)
                    ? parsedEntry
                    : throw new FormatException("entryTimeForTreatment is invalid!");

            Console.WriteLine("Enter actualTreatmentEndTime (in format dd/mm/yy hh:mm:ss, leave empty to keep existing):");
            string endInput = Console.ReadLine();
            DateTime? actualTreatmentEndTime = string.IsNullOrWhiteSpace(endInput)
                ? existingAssignment.ActualTreatmentEndTime
                : DateTime.TryParse(endInput, out var parsedEnd)
                    ? parsedEnd
                    : throw new FormatException("actualTreatmentEndTime is invalid!");

            Console.WriteLine("Enter treatmentFinishType(0: treated, 1: selfCancellation, 2: expired): (leave empty to keep existing):");
            int? treatmentFinishTypeInput = int.Parse(Console.ReadLine());
            int? treatmentFinishType = treatmentFinishTypeInput == null ? (int)existingAssignment.TreatmentFinishType : treatmentFinishTypeInput;

            Assignment updateEntity = new Assignment(
                id,
                callId,
                volunteerId,
                entryTimeForTreatment,
                actualTreatmentEndTime,
                (TreatmentFinishType)treatmentFinishType
                );
            try
            {
                s_dal.Assignment.Update(updateEntity);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }

    /// <summary>
    /// Deletes an entity (Volunteer, Call, or Assignment) from the data source by its ID. It prompts the user to 
    /// input the ID of the entity to delete and attempts to remove it using the corresponding data access layer.
    /// </summary>
    /// <param name="name">The name of the entity type to delete (e.g., "Volunteer", "Call", or "Assignment").</param>
    private static void DeleteById(string name)
    {
        Console.WriteLine($"enter id of {name} to delete: ");
        int id = int.Parse(Console.ReadLine());
        try
        {
            if (name == "Volunteer")
                s_dal.Volunteer.Delete(id);
            else if (name == "Call")
                s_dal.Call.Delete(id);
            else if (name == "Assignment")
                s_dal.Assignment.Delete(id);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    /// <summary>
    /// Deletes all entities of a specific type (Volunteer, Call, or Assignment) from the data source.
    /// The function checks the provided type and calls the corresponding delete method for the entity.
    /// </summary>
    /// <param name="name">The name of the entity type to delete (e.g., "Volunteer", "Call", or "Assignment").</param>
    private static void DeleteAll(string name)
    {
        if (name == "Volunteer")
            s_dal.Volunteer.DeleteAll();
        else if (name == "Call")
            s_dal.Call.DeleteAll();
        else if (name == "Assignment")
            s_dal.Assignment.DeleteAll();
    }

    /// <summary>
    /// The DisplayCRUDSubMenu function displays a submenu with CRUD (Create, Read, Update, Delete) options for a specified 
    /// entity (e.g., Volunteer, Call, Assignment). It shows a list of available actions the user can choose from, including 
    /// exiting the menu, creating a new entity, viewing by ID, viewing all, updating, deleting a single entity, or deleting 
    /// all entities.
    /// </summary>
    /// <param name="entityName"></param>
    private static void DisplayCRUDSubMenu(string entityName)
    {
        Console.WriteLine($"\n{entityName} Sub-Menu:");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Create New");
        Console.WriteLine("2. View by ID");
        Console.WriteLine("3. View All");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");
        Console.WriteLine("6. Delete All");
    }

    /// <summary>
    /// The HandleConfigSubMenu function presents a configuration menu with options to manage the system clock and configuration 
    /// values. The user can choose to advance the clock by a specified amount of time (minute, hour, day, month, or year), view 
    /// the current clock, set or view specific configuration values (such as "Clock" or "RiskRange"), or reset all configuration 
    /// values. Based on the user's selection, the function performs the corresponding action, such as updating the clock or configuration 
    /// settings, and then displays appropriate messages or prompts.
    /// </summary>
    private static void HandleConfigSubMenu()
    {
        while (true)
        {
            Console.WriteLine("\nConfig Menu:");
            Console.WriteLine("0. Exit");
            Console.WriteLine("1. Advance Clock by 1 Minute");
            Console.WriteLine("2. Advance Clock by 1 Hour");
            Console.WriteLine("3. Advance Clock by 1 Day");
            Console.WriteLine("4. Advance Clock by 1 Month");
            Console.WriteLine("5. Advance Clock by 1 Year");
            Console.WriteLine("6. Show Current Clock");
            Console.WriteLine("7. Set Configuration Value");
            Console.WriteLine("8. Show Configuration Value");
            Console.WriteLine("9. Reset All Configuration Values");

            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine()!);

            switch (choice)
            {
                case (int)ConfigMenuOptions.Exit:
                    return;
                case (int)ConfigMenuOptions.AdvanceClockMinute:
                    s_dal.Config!.Clock = s_dal.Config.Clock.AddMinutes(1);
                    break;
                case (int)ConfigMenuOptions.AdvanceClockHour:
                    s_dal.Config!.Clock = s_dal.Config.Clock.AddHours(1);
                    break;
                case (int)ConfigMenuOptions.AdvanceClockDay:
                    s_dal.Config!.Clock = s_dal.Config.Clock.AddDays(1);
                    break;
                case (int)ConfigMenuOptions.AdvanceClockMonth:
                    s_dal.Config!.Clock = s_dal.Config.Clock.AddMonths(1);
                    break;
                case (int)ConfigMenuOptions.AdvanceClockYear:
                    s_dal.Config!.Clock = s_dal.Config.Clock.AddYears(1);
                    break;
                case (int)ConfigMenuOptions.ShowClock:
                    Console.WriteLine(s_dal.Config!.Clock);
                    break;
                case (int)ConfigMenuOptions.SetConfigValue:
                    Console.Write("Enter the config key (Clock/RiskRange): ");
                    string key = Console.ReadLine();

                    if (key == "Clock")
                    {
                        
                        Console.Write("Enter the new value for Clock (in format yyyy-MM-dd HH:mm:ss): ");
                        DateTime newClock = DateTime.TryParse(Console.ReadLine(), out var parsedClock)
                            ? parsedClock
                            : throw new FormatException("Clock value is invalid! Expected format: yyyy-mm-dd hh:mm:ss");

                        s_dal.Config.Clock = newClock;
                        Console.WriteLine($"Clock updated to: {s_dal.Config.Clock}");
                    }
                    else if (key == "RiskRange")
                    {
                        Console.Write("Enter the new value for RiskRange (hh:mm:ss): ");
                        TimeSpan newRiskRange = TimeSpan.Parse(Console.ReadLine());
                        s_dal.Config.RiskRange = newRiskRange;
                        Console.WriteLine($"RiskRange updated to: {s_dal.Config.RiskRange}");
                    }
                    else
                    {
                        Console.WriteLine($"The key '{key}' is not supported.");
                    }
                    break;
                case (int)ConfigMenuOptions.ShowConfigValue:
                    Console.Write("Enter the config key to view (Clock/RiskRange): ");
                    string configKey = Console.ReadLine();
                    if (configKey == "Clock")
                    {
                        Console.WriteLine($"Current value for Clock: {s_dal.Config.Clock}");
                    }
                    else if (configKey == "RiskRange")
                    {
                        Console.WriteLine($"Current value for RiskRange: {s_dal.Config.RiskRange}");
                    }
                    else
                    {
                        Console.WriteLine($"Config key '{configKey}' not supported.");
                    }
                    break;
                case (int)ConfigMenuOptions.ResetConfig:
                    s_dal.Config?.Reset();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    /// <summary>
    /// The DisplayMainMenu function displays the main menu of the application with a list of options. The user can choose to exit, access 
    /// sub-menus for Volunteers, Calls, and Assignments, initialize data, display all data, manage configurations, or reset all data. 
    /// It serves as the entry point for navigating through various functionalities in the application.
    /// </summary>
    private static void DisplayMainMenu()
    {
        Console.WriteLine("Main Menu:");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Volunteer Sub-Menu");
        Console.WriteLine("2. Call Sub-Menu");
        Console.WriteLine("3. Assignment Sub-Menu");
        Console.WriteLine("4. Initialize Data");
        Console.WriteLine("5. Display All Data");
        Console.WriteLine("6. Config Sub-Menu");
        Console.WriteLine("7. Reset All");
    }

    /// <summary>
    /// Resets all data in the application by clearing entries in the Volunteer, Call, and Assignment data stores,
    /// and restoring configuration settings to their default state.
    /// </summary>
    private static void ResetAllData()
    {
        s_dal?.ResetDB();
    }
}