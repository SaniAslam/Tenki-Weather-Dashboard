
using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

/*navigateur de recherche qui se déroule:*/
using Avalonia.Input;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace WeatherDashboard;

public record WeatherInfo(
    string City,
    double Temperature,
    int Humidity,
    double WindSpeed,
    int WeatherCode
);

public class WeatherService
{
    private static readonly HttpClient client = new HttpClient();

    // Récupérer les suggestions de villes
    public async Task<List<string>> GetCitySuggestionsAsync(string search)
    {
        var suggestions = new List<string>();

        string url =
            $"https://geocoding-api.open-meteo.com/v1/search" +
            $"?name={Uri.EscapeDataString(search)}&count=5&language=fr&format=json";

        using var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync()
        );

        if (!json.RootElement.TryGetProperty("results", out var results))
        {
            return suggestions;
        }

        foreach (var location in results.EnumerateArray())
        {
            string? city = location.GetProperty("name").GetString();

            if (!string.IsNullOrWhiteSpace(city))
            {
                suggestions.Add(city);
            }
        }

        return suggestions;
    }

    // Récupérer la météo d'une ville
    public async Task<WeatherInfo?> GetWeatherAsync(string city)
    {
        // 1. Rechercher les coordonnées de la ville
        string geoUrl =
            $"https://geocoding-api.open-meteo.com/v1/search" +
            $"?name={Uri.EscapeDataString(city)}&count=1&language=fr&format=json";

        using var geoResponse = await client.GetAsync(geoUrl);
        geoResponse.EnsureSuccessStatusCode();

        using var geoJson = JsonDocument.Parse(
            await geoResponse.Content.ReadAsStringAsync()
        );

        if (!geoJson.RootElement.TryGetProperty("results", out var results)
            || results.GetArrayLength() == 0)
        {
            return null;
        }

        var location = results[0];

        string cityName = location.GetProperty("name").GetString() ?? city;
        double latitude = location.GetProperty("latitude").GetDouble();
        double longitude = location.GetProperty("longitude").GetDouble();

        // 2. Récupérer les données météo
        string lat = latitude.ToString(CultureInfo.InvariantCulture);
        string lon = longitude.ToString(CultureInfo.InvariantCulture);

        string weatherUrl =
            $"https://api.open-meteo.com/v1/forecast" +
            $"?latitude={lat}&longitude={lon}" +
            $"&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code" +
            $"&timezone=auto";

        using var weatherResponse = await client.GetAsync(weatherUrl);
        weatherResponse.EnsureSuccessStatusCode();

        using var weatherJson = JsonDocument.Parse(
            await weatherResponse.Content.ReadAsStringAsync()
        );

        var current = weatherJson.RootElement.GetProperty("current");

        double temperature =
            current.GetProperty("temperature_2m").GetDouble();

        int humidity =
            current.GetProperty("relative_humidity_2m").GetInt32();

        double windSpeed =
            current.GetProperty("wind_speed_10m").GetDouble();

        int weatherCode =
            current.GetProperty("weather_code").GetInt32();

        return new WeatherInfo(
            cityName,
            temperature,
            humidity,
            windSpeed,
            weatherCode
        );
    }
}
