using System.Text.RegularExpressions;

namespace RedactionApi.Services;

public sealed class RedactionService : IRedactionService
{
    private readonly Regex _redactionPattern;

    public RedactionService(IEnumerable<string> words)
    {
        _redactionPattern = CompileRedactionRegex(words);
    }

    /// <summary>
    /// Builds a single compiled regex from a list of words to redact.
    /// Uses word boundaries and case-insensitive matching.
    /// </summary>
    private static Regex CompileRedactionRegex(IEnumerable<string> words)
    {
        var escapedWords = words.Select(Regex.Escape);
        var pattern = $@"\b({string.Join("|", escapedWords)})\b";

        return new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);
    }

    /// <summary>
    /// Replaces all occurrences of configured redaction words in the input text with "REDACTED".
    /// </summary>
    /// <param name="input">The text to be processed. If null or empty, it is returned as-is.</param>
    /// <returns>
    /// A new string with all matches of the redaction words replaced by "REDACTED".
    /// Matching is case-insensitive and respects word boundaries, so only exact words are redacted.
    /// Internally, this method uses a compiled <see cref="Regex"/> pattern that is constructed
    /// from the list of redaction words provided at the service initialization.
    /// </returns>
    public string Redact(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        return _redactionPattern.Replace(input, "REDACTED");
    }
}