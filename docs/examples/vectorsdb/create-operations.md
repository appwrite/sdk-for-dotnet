```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

VectorsDB vectorsDB = new VectorsDB(client);

Appwrite.Models.Transaction result = await vectorsDB.CreateOperations(
    transactionId: "<TRANSACTION_ID>",
    operations: new List<object>
    {
        new Dictionary<string, object>
        {
            { "action", "create" },
            { "databaseId", "<DATABASE_ID>" },
            { "collectionId", "<COLLECTION_ID>" },
            { "documentId", "<DOCUMENT_ID>" },
            { "data", new Dictionary<string, object> { { "embeddings", new List<object> { 0.12, -0.55, 0.88, 1.02 } }, { "metadata", new Dictionary<string, object> { { "name", "First document" } } } } }
        }
    } // optional
);

```
