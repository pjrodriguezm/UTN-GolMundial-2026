using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Common;

public class AppMessage
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("isVisible")]
    public bool IsVisible { get; set; }

    public static AppMessage Success(string title, string description)
    {
        return new AppMessage
        {
            Title = title,
            Description = description,
            Type = "success",
            IsVisible = true
        };
    }

    public static AppMessage Error(string title, string description)
    {
        return new AppMessage
        {
            Title = title,
            Description = description,
            Type = "error",
            IsVisible = true
        };
    }

    public static AppMessage Warning(string title, string description)
    {
        return new AppMessage
        {
            Title = title,
            Description = description,
            Type = "warning",
            IsVisible = true
        };
    }

    public static AppMessage Info(string title, string description)
    {
        return new AppMessage
        {
            Title = title,
            Description = description,
            Type = "info",
            IsVisible = true
        };
    }
}
