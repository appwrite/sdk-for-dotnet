
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class BillingPlanAddon
    {
        [JsonPropertyName("seats")]
        public BillingPlanAddonDetails? Seats { get; private set; }

        [JsonPropertyName("projects")]
        public BillingPlanAddonDetails? Projects { get; private set; }

        [JsonPropertyName("probes")]
        public BillingPlanAddonDetails? Probes { get; private set; }

        [JsonPropertyName("responders")]
        public BillingPlanAddonDetails? Responders { get; private set; }

        public BillingPlanAddon(
            BillingPlanAddonDetails? seats,
            BillingPlanAddonDetails? projects,
            BillingPlanAddonDetails? probes,
            BillingPlanAddonDetails? responders
        )
        {
            Seats = seats;
            Projects = projects;
            Probes = probes;
            Responders = responders;
        }

        public static BillingPlanAddon From(Dictionary<string, object> map) => new BillingPlanAddon(
            seats: map.TryGetValue("seats", out var objectRaw1) && objectRaw1 != null
                                    ? Appwrite.Models.BillingPlanAddonDetails.From(map: objectRaw1 is JsonElement jsonObj1 ? jsonObj1.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw1)
                                    : null,
            projects: map.TryGetValue("projects", out var objectRaw2) && objectRaw2 != null
                                    ? Appwrite.Models.BillingPlanAddonDetails.From(map: objectRaw2 is JsonElement jsonObj2 ? jsonObj2.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw2)
                                    : null,
            probes: map.TryGetValue("probes", out var objectRaw3) && objectRaw3 != null
                                    ? Appwrite.Models.BillingPlanAddonDetails.From(map: objectRaw3 is JsonElement jsonObj3 ? jsonObj3.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw3)
                                    : null,
            responders: map.TryGetValue("responders", out var objectRaw4) && objectRaw4 != null
                                    ? Appwrite.Models.BillingPlanAddonDetails.From(map: objectRaw4 is JsonElement jsonObj4 ? jsonObj4.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw4)
                                    : null
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "seats", Seats?.ToMap() },
            { "projects", Projects?.ToMap() },
            { "probes", Probes?.ToMap() },
            { "responders", Responders?.ToMap() }
        };
    }
}
