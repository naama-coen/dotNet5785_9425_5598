namespace BO;

/// <summary>
/// Represents the possible positions for individuals involved in the system.
/// </summary>
public enum Position
{
    Volunteer,
    Management,
    None
}

/// <summary>
/// Represents the types of distance measurements used for the location of calls.
/// </summary>
public enum DistanceType
{
    AirDistance,
    WalkingDistance,
    DrivingDistance,
    None
}

/// <summary>
/// Represents the types of calls that can be made in the system.
/// </summary>
public enum CallType
{
    InjuredAnimal,
    AbandonedAnimal,
    AnimalInDistress,
    WildlifeAssistance,
    FarmAnimalAssistance,
    InjuredPredator,
    AnimalFood,
    None
}

/// <summary>
/// Represents the possible statuses of a call during its lifecycle.
/// </summary>
public enum Status
{
    Open,
    InTreatment,
    Closed,
    Expired,
    OpenAtRisk,
    InTreatmentOfRisk
}

/// <summary>
/// Represents the possible types of treatment finish statuses for a call.
/// </summary>
public enum TreatmentFinishType
{
    Treated,
    SelfCancellation,
    AdministratorCancellation,
    Expired
}

/// <summary>
/// Enum representing the fields by which volunteers can be sorted.
/// </summary>
public enum VolunteerSortField
{
    Id,
    FullName,
    TotalHandledCalls,
    TotalCanceledCalls,
    TotalExpiredCalls,
    None
}

/// <summary>
/// Represents the fields of the CallInList entity that can be used for filtering or sorting.
/// </summary>
public enum CallFields
{
    Id,
    CallId,
    CType,
    OpenTime,
    TotalTimeFinishCall,
    LastVolunteer,
    TotalCompletionTime,
    None
}

/// <summary>
/// Enum representing the fields by which a list of closed calls can be sorted.
/// </summary>
public enum ClosedCallFields
{
    Id,
    CallType,
    Address,
    OpenTime,
    EntryTimeForTreatment,
    ActualTreatmentEndTime,
    TFType,
    None
}

/// <summary>
/// Represents the different types of calls in the system.
/// </summary>
public enum OpenCallFields
{
    Id,
    CallType,
    VerbalDescription,
    Address,
    OpenTime,
    DistanceFromVolunteer,
    MaxTimeFinishCall,
    None
}

/// <summary>
/// Represents different time units.
/// </summary>
public enum TimeUnit
{
    Minute,
    Hour,
    Day,
    Month,
    Year
}

/// <summary>
/// Represents the main menu options available in the application.
/// </summary>
public enum MainMenuOptions
{
    Exit,
    VolunteerSubMenu,
    CallSubMenu,
    AdminSubMenu
}

/// <summary>
/// Enum representing the different volunteer options available.
/// </summary>
public enum VolunteerOptions
{
    Exit,
    Login,
    ReadAll,
    ReadById,
    Update,
    Delete,
    Create
}

/// <summary>
/// Enum representing the different call management options.
/// </summary>
public enum CallOptions
{
    Exit, 
    GetCallQuatities,
    ReadAll,
    ReadById,
    Update,
    Delete,
    Create,
    GetClosedCalls,
    GetOpenCalls,
    UpdateEndOfTreatment,
    UpdateCanceledTreatment,
    ChooseCallForTreatment
}

/// <summary>
/// Enum representing the different administrative options available.
/// </summary>
public enum AdminOptions
{
    Exit,
    GetClock,
    UpdateClock,
    GetRiskTimeFrame,
    SetRiskTimeFrame,
    ResetDB,
    InitializeDB,
}

/// <summary> 
/// 
/// </summary>
public enum VolunteerStatus
{
    All,
    Active,
    Inactive
}

/// <summary>
/// Specifies the available options for grouping data, such as calls or items in a list.
/// </summary>
public enum GroupByOptions
{
    None,
    Status,
    CallType
}