```csharp
using Appwrite;
using Appwrite.Enums;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Analytics analytics = new Analytics(client);

Appwrite.Models.AnalyticsGoal result = await analytics.UpdateGoal(
    propertyId: "<PROPERTY_ID>",
    goalId: "<GOAL_ID>",
    name: "<NAME>", // optional
    type: AnalyticsGoalType.Event, // optional
    eventName: "<EVENT_NAME>", // optional
    pagePath: "<PAGE_PATH>", // optional
    queries: new List<string>() // optional
);

```
