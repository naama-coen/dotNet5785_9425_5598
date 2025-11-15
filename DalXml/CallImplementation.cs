namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

/// <summary>
/// Implementation of the ICall interface, providing CRUD operations for calls.
/// Handles XML serialization and deserialization to manage data storage.
/// </summary>
internal class CallImplementation : ICall
{
    /// <summary>
    /// Creates a new call and saves it to the XML file.
    /// The call ID is automatically generated.
    /// </summary>
    /// <param name="item">The call to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Call item)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        int id = Config.NextCallId;
        Call newCall = item with { Id = id };
        Calls.Add(newCall);
        XMLTools.SaveListToXMLSerializer(Calls, Config.s_calls_xml);
    }

    /// <summary>
    /// Deletes a call by its ID.
    /// Throws an exception if the call does not exist.
    /// </summary>
    /// <param name="id">The ID of the call to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the call with the specified ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        if (Calls.RemoveAll(it => it.Id == id) == 0)
            throw new DalDoesNotExistException($"Call with ID={id} does not exist");
        XMLTools.SaveListToXMLSerializer(Calls, Config.s_calls_xml);
    }

    /// <summary>
    /// Deletes all calls from the XML file.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(new List<Call>(), Config.s_calls_xml);
    }

    /// <summary>
    /// Reads a call by its ID.
    /// Throws an exception if the call does not exist.
    /// </summary>
    /// <param name="id">The ID of the call to read.</param>
    /// <returns>The call with the specified ID, if found.</returns>
    /// <exception cref="DalDoesNotExistException">Thrown if the call with the specified ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(int id)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        foreach (Call call in Calls)
        {
            if (call.Id == id)
                return call;
        }
        throw new DalDoesNotExistException($"Call with ID={id} does not exist");
    }

    /// <summary>
    /// Reads a call that matches the given filter function.
    /// Throws an exception if no matching call is found.
    /// </summary>
    /// <param name="filter">The filter function to apply.</param>
    /// <returns>The first call that matches the filter.</returns>
    /// <exception cref="DalDoesNotExistException">Thrown if no call matches the filter.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool> filter)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        foreach (Call call in Calls)
        {
            if (filter(call))
                return call;
        }
        throw new DalDoesNotExistException("Call matching the filter does not exist");
    }

    /// <summary>
    /// Reads all calls, optionally filtered by a given condition.
    /// </summary>
    /// <param name="filter">An optional filter function to apply. If null, all calls are returned.</param>
    /// <returns>A collection of calls that match the filter, or all calls if no filter is provided.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null)
    {
        return XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
    }

    /// <summary>
    /// Updates an existing call.
    /// Throws an exception if the call does not exist.
    /// </summary>
    /// <param name="item">The call with updated data.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the call with the specified ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Call item)
    {
        List<Call> Calls = XMLTools.LoadListFromXMLSerializer<Call>(Config.s_calls_xml);
        if (Calls.RemoveAll(it => it.Id == item.Id) == 0)
            throw new DalDoesNotExistException($"Call with ID={item.Id} does not exist");
        Calls.Add(item);
        XMLTools.SaveListToXMLSerializer(Calls, Config.s_calls_xml);
    }
}
