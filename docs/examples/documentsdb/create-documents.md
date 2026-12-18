```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetSession(""); // The user session to authenticate with

DocumentsDB documentsDB = new DocumentsDB(client);

Appwrite.Models.DocumentList result = await documentsDB.CreateDocuments(
    databaseId: "<DATABASE_ID>",
    collectionId: "<COLLECTION_ID>",
    documents: new List<object>
    {
        new Dictionary<string, object>
        {
            { "$id", "example1" },
            { "username", "walter.obrien" },
            { "email", "walter.obrien@example.com" },
            { "fullName", "Walter O'Brien" },
            { "age", 30 },
            { "isAdmin", false }
        }
    },
    transactionId: "<TRANSACTION_ID>" // optional
);

```
