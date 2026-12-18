using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class TablesDB : Service
    {
        public TablesDB(Client client) : base(client)
        {
        }

        /// <para>
        /// Get a list of all databases from the current Appwrite project. You can use
        /// the search parameter to filter your results.
        /// </para>
        /// </summary>
        public Task<Models.DatabaseList> List(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/tablesdb";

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
        public Task<Models.Database> Create(string databaseId, string name, bool? enabled = null, string? description = null, string? specification = null, long? replicas = null, string? syncMode = null)
        {
            var apiPath = "/tablesdb";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "databaseId", databaseId },
                { "name", name },
                { "enabled", enabled },
                { "description", description },
                { "specification", specification },
                { "replicas", replicas },
                { "syncMode", syncMode }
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
        /// List the dedicated database specifications available on the current plan.
        /// Each specification reports its resource limits, its own prices and overage
        /// rates, and whether it is enabled for the organization.
        /// </para>
        /// </summary>
        public Task<Models.DedicatedDatabaseSpecificationList> ListSpecifications()
        {
            var apiPath = "/tablesdb/specifications";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DedicatedDatabaseSpecificationList Convert(Dictionary<string, object> it)
            {
                return Models.DedicatedDatabaseSpecificationList.From(map: it);
            }

            return _client.Call<Models.DedicatedDatabaseSpecificationList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List transactions across all databases.
        /// </para>
        /// </summary>
        public Task<Models.TransactionList> ListTransactions(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/tablesdb/transactions";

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
        public Task<Models.Transaction> CreateTransaction(long? ttl = null)
        {
            var apiPath = "/tablesdb/transactions";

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
        public Task<Models.Transaction> GetTransaction(string transactionId)
        {
            if (transactionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"transactionId\"");
            }

            var apiPath = "/tablesdb/transactions/{transactionId}"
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
        public Task<Models.Transaction> UpdateTransaction(string transactionId, bool? commit = null, bool? rollback = null)
        {
            if (transactionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"transactionId\"");
            }

            var apiPath = "/tablesdb/transactions/{transactionId}"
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
        public Task<object> DeleteTransaction(string transactionId)
        {
            if (transactionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"transactionId\"");
            }

            var apiPath = "/tablesdb/transactions/{transactionId}"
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
        public Task<Models.Transaction> CreateOperations(string transactionId, List<object>? operations = null)
        {
            if (transactionId == "")
            {
                throw new AppwriteException("Missing required parameter: \"transactionId\"");
            }

            var apiPath = "/tablesdb/transactions/{transactionId}/operations"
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
        public Task<Models.Database> Get(string databaseId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}"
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
        public Task<Models.Database> Update(string databaseId, string? name = null, bool? enabled = null, string? description = null, string? specification = null, long? replicas = null, string? syncMode = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "description", description },
                { "specification", specification },
                { "replicas", replicas },
                { "syncMode", syncMode }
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
        public Task<object> Delete(string databaseId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}"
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
        /// Trigger a manual failover for a dedicated database with high availability
        /// enabled. Promotes a replica to primary. The failover runs asynchronously;
        /// poll the database document for status updates. A database left
        /// mid-operation also accepts this call as a repair once nothing is driving
        /// the operation it is stuck in. Repairing a failover that did not finish, a
        /// `failed` database, a stranded upgrade or migrate, or a stranded compute
        /// resize additionally requires `targetReplicaId` to name the member to
        /// promote, because the default target may be the member that operation
        /// already promoted.
        /// </para>
        /// </summary>
        public Task<Models.DedicatedDatabase> CreateFailover(string databaseId, string? targetReplicaId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/failovers"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "targetReplicaId", targetReplicaId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.DedicatedDatabase Convert(Dictionary<string, object> it)
            {
                return Models.DedicatedDatabase.From(map: it);
            }

            return _client.Call<Models.DedicatedDatabase>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List the dedicated migrations for a TablesDB database. A database has at
        /// most one in-flight migration.
        /// </para>
        /// </summary>
        public Task<Models.DatabaseMigrationList> ListMigrations(string databaseId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/migrations"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DatabaseMigrationList Convert(Dictionary<string, object> it)
            {
                return Models.DatabaseMigrationList.From(map: it);
            }

            return _client.Call<Models.DatabaseMigrationList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Start migrating a serverless TablesDB database onto a dedicated MySQL
        /// compute. Data is copied to the target while the source stays live. Reads
        /// continue throughout. Row writes are held for up to a few seconds while
        /// routing switches to the dedicated compute and are never refused; a write
        /// the switch has not absorbed within that hold proceeds and is carried across
        /// to the dedicated compute. Schema changes (tables, columns, indexes) are
        /// refused from creation until the cutover completes, and resume once the
        /// migration is `soaking`.
        /// </para>
        /// </summary>
        public Task<Models.DatabaseMigration> CreateMigration(string databaseId, string specification, bool? autoCutover = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/migrations"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "specification", specification },
                { "autoCutover", autoCutover }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.DatabaseMigration Convert(Dictionary<string, object> it)
            {
                return Models.DatabaseMigration.From(map: it);
            }

            return _client.Call<Models.DatabaseMigration>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a single dedicated migration for a TablesDB database by its ID.
        /// </para>
        /// </summary>
        public Task<Models.DatabaseMigration> GetMigration(string databaseId, string migrationId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (migrationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"migrationId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/migrations/{migrationId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{migrationId}", Client.EncodePath(migrationId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DatabaseMigration Convert(Dictionary<string, object> it)
            {
                return Models.DatabaseMigration.From(map: it);
            }

            return _client.Call<Models.DatabaseMigration>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Abort an in-flight TablesDB dedicated migration. Only allowed before
        /// cutover; once the migration has cut over it cannot be aborted.
        /// </para>
        /// </summary>
        public Task<object> DeleteMigration(string databaseId, string migrationId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (migrationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"migrationId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/migrations/{migrationId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{migrationId}", Client.EncodePath(migrationId));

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
        /// Cut a verified TablesDB migration over to its dedicated compute. Only
        /// applies to a migration created with `autoCutover` disabled, which waits at
        /// `ready_to_cutover` until this is called. The routing flip happens shortly
        /// after this returns. Reads are unaffected; row writes are held for up to a
        /// few seconds while it lands and are never refused; a write the flip has not
        /// absorbed within that hold proceeds and is carried across to the dedicated
        /// compute. One call buys one attempt: a cutover that fails a check returns
        /// the migration to `verifying` and parks it again, so call this once more to
        /// retry.
        /// </para>
        /// </summary>
        public Task<Models.DatabaseMigration> CreateCutover(string databaseId, string migrationId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (migrationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"migrationId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/migrations/{migrationId}/cutovers"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{migrationId}", Client.EncodePath(migrationId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.DatabaseMigration Convert(Dictionary<string, object> it)
            {
                return Models.DatabaseMigration.From(map: it);
            }

            return _client.Call<Models.DatabaseMigration>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List the lifecycle operations recorded for a dedicated database, newest
        /// first. Every provision, update, restore, backup and replication action is
        /// recorded here with its outcome, including an attempt that was abandoned
        /// because another worker took over the database.
        /// </para>
        /// </summary>
        public Task<Models.DedicatedDatabaseOperationList> ListOperations(string databaseId, string? status = null, long? limit = null, long? offset = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/operations"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "status", status },
                { "limit", limit },
                { "offset", offset }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DedicatedDatabaseOperationList Convert(Dictionary<string, object> it)
            {
                return Models.DedicatedDatabaseOperationList.From(map: it);
            }

            return _client.Call<Models.DedicatedDatabaseOperationList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get high availability status for a dedicated database. Returns replica
        /// statuses, replication lag, and sync mode.
        /// </para>
        /// </summary>
        public Task<Models.DedicatedDatabaseReplicas> GetReplicas(string databaseId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/replicas"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DedicatedDatabaseReplicas Convert(Dictionary<string, object> it)
            {
                return Models.DedicatedDatabaseReplicas.From(map: it);
            }

            return _client.Call<Models.DedicatedDatabaseReplicas>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get real-time health and status information for a dedicated database.
        /// Returns health status, readiness, uptime, connection info, replica status,
        /// and volume information.
        /// </para>
        /// </summary>
        public Task<Models.DatabaseStatus> GetStatus(string databaseId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/status"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DatabaseStatus Convert(Dictionary<string, object> it)
            {
                return Models.DatabaseStatus.From(map: it);
            }

            return _client.Call<Models.DatabaseStatus>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all tables that belong to the provided databaseId. You can
        /// use the search parameter to filter your results.
        /// </para>
        /// </summary>
        public Task<Models.TableList> ListTables(string databaseId, List<string>? queries = null, string? search = null, bool? total = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables"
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


            static Models.TableList Convert(Dictionary<string, object> it)
            {
                return Models.TableList.From(map: it);
            }

            return _client.Call<Models.TableList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Table. Before using this route, you should create a new
        /// database resource using either a [server
        /// integration](https://appwrite.io/docs/references/cloud/server-dart/tablesDB#createTable)
        /// API or directly from your database console.
        /// </para>
        /// </summary>
        public Task<Models.Table> CreateTable(string databaseId, string tableId, string name, List<string>? permissions = null, bool? rowSecurity = null, bool? enabled = null, List<object>? columns = null, List<object>? indexes = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables"
                .Replace("{databaseId}", Client.EncodePath(databaseId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "tableId", tableId },
                { "name", name },
                { "permissions", permissions },
                { "rowSecurity", rowSecurity },
                { "enabled", enabled },
                { "columns", columns },
                { "indexes", indexes },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Table Convert(Dictionary<string, object> it)
            {
                return Models.Table.From(map: it);
            }

            return _client.Call<Models.Table>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a table by its unique ID. This endpoint response returns a JSON object
        /// with the table metadata.
        /// </para>
        /// </summary>
        public Task<Models.Table> GetTable(string databaseId, string tableId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Table Convert(Dictionary<string, object> it)
            {
                return Models.Table.From(map: it);
            }

            return _client.Call<Models.Table>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a table by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Table> UpdateTable(string databaseId, string tableId, string? name = null, List<string>? permissions = null, bool? rowSecurity = null, bool? enabled = null, bool? purge = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "permissions", permissions },
                { "rowSecurity", rowSecurity },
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


            static Models.Table Convert(Dictionary<string, object> it)
            {
                return Models.Table.From(map: it);
            }

            return _client.Call<Models.Table>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a table by its unique ID. Only users with write permissions have
        /// access to delete this resource.
        /// </para>
        /// </summary>
        public Task<object> DeleteTable(string databaseId, string tableId)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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
        /// List columns in the table.
        /// </para>
        /// </summary>
        public Task<Models.ColumnList> ListColumns(string databaseId, string tableId, List<string>? queries = null, bool? total = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnList Convert(Dictionary<string, object> it)
            {
                return Models.ColumnList.From(map: it);
            }

            return _client.Call<Models.ColumnList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a bigint column. Optionally, minimum and maximum values can be
        /// provided.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnBigint> CreateBigIntColumn(string databaseId, string tableId, string key, bool required, long? min = null, long? max = null, long? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/bigint"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnBigint Convert(Dictionary<string, object> it)
            {
                return Models.ColumnBigint.From(map: it);
            }

            return _client.Call<Models.ColumnBigint>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a bigint column. Changing the `default` value will not update
        /// already existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnBigint> UpdateBigIntColumn(string databaseId, string tableId, string key, bool required, long @default, long? min = null, long? max = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/bigint/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnBigint Convert(Dictionary<string, object> it)
            {
                return Models.ColumnBigint.From(map: it);
            }

            return _client.Call<Models.ColumnBigint>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a boolean column.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnBoolean> CreateBooleanColumn(string databaseId, string tableId, string key, bool required, bool? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/boolean"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnBoolean Convert(Dictionary<string, object> it)
            {
                return Models.ColumnBoolean.From(map: it);
            }

            return _client.Call<Models.ColumnBoolean>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a boolean column. Changing the `default` value will not update
        /// already existing rows.
        /// </para>
        /// </summary>
        public Task<Models.ColumnBoolean> UpdateBooleanColumn(string databaseId, string tableId, string key, bool required, bool @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/boolean/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnBoolean Convert(Dictionary<string, object> it)
            {
                return Models.ColumnBoolean.From(map: it);
            }

            return _client.Call<Models.ColumnBoolean>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a date time column according to the ISO 8601 standard.
        /// </para>
        /// </summary>
        public Task<Models.ColumnDatetime> CreateDatetimeColumn(string databaseId, string tableId, string key, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/datetime"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnDatetime Convert(Dictionary<string, object> it)
            {
                return Models.ColumnDatetime.From(map: it);
            }

            return _client.Call<Models.ColumnDatetime>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a date time column. Changing the `default` value will not update
        /// already existing rows.
        /// </para>
        /// </summary>
        public Task<Models.ColumnDatetime> UpdateDatetimeColumn(string databaseId, string tableId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/datetime/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnDatetime Convert(Dictionary<string, object> it)
            {
                return Models.ColumnDatetime.From(map: it);
            }

            return _client.Call<Models.ColumnDatetime>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an email column.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnEmail> CreateEmailColumn(string databaseId, string tableId, string key, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/email"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnEmail Convert(Dictionary<string, object> it)
            {
                return Models.ColumnEmail.From(map: it);
            }

            return _client.Call<Models.ColumnEmail>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an email column. Changing the `default` value will not update
        /// already existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnEmail> UpdateEmailColumn(string databaseId, string tableId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/email/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnEmail Convert(Dictionary<string, object> it)
            {
                return Models.ColumnEmail.From(map: it);
            }

            return _client.Call<Models.ColumnEmail>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an enumeration column. The `elements` param acts as a white-list of
        /// accepted values for this column.
        /// </para>
        /// </summary>
        public Task<Models.ColumnEnum> CreateEnumColumn(string databaseId, string tableId, string key, List<string> elements, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/enum"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnEnum Convert(Dictionary<string, object> it)
            {
                return Models.ColumnEnum.From(map: it);
            }

            return _client.Call<Models.ColumnEnum>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an enum column. Changing the `default` value will not update already
        /// existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnEnum> UpdateEnumColumn(string databaseId, string tableId, string key, List<string> elements, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/enum/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnEnum Convert(Dictionary<string, object> it)
            {
                return Models.ColumnEnum.From(map: it);
            }

            return _client.Call<Models.ColumnEnum>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a float column. Optionally, minimum and maximum values can be
        /// provided.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnFloat> CreateFloatColumn(string databaseId, string tableId, string key, bool required, double? min = null, double? max = null, double? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/float"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnFloat Convert(Dictionary<string, object> it)
            {
                return Models.ColumnFloat.From(map: it);
            }

            return _client.Call<Models.ColumnFloat>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a float column. Changing the `default` value will not update already
        /// existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnFloat> UpdateFloatColumn(string databaseId, string tableId, string key, bool required, double @default, double? min = null, double? max = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/float/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnFloat Convert(Dictionary<string, object> it)
            {
                return Models.ColumnFloat.From(map: it);
            }

            return _client.Call<Models.ColumnFloat>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an integer column. Optionally, minimum and maximum values can be
        /// provided.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnInteger> CreateIntegerColumn(string databaseId, string tableId, string key, bool required, long? min = null, long? max = null, long? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/integer"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnInteger Convert(Dictionary<string, object> it)
            {
                return Models.ColumnInteger.From(map: it);
            }

            return _client.Call<Models.ColumnInteger>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an integer column. Changing the `default` value will not update
        /// already existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnInteger> UpdateIntegerColumn(string databaseId, string tableId, string key, bool required, long @default, long? min = null, long? max = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/integer/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnInteger Convert(Dictionary<string, object> it)
            {
                return Models.ColumnInteger.From(map: it);
            }

            return _client.Call<Models.ColumnInteger>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create IP address column.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnIp> CreateIpColumn(string databaseId, string tableId, string key, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/ip"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnIp Convert(Dictionary<string, object> it)
            {
                return Models.ColumnIp.From(map: it);
            }

            return _client.Call<Models.ColumnIp>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an ip column. Changing the `default` value will not update already
        /// existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnIp> UpdateIpColumn(string databaseId, string tableId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/ip/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnIp Convert(Dictionary<string, object> it)
            {
                return Models.ColumnIp.From(map: it);
            }

            return _client.Call<Models.ColumnIp>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a geometric line column.
        /// </para>
        /// </summary>
        public Task<Models.ColumnLine> CreateLineColumn(string databaseId, string tableId, string key, bool required, List<List<object>>? @default = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/line"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnLine Convert(Dictionary<string, object> it)
            {
                return Models.ColumnLine.From(map: it);
            }

            return _client.Call<Models.ColumnLine>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a line column. Changing the `default` value will not update already
        /// existing rows.
        /// </para>
        /// </summary>
        public Task<Models.ColumnLine> UpdateLineColumn(string databaseId, string tableId, string key, bool required, List<List<object>>? @default = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/line/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnLine Convert(Dictionary<string, object> it)
            {
                return Models.ColumnLine.From(map: it);
            }

            return _client.Call<Models.ColumnLine>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a longtext column.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnLongtext> CreateLongtextColumn(string databaseId, string tableId, string key, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/longtext"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnLongtext Convert(Dictionary<string, object> it)
            {
                return Models.ColumnLongtext.From(map: it);
            }

            return _client.Call<Models.ColumnLongtext>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a longtext column. Changing the `default` value will not update
        /// already existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnLongtext> UpdateLongtextColumn(string databaseId, string tableId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/longtext/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnLongtext Convert(Dictionary<string, object> it)
            {
                return Models.ColumnLongtext.From(map: it);
            }

            return _client.Call<Models.ColumnLongtext>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a mediumtext column.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnMediumtext> CreateMediumtextColumn(string databaseId, string tableId, string key, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/mediumtext"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnMediumtext Convert(Dictionary<string, object> it)
            {
                return Models.ColumnMediumtext.From(map: it);
            }

            return _client.Call<Models.ColumnMediumtext>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a mediumtext column. Changing the `default` value will not update
        /// already existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnMediumtext> UpdateMediumtextColumn(string databaseId, string tableId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/mediumtext/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnMediumtext Convert(Dictionary<string, object> it)
            {
                return Models.ColumnMediumtext.From(map: it);
            }

            return _client.Call<Models.ColumnMediumtext>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a geometric point column.
        /// </para>
        /// </summary>
        public Task<Models.ColumnPoint> CreatePointColumn(string databaseId, string tableId, string key, bool required, List<double>? @default = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/point"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnPoint Convert(Dictionary<string, object> it)
            {
                return Models.ColumnPoint.From(map: it);
            }

            return _client.Call<Models.ColumnPoint>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a point column. Changing the `default` value will not update already
        /// existing rows.
        /// </para>
        /// </summary>
        public Task<Models.ColumnPoint> UpdatePointColumn(string databaseId, string tableId, string key, bool required, List<double>? @default = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/point/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnPoint Convert(Dictionary<string, object> it)
            {
                return Models.ColumnPoint.From(map: it);
            }

            return _client.Call<Models.ColumnPoint>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a geometric polygon column.
        /// </para>
        /// </summary>
        public Task<Models.ColumnPolygon> CreatePolygonColumn(string databaseId, string tableId, string key, bool required, List<List<object>>? @default = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/polygon"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnPolygon Convert(Dictionary<string, object> it)
            {
                return Models.ColumnPolygon.From(map: it);
            }

            return _client.Call<Models.ColumnPolygon>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a polygon column. Changing the `default` value will not update
        /// already existing rows.
        /// </para>
        /// </summary>
        public Task<Models.ColumnPolygon> UpdatePolygonColumn(string databaseId, string tableId, string key, bool required, List<List<object>>? @default = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/polygon/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnPolygon Convert(Dictionary<string, object> it)
            {
                return Models.ColumnPolygon.From(map: it);
            }

            return _client.Call<Models.ColumnPolygon>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create relationship column. [Learn more about relationship
        /// columns](https://appwrite.io/docs/databases-relationships#relationship-columns).
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnRelationship> CreateRelationshipColumn(string databaseId, string tableId, string relatedTableId, Appwrite.Enums.RelationshipType type, bool? twoWay = null, string? key = null, string? twoWayKey = null, Appwrite.Enums.RelationMutate? onDelete = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/relationship"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "relatedTableId", relatedTableId },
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


            static Models.ColumnRelationship Convert(Dictionary<string, object> it)
            {
                return Models.ColumnRelationship.From(map: it);
            }

            return _client.Call<Models.ColumnRelationship>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update relationship column. [Learn more about relationship
        /// columns](https://appwrite.io/docs/databases-relationships#relationship-columns).
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnRelationship> UpdateRelationshipColumn(string databaseId, string tableId, string key, Appwrite.Enums.RelationMutate? onDelete = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/relationship/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnRelationship Convert(Dictionary<string, object> it)
            {
                return Models.ColumnRelationship.From(map: it);
            }

            return _client.Call<Models.ColumnRelationship>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a string column.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.9.0. Please use `TablesDB.createTextColumn` instead.")]
        public Task<Models.ColumnString> CreateStringColumn(string databaseId, string tableId, string key, long size, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/string"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnString Convert(Dictionary<string, object> it)
            {
                return Models.ColumnString.From(map: it);
            }

            return _client.Call<Models.ColumnString>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a string column. Changing the `default` value will not update
        /// already existing rows.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `TablesDB.updateTextColumn` instead.")]
        public Task<Models.ColumnString> UpdateStringColumn(string databaseId, string tableId, string key, bool required, string @default, long? size = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/string/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnString Convert(Dictionary<string, object> it)
            {
                return Models.ColumnString.From(map: it);
            }

            return _client.Call<Models.ColumnString>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a text column.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnText> CreateTextColumn(string databaseId, string tableId, string key, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/text"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnText Convert(Dictionary<string, object> it)
            {
                return Models.ColumnText.From(map: it);
            }

            return _client.Call<Models.ColumnText>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a text column. Changing the `default` value will not update already
        /// existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnText> UpdateTextColumn(string databaseId, string tableId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/text/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnText Convert(Dictionary<string, object> it)
            {
                return Models.ColumnText.From(map: it);
            }

            return _client.Call<Models.ColumnText>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a URL column.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnUrl> CreateUrlColumn(string databaseId, string tableId, string key, bool required, string? @default = null, bool? array = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/url"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnUrl Convert(Dictionary<string, object> it)
            {
                return Models.ColumnUrl.From(map: it);
            }

            return _client.Call<Models.ColumnUrl>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an url column. Changing the `default` value will not update already
        /// existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnUrl> UpdateUrlColumn(string databaseId, string tableId, string key, bool required, string @default, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/url/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnUrl Convert(Dictionary<string, object> it)
            {
                return Models.ColumnUrl.From(map: it);
            }

            return _client.Call<Models.ColumnUrl>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a varchar column.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnVarchar> CreateVarcharColumn(string databaseId, string tableId, string key, long size, bool required, string? @default = null, bool? array = null, bool? encrypt = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/varchar"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnVarchar Convert(Dictionary<string, object> it)
            {
                return Models.ColumnVarchar.From(map: it);
            }

            return _client.Call<Models.ColumnVarchar>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a varchar column. Changing the `default` value will not update
        /// already existing rows.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.ColumnVarchar> UpdateVarcharColumn(string databaseId, string tableId, string key, bool required, string @default, long? size = null, string? newKey = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/varchar/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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


            static Models.ColumnVarchar Convert(Dictionary<string, object> it)
            {
                return Models.ColumnVarchar.From(map: it);
            }

            return _client.Call<Models.ColumnVarchar>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get column by ID.
        /// </para>
        /// </summary>
        public Task<object> GetColumn(string databaseId, string tableId, string key)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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
                    return Appwrite.Models.ColumnEmail.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue2) && typeValue2?.ToString() == "string" && it.TryGetValue("format", out var formatValue2) && formatValue2?.ToString() == "enum")
                {
                    return Appwrite.Models.ColumnEnum.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue3) && typeValue3?.ToString() == "string" && it.TryGetValue("format", out var formatValue3) && formatValue3?.ToString() == "url")
                {
                    return Appwrite.Models.ColumnUrl.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue4) && typeValue4?.ToString() == "string" && it.TryGetValue("format", out var formatValue4) && formatValue4?.ToString() == "ip")
                {
                    return Appwrite.Models.ColumnIp.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue5) && typeValue5?.ToString() == "boolean")
                {
                    return Appwrite.Models.ColumnBoolean.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue6) && typeValue6?.ToString() == "bigint")
                {
                    return Appwrite.Models.ColumnBigint.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue7) && typeValue7?.ToString() == "integer")
                {
                    return Appwrite.Models.ColumnInteger.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue8) && typeValue8?.ToString() == "double")
                {
                    return Appwrite.Models.ColumnFloat.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue9) && typeValue9?.ToString() == "datetime")
                {
                    return Appwrite.Models.ColumnDatetime.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue10) && typeValue10?.ToString() == "relationship")
                {
                    return Appwrite.Models.ColumnRelationship.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue11) && typeValue11?.ToString() == "point")
                {
                    return Appwrite.Models.ColumnPoint.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue12) && typeValue12?.ToString() == "linestring")
                {
                    return Appwrite.Models.ColumnLine.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue13) && typeValue13?.ToString() == "polygon")
                {
                    return Appwrite.Models.ColumnPolygon.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue14) && typeValue14?.ToString() == "varchar")
                {
                    return Appwrite.Models.ColumnVarchar.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue15) && typeValue15?.ToString() == "text")
                {
                    return Appwrite.Models.ColumnText.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue16) && typeValue16?.ToString() == "mediumtext")
                {
                    return Appwrite.Models.ColumnMediumtext.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue17) && typeValue17?.ToString() == "longtext")
                {
                    return Appwrite.Models.ColumnLongtext.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue18) && typeValue18?.ToString() == "string")
                {
                    return Appwrite.Models.ColumnString.From(map: it);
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
        /// Deletes a column.
        /// </para>
        /// </summary>
        public Task<object> DeleteColumn(string databaseId, string tableId, string key)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/columns/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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
        /// List indexes on the table.
        /// </para>
        /// </summary>
        public Task<Models.ColumnIndexList> ListIndexes(string databaseId, string tableId, List<string>? queries = null, bool? total = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/indexes"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.ColumnIndexList Convert(Dictionary<string, object> it)
            {
                return Models.ColumnIndexList.From(map: it);
            }

            return _client.Call<Models.ColumnIndexList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Creates an index on the columns listed. Your index should include all the
        /// columns you will query in a single request.
        /// Type can be `key`, `fulltext`, `unique`, `spatial`, or `trigram`. `trigram`
        /// is only available on PostgreSQL and lets `contains`, `startsWith`, and
        /// `endsWith` queries on string columns use an index.
        /// Relationship columns can be indexed only on the side that stores the
        /// related ID on this table: either side of a one-to-one, the parent side of a
        /// many-to-one, or the child side of a one-to-many. Many-to-many
        /// relationships, the parent side of a one-to-many, and the child side of a
        /// many-to-one store nothing on this table and cannot be indexed.
        /// </para>
        /// </summary>
        public Task<Models.ColumnIndex> CreateIndex(string databaseId, string tableId, string key, Appwrite.Enums.TablesDBIndexType type, List<string> columns, List<Appwrite.Enums.OrderBy>? orders = null, List<long>? lengths = null, string? description = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/indexes"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "type", type?.Value },
                { "columns", columns },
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


            static Models.ColumnIndex Convert(Dictionary<string, object> it)
            {
                return Models.ColumnIndex.From(map: it);
            }

            return _client.Call<Models.ColumnIndex>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get index by ID.
        /// </para>
        /// </summary>
        public Task<Models.ColumnIndex> GetIndex(string databaseId, string tableId, string key)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/indexes/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
                .Replace("{key}", Client.EncodePath(key));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.ColumnIndex Convert(Dictionary<string, object> it)
            {
                return Models.ColumnIndex.From(map: it);
            }

            return _client.Call<Models.ColumnIndex>(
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
        public Task<object> DeleteIndex(string databaseId, string tableId, string key)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (key == "")
            {
                throw new AppwriteException("Missing required parameter: \"key\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/indexes/{key}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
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
        /// Get a list of all the user's rows in a given table. You can use the query
        /// params to filter your results.
        /// 
        /// Rows returned by aggregate, groupBy or distinct queries hold only the
        /// columns they select, group or aggregate, typed as a row types them, with a
        /// joined column named by its join alias (`alias.column`). The response omits
        /// their `$id`, `$sequence`, `$createdAt`, `$updatedAt`, `$permissions`,
        /// `$databaseId` and `$tableId` unless they select or group it, and those of a
        /// right or full join row that no row of this table matched. SDK row models
        /// fill omitted system columns with empty values.
        /// </para>
        /// </summary>
        public Task<Models.RowList> ListRows(string databaseId, string tableId, List<string>? queries = null, string? transactionId = null, bool? total = null, long? ttl = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.RowList Convert(Dictionary<string, object> it)
            {
                return Models.RowList.From(map: it);
            }

            return _client.Call<Models.RowList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Row. Before using this route, you should create a new table
        /// resource using either a [server
        /// integration](https://appwrite.io/docs/references/cloud/server-dart/tablesDB#createTable)
        /// API or directly from your database console.
        /// </para>
        /// </summary>
        public Task<Models.Row> CreateRow(string databaseId, string tableId, string rowId, object data, List<string>? permissions = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "rowId", rowId },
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


            static Models.Row Convert(Dictionary<string, object> it)
            {
                return Models.Row.From(map: it);
            }

            return _client.Call<Models.Row>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create new Rows. Before using this route, you should create a new table
        /// resource using either a [server
        /// integration](https://appwrite.io/docs/references/cloud/server-dart/tablesDB#createTable)
        /// API or directly from your database console.
        /// </para>
        /// </summary>
        public Task<Models.RowList> CreateRows(string databaseId, string tableId, List<object> rows, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "rows", rows },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.RowList Convert(Dictionary<string, object> it)
            {
                return Models.RowList.From(map: it);
            }

            return _client.Call<Models.RowList>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create or update Rows. Before using this route, you should create a new
        /// table resource using either a [server
        /// integration](https://appwrite.io/docs/references/cloud/server-dart/tablesDB#createTable)
        /// API or directly from your database console.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.RowList> UpsertRows(string databaseId, string tableId, List<object> rows, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "rows", rows },
                { "transactionId", transactionId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.RowList Convert(Dictionary<string, object> it)
            {
                return Models.RowList.From(map: it);
            }

            return _client.Call<Models.RowList>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update all rows that match your queries, if no queries are submitted then
        /// all rows are updated. You can pass only specific fields to be updated.
        /// </para>
        /// </summary>
        public Task<Models.RowList> UpdateRows(string databaseId, string tableId, object? data = null, List<string>? queries = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.RowList Convert(Dictionary<string, object> it)
            {
                return Models.RowList.From(map: it);
            }

            return _client.Call<Models.RowList>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Bulk delete rows using queries, if no queries are passed then all rows are
        /// deleted.
        /// </para>
        /// </summary>
        public Task<Models.RowList> DeleteRows(string databaseId, string tableId, List<string>? queries = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.RowList Convert(Dictionary<string, object> it)
            {
                return Models.RowList.From(map: it);
            }

            return _client.Call<Models.RowList>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all the user's rows in a given table using a POST request.
        /// This behaves identically to the list rows endpoint but accepts the queries
        /// in the request body, allowing much larger `queries` arrays than can fit in
        /// a URL query string.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.RowList> CreateQuery(string databaseId, string tableId, List<string>? queries = null, string? transactionId = null, bool? total = null, long? ttl = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows/query"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId));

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


            static Models.RowList Convert(Dictionary<string, object> it)
            {
                return Models.RowList.From(map: it);
            }

            return _client.Call<Models.RowList>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a row by its unique ID. This endpoint response returns a JSON object
        /// with the row data.
        /// </para>
        /// </summary>
        public Task<Models.Row> GetRow(string databaseId, string tableId, string rowId, List<string>? queries = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (rowId == "")
            {
                throw new AppwriteException("Missing required parameter: \"rowId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows/{rowId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
                .Replace("{rowId}", Client.EncodePath(rowId));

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


            static Models.Row Convert(Dictionary<string, object> it)
            {
                return Models.Row.From(map: it);
            }

            return _client.Call<Models.Row>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create or update a Row. Before using this route, you should create a new
        /// table resource using either a [server
        /// integration](https://appwrite.io/docs/references/cloud/server-dart/tablesDB#createTable)
        /// API or directly from your database console.
        /// </para>
        /// </summary>
        public Task<Models.Row> UpsertRow(string databaseId, string tableId, string rowId, object? data = null, List<string>? permissions = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (rowId == "")
            {
                throw new AppwriteException("Missing required parameter: \"rowId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows/{rowId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
                .Replace("{rowId}", Client.EncodePath(rowId));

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


            static Models.Row Convert(Dictionary<string, object> it)
            {
                return Models.Row.From(map: it);
            }

            return _client.Call<Models.Row>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a row by its unique ID. Using the patch method you can pass only
        /// specific fields that will get updated.
        /// </para>
        /// </summary>
        public Task<Models.Row> UpdateRow(string databaseId, string tableId, string rowId, object? data = null, List<string>? permissions = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (rowId == "")
            {
                throw new AppwriteException("Missing required parameter: \"rowId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows/{rowId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
                .Replace("{rowId}", Client.EncodePath(rowId));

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


            static Models.Row Convert(Dictionary<string, object> it)
            {
                return Models.Row.From(map: it);
            }

            return _client.Call<Models.Row>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a row by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> DeleteRow(string databaseId, string tableId, string rowId, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (rowId == "")
            {
                throw new AppwriteException("Missing required parameter: \"rowId\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows/{rowId}"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
                .Replace("{rowId}", Client.EncodePath(rowId));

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
        /// Decrement a specific column of a row by a given value.
        /// </para>
        /// </summary>
        public Task<Models.Row> DecrementRowColumn(string databaseId, string tableId, string rowId, string column, double? @value = null, double? min = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (rowId == "")
            {
                throw new AppwriteException("Missing required parameter: \"rowId\"");
            }

            if (column == "")
            {
                throw new AppwriteException("Missing required parameter: \"column\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows/{rowId}/{column}/decrement"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
                .Replace("{rowId}", Client.EncodePath(rowId))
                .Replace("{column}", Client.EncodePath(column));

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


            static Models.Row Convert(Dictionary<string, object> it)
            {
                return Models.Row.From(map: it);
            }

            return _client.Call<Models.Row>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Increment a specific column of a row by a given value.
        /// </para>
        /// </summary>
        public Task<Models.Row> IncrementRowColumn(string databaseId, string tableId, string rowId, string column, double? @value = null, double? max = null, string? transactionId = null)
        {
            if (databaseId == "")
            {
                throw new AppwriteException("Missing required parameter: \"databaseId\"");
            }

            if (tableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"tableId\"");
            }

            if (rowId == "")
            {
                throw new AppwriteException("Missing required parameter: \"rowId\"");
            }

            if (column == "")
            {
                throw new AppwriteException("Missing required parameter: \"column\"");
            }

            var apiPath = "/tablesdb/{databaseId}/tables/{tableId}/rows/{rowId}/{column}/increment"
                .Replace("{databaseId}", Client.EncodePath(databaseId))
                .Replace("{tableId}", Client.EncodePath(tableId))
                .Replace("{rowId}", Client.EncodePath(rowId))
                .Replace("{column}", Client.EncodePath(column));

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


            static Models.Row Convert(Dictionary<string, object> it)
            {
                return Models.Row.From(map: it);
            }

            return _client.Call<Models.Row>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

    }
}
