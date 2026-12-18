
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class FunctionFrameworkList
    {
        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("frameworks")]
        public List<FunctionFramework> Frameworks { get; private set; }

        public FunctionFrameworkList(
            long total,
            List<FunctionFramework> frameworks
        )
        {
            Total = total;
            Frameworks = frameworks;
        }

        public static FunctionFrameworkList From(Dictionary<string, object> map) => new FunctionFrameworkList(
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            frameworks: (map.ContainsKey("frameworks") ? map["frameworks"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.FunctionFramework.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "total", Total },
            { "frameworks", Frameworks?.Select(it => it.ToMap()).ToList() }
        };
    }
}
