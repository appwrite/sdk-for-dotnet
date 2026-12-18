```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Sandboxes sandboxes = new Sandboxes(client);

Appwrite.Models.SandboxProcess result = await sandboxes.CreateProcess(
    sandboxId: "<SANDBOX_ID>",
    command: "<COMMAND>", // optional
    pty: false, // optional
    cols: 1, // optional
    rows: 1 // optional
);

```
