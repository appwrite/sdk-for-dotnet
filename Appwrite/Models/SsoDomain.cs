
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SsoDomain
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("teamId")]
        public string TeamId { get; private set; }

        [JsonPropertyName("domain")]
        public string Domain { get; private set; }

        [JsonPropertyName("status")]
        public Appwrite.Enums.SsoDomainStatus Status { get; private set; }

        [JsonPropertyName("recordName")]
        public string RecordName { get; private set; }

        [JsonPropertyName("recordValue")]
        public string RecordValue { get; private set; }

        public SsoDomain(
            string id,
            string createdAt,
            string updatedAt,
            string teamId,
            string domain,
            Appwrite.Enums.SsoDomainStatus status,
            string recordName,
            string recordValue
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            TeamId = teamId;
            Domain = domain;
            Status = status;
            RecordName = recordName;
            RecordValue = recordValue;
        }

        public static SsoDomain From(Dictionary<string, object> map) => new SsoDomain(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            teamId: (map.ContainsKey("teamId") ? map["teamId"] : "").ToString(),
            domain: (map.ContainsKey("domain") ? map["domain"] : "").ToString(),
            status: new Appwrite.Enums.SsoDomainStatus((map.ContainsKey("status") ? map["status"] : "unverified").ToString()!),
            recordName: (map.ContainsKey("recordName") ? map["recordName"] : "").ToString(),
            recordValue: (map.ContainsKey("recordValue") ? map["recordValue"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "teamId", TeamId },
            { "domain", Domain },
            { "status", Status.Value },
            { "recordName", RecordName },
            { "recordValue", RecordValue }
        };
    }
}
