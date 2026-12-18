
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class Metric
    {
        [JsonPropertyName("value")]
        public long Value { get; private set; }

        [JsonPropertyName("date")]
        public string Date { get; private set; }

        public Metric(
            long @value,
            string date
        )
        {
            Value = @value;
            Date = date;
        }

        public static Metric From(Dictionary<string, object> map) => new Metric(
            @value: Convert.ToInt64((map.ContainsKey("value") ? map["value"] : -1)),
            date: (map.ContainsKey("date") ? map["date"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "value", Value },
            { "date", Date }
        };
    }
}
