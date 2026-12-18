
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appwrite.Enums;
using Appwrite.Extensions;

namespace Appwrite.Models
{
    public class Site
    {
        [JsonPropertyName("$id")]
        public string Id { get; private set; }

        [JsonPropertyName("$createdAt")]
        public string CreatedAt { get; private set; }

        [JsonPropertyName("$updatedAt")]
        public string UpdatedAt { get; private set; }

        [JsonPropertyName("name")]
        public string Name { get; private set; }

        [JsonPropertyName("description")]
        public string Description { get; private set; }

        [JsonPropertyName("enabled")]
        public bool Enabled { get; private set; }

        [JsonPropertyName("live")]
        public bool Live { get; private set; }

        [JsonPropertyName("logging")]
        public bool Logging { get; private set; }

        [JsonPropertyName("framework")]
        public string Framework { get; private set; }

        [JsonPropertyName("deploymentRetention")]
        public long DeploymentRetention { get; private set; }

        [JsonPropertyName("deploymentId")]
        public string DeploymentId { get; private set; }

        [JsonPropertyName("deploymentCreatedAt")]
        public string DeploymentCreatedAt { get; private set; }

        [JsonPropertyName("deploymentScreenshotLight")]
        public string DeploymentScreenshotLight { get; private set; }

        [JsonPropertyName("deploymentScreenshotDark")]
        public string DeploymentScreenshotDark { get; private set; }

        [JsonPropertyName("latestDeploymentId")]
        public string LatestDeploymentId { get; private set; }

        [JsonPropertyName("latestDeploymentCreatedAt")]
        public string LatestDeploymentCreatedAt { get; private set; }

        [JsonPropertyName("latestDeploymentStatus")]
        public string LatestDeploymentStatus { get; private set; }

        [JsonPropertyName("scopes")]
        public List<string> Scopes { get; private set; }

        [JsonPropertyName("vars")]
        public List<Variable> Vars { get; private set; }

        [JsonPropertyName("timeout")]
        public long Timeout { get; private set; }

        [JsonPropertyName("installCommand")]
        public string InstallCommand { get; private set; }

        [JsonPropertyName("buildCommand")]
        public string BuildCommand { get; private set; }

        [JsonPropertyName("startCommand")]
        public string StartCommand { get; private set; }

        [JsonPropertyName("outputDirectory")]
        public string OutputDirectory { get; private set; }

        [JsonPropertyName("installationId")]
        public string InstallationId { get; private set; }

        [JsonPropertyName("providerRepositoryId")]
        public string ProviderRepositoryId { get; private set; }

        [JsonPropertyName("providerBranch")]
        public string ProviderBranch { get; private set; }

        [JsonPropertyName("providerRootDirectory")]
        public string ProviderRootDirectory { get; private set; }

        [JsonPropertyName("providerSilentMode")]
        public bool ProviderSilentMode { get; private set; }

        [JsonPropertyName("providerComments")]
        public bool ProviderComments { get; private set; }

        [JsonPropertyName("providerDeployments")]
        public bool ProviderDeployments { get; private set; }

        [JsonPropertyName("providerStatuses")]
        public bool ProviderStatuses { get; private set; }

        [JsonPropertyName("providerBranches")]
        public List<string> ProviderBranches { get; private set; }

        [JsonPropertyName("providerPaths")]
        public List<string> ProviderPaths { get; private set; }

        [JsonPropertyName("buildSpecification")]
        public string BuildSpecification { get; private set; }

        [JsonPropertyName("runtimeSpecification")]
        public string RuntimeSpecification { get; private set; }

        [JsonPropertyName("buildRuntime")]
        public string BuildRuntime { get; private set; }

        [JsonPropertyName("adapter")]
        public string Adapter { get; private set; }

        [JsonPropertyName("fallbackFile")]
        public string FallbackFile { get; private set; }

        [JsonPropertyName("analyticsEnabled")]
        public bool AnalyticsEnabled { get; private set; }

        [JsonPropertyName("analyticsPropertyId")]
        public string AnalyticsPropertyId { get; private set; }

