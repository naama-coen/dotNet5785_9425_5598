namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

/// <summary>
/// Implementation of the IAssignment interface, which provides CRUD operations for Assignments.
/// </summary>
internal class AssignmentImplementation : IAssignment
{
    /// <summary>
    /// Creates a new assignment and saves it to the XML file.
    /// The assignment ID is automatically generated.
    /// </summary>
    /// <param name="item">The assignment to create.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Assignment item)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        int id = Config.NextAssignmentId;
        Assignment newAssignment = item with { Id = id };
        Assignments.Add(newAssignment);
        XMLTools.SaveListToXMLSerializer(Assignments, Config.s_assignments_xml);
    }

    /// <summary>
    /// Deletes an assignment by its ID.
    /// Throws an exception if the assignment does not exist.
    /// </summary>
    /// <param name="id">The ID of the assignment to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the assignment with the specified ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        if (Assignments.RemoveAll(it => it.Id == id) == 0)
            throw new DalDoesNotExistException($"Assignment with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(Assignments, Config.s_assignments_xml);
    }

    /// <summary>
    /// Deletes all assignments from the XML file.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(new List<Assignment>(), Config.s_assignments_xml);
    }

    /// <summary>
    /// Reads an assignment by its ID.
    /// Throws an exception if the assignment does not exist.
    /// </summary>
    /// <param name="id">The ID of the assignment to read.</param>
    /// <returns>The assignment with the specified ID, if found.</returns>
    /// <exception cref="DalDoesNotExistException">Thrown if the assignment with the specified ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(int id)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        foreach (Assignment Assignment in Assignments)
        {
            if (Assignment.Id == id)
                return Assignment;
        }
        throw new DalDoesNotExistException($"Assignment with ID={id} does not exist");
    }

    /// <summary>
    /// Reads an assignment that matches the given filter function.
    /// Throws an exception if no matching assignment is found.
    /// </summary>
    /// <param name="filter">The filter function to apply.</param>
    /// <returns>The first assignment that matches the filter.</returns>
    /// <exception cref="DalDoesNotExistException">Thrown if no assignment matches the filter.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(Func<Assignment, bool> filter)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        foreach (Assignment Assignment in Assignments)
        {
            if (filter(Assignment))
                return Assignment;
        }
        return null;
    }

    /// <summary>
    /// Parses an <see cref="XElement"/> and converts it into a <see cref="DO.Assignment"/> object.
    /// Throws an exception if the "Id" field is missing or invalid.
    /// </summary>
    /// <param name="a">The XML element representing an assignment.</param>
    /// <returns>A <see cref="DO.Assignment"/> object parsed from the XML element.</returns>
    /// <exception cref="FormatException">Thrown when the "Id" element cannot be converted.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    static Assignment GetAssignment(XElement a)
    {
        return new DO.Assignment()
        {
            Id = a.ToIntNullable("Id") ?? throw new FormatException("Can't convert id"),
            CallId = a.ToIntNullable("CallId") ?? 0,
            VolunteerId = a.ToIntNullable("VolunteerId") ?? 0,
            EntryTimeForTreatment = a.ToDateTimeNull("EntryTimeForTreatment"),
            ActualTreatmentEndTime = a.ToDateTimeNullable("ActualTreatmentEndTime") ?? null,
            TreatmentFinishType = a.ToEnumNullable<TreatmentFinishType>("TreatmentFinishType") ?? TreatmentFinishType.None
            //////////
        };
    }

    /// <summary>
    /// Reads all assignments from the XML data file, optionally filtering them based on a predicate.
    /// </summary>
    /// <param name="filter">
    /// An optional predicate function to filter the results. If null, all assignments are returned.
    /// </param>
    /// <returns>An enumerable collection of <see cref="Assignment"/> objects.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
    {
        XElement assignmentElements = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);
        var assignments = from item in assignmentElements.Elements("Assignment")
                          select GetAssignment(item);

        return filter != null ? assignments.Where(filter) : assignments;
    }

    /// <summary>
    /// Updates an existing assignment.
    /// Throws an exception if the assignment does not exist.
    /// </summary>
    /// <param name="item">The assignment with updated data.</param>
    /// <exception cref="DalDoesNotExistException">Thrown if the assignment with the specified ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Assignment item)
    {
        List<Assignment> Assignments = XMLTools.LoadListFromXMLSerializer<Assignment>(Config.s_assignments_xml);
        if (Assignments.RemoveAll(it => it.Id == item.Id) == 0)
            throw new DalDoesNotExistException($"Assignments with ID={item.Id} does Not exist");
        Assignments.Add(item);
        XMLTools.SaveListToXMLSerializer(Assignments, Config.s_assignments_xml);
    }
}
