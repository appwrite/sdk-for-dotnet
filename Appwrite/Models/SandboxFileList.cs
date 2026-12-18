
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SandboxFileList
    {
        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("files")]
        public List<SandboxFile> Files { get; private set; }

        public SandboxFileList(
            long total,
            List<SandboxFile> files
        )
        {
            Total = total;
            Files = files;
        }

        public static SandboxFileList From(Dictionary<string, object> map) => new SandboxFileList(
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            files: (map.ContainsKey("files") ? map["files"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.SandboxFile.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "total", Total },
            { "files", Files?.Select(it => it.ToMap()).ToList() }
        };
    }
}
