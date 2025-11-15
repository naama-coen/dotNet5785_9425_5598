namespace DalTest;
using DalApi;
using DO;
using System;
using Dal;
using Helpers;

public static class Initialization
{
    private static IDal? s_dal;
    private static readonly Random s_rand = new();
    /// <summary>
    /// Creates a list of 15 volunteers with predefined names, addresses, and locations. 
    /// Generates unique IDs, random phone numbers, emails, and other attributes such as 
    /// maximum distance, position (management or volunteer), password, and coordinates. 
    /// Adds each volunteer to the database using the `Create` method. The first volunteer 
    /// is assigned the "management" position, while the rest are assigned "volunteer."
    /// </summary>
    private static void CreateVolunteers()
    {
        string[] volunteerNames =
        { 
            "Dani Levy", "Elia Amar", "Yair Cohen", "Ariela Levin", 
            "Dina Klein", "Shira Israelof", "Chaim Miller", "Shalom Salomon",
            "Itzchak Levi", "Sara Shlomi", "Shmuel Rozner", "Rivka Azranovitz", 
            "Michal Kahan", "Eli Katz", "Shira Saban", "Rachel Malul"
        };
        (string Address, double Latitude, double Longitude)[] volunteerLocations =
        {
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הדקל 5, ראשון לציון", 31.9711234, 34.7894567),
            ("החרמון 12, תל אביב", 32.0801234, 34.7805678),
            ("הגפן 8, ירושלים", 31.7681234, 35.2134567),
            ("הנרקיסים 3, חיפה", 32.8191234, 34.9914567),
            ("הדקל 10, פתח תקווה", 32.0781234, 34.8045678),
            ("העירייה 15, באר שבע", 31.2512345, 34.7912345),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
        };
        var existingVolunteers = s_dal!.Volunteer.ReadAll().ToList();
        string[] validIdNumbers =
        {
            "100000009", "100000017", "100000025", "100000033", "100000041",
            "100000058", "100000066", "100000074", "100000082", "100000090",
            "100000108", "100000116", "100000124", "100000132", "100000140"
        };
        string[] phoneNumbers =
        {
            "0501234567", "0522345678", "0543456789", "0564567890", "0585678901",
            "0506789012", "0527890123", "0548901234", "0569012345", "0580123456",
            "0501234567", "0522345678", "0543456789", "0564567890", "0585678901"
        };

        for (int i = 0; i < 15; i++)
        {
            int id;
            do
            {
                id = int.Parse(validIdNumbers[i]);
            }
            while (existingVolunteers.Any(v => v.Id == id));
            string name = volunteerNames[i];
            string address = volunteerLocations[i].Address;
            string phone = phoneNumbers[i];
            string email = volunteerNames[i].ToLower().Replace(" ", ".") + "@gmail.com";
            double? maxDistance = s_rand.Next(10, 1000);
            DistanceType distance = DistanceType.AirDistance;
            Position position;
            if (i == 0)
            {
                position = Position.Management;
            }
            else
            {
                position = Position.Volunteer;
            }
            string password = volunteerNames[i].Replace(" ", phone+"@");
            password=PasswordHelper.HashPassword(password);
            double Latitude = volunteerLocations[i].Latitude;
            double Longitude = volunteerLocations[i].Longitude;
            bool Isactive = true;
            s_dal!.Volunteer.Create(new(id, name, phone, email, position, distance, Isactive, maxDistance, address,password, Latitude, Longitude));
        }
    }

