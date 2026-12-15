using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Logs : Service
    {
        public Logs(Client client) : base(client)
        {
        }

        /// <para>
        /// List the log lines a resource wrote to stdout and stderr, newest first.
        /// Leave out resourceType and resourceId to list every resource in the
        /// project. Each row is stamped with the region that served it. Results are
        /// limited to your plan's log retention.
        /// </para>
        /// </summary>
        public Task<Models.RuntimeLogList> List(string? resourceType = null, string? resourceId = null, List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/logs";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.RuntimeLogList Convert(Dictionary<string, object> it)
            {
                return Models.RuntimeLogList.From(map: it);
            }

            return _client.Call<Models.RuntimeLogList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a log line by its unique ID. The log must belong to the given resource
        /// and fall within your plan's log retention.
        /// </para>
        /// </summary>
        public Task<Models.RuntimeLog> Get(string logId, string resourceType, string resourceId)
        {
            if (logId == "")
            {
                throw new AppwriteException("Missing required parameter: \"logId\"");
            }

            var apiPath = "/logs/{logId}"
                .Replace("{logId}", Client.EncodePath(logId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "resourceType", resourceType },
                { "resourceId", resourceId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.RuntimeLog Convert(Dictionary<string, object> it)
            {
                return Models.RuntimeLog.From(map: it);
            }

            return _client.Call<Models.RuntimeLog>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

    }
}
