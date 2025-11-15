namespace Dal;
using DalApi;
using DO;
using System.Runtime.CompilerServices;

internal class VolunteerImplementation : IVolunteer
{
    /// <summary>
    /// Adds a new volunteer to the data source.
    /// Throws an exception if a volunteer with the same ID already exists.
    /// </summary>
    /// <param name="item">The volunteer object to be added.</param>
    /// <exception cref="Exception">Thrown if a volunteer with the same ID already exists.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Volunteer item)
    {
        if (Read(v => v.Id == item.Id) != null)
            throw new DalAlreadyExistsException($"Volunteer with ID {item.Id} already exists.");
        if (item.PasswordHash is not null)
        {
            if (!Helpers.PasswordHelper.IsStrongPassword(item.PasswordHash))
                throw new FormatException("Password is not strong enough.");

            item = item with { PasswordHash = Helpers.PasswordHelper.HashPassword(item.PasswordHash) };
        }

        DataSource.Volunteers.Add(item);
    }

    /// <summary>
    /// Retrieves the first volunteer with the specified ID from the data source.
    /// </summary>
    /// <param name="id">The ID of the volunteer to retrieve.</param>
    /// <returns>The volunteer with the specified ID, or null if no matching volunteer is found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(int id)
    {

        Volunteer? volunteer = DataSource.Volunteers.FirstOrDefault(item => item.Id == id);
        if (volunteer == null)
        {
            throw new DalDoesNotExistException($"An object of type Volunteer with ID {id} does not exist.");
        }
        return volunteer;

    }

    /// <summary>
    /// Retrieves the first volunteer that matches the specified filter condition, or the first volunteer in the list if no filter is provided.
    /// </summary>
    /// <param name="filter">An optional function to filter the volunteers. If null, the first volunteer in the list is returned.</param>
    /// <returns>The first volunteer that matches the filter condition, or the first volunteer in the list, or null if no match is found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(Func<Volunteer, bool>? filter)
    {
        return filter != null
            ? DataSource.Volunteers.FirstOrDefault(filter)
            : DataSource.Volunteers.FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all volunteers from the data source.
    /// </summary>
    /// <returns>A list of all volunteer objects.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null)
    {
        return filter != null
                ? from item in DataSource.Volunteers
                  where filter(item)
                  select item
                : from item in DataSource.Volunteers
                  select item;
    }

    /// <summary>
    /// Updates an existing volunteer in the data source.
    /// Throws an exception if the volunteer does not exist.
    /// </summary>
    /// <param name="item">The updated volunteer object.</param>
    /// <exception cref="InvalidOperationException">Thrown if the volunteer is not found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Volunteer item)
    {
        if (!DataSource.Volunteers.Any(v => v.Id == item.Id))
            throw new DalDoesNotExistException($"Volunteer with ID {item.Id} does not exist.");
        if (item.PasswordHash is not null)
        {
            if (!Helpers.PasswordHelper.IsStrongPassword(item.PasswordHash))
                throw new FormatException("Password is not strong enough.");

            item = item with { PasswordHash = Helpers.PasswordHelper.HashPassword(item.PasswordHash) };
        }

        var old = Read(item.Id)!;
        DataSource.Volunteers.Remove(old);
        DataSource.Volunteers.Add(item);
    }

    /// <summary>
    /// Deletes a volunteer from the data source by its ID.
    /// Throws an exception if the volunteer does not exist.
    /// </summary>
    /// <param name="id">The ID of the volunteer to delete.</param>
    /// <exception cref="InvalidOperationException">Thrown if the volunteer is not found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        Volunteer? volunteerToRemove = DataSource.Volunteers.FirstOrDefault(v => v.Id == id);
        if (volunteerToRemove == null)
        {
            throw new DalDoesNotExistException($"An object of type Volunteer with such an ID not exists");
        }
        DataSource.Volunteers.Remove(volunteerToRemove);
    }

    /// <summary>
    /// Deletes all volunteers from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.Volunteers.Clear();
    }
}
