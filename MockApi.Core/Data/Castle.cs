namespace MockApi.Core.Data;
public static class Castle
{
    public static List<Shared.Responses.Castle>? GetCastlesFromFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            var json = File.ReadAllText(filePath);
            var castles = System.Text.Json.JsonSerializer.Deserialize<List<Shared.Responses.Castle>>(json);
            return castles ?? [];
        }

        throw new FileNotFoundException("File not found.");
    }
}
