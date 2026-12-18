```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetSession(""); // The user session to authenticate with

Locale locale = new Locale(client);

Appwrite.Models.PhoneList result = await locale.ListCountriesPhones(
    total: false, // optional
    queries: new List<string>() // optional
);

```
