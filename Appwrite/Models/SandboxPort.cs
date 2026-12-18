
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxPort
    {
        [JsonPropertyName("port")]
        public long Port { get; private set; }

        [JsonPropertyName("listening")]
        public bool Listening { get; private set; }

        [JsonPropertyName("exposed")]
        public bool Exposed { get; private set; }

        [JsonPropertyName("url")]
        public string Url { get; private set; }

        public SandboxPort(
            long port,
            bool listening,
            bool exposed,
            string url
        )
        {
            Port = port;
            Listening = listening;
            Exposed = exposed;
            Url = url;
        }

        public static SandboxPort From(Dictionary<string, object> map) => new SandboxPort(
            port: Convert.ToInt64((map.ContainsKey("port") ? map["port"] : 0)),
            listening: (bool)(map.ContainsKey("listening") ? map["listening"] : false),
            exposed: (bool)(map.ContainsKey("exposed") ? map["exposed"] : false),
            url: (map.ContainsKey("url") ? map["url"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "port", Port },
            { "listening", Listening },
            { "exposed", Exposed },
            { "url", Url }
        };
    }
}
