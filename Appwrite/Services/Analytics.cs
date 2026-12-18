using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Analytics : Service
    {
        public Analytics(Client client) : base(client)
        {
        }

        /// <para>
        /// List analytics properties for the current project.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsPropertyList> ListProperties(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/analytics/properties";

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


            static Models.AnalyticsPropertyList Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsPropertyList.From(map: it);
            }

            return _client.Call<Models.AnalyticsPropertyList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new analytics property to track a website or application.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsProperty> CreateProperty(string propertyId, string name, string? domain = null, bool? enabled = null, List<string>? allowedOrigins = null, bool? identifyUsers = null, Appwrite.Enums.AnalyticsPropertyType? type = null)
        {
            var apiPath = "/analytics/properties";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "propertyId", propertyId },
                { "name", name },
                { "domain", domain },
                { "enabled", enabled },
                { "allowedOrigins", allowedOrigins },
                { "identifyUsers", identifyUsers },
                { "type", type?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AnalyticsProperty Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsProperty.From(map: it);
            }

            return _client.Call<Models.AnalyticsProperty>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get an analytics property by ID.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsProperty> GetProperty(string propertyId)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.AnalyticsProperty Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsProperty.From(map: it);
            }

            return _client.Call<Models.AnalyticsProperty>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an analytics property. Only the attributes you pass are changed;
        /// omitted attributes keep their current value.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsProperty> UpdateProperty(string propertyId, string? name = null, string? domain = null, bool? enabled = null, List<string>? allowedOrigins = null, bool? identifyUsers = null, Appwrite.Enums.AnalyticsPropertyType? type = null)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "domain", domain },
                { "enabled", enabled },
                { "allowedOrigins", allowedOrigins },
                { "identifyUsers", identifyUsers },
                { "type", type?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AnalyticsProperty Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsProperty.From(map: it);
            }

            return _client.Call<Models.AnalyticsProperty>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete an analytics property along with every event and session collected
        /// for it. This cannot be undone.
        /// </para>
        /// </summary>
        public Task<object> DeleteProperty(string propertyId)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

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
        /// List the annotations of an analytics property. Filter on `date` to fetch
        /// the annotations inside a chart's time range.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsAnnotationList> ListAnnotations(string propertyId, List<string>? queries = null, bool? total = null)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/annotations"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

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


            static Models.AnalyticsAnnotationList Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsAnnotationList.From(map: it);
            }

            return _client.Call<Models.AnalyticsAnnotationList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an annotation that marks a point in time on an analytics property's
        /// charts.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsAnnotation> CreateAnnotation(string propertyId, string annotationId, string date, string content)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/annotations"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "annotationId", annotationId },
                { "date", date },
                { "content", content }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AnalyticsAnnotation Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsAnnotation.From(map: it);
            }

            return _client.Call<Models.AnalyticsAnnotation>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get an analytics annotation by ID.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsAnnotation> GetAnnotation(string propertyId, string annotationId)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            if (annotationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"annotationId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/annotations/{annotationId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId))
                .Replace("{annotationId}", Client.EncodePath(annotationId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.AnalyticsAnnotation Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsAnnotation.From(map: it);
            }

            return _client.Call<Models.AnalyticsAnnotation>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an analytics annotation. Only the attributes you pass are changed;
        /// omitted attributes keep their current value.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsAnnotation> UpdateAnnotation(string propertyId, string annotationId, string? date = null, string? content = null)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            if (annotationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"annotationId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/annotations/{annotationId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId))
                .Replace("{annotationId}", Client.EncodePath(annotationId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "date", date },
                { "content", content }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AnalyticsAnnotation Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsAnnotation.From(map: it);
            }

            return _client.Call<Models.AnalyticsAnnotation>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete an analytics annotation.
        /// </para>
        /// </summary>
        public Task<object> DeleteAnnotation(string propertyId, string annotationId)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            if (annotationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"annotationId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/annotations/{annotationId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId))
                .Replace("{annotationId}", Client.EncodePath(annotationId));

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
        /// Send a tracking event from a browser, native app, or server-side SDK.
        /// </para>
        /// </summary>
        public Task<object> CreateEvent(string propertyId, string name, string url, string? domain = null, string? referrer = null, long? screenWidth = null, string? sessionHash = null, long? scrollDepth = null, long? engagementTime = null, List<string>? props = null, string? userId = null, string? ip = null, string? userAgent = null, bool? interactive = null)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/events"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "url", url },
                { "domain", domain },
                { "referrer", referrer },
                { "screenWidth", screenWidth },
                { "sessionHash", sessionHash },
                { "scrollDepth", scrollDepth },
                { "engagementTime", engagementTime },
                { "props", props },
                { "userId", userId },
                { "ip", ip },
                { "userAgent", userAgent },
                { "interactive", interactive }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// List the goals of an analytics property.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsGoalList> ListGoals(string propertyId, List<string>? queries = null, string? search = null, bool? total = null)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/goals"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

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


            static Models.AnalyticsGoalList Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsGoalList.From(map: it);
            }

            return _client.Call<Models.AnalyticsGoalList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a goal on an analytics property. An `event` goal completes on a
        /// custom event name; a `page` goal completes on a view of a matching path,
        /// where `*` matches within one path segment and `**` across segments. Either
        /// can be narrowed with `props.<key>` queries.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsGoal> CreateGoal(string propertyId, string goalId, string name, Appwrite.Enums.AnalyticsGoalType type, string? eventName = null, string? pagePath = null, List<string>? queries = null)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/goals"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "goalId", goalId },
                { "name", name },
                { "type", type?.Value },
                { "eventName", eventName },
                { "pagePath", pagePath },
                { "queries", queries }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AnalyticsGoal Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsGoal.From(map: it);
            }

            return _client.Call<Models.AnalyticsGoal>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get an analytics goal by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsGoal> GetGoal(string propertyId, string goalId)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            if (goalId == "")
            {
                throw new AppwriteException("Missing required parameter: \"goalId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/goals/{goalId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId))
                .Replace("{goalId}", Client.EncodePath(goalId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.AnalyticsGoal Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsGoal.From(map: it);
            }

            return _client.Call<Models.AnalyticsGoal>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an analytics goal. Only the attributes you pass are changed; omitted
        /// attributes keep their current value. Switching `type` also needs the
        /// matching `eventName` or `pagePath`, and an empty value for the other.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsGoal> UpdateGoal(string propertyId, string goalId, string? name = null, Appwrite.Enums.AnalyticsGoalType? type = null, string? eventName = null, string? pagePath = null, List<string>? queries = null)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            if (goalId == "")
            {
                throw new AppwriteException("Missing required parameter: \"goalId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/goals/{goalId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId))
                .Replace("{goalId}", Client.EncodePath(goalId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "type", type?.Value },
                { "eventName", eventName },
                { "pagePath", pagePath },
                { "queries", queries }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AnalyticsGoal Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsGoal.From(map: it);
            }

            return _client.Call<Models.AnalyticsGoal>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete an analytics goal. Its conversions are computed at read time, so no
        /// event data is removed.
        /// </para>
        /// </summary>
        public Task<object> DeleteGoal(string propertyId, string goalId)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            if (goalId == "")
            {
                throw new AppwriteException("Missing required parameter: \"goalId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/goals/{goalId}"
                .Replace("{propertyId}", Client.EncodePath(propertyId))
                .Replace("{goalId}", Client.EncodePath(goalId));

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
        /// Read analytics metrics (visitors, sessions, pageviews, events, bounceRate,
        /// …) for a property over a date range.
        /// 
        /// **Three response shapes**, chosen by `dimensions[]` and `interval`:
        /// - Neither: one row aggregating the whole window, with `value` and `date`
        /// null. Only this shape carries `visits`, `bounceRate`, `visitDuration`,
        /// `viewsPerVisit`, `scrollDepth` and `engagementTime`.
        /// - `dimensions[]`: one row per dimension value, ranked by visitors, with
        /// `value` set and `date` null.
        /// - `interval`: one row per time bucket in chronological order, with `date`
        /// set and `value` null.
        /// 
        /// `pageviews` is carried by the flat aggregate and by `interval`, but not by
        /// a breakdown.
        /// 
        /// `userId` and `users` cover identified traffic only: events sent with an API
        /// key's `userId`, or from a signed-in session on a property with
        /// `identifyUsers` on. A `userId` breakdown leaves out anonymous events;
        /// returned values are the project's user IDs.
        /// 
        /// Custom event props: `dimensions[]=props` ranks the prop keys seen in the
        /// window, and adding `propKey` ranks the values of that one key. `queries[]`
        /// filters on a prop's value with the `props.<key>` attribute, e.g.
        /// `Query.equal("props.plan", ["pro"])`.
        /// 
        /// Breakdown rows read from events carry `firstSeen` and `lastSeen`, the first
        /// and last event time for that value in the window. For a mobile app,
        /// `dimensions[]=props` with `propKey=appVersion` lists its releases with when
        /// each was first seen, and `Query.equal("props.appVersion", ["1.2.0",
        /// "1.3.0"])` narrows a series or breakdown to those versions.
        /// 
        /// **Totals include bots** (crawlers, AI agents, monitors). For human traffic
        /// only, filter with `Query.equal("trafficType", ["human"])`; break down by
        /// `trafficType`, `botCategory` or `botName` to analyse the bots.
        /// 
        /// Goals: pass `goalId` to add `conversions`, `conversionEvents` and
        /// `conversionRate` to every row; `visitors` stays the row's full population.
        /// `dimensions[]=goal` returns one row per goal, with `value` the goal name,
        /// `visitors` its converters and `events` its completions. `goalId` is not
        /// available with the `entryPage` and `exitPage` breakdowns yet.
        /// 
        /// Combining `dimensions[]` with `interval` is not supported yet. `queries[]`
        /// filters the underlying events using standard Utopia query syntax.
        /// </para>
        /// </summary>
        public Task<Models.AnalyticsMetricList> ListMetrics(string propertyId, List<string>? queries = null, Appwrite.Enums.AnalyticsInterval? interval = null, List<Appwrite.Enums.AnalyticsDimension>? dimensions = null, string? propKey = null, string? goalId = null, string? dateRange = null, string? startAt = null, string? endAt = null, long? limit = null, bool? total = null)
        {
            if (propertyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"propertyId\"");
            }

            var apiPath = "/analytics/properties/{propertyId}/metrics"
                .Replace("{propertyId}", Client.EncodePath(propertyId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "interval", interval?.Value },
                { "dimensions", dimensions?.Select(e => e.Value).ToList() },
                { "propKey", propKey },
                { "goalId", goalId },
                { "dateRange", dateRange },
                { "startAt", startAt },
                { "endAt", endAt },
                { "limit", limit },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.AnalyticsMetricList Convert(Dictionary<string, object> it)
            {
                return Models.AnalyticsMetricList.From(map: it);
            }

            return _client.Call<Models.AnalyticsMetricList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

    }
}
