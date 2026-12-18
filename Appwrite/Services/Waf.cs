using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Waf : Service
    {
        public Waf(Client client) : base(client)
        {
        }

        /// <para>
        /// List WAF rules for the current project.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleList> ListRules(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/waf/rules";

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


            static Models.WafRuleList Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleList.From(map: it);
            }

            return _client.Call<Models.WafRuleList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a bypass WAF rule. Conditions can match request attributes including
        /// `ip` (plain IPs or CIDR blocks like `10.0.0.0/8`), `method`, `path`,
        /// `host`, `country`, `continent`, `headers.<name>`, `query.<key>`,
        /// `queryKeys`, `accept`, `acceptLanguage`, `cookie`, `userAgent`, `os`,
        /// `osVersion`, `browser`, and `browserVersion`. Conditions on `city` and
        /// `state` require the premium Geo DB addon.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleBypass> CreateBypassRule(string ruleId, string resourceType, string name, string? resourceId = null, string? description = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, object? schedule = null)
        {
            var apiPath = "/waf/rules/bypass";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "ruleId", ruleId },
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleBypass Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleBypass.From(map: it);
            }

            return _client.Call<Models.WafRuleBypass>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a bypass WAF rule. Conditions can match request attributes including
        /// `ip` (plain IPs or CIDR blocks like `10.0.0.0/8`), `method`, `path`,
        /// `host`, `country`, `continent`, `headers.<name>`, `query.<key>`,
        /// `queryKeys`, `accept`, `acceptLanguage`, `cookie`, `userAgent`, `os`,
        /// `osVersion`, `browser`, and `browserVersion`. Conditions on `city` and
        /// `state` require the premium Geo DB addon.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleBypass> UpdateBypassRule(string ruleId, string? resourceType = null, string? resourceId = null, string? name = null, string? description = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, object? schedule = null)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/waf/rules/bypass/{ruleId}"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleBypass Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleBypass.From(map: it);
            }

            return _client.Call<Models.WafRuleBypass>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a challenge WAF rule. Use `difficulty` (1 easiest to 5 hardest) to
        /// tune the client-side proof-of-work cost, and `ttl` to control how long, in
        /// seconds, a visitor stays cleared after passing the challenge before being
        /// challenged again. Set `challengeType` to `password` and pass `password` (8
        /// to 256 characters) to ask visitors for a password instead. On a password
        /// challenge, `attempts` (1 to 100) sets how many wrong passwords one visitor
        /// (per IP) may try before waiting, and `attemptsInterval` (60 to 86400) sets
        /// the window, in seconds, those attempts are counted over. They default to 10
        /// attempts per 300 seconds. Password challenges apply to sites and functions
        /// only, not the API. Only a hash of the password is stored, and responses
        /// never include it. Conditions can match request attributes including `ip`
        /// (plain IPs or CIDR blocks like `10.0.0.0/8`), `method`, `path`, `host`,
        /// `country`, `continent`, `headers.<name>`, `query.<key>`, `queryKeys`,
        /// `accept`, `acceptLanguage`, `cookie`, `userAgent`, `os`, `osVersion`,
        /// `browser`, and `browserVersion`. Conditions on `city` and `state` require
        /// the premium Geo DB addon.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleChallenge> CreateChallengeRule(string ruleId, string resourceType, string name, string? resourceId = null, string? description = null, string? challengeType = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, long? difficulty = null, long? ttl = null, string? password = null, long? attempts = null, long? attemptsInterval = null, object? schedule = null)
        {
            var apiPath = "/waf/rules/challenge";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "ruleId", ruleId },
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "challengeType", challengeType },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "difficulty", difficulty },
                { "ttl", ttl },
                { "password", password },
                { "attempts", attempts },
                { "attemptsInterval", attemptsInterval },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleChallenge Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleChallenge.From(map: it);
            }

            return _client.Call<Models.WafRuleChallenge>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a challenge WAF rule. Use `difficulty` (1 easiest to 5 hardest) to
        /// tune the client-side proof-of-work cost, and `ttl` to control how long, in
        /// seconds, a visitor stays cleared after passing the challenge before being
        /// challenged again. Set `challengeType` to `password` and pass `password` (8
        /// to 256 characters) to ask visitors for a password instead. On a password
        /// challenge, leave `password` out to keep the current one or send a new one
        /// to replace it. `attempts` (1 to 100) sets how many wrong passwords one
        /// visitor (per IP) may try before waiting, and `attemptsInterval` (60 to
        /// 86400) sets the window, in seconds, those attempts are counted over. Leave
        /// them out to keep the current values; a rule switched to `password` without
        /// them gets 10 attempts per 300 seconds. Password challenges apply to sites
        /// and functions only, not the API. Only a hash of the password is stored, and
        /// responses never include it. Conditions can match request attributes
        /// including `ip` (plain IPs or CIDR blocks like `10.0.0.0/8`), `method`,
        /// `path`, `host`, `country`, `continent`, `headers.<name>`, `query.<key>`,
        /// `queryKeys`, `accept`, `acceptLanguage`, `cookie`, `userAgent`, `os`,
        /// `osVersion`, `browser`, and `browserVersion`. Conditions on `city` and
        /// `state` require the premium Geo DB addon.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleChallenge> UpdateChallengeRule(string ruleId, string? resourceType = null, string? resourceId = null, string? name = null, string? description = null, string? challengeType = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, long? difficulty = null, long? ttl = null, string? password = null, long? attempts = null, long? attemptsInterval = null, object? schedule = null)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/waf/rules/challenge/{ruleId}"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "challengeType", challengeType },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "difficulty", difficulty },
                { "ttl", ttl },
                { "password", password },
                { "attempts", attempts },
                { "attemptsInterval", attemptsInterval },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleChallenge Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleChallenge.From(map: it);
            }

            return _client.Call<Models.WafRuleChallenge>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a deny WAF rule. Conditions can match request attributes including
        /// `ip` (plain IPs or CIDR blocks like `10.0.0.0/8`), `method`, `path`,
        /// `host`, `country`, `continent`, `headers.<name>`, `query.<key>`,
        /// `queryKeys`, `accept`, `acceptLanguage`, `cookie`, `userAgent`, `os`,
        /// `osVersion`, `browser`, and `browserVersion`. Conditions on `city` and
        /// `state` require the premium Geo DB addon. `sessionAge` and `mfaAge` hold
        /// the seconds since the request's session was created and since its last MFA
        /// challenge. Both are null for requests without a session, such as guests and
        /// API keys, while a request authenticated with the `x-appwrite-jwt` header
        /// carries the age of the session its token is bound to; on `functions` rules
        /// the session comes from the `x-appwrite-user-jwt` header, and `mfaAge` is
        /// null when the session never completed MFA. A deny matching on `mfaAge`
        /// returns `user_challenge_required` and one matching on `sessionAge` returns
        /// `user_reauthentication_required`, both with status 401, so the user can
        /// sign in again and retry. To also deny requests without a session, combine
        /// `isNull` and `greaterThan` in an `or` condition.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleDeny> CreateDenyRule(string ruleId, string resourceType, string name, string? resourceId = null, string? description = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, object? schedule = null)
        {
            var apiPath = "/waf/rules/deny";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "ruleId", ruleId },
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleDeny Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleDeny.From(map: it);
            }

            return _client.Call<Models.WafRuleDeny>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a deny WAF rule. Conditions can match request attributes including
        /// `ip` (plain IPs or CIDR blocks like `10.0.0.0/8`), `method`, `path`,
        /// `host`, `country`, `continent`, `headers.<name>`, `query.<key>`,
        /// `queryKeys`, `accept`, `acceptLanguage`, `cookie`, `userAgent`, `os`,
        /// `osVersion`, `browser`, and `browserVersion`. Conditions on `city` and
        /// `state` require the premium Geo DB addon. `sessionAge` and `mfaAge` hold
        /// the seconds since the request's session was created and since its last MFA
        /// challenge. Both are null for requests without a session, such as guests and
        /// API keys, while a request authenticated with the `x-appwrite-jwt` header
        /// carries the age of the session its token is bound to; on `functions` rules
        /// the session comes from the `x-appwrite-user-jwt` header, and `mfaAge` is
        /// null when the session never completed MFA. A deny matching on `mfaAge`
        /// returns `user_challenge_required` and one matching on `sessionAge` returns
        /// `user_reauthentication_required`, both with status 401, so the user can
        /// sign in again and retry. To also deny requests without a session, combine
        /// `isNull` and `greaterThan` in an `or` condition.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleDeny> UpdateDenyRule(string ruleId, string? resourceType = null, string? resourceId = null, string? name = null, string? description = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, object? schedule = null)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/waf/rules/deny/{ruleId}"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleDeny Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleDeny.From(map: it);
            }

            return _client.Call<Models.WafRuleDeny>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a rate limit WAF rule. Use `key` to choose the counter: `ip` limits
        /// per client IP, while `userId` limits per authenticated user (requests
        /// without an authenticated user skip `userId` rules). Conditions can match
        /// request attributes including `ip` (plain IPs or CIDR blocks like
        /// `10.0.0.0/8`), `method`, `path`, `host`, `country`, `continent`,
        /// `headers.<name>`, `query.<key>`, `queryKeys`, `accept`, `acceptLanguage`,
        /// `cookie`, `userAgent`, `os`, `osVersion`, `browser`, and `browserVersion`.
        /// Conditions on `city` and `state` require the premium Geo DB addon.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleRateLimit> CreateRateLimitRule(string ruleId, string resourceType, string name, long limit, long interval, string? resourceId = null, string? description = null, string? key = null, string? strategy = null, long? maxBucketSize = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, object? schedule = null)
        {
            var apiPath = "/waf/rules/rate-limit";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "ruleId", ruleId },
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "limit", limit },
                { "interval", interval },
                { "key", key },
                { "strategy", strategy },
                { "maxBucketSize", maxBucketSize },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleRateLimit Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleRateLimit.From(map: it);
            }

            return _client.Call<Models.WafRuleRateLimit>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a rate limit WAF rule. Use `key` to choose the counter: `ip` limits
        /// per client IP, while `userId` limits per authenticated user (requests
        /// without an authenticated user skip `userId` rules). Conditions can match
        /// request attributes including `ip` (plain IPs or CIDR blocks like
        /// `10.0.0.0/8`), `method`, `path`, `host`, `country`, `continent`,
        /// `headers.<name>`, `query.<key>`, `queryKeys`, `accept`, `acceptLanguage`,
        /// `cookie`, `userAgent`, `os`, `osVersion`, `browser`, and `browserVersion`.
        /// Conditions on `city` and `state` require the premium Geo DB addon.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleRateLimit> UpdateRateLimitRule(string ruleId, string? resourceType = null, string? resourceId = null, string? name = null, string? description = null, long? limit = null, long? interval = null, string? key = null, long? maxBucketSize = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, object? schedule = null)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/waf/rules/rate-limit/{ruleId}"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "limit", limit },
                { "interval", interval },
                { "key", key },
                { "maxBucketSize", maxBucketSize },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleRateLimit Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleRateLimit.From(map: it);
            }

            return _client.Call<Models.WafRuleRateLimit>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a redirect WAF rule. Conditions can match request attributes
        /// including `ip` (plain IPs or CIDR blocks like `10.0.0.0/8`), `method`,
        /// `path`, `host`, `country`, `continent`, `headers.<name>`, `query.<key>`,
        /// `queryKeys`, `accept`, `acceptLanguage`, `cookie`, `userAgent`, `os`,
        /// `osVersion`, `browser`, and `browserVersion`. Conditions on `city` and
        /// `state` require the premium Geo DB addon.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleRedirect> CreateRedirectRule(string ruleId, string resourceType, string name, string location, long statusCode, string? resourceId = null, string? description = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, object? schedule = null)
        {
            var apiPath = "/waf/rules/redirect";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "ruleId", ruleId },
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "location", location },
                { "statusCode", statusCode },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleRedirect Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleRedirect.From(map: it);
            }

            return _client.Call<Models.WafRuleRedirect>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a redirect WAF rule. Conditions can match request attributes
        /// including `ip` (plain IPs or CIDR blocks like `10.0.0.0/8`), `method`,
        /// `path`, `host`, `country`, `continent`, `headers.<name>`, `query.<key>`,
        /// `queryKeys`, `accept`, `acceptLanguage`, `cookie`, `userAgent`, `os`,
        /// `osVersion`, `browser`, and `browserVersion`. Conditions on `city` and
        /// `state` require the premium Geo DB addon.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.WafRuleRedirect> UpdateRedirectRule(string ruleId, string? resourceType = null, string? resourceId = null, string? name = null, string? description = null, string? location = null, long? statusCode = null, long? priority = null, bool? enabled = null, List<string>? conditions = null, object? schedule = null)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/waf/rules/redirect/{ruleId}"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "resourceType", resourceType },
                { "resourceId", resourceId },
                { "name", name },
                { "description", description },
                { "location", location },
                { "statusCode", statusCode },
                { "priority", priority },
                { "enabled", enabled },
                { "conditions", conditions },
                { "schedule", schedule }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.WafRuleRedirect Convert(Dictionary<string, object> it)
            {
                return Models.WafRuleRedirect.From(map: it);
            }

            return _client.Call<Models.WafRuleRedirect>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a WAF rule by its ID.
        /// 
        /// </para>
        /// </summary>
        public Task<object> GetRule(string ruleId)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/waf/rules/{ruleId}"
                .Replace("{ruleId}", Client.EncodePath(ruleId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static object Convert(Dictionary<string, object> it)
            {
                if (it.TryGetValue("action", out var actionValue1) && actionValue1?.ToString() == "bypass")
                {
                    return Appwrite.Models.WafRuleBypass.From(map: it);
                }
                if (it.TryGetValue("action", out var actionValue2) && actionValue2?.ToString() == "deny")
                {
                    return Appwrite.Models.WafRuleDeny.From(map: it);
                }
                if (it.TryGetValue("action", out var actionValue3) && actionValue3?.ToString() == "challenge")
                {
                    return Appwrite.Models.WafRuleChallenge.From(map: it);
                }
                if (it.TryGetValue("action", out var actionValue4) && actionValue4?.ToString() == "rateLimit")
                {
                    return Appwrite.Models.WafRuleRateLimit.From(map: it);
                }
                if (it.TryGetValue("action", out var actionValue5) && actionValue5?.ToString() == "redirect")
                {
                    return Appwrite.Models.WafRuleRedirect.From(map: it);
                }
                throw new System.Exception("Unable to match response to any expected response model");
            }

            return _client.Call<object>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a WAF rule.
        /// 
        /// </para>
        /// </summary>
        public Task<object> DeleteRule(string ruleId)
        {
            if (ruleId == "")
            {
                throw new AppwriteException("Missing required parameter: \"ruleId\"");
            }

            var apiPath = "/waf/rules/{ruleId}"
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

    }
}
