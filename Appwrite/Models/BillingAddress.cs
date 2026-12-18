
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class BillingAddress
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("userId")]
        public string UserId { get; private set; }

        [JsonPropertyName("streetAddress")]
        public string StreetAddress { get; private set; }

        [JsonPropertyName("addressLine2")]
        public string? AddressLine2 { get; private set; }

        [JsonPropertyName("country")]
        public string Country { get; private set; }

        [JsonPropertyName("city")]
        public string City { get; private set; }

        [JsonPropertyName("state")]
        public string? State { get; private set; }

        [JsonPropertyName("postalCode")]
        public string? PostalCode { get; private set; }

        public BillingAddress(
            string id,
            string userId,
            string streetAddress,
            string? addressLine2,
            string country,
            string city,
            string? state,
            string? postalCode
        )
        {
            Id = id;
            UserId = userId;
            StreetAddress = streetAddress;
            AddressLine2 = addressLine2;
            Country = country;
            City = city;
            State = state;
            PostalCode = postalCode;
        }

        public static BillingAddress From(Dictionary<string, object> map) => new BillingAddress(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            userId: (map.ContainsKey("userId") ? map["userId"] : "").ToString(),
            streetAddress: (map.ContainsKey("streetAddress") ? map["streetAddress"] : "").ToString(),
            addressLine2: map.TryGetValue("addressLine2", out var addressLine2) ? addressLine2?.ToString() : null,
            country: (map.ContainsKey("country") ? map["country"] : "").ToString(),
            city: (map.ContainsKey("city") ? map["city"] : "").ToString(),
            state: map.TryGetValue("state", out var state) ? state?.ToString() : null,
            postalCode: map.TryGetValue("postalCode", out var postalCode) ? postalCode?.ToString() : null
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "userId", UserId },
            { "streetAddress", StreetAddress },
            { "addressLine2", AddressLine2 },
            { "country", Country },
            { "city", City },
            { "state", State },
            { "postalCode", PostalCode }
        };
    }
}
