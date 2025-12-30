using RedactionApi.Services;
using Serilog;

namespace RedactionApi.Endpoints;

public static class RedactionEndpoints
{
    /// <summary>
    /// Registers the redaction API endpoints with the provided <see cref="IEndpointRouteBuilder"/>.
    /// </summary>
    /// <param name="app">The endpoint route builder used to register endpoints.</param>
    /// <remarks>
    /// This method maps two endpoints:
    /// <list type="bullet">
    ///   <item>
    ///     <description>POST /redact — accepts plain text, redacts configured words, logs the original text, and returns the redacted text.</description>
    ///   </item>
    ///   <item>
    ///     <description>GET /redact — returns a simple identifier string "Redaction Service".</description>
    ///   </item>
    /// </list>
    /// </remarks>
    public static void MapRedactionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/redact", HandleRedact);
        app.MapGet("/redact", () => "Redaction Service");
    }

    private static async Task<IResult> HandleRedact(
        HttpRequest request,
        IRedactionService service)
    {
        if (request.ContentType is null ||
            !request.ContentType.StartsWith("text/plain", StringComparison.OrdinalIgnoreCase))
        {
            return Results.StatusCode(StatusCodes.Status415UnsupportedMediaType);
        }

        using var reader = new StreamReader(request.Body);
        var text = await reader.ReadToEndAsync();

        Log
            .ForContext("Redaction", true)
            .Information("POST Request to {Path}: {RequestBody}", request.Path, text);

        var redactedText = service.Redact(text);
        return Results.Text(redactedText);
    }
}
