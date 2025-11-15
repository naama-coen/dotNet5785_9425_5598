namespace BO;

/// <summary>
/// Exception thrown when an attempt is made to create a Bl entity that already exists.
/// </summary>
[Serializable]
public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string? message) : base(message) { }
    public BlAlreadyExistsException(string message,Exception innerException) 
        : base(message,innerException) { }
}

/// <summary>
/// Exception thrown when a requested Bl entity does not exist.
/// </summary>
[Serializable]
public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string? message) : base(message) { }
    public BlDoesNotExistException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when there are no available volunteers or calls for assignment creation.
/// </summary>
[Serializable]
public class BlNoVolunteersOrCallsException : Exception
{
    public BlNoVolunteersOrCallsException(string? message) : base(message) { }
    public BlNoVolunteersOrCallsException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a null reference is encountered where a Bl object is required.
/// </summary>
[Serializable]
public class BlNullException : Exception
{
    public BlNullException(string? message) : base(message) { }
    public BlNullException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when there is an error loading or creating an XML file in the business logic.
/// </summary>
[Serializable]
public class BlXMLFileLoadCreateException : Exception
{
    public BlXMLFileLoadCreateException(string? message) : base(message) { }
    public BlXMLFileLoadCreateException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when there is an error with the login process in the business logic.
/// </summary>
[Serializable]
public class BlLoginException : Exception
{
    public BlLoginException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when an invalid operation is attempted in the business logic.
/// </summary>
[Serializable]
public class BlInvalidOperationException : Exception
{
    public BlInvalidOperationException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when a deletion attempt cannot be performed in the business logic.
/// </summary>
[Serializable]
public class BlCanNotDeleteException : Exception
{
    public BlCanNotDeleteException(string? message) : base(message) { }
}

/// <summary>
/// Exception that is thrown when an object in the business layer cannot be created.
/// </summary>
[Serializable]
public class BlCanNotCreateException : Exception
{
    public BlCanNotCreateException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when an update attempt cannot be performed in the business logic.
/// </summary>
[Serializable]
public class BlCanNotUpdateException : Exception
{
    public BlCanNotUpdateException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when an authorization error occurs in the business logic.
/// </summary>
[Serializable]
public class BlAuthorizationException : Exception
{
    public BlAuthorizationException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when a validation error occurs in the business logic.
/// </summary>
[Serializable]
public class BlValidationException : Exception
{
    public BlValidationException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when an update operation fails in the business logic.
/// </summary>
[Serializable]
public class BlUpdateFailedException : Exception
{
    public BlUpdateFailedException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when an operation cannot be performed because the simulator is currently running.
/// </summary>
[Serializable]
public class BLTemporaryNotAvailableException : Exception
{
    public BLTemporaryNotAvailableException(string? message) : base(message) { }
    public BLTemporaryNotAvailableException(string message, Exception innerException)
        : base(message, innerException) { }
}
