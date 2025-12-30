# Redaction Service API
## Overview

This project is a simple standalone web service that exposes a single endpoint for redacting configured words from a text payload. The service accepts plain text input, replaces any configured words with REDACTED, and returns the modified text in the response.

The application is intentionally lightweight and focused, implementing only the features required by the task while following common .NET design and architectural practices.

## Requirements

.NET 10 SDK (or latest available .NET SDK compatible with the project)

No additional runtime dependencies

## Functionality

The service exposes the following endpoint:

#### GET /redact
Returns a 200 OK with the text "Redaction Service"

#### POST /redact
Accepts text/plain content in the request body and returning a 200 OK with the redacted text.

Example:
```
Input
A dog, a monkey or a dolphin are all mammals.


Output
A REDACTED, a monkey or a REDACTED are all mammals.
```

## Configuration

Redacted words are configured via the "RedactionSettings.json" file and can be changed at runtime without restarting the application. Note that on linux systems this file name is case sensitive.

Example configuration:
```json
{
  "RedactedWords": [
    "Dog",
    "Cat",
    "Snake",
    "Dolphin",
    "Mammal"
  ]
}
```



## Logging

All POST /redact requests are logged using Serilog. Logs include a timestamp and the original request body. Redaction logs are written to a dedicated log file, separate from other application logs.

## Building the Application
From the repository root:
```bash
dotnet build
```

#### Running the Application
```bash
dotnet run --project RedactionApi
```

The application will start listening on the configured port and expose the /redact endpoint at: http://localhost:{port}/redact


The port can be configured via standard ASP.NET Core configuration mechanisms (e.g. appsettings.json, environment variables, or command-line arguments).

#### Testing the Application
```bash
dotnet test
```

Runs all unit tests in a .NET project, reporting the results in the console.

## Docker
This application can also be built and run using Docker.

### Building the Docker image

From the repository root:
```bash
docker build -t redaction-api .
```

#### Running the Docker container
```
docker run -p 8080:8080 redaction-api
```

The service will then be available at: http://localhost:{port}/redact
Configuration files (such as the redacted words JSON file) can be provided to the container using Environment variables, or Volume mounts to override the configuration file at runtime.

## Time taken
Approximately 2 hours