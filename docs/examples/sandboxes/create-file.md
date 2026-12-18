```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Sandboxes sandboxes = new Sandboxes(client);

Appwrite.Models.SandboxFile result = await sandboxes.CreateFile(
    sandboxId: "<SANDBOX_ID>",
    @path: "<PATH>",
    file: InputFile.FromPath("./path-to-files/image.jpg")
);

```
