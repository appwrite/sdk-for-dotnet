
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class ProxyRule
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("domain")]
        public string Domain { get; private set; }

        [JsonPropertyName("type")]
        public string Type { get; private set; }

        [JsonPropertyName("trigger")]
        public string Trigger { get; private set; }

        [JsonPropertyName("redirectUrl")]
        public string RedirectUrl { get; private set; }

        [JsonPropertyName("redirectStatusCode")]
        public long RedirectStatusCode { get; private set; }

        [JsonPropertyName("deploymentId")]
        public string DeploymentId { get; private set; }

        [JsonPropertyName("deploymentResourceType")]
        public Appwrite.Enums.ProxyRuleDeploymentResourceType? DeploymentResourceType { get; private set; }

        [JsonPropertyName("deploymentResourceId")]
        public string DeploymentResourceId { get; private set; }

        [JsonPropertyName("deploymentVcsProviderBranch")]
        public string DeploymentVcsProviderBranch { get; private set; }

        [JsonPropertyName("status")]
        public Appwrite.Enums.ProxyRuleStatus Status { get; private set; }

        [JsonPropertyName("logs")]
        public string Logs { get; private set; }

        [JsonPropertyName("renewAt")]
        public string RenewAt { get; private set; }

        [JsonPropertyName("expireAt")]
        public string ExpireAt { get; private set; }

        [JsonPropertyName("certificateStatus")]
        public string CertificateStatus { get; private set; }

        [JsonPropertyName("records")]
        public List<ProxyRuleRecord>? Records { get; private set; }

        [JsonPropertyName("protocol")]
        public Appwrite.Enums.ProxyRuleProtocol Protocol { get; private set; }

        public ProxyRule(
            string id,
            string createdAt,
            string updatedAt,
            string domain,
            string type,
            string trigger,
            string redirectUrl,
            long redirectStatusCode,
            string deploymentId,
            Appwrite.Enums.ProxyRuleDeploymentResourceType? deploymentResourceType,
            string deploymentResourceId,
            string deploymentVcsProviderBranch,
            Appwrite.Enums.ProxyRuleStatus status,
            string logs,
            string renewAt,
            string expireAt,
            string certificateStatus,
            List<ProxyRuleRecord>? records,
            Appwrite.Enums.ProxyRuleProtocol protocol
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            Domain = domain;
            Type = type;
            Trigger = trigger;
            RedirectUrl = redirectUrl;
            RedirectStatusCode = redirectStatusCode;
            DeploymentId = deploymentId;
            DeploymentResourceType = deploymentResourceType;
            DeploymentResourceId = deploymentResourceId;
            DeploymentVcsProviderBranch = deploymentVcsProviderBranch;
            Status = status;
            Logs = logs;
            RenewAt = renewAt;
            ExpireAt = expireAt;
            CertificateStatus = certificateStatus;
            Records = records;
            Protocol = protocol;
        }

        public static ProxyRule From(Dictionary<string, object> map) => new ProxyRule(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            domain: (map.ContainsKey("domain") ? map["domain"] : "").ToString(),
            type: (map.ContainsKey("type") ? map["type"] : "").ToString(),
            trigger: (map.ContainsKey("trigger") ? map["trigger"] : "").ToString(),
            redirectUrl: (map.ContainsKey("redirectUrl") ? map["redirectUrl"] : "").ToString(),
            redirectStatusCode: Convert.ToInt64((map.ContainsKey("redirectStatusCode") ? map["redirectStatusCode"] : 301)),
            deploymentId: (map.ContainsKey("deploymentId") ? map["deploymentId"] : "").ToString(),
            deploymentResourceType: map.TryGetValue("deploymentResourceType", out var enumRaw10)
                            ? enumRaw10 == null
                                ? null
                                : new Appwrite.Enums.ProxyRuleDeploymentResourceType(enumRaw10.ToString()!)
                            : null,
            deploymentResourceId: (map.ContainsKey("deploymentResourceId") ? map["deploymentResourceId"] : "").ToString(),
            deploymentVcsProviderBranch: (map.ContainsKey("deploymentVcsProviderBranch") ? map["deploymentVcsProviderBranch"] : "").ToString(),
            status: new Appwrite.Enums.ProxyRuleStatus((map.ContainsKey("status") ? map["status"] : "unverified").ToString()!),
            logs: (map.ContainsKey("logs") ? map["logs"] : "").ToString(),
            renewAt: map["renewAt"].ToString(),
            expireAt: (map.ContainsKey("expireAt") ? map["expireAt"] : "").ToString(),
            certificateStatus: (map.ContainsKey("certificateStatus") ? map["certificateStatus"] : "").ToString(),
            records: map.TryGetValue("records", out var arrayRaw18) && arrayRaw18 != null
                                    ? arrayRaw18.ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.ProxyRuleRecord.From(map: it)).ToList()
                                    : null,
            protocol: new Appwrite.Enums.ProxyRuleProtocol((map.ContainsKey("protocol") ? map["protocol"] : "http").ToString()!)
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "domain", Domain },
            { "type", Type },
            { "trigger", Trigger },
            { "redirectUrl", RedirectUrl },
            { "redirectStatusCode", RedirectStatusCode },
            { "deploymentId", DeploymentId },
            { "deploymentResourceType", DeploymentResourceType?.Value },
            { "deploymentResourceId", DeploymentResourceId },
            { "deploymentVcsProviderBranch", DeploymentVcsProviderBranch },
            { "status", Status.Value },
            { "logs", Logs },
            { "renewAt", RenewAt },
            { "expireAt", ExpireAt },
            { "certificateStatus", CertificateStatus },
            { "records", Records?.Select(it => it.ToMap()).ToList() },
            { "protocol", Protocol.Value }
        };
    }
}
