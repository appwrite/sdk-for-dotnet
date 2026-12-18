
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class UsageBillingPlan
    {
        [JsonPropertyName("bandwidth")]
        public AdditionalResource? Bandwidth { get; private set; }

        [JsonPropertyName("executions")]
        public AdditionalResource? Executions { get; private set; }

        [JsonPropertyName("member")]
        public AdditionalResource? Member { get; private set; }

        [JsonPropertyName("realtime")]
        public AdditionalResource? Realtime { get; private set; }

        [JsonPropertyName("realtimeMessages")]
        public AdditionalResource? RealtimeMessages { get; private set; }

        [JsonPropertyName("realtimeBandwidth")]
        public AdditionalResource? RealtimeBandwidth { get; private set; }

        [JsonPropertyName("storage")]
        public AdditionalResource? Storage { get; private set; }

        [JsonPropertyName("users")]
        public AdditionalResource? Users { get; private set; }

        [JsonPropertyName("GBHours")]
        public AdditionalResource? GBHours { get; private set; }

        [JsonPropertyName("imageTransformations")]
        public AdditionalResource? ImageTransformations { get; private set; }

        [JsonPropertyName("credits")]
        public AdditionalResource? Credits { get; private set; }

        [JsonPropertyName("analyticsEvents")]
        public AdditionalResource? AnalyticsEvents { get; private set; }

        [JsonPropertyName("reviewCredits")]
        public AdditionalResource? ReviewCredits { get; private set; }

        [JsonPropertyName("screenshotsGenerated")]
        public AdditionalResource? ScreenshotsGenerated { get; private set; }

        [JsonPropertyName("databasesWrites")]
        public AdditionalResource? DatabasesWrites { get; private set; }

        [JsonPropertyName("databasesReads")]
        public AdditionalResource? DatabasesReads { get; private set; }

        [JsonPropertyName("embeddingsNomicTokens")]
        public AdditionalResource? EmbeddingsNomicTokens { get; private set; }

        [JsonPropertyName("embeddingsMinilmTokens")]
        public AdditionalResource? EmbeddingsMinilmTokens { get; private set; }

        [JsonPropertyName("dedicatedDbStorage")]
        public AdditionalResource? DedicatedDbStorage { get; private set; }

        [JsonPropertyName("dedicatedDbBandwidth")]
        public AdditionalResource? DedicatedDbBandwidth { get; private set; }

        [JsonPropertyName("dedicatedDbReplica")]
        public AdditionalResource? DedicatedDbReplica { get; private set; }

        [JsonPropertyName("dedicatedDbCrossRegionReplica")]
        public AdditionalResource? DedicatedDbCrossRegionReplica { get; private set; }

        [JsonPropertyName("dedicatedDbPitr")]
        public AdditionalResource? DedicatedDbPitr { get; private set; }

        [JsonPropertyName("dedicatedDbExtensions")]
        public AdditionalResource? DedicatedDbExtensions { get; private set; }

        public UsageBillingPlan(
            AdditionalResource? bandwidth,
            AdditionalResource? executions,
            AdditionalResource? member,
            AdditionalResource? realtime,
            AdditionalResource? realtimeMessages,
            AdditionalResource? realtimeBandwidth,
            AdditionalResource? storage,
            AdditionalResource? users,
            AdditionalResource? gBHours,
            AdditionalResource? imageTransformations,
            AdditionalResource? credits,
            AdditionalResource? analyticsEvents,
            AdditionalResource? reviewCredits,
            AdditionalResource? screenshotsGenerated,
            AdditionalResource? databasesWrites,
            AdditionalResource? databasesReads,
            AdditionalResource? embeddingsNomicTokens,
            AdditionalResource? embeddingsMinilmTokens,
            AdditionalResource? dedicatedDbStorage,
            AdditionalResource? dedicatedDbBandwidth,
            AdditionalResource? dedicatedDbReplica,
            AdditionalResource? dedicatedDbCrossRegionReplica,
            AdditionalResource? dedicatedDbPitr,
            AdditionalResource? dedicatedDbExtensions
        )
        {
            Bandwidth = bandwidth;
            Executions = executions;
            Member = member;
            Realtime = realtime;
            RealtimeMessages = realtimeMessages;
            RealtimeBandwidth = realtimeBandwidth;
            Storage = storage;
            Users = users;
            GBHours = gBHours;
            ImageTransformations = imageTransformations;
            Credits = credits;
            AnalyticsEvents = analyticsEvents;
            ReviewCredits = reviewCredits;
            ScreenshotsGenerated = screenshotsGenerated;
            DatabasesWrites = databasesWrites;
            DatabasesReads = databasesReads;
            EmbeddingsNomicTokens = embeddingsNomicTokens;
            EmbeddingsMinilmTokens = embeddingsMinilmTokens;
            DedicatedDbStorage = dedicatedDbStorage;
            DedicatedDbBandwidth = dedicatedDbBandwidth;
            DedicatedDbReplica = dedicatedDbReplica;
            DedicatedDbCrossRegionReplica = dedicatedDbCrossRegionReplica;
            DedicatedDbPitr = dedicatedDbPitr;
            DedicatedDbExtensions = dedicatedDbExtensions;
        }

        public static UsageBillingPlan From(Dictionary<string, object> map) => new UsageBillingPlan(
            bandwidth: map.TryGetValue("bandwidth", out var objectRaw1) && objectRaw1 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw1 is JsonElement jsonObj1 ? jsonObj1.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw1)
                                    : null,
            executions: map.TryGetValue("executions", out var objectRaw2) && objectRaw2 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw2 is JsonElement jsonObj2 ? jsonObj2.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw2)
                                    : null,
            member: map.TryGetValue("member", out var objectRaw3) && objectRaw3 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw3 is JsonElement jsonObj3 ? jsonObj3.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw3)
                                    : null,
            realtime: map.TryGetValue("realtime", out var objectRaw4) && objectRaw4 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw4 is JsonElement jsonObj4 ? jsonObj4.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw4)
                                    : null,
            realtimeMessages: map.TryGetValue("realtimeMessages", out var objectRaw5) && objectRaw5 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw5 is JsonElement jsonObj5 ? jsonObj5.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw5)
                                    : null,
            realtimeBandwidth: map.TryGetValue("realtimeBandwidth", out var objectRaw6) && objectRaw6 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw6 is JsonElement jsonObj6 ? jsonObj6.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw6)
                                    : null,
            storage: map.TryGetValue("storage", out var objectRaw7) && objectRaw7 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw7 is JsonElement jsonObj7 ? jsonObj7.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw7)
                                    : null,
            users: map.TryGetValue("users", out var objectRaw8) && objectRaw8 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw8 is JsonElement jsonObj8 ? jsonObj8.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw8)
                                    : null,
            gBHours: map.TryGetValue("GBHours", out var objectRaw9) && objectRaw9 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw9 is JsonElement jsonObj9 ? jsonObj9.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw9)
                                    : null,
            imageTransformations: map.TryGetValue("imageTransformations", out var objectRaw10) && objectRaw10 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw10 is JsonElement jsonObj10 ? jsonObj10.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw10)
                                    : null,
            credits: map.TryGetValue("credits", out var objectRaw11) && objectRaw11 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw11 is JsonElement jsonObj11 ? jsonObj11.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw11)
                                    : null,
            analyticsEvents: map.TryGetValue("analyticsEvents", out var objectRaw12) && objectRaw12 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw12 is JsonElement jsonObj12 ? jsonObj12.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw12)
                                    : null,
            reviewCredits: map.TryGetValue("reviewCredits", out var objectRaw13) && objectRaw13 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw13 is JsonElement jsonObj13 ? jsonObj13.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw13)
                                    : null,
            screenshotsGenerated: map.TryGetValue("screenshotsGenerated", out var objectRaw14) && objectRaw14 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw14 is JsonElement jsonObj14 ? jsonObj14.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw14)
                                    : null,
            databasesWrites: map.TryGetValue("databasesWrites", out var objectRaw15) && objectRaw15 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw15 is JsonElement jsonObj15 ? jsonObj15.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw15)
                                    : null,
            databasesReads: map.TryGetValue("databasesReads", out var objectRaw16) && objectRaw16 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw16 is JsonElement jsonObj16 ? jsonObj16.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw16)
                                    : null,
            embeddingsNomicTokens: map.TryGetValue("embeddingsNomicTokens", out var objectRaw17) && objectRaw17 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw17 is JsonElement jsonObj17 ? jsonObj17.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw17)
                                    : null,
            embeddingsMinilmTokens: map.TryGetValue("embeddingsMinilmTokens", out var objectRaw18) && objectRaw18 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw18 is JsonElement jsonObj18 ? jsonObj18.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw18)
                                    : null,
            dedicatedDbStorage: map.TryGetValue("dedicatedDbStorage", out var objectRaw19) && objectRaw19 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw19 is JsonElement jsonObj19 ? jsonObj19.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw19)
                                    : null,
            dedicatedDbBandwidth: map.TryGetValue("dedicatedDbBandwidth", out var objectRaw20) && objectRaw20 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw20 is JsonElement jsonObj20 ? jsonObj20.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw20)
                                    : null,
            dedicatedDbReplica: map.TryGetValue("dedicatedDbReplica", out var objectRaw21) && objectRaw21 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw21 is JsonElement jsonObj21 ? jsonObj21.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw21)
                                    : null,
            dedicatedDbCrossRegionReplica: map.TryGetValue("dedicatedDbCrossRegionReplica", out var objectRaw22) && objectRaw22 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw22 is JsonElement jsonObj22 ? jsonObj22.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw22)
                                    : null,
            dedicatedDbPitr: map.TryGetValue("dedicatedDbPitr", out var objectRaw23) && objectRaw23 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw23 is JsonElement jsonObj23 ? jsonObj23.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw23)
                                    : null,
            dedicatedDbExtensions: map.TryGetValue("dedicatedDbExtensions", out var objectRaw24) && objectRaw24 != null
                                    ? Appwrite.Models.AdditionalResource.From(map: objectRaw24 is JsonElement jsonObj24 ? jsonObj24.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw24)
                                    : null
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "bandwidth", Bandwidth?.ToMap() },
            { "executions", Executions?.ToMap() },
            { "member", Member?.ToMap() },
            { "realtime", Realtime?.ToMap() },
            { "realtimeMessages", RealtimeMessages?.ToMap() },
            { "realtimeBandwidth", RealtimeBandwidth?.ToMap() },
            { "storage", Storage?.ToMap() },
            { "users", Users?.ToMap() },
            { "GBHours", GBHours?.ToMap() },
            { "imageTransformations", ImageTransformations?.ToMap() },
            { "credits", Credits?.ToMap() },
            { "analyticsEvents", AnalyticsEvents?.ToMap() },
            { "reviewCredits", ReviewCredits?.ToMap() },
            { "screenshotsGenerated", ScreenshotsGenerated?.ToMap() },
            { "databasesWrites", DatabasesWrites?.ToMap() },
            { "databasesReads", DatabasesReads?.ToMap() },
            { "embeddingsNomicTokens", EmbeddingsNomicTokens?.ToMap() },
            { "embeddingsMinilmTokens", EmbeddingsMinilmTokens?.ToMap() },
            { "dedicatedDbStorage", DedicatedDbStorage?.ToMap() },
            { "dedicatedDbBandwidth", DedicatedDbBandwidth?.ToMap() },
            { "dedicatedDbReplica", DedicatedDbReplica?.ToMap() },
            { "dedicatedDbCrossRegionReplica", DedicatedDbCrossRegionReplica?.ToMap() },
            { "dedicatedDbPitr", DedicatedDbPitr?.ToMap() },
            { "dedicatedDbExtensions", DedicatedDbExtensions?.ToMap() }
        };
    }
}
