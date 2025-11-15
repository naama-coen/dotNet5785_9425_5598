namespace Dal;
using DalApi;
using DO;
using System.Runtime.CompilerServices;

internal class AssignmentImplementation : IAssignment
{
    /// <summary>
    /// Creates a new assignment with a unique ID and adds it to the data source.
    /// </summary>
    /// <param name="item">The assignment object to be added.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Assignment item)
    {
        int newId = Config.NextAssignmentId;
        Assignment newItem = item with { Id = newId };
        DataSource.Assignments.Add(newItem);
    }

    /// <summary>
    /// Retrieves the first assignment with the specified ID from the data source.
    /// </summary>
    /// <param name="id">The ID of the assignment to retrieve.</param>
    /// <returns>The assignment with the specified ID, or null if no matching assignment is found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(int id)
    {
        Assignment? assignment = DataSource.Assignments.FirstOrDefault(item => item.Id == id);
        if (assignment == null)
        {
            throw new DalDoesNotExistException($"An object of type Assignment with ID {id} does not exist.");
        }
        return assignment;
    }

    /// <summary>
    /// Retrieves the first assignment that matches the specified filter condition, or the first assignment in the list if no filter is provided.
    /// </summary>
    /// <param name="filter">An optional function to filter the assignments. If null, the first assignment in the list is returned.</param>
    /// <returns>The first assignment that matches the filter condition, or the first assignment in the list, or null if no match is found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(Func<Assignment, bool>? filter)
    {
        return filter != null
            ? DataSource.Assignments.FirstOrDefault(filter)
            : DataSource.Assignments.FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all assignments from the data source.
    /// </summary>
    /// <returns>A list of all assignments.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
    {
        return filter != null
                ? from item in DataSource.Assignments
                  where filter(item)
                  select item
                : from item in DataSource.Assignments
                  select item;
    }

    /// <summary>
    /// Updates an existing assignment in the data source.
    /// Throws an exception if the assignment does not exist.
    /// </summary>
    /// <param name="item">The updated assignment object.</param>
    /// <exception cref="InvalidOperationException">Thrown if the assignment is not found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Assignment item)
    {
        if (DataSource.Assignments.Any(a => a.Id == item.Id))
        {
            DataSource.Assignments.Remove(item);
            DataSource.Assignments.Add(item);
        }
        else
            throw new DalDoesNotExistException($"An object of type Assignment with such an ID not exists");
    }

    /// <summary>
    /// Deletes an assignment from the data source by its ID.
    /// Throws an exception if the assignment does not exist.
    /// </summary>
    /// <param name="id">The ID of the assignment to delete.</param>
    /// <exception cref="InvalidOperationException">Thrown if the assignment is not found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        Assignment? assignmentToRemove = DataSource.Assignments.FirstOrDefault(a => a.Id == id);
        if (assignmentToRemove == null)
        {
            throw new DalDoesNotExistException($"An object of type Assignment with such an ID not exists");
        }
        DataSource.Assignments.Remove(assignmentToRemove);
    }

    /// <summary>
    /// Deletes all assignments from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.Assignments.Clear();
    }
}
