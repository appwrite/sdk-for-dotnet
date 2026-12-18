
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class DedicatedDatabasePooler
    {
        [JsonPropertyName("enabled")]
        public bool Enabled { get; private set; }

        [JsonPropertyName("mode")]
        public string Mode { get; private set; }

        [JsonPropertyName("maxConnections")]
        public long MaxConnections { get; private set; }

        [JsonPropertyName("defaultPoolSize")]
        public long DefaultPoolSize { get; private set; }

        [JsonPropertyName("port")]
        public long Port { get; private set; }

        [JsonPropertyName("readWriteSplitting")]
        public bool ReadWriteSplitting { get; private set; }

        public DedicatedDatabasePooler(
            bool enabled,
            string mode,
            long maxConnections,
            long defaultPoolSize,
            long port,
            bool readWriteSplitting
        )
        {
            Enabled = enabled;
            Mode = mode;
            MaxConnections = maxConnections;
            DefaultPoolSize = defaultPoolSize;
            Port = port;
            ReadWriteSplitting = readWriteSplitting;
        }

        public static DedicatedDatabasePooler From(Dictionary<string, object> map) => new DedicatedDatabasePooler(
            enabled: (bool)(map.ContainsKey("enabled") ? map["enabled"] : false),
            mode: (map.ContainsKey("mode") ? map["mode"] : "transaction").ToString(),
            maxConnections: Convert.ToInt64((map.ContainsKey("maxConnections") ? map["maxConnections"] : 100)),
            defaultPoolSize: Convert.ToInt64((map.ContainsKey("defaultPoolSize") ? map["defaultPoolSize"] : 20)),
            port: Convert.ToInt64((map.ContainsKey("port") ? map["port"] : 6432)),
            readWriteSplitting: (bool)(map.ContainsKey("readWriteSplitting") ? map["readWriteSplitting"] : false)
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "enabled", Enabled },
            { "mode", Mode },
            { "maxConnections", MaxConnections },
            { "defaultPoolSize", DefaultPoolSize },
            { "port", Port },
            { "readWriteSplitting", ReadWriteSplitting }
        };
    }
}
