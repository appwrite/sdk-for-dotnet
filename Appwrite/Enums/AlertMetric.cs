using System;

namespace Appwrite.Enums
{
    public class AlertMetric : IEnum
    {
        public string Value { get; private set; }

        public AlertMetric(string value)
        {
            Value = value;
        }

        public static AlertMetric NetworkRequests => new AlertMetric("network.requests");
        public static AlertMetric NetworkInbound => new AlertMetric("network.inbound");
        public static AlertMetric NetworkOutbound => new AlertMetric("network.outbound");
        public static AlertMetric NetworkBandwidth => new AlertMetric("network.bandwidth");
        public static AlertMetric Executions => new AlertMetric("executions");
        public static AlertMetric ExecutionsMbSeconds => new AlertMetric("executions.mbSeconds");
        public static AlertMetric FunctionsExecutions => new AlertMetric("functions.executions");
        public static AlertMetric SitesExecutions => new AlertMetric("sites.executions");
        public static AlertMetric ComputeMbSeconds => new AlertMetric("compute.mbSeconds");
        public static AlertMetric FunctionsMbSeconds => new AlertMetric("functions.mbSeconds");
        public static AlertMetric SitesMbSeconds => new AlertMetric("sites.mbSeconds");
        public static AlertMetric RealtimeConnections => new AlertMetric("realtime.connections");
        public static AlertMetric RealtimeMessagesSent => new AlertMetric("realtime.messages.sent");
        public static AlertMetric RealtimeBandwidth => new AlertMetric("realtime.bandwidth");
        public static AlertMetric WebhooksEventsSent => new AlertMetric("webhooks.events.sent");
        public static AlertMetric WebhooksEventsFailed => new AlertMetric("webhooks.events.failed");
        public static AlertMetric Webhooks => new AlertMetric("webhooks");
        public static AlertMetric UsersMau => new AlertMetric("users.mau");
        public static AlertMetric AuthMethodPhone => new AlertMetric("auth.method.phone");
        public static AlertMetric Users => new AlertMetric("users");
        public static AlertMetric DatabasesOperationsReads => new AlertMetric("databases.operations.reads");
        public static AlertMetric DatabasesOperationsWrites => new AlertMetric("databases.operations.writes");
        public static AlertMetric Collections => new AlertMetric("collections");
        public static AlertMetric Documents => new AlertMetric("documents");
        public static AlertMetric DatabasesStorage => new AlertMetric("databases.storage");
        public static AlertMetric Storage => new AlertMetric("storage");
        public static AlertMetric FilesStorage => new AlertMetric("files.storage");
        public static AlertMetric MessagesSent => new AlertMetric("messages.sent");
        public static AlertMetric MessagesSmsSent => new AlertMetric("messages.sms.sent");
        public static AlertMetric MessagesFailed => new AlertMetric("messages.failed");
        public static AlertMetric Topics => new AlertMetric("topics");
        public static AlertMetric AvatarsScreenshotsGenerated => new AlertMetric("avatars.screenshotsGenerated");
        public static AlertMetric RenditionsSuccess => new AlertMetric("renditions.success");
        public static AlertMetric RenditionsFailed => new AlertMetric("renditions.failed");
        public static AlertMetric VideosMbSeconds => new AlertMetric("videos.mbSeconds");
        public static AlertMetric Videos => new AlertMetric("videos");
        public static AlertMetric VideosStorage => new AlertMetric("videos.storage");
        public static AlertMetric DedicatedDatabasesCpu => new AlertMetric("dedicatedDatabases.cpu");
        public static AlertMetric DedicatedDatabasesMemory => new AlertMetric("dedicatedDatabases.memory");
        public static AlertMetric DedicatedDatabasesStorage => new AlertMetric("dedicatedDatabases.storage");
        public static AlertMetric DedicatedDatabasesConnections => new AlertMetric("dedicatedDatabases.connections");
        public static AlertMetric DedicatedDatabasesQps => new AlertMetric("dedicatedDatabases.qps");
        public static AlertMetric DedicatedDatabasesIopsRead => new AlertMetric("dedicatedDatabases.iopsRead");
        public static AlertMetric DedicatedDatabasesIopsWrite => new AlertMetric("dedicatedDatabases.iopsWrite");
        public static AlertMetric FilesImagesTransformed => new AlertMetric("files.imagesTransformed");
        public static AlertMetric AnalyticsEvents => new AlertMetric("analytics.events");
        public static AlertMetric AnalyticsPageviews => new AlertMetric("analytics.pageviews");
        public static AlertMetric SandboxesMbSeconds => new AlertMetric("sandboxes.mbSeconds");
        public static AlertMetric SandboxesCreated => new AlertMetric("sandboxes.created");
        public static AlertMetric Sandboxes => new AlertMetric("sandboxes");
        public static AlertMetric SandboxesStorage => new AlertMetric("sandboxes.storage");
        public static AlertMetric BillingBudgetUsed => new AlertMetric("billing.budgetUsed");
    }
}
