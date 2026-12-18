```csharp
using Appwrite;
using Appwrite.Enums;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Messaging messaging = new Messaging(client);

Appwrite.Models.Message result = await messaging.UpdatePush(
    messageId: "<MESSAGE_ID>",
    topics: new List<string>(), // optional
    users: new List<string>(), // optional
    targets: new List<string>(), // optional
    title: "<TITLE>", // optional
    body: "<BODY>", // optional
    data: [object], // optional
    action: "<ACTION>", // optional
    image: "<ID1:ID2>", // optional
    icon: "<ICON>", // optional
    sound: "<SOUND>", // optional
    color: "<COLOR>", // optional
    tag: "<TAG>", // optional
    badge: 1, // optional
    draft: false, // optional
    scheduledAt: "2020-10-15T06:38:00.000+00:00", // optional
    contentAvailable: false, // optional
    critical: false, // optional
    priority: MessagePriority.Normal, // optional
    channelId: "<CHANNEL_ID>", // optional
    mutableContent: false // optional
);

```
