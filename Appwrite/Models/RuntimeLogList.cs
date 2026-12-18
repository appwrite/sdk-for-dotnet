
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class RuntimeLogList
    {
        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("logs")]
        public List<RuntimeLog> Logs { get; private set; }

        public RuntimeLogList(
            long total,
            List<RuntimeLog> logs
        )
        {
            Total = total;
            Logs = logs;
        }

        public static RuntimeLogList From(Dictionary<string, object> map) => new RuntimeLogList(
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            logs: (map.ContainsKey("logs") ? map["logs"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.RuntimeLog.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "total", Total },
            { "logs", Logs?.Select(it => it.ToMap()).ToList() }
        };
    }
}
