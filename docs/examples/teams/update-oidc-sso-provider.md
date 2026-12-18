```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Teams teams = new Teams(client);

Appwrite.Models.SsoProvider result = await teams.UpdateOidcSsoProvider(
    teamId: "<TEAM_ID>",
    providerId: "<PROVIDER_ID>",
    name: "<NAME>",
    roles: new List<string>(),
    clientId: "<CLIENT_ID>",
    clientSecret: "<CLIENT_SECRET>", // optional
    wellKnownURL: null, // optional
    authorizationURL: null, // optional
    tokenURL: null, // optional
    userInfoURL: null, // optional
    enabled: false // optional
);

```
