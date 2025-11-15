namespace DO;

/// <summary>
/// Represents the type of call related to animal assistance.
/// </summary>
public enum CallType
{
    InjuredAnimal,
    AbandonedAnimal,
    AnimalInDistress,
    WildlifeAssistance,
    FarmAnimalAssistance,
    InjuredPredator,
    AnimalFood
}

/// <summary>
/// Represents the reason an assignment was concluded.
/// </summary>
public enum TreatmentFinishType
{
    Treated,
    SelfCancellation,
    AdministratorCancellation,
    Expired,
    None
}

/// <summary>
/// Represents the position or role of a user in the system.
/// </summary>
public enum Position
{
    Volunteer,
    Management
}

/// <summary>
/// Represents the type of distance calculation used in the system.
/// </summary>
public enum DistanceType
{
    AirDistance,
    WalkingDistance,
    DrivingDistance
}

/// <summary>
/// Main menu options available in the application.
/// </summary>
public enum MainMenuOptions
{
    Exit,
    VolunteerSubMenu,
    CallSubMenu,
    AssignmentSubMenu,
    InitializeData,
    DisplayAllData,
    ConfigSubMenu,
    ResetData
}

/// <summary>
/// Standard CRUD operation options.
/// </summary>
public enum CRUDOptions
{
    Exit,
    Create,
    Read,
    ReadAll,
    Update,
    Delete,
    DeleteAll
}

/// <summary>
/// Configuration menu options for clock and system settings.
/// </summary>
public enum ConfigMenuOptions
{
    Exit,
    AdvanceClockMinute,
    AdvanceClockHour,
    AdvanceClockDay,
    AdvanceClockMonth,
    AdvanceClockYear,
    ShowClock,
    SetConfigValue,
    ShowConfigValue,
    ResetConfig
}

