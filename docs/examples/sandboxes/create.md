```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Sandboxes sandboxes = new Sandboxes(client);

Appwrite.Models.Sandbox result = await sandboxes.Create(
    sandboxId: "<SANDBOX_ID>",
    specification: null, // optional
    timeout: 0, // optional
    idleTimeout: 60, // optional
    variables: [object] // optional
);

```
