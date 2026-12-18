
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class DomainPrivacy
    {
        [JsonPropertyName("enabled")]
        public bool Enabled { get; private set; }

        public DomainPrivacy(
            bool enabled
        )
        {
            Enabled = enabled;
        }

        public static DomainPrivacy From(Dictionary<string, object> map) => new DomainPrivacy(
            enabled: (bool)(map.ContainsKey("enabled") ? map["enabled"] : false)
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "enabled", Enabled }
        };
    }
}