        public Site(
            string id,
            string createdAt,
            string updatedAt,
            string name,
            string description,
            bool enabled,
            bool live,
            bool logging,
            string framework,
            long deploymentRetention,
            string deploymentId,
            string deploymentCreatedAt,
            string deploymentScreenshotLight,
            string deploymentScreenshotDark,
            string latestDeploymentId,
            string latestDeploymentCreatedAt,
            string latestDeploymentStatus,
            List<string> scopes,
            List<Variable> vars,
            long timeout,
            string installCommand,
            string buildCommand,
            string startCommand,
            string outputDirectory,
            string installationId,
            string providerRepositoryId,
            string providerBranch,
            string providerRootDirectory,
            bool providerSilentMode,
            bool providerComments,
            bool providerDeployments,
            bool providerStatuses,
            List<string> providerBranches,
            List<string> providerPaths,
            string buildSpecification,
            string runtimeSpecification,
            string buildRuntime,
            string adapter,
            string fallbackFile,
            bool analyticsEnabled,
            string analyticsPropertyId
        )
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            Name = name;
            Description = description;
            Enabled = enabled;
            Live = live;
            Logging = logging;
            Framework = framework;
            DeploymentRetention = deploymentRetention;
            DeploymentId = deploymentId;
            DeploymentCreatedAt = deploymentCreatedAt;
            DeploymentScreenshotLight = deploymentScreenshotLight;
            DeploymentScreenshotDark = deploymentScreenshotDark;
            LatestDeploymentId = latestDeploymentId;
            LatestDeploymentCreatedAt = latestDeploymentCreatedAt;
            LatestDeploymentStatus = latestDeploymentStatus;
            Scopes = scopes;
            Vars = vars;
            Timeout = timeout;
            InstallCommand = installCommand;
            BuildCommand = buildCommand;
            StartCommand = startCommand;
            OutputDirectory = outputDirectory;
            InstallationId = installationId;
            ProviderRepositoryId = providerRepositoryId;
            ProviderBranch = providerBranch;
            ProviderRootDirectory = providerRootDirectory;
            ProviderSilentMode = providerSilentMode;
            ProviderComments = providerComments;
            ProviderDeployments = providerDeployments;
            ProviderStatuses = providerStatuses;
            ProviderBranches = providerBranches;
            ProviderPaths = providerPaths;
            BuildSpecification = buildSpecification;
            RuntimeSpecification = runtimeSpecification;
            BuildRuntime = buildRuntime;
            Adapter = adapter;
            FallbackFile = fallbackFile;
            AnalyticsEnabled = analyticsEnabled;
            AnalyticsPropertyId = analyticsPropertyId;
        }

