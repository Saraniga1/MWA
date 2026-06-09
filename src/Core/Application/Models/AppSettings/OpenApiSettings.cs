namespace Application.Models.AppSettings;

public class OpenApiSettings
{
    public const string SectionName = "OpenApi";

    public string[] Servers { get; set; } = [];
}
