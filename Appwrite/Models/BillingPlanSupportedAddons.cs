
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class BillingPlanSupportedAddons
    {
        [JsonPropertyName("baa")]
        public bool Baa { get; private set; }

        [JsonPropertyName("premiumGeoDB")]
        public bool PremiumGeoDB { get; private set; }

        [JsonPropertyName("premiumGeoDBOrg")]
        public bool PremiumGeoDBOrg { get; private set; }

        [JsonPropertyName("sso")]
        public bool Sso { get; private set; }

        [JsonPropertyName("ssoOrg")]
        public bool SsoOrg { get; private set; }

        [JsonPropertyName("backup_recovery")]
        public bool BackupRecovery { get; private set; }

        [JsonPropertyName("ldap")]
        public bool Ldap { get; private set; }

        public BillingPlanSupportedAddons(
            bool baa,
            bool premiumGeoDB,
            bool premiumGeoDBOrg,
            bool sso,
            bool ssoOrg,
            bool backupRecovery,
            bool ldap
        )
        {
            Baa = baa;
            PremiumGeoDB = premiumGeoDB;
            PremiumGeoDBOrg = premiumGeoDBOrg;
            Sso = sso;
            SsoOrg = ssoOrg;
            BackupRecovery = backupRecovery;
            Ldap = ldap;
        }

        public static BillingPlanSupportedAddons From(Dictionary<string, object> map) => new BillingPlanSupportedAddons(
            baa: (bool)(map.ContainsKey("baa") ? map["baa"] : false),
            premiumGeoDB: (bool)(map.ContainsKey("premiumGeoDB") ? map["premiumGeoDB"] : false),
            premiumGeoDBOrg: (bool)(map.ContainsKey("premiumGeoDBOrg") ? map["premiumGeoDBOrg"] : false),
            sso: (bool)(map.ContainsKey("sso") ? map["sso"] : false),
            ssoOrg: (bool)(map.ContainsKey("ssoOrg") ? map["ssoOrg"] : false),
            backupRecovery: (bool)(map.ContainsKey("backup_recovery") ? map["backup_recovery"] : false),
            ldap: (bool)(map.ContainsKey("ldap") ? map["ldap"] : false)
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "baa", Baa },
            { "premiumGeoDB", PremiumGeoDB },
            { "premiumGeoDBOrg", PremiumGeoDBOrg },
            { "sso", Sso },
            { "ssoOrg", SsoOrg },
            { "backup_recovery", BackupRecovery },
            { "ldap", Ldap }
        };
    }
}
