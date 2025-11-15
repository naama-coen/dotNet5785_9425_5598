namespace DO;

/// <summary>
/// Exception thrown when an attempt is made to create a DAL entity that already exists.
/// </summary>
[Serializable]
public class DalAlreadyExistsException : Exception
{
    public DalAlreadyExistsException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when a requested DAL entity does not exist.
/// </summary>
[Serializable]
public class DalDoesNotExistException : Exception
{
    public DalDoesNotExistException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when there are no available volunteers or calls for assignment creation.
/// </summary>
[Serializable]
public class DalNoVolunteersOrCallsException : Exception
{
    public DalNoVolunteersOrCallsException(string? message) : base(message) { }
}

/// <summary>
/// Exception thrown when a null reference is encountered where a DAL object is required.
/// </summary>
[Serializable]
public class DalNullException : Exception
{
    public DalNullException(string? message) : base(message) { }
}

/// <summary>
/// Represents an exception that is thrown when loading or creating an XML file in the data access layer fails.
/// </summary>
[Serializable]
public class DalXMLFileLoadCreateException : Exception
{
    public DalXMLFileLoadCreateException(string? message) : base(message) { }
}



