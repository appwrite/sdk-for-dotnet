```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

Databases databases = new Databases(client);

Appwrite.Models.Transaction result = await databases.CreateOperations(
    transactionId: "<TRANSACTION_ID>",
    operations: new List<object>
    {
        new Dictionary<string, object>
        {
            { "action", "create" },
            { "databaseId", "<DATABASE_ID>" },
            { "collectionId", "<COLLECTION_ID>" },
            { "documentId", "<DOCUMENT_ID>" },
            { "data", new Dictionary<string, object> { { "name", "Walter O'Brien" } } }
        }
    } // optional
);

```
