
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class SsoProvider
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("teamId")]
        public string TeamId { get; private set; }

        [JsonPropertyName("type")]
        public Appwrite.Enums.SsoProviderType Type { get; private set; }

        [JsonPropertyName("name")]
        public string Name { get; private set; }

        [JsonPropertyName("roles")]
        public List<string> Roles { get; private set; }

        [JsonPropertyName("enabled")]
        public bool Enabled { get; private set; }

        [JsonPropertyName("oidcClientId")]
        public string OidcClientId { get; private set; }

        [JsonPropertyName("oidcClientSecretSet")]
        public bool OidcClientSecretSet { get; private set; }

        [JsonPropertyName("oidcWellKnownURL")]
        public string OidcWellKnownURL { get; private set; }

        [JsonPropertyName("oidcAuthorizationURL")]
        public string OidcAuthorizationURL { get; private set; }

        [JsonPropertyName("oidcTokenURL")]
        public string OidcTokenURL { get; private set; }

        [JsonPropertyName("oidcUserInfoURL")]
        public string OidcUserInfoURL { get; private set; }

        public SsoProvider(
            string id,
            string createdAt,
            string updatedAt,
            string teamId,
            Appwrite.Enums.SsoProviderType type,
            string name,
            List<string> roles,
            bool enabled,
            string oidcClientId,
            bool oidcClientSecretSet,
            string oidcWellKnownURL,
            string oidcAuthorizationURL,
            string oidcTokenURL,
            string oidcUserInfoURL
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            TeamId = teamId;
            Type = type;
            Name = name;
            Roles = roles;
            Enabled = enabled;
            OidcClientId = oidcClientId;
            OidcClientSecretSet = oidcClientSecretSet;
            OidcWellKnownURL = oidcWellKnownURL;
            OidcAuthorizationURL = oidcAuthorizationURL;
            OidcTokenURL = oidcTokenURL;
            OidcUserInfoURL = oidcUserInfoURL;
        }

        public static SsoProvider From(Dictionary<string, object> map) => new SsoProvider(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            teamId: (map.ContainsKey("teamId") ? map["teamId"] : "").ToString(),
            type: new Appwrite.Enums.SsoProviderType((map.ContainsKey("type") ? map["type"] : "oidc").ToString()!),
            name: (map.ContainsKey("name") ? map["name"] : "").ToString(),
            roles: (map.ContainsKey("roles") ? map["roles"] : new List<object>()).ConvertToList<string>(),
            enabled: (bool)(map.ContainsKey("enabled") ? map["enabled"] : false),
            oidcClientId: (map.ContainsKey("oidcClientId") ? map["oidcClientId"] : "").ToString(),
            oidcClientSecretSet: (bool)(map.ContainsKey("oidcClientSecretSet") ? map["oidcClientSecretSet"] : false),
            oidcWellKnownURL: (map.ContainsKey("oidcWellKnownURL") ? map["oidcWellKnownURL"] : "").ToString(),
            oidcAuthorizationURL: (map.ContainsKey("oidcAuthorizationURL") ? map["oidcAuthorizationURL"] : "").ToString(),
            oidcTokenURL: (map.ContainsKey("oidcTokenURL") ? map["oidcTokenURL"] : "").ToString(),
            oidcUserInfoURL: (map.ContainsKey("oidcUserInfoURL") ? map["oidcUserInfoURL"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "teamId", TeamId },
            { "type", Type.Value },
            { "name", Name },
            { "roles", Roles },
            { "enabled", Enabled },
            { "oidcClientId", OidcClientId },
            { "oidcClientSecretSet", OidcClientSecretSet },
            { "oidcWellKnownURL", OidcWellKnownURL },
            { "oidcAuthorizationURL", OidcAuthorizationURL },
            { "oidcTokenURL", OidcTokenURL },
            { "oidcUserInfoURL", OidcUserInfoURL }
        };
    }
}
