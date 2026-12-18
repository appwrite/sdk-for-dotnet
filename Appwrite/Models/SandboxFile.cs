
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxFile
    {
        [JsonPropertyName("name")]
        public string Name { get; private set; }

        [JsonPropertyName("type")]
        public string Type { get; private set; }

        [JsonPropertyName("size")]
        public long Size { get; private set; }

        public SandboxFile(
            string name,
            string type,
            long size
        )
        {
            Name = name;
            Type = type;
            Size = size;
        }

        public static SandboxFile From(Dictionary<string, object> map) => new SandboxFile(
            name: (map.ContainsKey("name") ? map["name"] : "").ToString(),
            type: (map.ContainsKey("type") ? map["type"] : "file").ToString(),
            size: Convert.ToInt64((map.ContainsKey("size") ? map["size"] : 0))
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "name", Name },
            { "type", Type },
            { "size", Size }
        };
    }
}
