
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class PolicyAiData
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("retention")]
        public bool Retention { get; private set; }

        [JsonPropertyName("regions")]
        public List<Appwrite.Enums.AIRegion> Regions { get; private set; }

        [JsonPropertyName("training")]
        public bool Training { get; private set; }

        public PolicyAiData(
            string id,
            bool retention,
            List<Appwrite.Enums.AIRegion> regions,
            bool training
        )
        {
            Id = id;
            Retention = retention;
            Regions = regions;
            Training = training;
        }

        public static PolicyAiData From(Dictionary<string, object> map) => new PolicyAiData(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            retention: (bool)(map.ContainsKey("retention") ? map["retention"] : true),
            regions: (map.ContainsKey("regions") ? map["regions"] : new List<object>()).ConvertToList<Appwrite.Enums.AIRegion>(),
            training: (bool)(map.ContainsKey("training") ? map["training"] : true)
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "retention", Retention },
            { "regions", Regions.Select(it => it.Value).ToList() },
            { "training", Training }
        };
    }
}
