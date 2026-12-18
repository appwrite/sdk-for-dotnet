
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SsoProviderList
    {
        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("providers")]
        public List<SsoProvider> Providers { get; private set; }

        public SsoProviderList(
            long total,
            List<SsoProvider> providers
        )
        {
            Total = total;
            Providers = providers;
        }

        public static SsoProviderList From(Dictionary<string, object> map) => new SsoProviderList(
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            providers: (map.ContainsKey("providers") ? map["providers"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.SsoProvider.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "total", Total },
            { "providers", Providers?.Select(it => it.ToMap()).ToList() }
        };
    }
}
