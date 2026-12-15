```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Logs logs = new Logs(client);

Appwrite.Models.RuntimeLogList result = await logs.List(
    resourceType: "functions", // optional
    resourceId: "<RESOURCE_ID>", // optional
    queries: new List<string>(), // optional
    total: false // optional
);

```
