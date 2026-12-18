
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class AnalyticsGoalList
    {
        [JsonPropertyName("total")]
        public long Total { get; private set; }

        [JsonPropertyName("goals")]
        public List<AnalyticsGoal> Goals { get; private set; }

        public AnalyticsGoalList(
            long total,
            List<AnalyticsGoal> goals
        )
        {
            Total = total;
            Goals = goals;
        }

        public static AnalyticsGoalList From(Dictionary<string, object> map) => new AnalyticsGoalList(
            total: Convert.ToInt64((map.ContainsKey("total") ? map["total"] : 0)),
            goals: (map.ContainsKey("goals") ? map["goals"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.AnalyticsGoal.From(map: it)).ToList()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "total", Total },
            { "goals", Goals?.Select(it => it.ToMap()).ToList() }
        };
    }
}
