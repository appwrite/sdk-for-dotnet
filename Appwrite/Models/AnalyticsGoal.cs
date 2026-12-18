
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class AnalyticsGoal
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("propertyId")]
        public string PropertyId { get; private set; }

        [JsonPropertyName("name")]
        public string Name { get; private set; }

        [JsonPropertyName("type")]
        public Appwrite.Enums.AnalyticsGoalType Type { get; private set; }

        [JsonPropertyName("eventName")]
        public string EventName { get; private set; }

        [JsonPropertyName("pagePath")]
        public string PagePath { get; private set; }

        [JsonPropertyName("queries")]
        public List<string> Queries { get; private set; }

        public AnalyticsGoal(
            string id,
            string createdAt,
            string updatedAt,
            string propertyId,
            string name,
            Appwrite.Enums.AnalyticsGoalType type,
            string eventName,
            string pagePath,
            List<string> queries
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            PropertyId = propertyId;
            Name = name;
            Type = type;
            EventName = eventName;
            PagePath = pagePath;
            Queries = queries;
        }

        public static AnalyticsGoal From(Dictionary<string, object> map) => new AnalyticsGoal(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            propertyId: (map.ContainsKey("propertyId") ? map["propertyId"] : "").ToString(),
            name: (map.ContainsKey("name") ? map["name"] : "").ToString(),
            type: new Appwrite.Enums.AnalyticsGoalType((map.ContainsKey("type") ? map["type"] : "event").ToString()!),
            eventName: (map.ContainsKey("eventName") ? map["eventName"] : "").ToString(),
            pagePath: (map.ContainsKey("pagePath") ? map["pagePath"] : "").ToString(),
            queries: (map.ContainsKey("queries") ? map["queries"] : new List<object>()).ConvertToList<string>()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "propertyId", PropertyId },
            { "name", Name },
            { "type", Type.Value },
            { "eventName", EventName },
            { "pagePath", PagePath },
            { "queries", Queries }
        };
    }
}
