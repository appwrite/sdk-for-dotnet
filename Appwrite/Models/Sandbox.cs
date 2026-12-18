
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class Sandbox
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("image")]
        public string Image { get; private set; }

        [JsonPropertyName("specification")]
        public string Specification { get; private set; }

        [JsonPropertyName("status")]
        public string Status { get; private set; }

        [JsonPropertyName("url")]
        public string Url { get; private set; }

        [JsonPropertyName("timeout")]
        public long Timeout { get; private set; }

        [JsonPropertyName("idleTimeout")]
        public long IdleTimeout { get; private set; }

        [JsonPropertyName("stoppedAt")]
        public string? StoppedAt { get; private set; }

        [JsonPropertyName("storage")]
        public long Storage { get; private set; }

        public Sandbox(
            string id,
            string createdAt,
            string updatedAt,
            string image,
            string specification,
            string status,
            string url,
            long timeout,
            long idleTimeout,
            string? stoppedAt,
            long storage
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            Image = image;
            Specification = specification;
            Status = status;
            Url = url;
            Timeout = timeout;
            IdleTimeout = idleTimeout;
            StoppedAt = stoppedAt;
            Storage = storage;
        }

        public static Sandbox From(Dictionary<string, object> map) => new Sandbox(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            image: (map.ContainsKey("image") ? map["image"] : "").ToString(),
            specification: (map.ContainsKey("specification") ? map["specification"] : "").ToString(),
            status: (map.ContainsKey("status") ? map["status"] : "").ToString(),
            url: (map.ContainsKey("url") ? map["url"] : "").ToString(),
            timeout: Convert.ToInt64((map.ContainsKey("timeout") ? map["timeout"] : 0)),
            idleTimeout: Convert.ToInt64((map.ContainsKey("idleTimeout") ? map["idleTimeout"] : 0)),
            stoppedAt: map.TryGetValue("stoppedAt", out var stoppedAt) ? stoppedAt?.ToString() : null,
            storage: Convert.ToInt64((map.ContainsKey("storage") ? map["storage"] : 0))
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "image", Image },
            { "specification", Specification },
            { "status", Status },
            { "url", Url },
            { "timeout", Timeout },
            { "idleTimeout", IdleTimeout },
            { "stoppedAt", StoppedAt },
            { "storage", Storage }
        };
    }
}
