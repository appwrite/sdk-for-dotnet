
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxProcessOutput
    {
        [JsonPropertyName("data")]
        public string Data { get; private set; }

        [JsonPropertyName("offset")]
        public long Offset { get; private set; }

        [JsonPropertyName("nextOffset")]
        public long NextOffset { get; private set; }

        [JsonPropertyName("running")]
        public bool Running { get; private set; }

        [JsonPropertyName("exitCode")]
        public long? ExitCode { get; private set; }

        public SandboxProcessOutput(
            string data,
            long offset,
            long nextOffset,
            bool running,
            long? exitCode
        )
        {
            Data = data;
            Offset = offset;
            NextOffset = nextOffset;
            Running = running;
            ExitCode = exitCode;
        }

        public static SandboxProcessOutput From(Dictionary<string, object> map) => new SandboxProcessOutput(
            data: (map.ContainsKey("data") ? map["data"] : "").ToString(),
            offset: Convert.ToInt64((map.ContainsKey("offset") ? map["offset"] : 0)),
            nextOffset: Convert.ToInt64((map.ContainsKey("nextOffset") ? map["nextOffset"] : 0)),
            running: (bool)(map.ContainsKey("running") ? map["running"] : false),
            exitCode: map.TryGetValue("exitCode", out var numberRaw5) && numberRaw5 != null
                                    ? Convert.ToInt64(numberRaw5)
                                    : null
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "data", Data },
            { "offset", Offset },
            { "nextOffset", NextOffset },
            { "running", Running },
            { "exitCode", ExitCode }
        };
    }
}
