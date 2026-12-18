using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Sites : Service
    {
        public Sites(Client client) : base(client)
        {
        }

        /// <para>
        /// Get a list of all the project's sites. You can use the query params to
        /// filter your results.
        /// </para>
        /// </summary>
        public Task<Models.SiteList> List(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/sites";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "search", search },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SiteList Convert(Dictionary<string, object> it)
            {
                return Models.SiteList.From(map: it);
            }

            return _client.Call<Models.SiteList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new site.
        /// </para>
        /// </summary>
        public Task<Models.Site> Create(string siteId, string name, Appwrite.Enums.Framework framework, Appwrite.Enums.BuildRuntime buildRuntime, bool? enabled = null, bool? logging = null, long? timeout = null, string? installCommand = null, string? buildCommand = null, string? startCommand = null, string? outputDirectory = null, Appwrite.Enums.Adapter? adapter = null, string? installationId = null, string? fallbackFile = null, string? providerRepositoryId = null, string? providerBranch = null, bool? providerSilentMode = null, string? providerRootDirectory = null, List<string>? providerBranches = null, List<string>? providerPaths = null, string? buildSpecification = null, string? runtimeSpecification = null, long? deploymentRetention = null, List<Appwrite.Enums.ProjectKeyScopes>? scopes = null, string? description = null, bool? providerComments = null, bool? providerDeployments = null, bool? providerStatuses = null)
        {
            var apiPath = "/sites";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "siteId", siteId },
                { "name", name },
                { "framework", framework?.Value },
                { "enabled", enabled },
                { "logging", logging },
                { "timeout", timeout },
                { "installCommand", installCommand },
                { "buildCommand", buildCommand },
                { "startCommand", startCommand },
                { "outputDirectory", outputDirectory },
                { "buildRuntime", buildRuntime?.Value },
                { "adapter", adapter?.Value },
                { "installationId", installationId },
                { "fallbackFile", fallbackFile },
                { "providerRepositoryId", providerRepositoryId },
                { "providerBranch", providerBranch },
                { "providerSilentMode", providerSilentMode },
                { "providerRootDirectory", providerRootDirectory },
                { "providerBranches", providerBranches },
                { "providerPaths", providerPaths },
                { "buildSpecification", buildSpecification },
                { "runtimeSpecification", runtimeSpecification },
                { "deploymentRetention", deploymentRetention },
                { "scopes", scopes?.Select(e => e.Value).ToList() },
                { "description", description },
                { "providerComments", providerComments },
                { "providerDeployments", providerDeployments },
                { "providerStatuses", providerStatuses }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Site Convert(Dictionary<string, object> it)
            {
                return Models.Site.From(map: it);
            }

            return _client.Call<Models.Site>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all frameworks that are currently available on the server
        /// instance.
        /// </para>
        /// </summary>
        public Task<Models.FrameworkList> ListFrameworks(bool? total = null, List<string>? queries = null)
        {
            var apiPath = "/sites/frameworks";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "total", total },
                { "queries", queries }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.FrameworkList Convert(Dictionary<string, object> it)
            {
                return Models.FrameworkList.From(map: it);
            }

            return _client.Call<Models.FrameworkList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List allowed site specifications for this instance.
        /// </para>
        /// </summary>
        public Task<Models.SpecificationList> ListSpecifications(string? type = null, bool? total = null)
        {
            var apiPath = "/sites/specifications";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "type", type },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SpecificationList Convert(Dictionary<string, object> it)
            {
                return Models.SpecificationList.From(map: it);
            }

            return _client.Call<Models.SpecificationList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a site by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Site> Get(string siteId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Site Convert(Dictionary<string, object> it)
            {
                return Models.Site.From(map: it);
            }

            return _client.Call<Models.Site>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update site by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Site> Update(string siteId, string name, Appwrite.Enums.Framework framework, bool? enabled = null, bool? logging = null, long? timeout = null, string? installCommand = null, string? buildCommand = null, string? startCommand = null, string? outputDirectory = null, Appwrite.Enums.BuildRuntime? buildRuntime = null, Appwrite.Enums.Adapter? adapter = null, string? fallbackFile = null, string? installationId = null, string? providerRepositoryId = null, string? providerBranch = null, bool? providerSilentMode = null, string? providerRootDirectory = null, List<string>? providerBranches = null, List<string>? providerPaths = null, string? buildSpecification = null, string? runtimeSpecification = null, long? deploymentRetention = null, List<Appwrite.Enums.ProjectKeyScopes>? scopes = null, string? description = null, bool? providerComments = null, bool? providerDeployments = null, bool? providerStatuses = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "framework", framework?.Value },
                { "enabled", enabled },
                { "logging", logging },
                { "timeout", timeout },
                { "installCommand", installCommand },
                { "buildCommand", buildCommand },
                { "startCommand", startCommand },
                { "outputDirectory", outputDirectory },
                { "buildRuntime", buildRuntime?.Value },
                { "adapter", adapter?.Value },
                { "fallbackFile", fallbackFile },
                { "installationId", installationId },
                { "providerRepositoryId", providerRepositoryId },
                { "providerBranch", providerBranch },
                { "providerSilentMode", providerSilentMode },
                { "providerRootDirectory", providerRootDirectory },
                { "providerBranches", providerBranches },
                { "providerPaths", providerPaths },
                { "buildSpecification", buildSpecification },
                { "runtimeSpecification", runtimeSpecification },
                { "deploymentRetention", deploymentRetention },
                { "scopes", scopes?.Select(e => e.Value).ToList() },
                { "description", description },
                { "providerComments", providerComments },
                { "providerDeployments", providerDeployments },
                { "providerStatuses", providerStatuses }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Site Convert(Dictionary<string, object> it)
            {
                return Models.Site.From(map: it);
            }

            return _client.Call<Models.Site>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a site by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> Delete(string siteId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Turn analytics on or off for a site. Turning it on links an analytics
        /// property named after the site, creating one on first use, and injects the
        /// tracker into pages served on the site's production domains. Turning it on
        /// also needs the `analytics.write` scope. Turning it off stops the injection
        /// and keeps the property and its data.
        /// </para>
        /// </summary>
        public Task<Models.Site> UpdateAnalytics(string siteId, bool enabled)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/analytics"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Site Convert(Dictionary<string, object> it)
            {
                return Models.Site.From(map: it);
            }

            return _client.Call<Models.Site>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the site active deployment. Use this endpoint to switch the code
        /// deployment that should be used when visitor opens your site.
        /// </para>
        /// </summary>
        public Task<Models.Site> UpdateSiteDeployment(string siteId, string deploymentId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/deployment"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "deploymentId", deploymentId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Site Convert(Dictionary<string, object> it)
            {
                return Models.Site.From(map: it);
            }

            return _client.Call<Models.Site>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all the site's code deployments. You can use the query params
        /// to filter your results.
        /// </para>
        /// </summary>
        public Task<Models.DeploymentList> ListDeployments(string siteId, List<string>? queries = null, string? search = null, bool? total = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/deployments"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "search", search },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.DeploymentList Convert(Dictionary<string, object> it)
            {
                return Models.DeploymentList.From(map: it);
            }

            return _client.Call<Models.DeploymentList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new site code deployment. Use this endpoint to upload a new
        /// version of your site code. To activate your newly uploaded code, you'll
        /// need to update the site's deployment to use your new deployment ID.
        /// </para>
        /// </summary>
        public Task<Models.Deployment> CreateDeployment(string siteId, InputFile code, string? installCommand = null, string? buildCommand = null, string? outputDirectory = null, bool? activate = null, Action<UploadProgress>? onProgress = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/deployments"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "installCommand", installCommand },
                { "buildCommand", buildCommand },
                { "outputDirectory", outputDirectory },
                { "code", code },
                { "activate", activate }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "multipart/form-data" },
                { "accept", "application/json" }
            };


            static Models.Deployment Convert(Dictionary<string, object> it)
            {
                return Models.Deployment.From(map: it);
            }

            string? idParamName = null;

            var paramName = "code";

            return _client.ChunkedUpload(
                apiPath,
                apiHeaders,
                apiParameters,
                Convert,
                paramName,
                idParamName,
                onProgress,
                method: "POST");
        }

        /// <para>
        /// Create a new build for an existing site deployment. This endpoint allows
        /// you to rebuild a deployment with the updated site configuration, including
        /// its commands and output directory if they have been modified. The build
        /// process will be queued and executed asynchronously. The original
        /// deployment's code will be preserved and used for the new build.
        /// </para>
        /// </summary>
        public Task<Models.Deployment> CreateDuplicateDeployment(string siteId, string deploymentId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/deployments/duplicate"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "deploymentId", deploymentId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Deployment Convert(Dictionary<string, object> it)
            {
                return Models.Deployment.From(map: it);
            }

            return _client.Call<Models.Deployment>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a deployment based on a template.
        /// 
        /// Use this endpoint with combination of
        /// [listTemplates](https://appwrite.io/docs/products/sites/templates) to find
        /// the template details.
        /// </para>
        /// </summary>
        public Task<Models.Deployment> CreateTemplateDeployment(string siteId, string repository, string owner, string rootDirectory, Appwrite.Enums.TemplateReferenceType type, string reference, bool? activate = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/deployments/template"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "repository", repository },
                { "owner", owner },
                { "rootDirectory", rootDirectory },
                { "type", type?.Value },
                { "reference", reference },
                { "activate", activate }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Deployment Convert(Dictionary<string, object> it)
            {
                return Models.Deployment.From(map: it);
            }

            return _client.Call<Models.Deployment>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a deployment when a site is connected to VCS.
        /// 
        /// This endpoint lets you create deployment from a branch, commit, or a tag.
        /// </para>
        /// </summary>
        public Task<Models.Deployment> CreateVcsDeployment(string siteId, Appwrite.Enums.VCSReferenceType type, string reference, bool? activate = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/deployments/vcs"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "type", type?.Value },
                { "reference", reference },
                { "activate", activate }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Deployment Convert(Dictionary<string, object> it)
            {
                return Models.Deployment.From(map: it);
            }

            return _client.Call<Models.Deployment>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a site deployment by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Deployment> GetDeployment(string siteId, string deploymentId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (deploymentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"deploymentId\"");
            }

            var apiPath = "/sites/{siteId}/deployments/{deploymentId}"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{deploymentId}", Client.EncodePath(deploymentId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Deployment Convert(Dictionary<string, object> it)
            {
                return Models.Deployment.From(map: it);
            }

            return _client.Call<Models.Deployment>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a site deployment by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> DeleteDeployment(string siteId, string deploymentId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (deploymentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"deploymentId\"");
            }

            var apiPath = "/sites/{siteId}/deployments/{deploymentId}"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{deploymentId}", Client.EncodePath(deploymentId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Get a site deployment content by its unique ID. The endpoint response
        /// return with a 'Content-Disposition: attachment' header that tells the
        /// browser to start downloading the file to user downloads directory.
        /// </para>
        /// </summary>
        public Task<byte[]> GetDeploymentDownload(string siteId, string deploymentId, Appwrite.Enums.DeploymentDownloadType? type = null, string? token = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (deploymentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"deploymentId\"");
            }

            var apiPath = "/sites/{siteId}/deployments/{deploymentId}/download"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{deploymentId}", Client.EncodePath(deploymentId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "type", type?.Value },
                { "token", token }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "*/*" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Cancel an ongoing site deployment build. If the build is already in
        /// progress, it will be stopped and marked as canceled. If the build hasn't
        /// started yet, it will be marked as canceled without executing. You cannot
        /// cancel builds that have already completed (status 'ready') or failed. The
        /// response includes the final build status and details.
        /// </para>
        /// </summary>
        public Task<Models.Deployment> UpdateDeploymentStatus(string siteId, string deploymentId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (deploymentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"deploymentId\"");
            }

            var apiPath = "/sites/{siteId}/deployments/{deploymentId}/status"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{deploymentId}", Client.EncodePath(deploymentId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Deployment Convert(Dictionary<string, object> it)
            {
                return Models.Deployment.From(map: it);
            }

            return _client.Call<Models.Deployment>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all site logs. You can use the query params to filter your
        /// results.
        /// </para>
        /// </summary>
        public Task<Models.ExecutionList> ListLogs(string siteId, List<string>? queries = null, bool? total = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/logs"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.ExecutionList Convert(Dictionary<string, object> it)
            {
                return Models.ExecutionList.From(map: it);
            }

            return _client.Call<Models.ExecutionList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a site request log by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Execution> GetLog(string siteId, string logId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (logId == "")
            {
                throw new AppwriteException("Missing required parameter: \"logId\"");
            }

            var apiPath = "/sites/{siteId}/logs/{logId}"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{logId}", Client.EncodePath(logId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Execution Convert(Dictionary<string, object> it)
            {
                return Models.Execution.From(map: it);
            }

            return _client.Call<Models.Execution>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a site log by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> DeleteLog(string siteId, string logId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (logId == "")
            {
                throw new AppwriteException("Missing required parameter: \"logId\"");
            }

            var apiPath = "/sites/{siteId}/logs/{logId}"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{logId}", Client.EncodePath(logId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Get a list of all variables of a specific site.
        /// </para>
        /// </summary>
        public Task<Models.VariableList> ListVariables(string siteId, List<string>? queries = null, bool? total = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/variables"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.VariableList Convert(Dictionary<string, object> it)
            {
                return Models.VariableList.From(map: it);
            }

            return _client.Call<Models.VariableList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new site variable. These variables can be accessed during build
        /// and runtime (server-side rendering) as environment variables.
        /// </para>
        /// </summary>
        public Task<Models.Variable> CreateVariable(string siteId, string variableId, string key, string @value, bool? secret = null, string? description = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            var apiPath = "/sites/{siteId}/variables"
                .Replace("{siteId}", Client.EncodePath(siteId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "variableId", variableId },
                { "key", key },
                { "value", @value },
                { "secret", secret },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Variable Convert(Dictionary<string, object> it)
            {
                return Models.Variable.From(map: it);
            }

            return _client.Call<Models.Variable>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a variable by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Variable> GetVariable(string siteId, string variableId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (variableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"variableId\"");
            }

            var apiPath = "/sites/{siteId}/variables/{variableId}"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{variableId}", Client.EncodePath(variableId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Variable Convert(Dictionary<string, object> it)
            {
                return Models.Variable.From(map: it);
            }

            return _client.Call<Models.Variable>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update variable by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Variable> UpdateVariable(string siteId, string variableId, string? key = null, string? @value = null, bool? secret = null, string? description = null)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (variableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"variableId\"");
            }

            var apiPath = "/sites/{siteId}/variables/{variableId}"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{variableId}", Client.EncodePath(variableId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "value", @value },
                { "secret", secret },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Variable Convert(Dictionary<string, object> it)
            {
                return Models.Variable.From(map: it);
            }

            return _client.Call<Models.Variable>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a variable by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> DeleteVariable(string siteId, string variableId)
        {
            if (siteId == "")
            {
                throw new AppwriteException("Missing required parameter: \"siteId\"");
            }

            if (variableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"variableId\"");
            }

            var apiPath = "/sites/{siteId}/variables/{variableId}"
                .Replace("{siteId}", Client.EncodePath(siteId))
                .Replace("{variableId}", Client.EncodePath(variableId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

    }
}
