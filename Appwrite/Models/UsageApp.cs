
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class UsageApp
    {
        [JsonPropertyName("range")]
        public string Range { get; private set; }

        [JsonPropertyName("installationsTotal")]
        public long InstallationsTotal { get; private set; }

        [JsonPropertyName("usersTotal")]
        public long UsersTotal { get; private set; }

        [JsonPropertyName("installations")]
        public List<Metric> Installations { get; private set; }

        [JsonPropertyName("users")]
        public List<Metric> Users { get; private set; }

        public UsageApp(
            string range,
            long installationsTotal,
            long usersTotal,
            List<Metric> installations,
            List<Metric> users
        )
        {
            Range = range;
            InstallationsTotal = installationsTotal;
            UsersTotal = usersTotal;
            Installations = installations;
            Users = users;
        }

        public static UsageApp From(Dictionary<string, object> map) => new UsageApp(
            range: (map.ContainsKey("range") ? map["range"] : "").ToString(),
            installationsTotal: Convert.ToInt64((map.ContainsKey("installationsTotal") ? map["installationsTotal"] : 0)),
            usersTotal: Convert.ToInt64((map.ContainsKey("usersTotal") ? map["usersTotal"] : 0)),
            installations: (map.ContainsKey("installations") ? map["installations"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.Metric.From(map: it)).ToList(),
            users: (map.ContainsKey("users") ? map["users"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.Metric.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "range", Range },
            { "installationsTotal", InstallationsTotal },
            { "usersTotal", UsersTotal },
            { "installations", Installations?.Select(it => it.ToMap()).ToList() },
            { "users", Users?.Select(it => it.ToMap()).ToList() }
        };
    }
}
