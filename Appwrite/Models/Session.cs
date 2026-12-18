
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class Session
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("userId")]
        public string UserId { get; private set; }

        [JsonPropertyName("userName")]
        public string UserName { get; private set; }

        [JsonPropertyName("expire")]
        public string Expire { get; private set; }

        [JsonPropertyName("provider")]
        public string Provider { get; private set; }

        [JsonPropertyName("providerUid")]
        public string ProviderUid { get; private set; }

        [JsonPropertyName("providerAccessToken")]
        public string ProviderAccessToken { get; private set; }

        [JsonPropertyName("providerAccessTokenExpiry")]
        public string ProviderAccessTokenExpiry { get; private set; }

        [JsonPropertyName("providerRefreshToken")]
        public string ProviderRefreshToken { get; private set; }

        [JsonPropertyName("ip")]
        public string Ip { get; private set; }

        [JsonPropertyName("osCode")]
        public string OsCode { get; private set; }

        [JsonPropertyName("osName")]
        public string OsName { get; private set; }

        [JsonPropertyName("osVersion")]
        public string OsVersion { get; private set; }

        [JsonPropertyName("clientType")]
        public string ClientType { get; private set; }

        [JsonPropertyName("clientCode")]
        public string ClientCode { get; private set; }

        [JsonPropertyName("clientName")]
        public string ClientName { get; private set; }

        [JsonPropertyName("clientVersion")]
        public string ClientVersion { get; private set; }

        [JsonPropertyName("clientEngine")]
        public string ClientEngine { get; private set; }

        [JsonPropertyName("clientEngineVersion")]
        public string ClientEngineVersion { get; private set; }

        [JsonPropertyName("deviceName")]
        public string DeviceName { get; private set; }

        [JsonPropertyName("deviceBrand")]
        public string DeviceBrand { get; private set; }

        [JsonPropertyName("deviceModel")]
        public string DeviceModel { get; private set; }

        [JsonPropertyName("countryCode")]
        public string CountryCode { get; private set; }

        [JsonPropertyName("countryName")]
        public string CountryName { get; private set; }

        [JsonPropertyName("current")]
        public bool Current { get; private set; }

        [JsonPropertyName("factors")]
        public List<string> Factors { get; private set; }

        [JsonPropertyName("secret")]
        public string Secret { get; private set; }

        [JsonPropertyName("mfaUpdatedAt")]
        public string MfaUpdatedAt { get; private set; }

        [JsonPropertyName("city")]
        public string? City { get; private set; }

        [JsonPropertyName("timeZone")]
        public string? TimeZone { get; private set; }

        [JsonPropertyName("postalCode")]
        public string? PostalCode { get; private set; }

        [JsonPropertyName("latitude")]
        public double? Latitude { get; private set; }

        [JsonPropertyName("longitude")]
        public double? Longitude { get; private set; }

        [JsonPropertyName("continentCode")]
        public string? ContinentCode { get; private set; }

        [JsonPropertyName("weatherCode")]
        public string? WeatherCode { get; private set; }

        [JsonPropertyName("autonomousSystemNumber")]
        public string? AutonomousSystemNumber { get; private set; }

        [JsonPropertyName("autonomousSystemOrganization")]
        public string? AutonomousSystemOrganization { get; private set; }

        [JsonPropertyName("connectionType")]
        public string? ConnectionType { get; private set; }

        [JsonPropertyName("connectionUsageType")]
        public string? ConnectionUsageType { get; private set; }

        [JsonPropertyName("connectionOrganization")]
        public string? ConnectionOrganization { get; private set; }

        [JsonPropertyName("isp")]
        public string? Isp { get; private set; }

        public Session(
            string id,
            string createdAt,
            string updatedAt,
            string userId,
            string userName,
            string expire,
            string provider,
            string providerUid,
            string providerAccessToken,
            string providerAccessTokenExpiry,
            string providerRefreshToken,
            string ip,
            string osCode,
            string osName,
            string osVersion,
            string clientType,
            string clientCode,
            string clientName,
            string clientVersion,
            string clientEngine,
            string clientEngineVersion,
            string deviceName,
            string deviceBrand,
            string deviceModel,
            string countryCode,
            string countryName,
            bool current,
            List<string> factors,
            string secret,
            string mfaUpdatedAt,
            string? city,
            string? timeZone,
            string? postalCode,
            double? latitude,
            double? longitude,
            string? continentCode,
            string? weatherCode,
            string? autonomousSystemNumber,
            string? autonomousSystemOrganization,
            string? connectionType,
            string? connectionUsageType,
            string? connectionOrganization,
            string? isp
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            UserId = userId;
            UserName = userName;
            Expire = expire;
            Provider = provider;
            ProviderUid = providerUid;
            ProviderAccessToken = providerAccessToken;
            ProviderAccessTokenExpiry = providerAccessTokenExpiry;
            ProviderRefreshToken = providerRefreshToken;
            Ip = ip;
            OsCode = osCode;
            OsName = osName;
            OsVersion = osVersion;
            ClientType = clientType;
            ClientCode = clientCode;
            ClientName = clientName;
            ClientVersion = clientVersion;
            ClientEngine = clientEngine;
            ClientEngineVersion = clientEngineVersion;
            DeviceName = deviceName;
            DeviceBrand = deviceBrand;
            DeviceModel = deviceModel;
            CountryCode = countryCode;
            CountryName = countryName;
            Current = current;
            Factors = factors;
            Secret = secret;
            MfaUpdatedAt = mfaUpdatedAt;
            City = city;
            TimeZone = timeZone;
            PostalCode = postalCode;
            Latitude = latitude;
            Longitude = longitude;
            ContinentCode = continentCode;
            WeatherCode = weatherCode;
            AutonomousSystemNumber = autonomousSystemNumber;
            AutonomousSystemOrganization = autonomousSystemOrganization;
            ConnectionType = connectionType;
            ConnectionUsageType = connectionUsageType;
            ConnectionOrganization = connectionOrganization;
            Isp = isp;
        }

        public static Session From(Dictionary<string, object> map) => new Session(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            userId: (map.ContainsKey("userId") ? map["userId"] : "").ToString(),
            userName: (map.ContainsKey("userName") ? map["userName"] : "").ToString(),
            expire: (map.ContainsKey("expire") ? map["expire"] : "").ToString(),
            provider: (map.ContainsKey("provider") ? map["provider"] : "").ToString(),
            providerUid: (map.ContainsKey("providerUid") ? map["providerUid"] : "").ToString(),
            providerAccessToken: (map.ContainsKey("providerAccessToken") ? map["providerAccessToken"] : "").ToString(),
            providerAccessTokenExpiry: (map.ContainsKey("providerAccessTokenExpiry") ? map["providerAccessTokenExpiry"] : "").ToString(),
            providerRefreshToken: (map.ContainsKey("providerRefreshToken") ? map["providerRefreshToken"] : "").ToString(),
            ip: (map.ContainsKey("ip") ? map["ip"] : "").ToString(),
            osCode: (map.ContainsKey("osCode") ? map["osCode"] : "").ToString(),
            osName: (map.ContainsKey("osName") ? map["osName"] : "").ToString(),
            osVersion: (map.ContainsKey("osVersion") ? map["osVersion"] : "").ToString(),
            clientType: (map.ContainsKey("clientType") ? map["clientType"] : "").ToString(),
            clientCode: (map.ContainsKey("clientCode") ? map["clientCode"] : "").ToString(),
            clientName: (map.ContainsKey("clientName") ? map["clientName"] : "").ToString(),
            clientVersion: (map.ContainsKey("clientVersion") ? map["clientVersion"] : "").ToString(),
            clientEngine: (map.ContainsKey("clientEngine") ? map["clientEngine"] : "").ToString(),
            clientEngineVersion: (map.ContainsKey("clientEngineVersion") ? map["clientEngineVersion"] : "").ToString(),
            deviceName: (map.ContainsKey("deviceName") ? map["deviceName"] : "").ToString(),
            deviceBrand: (map.ContainsKey("deviceBrand") ? map["deviceBrand"] : "").ToString(),
            deviceModel: (map.ContainsKey("deviceModel") ? map["deviceModel"] : "").ToString(),
            countryCode: (map.ContainsKey("countryCode") ? map["countryCode"] : "").ToString(),
            countryName: (map.ContainsKey("countryName") ? map["countryName"] : "").ToString(),
            current: (bool)(map.ContainsKey("current") ? map["current"] : false),
            factors: (map.ContainsKey("factors") ? map["factors"] : new List<object>()).ConvertToList<string>(),
            secret: (map.ContainsKey("secret") ? map["secret"] : "").ToString(),
            mfaUpdatedAt: (map.ContainsKey("mfaUpdatedAt") ? map["mfaUpdatedAt"] : "").ToString(),
            city: map.TryGetValue("city", out var city) ? city?.ToString() : null,
            timeZone: map.TryGetValue("timeZone", out var timeZone) ? timeZone?.ToString() : null,
            postalCode: map.TryGetValue("postalCode", out var postalCode) ? postalCode?.ToString() : null,
            latitude: map.TryGetValue("latitude", out var numberRaw34) && numberRaw34 != null
                                    ? Convert.ToDouble(numberRaw34)
                                    : null,
            longitude: map.TryGetValue("longitude", out var numberRaw35) && numberRaw35 != null
                                    ? Convert.ToDouble(numberRaw35)
                                    : null,
            continentCode: map.TryGetValue("continentCode", out var continentCode) ? continentCode?.ToString() : null,
            weatherCode: map.TryGetValue("weatherCode", out var weatherCode) ? weatherCode?.ToString() : null,
            autonomousSystemNumber: map.TryGetValue("autonomousSystemNumber", out var autonomousSystemNumber) ? autonomousSystemNumber?.ToString() : null,
            autonomousSystemOrganization: map.TryGetValue("autonomousSystemOrganization", out var autonomousSystemOrganization) ? autonomousSystemOrganization?.ToString() : null,
            connectionType: map.TryGetValue("connectionType", out var connectionType) ? connectionType?.ToString() : null,
            connectionUsageType: map.TryGetValue("connectionUsageType", out var connectionUsageType) ? connectionUsageType?.ToString() : null,
            connectionOrganization: map.TryGetValue("connectionOrganization", out var connectionOrganization) ? connectionOrganization?.ToString() : null,
            isp: map.TryGetValue("isp", out var isp) ? isp?.ToString() : null
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "userId", UserId },
            { "userName", UserName },
            { "expire", Expire },
            { "provider", Provider },
            { "providerUid", ProviderUid },
            { "providerAccessToken", ProviderAccessToken },
            { "providerAccessTokenExpiry", ProviderAccessTokenExpiry },
            { "providerRefreshToken", ProviderRefreshToken },
            { "ip", Ip },
            { "osCode", OsCode },
            { "osName", OsName },
            { "osVersion", OsVersion },
            { "clientType", ClientType },
            { "clientCode", ClientCode },
            { "clientName", ClientName },
            { "clientVersion", ClientVersion },
            { "clientEngine", ClientEngine },
            { "clientEngineVersion", ClientEngineVersion },
            { "deviceName", DeviceName },
            { "deviceBrand", DeviceBrand },
            { "deviceModel", DeviceModel },
            { "countryCode", CountryCode },
            { "countryName", CountryName },
            { "current", Current },
            { "factors", Factors },
            { "secret", Secret },
            { "mfaUpdatedAt", MfaUpdatedAt },
            { "city", City },
            { "timeZone", TimeZone },
            { "postalCode", PostalCode },
            { "latitude", Latitude },
            { "longitude", Longitude },
            { "continentCode", ContinentCode },
            { "weatherCode", WeatherCode },
            { "autonomousSystemNumber", AutonomousSystemNumber },
            { "autonomousSystemOrganization", AutonomousSystemOrganization },
            { "connectionType", ConnectionType },
            { "connectionUsageType", ConnectionUsageType },
            { "connectionOrganization", ConnectionOrganization },
            { "isp", Isp }
        };
    }
}
