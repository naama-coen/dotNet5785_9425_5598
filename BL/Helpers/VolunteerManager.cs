using BlImplementation;
using BO;
using DalApi;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Helpers;

internal static class VolunteerManager
{
    internal static ObserverManager Observers = new();

    //private static IDal s_dal = Factory.Get;
    private static BlApi.IBl s_bl = BlApi.Factory.Get();

    private static readonly Random s_rand = new();
    private static int s_simulatorCounter = 0;

    /// <summary>
    /// Simulates activity of all currently active volunteers.
    /// Volunteers may randomly pick up open calls or complete/cancel existing assignments
    /// based on timing and probability logic. Updates observers accordingly.
    /// </summary>
    internal static void SimulateVolunteerActivity()
    {
        //Thread.CurrentThread.Name = $"Simulator{++s_simulatorCounter}";
        int threadNumber = Interlocked.Increment(ref s_simulatorCounter);
        Thread.CurrentThread.Name = $"Simulator{threadNumber}";

        List<int> volunteersToNotify = new();
        List<int> callsToNotify = new();
        List<BO.VolunteerInList> volunteerList;

        // שליפת כל המתנדבים הפעילים לרשימה קונקרטית
        lock (AdminManager.BlMutex)
            volunteerList = s_bl.Volunteer.GetVolunteerList(BO.VolunteerStatus.Active, BO.VolunteerSortField.None).ToList();

        foreach (var vol in volunteerList)
        {
            int updatedVolunteerId = 0;

            //lock (AdminManager.BlMutex)
            //{
            var currentVol = s_bl.Volunteer.GetVolunteerDetails(vol.Id);
            Call? currentCall = null;
            if (vol.CurrentCallId.HasValue)
                currentCall = s_bl.Call.GetCallDetails(vol.CurrentCallId.Value);
            //var currentCall = CallManager.GetVolunteerCurrentCall(vol.Id);

            if (currentCall == null)
            {
                // הסתברות של 20% לבחור קריאה חדשה
                if (s_rand.NextDouble() <= 0.2)
                {
                    var potentialCalls = s_bl.Call.GetOpenCallsByVolunteer(currentVol.Id, CallType.None, OpenCallFields.None)
                        //var potentialCalls = CallManager.GetAvailableCallsForVolunteer(vol.Id)
                        .Where(call => call.Address != null) // רק כאלה עם קואורדינטות
                        .ToList();

                    if (potentialCalls.Count() > 0)
                    {
                        var selectedCall = potentialCalls[s_rand.Next(potentialCalls.Count)];
                        s_bl.Call.ChoosingCallForTreatment(currentVol.Id, selectedCall.Id,true);
                        callsToNotify.Add(selectedCall.Id);
                        updatedVolunteerId = vol.Id;
                    }
                }
            }
            else
            {
                TimeSpan timeSinceStart = DateTime.Now - currentCall.OpenTime;
                double distance = Tools.CalculateDistance(currentVol.Latitude, currentVol.Longitude, currentCall.Latitude, currentCall.Longitude, (DO.DistanceType)currentVol.DistanceType); // הנחה שיש פונקציה כזו
                double estimatedTime = TimeSpan.FromMinutes(distance * 2 + s_rand.Next(1, 5)).TotalMinutes;

                if (timeSinceStart.TotalMinutes >= estimatedTime)
                {
                    s_bl.Call.EndOfTreatmentUpdate(vol.Id, currentCall.Id, true);
                    callsToNotify.Add(currentCall.Id);
                    //CallManager.MarkCallAsCompleted(currentCall.Id, vol.Id);
                    updatedVolunteerId = currentVol.Id;
                }
                else if (s_rand.NextDouble() <= 0.1) // הסתברות של 10% לביטול טיפול
                {
                    s_bl.Call.CancelOfTreatment(vol.Id, currentCall.Id,true);
                    callsToNotify.Add(currentCall.Id);
                    //CallManager.CancelCallAssignment(currentCall.Id, vol.Id);
                    updatedVolunteerId = currentVol.Id;
                }
            }

            if (updatedVolunteerId != 0)
                volunteersToNotify.Add(updatedVolunteerId);
            //} // lock
        }

        CallManager.Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyListUpdated();
        foreach (int id in volunteersToNotify)
            VolunteerManager.Observers.NotifyItemUpdated(id);
        foreach (int id in callsToNotify)
            CallManager.Observers.NotifyItemUpdated(id);
    }

