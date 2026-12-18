using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Databases : Service
    {
        public Databases(Client client) : base(client)
        {
        }

        /// <para>
        /// Get a list of all databases from the current Appwrite project. You can use
        /// the search parameter to filter your results.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.list` instead.")]
        public Task<Models.DatabaseList> List(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/databases";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "search", search },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DatabaseList Convert(Dictionary<string, object> it)
            {
                return Models.DatabaseList.From(map: it);
            }

            return _client.Call<Models.DatabaseList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Database.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.create` instead.")]
        public Task<Models.Database> Create(string databaseId, string name, bool? enabled = null, string? description = null)
        {
            var apiPath = "/databases";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "databaseId", databaseId },
                { "name", name },
                { "enabled", enabled },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Database Convert(Dictionary<string, object> it)
            {
                return Models.Database.From(map: it);
            }

            return _client.Call<Models.Database>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List transactions across all databases.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.listTransactions` instead.")]
        public Task<Models.TransactionList> ListTransactions(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/databases/transactions";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.TransactionList Convert(Dictionary<string, object> it)
            {
                return Models.TransactionList.From(map: it);
            }

            return _client.Call<Models.TransactionList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new transaction.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createTransaction` instead.")]
        public Task<Models.Transaction> CreateTransaction(long? ttl = null)
        {
            var apiPath = "/databases/transactions";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "ttl", ttl }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Transaction Convert(Dictionary<string, object> it)
            {
                return Models.Transaction.From(map: it);
            }

            return _client.Call<Models.Transaction>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a transaction by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.getTransaction` instead.")]
        public Task<Models.Transaction> GetTransaction(string transactionId)
        {
            if (transactionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"transactionId\"");
            }

            var apiPath = "/databases/transactions/{transactionId}"
                .Replace("{transactionId}", Client.EncodePath(transactionId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Transaction Convert(Dictionary<string, object> it)
            {
                return Models.Transaction.From(map: it);
            }

            return _client.Call<Models.Transaction>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a transaction, to either commit or roll back its operations.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateTransaction` instead.")]
        public Task<Models.Transaction> UpdateTransaction(string transactionId, bool? commit = null, bool? rollback = null)
        {
            if (transactionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"transactionId\"");
            }

            var apiPath = "/databases/transactions/{transactionId}"
                .Replace("{transactionId}", Client.EncodePath(transactionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "commit", commit },
                { "rollback", rollback }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Transaction Convert(Dictionary<string, object> it)
            {
                return Models.Transaction.From(map: it);
            }

            return _client.Call<Models.Transaction>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a transaction by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.deleteTransaction` instead.")]
        public Task<object> DeleteTransaction(string transactionId)
        {
            if (transactionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"transactionId\"");
            }

            var apiPath = "/databases/transactions/{transactionId}"
                .Replace("{transactionId}", Client.EncodePath(transactionId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Create multiple operations in a single transaction.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createOperations` instead.")]
        public Task<Models.Transaction> CreateOperations(string transactionId, List<object>? operations = null)
        {
            if (transactionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"transactionId\"");
            }

            var apiPath = "/databases/transactions/{transactionId}/operations"
                .Replace("{transactionId}", Client.EncodePath(transactionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "operations", operations }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Transaction Convert(Dictionary<string, object> it)
            {
                return Models.Transaction.From(map: it);
            }

            return _client.Call<Models.Transaction>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a database by its unique ID. This endpoint response returns a JSON
        /// object with the database metadata.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.get` instead.")]
        public Task<Models.Database> Get(string databaseId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/databases/{databaseId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Database Convert(Dictionary<string, object> it)
            {
                return Models.Database.From(map: it);
            }

            return _client.Call<Models.Database>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a database by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.update` instead.")]
        public Task<Models.Database> Update(string databaseId, string? name = null, bool? enabled = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/databases/{databaseId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Database Convert(Dictionary<string, object> it)
            {
                return Models.Database.From(map: it);
            }

            return _client.Call<Models.Database>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a database by its unique ID. Only API keys with with databases.write
        /// scope can delete a database.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.delete` instead.")]
        public Task<object> Delete(string databaseId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/databases/{databaseId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Get a list of all collections that belong to the provided databaseId. You
        /// can use the search parameter to filter your results.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.listTables` instead.")]
        public Task<Models.CollectionList> ListCollections(string databaseId, List<string>? queries = null, string? search = null, bool? total = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/databases/{databaseId}/collections"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "search", search },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.CollectionList Convert(Dictionary<string, object> it)
            {
                return Models.CollectionList.From(map: it);
            }

            return _client.Call<Models.CollectionList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Collection. Before using this route, you should create a new
        /// database resource using either a [server
        /// integration](https://appwrite.io/docs/server/databases#databasesCreateCollection)
        /// API or directly from your database console.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createTable` instead.")]
        public Task<Models.Collection> CreateCollection(string databaseId, string collectionId, string name, List<string>? permissions = null, bool? documentSecurity = null, bool? enabled = null, List<object>? attributes = null, List<object>? indexes = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/databases/{databaseId}/collections"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "collectionId", collectionId },
                { "name", name },
                { "permissions", permissions },
                { "documentSecurity", documentSecurity },
                { "enabled", enabled },
                { "attributes", attributes },
                { "indexes", indexes },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Collection Convert(Dictionary<string, object> it)
            {
                return Models.Collection.From(map: it);
            }

            return _client.Call<Models.Collection>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a collection by its unique ID. This endpoint response returns a JSON
        /// object with the collection metadata.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.getTable` instead.")]
        public Task<Models.Collection> GetCollection(string databaseId, string collectionId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Collection Convert(Dictionary<string, object> it)
            {
                return Models.Collection.From(map: it);
            }

            return _client.Call<Models.Collection>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a collection by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateTable` instead.")]
        public Task<Models.Collection> UpdateCollection(string databaseId, string collectionId, string? name = null, List<string>? permissions = null, bool? documentSecurity = null, bool? enabled = null, bool? purge = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "permissions", permissions },
                { "documentSecurity", documentSecurity },
                { "enabled", enabled },
                { "purge", purge },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Collection Convert(Dictionary<string, object> it)
            {
                return Models.Collection.From(map: it);
            }

            return _client.Call<Models.Collection>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a collection by its unique ID. Only users with write permissions
        /// have access to delete this resource.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.deleteTable` instead.")]
        public Task<object> DeleteCollection(string databaseId, string collectionId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// List attributes in the collection.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.listColumns` instead.")]
        public Task<Models.AttributeList> ListAttributes(string databaseId, string collectionId, List<string>? queries = null, bool? total = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.AttributeList Convert(Dictionary<string, object> it)
            {
                return Models.AttributeList.From(map: it);
            }

            return _client.Call<Models.AttributeList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a bigint attribute. Optionally, minimum and maximum values can be
        /// provided.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createBigIntColumn` instead.")]
        public Task<Models.AttributeBigint> CreateBigIntAttribute(string databaseId, string collectionId, string key, bool required, long? min = null, long? max = null, long? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/bigint"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "min", min },
                { "max", max },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeBigint Convert(Dictionary<string, object> it)
            {
                return Models.AttributeBigint.From(map: it);
            }

            return _client.Call<Models.AttributeBigint>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a bigint attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateBigIntColumn` instead.")]
        public Task<Models.AttributeBigint> UpdateBigIntAttribute(string databaseId, string collectionId, string key, bool required, long @default, long? min = null, long? max = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/bigint/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "min", min },
                { "max", max },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeBigint Convert(Dictionary<string, object> it)
            {
                return Models.AttributeBigint.From(map: it);
            }

            return _client.Call<Models.AttributeBigint>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a boolean attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createBooleanColumn` instead.")]
        public Task<Models.AttributeBoolean> CreateBooleanAttribute(string databaseId, string collectionId, string key, bool required, bool? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/boolean"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeBoolean Convert(Dictionary<string, object> it)
            {
                return Models.AttributeBoolean.From(map: it);
            }

            return _client.Call<Models.AttributeBoolean>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a boolean attribute. Changing the `default` value will not update
        /// already existing documents.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateBooleanColumn` instead.")]
        public Task<Models.AttributeBoolean> UpdateBooleanAttribute(string databaseId, string collectionId, string key, bool required, bool @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/boolean/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeBoolean Convert(Dictionary<string, object> it)
            {
                return Models.AttributeBoolean.From(map: it);
            }

            return _client.Call<Models.AttributeBoolean>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a date time attribute according to the ISO 8601 standard.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createDatetimeColumn` instead.")]
        public Task<Models.AttributeDatetime> CreateDatetimeAttribute(string databaseId, string collectionId, string key, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/datetime"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeDatetime Convert(Dictionary<string, object> it)
            {
                return Models.AttributeDatetime.From(map: it);
            }

            return _client.Call<Models.AttributeDatetime>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a date time attribute. Changing the `default` value will not update
        /// already existing documents.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateDatetimeColumn` instead.")]
        public Task<Models.AttributeDatetime> UpdateDatetimeAttribute(string databaseId, string collectionId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/datetime/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeDatetime Convert(Dictionary<string, object> it)
            {
                return Models.AttributeDatetime.From(map: it);
            }

            return _client.Call<Models.AttributeDatetime>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an email attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createEmailColumn` instead.")]
        public Task<Models.AttributeEmail> CreateEmailAttribute(string databaseId, string collectionId, string key, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/email"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeEmail Convert(Dictionary<string, object> it)
            {
                return Models.AttributeEmail.From(map: it);
            }

            return _client.Call<Models.AttributeEmail>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an email attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateEmailColumn` instead.")]
        public Task<Models.AttributeEmail> UpdateEmailAttribute(string databaseId, string collectionId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/email/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeEmail Convert(Dictionary<string, object> it)
            {
                return Models.AttributeEmail.From(map: it);
            }

            return _client.Call<Models.AttributeEmail>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an enum attribute. The `elements` param acts as a white-list of
        /// accepted values for this attribute. 
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createEnumColumn` instead.")]
        public Task<Models.AttributeEnum> CreateEnumAttribute(string databaseId, string collectionId, string key, List<string> elements, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/enum"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "elements", elements },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeEnum Convert(Dictionary<string, object> it)
            {
                return Models.AttributeEnum.From(map: it);
            }

            return _client.Call<Models.AttributeEnum>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an enum attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateEnumColumn` instead.")]
        public Task<Models.AttributeEnum> UpdateEnumAttribute(string databaseId, string collectionId, string key, List<string> elements, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/enum/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "elements", elements },
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeEnum Convert(Dictionary<string, object> it)
            {
                return Models.AttributeEnum.From(map: it);
            }

            return _client.Call<Models.AttributeEnum>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a float attribute. Optionally, minimum and maximum values can be
        /// provided.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createFloatColumn` instead.")]
        public Task<Models.AttributeFloat> CreateFloatAttribute(string databaseId, string collectionId, string key, bool required, double? min = null, double? max = null, double? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/float"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "min", min },
                { "max", max },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeFloat Convert(Dictionary<string, object> it)
            {
                return Models.AttributeFloat.From(map: it);
            }

            return _client.Call<Models.AttributeFloat>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a float attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateFloatColumn` instead.")]
        public Task<Models.AttributeFloat> UpdateFloatAttribute(string databaseId, string collectionId, string key, bool required, double @default, double? min = null, double? max = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/float/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "min", min },
                { "max", max },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeFloat Convert(Dictionary<string, object> it)
            {
                return Models.AttributeFloat.From(map: it);
            }

            return _client.Call<Models.AttributeFloat>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an integer attribute. Optionally, minimum and maximum values can be
        /// provided.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createIntegerColumn` instead.")]
        public Task<Models.AttributeInteger> CreateIntegerAttribute(string databaseId, string collectionId, string key, bool required, long? min = null, long? max = null, long? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/integer"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "min", min },
                { "max", max },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeInteger Convert(Dictionary<string, object> it)
            {
                return Models.AttributeInteger.From(map: it);
            }

            return _client.Call<Models.AttributeInteger>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an integer attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateIntegerColumn` instead.")]
        public Task<Models.AttributeInteger> UpdateIntegerAttribute(string databaseId, string collectionId, string key, bool required, long @default, long? min = null, long? max = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/integer/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "min", min },
                { "max", max },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeInteger Convert(Dictionary<string, object> it)
            {
                return Models.AttributeInteger.From(map: it);
            }

            return _client.Call<Models.AttributeInteger>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create IP address attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createIpColumn` instead.")]
        public Task<Models.AttributeIp> CreateIpAttribute(string databaseId, string collectionId, string key, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/ip"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeIp Convert(Dictionary<string, object> it)
            {
                return Models.AttributeIp.From(map: it);
            }

            return _client.Call<Models.AttributeIp>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an ip attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateIpColumn` instead.")]
        public Task<Models.AttributeIp> UpdateIpAttribute(string databaseId, string collectionId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/ip/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeIp Convert(Dictionary<string, object> it)
            {
                return Models.AttributeIp.From(map: it);
            }

            return _client.Call<Models.AttributeIp>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a geometric line attribute.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createLineColumn` instead.")]
        public Task<Models.AttributeLine> CreateLineAttribute(string databaseId, string collectionId, string key, bool required, List<List<object>>? @default = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/line"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeLine Convert(Dictionary<string, object> it)
            {
                return Models.AttributeLine.From(map: it);
            }

            return _client.Call<Models.AttributeLine>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a line attribute. Changing the `default` value will not update
        /// already existing documents.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateLineColumn` instead.")]
        public Task<Models.AttributeLine> UpdateLineAttribute(string databaseId, string collectionId, string key, bool required, List<List<object>>? @default = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/line/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeLine Convert(Dictionary<string, object> it)
            {
                return Models.AttributeLine.From(map: it);
            }

            return _client.Call<Models.AttributeLine>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a longtext attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createLongtextColumn` instead.")]
        public Task<Models.AttributeLongtext> CreateLongtextAttribute(string databaseId, string collectionId, string key, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/longtext"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "encrypt", encrypt },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeLongtext Convert(Dictionary<string, object> it)
            {
                return Models.AttributeLongtext.From(map: it);
            }

            return _client.Call<Models.AttributeLongtext>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a longtext attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateLongtextColumn` instead.")]
        public Task<Models.AttributeLongtext> UpdateLongtextAttribute(string databaseId, string collectionId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/longtext/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeLongtext Convert(Dictionary<string, object> it)
            {
                return Models.AttributeLongtext.From(map: it);
            }

            return _client.Call<Models.AttributeLongtext>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a mediumtext attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createMediumtextColumn` instead.")]
        public Task<Models.AttributeMediumtext> CreateMediumtextAttribute(string databaseId, string collectionId, string key, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/mediumtext"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "encrypt", encrypt },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeMediumtext Convert(Dictionary<string, object> it)
            {
                return Models.AttributeMediumtext.From(map: it);
            }

            return _client.Call<Models.AttributeMediumtext>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a mediumtext attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateMediumtextColumn` instead.")]
        public Task<Models.AttributeMediumtext> UpdateMediumtextAttribute(string databaseId, string collectionId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/mediumtext/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeMediumtext Convert(Dictionary<string, object> it)
            {
                return Models.AttributeMediumtext.From(map: it);
            }

            return _client.Call<Models.AttributeMediumtext>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a geometric point attribute.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createPointColumn` instead.")]
        public Task<Models.AttributePoint> CreatePointAttribute(string databaseId, string collectionId, string key, bool required, List<double>? @default = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/point"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributePoint Convert(Dictionary<string, object> it)
            {
                return Models.AttributePoint.From(map: it);
            }

            return _client.Call<Models.AttributePoint>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a point attribute. Changing the `default` value will not update
        /// already existing documents.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updatePointColumn` instead.")]
        public Task<Models.AttributePoint> UpdatePointAttribute(string databaseId, string collectionId, string key, bool required, List<double>? @default = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/point/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributePoint Convert(Dictionary<string, object> it)
            {
                return Models.AttributePoint.From(map: it);
            }

            return _client.Call<Models.AttributePoint>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a geometric polygon attribute.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createPolygonColumn` instead.")]
        public Task<Models.AttributePolygon> CreatePolygonAttribute(string databaseId, string collectionId, string key, bool required, List<List<object>>? @default = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/polygon"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributePolygon Convert(Dictionary<string, object> it)
            {
                return Models.AttributePolygon.From(map: it);
            }

            return _client.Call<Models.AttributePolygon>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a polygon attribute. Changing the `default` value will not update
        /// already existing documents.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updatePolygonColumn` instead.")]
        public Task<Models.AttributePolygon> UpdatePolygonAttribute(string databaseId, string collectionId, string key, bool required, List<List<object>>? @default = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/polygon/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributePolygon Convert(Dictionary<string, object> it)
            {
                return Models.AttributePolygon.From(map: it);
            }

            return _client.Call<Models.AttributePolygon>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create relationship attribute. [Learn more about relationship
        /// attributes](https://appwrite.io/docs/databases-relationships#relationship-attributes).
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createRelationshipColumn` instead.")]
        public Task<Models.AttributeRelationship> CreateRelationshipAttribute(string databaseId, string collectionId, string relatedCollectionId, Appwrite.Enums.RelationshipType type, bool? twoWay = null, string? key = null, string? twoWayKey = null, Appwrite.Enums.RelationMutate? onDelete = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/relationship"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "relatedCollectionId", relatedCollectionId },
                { "type", type?.Value },
                { "twoWay", twoWay },
                { "key", key },
                { "twoWayKey", twoWayKey },
                { "onDelete", onDelete?.Value },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeRelationship Convert(Dictionary<string, object> it)
            {
                return Models.AttributeRelationship.From(map: it);
            }

            return _client.Call<Models.AttributeRelationship>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update relationship attribute. [Learn more about relationship
        /// attributes](https://appwrite.io/docs/databases-relationships#relationship-attributes).
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateRelationshipColumn` instead.")]
        public Task<Models.AttributeRelationship> UpdateRelationshipAttribute(string databaseId, string collectionId, string key, Appwrite.Enums.RelationMutate? onDelete = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/relationship/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "onDelete", onDelete?.Value },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeRelationship Convert(Dictionary<string, object> it)
            {
                return Models.AttributeRelationship.From(map: it);
            }

            return _client.Call<Models.AttributeRelationship>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a string attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createStringColumn` instead.")]
        public Task<Models.AttributeString> CreateStringAttribute(string databaseId, string collectionId, string key, long size, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/string"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "size", size },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "encrypt", encrypt },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeString Convert(Dictionary<string, object> it)
            {
                return Models.AttributeString.From(map: it);
            }

            return _client.Call<Models.AttributeString>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a string attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateStringColumn` instead.")]
        public Task<Models.AttributeString> UpdateStringAttribute(string databaseId, string collectionId, string key, bool required, string @default, long? size = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/string/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "size", size },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeString Convert(Dictionary<string, object> it)
            {
                return Models.AttributeString.From(map: it);
            }

            return _client.Call<Models.AttributeString>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a text attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createTextColumn` instead.")]
        public Task<Models.AttributeText> CreateTextAttribute(string databaseId, string collectionId, string key, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/text"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "encrypt", encrypt },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeText Convert(Dictionary<string, object> it)
            {
                return Models.AttributeText.From(map: it);
            }

            return _client.Call<Models.AttributeText>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a text attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateTextColumn` instead.")]
        public Task<Models.AttributeText> UpdateTextAttribute(string databaseId, string collectionId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/text/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeText Convert(Dictionary<string, object> it)
            {
                return Models.AttributeText.From(map: it);
            }

            return _client.Call<Models.AttributeText>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a URL attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createUrlColumn` instead.")]
        public Task<Models.AttributeUrl> CreateUrlAttribute(string databaseId, string collectionId, string key, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/url"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeUrl Convert(Dictionary<string, object> it)
            {
                return Models.AttributeUrl.From(map: it);
            }

            return _client.Call<Models.AttributeUrl>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an url attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateUrlColumn` instead.")]
        public Task<Models.AttributeUrl> UpdateUrlAttribute(string databaseId, string collectionId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/url/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeUrl Convert(Dictionary<string, object> it)
            {
                return Models.AttributeUrl.From(map: it);
            }

            return _client.Call<Models.AttributeUrl>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a varchar attribute.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createVarcharColumn` instead.")]
        public Task<Models.AttributeVarchar> CreateVarcharAttribute(string databaseId, string collectionId, string key, long size, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/varchar"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "size", size },
                { "required", required },
                { "default", @default },
                { "array", array },
                { "encrypt", encrypt },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeVarchar Convert(Dictionary<string, object> it)
            {
                return Models.AttributeVarchar.From(map: it);
            }

            return _client.Call<Models.AttributeVarchar>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a varchar attribute. Changing the `default` value will not update
        /// already existing documents.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateVarcharColumn` instead.")]
        public Task<Models.AttributeVarchar> UpdateVarcharAttribute(string databaseId, string collectionId, string key, bool required, string @default, long? size = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/varchar/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required },
                { "default", @default },
                { "size", size },
                { "newKey", newKey },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AttributeVarchar Convert(Dictionary<string, object> it)
            {
                return Models.AttributeVarchar.From(map: it);
            }

            return _client.Call<Models.AttributeVarchar>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get attribute by ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.getColumn` instead.")]
        public Task<object> GetAttribute(string databaseId, string collectionId, string key)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static object Convert(Dictionary<string, object> it)
            {
                if (it.TryGetValue("type", out var typeValue1) && typeValue1?.ToString() == "string" && it.TryGetValue("format", out var formatValue1) && formatValue1?.ToString() == "email")
                {
                    return Appwrite.Models.AttributeEmail.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue2) && typeValue2?.ToString() == "string" && it.TryGetValue("format", out var formatValue2) && formatValue2?.ToString() == "enum")
                {
                    return Appwrite.Models.AttributeEnum.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue3) && typeValue3?.ToString() == "string" && it.TryGetValue("format", out var formatValue3) && formatValue3?.ToString() == "url")
                {
                    return Appwrite.Models.AttributeUrl.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue4) && typeValue4?.ToString() == "string" && it.TryGetValue("format", out var formatValue4) && formatValue4?.ToString() == "ip")
                {
                    return Appwrite.Models.AttributeIp.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue5) && typeValue5?.ToString() == "boolean")
                {
                    return Appwrite.Models.AttributeBoolean.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue6) && typeValue6?.ToString() == "bigint")
                {
                    return Appwrite.Models.AttributeBigint.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue7) && typeValue7?.ToString() == "integer")
                {
                    return Appwrite.Models.AttributeInteger.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue8) && typeValue8?.ToString() == "double")
                {
                    return Appwrite.Models.AttributeFloat.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue9) && typeValue9?.ToString() == "datetime")
                {
                    return Appwrite.Models.AttributeDatetime.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue10) && typeValue10?.ToString() == "relationship")
                {
                    return Appwrite.Models.AttributeRelationship.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue11) && typeValue11?.ToString() == "point")
                {
                    return Appwrite.Models.AttributePoint.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue12) && typeValue12?.ToString() == "linestring")
                {
                    return Appwrite.Models.AttributeLine.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue13) && typeValue13?.ToString() == "polygon")
                {
                    return Appwrite.Models.AttributePolygon.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue14) && typeValue14?.ToString() == "varchar")
                {
                    return Appwrite.Models.AttributeVarchar.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue15) && typeValue15?.ToString() == "text")
                {
                    return Appwrite.Models.AttributeText.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue16) && typeValue16?.ToString() == "mediumtext")
                {
                    return Appwrite.Models.AttributeMediumtext.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue17) && typeValue17?.ToString() == "longtext")
                {
                    return Appwrite.Models.AttributeLongtext.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue18) && typeValue18?.ToString() == "string")
                {
                    return Appwrite.Models.AttributeString.From(map: it);
                }
                throw new System.Exception("Unable to match response to any expected response model");
            }

            return _client.Call<object>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Deletes an attribute.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.deleteColumn` instead.")]
        public Task<object> DeleteAttribute(string databaseId, string collectionId, string key)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/attributes/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Get a list of all the user's documents in a given collection. You can use
        /// the query params to filter your results.
        /// 
        /// Documents returned by aggregate, groupBy or distinct queries hold only the
        /// attributes they select, group or aggregate, typed as a document types them,
        /// with a joined attribute named by its join alias (`alias.attribute`). The
        /// response omits their `$id`, `$sequence`, `$createdAt`, `$updatedAt`,
        /// `$permissions`, `$databaseId` and `$collectionId` unless they select or
        /// group it, and those of a right or full join document that no document of
        /// this collection matched. SDK document models fill omitted system attributes
        /// with empty values.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.listRows` instead.")]
        public Task<Models.DocumentList> ListDocuments(string databaseId, string collectionId, List<string>? queries = null, string? transactionId = null, bool? total = null, long? ttl = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "transactionId", transactionId },
                { "total", total },
                { "ttl", ttl }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DocumentList Convert(Dictionary<string, object> it)
            {
                return Models.DocumentList.From(map: it);
            }

            return _client.Call<Models.DocumentList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Document. Before using this route, you should create a new
        /// collection resource using either a [server
        /// integration](https://appwrite.io/docs/server/databases#databasesCreateCollection)
        /// API or directly from your database console.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createRow` instead.")]
        public Task<Models.Document> CreateDocument(string databaseId, string collectionId, string documentId, object data, List<string>? permissions = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "documentId", documentId },
                { "data", data },
                { "permissions", permissions },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Document Convert(Dictionary<string, object> it)
            {
                return Models.Document.From(map: it);
            }

            return _client.Call<Models.Document>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create new Documents. Before using this route, you should create a new
        /// collection resource using either a [server
        /// integration](https://appwrite.io/docs/server/databases#databasesCreateCollection)
        /// API or directly from your database console.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createRows` instead.")]
        public Task<Models.DocumentList> CreateDocuments(string databaseId, string collectionId, List<object> documents, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "documents", documents },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.DocumentList Convert(Dictionary<string, object> it)
            {
                return Models.DocumentList.From(map: it);
            }

            return _client.Call<Models.DocumentList>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create or update Documents. Before using this route, you should create a
        /// new collection resource using either a [server
        /// integration](https://appwrite.io/docs/server/databases#databasesCreateCollection)
        /// API or directly from your database console.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.upsertRows` instead.")]
        public Task<Models.DocumentList> UpsertDocuments(string databaseId, string collectionId, List<object> documents, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "documents", documents },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.DocumentList Convert(Dictionary<string, object> it)
            {
                return Models.DocumentList.From(map: it);
            }

            return _client.Call<Models.DocumentList>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update all documents that match your queries, if no queries are submitted
        /// then all documents are updated. You can pass only specific fields to be
        /// updated.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateRows` instead.")]
        public Task<Models.DocumentList> UpdateDocuments(string databaseId, string collectionId, object? data = null, List<string>? queries = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "data", data },
                { "queries", queries },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.DocumentList Convert(Dictionary<string, object> it)
            {
                return Models.DocumentList.From(map: it);
            }

            return _client.Call<Models.DocumentList>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Bulk delete documents using queries, if no queries are passed then all
        /// documents are deleted.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.deleteRows` instead.")]
        public Task<Models.DocumentList> DeleteDocuments(string databaseId, string collectionId, List<string>? queries = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.DocumentList Convert(Dictionary<string, object> it)
            {
                return Models.DocumentList.From(map: it);
            }

            return _client.Call<Models.DocumentList>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all the user's documents in a given collection using a POST
        /// request. This behaves identically to the list documents endpoint but
        /// accepts the queries in the request body, allowing much larger `queries`
        /// arrays than can fit in a URL query string.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createQuery` instead.")]
        public Task<Models.DocumentList> CreateQuery(string databaseId, string collectionId, List<string>? queries = null, string? transactionId = null, bool? total = null, long? ttl = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents/query"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "transactionId", transactionId },
                { "total", total },
                { "ttl", ttl }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.DocumentList Convert(Dictionary<string, object> it)
            {
                return Models.DocumentList.From(map: it);
            }

            return _client.Call<Models.DocumentList>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a document by its unique ID. This endpoint response returns a JSON
        /// object with the document data.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.getRow` instead.")]
        public Task<Models.Document> GetDocument(string databaseId, string collectionId, string documentId, List<string>? queries = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (documentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"documentId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents/{documentId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{documentId}", Client.EncodePath(documentId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Document Convert(Dictionary<string, object> it)
            {
                return Models.Document.From(map: it);
            }

            return _client.Call<Models.Document>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create or update a Document. Before using this route, you should create a
        /// new collection resource using either a [server
        /// integration](https://appwrite.io/docs/server/databases#databasesCreateCollection)
        /// API or directly from your database console.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.upsertRow` instead.")]
        public Task<Models.Document> UpsertDocument(string databaseId, string collectionId, string documentId, object? data = null, List<string>? permissions = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (documentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"documentId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents/{documentId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{documentId}", Client.EncodePath(documentId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "data", data },
                { "permissions", permissions },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Document Convert(Dictionary<string, object> it)
            {
                return Models.Document.From(map: it);
            }

            return _client.Call<Models.Document>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a document by its unique ID. Using the patch method you can pass
        /// only specific fields that will get updated.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateRow` instead.")]
        public Task<Models.Document> UpdateDocument(string databaseId, string collectionId, string documentId, object? data = null, List<string>? permissions = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (documentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"documentId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents/{documentId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{documentId}", Client.EncodePath(documentId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "data", data },
                { "permissions", permissions },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Document Convert(Dictionary<string, object> it)
            {
                return Models.Document.From(map: it);
            }

            return _client.Call<Models.Document>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a document by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.deleteRow` instead.")]
        public Task<object> DeleteDocument(string databaseId, string collectionId, string documentId, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (documentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"documentId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents/{documentId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{documentId}", Client.EncodePath(documentId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Decrement a specific attribute of a document by a given value.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.decrementRowColumn` instead.")]
        public Task<Models.Document> DecrementDocumentAttribute(string databaseId, string collectionId, string documentId, string attribute, double? @value = null, double? min = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (documentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"documentId\"");
            }

            if (attribute == "")
            {
                throw new AppwriteException("Missing required parameter: \"attribute\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents/{documentId}/{attribute}/decrement"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{documentId}", Client.EncodePath(documentId))
                .Replace("{attribute}", Client.EncodePath(attribute));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "value", @value },
                { "min", min },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Document Convert(Dictionary<string, object> it)
            {
                return Models.Document.From(map: it);
            }

            return _client.Call<Models.Document>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Increment a specific attribute of a document by a given value.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.incrementRowColumn` instead.")]
        public Task<Models.Document> IncrementDocumentAttribute(string databaseId, string collectionId, string documentId, string attribute, double? @value = null, double? max = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (documentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"documentId\"");
            }

            if (attribute == "")
            {
                throw new AppwriteException("Missing required parameter: \"attribute\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/documents/{documentId}/{attribute}/increment"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{documentId}", Client.EncodePath(documentId))
                .Replace("{attribute}", Client.EncodePath(attribute));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "value", @value },
                { "max", max },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Document Convert(Dictionary<string, object> it)
            {
                return Models.Document.From(map: it);
            }

            return _client.Call<Models.Document>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List indexes in the collection.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.listIndexes` instead.")]
        public Task<Models.IndexList> ListIndexes(string databaseId, string collectionId, List<string>? queries = null, bool? total = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/indexes"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.IndexList Convert(Dictionary<string, object> it)
            {
                return Models.IndexList.From(map: it);
            }

            return _client.Call<Models.IndexList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Creates an index on the attributes listed. Your index should include all
        /// the attributes you will query in a single request.
        /// Type can be `key`, `fulltext`, `unique`, `spatial`, or `trigram`. `trigram`
        /// is only available on PostgreSQL and lets `contains`, `startsWith`, and
        /// `endsWith` queries on string attributes use an index.
        /// Relationship attributes can be indexed only on the side that stores the
        /// related ID on this collection: either side of a one-to-one, the parent side
        /// of a many-to-one, or the child side of a one-to-many. Many-to-many
        /// relationships, the parent side of a one-to-many, and the child side of a
        /// many-to-one store nothing on this collection and cannot be indexed.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.createIndex` instead.")]
        public Task<Models.Index> CreateIndex(string databaseId, string collectionId, string key, Appwrite.Enums.DatabasesIndexType type, List<string> attributes, List<Appwrite.Enums.OrderBy>? orders = null, List<long>? lengths = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/indexes"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "type", type?.Value },
                { "attributes", attributes },
                { "orders", orders?.Select(e => e.Value).ToList() },
                { "lengths", lengths },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Index Convert(Dictionary<string, object> it)
            {
                return Models.Index.From(map: it);
            }

            return _client.Call<Models.Index>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get an index by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.getIndex` instead.")]
        public Task<Models.Index> GetIndex(string databaseId, string collectionId, string key)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/indexes/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Index Convert(Dictionary<string, object> it)
            {
                return Models.Index.From(map: it);
            }

            return _client.Call<Models.Index>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete an index.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.deleteIndex` instead.")]
        public Task<object> DeleteIndex(string databaseId, string collectionId, string key)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (collectionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"collectionId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/databases/{databaseId}/collections/{collectionId}/indexes/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{collectionId}", Client.EncodePath(collectionId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

    }
}
