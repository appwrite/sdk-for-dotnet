
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class Team
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("name")]
        public string Name { get; private set; }

        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("prefs")]
        public Preferences Prefs { get; private set; }

        [JsonPropertyName("ssoRequired")]
        public bool SsoRequired { get; private set; }

        public Team(
            string id,
            string createdAt,
            string updatedAt,
            string name,
            long total,
            Preferences prefs,
            bool ssoRequired
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            Name = name;
            Total = total;
            Prefs = prefs;
            SsoRequired = ssoRequired;
        }

        public static Team From(Dictionary<string, object> map) => new Team(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            name: (map.ContainsKey("name") ? map["name"] : "").ToString(),
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            prefs: Appwrite.Models.Preferences.From(map: map["prefs"] is JsonElement jsonObj6 ? jsonObj6.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)map["prefs"]),
            ssoRequired: (bool)(map.ContainsKey("ssoRequired") ? map["ssoRequired"] : false)
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "name", Name },
            { "total", Total },
            { "prefs", Prefs?.ToMap() },
            { "ssoRequired", SsoRequired }
        };
    }
}
