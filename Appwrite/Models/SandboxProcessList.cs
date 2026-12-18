
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxProcessList
    {
        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("processes")]
        public List<SandboxProcess> Processes { get; private set; }

        public SandboxProcessList(
            long total,
            List<SandboxProcess> processes
        )
        {
            Total = total;
            Processes = processes;
        }

        public static SandboxProcessList From(Dictionary<string, object> map) => new SandboxProcessList(
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            processes: (map.ContainsKey("processes") ? map["processes"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.SandboxProcess.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "total", Total },
            { "processes", Processes?.Select(it => it.ToMap()).ToList() }
        };
    }
}
