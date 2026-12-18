
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class ProxyRuleRecord
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("type")]
        public string Type { get; private set; }

        [JsonPropertyName("name")]
        public string Name { get; private set; }

        [JsonPropertyName("expected")]
        public string Expected { get; private set; }

        [JsonPropertyName("current")]
        public List<string> Current { get; private set; }

        [JsonPropertyName("regions")]
        public List<ProxyRuleRecordRegion>? Regions { get; private set; }

        [JsonPropertyName("status")]
        public string Status { get; private set; }

        [JsonPropertyName("message")]
        public string Message { get; private set; }

        [JsonPropertyName("required")]
        public bool Required { get; private set; }

        public ProxyRuleRecord(
            string id,
            string createdAt,
            string updatedAt,
            string type,
            string name,
            string expected,
            List<string> current,
            List<ProxyRuleRecordRegion>? regions,
            string status,
            string message,
            bool required
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            Type = type;
            Name = name;
            Expected = expected;
            Current = current;
            Regions = regions;
            Status = status;
            Message = message;
            Required = required;
        }

        public static ProxyRuleRecord From(Dictionary<string, object> map) => new ProxyRuleRecord(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            type: (map.ContainsKey("type") ? map["type"] : "").ToString(),
            name: (map.ContainsKey("name") ? map["name"] : "").ToString(),
            expected: (map.ContainsKey("expected") ? map["expected"] : "").ToString(),
            current: (map.ContainsKey("current") ? map["current"] : new List<object>()).ConvertToList<string>(),
            regions: map.TryGetValue("regions", out var arrayRaw8) && arrayRaw8 != null
                                    ? arrayRaw8.ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.ProxyRuleRecordRegion.From(map: it)).ToList()
                                    : null,
            status: (map.ContainsKey("status") ? map["status"] : "").ToString(),
            message: (map.ContainsKey("message") ? map["message"] : "").ToString(),
            required: (bool)(map.ContainsKey("required") ? map["required"] : false)
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "type", Type },
            { "name", Name },
            { "expected", Expected },
            { "current", Current },
            { "regions", Regions?.Select(it => it.ToMap()).ToList() },
            { "status", Status },
            { "message", Message },
            { "required", Required }
        };
    }
}
