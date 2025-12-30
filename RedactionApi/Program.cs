using RedactionApi.Configuration;
using RedactionApi.Endpoints;
using RedactionApi.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
const long maxRequestSize = 1_048_576; // 1 MB

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = maxRequestSize;
});

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.Logger(config =>
    {
        config
        .Filter.ByIncludingOnly(@event => @event.Properties.ContainsKey("Redaction"))
        .WriteTo.File("redacted.log");
    })
    .CreateLogger();


builder.Configuration.AddJsonFile("RedactionSettings.json", optional: false, reloadOnChange: true);
builder.Services
    .AddOptions<RedactionOptions>()
    .Bind(builder.Configuration)
    .Validate(options => options.RedactedWords.Count <= 10000,
        "Too many redacted words (max 10000).")
    .ValidateOnStart();
builder.Services.AddTransient<IRedactionService>(serviceProvider =>
{
    var words = builder.Configuration.GetSection("redactedWords").Get<List<string>>();
    return new RedactionService(words!);
});
builder.Host.UseSerilog();

var app = builder.Build();
app.Use(async (context, next) =>
{
    if (context.Request.ContentLength is long length &&
        length > maxRequestSize)
    {
        context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
        return;
    }

    await next();
});

app.MapRedactionEndpoints();

app.Run();


// todo
// - add the options monitor for runtime configuration
// - ensure that the logging middleware only acts on the POST redact endpoint
// - README documentation
// - ensure this is sufficently commented
// - documentation for design decisions around case sensitivity, words such as dog's, or hyphenated words etc. and that this would usually be clarified all I am aware of the practical limitation with them being away on holiday
// - formatting and code cleanup