        public static Site From(Dictionary<string, object> map) => new Site(
            id: (map.ContainsKey("$id") ? map["$id"] : "").ToString(),
            createdAt: (map.ContainsKey("$createdAt") ? map["$createdAt"] : "").ToString(),
            updatedAt: (map.ContainsKey("$updatedAt") ? map["$updatedAt"] : "").ToString(),
            name: (map.ContainsKey("name") ? map["name"] : "").ToString(),
            description: (map.ContainsKey("description") ? map["description"] : "").ToString(),
            enabled: (bool)(map.ContainsKey("enabled") ? map["enabled"] : true),
            live: (bool)(map.ContainsKey("live") ? map["live"] : true),
            logging: (bool)(map.ContainsKey("logging") ? map["logging"] : true),
            framework: (map.ContainsKey("framework") ? map["framework"] : "").ToString(),
            deploymentRetention: Convert.ToInt64((map.ContainsKey("deploymentRetention") ? map["deploymentRetention"] : 0)),
            deploymentId: (map.ContainsKey("deploymentId") ? map["deploymentId"] : "").ToString(),
            deploymentCreatedAt: (map.ContainsKey("deploymentCreatedAt") ? map["deploymentCreatedAt"] : "").ToString(),
            deploymentScreenshotLight: (map.ContainsKey("deploymentScreenshotLight") ? map["deploymentScreenshotLight"] : "").ToString(),
            deploymentScreenshotDark: (map.ContainsKey("deploymentScreenshotDark") ? map["deploymentScreenshotDark"] : "").ToString(),
            latestDeploymentId: (map.ContainsKey("latestDeploymentId") ? map["latestDeploymentId"] : "").ToString(),
            latestDeploymentCreatedAt: (map.ContainsKey("latestDeploymentCreatedAt") ? map["latestDeploymentCreatedAt"] : "").ToString(),
            latestDeploymentStatus: (map.ContainsKey("latestDeploymentStatus") ? map["latestDeploymentStatus"] : "").ToString(),
            scopes: (map.ContainsKey("scopes") ? map["scopes"] : new List<object>()).ConvertToList<string>(),
            vars: (map.ContainsKey("vars") ? map["vars"] : new List<object>()).ConvertToList<Dictionary<string, object>>().Select(it => Appwrite.Models.Variable.From(map: it)).ToList(),
            timeout: Convert.ToInt64((map.ContainsKey("timeout") ? map["timeout"] : 15)),
            installCommand: (map.ContainsKey("installCommand") ? map["installCommand"] : "").ToString(),
            buildCommand: (map.ContainsKey("buildCommand") ? map["buildCommand"] : "").ToString(),
            startCommand: (map.ContainsKey("startCommand") ? map["startCommand"] : "").ToString(),
            outputDirectory: (map.ContainsKey("outputDirectory") ? map["outputDirectory"] : "").ToString(),
            installationId: (map.ContainsKey("installationId") ? map["installationId"] : "").ToString(),
            providerRepositoryId: (map.ContainsKey("providerRepositoryId") ? map["providerRepositoryId"] : "").ToString(),
            providerBranch: (map.ContainsKey("providerBranch") ? map["providerBranch"] : "").ToString(),
            providerRootDirectory: (map.ContainsKey("providerRootDirectory") ? map["providerRootDirectory"] : "").ToString(),
            providerSilentMode: (bool)(map.ContainsKey("providerSilentMode") ? map["providerSilentMode"] : false),
            providerComments: (bool)(map.ContainsKey("providerComments") ? map["providerComments"] : true),
            providerDeployments: (bool)(map.ContainsKey("providerDeployments") ? map["providerDeployments"] : true),
            providerStatuses: (bool)(map.ContainsKey("providerStatuses") ? map["providerStatuses"] : true),
            providerBranches: (map.ContainsKey("providerBranches") ? map["providerBranches"] : new List<object>()).ConvertToList<string>(),
            providerPaths: (map.ContainsKey("providerPaths") ? map["providerPaths"] : new List<object>()).ConvertToList<string>(),
            buildSpecification: (map.ContainsKey("buildSpecification") ? map["buildSpecification"] : "s-1vcpu-512mb").ToString(),
            runtimeSpecification: (map.ContainsKey("runtimeSpecification") ? map["runtimeSpecification"] : "s-1vcpu-512mb").ToString(),
            buildRuntime: (map.ContainsKey("buildRuntime") ? map["buildRuntime"] : "").ToString(),
            adapter: map["adapter"].ToString(),
            fallbackFile: map["fallbackFile"].ToString(),
            analyticsEnabled: (bool)(map.ContainsKey("analyticsEnabled") ? map["analyticsEnabled"] : false),
            analyticsPropertyId: (map.ContainsKey("analyticsPropertyId") ? map["analyticsPropertyId"] : "").ToString()
        );

        public Dictionary<string, object?> ToMap() => new Dictionary<string, object?>()
        {
            { "$id", Id },
            { "$createdAt", CreatedAt },
            { "$updatedAt", UpdatedAt },
            { "name", Name },
            { "description", Description },
            { "enabled", Enabled },
            { "live", Live },
            { "logging", Logging },
            { "framework", Framework },
            { "deploymentRetention", DeploymentRetention },
            { "deploymentId", DeploymentId },
            { "deploymentCreatedAt", DeploymentCreatedAt },
            { "deploymentScreenshotLight", DeploymentScreenshotLight },
            { "deploymentScreenshotDark", DeploymentScreenshotDark },
            { "latestDeploymentId", LatestDeploymentId },
            { "latestDeploymentCreatedAt", LatestDeploymentCreatedAt },
            { "latestDeploymentStatus", LatestDeploymentStatus },
            { "scopes", Scopes },
            { "vars", Vars?.Select(it => it.ToMap()).ToList() },
            { "timeout", Timeout },
            { "installCommand", InstallCommand },
            { "buildCommand", BuildCommand },
            { "startCommand", StartCommand },
            { "outputDirectory", OutputDirectory },
            { "installationId", InstallationId },
            { "providerRepositoryId", ProviderRepositoryId },
            { "providerBranch", ProviderBranch },
            { "providerRootDirectory", ProviderRootDirectory },
            { "providerSilentMode", ProviderSilentMode },
            { "providerComments", ProviderComments },
            { "providerDeployments", ProviderDeployments },
            { "providerStatuses", ProviderStatuses },
            { "providerBranches", ProviderBranches },
            { "providerPaths", ProviderPaths },
            { "buildSpecification", BuildSpecification },
            { "runtimeSpecification", RuntimeSpecification },
            { "buildRuntime", BuildRuntime },
            { "adapter", Adapter },
            { "fallbackFile", FallbackFile },
            { "analyticsEnabled", AnalyticsEnabled },
            { "analyticsPropertyId", AnalyticsPropertyId }
        };
    }
}
