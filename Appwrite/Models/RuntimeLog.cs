
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class RuntimeLog
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("resourceType")]
        public string ResourceType { get; private set; }

        [JsonPropertyName("resourceId")]
        public string ResourceId { get; private set; }

        [JsonPropertyName("resourceInternalId")]
        public string ResourceInternalId { get; private set; }

        [JsonPropertyName("deploymentId")]
        public string DeploymentId { get; private set; }

        [JsonPropertyName("region")]
        public string Region { get; private set; }

        [JsonPropertyName("timestamp")]
        public string Timestamp { get; private set; }

        [JsonPropertyName("stream")]
        public string Stream { get; private set; }

        [JsonPropertyName("message")]
        public string Message { get; private set; }

        public RuntimeLog(
            string id,
            string resourceType,
            string resourceId,
            string resourceInternalId,
            string deploymentId,
            string region,
            string timestamp,
            string stream,
            string message
        )
        {
            Id = id;
            ResourceType = resourceType;
            ResourceId = resourceId;
            ResourceInternalId = resourceInternalId;
            DeploymentId = deploymentId;
            Region = region;
            Timestamp = timestamp;
            Stream = stream;
            Message = message;
        }

        public static RuntimeLog From(Dictionary<string, object> map) => new RuntimeLog(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            resourceType: (map.ContainsKey("resourceType") ? map["resourceType"] : "").ToString(),
            resourceId: (map.ContainsKey("resourceId") ? map["resourceId"] : "").ToString(),
            resourceInternalId: (map.ContainsKey("resourceInternalId") ? map["resourceInternalId"] : "").ToString(),
            deploymentId: (map.ContainsKey("deploymentId") ? map["deploymentId"] : "").ToString(),
            region: (map.ContainsKey("region") ? map["region"] : "").ToString(),
            timestamp: (map.ContainsKey("timestamp") ? map["timestamp"] : "").ToString(),
            stream: (map.ContainsKey("stream") ? map["stream"] : "").ToString(),
            message: (map.ContainsKey("message") ? map["message"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "resourceType", ResourceType },
            { "resourceId", ResourceId },
            { "resourceInternalId", ResourceInternalId },
            { "deploymentId", DeploymentId },
            { "region", Region },
            { "timestamp", Timestamp },
            { "stream", Stream },
            { "message", Message }
        };
    }
}