    /// <summary>
    /// Validates if a given email is in a correct format.
    /// </summary>
    /// <param name="email">The email to validate.</param>
    /// <returns>True if the email is valid, otherwise false.</returns>
    internal static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailRegex);
    }

    /// <summary>
    /// Validates if a given string is a valid numeric value.
    /// </summary>
    /// <param name="value">The string to validate.</param>
    /// <returns>True if the value is numeric, otherwise false.</returns>
    internal static bool IsNumeric(string value)
    {
        return double.TryParse(value, out _);
    }

    /// <summary>
    /// Validates if a given string meets the required length.
    /// </summary>
    /// <param name="value">The string to validate.</param>
    /// <param name="minLength">The minimum required length.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <returns>True if the string length is within the valid range, otherwise false.</returns>
    internal static bool IsValidLength(string value, int minLength, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        return value.Length >= minLength && value.Length <= maxLength;
    }

    /// <summary>
    /// Validates a list of fields for correct format.
    /// </summary>
    /// <param name="email">The email to validate.</param>
    /// <param name="numericField">The numeric field to validate.</param>
    /// <param name="textField">The text field to validate for length.</param>
    /// <param name="minLength">The minimum required length for the text field.</param>
    /// <param name="maxLength">The maximum allowed length for the text field.</param>
    /// <returns>
    /// True if all validations pass, otherwise false.
    /// </returns>
    internal static bool ValidateFields(string email, string numericField, string textField, int minLength, int maxLength)
    {
        return IsValidEmail(email) &&
               IsNumeric(numericField) &&
               IsValidLength(textField, minLength, maxLength);
    }

    /// <summary>
    /// Validates if an ID is valid, including a correct checksum digit.
    /// </summary>
    /// <param name="id">The ID to validate.</param>
    /// <returns>True if the ID is valid, otherwise false.</returns>
    public static bool IsValidId(string id)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length != 9 || !int.TryParse(id, out _))
            return false;

        int sum = 0;
        for (int i = 0; i < id.Length; i++)
        {
            int digit = (id[i] - '0') * ((i % 2) + 1);
            sum += (digit > 9) ? digit - 9 : digit;
        }

        return sum % 10 == 0;
    }

    /// <summary>
    /// Validates a given address by checking its format and attempting to retrieve geographic coordinates.
    /// </summary>
    /// <param name="address">The address to validate.</param>
    /// <returns>
    /// A tuple containing:
    /// <c>IsValid</c> – <c>true</c> if the address is valid and coordinates were found; otherwise, <c>false</c>,  
    /// <c>Latitude</c> – the latitude of the address if valid, otherwise 0,  
    /// <c>Longitude</c> – the longitude of the address if valid, otherwise 0.
    /// </returns>
    internal static async Task<(bool IsValid, double Latitude, double Longitude)> IsValidAddressAsync(string address)
    {
        if (string.IsNullOrWhiteSpace(address) || address.Length < 5)
            return (false, 0, 0);

        var coordinates = await Tools.GetCoordinates(address);

        if (coordinates is null)
            return (false, 0, 0);

        return (true, coordinates.Value.Latitude, coordinates.Value.Longitude);
    }

    /// <summary>
    /// Validates whether the given phone number is in a valid format.
    /// </summary>
    /// <param name="phoneNumber">The phone number to validate.</param>
    /// <returns>True if the phone number is valid, otherwise false.</returns>
    internal static bool IsValidPhone(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        string phoneRegex = @"^((\+972|0)5[0-8]-?\d{7})$";

        return Regex.IsMatch(phoneNumber, phoneRegex);
    }
}
