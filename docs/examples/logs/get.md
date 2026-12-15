```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Logs logs = new Logs(client);

Appwrite.Models.RuntimeLog result = await logs.Get(
    logId: "<LOG_ID>",
    resourceType: "functions",
    resourceId: "<RESOURCE_ID>"
);

```
