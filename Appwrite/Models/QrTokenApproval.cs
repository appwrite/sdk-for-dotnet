
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class QrTokenApproval
    {
        [JsonPropertyName("tokenId")]
        public string TokenId { get; private set; }

        [JsonPropertyName("status")]
        public string Status { get; private set; }

        [JsonPropertyName("userId")]
        public string UserId { get; private set; }

        public QrTokenApproval(
            string tokenId,
            string status,
            string userId
        )
        {
            TokenId = tokenId;
            Status = status;
            UserId = userId;
        }

        public static QrTokenApproval From(Dictionary<string, object> map) => new QrTokenApproval(
            tokenId: (map.ContainsKey("tokenId") ? map["tokenId"] : "").ToString(),
            status: (map.ContainsKey("status") ? map["status"] : "pending").ToString(),
            userId: (map.ContainsKey("userId") ? map["userId"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "tokenId", TokenId },
            { "status", Status },
            { "userId", UserId }
        };
    }
}
