namespace Application.Models.AppSettings;

public class ConnectionStringsSettings
{
    public const string SectionName = "ConnectionStrings";

    public string Postgresql { get; set; } = default!;
}
