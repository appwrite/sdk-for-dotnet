
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxPortList
    {
        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("ports")]
        public List<SandboxPort> Ports { get; private set; }

        public SandboxPortList(
            long total,
            List<SandboxPort> ports
        )
        {
            Total = total;
            Ports = ports;
        }

        public static SandboxPortList From(Dictionary<string, object> map) => new SandboxPortList(
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            ports: (map.ContainsKey("ports") ? map["ports"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.SandboxPort.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "total", Total },
            { "ports", Ports?.Select(it => it.ToMap()).ToList() }
        };
    }
}
