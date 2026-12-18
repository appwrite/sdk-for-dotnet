
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxProcess
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("command")]
        public string Command { get; private set; }

        [JsonPropertyName("pty")]
        public bool Pty { get; private set; }

        [JsonPropertyName("running")]
        public bool Running { get; private set; }

        [JsonPropertyName("exitCode")]
        public long? ExitCode { get; private set; }

        [JsonPropertyName("cols")]
        public long Cols { get; private set; }

        [JsonPropertyName("rows")]
        public long Rows { get; private set; }

        [JsonPropertyName("startedAt")]
        public string StartedAt { get; private set; }

        [JsonPropertyName("endedAt")]
        public string? EndedAt { get; private set; }

        public SandboxProcess(
            string id,
            string command,
            bool pty,
            bool running,
            long? exitCode,
            long cols,
            long rows,
            string startedAt,
            string? endedAt
        )
        {
            Id = id;
            Command = command;
            Pty = pty;
            Running = running;
            ExitCode = exitCode;
            Cols = cols;
            Rows = rows;
            StartedAt = startedAt;
            EndedAt = endedAt;
        }

        public static SandboxProcess From(Dictionary<string, object> map) => new SandboxProcess(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            command: (map.ContainsKey("command") ? map["command"] : "").ToString(),
            pty: (bool)(map.ContainsKey("pty") ? map["pty"] : false),
            running: (bool)(map.ContainsKey("running") ? map["running"] : false),
            exitCode: map.TryGetValue("exitCode", out var numberRaw5) && numberRaw5 != null
                                    ? Convert.ToInt64(numberRaw5)
                                    : null,
            cols: Convert.ToInt64((map.ContainsKey("cols") ? map["cols"] : 0)),
            rows: Convert.ToInt64((map.ContainsKey("rows") ? map["rows"] : 0)),
            startedAt: (map.ContainsKey("startedAt") ? map["startedAt"] : "").ToString(),
            endedAt: map.TryGetValue("endedAt", out var endedAt) ? endedAt?.ToString() : null
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "command", Command },
            { "pty", Pty },
            { "running", Running },
            { "exitCode", ExitCode },
            { "cols", Cols },
            { "rows", Rows },
            { "startedAt", StartedAt },
            { "endedAt", EndedAt }
        };
    }
}
