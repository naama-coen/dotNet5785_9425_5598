namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

internal class VolunteerImplementation : IVolunteer
{
    /// <summary>
    /// Converts an XElement representing a volunteer into a Volunteer object.
    /// </summary>
    /// <param name="s">The XElement representing a volunteer.</param>
    /// <returns>A Volunteer object populated with data from the XElement.</returns>
    /// <exception cref="FormatException">Thrown when a required element cannot be converted.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    static Volunteer GetVolunteer(XElement s)
    {
        return new Volunteer()
        {
            Id = s.ToIntNullable("Id") ?? throw new FormatException("can't convert Id"),
            FullName = (string?)s.Element("FullName") ?? throw new FormatException("can't convert FullName"),
            Phone = (string?)s.Element("Phone") ?? throw new FormatException("can't convert Phone"),
            Email = (string?)s.Element("Email") ?? throw new FormatException("can't convert Email"),
            p = s.ToEnumNullable<Position>("Position") ?? throw new FormatException("can't convert Position"),
            DType = s.ToEnumNullable<DistanceType>("DistanceType") ?? throw new FormatException("can't convert DistanceType"),
            IsActive = (bool?)s.Element("IsActive") ?? throw new FormatException("can't convert IsActive"),
            MaxDistance = s.ToDoubleNullable("MaxDistance"),
            Address = (string?)s.Element("Adress"),
            PasswordHash = (string?)s.Element("Password"),
            Latitude = s.ToDoubleNullable("Latitude"),
            Longitude = s.ToDoubleNullable("Longitude")
        };
    }

    /// <summary>
    /// Adds a new volunteer to the XML data storage.
    /// </summary>
    /// <param name="v">The volunteer to add.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Volunteer newVolunteer)
    {
        XElement VolunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);
        VolunteersRootElem.Add(CreateVolunteerElement(newVolunteer));
        XMLTools.SaveListToXMLElement(VolunteersRootElem, Config.s_volunteers_xml);
    }

    /// <summary>
    /// Deletes a volunteer from the XML data storage by ID.
    /// </summary>
    /// <param name="id">The ID of the volunteer to delete.</param>
    /// <exception cref="DO.DalDoesNotExistException">Thrown if the volunteer with the given ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        XElement VolunteerElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);

        (VolunteerElem.Elements().FirstOrDefault(st => (int?)st.Element("Id") == id)
        ?? throw new DO.DalDoesNotExistException($"Volunteer with ID={id} does Not exist"))
                .Remove();

        XMLTools.SaveListToXMLElement(VolunteerElem, Config.s_volunteers_xml);
    }

    /// <summary>
    /// Deletes all volunteers from the XML data storage.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XElement VolunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);
        VolunteersRootElem.RemoveAll();
        XMLTools.SaveListToXMLElement(VolunteersRootElem, Config.s_volunteers_xml);
    }

    /// <summary>
    /// Reads a volunteer from the XML data storage by ID.
    /// </summary>
    /// <param name="id">The ID of the volunteer to retrieve.</param>
    /// <returns>The matching volunteer, or null if not found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(int id)
    {
        XElement? VolunteerElem =
        XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml).Elements().FirstOrDefault(st => (int?)st.Element("Id") == id);
        return VolunteerElem is null ? null : GetVolunteer(VolunteerElem);
    }

    /// <summary>
    /// Reads a volunteer from the XML data storage using a filter function.
    /// </summary>
    /// <param name="filter">The filter function to apply.</param>
    /// <returns>The first volunteer matching the filter, or null if none found.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(Func<Volunteer, bool> filter)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml).Elements().Select(s => GetVolunteer(s)).FirstOrDefault(filter);
    }

    /// <summary>
    /// Reads all volunteers from the XML data storage, with an optional filter.
    /// </summary>
    /// <param name="filter">An optional filter function to apply.</param>
    /// <returns>A collection of volunteers that match the filter criteria.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml)
      .Elements()
      .Select(GetVolunteer)
      .Where(a => filter == null || filter(a));
    }

    /// <summary>
    /// Updates an existing volunteer in the XML data storage.
    /// </summary>
    /// <param name="item">The updated volunteer object.</param>
    /// <exception cref="DO.DalDoesNotExistException">Thrown if the volunteer with the given ID does not exist.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Volunteer item)
    {
        XElement VolunteersRootElem = XMLTools.LoadListFromXMLElement(Config.s_volunteers_xml);

        (VolunteersRootElem.Elements().FirstOrDefault(st => (int?)st.Element("Id") == item.Id)
        ?? throw new DO.DalDoesNotExistException($"Volunteer with ID={item.Id} does Not exist"))
                .Remove();

        VolunteersRootElem.Add(CreateVolunteerElement(item));

        XMLTools.SaveListToXMLElement(VolunteersRootElem, Config.s_volunteers_xml);
    }

    /// <summary>
    /// Creates an XML element from a Volunteer object.
    /// </summary>
    /// <param name="item">The volunteer to convert into an XElement.</param>
    /// <returns>An XElement representing the volunteer.</returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    private XElement CreateVolunteerElement(Volunteer item)
    {
        return new XElement("Volunteer",
            new XElement("Id", item.Id),
            new XElement("FullName", item.FullName),
            new XElement("Phone", item.Phone),
            new XElement("Email", item.Email),
            new XElement("Position", item.p),
            new XElement("DistanceType", item.DType),
            new XElement("IsActive", item.IsActive),
            new XElement("MaxDistance", item.MaxDistance),
            new XElement("Adress", item.Address),
            new XElement("Password", item.PasswordHash),
            new XElement("Latitude", item.Latitude),
            new XElement("Longitude", item.Longitude)
        );
    }
}

