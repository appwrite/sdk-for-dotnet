using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Project : Service
    {
        public Project(Client client) : base(client)
        {
        }

        /// <para>
        /// Get a project.
        /// </para>
        /// </summary>
        public Task<Models.Project> Get()
        {
            var apiPath = "/project";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a project.
        /// </para>
        /// </summary>
        public Task<object> Delete()
        {
            var apiPath = "/project";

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
        /// Update properties of a specific auth method. Use this endpoint to enable or
        /// disable a method in your project. 
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateAuthMethod(Appwrite.Enums.ProjectAuthMethodId methodId, bool enabled)
        {
            var apiPath = "/project/auth-methods/{methodId}"
                .Replace("{methodId}", Client.EncodePath(methodId.Value));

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all environments of the project. You can use the query params
        /// to filter your results. An environment is listed by its ID, the one passed
        /// in the `X-Appwrite-Environment` header to act in it.
        /// </para>
        /// </summary>
        public Task<Models.EnvironmentList> ListEnvironments(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/environments";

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


            static Models.EnvironmentList Convert(Dictionary<string, object> it)
            {
                return Models.EnvironmentList.From(map: it);
            }

            return _client.Call<Models.EnvironmentList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new environment of the project. An environment is a separate
        /// project in the same organization and region, with its own resources and
        /// users. Its usage is billed under the project it belongs to. Requests act in
        /// the environment when they carry the project's ID in the
        /// `X-Appwrite-Project` header and the environment's ID in the
        /// `X-Appwrite-Environment` header; the environment has no project ID of its
        /// own to pass.
        /// 
        /// Pass `resources` to copy the project into the environment. The environment
        /// is returned at once and the copy runs as a migration of the environment,
        /// listed by its migrations routes and announced on its `migrations.*`
        /// realtime events; a resource whose ID can be chosen keeps it. Users are
        /// copied newest first and at most 90 of them, so the environment keeps room
        /// under its limit of 100 users for test accounts, and the memberships of
        /// users left behind are not copied.
        /// </para>
        /// </summary>
        public Task<Models.Environment> CreateEnvironment(string environmentId, string name, List<Appwrite.Enums.EnvironmentResource>? resources = null)
        {
            var apiPath = "/project/environments";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "environmentId", environmentId },
                { "name", name },
                { "resources", resources?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Environment Convert(Dictionary<string, object> it)
            {
                return Models.Environment.From(map: it);
            }

            return _client.Call<Models.Environment>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get an environment of the project by its ID, the one passed in the
        /// `X-Appwrite-Environment` header to act in it.
        /// </para>
        /// </summary>
        public Task<Models.Environment> GetEnvironment(string environmentId)
        {
            if (environmentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"environmentId\"");
            }

            var apiPath = "/project/environments/{environmentId}"
                .Replace("{environmentId}", Client.EncodePath(environmentId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Environment Convert(Dictionary<string, object> it)
            {
                return Models.Environment.From(map: it);
            }

            return _client.Call<Models.Environment>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the name of an environment of the project. The environment ID cannot
        /// be changed.
        /// </para>
        /// </summary>
        public Task<Models.Environment> UpdateEnvironment(string environmentId, string name)
        {
            if (environmentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"environmentId\"");
            }

            var apiPath = "/project/environments/{environmentId}"
                .Replace("{environmentId}", Client.EncodePath(environmentId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Environment Convert(Dictionary<string, object> it)
            {
                return Models.Environment.From(map: it);
            }

            return _client.Call<Models.Environment>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete an environment of the project, with all of its resources and users.
        /// </para>
        /// </summary>
        public Task<object> DeleteEnvironment(string environmentId)
        {
            if (environmentId == "")
            {
                throw new AppwriteException("Missing required parameter: \"environmentId\"");
            }

            var apiPath = "/project/environments/{environmentId}"
                .Replace("{environmentId}", Client.EncodePath(environmentId));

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
        /// Get a list of all API keys from the current project.
        /// </para>
        /// </summary>
        public Task<Models.KeyList> ListKeys(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/keys";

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


            static Models.KeyList Convert(Dictionary<string, object> it)
            {
                return Models.KeyList.From(map: it);
            }

            return _client.Call<Models.KeyList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new ephemeral API key. It's recommended to have multiple API keys
        /// with strict scopes for separate functions within your project.
        /// 
        /// You can also create a standard API key if you need a longer-lived key
        /// instead.
        /// </para>
        /// </summary>
        public Task<Models.EphemeralKey> CreateEphemeralKey(List<Appwrite.Enums.ProjectKeyScopes> scopes, long duration)
        {
            var apiPath = "/project/keys/ephemeral";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "scopes", scopes?.Select(e => e.Value).ToList() },
                { "duration", duration }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.EphemeralKey Convert(Dictionary<string, object> it)
            {
                return Models.EphemeralKey.From(map: it);
            }

            return _client.Call<Models.EphemeralKey>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a key by its unique ID. 
        /// </para>
        /// </summary>
        public Task<Models.Key> GetKey(string keyId)
        {
            if (keyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"keyId\"");
            }

            var apiPath = "/project/keys/{keyId}"
                .Replace("{keyId}", Client.EncodePath(keyId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Key Convert(Dictionary<string, object> it)
            {
                return Models.Key.From(map: it);
            }

            return _client.Call<Models.Key>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a key by its unique ID. Use this endpoint to update the name,
        /// scopes, or expiration time of an API key.
        /// </para>
        /// </summary>
        public Task<Models.Key> UpdateKey(string keyId, string name, List<Appwrite.Enums.ProjectKeyScopes> scopes, string? expire = null, string? description = null)
        {
            if (keyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"keyId\"");
            }

            var apiPath = "/project/keys/{keyId}"
                .Replace("{keyId}", Client.EncodePath(keyId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "scopes", scopes?.Select(e => e.Value).ToList() },
                { "expire", expire },
                { "description", description }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Key Convert(Dictionary<string, object> it)
            {
                return Models.Key.From(map: it);
            }

            return _client.Call<Models.Key>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a key by its unique ID. Once deleted, the key can no longer be used
        /// to authenticate API calls.
        /// </para>
        /// </summary>
        public Task<object> DeleteKey(string keyId)
        {
            if (keyId == "")
            {
                throw new AppwriteException("Missing required parameter: \"keyId\"");
            }

            var apiPath = "/project/keys/{keyId}"
                .Replace("{keyId}", Client.EncodePath(keyId));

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
        /// Update the project labels. Labels can be used to easily filter projects in
        /// an organization.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateLabels(List<string> labels)
        {
            var apiPath = "/project/labels";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "labels", labels }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the LDAP configuration for your project. Use this endpoint to
        /// connect your project to an LDAP directory, such as OpenLDAP or Active
        /// Directory, so users can sign in with their directory credentials. Omitted
        /// parameters keep their stored value. Enabling LDAP connects to the directory
        /// and binds as the service account, so a project cannot be left enabled with
        /// a configuration that cannot sign anyone in.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateLDAP(bool? enabled = null, List<string>? hosts = null, long? port = null, Appwrite.Enums.ProjectLDAPEncryption? encryption = null, bool? verification = null, string? certificate = null, long? timeout = null, string? baseDn = null, string? bindDn = null, string? bindPassword = null, string? userFilter = null, string? requiredGroupDn = null, string? idAttribute = null, string? emailAttribute = null, string? nameAttribute = null, string? phoneAttribute = null)
        {
            var apiPath = "/project/ldap";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "enabled", enabled },
                { "hosts", hosts },
                { "port", port },
                { "encryption", encryption?.Value },
                { "verification", verification },
                { "certificate", certificate },
                { "timeout", timeout },
                { "baseDn", baseDn },
                { "bindDn", bindDn },
                { "bindPassword", bindPassword },
                { "userFilter", userFilter },
                { "requiredGroupDn", requiredGroupDn },
                { "idAttribute", idAttribute },
                { "emailAttribute", emailAttribute },
                { "nameAttribute", nameAttribute },
                { "phoneAttribute", phoneAttribute }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Test the stored LDAP configuration against the directory without signing
        /// anyone in. Connects to the directory, binds as the service account and
        /// reads the base DN. Pass a username to also look the user up and check the
        /// required group, and a password to also verify it. The error names the step
        /// that failed.
        /// </para>
        /// </summary>
        public Task<object> CreateLDAPTest(string? username = null, string? password = null)
        {
            var apiPath = "/project/ldap/tests";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "username", username },
                { "password", password }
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
        /// Get a list of all mock phones in the project. This endpoint returns an
        /// array of all mock phones and their OTPs.
        /// </para>
        /// </summary>
        public Task<Models.MockNumberList> ListMockPhones(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/mock-phones";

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


            static Models.MockNumberList Convert(Dictionary<string, object> it)
            {
                return Models.MockNumberList.From(map: it);
            }

            return _client.Call<Models.MockNumberList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new mock phone for your project. Use this endpoint to register a
        /// mock phone number and its sign-in OTP for your testers.
        /// </para>
        /// </summary>
        public Task<Models.MockNumber> CreateMockPhone(string number, string otp)
        {
            var apiPath = "/project/mock-phones";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "number", number },
                { "otp", otp }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MockNumber Convert(Dictionary<string, object> it)
            {
                return Models.MockNumber.From(map: it);
            }

            return _client.Call<Models.MockNumber>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a mock phone by its unique number. This endpoint returns the mock
        /// phone's OTP.
        /// </para>
        /// </summary>
        public Task<Models.MockNumber> GetMockPhone(string number)
        {
            if (number == "")
            {
                throw new AppwriteException("Missing required parameter: \"number\"");
            }

            var apiPath = "/project/mock-phones/{number}"
                .Replace("{number}", Client.EncodePath(number));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.MockNumber Convert(Dictionary<string, object> it)
            {
                return Models.MockNumber.From(map: it);
            }

            return _client.Call<Models.MockNumber>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a mock phone by its unique number. Use this endpoint to update the
        /// mock phone's OTP.
        /// </para>
        /// </summary>
        public Task<Models.MockNumber> UpdateMockPhone(string number, string otp)
        {
            if (number == "")
            {
                throw new AppwriteException("Missing required parameter: \"number\"");
            }

            var apiPath = "/project/mock-phones/{number}"
                .Replace("{number}", Client.EncodePath(number));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "otp", otp }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.MockNumber Convert(Dictionary<string, object> it)
            {
                return Models.MockNumber.From(map: it);
            }

            return _client.Call<Models.MockNumber>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a mock phone by its unique number. This endpoint removes the mock
        /// phone and its OTP configuration from the project.
        /// </para>
        /// </summary>
        public Task<object> DeleteMockPhone(string number)
        {
            if (number == "")
            {
                throw new AppwriteException("Missing required parameter: \"number\"");
            }

            var apiPath = "/project/mock-phones/{number}"
                .Replace("{number}", Client.EncodePath(number));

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
        /// Get a list of all OAuth2 providers supported by the server, along with the
        /// project's configuration for each. Credential fields are write-only and
        /// always returned empty.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2ProviderList> ListOAuth2Providers(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/oauth2";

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


            static Models.OAuth2ProviderList Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2ProviderList.From(map: it);
            }

            return _client.Call<Models.OAuth2ProviderList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the OAuth2 server (OIDC provider) configuration.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateOAuth2Server(bool enabled, string authorizationUrl, List<string>? scopes = null, List<string>? authorizationDetailsTypes = null, long? accessTokenDuration = null, long? refreshTokenDuration = null, long? publicAccessTokenDuration = null, long? publicRefreshTokenDuration = null, long? installationAccessTokenDuration = null, bool? confidentialPkce = null, string? verificationUrl = null, long? userCodeLength = null, string? userCodeFormat = null, long? deviceCodeDuration = null, List<string>? defaultScopes = null, List<string>? installationScopes = null)
        {
            var apiPath = "/project/oauth2-server";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "enabled", enabled },
                { "authorizationUrl", authorizationUrl },
                { "scopes", scopes },
                { "authorizationDetailsTypes", authorizationDetailsTypes },
                { "accessTokenDuration", accessTokenDuration },
                { "refreshTokenDuration", refreshTokenDuration },
                { "publicAccessTokenDuration", publicAccessTokenDuration },
                { "publicRefreshTokenDuration", publicRefreshTokenDuration },
                { "installationAccessTokenDuration", installationAccessTokenDuration },
                { "confidentialPkce", confidentialPkce },
                { "verificationUrl", verificationUrl },
                { "userCodeLength", userCodeLength },
                { "userCodeFormat", userCodeFormat },
                { "deviceCodeDuration", deviceCodeDuration },
                { "defaultScopes", defaultScopes },
                { "installationScopes", installationScopes }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Amazon configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Amazon> UpdateOAuth2Amazon(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/amazon";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Amazon Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Amazon.From(map: it);
            }

            return _client.Call<Models.OAuth2Amazon>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Apple configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Apple> UpdateOAuth2Apple(string? serviceId = null, string? keyId = null, string? teamId = null, string? p8File = null, bool? enabled = null, List<string>? nativeClientIds = null, bool? nativeEnabled = null)
        {
            var apiPath = "/project/oauth2/apple";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "serviceId", serviceId },
                { "keyId", keyId },
                { "teamId", teamId },
                { "p8File", p8File },
                { "enabled", enabled },
                { "nativeClientIds", nativeClientIds },
                { "nativeEnabled", nativeEnabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Apple Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Apple.From(map: it);
            }

            return _client.Call<Models.OAuth2Apple>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Appwrite configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Appwrite> UpdateOAuth2Appwrite(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/appwrite";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Appwrite Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Appwrite.From(map: it);
            }

            return _client.Call<Models.OAuth2Appwrite>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Atlassian configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Atlassian> UpdateOAuth2Atlassian(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/atlassian";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Atlassian Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Atlassian.From(map: it);
            }

            return _client.Call<Models.OAuth2Atlassian>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Auth0 configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Auth0> UpdateOAuth2Auth0(string? clientId = null, string? clientSecret = null, string? endpoint = null, bool? enabled = null, List<Appwrite.Enums.ProjectOAuth2Auth0Prompt>? prompt = null)
        {
            var apiPath = "/project/oauth2/auth0";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "endpoint", endpoint },
                { "enabled", enabled },
                { "prompt", prompt?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Auth0 Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Auth0.From(map: it);
            }

            return _client.Call<Models.OAuth2Auth0>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Authentik configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Authentik> UpdateOAuth2Authentik(string? clientId = null, string? clientSecret = null, string? endpoint = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/authentik";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "endpoint", endpoint },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Authentik Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Authentik.From(map: it);
            }

            return _client.Call<Models.OAuth2Authentik>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Autodesk configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Autodesk> UpdateOAuth2Autodesk(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/autodesk";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Autodesk Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Autodesk.From(map: it);
            }

            return _client.Call<Models.OAuth2Autodesk>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Bird configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Bird> UpdateOAuth2Bird(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/bird";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Bird Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Bird.From(map: it);
            }

            return _client.Call<Models.OAuth2Bird>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Bitbucket configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Bitbucket> UpdateOAuth2Bitbucket(string? key = null, string? secret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/bitbucket";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "key", key },
                { "secret", secret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Bitbucket Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Bitbucket.From(map: it);
            }

            return _client.Call<Models.OAuth2Bitbucket>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Bitly configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Bitly> UpdateOAuth2Bitly(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/bitly";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Bitly Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Bitly.From(map: it);
            }

            return _client.Call<Models.OAuth2Bitly>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Box configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Box> UpdateOAuth2Box(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/box";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Box Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Box.From(map: it);
            }

            return _client.Call<Models.OAuth2Box>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Clerk configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Clerk> UpdateOAuth2Clerk(string? clientId = null, string? clientSecret = null, string? endpoint = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/clerk";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "endpoint", endpoint },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Clerk Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Clerk.From(map: it);
            }

            return _client.Call<Models.OAuth2Clerk>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Cloudflare configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Cloudflare> UpdateOAuth2Cloudflare(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/cloudflare";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Cloudflare Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Cloudflare.From(map: it);
            }

            return _client.Call<Models.OAuth2Cloudflare>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Dailymotion configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Dailymotion> UpdateOAuth2Dailymotion(string? apiKey = null, string? apiSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/dailymotion";

            var apiParameters = new Dictionary<string, object?>()
            {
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


            static Models.OAuth2Dailymotion Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Dailymotion.From(map: it);
            }

            return _client.Call<Models.OAuth2Dailymotion>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Discord configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Discord> UpdateOAuth2Discord(string? clientId = null, string? clientSecret = null, bool? enabled = null, List<Appwrite.Enums.ProjectOAuth2DiscordPrompt>? prompt = null)
        {
            var apiPath = "/project/oauth2/discord";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled },
                { "prompt", prompt?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Discord Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Discord.From(map: it);
            }

            return _client.Call<Models.OAuth2Discord>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Disqus configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Disqus> UpdateOAuth2Disqus(string? publicKey = null, string? secretKey = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/disqus";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "publicKey", publicKey },
                { "secretKey", secretKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Disqus Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Disqus.From(map: it);
            }

            return _client.Call<Models.OAuth2Disqus>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Dropbox configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Dropbox> UpdateOAuth2Dropbox(string? appKey = null, string? appSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/dropbox";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "appKey", appKey },
                { "appSecret", appSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Dropbox Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Dropbox.From(map: it);
            }

            return _client.Call<Models.OAuth2Dropbox>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Etsy configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Etsy> UpdateOAuth2Etsy(string? keyString = null, string? sharedSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/etsy";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "keyString", keyString },
                { "sharedSecret", sharedSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Etsy Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Etsy.From(map: it);
            }

            return _client.Call<Models.OAuth2Etsy>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Facebook configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Facebook> UpdateOAuth2Facebook(string? appId = null, string? appSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/facebook";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "appId", appId },
                { "appSecret", appSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Facebook Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Facebook.From(map: it);
            }

            return _client.Call<Models.OAuth2Facebook>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Figma configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Figma> UpdateOAuth2Figma(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/figma";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Figma Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Figma.From(map: it);
            }

            return _client.Call<Models.OAuth2Figma>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 FusionAuth configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2FusionAuth> UpdateOAuth2FusionAuth(string? clientId = null, string? clientSecret = null, string? endpoint = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/fusionauth";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "endpoint", endpoint },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2FusionAuth Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2FusionAuth.From(map: it);
            }

            return _client.Call<Models.OAuth2FusionAuth>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 GitHub configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Github> UpdateOAuth2GitHub(string? clientId = null, string? clientSecret = null, bool? enabled = null, List<Appwrite.Enums.ProjectOAuth2GitHubPrompt>? prompt = null)
        {
            var apiPath = "/project/oauth2/github";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled },
                { "prompt", prompt?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Github Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Github.From(map: it);
            }

            return _client.Call<Models.OAuth2Github>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Gitlab configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Gitlab> UpdateOAuth2Gitlab(string? applicationId = null, string? secret = null, string? endpoint = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/gitlab";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "applicationId", applicationId },
                { "secret", secret },
                { "endpoint", endpoint },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Gitlab Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Gitlab.From(map: it);
            }

            return _client.Call<Models.OAuth2Gitlab>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Google configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Google> UpdateOAuth2Google(string? clientId = null, string? clientSecret = null, List<Appwrite.Enums.ProjectOAuth2GooglePrompt>? prompt = null, bool? enabled = null, List<string>? nativeClientIds = null, bool? nativeEnabled = null)
        {
            var apiPath = "/project/oauth2/google";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "prompt", prompt?.Select(e => e.Value).ToList() },
                { "enabled", enabled },
                { "nativeClientIds", nativeClientIds },
                { "nativeEnabled", nativeEnabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Google Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Google.From(map: it);
            }

            return _client.Call<Models.OAuth2Google>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Hugging Face configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2HuggingFace> UpdateOAuth2HuggingFace(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/huggingface";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2HuggingFace Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2HuggingFace.From(map: it);
            }

            return _client.Call<Models.OAuth2HuggingFace>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Instagram configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Instagram> UpdateOAuth2Instagram(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/instagram";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Instagram Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Instagram.From(map: it);
            }

            return _client.Call<Models.OAuth2Instagram>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Kakao configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Kakao> UpdateOAuth2Kakao(string? clientId = null, string? clientSecret = null, bool? enabled = null, List<Appwrite.Enums.ProjectOAuth2KakaoPrompt>? prompt = null)
        {
            var apiPath = "/project/oauth2/kakao";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled },
                { "prompt", prompt?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Kakao Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Kakao.From(map: it);
            }

            return _client.Call<Models.OAuth2Kakao>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Keycloak configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Keycloak> UpdateOAuth2Keycloak(string? clientId = null, string? clientSecret = null, string? endpoint = null, string? realmName = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/keycloak";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "endpoint", endpoint },
                { "realmName", realmName },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Keycloak Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Keycloak.From(map: it);
            }

            return _client.Call<Models.OAuth2Keycloak>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Kick configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Kick> UpdateOAuth2Kick(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/kick";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Kick Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Kick.From(map: it);
            }

            return _client.Call<Models.OAuth2Kick>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 LINE configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Line> UpdateOAuth2Line(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/line";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Line Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Line.From(map: it);
            }

            return _client.Call<Models.OAuth2Line>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Linear configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Linear> UpdateOAuth2Linear(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/linear";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Linear Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Linear.From(map: it);
            }

            return _client.Call<Models.OAuth2Linear>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Linkedin configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Linkedin> UpdateOAuth2Linkedin(string? clientId = null, string? primaryClientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/linkedin";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "primaryClientSecret", primaryClientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Linkedin Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Linkedin.From(map: it);
            }

            return _client.Call<Models.OAuth2Linkedin>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Microsoft configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Microsoft> UpdateOAuth2Microsoft(string? applicationId = null, string? applicationSecret = null, string? tenant = null, bool? enabled = null, List<Appwrite.Enums.ProjectOAuth2MicrosoftPrompt>? prompt = null)
        {
            var apiPath = "/project/oauth2/microsoft";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "applicationId", applicationId },
                { "applicationSecret", applicationSecret },
                { "tenant", tenant },
                { "enabled", enabled },
                { "prompt", prompt?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Microsoft Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Microsoft.From(map: it);
            }

            return _client.Call<Models.OAuth2Microsoft>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Naver configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Naver> UpdateOAuth2Naver(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/naver";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Naver Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Naver.From(map: it);
            }

            return _client.Call<Models.OAuth2Naver>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Netlify configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Netlify> UpdateOAuth2Netlify(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/netlify";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Netlify Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Netlify.From(map: it);
            }

            return _client.Call<Models.OAuth2Netlify>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Notion configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Notion> UpdateOAuth2Notion(string? oauthClientId = null, string? oauthClientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/notion";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "oauthClientId", oauthClientId },
                { "oauthClientSecret", oauthClientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Notion Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Notion.From(map: it);
            }

            return _client.Call<Models.OAuth2Notion>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Oidc configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Oidc> UpdateOAuth2Oidc(string? clientId = null, string? clientSecret = null, string? wellKnownURL = null, string? authorizationURL = null, string? tokenURL = null, string? userInfoURL = null, List<Appwrite.Enums.ProjectOAuth2OidcPrompt>? prompt = null, long? maxAge = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/oidc";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "wellKnownURL", wellKnownURL },
                { "authorizationURL", authorizationURL },
                { "tokenURL", tokenURL },
                { "userInfoURL", userInfoURL },
                { "prompt", prompt?.Select(e => e.Value).ToList() },
                { "maxAge", maxAge },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Oidc Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Oidc.From(map: it);
            }

            return _client.Call<Models.OAuth2Oidc>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Okta configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Okta> UpdateOAuth2Okta(string? clientId = null, string? clientSecret = null, string? domain = null, string? authorizationServerId = null, bool? enabled = null, List<Appwrite.Enums.ProjectOAuth2OktaPrompt>? prompt = null)
        {
            var apiPath = "/project/oauth2/okta";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "domain", domain },
                { "authorizationServerId", authorizationServerId },
                { "enabled", enabled },
                { "prompt", prompt?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Okta Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Okta.From(map: it);
            }

            return _client.Call<Models.OAuth2Okta>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Patreon configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Patreon> UpdateOAuth2Patreon(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/patreon";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Patreon Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Patreon.From(map: it);
            }

            return _client.Call<Models.OAuth2Patreon>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Paypal configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Paypal> UpdateOAuth2Paypal(string? clientId = null, string? secretKey = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/paypal";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "secretKey", secretKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Paypal Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Paypal.From(map: it);
            }

            return _client.Call<Models.OAuth2Paypal>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 PaypalSandbox configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Paypal> UpdateOAuth2PaypalSandbox(string? clientId = null, string? secretKey = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/paypalSandbox";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "secretKey", secretKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Paypal Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Paypal.From(map: it);
            }

            return _client.Call<Models.OAuth2Paypal>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Podio configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Podio> UpdateOAuth2Podio(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/podio";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Podio Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Podio.From(map: it);
            }

            return _client.Call<Models.OAuth2Podio>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Railway configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Railway> UpdateOAuth2Railway(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/railway";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Railway Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Railway.From(map: it);
            }

            return _client.Call<Models.OAuth2Railway>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Reddit configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Reddit> UpdateOAuth2Reddit(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/reddit";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Reddit Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Reddit.From(map: it);
            }

            return _client.Call<Models.OAuth2Reddit>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Resend configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Resend> UpdateOAuth2Resend(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/resend";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Resend Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Resend.From(map: it);
            }

            return _client.Call<Models.OAuth2Resend>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Roblox configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Roblox> UpdateOAuth2Roblox(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/roblox";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Roblox Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Roblox.From(map: it);
            }

            return _client.Call<Models.OAuth2Roblox>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Salesforce configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Salesforce> UpdateOAuth2Salesforce(string? customerKey = null, string? customerSecret = null, bool? enabled = null, List<Appwrite.Enums.ProjectOAuth2SalesforcePrompt>? prompt = null)
        {
            var apiPath = "/project/oauth2/salesforce";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "customerKey", customerKey },
                { "customerSecret", customerSecret },
                { "enabled", enabled },
                { "prompt", prompt?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Salesforce Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Salesforce.From(map: it);
            }

            return _client.Call<Models.OAuth2Salesforce>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Slack configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Slack> UpdateOAuth2Slack(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/slack";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Slack Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Slack.From(map: it);
            }

            return _client.Call<Models.OAuth2Slack>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Spotify configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Spotify> UpdateOAuth2Spotify(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/spotify";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Spotify Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Spotify.From(map: it);
            }

            return _client.Call<Models.OAuth2Spotify>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Strava configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Strava> UpdateOAuth2Strava(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/strava";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Strava Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Strava.From(map: it);
            }

            return _client.Call<Models.OAuth2Strava>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Stripe configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Stripe> UpdateOAuth2Stripe(string? clientId = null, string? apiSecretKey = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/stripe";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "apiSecretKey", apiSecretKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Stripe Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Stripe.From(map: it);
            }

            return _client.Call<Models.OAuth2Stripe>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Supabase configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Supabase> UpdateOAuth2Supabase(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/supabase";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Supabase Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Supabase.From(map: it);
            }

            return _client.Call<Models.OAuth2Supabase>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 TikTok configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2TikTok> UpdateOAuth2TikTok(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/tiktok";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2TikTok Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2TikTok.From(map: it);
            }

            return _client.Call<Models.OAuth2TikTok>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Tradeshift configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Tradeshift> UpdateOAuth2Tradeshift(string? oauth2ClientId = null, string? oauth2ClientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/tradeshift";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "oauth2ClientId", oauth2ClientId },
                { "oauth2ClientSecret", oauth2ClientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Tradeshift Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Tradeshift.From(map: it);
            }

            return _client.Call<Models.OAuth2Tradeshift>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Tradeshift Sandbox configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Tradeshift> UpdateOAuth2TradeshiftSandbox(string? oauth2ClientId = null, string? oauth2ClientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/tradeshiftBox";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "oauth2ClientId", oauth2ClientId },
                { "oauth2ClientSecret", oauth2ClientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Tradeshift Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Tradeshift.From(map: it);
            }

            return _client.Call<Models.OAuth2Tradeshift>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Twitch configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Twitch> UpdateOAuth2Twitch(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/twitch";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Twitch Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Twitch.From(map: it);
            }

            return _client.Call<Models.OAuth2Twitch>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Vercel configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Vercel> UpdateOAuth2Vercel(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/vercel";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Vercel Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Vercel.From(map: it);
            }

            return _client.Call<Models.OAuth2Vercel>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Vipps MobilePay configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Vipps> UpdateOAuth2Vipps(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/vipps";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Vipps Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Vipps.From(map: it);
            }

            return _client.Call<Models.OAuth2Vipps>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Vipps MobilePay Sandbox configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Vipps> UpdateOAuth2VippsSandbox(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/vippsSandbox";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Vipps Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Vipps.From(map: it);
            }

            return _client.Call<Models.OAuth2Vipps>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 VK configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2VK> UpdateOAuth2VK(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/vk";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2VK Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2VK.From(map: it);
            }

            return _client.Call<Models.OAuth2VK>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Webflow configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Webflow> UpdateOAuth2Webflow(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/webflow";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Webflow Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Webflow.From(map: it);
            }

            return _client.Call<Models.OAuth2Webflow>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 WordPress configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2WordPress> UpdateOAuth2WordPress(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/wordpress";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2WordPress Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2WordPress.From(map: it);
            }

            return _client.Call<Models.OAuth2WordPress>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 WorkOS configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2WorkOS> UpdateOAuth2WorkOS(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/workos";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2WorkOS Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2WorkOS.From(map: it);
            }

            return _client.Call<Models.OAuth2WorkOS>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 X configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2X> UpdateOAuth2X(string? customerKey = null, string? secretKey = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/x";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "customerKey", customerKey },
                { "secretKey", secretKey },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2X Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2X.From(map: it);
            }

            return _client.Call<Models.OAuth2X>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Yahoo configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Yahoo> UpdateOAuth2Yahoo(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/yahoo";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Yahoo Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Yahoo.From(map: it);
            }

            return _client.Call<Models.OAuth2Yahoo>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Yandex configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Yandex> UpdateOAuth2Yandex(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/yandex";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Yandex Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Yandex.From(map: it);
            }

            return _client.Call<Models.OAuth2Yandex>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Zoho configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Zoho> UpdateOAuth2Zoho(string? clientId = null, string? clientSecret = null, bool? enabled = null, List<Appwrite.Enums.ProjectOAuth2ZohoPrompt>? prompt = null)
        {
            var apiPath = "/project/oauth2/zoho";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled },
                { "prompt", prompt?.Select(e => e.Value).ToList() }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Zoho Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Zoho.From(map: it);
            }

            return _client.Call<Models.OAuth2Zoho>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project OAuth2 Zoom configuration.
        /// </para>
        /// </summary>
        public Task<Models.OAuth2Zoom> UpdateOAuth2Zoom(string? clientId = null, string? clientSecret = null, bool? enabled = null)
        {
            var apiPath = "/project/oauth2/zoom";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.OAuth2Zoom Convert(Dictionary<string, object> it)
            {
                return Models.OAuth2Zoom.From(map: it);
            }

            return _client.Call<Models.OAuth2Zoom>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a single OAuth2 provider configuration. Credential fields (client
        /// secret, p8 file, key/team IDs) are write-only and always returned empty.
        /// </para>
        /// </summary>
        public Task<object> GetOAuth2Provider(Appwrite.Enums.ProjectOAuthProviderId providerId)
        {
            var apiPath = "/project/oauth2/{providerId}"
                .Replace("{providerId}", Client.EncodePath(providerId.Value));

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
                if (it.TryGetValue("$id", out var idValue1) && idValue1?.ToString() == "github")
                {
                    return Appwrite.Models.OAuth2Github.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue2) && idValue2?.ToString() == "discord")
                {
                    return Appwrite.Models.OAuth2Discord.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue3) && idValue3?.ToString() == "figma")
                {
                    return Appwrite.Models.OAuth2Figma.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue4) && idValue4?.ToString() == "dropbox")
                {
                    return Appwrite.Models.OAuth2Dropbox.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue5) && idValue5?.ToString() == "dailymotion")
                {
                    return Appwrite.Models.OAuth2Dailymotion.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue6) && idValue6?.ToString() == "bitbucket")
                {
                    return Appwrite.Models.OAuth2Bitbucket.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue7) && idValue7?.ToString() == "bitly")
                {
                    return Appwrite.Models.OAuth2Bitly.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue8) && idValue8?.ToString() == "box")
                {
                    return Appwrite.Models.OAuth2Box.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue9) && idValue9?.ToString() == "autodesk")
                {
                    return Appwrite.Models.OAuth2Autodesk.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue10) && idValue10?.ToString() == "google")
                {
                    return Appwrite.Models.OAuth2Google.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue11) && idValue11?.ToString() == "zoom")
                {
                    return Appwrite.Models.OAuth2Zoom.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue12) && idValue12?.ToString() == "zoho")
                {
                    return Appwrite.Models.OAuth2Zoho.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue13) && idValue13?.ToString() == "yandex")
                {
                    return Appwrite.Models.OAuth2Yandex.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue14) && idValue14?.ToString() == "x")
                {
                    return Appwrite.Models.OAuth2X.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue15) && idValue15?.ToString() == "wordpress")
                {
                    return Appwrite.Models.OAuth2WordPress.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue16) && idValue16?.ToString() == "webflow")
                {
                    return Appwrite.Models.OAuth2Webflow.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue17) && idValue17?.ToString() == "twitch")
                {
                    return Appwrite.Models.OAuth2Twitch.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue18) && idValue18?.ToString() == "stripe")
                {
                    return Appwrite.Models.OAuth2Stripe.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue19) && idValue19?.ToString() == "spotify")
                {
                    return Appwrite.Models.OAuth2Spotify.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue20) && idValue20?.ToString() == "slack")
                {
                    return Appwrite.Models.OAuth2Slack.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue21) && idValue21?.ToString() == "podio")
                {
                    return Appwrite.Models.OAuth2Podio.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue22) && idValue22?.ToString() == "notion")
                {
                    return Appwrite.Models.OAuth2Notion.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue23) && idValue23?.ToString() == "salesforce")
                {
                    return Appwrite.Models.OAuth2Salesforce.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue24) && idValue24?.ToString() == "yahoo")
                {
                    return Appwrite.Models.OAuth2Yahoo.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue25) && idValue25?.ToString() == "huggingface")
                {
                    return Appwrite.Models.OAuth2HuggingFace.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue26) && idValue26?.ToString() == "instagram")
                {
                    return Appwrite.Models.OAuth2Instagram.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue27) && idValue27?.ToString() == "patreon")
                {
                    return Appwrite.Models.OAuth2Patreon.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue28) && idValue28?.ToString() == "strava")
                {
                    return Appwrite.Models.OAuth2Strava.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue29) && idValue29?.ToString() == "vk")
                {
                    return Appwrite.Models.OAuth2VK.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue30) && idValue30?.ToString() == "netlify")
                {
                    return Appwrite.Models.OAuth2Netlify.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue31) && idValue31?.ToString() == "clerk")
                {
                    return Appwrite.Models.OAuth2Clerk.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue32) && idValue32?.ToString() == "supabase")
                {
                    return Appwrite.Models.OAuth2Supabase.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue33) && idValue33?.ToString() == "railway")
                {
                    return Appwrite.Models.OAuth2Railway.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue34) && idValue34?.ToString() == "reddit")
                {
                    return Appwrite.Models.OAuth2Reddit.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue35) && idValue35?.ToString() == "vercel")
                {
                    return Appwrite.Models.OAuth2Vercel.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue36) && idValue36?.ToString() == "atlassian")
                {
                    return Appwrite.Models.OAuth2Atlassian.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue37) && idValue37?.ToString() == "line")
                {
                    return Appwrite.Models.OAuth2Line.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue38) && idValue38?.ToString() == "linear")
                {
                    return Appwrite.Models.OAuth2Linear.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue39) && idValue39?.ToString() == "roblox")
                {
                    return Appwrite.Models.OAuth2Roblox.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue40) && idValue40?.ToString() == "workos")
                {
                    return Appwrite.Models.OAuth2WorkOS.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue41) && idValue41?.ToString() == "resend")
                {
                    return Appwrite.Models.OAuth2Resend.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue42) && idValue42?.ToString() == "bird")
                {
                    return Appwrite.Models.OAuth2Bird.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue43) && idValue43?.ToString() == "cloudflare")
                {
                    return Appwrite.Models.OAuth2Cloudflare.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue44) && idValue44?.ToString() == "linkedin")
                {
                    return Appwrite.Models.OAuth2Linkedin.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue45) && idValue45?.ToString() == "disqus")
                {
                    return Appwrite.Models.OAuth2Disqus.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue46) && idValue46?.ToString() == "amazon")
                {
                    return Appwrite.Models.OAuth2Amazon.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue47) && idValue47?.ToString() == "etsy")
                {
                    return Appwrite.Models.OAuth2Etsy.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue48) && idValue48?.ToString() == "facebook")
                {
                    return Appwrite.Models.OAuth2Facebook.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue49) && idValue49?.ToString() == "tradeshift")
                {
                    return Appwrite.Models.OAuth2Tradeshift.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue50) && idValue50?.ToString() == "tradeshiftBox")
                {
                    return Appwrite.Models.OAuth2Tradeshift.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue51) && idValue51?.ToString() == "paypal")
                {
                    return Appwrite.Models.OAuth2Paypal.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue52) && idValue52?.ToString() == "paypalSandbox")
                {
                    return Appwrite.Models.OAuth2Paypal.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue53) && idValue53?.ToString() == "gitlab")
                {
                    return Appwrite.Models.OAuth2Gitlab.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue54) && idValue54?.ToString() == "authentik")
                {
                    return Appwrite.Models.OAuth2Authentik.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue55) && idValue55?.ToString() == "auth0")
                {
                    return Appwrite.Models.OAuth2Auth0.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue56) && idValue56?.ToString() == "fusionauth")
                {
                    return Appwrite.Models.OAuth2FusionAuth.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue57) && idValue57?.ToString() == "keycloak")
                {
                    return Appwrite.Models.OAuth2Keycloak.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue58) && idValue58?.ToString() == "oidc")
                {
                    return Appwrite.Models.OAuth2Oidc.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue59) && idValue59?.ToString() == "apple")
                {
                    return Appwrite.Models.OAuth2Apple.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue60) && idValue60?.ToString() == "okta")
                {
                    return Appwrite.Models.OAuth2Okta.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue61) && idValue61?.ToString() == "kick")
                {
                    return Appwrite.Models.OAuth2Kick.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue62) && idValue62?.ToString() == "microsoft")
                {
                    return Appwrite.Models.OAuth2Microsoft.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue63) && idValue63?.ToString() == "tiktok")
                {
                    return Appwrite.Models.OAuth2TikTok.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue64) && idValue64?.ToString() == "kakao")
                {
                    return Appwrite.Models.OAuth2Kakao.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue65) && idValue65?.ToString() == "naver")
                {
                    return Appwrite.Models.OAuth2Naver.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue66) && idValue66?.ToString() == "vipps")
                {
                    return Appwrite.Models.OAuth2Vipps.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue67) && idValue67?.ToString() == "vippsSandbox")
                {
                    return Appwrite.Models.OAuth2Vipps.From(map: it);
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
        /// Delete all passwords in the project, forcing every user to reset their
        /// password. Any password set before this request stops working for email and
        /// password sign-in immediately: signing in returns a
        /// `user_password_reset_required` error until the user sets a new password
        /// through password recovery, or until a new password is set for them with the
        /// Users API. Existing sessions are not affected; call the delete sessions
        /// endpoint to sign users out as well. Users without a password and API keys
        /// are not affected by this action.
        /// </para>
        /// </summary>
        public Task<object> DeletePasswords()
        {
            var apiPath = "/project/passwords";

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
        /// List the platforms and their configurations for the current project. A
        /// platform ID missing from this list may still be in use by another project.
        /// </para>
        /// </summary>
        public Task<Models.PlatformList> ListPlatforms(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/platforms";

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


            static Models.PlatformList Convert(Dictionary<string, object> it)
            {
                return Models.PlatformList.From(map: it);
            }

            return _client.Call<Models.PlatformList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Android platform for your project. Use this endpoint to
        /// register a new Android platform where your users will run your application
        /// which will interact with the Appwrite API.
        /// </para>
        /// </summary>
        public Task<Models.PlatformAndroid> CreateAndroidPlatform(string platformId, string name, string applicationId, List<string>? fingerprints = null)
        {
            var apiPath = "/project/platforms/android";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "platformId", platformId },
                { "name", name },
                { "applicationId", applicationId },
                { "fingerprints", fingerprints }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformAndroid Convert(Dictionary<string, object> it)
            {
                return Models.PlatformAndroid.From(map: it);
            }

            return _client.Call<Models.PlatformAndroid>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an Android platform by its unique ID. Use this endpoint to update
        /// the platform's name, application ID or signing certificate fingerprints.
        /// </para>
        /// </summary>
        public Task<Models.PlatformAndroid> UpdateAndroidPlatform(string platformId, string name, string applicationId, List<string>? fingerprints = null)
        {
            if (platformId == "")
            {
                throw new AppwriteException("Missing required parameter: \"platformId\"");
            }

            var apiPath = "/project/platforms/android/{platformId}"
                .Replace("{platformId}", Client.EncodePath(platformId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "applicationId", applicationId },
                { "fingerprints", fingerprints }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformAndroid Convert(Dictionary<string, object> it)
            {
                return Models.PlatformAndroid.From(map: it);
            }

            return _client.Call<Models.PlatformAndroid>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Apple platform for your project. Use this endpoint to register
        /// a new Apple platform where your users will run your application which will
        /// interact with the Appwrite API.
        /// </para>
        /// </summary>
        public Task<Models.PlatformApple> CreateApplePlatform(string platformId, string name, string bundleIdentifier)
        {
            var apiPath = "/project/platforms/apple";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "platformId", platformId },
                { "name", name },
                { "bundleIdentifier", bundleIdentifier }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformApple Convert(Dictionary<string, object> it)
            {
                return Models.PlatformApple.From(map: it);
            }

            return _client.Call<Models.PlatformApple>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an Apple platform by its unique ID. Use this endpoint to update the
        /// platform's name or bundle identifier.
        /// </para>
        /// </summary>
        public Task<Models.PlatformApple> UpdateApplePlatform(string platformId, string name, string bundleIdentifier)
        {
            if (platformId == "")
            {
                throw new AppwriteException("Missing required parameter: \"platformId\"");
            }

            var apiPath = "/project/platforms/apple/{platformId}"
                .Replace("{platformId}", Client.EncodePath(platformId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "bundleIdentifier", bundleIdentifier }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformApple Convert(Dictionary<string, object> it)
            {
                return Models.PlatformApple.From(map: it);
            }

            return _client.Call<Models.PlatformApple>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Linux platform for your project. Use this endpoint to register
        /// a new Linux platform where your users will run your application which will
        /// interact with the Appwrite API.
        /// </para>
        /// </summary>
        public Task<Models.PlatformLinux> CreateLinuxPlatform(string platformId, string name, string packageName)
        {
            var apiPath = "/project/platforms/linux";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "platformId", platformId },
                { "name", name },
                { "packageName", packageName }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformLinux Convert(Dictionary<string, object> it)
            {
                return Models.PlatformLinux.From(map: it);
            }

            return _client.Call<Models.PlatformLinux>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Linux platform by its unique ID. Use this endpoint to update the
        /// platform's name or package name.
        /// </para>
        /// </summary>
        public Task<Models.PlatformLinux> UpdateLinuxPlatform(string platformId, string name, string packageName)
        {
            if (platformId == "")
            {
                throw new AppwriteException("Missing required parameter: \"platformId\"");
            }

            var apiPath = "/project/platforms/linux/{platformId}"
                .Replace("{platformId}", Client.EncodePath(platformId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "packageName", packageName }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformLinux Convert(Dictionary<string, object> it)
            {
                return Models.PlatformLinux.From(map: it);
            }

            return _client.Call<Models.PlatformLinux>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new web platform for your project. Use this endpoint to register a
        /// new platform where your users will run your application which will interact
        /// with the Appwrite API.
        /// </para>
        /// </summary>
        public Task<Models.PlatformWeb> CreateWebPlatform(string platformId, string name, string hostname)
        {
            var apiPath = "/project/platforms/web";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "platformId", platformId },
                { "name", name },
                { "hostname", hostname }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformWeb Convert(Dictionary<string, object> it)
            {
                return Models.PlatformWeb.From(map: it);
            }

            return _client.Call<Models.PlatformWeb>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a web platform by its unique ID. Use this endpoint to update the
        /// platform's name or hostname.
        /// </para>
        /// </summary>
        public Task<Models.PlatformWeb> UpdateWebPlatform(string platformId, string name, string hostname)
        {
            if (platformId == "")
            {
                throw new AppwriteException("Missing required parameter: \"platformId\"");
            }

            var apiPath = "/project/platforms/web/{platformId}"
                .Replace("{platformId}", Client.EncodePath(platformId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "hostname", hostname }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformWeb Convert(Dictionary<string, object> it)
            {
                return Models.PlatformWeb.From(map: it);
            }

            return _client.Call<Models.PlatformWeb>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new Windows platform for your project. Use this endpoint to
        /// register a new Windows platform where your users will run your application
        /// which will interact with the Appwrite API.
        /// </para>
        /// </summary>
        public Task<Models.PlatformWindows> CreateWindowsPlatform(string platformId, string name, string packageIdentifierName)
        {
            var apiPath = "/project/platforms/windows";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "platformId", platformId },
                { "name", name },
                { "packageIdentifierName", packageIdentifierName }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformWindows Convert(Dictionary<string, object> it)
            {
                return Models.PlatformWindows.From(map: it);
            }

            return _client.Call<Models.PlatformWindows>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a Windows platform by its unique ID. Use this endpoint to update the
        /// platform's name or package identifier name.
        /// </para>
        /// </summary>
        public Task<Models.PlatformWindows> UpdateWindowsPlatform(string platformId, string name, string packageIdentifierName)
        {
            if (platformId == "")
            {
                throw new AppwriteException("Missing required parameter: \"platformId\"");
            }

            var apiPath = "/project/platforms/windows/{platformId}"
                .Replace("{platformId}", Client.EncodePath(platformId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "packageIdentifierName", packageIdentifierName }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PlatformWindows Convert(Dictionary<string, object> it)
            {
                return Models.PlatformWindows.From(map: it);
            }

            return _client.Call<Models.PlatformWindows>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a platform by its unique ID. This endpoint returns the platform's
        /// details, including its name, type, and key configurations.
        /// </para>
        /// </summary>
        public Task<object> GetPlatform(string platformId)
        {
            if (platformId == "")
            {
                throw new AppwriteException("Missing required parameter: \"platformId\"");
            }

            var apiPath = "/project/platforms/{platformId}"
                .Replace("{platformId}", Client.EncodePath(platformId));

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
                if (it.TryGetValue("type", out var typeValue1) && typeValue1?.ToString() == "web")
                {
                    return Appwrite.Models.PlatformWeb.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue2) && typeValue2?.ToString() == "apple")
                {
                    return Appwrite.Models.PlatformApple.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue3) && typeValue3?.ToString() == "android")
                {
                    return Appwrite.Models.PlatformAndroid.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue4) && typeValue4?.ToString() == "windows")
                {
                    return Appwrite.Models.PlatformWindows.From(map: it);
                }
                if (it.TryGetValue("type", out var typeValue5) && typeValue5?.ToString() == "linux")
                {
                    return Appwrite.Models.PlatformLinux.From(map: it);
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
        /// Delete a platform by its unique ID. This endpoint removes the platform and
        /// all its configurations from the project.
        /// </para>
        /// </summary>
        public Task<object> DeletePlatform(string platformId)
        {
            if (platformId == "")
            {
                throw new AppwriteException("Missing required parameter: \"platformId\"");
            }

            var apiPath = "/project/platforms/{platformId}"
                .Replace("{platformId}", Client.EncodePath(platformId));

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
        /// Get a list of all project policies and their current configuration.
        /// </para>
        /// </summary>
        public Task<Models.PolicyList> ListPolicies(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/policies";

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


            static Models.PolicyList Convert(Dictionary<string, object> it)
            {
                return Models.PolicyList.From(map: it);
            }

            return _client.Call<Models.PolicyList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update whether account devices are enabled for the project. When enabled, a
        /// browser can create an account device that holds multiple sessions and
        /// switch between them. When disabled, account devices can no longer be
        /// created, so each browser is limited to a single active session.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateAccountDevicesPolicy(bool enabled)
        {
            var apiPath = "/project/policies/account-devices";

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Configures if aliased emails such as subaddresses and emails with suffixes
        /// are denied during new users sign-ups and email updates.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateDenyAliasedEmailPolicy(bool enabled)
        {
            var apiPath = "/project/policies/deny-aliased-email";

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Configures if only corporate email addresses (non-free and non-disposable
        /// domains) are allowed during new user sign-ups and email updates.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateDenyCorporateEmailPolicy(bool enabled)
        {
            var apiPath = "/project/policies/deny-corporate-email";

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Configures if disposable emails from known temporary domains are denied
        /// during new users sign-ups and email updates.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateDenyDisposableEmailPolicy(bool enabled)
        {
            var apiPath = "/project/policies/deny-disposable-email";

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Configures if emails from free providers such as Gmail or Yahoo are denied
        /// during new users sign-ups and email updates.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateDenyFreeEmailPolicy(bool enabled)
        {
            var apiPath = "/project/policies/deny-free-email";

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Configures if guests, connections without a signed-in user, may subscribe
        /// to realtime channels. When enabled, a guest can still connect and sign in
        /// over the connection, but cannot subscribe until it does.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateDenyRealtimeGuestsPolicy(bool enabled)
        {
            var apiPath = "/project/policies/deny-realtime-guests";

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Updating this policy allows you to control if team members can see other
        /// members information. When enabled, all team members can see ID, name,
        /// email, phone number, and MFA status of other members..
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateMembershipPrivacyPolicy(bool? userId = null, bool? userEmail = null, bool? userPhone = null, bool? userName = null, bool? userMFA = null, bool? userAccessedAt = null)
        {
            var apiPath = "/project/policies/membership-privacy";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "userEmail", userEmail },
                { "userPhone", userPhone },
                { "userName", userName },
                { "userMFA", userMFA },
                { "userAccessedAt", userAccessedAt }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Updating this policy allows you to control which factors users can use to
        /// complete an MFA challenge. Disabled factors cannot be used to create a
        /// challenge and are reported as unavailable when listing factors. The custom
        /// factor is disabled by default; enable it to deliver challenge codes through
        /// your own channel. Recovery codes always remain available as a fallback.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateMFAFactorsPolicy(bool? totp = null, bool? email = null, bool? phone = null, bool? custom = null)
        {
            var apiPath = "/project/policies/mfa-factors";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "totp", totp },
                { "email", email },
                { "phone", phone },
                { "custom", custom }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Set the relying party ID passkeys are bound to: the domain of your
        /// application. Passkeys work on the project's web platforms on that domain or
        /// its subdomains, and on the domain itself for Apple apps. A localhost web
        /// platform enables passkeys for local development without a relying party ID.
        /// The relying party ID cannot change while users have passkeys, and any
        /// change invalidates ceremonies in progress.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdatePasskeyPolicy(string rpId)
        {
            var apiPath = "/project/policies/passkey";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "rpId", rpId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Updating this policy allows you to control if new passwords are checked
        /// against most common passwords dictionary. When enabled, and user changes
        /// their password, password must not be contained in the dictionary.
        /// 
        /// Custom denyList entries use case-sensitive equality and apply only while
        /// this policy is enabled. Omit denyList or pass null to preserve it, pass an
        /// array to replace it, or pass [] to clear it. Entries are stored without
        /// trimming or deduplication. Existing passwords remain valid for sign-in and
        /// password confirmation. The combined serialized project authentication
        /// configuration must fit within 16,384 characters, even when each list meets
        /// its entry limits.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdatePasswordDictionaryPolicy(bool enabled, List<string>? denyList = null)
        {
            var apiPath = "/project/policies/password-dictionary";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "enabled", enabled },
                { "denyList", denyList }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Updates one of password strength policies. Based on total length
        /// configured, previous password hashes are stored, and users cannot choose a
        /// new password that is already stored in the passwird history list, when
        /// updating an user password, or setting new one through password recovery.
        /// 
        /// Keep in mind, while password history policy is disabled, the history is not
        /// being stored. Enabling the policy will not have any history on existing
        /// users, and it will only start to collect and enforce the policy on password
        /// changes since the policy is enabled.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdatePasswordHistoryPolicy(long total)
        {
            var apiPath = "/project/policies/password-history";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Updating this policy allows you to control if password strength is checked
        /// against personal data. When enabled, and user sets or changes their
        /// password, the password must not contain user ID, name, email or phone
        /// number.
        /// 
        /// Custom denyList entries use case-insensitive substring matching and apply
        /// only while this policy is enabled. Omit denyList or pass null to preserve
        /// it, pass an array to replace it, or pass [] to clear it. Entries are stored
        /// without trimming or deduplication. Existing passwords remain valid for
        /// sign-in and password confirmation. The combined serialized project
        /// authentication configuration must fit within 16,384 characters, even when
        /// each list meets its entry limits.
        /// Password recovery also checks the recovered user profile, closing the
        /// previous gap in profile-based personal-data validation.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdatePasswordPersonalDataPolicy(bool enabled, List<string>? denyList = null)
        {
            var apiPath = "/project/policies/password-personal-data";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "enabled", enabled },
                { "denyList", denyList }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Updating this policy allows you to control if passwords are checked against
        /// the Have I Been Pwned breach database. When enabled, every password a user
        /// signs up, signs in or resets with is checked and the result is recorded on
        /// the user as `passwordPwned`. On its own the policy only records. Enable
        /// `users` to reject a breached password when a user signs up or sets a new
        /// password, and `sessions` to refuse a sign-in with a breached password until
        /// it is reset. Only the first five characters of the password hash are ever
        /// shared with the service. Options left out keep their current value.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdatePasswordPwnedPolicy(bool? enabled = null, bool? sessions = null, bool? users = null)
        {
            var apiPath = "/project/policies/password-pwned";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "enabled", enabled },
                { "sessions", sessions },
                { "users", users }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Require a password reset when an email/password sign-in uses a password
        /// older than the configured maximum age. Options left out keep their current
        /// value.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdatePasswordRotationPolicy(bool? enabled = null, long? maxAge = null)
        {
            var apiPath = "/project/policies/password-rotation";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "enabled", enabled },
                { "maxAge", maxAge }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the password strength requirements for users in the project.
        /// </para>
        /// </summary>
        public Task<Models.PolicyPasswordStrength> UpdatePasswordStrengthPolicy(long? min = null, bool? uppercase = null, bool? lowercase = null, bool? number = null, bool? symbols = null)
        {
            var apiPath = "/project/policies/password-strength";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "min", min },
                { "uppercase", uppercase },
                { "lowercase", lowercase },
                { "number", number },
                { "symbols", symbols }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.PolicyPasswordStrength Convert(Dictionary<string, object> it)
            {
                return Models.PolicyPasswordStrength.From(map: it);
            }

            return _client.Call<Models.PolicyPasswordStrength>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Updating this policy allows you to control if email alert is sent upon
        /// session creation. When enabled, and user signs into their account, they
        /// will be sent an email notification. There is an exception, the first
        /// session after a new sign up does not trigger an alert, even if the policy
        /// is enabled.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateSessionAlertPolicy(bool enabled)
        {
            var apiPath = "/project/policies/session-alert";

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update maximum duration how long sessions created within a project should
        /// stay active for.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateSessionDurationPolicy(long duration)
        {
            var apiPath = "/project/policies/session-duration";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "duration", duration }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Updating this policy allows you to control if existing sessions should be
        /// invalidated when a password of a user is changed. When enabled, and user
        /// changes their password, they will be logged out of all their devices.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateSessionInvalidationPolicy(bool enabled)
        {
            var apiPath = "/project/policies/session-invalidation";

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the maximum number of sessions allowed per user. When the limit is
        /// hit, the oldest session will be deleted to make room for new one.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateSessionLimitPolicy(long total)
        {
            var apiPath = "/project/policies/session-limit";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the maximum number of users in the project. When the limit is hit or
        /// amount of existing users already exceeded the limit, all users remain
        /// active, but new user sign up will be prohibited.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateUserLimitPolicy(long total)
        {
            var apiPath = "/project/policies/user-limit";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a policy by its unique ID. This endpoint returns the current
        /// configuration for the requested project policy.
        /// </para>
        /// </summary>
        public Task<object> GetPolicy(Appwrite.Enums.ProjectPolicyId policyId)
        {
            var apiPath = "/project/policies/{policyId}"
                .Replace("{policyId}", Client.EncodePath(policyId.Value));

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
                if (it.TryGetValue("$id", out var idValue1) && idValue1?.ToString() == "password-dictionary")
                {
                    return Appwrite.Models.PolicyPasswordDictionary.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue2) && idValue2?.ToString() == "password-history")
                {
                    return Appwrite.Models.PolicyPasswordHistory.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue3) && idValue3?.ToString() == "password-strength")
                {
                    return Appwrite.Models.PolicyPasswordStrength.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue4) && idValue4?.ToString() == "password-personal-data")
                {
                    return Appwrite.Models.PolicyPasswordPersonalData.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue5) && idValue5?.ToString() == "password-pwned")
                {
                    return Appwrite.Models.PolicyPasswordPwned.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue6) && idValue6?.ToString() == "password-rotation")
                {
                    return Appwrite.Models.PolicyPasswordRotation.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue7) && idValue7?.ToString() == "session-alert")
                {
                    return Appwrite.Models.PolicySessionAlert.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue8) && idValue8?.ToString() == "session-duration")
                {
                    return Appwrite.Models.PolicySessionDuration.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue9) && idValue9?.ToString() == "session-invalidation")
                {
                    return Appwrite.Models.PolicySessionInvalidation.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue10) && idValue10?.ToString() == "session-limit")
                {
                    return Appwrite.Models.PolicySessionLimit.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue11) && idValue11?.ToString() == "user-limit")
                {
                    return Appwrite.Models.PolicyUserLimit.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue12) && idValue12?.ToString() == "membership-privacy")
                {
                    return Appwrite.Models.PolicyMembershipPrivacy.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue13) && idValue13?.ToString() == "mfa-factors")
                {
                    return Appwrite.Models.PolicyMfaFactors.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue14) && idValue14?.ToString() == "deny-aliased-email")
                {
                    return Appwrite.Models.PolicyDenyAliasedEmail.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue15) && idValue15?.ToString() == "deny-disposable-email")
                {
                    return Appwrite.Models.PolicyDenyDisposableEmail.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue16) && idValue16?.ToString() == "deny-free-email")
                {
                    return Appwrite.Models.PolicyDenyFreeEmail.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue17) && idValue17?.ToString() == "deny-corporate-email")
                {
                    return Appwrite.Models.PolicyDenyCorporateEmail.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue18) && idValue18?.ToString() == "deny-realtime-guests")
                {
                    return Appwrite.Models.PolicyDenyRealtimeGuests.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue19) && idValue19?.ToString() == "passkey")
                {
                    return Appwrite.Models.PolicyPasskey.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue20) && idValue20?.ToString() == "account-devices")
                {
                    return Appwrite.Models.PolicyAccountDevices.From(map: it);
                }
                if (it.TryGetValue("$id", out var idValue21) && idValue21?.ToString() == "ai-data")
                {
                    return Appwrite.Models.PolicyAiData.From(map: it);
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
        /// Get the project preferences. Preferences are a key-value object stored on
        /// the project for anyone working on it.
        /// </para>
        /// </summary>
        public Task<Models.Preferences> GetPrefs()
        {
            var apiPath = "/project/prefs";

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Preferences Convert(Dictionary<string, object> it)
            {
                return Models.Preferences.From(map: it);
            }

            return _client.Call<Models.Preferences>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the project preferences. The object you pass is stored as is and
        /// replaces any previous value. The maximum allowed prefs size is 64kB and
        /// throws an error if exceeded.
        /// </para>
        /// </summary>
        public Task<Models.Preferences> UpdatePrefs(object prefs)
        {
            var apiPath = "/project/prefs";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "prefs", prefs }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Preferences Convert(Dictionary<string, object> it)
            {
                return Models.Preferences.From(map: it);
            }

            return _client.Call<Models.Preferences>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update properties of a specific protocol. Use this endpoint to enable or
        /// disable a protocol in your project. 
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateProtocol(Appwrite.Enums.ProjectProtocolId protocolId, bool enabled)
        {
            var apiPath = "/project/protocols/{protocolId}"
                .Replace("{protocolId}", Client.EncodePath(protocolId.Value));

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update properties of a specific service. Use this endpoint to enable or
        /// disable a service in your project. 
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateService(Appwrite.Enums.ProjectServiceId serviceId, bool enabled)
        {
            var apiPath = "/project/services/{serviceId}"
                .Replace("{serviceId}", Client.EncodePath(serviceId.Value));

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


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete all sessions in the project. Any session created before this request
        /// will be invalidated immediately: users will be signed out of every active
        /// client (web, mobile, server SDKs, JWTs), and will be able to sign in again
        /// afterwards. API keys are not affected by this action.
        /// </para>
        /// </summary>
        public Task<object> DeleteSessions()
        {
            var apiPath = "/project/sessions";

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
        /// Update the SMTP configuration for your project. Use this endpoint to
        /// configure your project's SMTP provider with your custom settings for
        /// sending transactional emails.
        /// </para>
        /// </summary>
        public Task<Models.Project> UpdateSMTP(string? host = null, long? port = null, string? username = null, string? password = null, string? senderEmail = null, string? senderName = null, string? replyToEmail = null, string? replyToName = null, Appwrite.Enums.ProjectSMTPSecure? secure = null, bool? enabled = null)
        {
            var apiPath = "/project/smtp";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "host", host },
                { "port", port },
                { "username", username },
                { "password", password },
                { "senderEmail", senderEmail },
                { "senderName", senderName },
                { "replyToEmail", replyToEmail },
                { "replyToName", replyToName },
                { "secure", secure?.Value },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Project Convert(Dictionary<string, object> it)
            {
                return Models.Project.From(map: it);
            }

            return _client.Call<Models.Project>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Send a test email to verify SMTP configuration. 
        /// </para>
        /// </summary>
        public Task<object> CreateSMTPTest(List<string> emails)
        {
            var apiPath = "/project/smtp/tests";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "emails", emails }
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
        /// Get a list of all custom email templates configured for the project. This
        /// endpoint returns an array of all configured email templates and their
        /// locales.
        /// </para>
        /// </summary>
        public Task<Models.EmailTemplateList> ListEmailTemplates(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/templates/email";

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


            static Models.EmailTemplateList Convert(Dictionary<string, object> it)
            {
                return Models.EmailTemplateList.From(map: it);
            }

            return _client.Call<Models.EmailTemplateList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a custom email template for the specified locale and type. Use this
        /// endpoint to modify the content of your email templates.
        /// </para>
        /// </summary>
        public Task<Models.EmailTemplate> UpdateEmailTemplate(Appwrite.Enums.ProjectEmailTemplateId templateId, Appwrite.Enums.ProjectEmailTemplateLocale? locale = null, string? subject = null, string? message = null, string? senderName = null, string? senderEmail = null, string? replyToEmail = null, string? replyToName = null)
        {
            var apiPath = "/project/templates/email";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "templateId", templateId?.Value },
                { "locale", locale?.Value },
                { "subject", subject },
                { "message", message },
                { "senderName", senderName },
                { "senderEmail", senderEmail },
                { "replyToEmail", replyToEmail },
                { "replyToName", replyToName }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.EmailTemplate Convert(Dictionary<string, object> it)
            {
                return Models.EmailTemplate.From(map: it);
            }

            return _client.Call<Models.EmailTemplate>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a custom email template for the specified locale and type. This
        /// endpoint returns the template content, subject, and other configuration
        /// details.
        /// </para>
        /// </summary>
        public Task<Models.EmailTemplate> GetEmailTemplate(Appwrite.Enums.ProjectEmailTemplateId templateId, Appwrite.Enums.ProjectEmailTemplateLocale? locale = null)
        {
            var apiPath = "/project/templates/email/{templateId}"
                .Replace("{templateId}", Client.EncodePath(templateId.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "locale", locale?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.EmailTemplate Convert(Dictionary<string, object> it)
            {
                return Models.EmailTemplate.From(map: it);
            }

            return _client.Call<Models.EmailTemplate>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a list of all project environment variables.
        /// </para>
        /// </summary>
        public Task<Models.VariableList> ListVariables(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/variables";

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
        /// Create a new project environment variable. These variables can be accessed
        /// by all functions and sites in the project.
        /// </para>
        /// </summary>
        public Task<Models.Variable> CreateVariable(string variableId, string key, string @value, bool? secret = null, string? description = null)
        {
            var apiPath = "/project/variables";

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
        public Task<Models.Variable> GetVariable(string variableId)
        {
            if (variableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"variableId\"");
            }

            var apiPath = "/project/variables/{variableId}"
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
        public Task<Models.Variable> UpdateVariable(string variableId, string? key = null, string? @value = null, bool? secret = null, string? description = null)
        {
            if (variableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"variableId\"");
            }

            var apiPath = "/project/variables/{variableId}"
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
        public Task<object> DeleteVariable(string variableId)
        {
            if (variableId == "")
            {
                throw new AppwriteException("Missing required parameter: \"variableId\"");
            }

            var apiPath = "/project/variables/{variableId}"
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

        /// <para>
        /// Get a list of video profiles in the current project (`GET
        /// /v1/project/videos/profiles`). Every profile is returned regardless of
        /// codec. Filter with `queries`, for example `Query.equal('codec', ['h264'])`
        /// for one encode ladder, or on `name`, `width`, `height`, `videoBitRate` and
        /// `audioBitRate`. Search with `Query.search()` on the `search` attribute.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.VideoProfileList> ListVideoProfiles(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/project/videos/profiles";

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


            static Models.VideoProfileList Convert(Dictionary<string, object> it)
            {
                return Models.VideoProfileList.From(map: it);
            }

            return _client.Call<Models.VideoProfileList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a video profile (`POST /v1/project/videos/profiles`) describing an
        /// encoding target: output dimensions, video/audio bitrates, and encode codec.
        /// Only codecs enabled on this instance are accepted; the default is `h264`. A
        /// disabled codec is rejected. Creating a profile with the same width, height,
        /// bitrates, and codec fails with `video_profile_already_exists`. Bitrates are
        /// in bits per second and must be multiples of 1000. Renditions are encoded
        /// against a profile.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.VideoProfile> CreateVideoProfile(string profileId, string name, long videoBitRate, long audioBitRate, long width, long height, Appwrite.Enums.VideoCodecId? codec = null)
        {
            var apiPath = "/project/videos/profiles";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "profileId", profileId },
                { "name", name },
                { "videoBitRate", videoBitRate },
                { "audioBitRate", audioBitRate },
                { "width", width },
                { "height", height },
                { "codec", codec?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.VideoProfile Convert(Dictionary<string, object> it)
            {
                return Models.VideoProfile.From(map: it);
            }

            return _client.Call<Models.VideoProfile>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a video profile by its unique ID (`GET
        /// /v1/project/videos/profiles/:profileId`).
        /// 
        /// </para>
        /// </summary>
        public Task<Models.VideoProfile> GetVideoProfile(string profileId)
        {
            if (profileId == "")
            {
                throw new AppwriteException("Missing required parameter: \"profileId\"");
            }

            var apiPath = "/project/videos/profiles/{profileId}"
                .Replace("{profileId}", Client.EncodePath(profileId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.VideoProfile Convert(Dictionary<string, object> it)
            {
                return Models.VideoProfile.From(map: it);
            }

            return _client.Call<Models.VideoProfile>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update a video profile by its unique ID (`PATCH
        /// /v1/project/videos/profiles/:profileId`). Existing renditions are not
        /// re-encoded. Changing the profile onto the same width, height, bitrates, and
        /// codec as another profile fails with `video_profile_already_exists`.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.VideoProfile> UpdateVideoProfile(string profileId, string? name = null, long? videoBitRate = null, long? audioBitRate = null, long? width = null, long? height = null)
        {
            if (profileId == "")
            {
                throw new AppwriteException("Missing required parameter: \"profileId\"");
            }

            var apiPath = "/project/videos/profiles/{profileId}"
                .Replace("{profileId}", Client.EncodePath(profileId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "videoBitRate", videoBitRate },
                { "audioBitRate", audioBitRate },
                { "width", width },
                { "height", height }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.VideoProfile Convert(Dictionary<string, object> it)
            {
                return Models.VideoProfile.From(map: it);
            }

            return _client.Call<Models.VideoProfile>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a video profile by its unique ID (`DELETE
        /// /v1/project/videos/profiles/:profileId`). Renditions already encoded
        /// against it are left in place.
        /// 
        /// </para>
        /// </summary>
        public Task<object> DeleteVideoProfile(string profileId)
        {
            if (profileId == "")
            {
                throw new AppwriteException("Missing required parameter: \"profileId\"");
            }

            var apiPath = "/project/videos/profiles/{profileId}"
                .Replace("{profileId}", Client.EncodePath(profileId));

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
