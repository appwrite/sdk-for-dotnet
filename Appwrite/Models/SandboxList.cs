
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxList
    {
        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("sandboxes")]
        public List<Sandbox> Sandboxes { get; private set; }

        public SandboxList(
            long total,
            List<Sandbox> sandboxes
        )
        {
            Total = total;
            Sandboxes = sandboxes;
        }

        public static SandboxList From(Dictionary<string, object> map) => new SandboxList(
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            sandboxes: (map.ContainsKey("sandboxes") ? map["sandboxes"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.Sandbox.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "total", Total },
            { "sandboxes", Sandboxes?.Select(it => it.ToMap()).ToList() }
        };
    }
}
