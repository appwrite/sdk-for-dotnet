
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class FunctionFramework
    {
        [JsonPropertyName("key")]
        public string Key { get; private set; }

        [JsonPropertyName("name")]
        public string Name { get; private set; }

        [JsonPropertyName("runtimes")]
        public List<string> Runtimes { get; private set; }

        [JsonPropertyName("entrypoint")]
        public string Entrypoint { get; private set; }

        [JsonPropertyName("installCommand")]
        public string InstallCommand { get; private set; }

        public FunctionFramework(
            string key,
            string name,
            List<string> runtimes,
            string entrypoint,
            string installCommand
        )
        {
            Key = key;
            Name = name;
            Runtimes = runtimes;
            Entrypoint = entrypoint;
            InstallCommand = installCommand;
        }

        public static FunctionFramework From(Dictionary<string, object> map) => new FunctionFramework(
            key: (map.ContainsKey("key") ? map["key"] : "").ToString(),
            name: (map.ContainsKey("name") ? map["name"] : "").ToString(),
            runtimes: (map.ContainsKey("runtimes") ? map["runtimes"] : new List<object>()).ConvertToList<string>(),
            entrypoint: (map.ContainsKey("entrypoint") ? map["entrypoint"] : "").ToString(),
            installCommand: (map.ContainsKey("installCommand") ? map["installCommand"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "key", Key },
            { "name", Name },
            { "runtimes", Runtimes },
            { "entrypoint", Entrypoint },
            { "installCommand", InstallCommand }
        };
    }
}
