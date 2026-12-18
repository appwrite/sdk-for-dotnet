using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Proxy : Service
    {
        public Proxy(Client client) : base(client)
        {
        }

        /// <para>
        /// Create a new CDN cache invalidation for a domain. Executes a hard purge of
        /// cached content.
        /// 
        /// Depending on type, the invalidation purges a single cache tag, a single URL
        /// path, or all cached content for the domain.
        /// 
        /// Domains that route to a function do not support cache invalidation.
        /// </para>
        /// </summary>
        public Task<Models.ProxyInvalidation> CreateInvalidation(string domain, Appwrite.Enums.InvalidationType type, string? reference = null)
        {
            var apiPath = "/proxy/invalidations";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "domain", domain },
                { "type", type?.Value },
                { "reference", reference }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyInvalidation Convert(Dictionary<string, object> it)
            {
                return Models.ProxyInvalidation.From(map: it);
            }

            return _client.Call<Models.ProxyInvalidation>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all the proxy rules. You can use the query params to filter
        /// your results.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRuleList> ListRules(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/proxy/rules";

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


            static Models.ProxyRuleList Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRuleList.From(map: it);
            }

            return _client.Call<Models.ProxyRuleList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new proxy rule for serving Appwrite's API on custom domain.
        /// 
        /// Rule ID is automatically generated as MD5 hash of a rule domain for
        /// performance purposes.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> CreateAPIRule(string domain)
        {
            var apiPath = "/proxy/rules/api";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "domain", domain }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new proxy rule for executing Appwrite Function on custom domain.
        /// 
        /// Rule ID is automatically generated as MD5 hash of a rule domain for
        /// performance purposes.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> CreateFunctionRule(string domain, string functionId, string? branch = null)
        {
            var apiPath = "/proxy/rules/function";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "domain", domain },
                { "functionId", functionId },
                { "branch", branch }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new proxy rule for to redirect from custom domain to another
        /// domain.
        /// 
        /// Rule ID is automatically generated as MD5 hash of a rule domain for
        /// performance purposes.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> CreateRedirectRule(string domain, string url, Appwrite.Enums.StatusCode statusCode, string resourceId, Appwrite.Enums.ProxyResourceType resourceType)
        {
            var apiPath = "/proxy/rules/redirect";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "domain", domain },
                { "url", url },
                { "statusCode", statusCode?.Value },
                { "resourceId", resourceId },
                { "resourceType", resourceType?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new proxy rule for serving Appwrite Site on custom domain.
        /// 
        /// Rule ID is automatically generated as MD5 hash of a rule domain for
        /// performance purposes.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> CreateSiteRule(string domain, string siteId, string? branch = null)
        {
            var apiPath = "/proxy/rules/site";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "domain", domain },
                { "siteId", siteId },
                { "branch", branch }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an SMTP ingress rule that asynchronously executes an Appwrite
        /// Function for incoming email.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> CreateSMTPRule(string domain, string functionId, string? branch = null)
        {
            var apiPath = "/proxy/rules/smtp";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "domain", domain },
                { "functionId", functionId },
                { "branch", branch }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a proxy rule by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> GetRule(string ruleId)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/proxy/rules/{ruleId}"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a proxy rule by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> DeleteRule(string ruleId)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/proxy/rules/{ruleId}"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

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
        /// Update the function and VCS branch a function proxy rule executes. The rule
        /// domain cannot be changed.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> UpdateFunctionRule(string ruleId, string functionId, string? branch = null)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/proxy/rules/{ruleId}/function"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "functionId", functionId },
                { "branch", branch }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the target URL, status code and parent resource of a redirect proxy
        /// rule. The rule domain cannot be changed.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> UpdateRedirectRule(string ruleId, string url, Appwrite.Enums.StatusCode statusCode, string resourceId, Appwrite.Enums.ProxyResourceType resourceType)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/proxy/rules/{ruleId}/redirect"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "url", url },
                { "statusCode", statusCode?.Value },
                { "resourceId", resourceId },
                { "resourceType", resourceType?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the site and VCS branch a site proxy rule serves. The rule domain
        /// cannot be changed.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> UpdateSiteRule(string ruleId, string siteId, string? branch = null)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/proxy/rules/{ruleId}/site"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "siteId", siteId },
                { "branch", branch }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// If not succeeded yet, retry verification process of a proxy rule domain.
        /// This endpoint triggers domain verification by checking DNS records. If
        /// verification is successful, a TLS certificate will be automatically
        /// provisioned for the domain asynchronously in the background. A verified
        /// rule whose certificate renewal failed or is blocked, or whose certificate
        /// expired, is checked the same way, and its certificate renewed in the
        /// background.
        /// 
        /// A domain may also be assigned to a project with a TXT record at
        /// `_appwrite.<domain>` holding the project ID. The record is optional until
        /// another project tries to add the domain: from then on, an unverified rule
        /// verifies only once the record holds this project's ID, as listed in the
        /// rule's records. A domain assigned to another project never verifies here,
        /// and publishing the record lets this project claim a domain another one
        /// holds.
        /// </para>
        /// </summary>
        public Task<Models.ProxyRule> UpdateRuleStatus(string ruleId)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/proxy/rules/{ruleId}/status"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.ProxyRule Convert(Dictionary<string, object> it)
            {
                return Models.ProxyRule.From(map: it);
            }

            return _client.Call<Models.ProxyRule>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

    }
}
