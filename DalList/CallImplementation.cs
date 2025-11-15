namespace Dal;
using DalApi;
using DO;
using System.Runtime.CompilerServices;

internal class CallImplementation : ICall
{
    /// <summary>
    /// Creates a new call with a unique ID and adds it to the data source.
    /// </summary>
    /// <param name="item">The call object to be added.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Call item)
    {
        int newId = Config.NextCallId;
        Call newItem = item with { Id = newId };
        DataSource.Calls.Add(newItem);
    }

    /// <summary>
    /// Retrieves the first call with the specified ID from the data source.
    /// </summary>
    /// <param name="id">The ID of the call to retrieve.</param>
    /// <returns>The call with the specified ID, or null if no matching call is found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(int id)
    {
        Call? call = DataSource.Calls.FirstOrDefault(item => item.Id == id);
        if (call == null)
        {
            throw new DalDoesNotExistException($"An object of type Call with ID {id} does not exist.");
        }
        return call;
    }

    /// <summary>
    /// Retrieves the first call that matches the specified filter condition, or the first call in the list if no filter is provided.
    /// </summary>
    /// <param name="filter">An optional function to filter the calls. If null, the first call in the list is returned.</param>
    /// <returns>The first call that matches the filter condition, or the first call in the list, or null if no match is found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool>? filter)
    {
        return filter != null
            ? DataSource.Calls.FirstOrDefault(filter)
            : DataSource.Calls.FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all calls from the data source.
    /// </summary>
    /// <returns>A list of all call objects.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null)
    {
        return filter != null
                ? from item in DataSource.Calls
                  where filter(item)
                  select item
                : from item in DataSource.Calls
                  select item;
    }

    /// <summary>
    /// Updates an existing call in the data source.
    /// Throws an exception if the call does not exist.
    /// </summary>
    /// <param name="item">The updated call object.</param>
    /// <exception cref="InvalidOperationException">Thrown if the call is not found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Call item)
    {
        if (DataSource.Calls.Any(c => c.Id == item.Id))
        {
            DataSource.Calls.Remove(item);
            DataSource.Calls.Add(item);
        }
        else
            throw new DalDoesNotExistException($"An object of type Call with such an ID not exists");
    }

    /// <summary>
    /// Deletes a call from the data source by its ID.
    /// Throws an exception if the call does not exist.
    /// </summary>
    /// <param name="id">The ID of the call to delete.</param>
    /// <exception cref="InvalidOperationException">Thrown if the call is not found.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        Call? callToRemove = DataSource.Calls.FirstOrDefault(c => c.Id == id);
        if (callToRemove == null)
        {
            throw new DalDoesNotExistException($"An object of type Call with such an ID not exists");
        }
        DataSource.Calls.Remove(callToRemove);
    }

    /// <summary>
    /// Deletes all calls from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.Calls.Clear();
    }
}
