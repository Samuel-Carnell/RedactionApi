namespace RedactionApi.Services;

public interface IRedactionService
{
    /// <summary>
    /// Replaces all occurrences of configured redaction words in the provided input text with "REDACTED".
    /// </summary>
    /// <param name="input">The text to be processed. If null or empty, it is returned as-is.</param>
    /// <returns>
    /// A new string with all matches of the redaction words replaced by "REDACTED".
    /// </returns>
    string Redact(string input);
}