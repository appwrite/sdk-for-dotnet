
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class QrToken
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("secret")]
        public string Secret { get; private set; }

        [JsonPropertyName("url")]
        public string Url { get; private set; }

        [JsonPropertyName("phrase")]
        public string Phrase { get; private set; }

        [JsonPropertyName("status")]
        public string Status { get; private set; }

        [JsonPropertyName("expire")]
        public string Expire { get; private set; }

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

        public QrToken(
            string id,
            string createdAt,
            string secret,
            string url,
            string phrase,
            string status,
            string expire,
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
            string countryName
        )
        {
            Id = id;
            CreatedAt = createdAt;
            Secret = secret;
            Url = url;
            Phrase = phrase;
            Status = status;
            Expire = expire;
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
        }

        public static QrToken From(Dictionary<string, object> map) => new QrToken(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            secret: (map.ContainsKey("secret") ? map["secret"] : "").ToString(),
            url: (map.ContainsKey("url") ? map["url"] : "").ToString(),
            phrase: (map.ContainsKey("phrase") ? map["phrase"] : "").ToString(),
            status: (map.ContainsKey("status") ? map["status"] : "pending").ToString(),
            expire: (map.ContainsKey("expire") ? map["expire"] : "").ToString(),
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
            countryName: (map.ContainsKey("countryName") ? map["countryName"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "secret", Secret },
            { "url", Url },
            { "phrase", Phrase },
            { "status", Status },
            { "expire", Expire },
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
            { "countryName", CountryName }
        };
    }
}
