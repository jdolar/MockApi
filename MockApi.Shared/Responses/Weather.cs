namespace MockApi.Shared.Responses;
public sealed class Weather
{
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public int Humidity { get; set; }
    public int Pressure { get; set; }
    public double WindSpeed { get; set; }
    public string WindDirection { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public double Visibility { get; set; }
    public int Cloudiness { get; set; }
    public double Precipitation { get; set; }
    public bool IsDay { get; set; }
}
