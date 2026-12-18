using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Messaging : Service
    {
        public Messaging(Client client) : base(client)
        {
        }

        /// <para>
        /// Get a list of all messages from the current Appwrite project.
        /// </para>
        /// </summary>
        public Task<Models.MessageList> ListMessages(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/messaging/messages";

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


            static Models.MessageList Convert(Dictionary<string, object> it)
            {
                return Models.MessageList.From(map: it);
            }

            return _client.Call<Models.MessageList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new email message.
        /// </para>
        /// </summary>
        public Task<Models.Message> CreateEmail(string messageId, string subject, string content, List<string>? topics = null, List<string>? users = null, List<string>? targets = null, List<string>? cc = null, List<string>? bcc = null, List<string>? attachments = null, bool? draft = null, bool? html = null, string? scheduledAt = null, string? replyToEmail = null, string? replyToName = null, List<string>? emails = null)
        {
            var apiPath = "/messaging/messages/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "messageId", messageId },
                { "subject", subject },
                { "content", content },
                { "topics", topics },
                { "users", users },
                { "targets", targets },
                { "cc", cc },
                { "bcc", bcc },
                { "attachments", attachments },
                { "draft", draft },
                { "html", html },
                { "scheduledAt", scheduledAt },
                { "replyToEmail", replyToEmail },
                { "replyToName", replyToName },
                { "emails", emails }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an email message by its unique ID. This endpoint only works on
        /// messages that are in draft status. Messages that are already processing,
        /// sent, or failed cannot be updated.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Message> UpdateEmail(string messageId, List<string>? topics = null, List<string>? users = null, List<string>? targets = null, string? subject = null, string? content = null, bool? draft = null, bool? html = null, List<string>? cc = null, List<string>? bcc = null, string? scheduledAt = null, List<string>? attachments = null, string? replyToEmail = null, string? replyToName = null, List<string>? emails = null)
        {
            if (messageId == "")
            {
                throw new AppwriteException("Missing required parameter: \"messageId\"");
            }

            var apiPath = "/messaging/messages/email/{messageId}"
                .Replace("{messageId}", Client.EncodePath(messageId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "topics", topics },
                { "users", users },
                { "targets", targets },
                { "subject", subject },
                { "content", content },
                { "draft", draft },
                { "html", html },
                { "cc", cc },
                { "bcc", bcc },
                { "scheduledAt", scheduledAt },
                { "attachments", attachments },
                { "replyToEmail", replyToEmail },
                { "replyToName", replyToName },
                { "emails", emails }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new push notification.
        /// </para>
        /// </summary>
        public Task<Models.Message> CreatePush(string messageId, string? title = null, string? body = null, List<string>? topics = null, List<string>? users = null, List<string>? targets = null, object? data = null, string? action = null, string? image = null, string? icon = null, string? sound = null, string? color = null, string? tag = null, long? badge = null, bool? draft = null, string? scheduledAt = null, bool? contentAvailable = null, bool? critical = null, Appwrite.Enums.MessagePriority? priority = null, string? channelId = null, bool? mutableContent = null)
        {
            var apiPath = "/messaging/messages/push";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "messageId", messageId },
                { "title", title },
                { "body", body },
                { "topics", topics },
                { "users", users },
                { "targets", targets },
                { "data", data },
                { "action", action },
                { "image", image },
                { "icon", icon },
                { "sound", sound },
                { "color", color },
                { "tag", tag },
                { "badge", badge },
                { "draft", draft },
                { "scheduledAt", scheduledAt },
                { "contentAvailable", contentAvailable },
                { "critical", critical },
                { "priority", priority?.Value },
                { "channelId", channelId },
                { "mutableContent", mutableContent }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a push notification by its unique ID. This endpoint only works on
        /// messages that are in draft status. Messages that are already processing,
        /// sent, or failed cannot be updated.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Message> UpdatePush(string messageId, List<string>? topics = null, List<string>? users = null, List<string>? targets = null, string? title = null, string? body = null, object? data = null, string? action = null, string? image = null, string? icon = null, string? sound = null, string? color = null, string? tag = null, long? badge = null, bool? draft = null, string? scheduledAt = null, bool? contentAvailable = null, bool? critical = null, Appwrite.Enums.MessagePriority? priority = null, string? channelId = null, bool? mutableContent = null)
        {
            if (messageId == "")
            {
                throw new AppwriteException("Missing required parameter: \"messageId\"");
            }

            var apiPath = "/messaging/messages/push/{messageId}"
                .Replace("{messageId}", Client.EncodePath(messageId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "topics", topics },
                { "users", users },
                { "targets", targets },
                { "title", title },
                { "body", body },
                { "data", data },
                { "action", action },
                { "image", image },
                { "icon", icon },
                { "sound", sound },
                { "color", color },
                { "tag", tag },
                { "badge", badge },
                { "draft", draft },
                { "scheduledAt", scheduledAt },
                { "contentAvailable", contentAvailable },
                { "critical", critical },
                { "priority", priority?.Value },
                { "channelId", channelId },
                { "mutableContent", mutableContent }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new SMS message.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Messaging.createSMS` instead.")]
        public Task<Models.Message> CreateSms(string messageId, string content, List<string>? topics = null, List<string>? users = null, List<string>? targets = null, bool? draft = null, string? scheduledAt = null)
        {
            var apiPath = "/messaging/messages/sms";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "messageId", messageId },
                { "content", content },
                { "topics", topics },
                { "users", users },
                { "targets", targets },
                { "draft", draft },
                { "scheduledAt", scheduledAt }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new SMS message.
        /// </para>
        /// </summary>
        public Task<Models.Message> CreateSMS(string messageId, string content, List<string>? topics = null, List<string>? users = null, List<string>? targets = null, bool? draft = null, string? scheduledAt = null)
        {
            var apiPath = "/messaging/messages/sms";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "messageId", messageId },
                { "content", content },
                { "topics", topics },
                { "users", users },
                { "targets", targets },
                { "draft", draft },
                { "scheduledAt", scheduledAt }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an SMS message by its unique ID. This endpoint only works on
        /// messages that are in draft status. Messages that are already processing,
        /// sent, or failed cannot be updated.
        /// 
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Messaging.updateSMS` instead.")]
        public Task<Models.Message> UpdateSms(string messageId, List<string>? topics = null, List<string>? users = null, List<string>? targets = null, string? content = null, bool? draft = null, string? scheduledAt = null)
        {
            if (messageId == "")
            {
                throw new AppwriteException("Missing required parameter: \"messageId\"");
            }

            var apiPath = "/messaging/messages/sms/{messageId}"
                .Replace("{messageId}", Client.EncodePath(messageId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "topics", topics },
                { "users", users },
                { "targets", targets },
                { "content", content },
                { "draft", draft },
                { "scheduledAt", scheduledAt }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an SMS message by its unique ID. This endpoint only works on
        /// messages that are in draft status. Messages that are already processing,
        /// sent, or failed cannot be updated.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Message> UpdateSMS(string messageId, List<string>? topics = null, List<string>? users = null, List<string>? targets = null, string? content = null, bool? draft = null, string? scheduledAt = null)
        {
            if (messageId == "")
            {
                throw new AppwriteException("Missing required parameter: \"messageId\"");
            }

            var apiPath = "/messaging/messages/sms/{messageId}"
                .Replace("{messageId}", Client.EncodePath(messageId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "topics", topics },
                { "users", users },
                { "targets", targets },
                { "content", content },
                { "draft", draft },
                { "scheduledAt", scheduledAt }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a message by its unique ID.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Message> GetMessage(string messageId)
        {
            if (messageId == "")
            {
                throw new AppwriteException("Missing required parameter: \"messageId\"");
            }

            var apiPath = "/messaging/messages/{messageId}"
                .Replace("{messageId}", Client.EncodePath(messageId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Message Convert(Dictionary<string, object> it)
            {
                return Models.Message.From(map: it);
            }

            return _client.Call<Models.Message>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a message. If the message is not a draft or scheduled, but has been
        /// sent, this will not recall the message.
        /// </para>
        /// </summary>
        public Task<object> Delete(string messageId)
        {
            if (messageId == "")
            {
                throw new AppwriteException("Missing required parameter: \"messageId\"");
            }

            var apiPath = "/messaging/messages/{messageId}"
                .Replace("{messageId}", Client.EncodePath(messageId));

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
        /// Get a list of the targets associated with a message.
        /// </para>
        /// </summary>
        public Task<Models.TargetList> ListTargets(string messageId, List<string>? queries = null, bool? total = null)
        {
            if (messageId == "")
            {
                throw new AppwriteException("Missing required parameter: \"messageId\"");
            }

            var apiPath = "/messaging/messages/{messageId}/targets"
                .Replace("{messageId}", Client.EncodePath(messageId));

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


            static Models.TargetList Convert(Dictionary<string, object> it)
            {
                return Models.TargetList.From(map: it);
            }

            return _client.Call<Models.TargetList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all providers from the current Appwrite project.
        /// </para>
        /// </summary>
        public Task<Models.ProviderList> ListProviders(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/messaging/providers";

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


            static Models.ProviderList Convert(Dictionary<string, object> it)
            {
                return Models.ProviderList.From(map: it);
            }

            return _client.Call<Models.ProviderList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Apple Push Notification service provider.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Messaging.createAPNSProvider` instead.")]
        public Task<Models.Provider> CreateApnsProvider(string providerId, string name, string? authKey = null, string? authKeyId = null, string? teamId = null, string? bundleId = null, bool? sandbox = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/apns";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "authKey", authKey },
                { "authKeyId", authKeyId },
                { "teamId", teamId },
                { "bundleId", bundleId },
                { "sandbox", sandbox },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Apple Push Notification service provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateAPNSProvider(string providerId, string name, string? authKey = null, string? authKeyId = null, string? teamId = null, string? bundleId = null, bool? sandbox = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/apns";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "authKey", authKey },
                { "authKeyId", authKeyId },
                { "teamId", teamId },
                { "bundleId", bundleId },
                { "sandbox", sandbox },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Apple Push Notification service provider by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Messaging.updateAPNSProvider` instead.")]
        public Task<Models.Provider> UpdateApnsProvider(string providerId, string? name = null, bool? enabled = null, string? authKey = null, string? authKeyId = null, string? teamId = null, string? bundleId = null, bool? sandbox = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/apns/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "authKey", authKey },
                { "authKeyId", authKeyId },
                { "teamId", teamId },
                { "bundleId", bundleId },
                { "sandbox", sandbox }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Apple Push Notification service provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateAPNSProvider(string providerId, string? name = null, bool? enabled = null, string? authKey = null, string? authKeyId = null, string? teamId = null, string? bundleId = null, bool? sandbox = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/apns/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "authKey", authKey },
                { "authKeyId", authKeyId },
                { "teamId", teamId },
                { "bundleId", bundleId },
                { "sandbox", sandbox }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Appwrite push provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateAppwriteProvider(string providerId, string name, bool? enabled = null, long? qos = null, long? expiry = null)
        {
            var apiPath = "/messaging/providers/appwrite";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "enabled", enabled },
                { "qos", qos },
                { "expiry", expiry }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an Appwrite push provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateAppwriteProvider(string providerId, string? name = null, bool? enabled = null, long? qos = null, long? expiry = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/appwrite/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "qos", qos },
                { "expiry", expiry }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Bird email provider. It sends email through Bird's email API
        /// with a workspace API key that holds the `emails:write` scope.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateBirdEmailProvider(string providerId, string name, string? apiKey = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/bird-email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "apiKey", apiKey },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Bird email provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateBirdEmailProvider(string providerId, string? name = null, bool? enabled = null, string? apiKey = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/bird-email/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "apiKey", apiKey },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Bird SMS provider. It sends SMS through Bird with a workspace
        /// API key that holds the `sms:write` scope.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateBirdSMSProvider(string providerId, string name, string? @from = null, string? apiKey = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/bird-sms";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "from", @from },
                { "apiKey", apiKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Bird SMS provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateBirdSMSProvider(string providerId, string? name = null, bool? enabled = null, string? apiKey = null, string? @from = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/bird-sms/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "apiKey", apiKey },
                { "from", @from }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Firebase Cloud Messaging provider.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Messaging.createFCMProvider` instead.")]
        public Task<Models.Provider> CreateFcmProvider(string providerId, string name, object? serviceAccountJSON = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/fcm";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "serviceAccountJSON", serviceAccountJSON },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Firebase Cloud Messaging provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateFCMProvider(string providerId, string name, object? serviceAccountJSON = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/fcm";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "serviceAccountJSON", serviceAccountJSON },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Firebase Cloud Messaging provider by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Messaging.updateFCMProvider` instead.")]
        public Task<Models.Provider> UpdateFcmProvider(string providerId, string? name = null, bool? enabled = null, object? serviceAccountJSON = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/fcm/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "serviceAccountJSON", serviceAccountJSON }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Firebase Cloud Messaging provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateFCMProvider(string providerId, string? name = null, bool? enabled = null, object? serviceAccountJSON = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/fcm/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "serviceAccountJSON", serviceAccountJSON }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Mailgun provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateMailgunProvider(string providerId, string name, string? apiKey = null, string? domain = null, bool? isEuRegion = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/mailgun";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "apiKey", apiKey },
                { "domain", domain },
                { "isEuRegion", isEuRegion },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Mailgun provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateMailgunProvider(string providerId, string? name = null, string? apiKey = null, string? domain = null, bool? isEuRegion = null, bool? enabled = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/mailgun/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "apiKey", apiKey },
                { "domain", domain },
                { "isEuRegion", isEuRegion },
                { "enabled", enabled },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new MSG91 provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateMsg91Provider(string providerId, string name, string? templateId = null, string? senderId = null, string? authKey = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/msg91";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "templateId", templateId },
                { "senderId", senderId },
                { "authKey", authKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a MSG91 provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateMsg91Provider(string providerId, string? name = null, bool? enabled = null, string? templateId = null, string? senderId = null, string? authKey = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/msg91/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "templateId", templateId },
                { "senderId", senderId },
                { "authKey", authKey }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Resend provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateResendProvider(string providerId, string name, string? apiKey = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/resend";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "apiKey", apiKey },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Resend provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateResendProvider(string providerId, string? name = null, bool? enabled = null, string? apiKey = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/resend/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "apiKey", apiKey },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Sendgrid provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateSendgridProvider(string providerId, string name, string? apiKey = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/sendgrid";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "apiKey", apiKey },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Sendgrid provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateSendgridProvider(string providerId, string? name = null, bool? enabled = null, string? apiKey = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/sendgrid/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "apiKey", apiKey },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Amazon SES provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateSesProvider(string providerId, string name, string? accessKey = null, string? secretKey = null, string? region = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/ses";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "accessKey", accessKey },
                { "secretKey", secretKey },
                { "region", region },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an Amazon SES provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateSesProvider(string providerId, string? name = null, bool? enabled = null, string? accessKey = null, string? secretKey = null, string? region = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/ses/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "accessKey", accessKey },
                { "secretKey", secretKey },
                { "region", region },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new SMTP provider.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Messaging.createSMTPProvider` instead.")]
        public Task<Models.Provider> CreateSmtpProvider(string providerId, string name, string host, long? port = null, string? username = null, string? password = null, Appwrite.Enums.SmtpEncryption? encryption = null, bool? autoTLS = null, string? mailer = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/smtp";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "host", host },
                { "port", port },
                { "username", username },
                { "password", password },
                { "encryption", encryption?.Value },
                { "autoTLS", autoTLS },
                { "mailer", mailer },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new SMTP provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateSMTPProvider(string providerId, string name, string host, long? port = null, string? username = null, string? password = null, Appwrite.Enums.SmtpEncryption? encryption = null, bool? autoTLS = null, string? mailer = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/smtp";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "host", host },
                { "port", port },
                { "username", username },
                { "password", password },
                { "encryption", encryption?.Value },
                { "autoTLS", autoTLS },
                { "mailer", mailer },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a SMTP provider by its unique ID.
        /// </para>
        /// </summary>
        [Obsolete("This API has been deprecated since 1.8.0. Please use `Messaging.updateSMTPProvider` instead.")]
        public Task<Models.Provider> UpdateSmtpProvider(string providerId, string? name = null, string? host = null, long? port = null, string? username = null, string? password = null, Appwrite.Enums.SmtpEncryption? encryption = null, bool? autoTLS = null, string? mailer = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/smtp/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "host", host },
                { "port", port },
                { "username", username },
                { "password", password },
                { "encryption", encryption?.Value },
                { "autoTLS", autoTLS },
                { "mailer", mailer },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a SMTP provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateSMTPProvider(string providerId, string? name = null, string? host = null, long? port = null, string? username = null, string? password = null, Appwrite.Enums.SmtpEncryption? encryption = null, bool? autoTLS = null, string? mailer = null, string? fromName = null, string? fromEmail = null, string? replyToName = null, string? replyToEmail = null, bool? enabled = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/smtp/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "host", host },
                { "port", port },
                { "username", username },
                { "password", password },
                { "encryption", encryption?.Value },
                { "autoTLS", autoTLS },
                { "mailer", mailer },
                { "fromName", fromName },
                { "fromEmail", fromEmail },
                { "replyToName", replyToName },
                { "replyToEmail", replyToEmail },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Telesign provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateTelesignProvider(string providerId, string name, string? @from = null, string? customerId = null, string? apiKey = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/telesign";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "from", @from },
                { "customerId", customerId },
                { "apiKey", apiKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Telesign provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateTelesignProvider(string providerId, string? name = null, bool? enabled = null, string? customerId = null, string? apiKey = null, string? @from = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/telesign/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "customerId", customerId },
                { "apiKey", apiKey },
                { "from", @from }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Telnyx provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateTelnyxProvider(string providerId, string name, string? @from = null, string? apiKey = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/telnyx";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "from", @from },
                { "apiKey", apiKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the Telnyx provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateTelnyxProvider(string providerId, string? name = null, bool? enabled = null, string? apiKey = null, string? @from = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/telnyx/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "apiKey", apiKey },
                { "from", @from }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Textmagic provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateTextmagicProvider(string providerId, string name, string? @from = null, string? username = null, string? apiKey = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/textmagic";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "from", @from },
                { "username", username },
                { "apiKey", apiKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Textmagic provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateTextmagicProvider(string providerId, string? name = null, bool? enabled = null, string? username = null, string? apiKey = null, string? @from = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/textmagic/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "username", username },
                { "apiKey", apiKey },
                { "from", @from }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Twilio provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateTwilioProvider(string providerId, string name, string? @from = null, string? accountSid = null, string? authToken = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/twilio";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "from", @from },
                { "accountSid", accountSid },
                { "authToken", authToken },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Twilio provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateTwilioProvider(string providerId, string? name = null, bool? enabled = null, string? accountSid = null, string? authToken = null, string? @from = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/twilio/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "accountSid", accountSid },
                { "authToken", authToken },
                { "from", @from }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Vonage provider.
        /// </para>
        /// </summary>
        public Task<Models.Provider> CreateVonageProvider(string providerId, string name, string? @from = null, string? apiKey = null, string? apiSecret = null, bool? enabled = null)
        {
            var apiPath = "/messaging/providers/vonage";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "providerId", providerId },
                { "name", name },
                { "from", @from },
                { "apiKey", apiKey },
                { "apiSecret", apiSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Vonage provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Provider> UpdateVonageProvider(string providerId, string? name = null, bool? enabled = null, string? apiKey = null, string? apiSecret = null, string? @from = null)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/vonage/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "enabled", enabled },
                { "apiKey", apiKey },
                { "apiSecret", apiSecret },
                { "from", @from }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a provider by its unique ID.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Provider> GetProvider(string providerId)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Provider Convert(Dictionary<string, object> it)
            {
                return Models.Provider.From(map: it);
            }

            return _client.Call<Models.Provider>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a provider by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> DeleteProvider(string providerId)
        {
            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/messaging/providers/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId));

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
        /// Get a list of all topics from the current Appwrite project.
        /// </para>
        /// </summary>
        public Task<Models.TopicList> ListTopics(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/messaging/topics";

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


            static Models.TopicList Convert(Dictionary<string, object> it)
            {
                return Models.TopicList.From(map: it);
            }

            return _client.Call<Models.TopicList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new topic.
        /// </para>
        /// </summary>
        public Task<Models.Topic> CreateTopic(string topicId, string name, List<string>? subscribe = null, long? qos = null, long? expiry = null, string? description = null)
        {
            var apiPath = "/messaging/topics";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "topicId", topicId },
                { "name", name },
                { "subscribe", subscribe },
                { "qos", qos },
                { "expiry", expiry },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Topic Convert(Dictionary<string, object> it)
            {
                return Models.Topic.From(map: it);
            }

            return _client.Call<Models.Topic>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a topic by its unique ID.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Topic> GetTopic(string topicId)
        {
            if (topicId == "")
            {
                throw new AppwriteException("Missing required parameter: \"topicId\"");
            }

            var apiPath = "/messaging/topics/{topicId}"
                .Replace("{topicId}", Client.EncodePath(topicId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Topic Convert(Dictionary<string, object> it)
            {
                return Models.Topic.From(map: it);
            }

            return _client.Call<Models.Topic>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a topic by its unique ID.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Topic> UpdateTopic(string topicId, string? name = null, List<string>? subscribe = null, long? qos = null, long? expiry = null, string? description = null)
        {
            if (topicId == "")
            {
                throw new AppwriteException("Missing required parameter: \"topicId\"");
            }

            var apiPath = "/messaging/topics/{topicId}"
                .Replace("{topicId}", Client.EncodePath(topicId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "subscribe", subscribe },
                { "qos", qos },
                { "expiry", expiry },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Topic Convert(Dictionary<string, object> it)
            {
                return Models.Topic.From(map: it);
            }

            return _client.Call<Models.Topic>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a topic by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> DeleteTopic(string topicId)
        {
            if (topicId == "")
            {
                throw new AppwriteException("Missing required parameter: \"topicId\"");
            }

            var apiPath = "/messaging/topics/{topicId}"
                .Replace("{topicId}", Client.EncodePath(topicId));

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
        /// Get a list of all subscribers from the current Appwrite project.
        /// </para>
        /// </summary>
        public Task<Models.SubscriberList> ListSubscribers(string topicId, List<string>? queries = null, string? search = null, bool? total = null)
        {
            if (topicId == "")
            {
                throw new AppwriteException("Missing required parameter: \"topicId\"");
            }

            var apiPath = "/messaging/topics/{topicId}/subscribers"
                .Replace("{topicId}", Client.EncodePath(topicId));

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


            static Models.SubscriberList Convert(Dictionary<string, object> it)
            {
                return Models.SubscriberList.From(map: it);
            }

            return _client.Call<Models.SubscriberList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new subscriber.
        /// </para>
        /// </summary>
        public Task<Models.Subscriber> CreateSubscriber(string topicId, string subscriberId, string targetId)
        {
            if (topicId == "")
            {
                throw new AppwriteException("Missing required parameter: \"topicId\"");
            }

            var apiPath = "/messaging/topics/{topicId}/subscribers"
                .Replace("{topicId}", Client.EncodePath(topicId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "subscriberId", subscriberId },
                { "targetId", targetId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Subscriber Convert(Dictionary<string, object> it)
            {
                return Models.Subscriber.From(map: it);
            }

            return _client.Call<Models.Subscriber>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a subscriber by its unique ID.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Subscriber> GetSubscriber(string topicId, string subscriberId)
        {
            if (topicId == "")
            {
                throw new AppwriteException("Missing required parameter: \"topicId\"");
            }

            if (subscriberId == "")
            {
                throw new AppwriteException("Missing required parameter: \"subscriberId\"");
            }

            var apiPath = "/messaging/topics/{topicId}/subscribers/{subscriberId}"
                .Replace("{topicId}", Client.EncodePath(topicId))
                .Replace("{subscriberId}", Client.EncodePath(subscriberId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Subscriber Convert(Dictionary<string, object> it)
            {
                return Models.Subscriber.From(map: it);
            }

            return _client.Call<Models.Subscriber>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a subscriber by its unique ID.
        /// </para>
        /// </summary>
        public Task<object> DeleteSubscriber(string topicId, string subscriberId)
        {
            if (topicId == "")
            {
                throw new AppwriteException("Missing required parameter: \"topicId\"");
            }

            if (subscriberId == "")
            {
                throw new AppwriteException("Missing required parameter: \"subscriberId\"");
            }

            var apiPath = "/messaging/topics/{topicId}/subscribers/{subscriberId}"
                .Replace("{topicId}", Client.EncodePath(topicId))
                .Replace("{subscriberId}", Client.EncodePath(subscriberId));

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
