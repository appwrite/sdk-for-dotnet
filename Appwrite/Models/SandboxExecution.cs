
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxExecution
    {
        [JsonPropertyName("exitCode")]
        public long ExitCode { get; private set; }

        [JsonPropertyName("stdout")]
        public string Stdout { get; private set; }

        [JsonPropertyName("stderr")]
        public string Stderr { get; private set; }

        [JsonPropertyName("truncated")]
        public bool Truncated { get; private set; }

        [JsonPropertyName("duration")]
        public double Duration { get; private set; }

        public SandboxExecution(
            long exitCode,
            string stdout,
            string stderr,
            bool truncated,
            double duration
        )
        {
            ExitCode = exitCode;
            Stdout = stdout;
            Stderr = stderr;
            Truncated = truncated;
            Duration = duration;
        }

        public static SandboxExecution From(Dictionary<string, object> map) => new SandboxExecution(
            exitCode: Convert.ToInt64((map.ContainsKey("exitCode") ? map["exitCode"] : 0)),
            stdout: (map.ContainsKey("stdout") ? map["stdout"] : "").ToString(),
            stderr: (map.ContainsKey("stderr") ? map["stderr"] : "").ToString(),
            truncated: (bool)(map.ContainsKey("truncated") ? map["truncated"] : false),
            duration: Convert.ToDouble((map.ContainsKey("duration") ? map["duration"] : 0))
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "exitCode", ExitCode },
            { "stdout", Stdout },
            { "stderr", Stderr },
            { "truncated", Truncated },
            { "duration", Duration }
        };
    }
}