    /// <summary>
    /// Generates a list of animal-related calls with random descriptions, locations, and start/finish times,
    /// and adds them to the database.
    /// </summary>
    private static void CreateCalls()
    {
        string[] descriptions =
        {
            "Injured cat found on a main street.",
            "Abandoned dog spotted tied in a yard.",
            "A rare escaped parrot landed on a tree.",
            "Sea turtle stuck on a polluted beach.",
            "A small fox found injured in a field.",
            "Horse stuck in deep mud.",
            "Bird with a broken wing seen in a public park.",
            "An old dog hit by a car needs help.",
            "Chick that fell from its nest needs feeding.",
            "Cow trapped in a fence.",
            "Cat stuck on a high tree.",
            "Domestic rabbit abandoned in a field.",
            "Swans trapped in a polluted lake.",
            "Small dolphin caught in a fishing net.",
            "Injured seal found on the beach.",
            "Bird fell from a nest and is injured.",
            "Baby owl found in an open field.",
            "A Neapolitan Mastiff dog stuck between rocks.",
            "Injured cat left by the roadside.",
            "Injured horse seeking a place to recover.",
            "Duck injured by a fishing net.",
            "Parrot with a broken wing near a residential area.",
            "Fox hit by a car at an intersection.",
            "Helpless songbird with severe injury.",
            "Mongoose escaped from a zoo and got injured.",
            "Sick dog wandering in an abandoned field.",
            "Wild boar hit by a car.",
            "Injured mouse looking for help.",
            "Animal in distress after an earthquake.",
            "Injured rat in a central street.",
            "Pigeon with a broken leg.",
            "Mountain horse slid down to a road.",
            "Giraffe stuck in a minefield.",
            "Young chimpanzee found in a forest.",
            "Panda seen injured in a nature reserve.",
            "Hippopotamus found in a city pool.",
            "Ferret lost its way home.",
            "Bear seen injured in the south of the country.",
            "Polar bear trapped in a fishing net.",
            "Monkey looking for food on the street.",
            "Crocodile in distress on the shore.",
            "Electric mouse searching for a quiet place.",
            "Hedgehog looking sick and tired.",
            "Mare injured during a protest.",
            "Camel stuck in the sand.",
            "Mouse harmed in a public sewer.",
            "Tiger in critical condition after a fight with a predator.",
            "Panda hurt in a forest fire.",
            "Deer killed in a road accident.",
            "Whale suffering after an incident in the ocean.",
            "Turtle in critical condition after a hazardous break.",
            "Savannah monkey unable to move its legs.",
            "Injured horse hiding under a hill."
        };
        (string Address, double Latitude, double Longitude)[] callLocations =
        {
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הדקל 5, ראשון לציון", 31.9711234, 34.7894567),
            ("החרמון 12, תל אביב", 32.0801234, 34.7805678),
            ("הגפן 8, ירושלים", 31.7681234, 35.2134567),
            ("הנרקיסים 3, חיפה", 32.8191234, 34.9914567),
            ("הדקל 10, פתח תקווה", 32.0781234, 34.8045678),
            ("העירייה 15, באר שבע", 31.2512345, 34.7912345),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הדקל 5, ראשון לציון", 31.9711234, 34.7894567),
            ("החרמון 12, תל אביב", 32.0801234, 34.7805678),
            ("הגפן 8, ירושלים", 31.7681234, 35.2134567),
            ("הנרקיסים 3, חיפה", 32.8191234, 34.9914567),
            ("הדקל 10, פתח תקווה", 32.0781234, 34.8045678),
            ("העירייה 15, באר שבע", 31.2512345, 34.7912345),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הכלנית 19, אור יהודה", 32.0311021, 34.8673573),
            ("הדקל 5, ראשון לציון", 31.9711234, 34.7894567),
            ("החרמון 12, תל אביב", 32.0801234, 34.7805678),
            ("הגפן 8, ירושלים", 31.7681234, 35.2134567),
            ("הנרקיסים 3, חיפה", 32.8191234, 34.9914567),
            ("הדקל 10, פתח תקווה", 32.0781234, 34.8045678),
            ("העירייה 15, באר שבע", 31.2512345, 34.7912345),
            ("החרמון 12, תל אביב", 32.0801234, 34.7805678),
            ("הגפן 8, ירושלים", 31.7681234, 35.2134567),
            ("הנרקיסים 3, חיפה", 32.8191234, 34.9914567),
            ("הדקל 10, פתח תקווה", 32.0781234, 34.8045678),
            ("העירייה 15, באר שבע", 31.2512345, 34.7912345),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
            ("הכרמל 20, נתניה", 32.3034567, 34.8567890),
        };
        CallType[] callTypes =
        {
            CallType.InjuredAnimal, CallType.WildlifeAssistance, CallType.AnimalInDistress, CallType.FarmAnimalAssistance,
            CallType.InjuredPredator, CallType.AnimalFood, CallType.WildlifeAssistance, CallType.InjuredAnimal,
            CallType.AnimalInDistress, CallType.FarmAnimalAssistance, CallType.InjuredAnimal, CallType.AnimalInDistress,
            CallType.WildlifeAssistance, CallType.InjuredPredator, CallType.AnimalFood, CallType.WildlifeAssistance,
            CallType.InjuredAnimal, CallType.AnimalInDistress, CallType.FarmAnimalAssistance, CallType.InjuredAnimal,
            CallType.InjuredAnimal, CallType.WildlifeAssistance, CallType.InjuredPredator, CallType.FarmAnimalAssistance,
            CallType.AnimalInDistress, CallType.WildlifeAssistance, CallType.InjuredAnimal, CallType.AnimalFood,
            CallType.InjuredAnimal, CallType.WildlifeAssistance, CallType.AnimalInDistress, CallType.InjuredPredator,
            CallType.FarmAnimalAssistance, CallType.WildlifeAssistance, CallType.InjuredAnimal, CallType.AnimalFood,
            CallType.InjuredAnimal, CallType.AnimalInDistress, CallType.FarmAnimalAssistance, CallType.WildlifeAssistance,
            CallType.InjuredAnimal, CallType.FarmAnimalAssistance, CallType.WildlifeAssistance, CallType.InjuredPredator,
            CallType.AnimalFood, CallType.InjuredAnimal, CallType.WildlifeAssistance, CallType.FarmAnimalAssistance,
            CallType.InjuredPredator
        };

        for (int i = 0; i < 49; i++)
        {
            int id = s_rand.Next(100000000, 400000000);
            CallType callType = callTypes[i];
            string description = descriptions[i];
            double latitude = callLocations[i].Latitude;
            double longitude = callLocations[i].Longitude;
            string address = callLocations[i].Address;

            DateTime start = new DateTime(s_dal!.Config.Clock.Year, s_dal!.Config.Clock.Month, s_dal!.Config.Clock.Day);
             DateTime? finish = start.AddDays(s_rand.Next(1, 30));

            s_dal!.Call.Create(new Call
            {
                Id = id,
                CType = callType,
                Address = address,
                Latitude = latitude,
                Longitude = longitude,
                VerbalDescription = description,
                OpenTime = start,
                MaxTimeFinishCall = finish
            });
        }
    }

