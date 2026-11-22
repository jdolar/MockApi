namespace MockApi.Core.Data;
public static class Weather
{
    public static List<Shared.Responses.Weather>? GetWeatherFromFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            var json = File.ReadAllText(filePath);
            var weather = System.Text.Json.JsonSerializer.Deserialize<List<Shared.Responses.Weather>>(json);
            return weather ?? [];
        }

        throw new FileNotFoundException("File not found.");
    }
}