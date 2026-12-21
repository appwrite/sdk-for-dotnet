# Appwrite .NET SDK

![License](https://img.shields.io/badge/license-BSD--3--Clause-blue.svg?style=flat-square)
![Version](https://img.shields.io/badge/api%20version-2.7.2-blue.svg?style=flat-square)
[![X Account](https://img.shields.io/badge/follow-%40appwrite-000000?logo=x&style=flat-square)](https://x.com/appwrite)
[![Discord](https://img.shields.io/discord/564160730845151244?label=discord&style=flat-square)](https://appwrite.io/discord)

**This SDK targets Appwrite server version 2.7.x as shipped on Appwrite Cloud.** Self-hosted releases can lag behind Cloud — if you run an older self-hosted build, use a matching older SDK from [previous releases](https://github.com/appwrite/sdk-for-dotnet/releases) when APIs differ.

Appwrite is an open-source backend as a service server that abstracts and simplifies complex and repetitive development tasks behind a very simple to use REST API. Appwrite aims to help you develop your apps faster and in a more secure way. Use the .NET SDK to integrate your app with the Appwrite server to easily start interacting with all of Appwrite backend APIs and tools. For full API documentation and tutorials go to [https://appwrite.io/docs](https://appwrite.io/docs)


## Installation

The package targets .NET Standard 2.0, .NET Framework 4.6.2, and .NET 10. The .NET Standard target supports .NET 5 or later, .NET Core 2.0 or later, and .NET Framework 4.6.2 or later.

Install it with the .NET CLI:

```bash
dotnet add package Appwrite --version 12.1.0
```

Or with the Package Manager Console:

```powershell
Install-Package Appwrite -Version 12.1.0
```

Or add a reference to your project's `.csproj` file:

```xml
<PackageReference Include="Appwrite" Version="12.1.0" />
```

## Getting Started

### Initialize and make an API request
Initialize the SDK with your Appwrite endpoint, project ID, and an API key. Find the endpoint and project ID in your project's **Settings** page, and create an API key with the scopes your code needs under **Overview > Integrations > API keys**. API keys grant server-level access, so keep them out of client-side code.

```csharp
using Appwrite;
using Appwrite.Services;

var client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1")
    .SetProject("<PROJECT_ID>")
    .SetKey("<API_KEY>");

var users = new Users(client);

var user = await users.Create(
    userId: ID.Unique(),
    email: "email@example.com",
    password: "password",
    name: "Walter O'Brien");

Console.WriteLine(user.Name);
```

If you self-host Appwrite, use your own endpoint, such as `https://appwrite.example.com/v1`. During local development with a self-signed certificate, call `.SetSelfSigned(true)` to skip certificate verification. Never use it in production.

### Request tracing and privacy
The SDK emits `Activity` spans from the `Appwrite` activity source for API and redirect requests when a .NET listener or telemetry provider is configured. It does not log or export telemetry by itself. Spans contain only a fixed operation name, an allow-listed HTTP method, the response status code when available, a coarse outcome, and a boolean indicating whether the server sent a warning header. No URL, resource ID, query string, header value, body, warning text, or exception message is added to spans. Parent trace IDs may be used for correlation, but baggage and trace state are not copied to SDK spans.

To observe server warning messages independently of tracing, subscribe to `Client.WarningReceived`. This opt-in event is raised for each warning header; consumers decide whether and how to log the text. Warning content is not included in spans.

Instrumentation configured separately by the consuming application (for example, automatic `HttpClient` instrumentation) may collect additional request details; configure that instrumentation to redact sensitive data. `AppwriteException` continues to expose server error details for application error handling, so consumers should avoid logging its message or response when those may contain sensitive data.

### Error handling
The SDK throws an `AppwriteException` when a request fails. It exposes `Message`, `Code`, `Type`, and `Response` properties that you can use to inspect the error.

```csharp
try
{
    var user = await users.Create(
        userId: ID.Unique(),
        email: "email@example.com",
        password: "password",
        name: "Walter O'Brien");
}
catch (AppwriteException e)
{
    Console.WriteLine(e.Message);
}
```

### Preparing models for TablesDB
The SDK serializes request data with `System.Text.Json` and converts property names from `PascalCase` to `camelCase`. If your table's column names are not in `camelCase`, the serialized names will not match your columns.

Add the `JsonPropertyName` attribute to each property of your model so it serializes to the column name. For example, for a table with a `name` column (string) and a `release_date` column (datetime):

```csharp
using System.Text.Json.Serialization;

public class Movie
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("release_date")]
    public DateTime ReleaseDate { get; set; }
}
```

Pass the model as the row data:

```csharp
var tablesDB = new TablesDB(client);

var row = await tablesDB.CreateRow(
    databaseId: "<DATABASE_ID>",
    tableId: "<TABLE_ID>",
    rowId: ID.Unique(),
    data: new Movie { Name = "Spider-Man", ReleaseDate = new DateTime(2002, 5, 3) });
```

### Learn more
You can use the following resources to learn more and get help:
- 🚀 [.NET Quick Start](https://appwrite.io/docs/quick-starts/dotnet)
- 📜 [Appwrite Docs](https://appwrite.io/docs)
- 💬 [Discord Community](https://appwrite.io/discord)
- 🚂 [Appwrite .NET Playground](https://github.com/appwrite/playground-for-dotnet)

## Contribution

This library is auto-generated by Appwrite custom [SDK Generator](https://github.com/appwrite/sdk-generator). To learn more about how you can help us improve this SDK, please check the [contribution guide](https://github.com/appwrite/sdk-generator/blob/main/CONTRIBUTING.md) before sending a pull-request.

## License

Please see the [BSD-3-Clause license](https://raw.githubusercontent.com/appwrite/appwrite/master/LICENSE) file for more information.