    /// <summary>
    /// Randomly pairs volunteers with calls and creates assignments in the database.
    /// Each assignment includes treatment entry and end times, and treatment status.
    /// </summary>
    /// <exception cref="NoVolunteersOrCallsException">Thrown if there are no volunteers or calls available for assignments.</exception>
    //private static void CreateAssignments()
    //{
    //    List<Volunteer> volunteers = s_dal!.Volunteer.ReadAll().ToList();
    //    List<Call> calls = s_dal!.Call.ReadAll().ToList();

    //    if (volunteers.Count == 0 || calls.Count == 0)
    //        throw new DalNoVolunteersOrCallsException("No volunteers or calls available for assignment creation.");

    //    int numAssignments = 35;

    //    for (int i = 0; i < numAssignments; i++)
    //    {
    //        Volunteer volunteer = volunteers[s_rand.Next(volunteers.Count)];
    //        Call call = calls[s_rand.Next(calls.Count)];

    //        int assignmentId = s_rand.Next(100000000, 400000000);
    //        DateTime entryTimeForTreatment = call.OpenTime.AddMinutes(
    //            s_rand.Next(1, (int)((call.MaxTimeFinishCall ?? DateTime.Now) - call.OpenTime).TotalMinutes)
    //        );

    //        DateTime? actualTreatmentEndTime = entryTimeForTreatment.AddMinutes(s_rand.Next(15, 240));
    //        TreatmentFinishType? tfType;
    //        if (i < 5)
    //        {
    //            tfType = TreatmentFinishType.Expired;
    //        }
    //        else
    //        {
    //            tfType = actualTreatmentEndTime > call.MaxTimeFinishCall ? TreatmentFinishType.SelfCancellation : TreatmentFinishType.Treated;
    //        }
    //        s_dal.Assignment.Create(new Assignment(assignmentId, call.Id, volunteer.Id, entryTimeForTreatment, actualTreatmentEndTime, tfType));
    //    }
    //}

