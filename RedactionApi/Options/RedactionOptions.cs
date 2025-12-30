namespace RedactionApi.Configuration;

/// <summary>
/// Options for the RedactionService, specifying which words should be redacted.
/// Can be bound from configuration (e.g., appsettings.json or a separate config file).
/// </summary>
public class RedactionOptions
{
    public List<string> RedactedWords { get; init; } = new();
}
