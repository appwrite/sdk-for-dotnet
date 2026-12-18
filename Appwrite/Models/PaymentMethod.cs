
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class PaymentMethod
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("$permissions")]
        public List<string> Permissions { get; private set; }

        [JsonPropertyName("providerMethodId")]
        public string ProviderMethodId { get; private set; }

        [JsonPropertyName("clientSecret")]
        public string ClientSecret { get; private set; }

        [JsonPropertyName("providerUserId")]
        public string ProviderUserId { get; private set; }

        [JsonPropertyName("userId")]
        public string UserId { get; private set; }

        [JsonPropertyName("expiryMonth")]
        public long? ExpiryMonth { get; private set; }

        [JsonPropertyName("expiryYear")]
        public long? ExpiryYear { get; private set; }

        [JsonPropertyName("last4")]
        public string? Last4 { get; private set; }

        [JsonPropertyName("brand")]
        public string? Brand { get; private set; }

        [JsonPropertyName("name")]
        public string? Name { get; private set; }

        [JsonPropertyName("mandateId")]
        public string? MandateId { get; private set; }

        [JsonPropertyName("country")]
        public string? Country { get; private set; }

        [JsonPropertyName("state")]
        public string? State { get; private set; }

        [JsonPropertyName("billingAddress")]
        public BillingAddress? BillingAddress { get; private set; }

        [JsonPropertyName("lastError")]
        public string? LastError { get; private set; }

        [JsonPropertyName("default")]
        public bool Default { get; private set; }

        [JsonPropertyName("expired")]
        public bool Expired { get; private set; }

        [JsonPropertyName("failed")]
        public bool Failed { get; private set; }

        public PaymentMethod(
            string id,
            string createdAt,
            string updatedAt,
            List<string> permissions,
            string providerMethodId,
            string clientSecret,
            string providerUserId,
            string userId,
            long? expiryMonth,
            long? expiryYear,
            string? last4,
            string? brand,
            string? name,
            string? mandateId,
            string? country,
            string? state,
            BillingAddress? billingAddress,
            string? lastError,
            bool @default,
            bool expired,
            bool failed
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            Permissions = permissions;
            ProviderMethodId = providerMethodId;
            ClientSecret = clientSecret;
            ProviderUserId = providerUserId;
            UserId = userId;
            ExpiryMonth = expiryMonth;
            ExpiryYear = expiryYear;
            Last4 = last4;
            Brand = brand;
            Name = name;
            MandateId = mandateId;
            Country = country;
            State = state;
            BillingAddress = billingAddress;
            LastError = lastError;
            Default = @default;
            Expired = expired;
            Failed = failed;
        }

        public static PaymentMethod From(Dictionary<string, object> map) => new PaymentMethod(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            permissions: (map.ContainsKey("$permissions") ? map["$permissions"] : new List<object>()).ConvertToList<string>(),
            providerMethodId: (map.ContainsKey("providerMethodId") ? map["providerMethodId"] : "").ToString(),
            clientSecret: (map.ContainsKey("clientSecret") ? map["clientSecret"] : "").ToString(),
            providerUserId: (map.ContainsKey("providerUserId") ? map["providerUserId"] : "").ToString(),
            userId: (map.ContainsKey("userId") ? map["userId"] : "").ToString(),
            expiryMonth: map.TryGetValue("expiryMonth", out var numberRaw9) && numberRaw9 != null
                                    ? Convert.ToInt64(numberRaw9)
                                    : null,
            expiryYear: map.TryGetValue("expiryYear", out var numberRaw10) && numberRaw10 != null
                                    ? Convert.ToInt64(numberRaw10)
                                    : null,
            last4: map.TryGetValue("last4", out var last4) ? last4?.ToString() : null,
            brand: map.TryGetValue("brand", out var brand) ? brand?.ToString() : null,
            name: map.TryGetValue("name", out var name) ? name?.ToString() : null,
            mandateId: map.TryGetValue("mandateId", out var mandateId) ? mandateId?.ToString() : null,
            country: map.TryGetValue("country", out var country) ? country?.ToString() : null,
            state: map.TryGetValue("state", out var state) ? state?.ToString() : null,
            billingAddress: map.TryGetValue("billingAddress", out var objectRaw17) && objectRaw17 != null
                                    ? Appwrite.Models.BillingAddress.From(map: objectRaw17 is JsonElement jsonObj17 ? jsonObj17.Deserialize<Dictionary<string, object>>()! : (Dictionary<string, object>)objectRaw17)
                                    : null,
            lastError: map.TryGetValue("lastError", out var lastError) ? lastError?.ToString() : null,
            @default: (bool)(map.ContainsKey("default") ? map["default"] : false),
            expired: (bool)map["expired"],
            failed: (bool)map["failed"]
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "$permissions", Permissions },
            { "providerMethodId", ProviderMethodId },
            { "clientSecret", ClientSecret },
            { "providerUserId", ProviderUserId },
            { "userId", UserId },
            { "expiryMonth", ExpiryMonth },
            { "expiryYear", ExpiryYear },
            { "last4", Last4 },
            { "brand", Brand },
            { "name", Name },
            { "mandateId", MandateId },
            { "country", Country },
            { "state", State },
            { "billingAddress", BillingAddress?.ToMap() },
            { "lastError", LastError },
            { "default", Default },
            { "expired", Expired },
            { "failed", Failed }
        };
    }
}
