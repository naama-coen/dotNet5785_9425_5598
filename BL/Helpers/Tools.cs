namespace Helpers;
using DalApi;
using System;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net;
using System.Text.Json.Serialization;

static internal class Tools
{
    private static IDal s_dal = Factory.Get;

    /// <summary>
    /// Converts an object's properties into a formatted string representation.
    /// </summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="t">The object to convert.</param>
    /// <returns>A string containing the object's property names and values.</returns>
    public static string ToStringProperty<T>(this T t)
    {
        if (t == null)
            return "null";

        var type = t.GetType();
        var properties = type.GetProperties();
        var result = new System.Text.StringBuilder();

        foreach (var property in properties)
        {
            var value = property.GetValue(t, null);
            result.AppendLine($"name: {property.Name,-15} value: {value,-15}");
        }

        return result.ToString();
    }

    /// <summary>
    /// Calculates the great-circle distance between two geographic coordinates using the Haversine formula.
    /// </summary>
    /// <param name="lat1">Latitude of the first location.</param>
    /// <param name="lon1">Longitude of the first location.</param>
    /// <param name="lat2">Latitude of the second location.</param>
    /// <param name="lon2">Longitude of the second location.</param>
    /// <returns>The distance between the two points in kilometers.</returns>

    public static double CalculateDistance(
    double? lat1, double? lon1,
    double? lat2, double? lon2,
    DO.DistanceType distanceType)
    {
        if (lat1 == null || lon1 == null || lat2 == null || lon2 == null)
            return double.NaN;

        return distanceType switch
        {
            DO.DistanceType.AirDistance => CalculateAirDistance(lat1.Value, lon1.Value, lat2.Value, lon2.Value),
            DO.DistanceType.WalkingDistance => SimulateWalkingDistance(CalculateAirDistance(lat1.Value, lon1.Value, lat2.Value, lon2.Value)),
            DO.DistanceType.DrivingDistance => SimulateDrivingDistance(CalculateAirDistance(lat1.Value, lon1.Value, lat2.Value, lon2.Value)),
            _ => double.NaN,
        };
    }


    private static double CalculateAirDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double EARTH_RADIUS_KM = 6371.0;
        const double DEG_TO_RAD = Math.PI / 180.0;

        double lat1Rad = lat1 * DEG_TO_RAD;
        double lon1Rad = lon1 * DEG_TO_RAD;
        double lat2Rad = lat2 * DEG_TO_RAD;
        double lon2Rad = lon2 * DEG_TO_RAD;

        double deltaLat = lat2Rad - lat1Rad;
        double deltaLon = lon2Rad - lon1Rad;

        double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                   Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                   Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EARTH_RADIUS_KM * c;
    }

    private static double SimulateWalkingDistance(double airDistance) => airDistance * 1.3;
    private static double SimulateDrivingDistance(double airDistance) => airDistance * 1.6;



    /// <summary>
    /// Retrieves the geographic coordinates (latitude and longitude) for a given address using an online geocoding service.
    /// </summary>
    /// <param name="address">The address to geocode.</param>
    /// <returns>A tuple containing the latitude and longitude of the address.</returns>
    /// <exception cref="BO.BlValidationException">Thrown if the address is invalid.</exception>
    /// <exception cref="Exception">Thrown if an error occurs while retrieving the coordinates.</exception>
    public static async Task<(double Latitude, double Longitude)?> GetCoordinates(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new BO.BlValidationException("The address is invalid.");
        }

        string url = $"https://geocode.maps.co/search?q={Uri.EscapeDataString(address)}&api_key=679a8da6c01a6853187846vomb04142";

        try
        {
            using (WebClient client = new WebClient())
            {
                string response = client.DownloadString(url);

                var result = JsonSerializer.Deserialize<GeocodeResponse[]>(response);

                if (result == null || result.Length == 0)
                {
                    throw new BO.BlValidationException("The address is invalid.");
                }

                double latitude = double.Parse(result[0].Latitude);
                double longitude = double.Parse(result[0].Longitude);

                return (latitude, longitude);
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error retrieving coordinates" + ex.Message);
        }
    }

    /// <summary>
    /// Represents the response format for a geocoding request.
    /// </summary>
    private class GeocodeResponse
    {
        [JsonPropertyName("lat")]
        public string Latitude { get; set; }

        [JsonPropertyName("lon")]
        public string Longitude { get; set; }

        [JsonPropertyName("display_name")]
        public string DisplayName { get; set; }
    }
}