    private static void CreateAssignments()
    {
        // Get all volunteers and calls from DAL
        //List<Volunteer> lstV = s_dalVolunteer.ReadAll();//stage1
        //List<Call> lstC = s_dalCall.ReadAll();//stage1

        IEnumerable<Volunteer> ienumV = s_dal.Volunteer.ReadAll();//stage 2
        var lstV = ienumV.ToList();
        IEnumerable<Call> ienumC = s_dal.Call.ReadAll();//stage 2
        var lstC = ienumC.ToList();
        Random rand = new Random();

        // Function to get a random volunteer from the list
        Volunteer GetRandomVolunteer()
        {
            if (lstV.Count > 0)
            {
                int randomIndex = rand.Next(lstV.Count);
                return lstV[randomIndex];
            }
            else
            {
                return null;
            }
        }

        // Possible finish types for assignments
        TreatmentFinishType[] finishTypes = { TreatmentFinishType.Treated, TreatmentFinishType.SelfCancellation };

        // Function to get a random finish type
        TreatmentFinishType GetRandomFinishType()
        {
            int randomIndex = rand.Next(finishTypes.Length);
            return finishTypes[randomIndex];
        }

        // Loop through calls to create assignments
        int countAssignment = lstC.Count - 15;
        for (int i = 0; i < countAssignment; i++)
        {
            int idCall = lstC[i].Id;
            Volunteer volunteer = GetRandomVolunteer();

            if (volunteer == null)
            {
                continue; // Skip if no volunteer is available
            }

            int idVolunteer = volunteer.Id;
            TreatmentFinishType finishType = GetRandomFinishType();

            // Generate random time span for assignment start and finish
            int randomMinutes = rand.Next(0, 31);
            TimeSpan randomTimeSpan = TimeSpan.FromMinutes(randomMinutes);
            DateTime timeStart = lstC[i].OpenTime + randomTimeSpan;
            randomMinutes = rand.Next(15, 61);
            randomTimeSpan = TimeSpan.FromMinutes(randomMinutes);
            DateTime timeFinish = timeStart + randomTimeSpan;

            // Check if the assignment finished after the call's max time
            if (timeFinish > lstC[i].MaxTimeFinishCall)
            {
                finishType = TreatmentFinishType.Expired;
            }
            // Create the assignment in the DAL
            //s_dalAssignment!.Create(new(idCall, idVolunteer, timeStart, timeFinish, finishType));//stage 1
            s_dal!.Assignment.Create(new(0,idCall, idVolunteer, timeStart, timeFinish, finishType)); //stage 2
        }
        // s_dal!.Assignment.Create(new(1000, 781585740, timeStart, timeFinish, finishType));

    }

    /// <summary>
    /// Initializes the data by setting the provided DAL (Data Access Layer) objects,
    /// resetting the database, and then creating volunteers, calls, and assignments.
    /// Throws a `NullReferenceException` if any DAL object is null.
    /// </summary>
    /// <param name="dal">The Data Access Layer instance to be used for CRUD operations.</param>
    /// <exception cref="DalNullException">Thrown if the DAL object is null.</exception>
    public static void Do()
    {
        s_dal = DalApi.Factory.Get;
        s_dal.ResetDB();
        CreateVolunteers();
        CreateCalls();
        CreateAssignments();
    }
}

