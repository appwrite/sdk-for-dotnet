```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Teams teams = new Teams(client);

Appwrite.Models.SsoDomainList result = await teams.ListSSODomains(
    teamId: "<TEAM_ID>",
    queries: new List<string>(), // optional
    total: false // optional
);

```
