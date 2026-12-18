
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class ProxyRuleRecordRegion
    {
        [JsonPropertyName("id")]
        public string Id { get; private set; }

        [JsonPropertyName("name")]
        public string Name { get; private set; }

        [JsonPropertyName("status")]
        public string Status { get; private set; }

        [JsonPropertyName("current")]
        public List<string> Current { get; private set; }

        public ProxyRuleRecordRegion(
            string id,
            string name,
            string status,
            List<string> current
        )
        {
            Id = id;
            Name = name;
            Status = status;
            Current = current;
        }

        public static ProxyRuleRecordRegion From(Dictionary<string, object> map) => new ProxyRuleRecordRegion(
            id: (map.ContainsKey("id") ? map["id"] : "").ToString(),
            name: (map.ContainsKey("name") ? map["name"] : "").ToString(),
            status: (map.ContainsKey("status") ? map["status"] : "").ToString(),
            current: (map.ContainsKey("current") ? map["current"] : new List<object>()).ConvertToList<string>()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "id", Id },
            { "name", Name },
            { "status", Status },
            { "current", Current }
        };
    }
}
