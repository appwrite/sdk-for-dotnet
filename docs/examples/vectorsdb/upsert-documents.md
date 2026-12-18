```csharp
using Appwrite;
using Appwrite.Models;
using Appwrite.Services;

Client client = new Client()
    .SetEndpoint("https://<REGION>.cloud.appwrite.io/v1") // Your API Endpoint
    .SetProject("<YOUR_PROJECT_ID>") // Your project ID
    .SetKey("<YOUR_API_KEY>"); // Your secret API key

VectorsDB vectorsDB = new VectorsDB(client);

Appwrite.Models.DocumentList result = await vectorsDB.UpsertDocuments(
    databaseId: "<DATABASE_ID>",
    collectionId: "<COLLECTION_ID>",
    documents: new List<object>
    {
        new Dictionary<string, object>
        {
            { "$id", "example1" },
            { "embeddings", new List<object> { 0.12, -0.55, 0.88, 1.02 } },
            { "metadata", new Dictionary<string, object> { { "name", "First document" } } }
        }
    },
    transactionId: "<TRANSACTION_ID>" // optional
);

```
