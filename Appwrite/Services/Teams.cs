using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Teams : Service
    {
        public Teams(Client client) : base(client)
        {
        }

        /// <para>
        /// Get a list of all the teams in which the current user is a member. You can
        /// use the parameters to filter your results.
        /// </para>
        /// </summary>
        public Task<Models.TeamList> List(List<string>? queries = null, string? search = null, bool? total = null)
        {
            var apiPath = "/teams";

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


            static Models.TeamList Convert(Dictionary<string, object> it)
            {
                return Models.TeamList.From(map: it);
            }

            return _client.Call<Models.TeamList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create a new team. The user who creates the team will automatically be
        /// assigned as the owner of the team. Only the users with the owner role can
        /// invite new members, add new owners and delete or update the team.
        /// </para>
        /// </summary>
        public Task<Models.Team> Create(string teamId, string name, List<string>? roles = null)
        {
            var apiPath = "/teams";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "teamId", teamId },
                { "name", name },
                { "roles", roles }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Team Convert(Dictionary<string, object> it)
            {
                return Models.Team.From(map: it);
            }

            return _client.Call<Models.Team>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a team by its ID. All team members have read access for this resource.
        /// </para>
        /// </summary>
        public Task<Models.Team> Get(string teamId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}"
                .Replace("{teamId}", Client.EncodePath(teamId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Team Convert(Dictionary<string, object> it)
            {
                return Models.Team.From(map: it);
            }

            return _client.Call<Models.Team>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update the team's name by its unique ID.
        /// </para>
        /// </summary>
        public Task<Models.Team> UpdateName(string teamId, string name)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}"
                .Replace("{teamId}", Client.EncodePath(teamId));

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


            static Models.Team Convert(Dictionary<string, object> it)
            {
                return Models.Team.From(map: it);
            }

            return _client.Call<Models.Team>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a team using its ID. Only team members with the owner role can
        /// delete the team.
        /// </para>
        /// </summary>
        public Task<object> Delete(string teamId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}"
                .Replace("{teamId}", Client.EncodePath(teamId));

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
        /// List app installations on a team. Any team member can read installations.
        /// </para>
        /// </summary>
        public Task<Models.AppInstallationList> ListInstallations(string teamId, List<string>? queries = null, bool? total = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/installations"
                .Replace("{teamId}", Client.EncodePath(teamId));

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


            static Models.AppInstallationList Convert(Dictionary<string, object> it)
            {
                return Models.AppInstallationList.From(map: it);
            }

            return _client.Call<Models.AppInstallationList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Install an app on a team. When authenticated as a user, only team members
        /// with the owner role can install apps. Requests using an API key or in admin
        /// mode can install apps on any team. The installation is granted the scopes
        /// the app currently requests.
        /// </para>
        /// </summary>
        public Task<Models.AppInstallation> CreateInstallation(string teamId, string appId, string? authorizationDetails = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/installations"
                .Replace("{teamId}", Client.EncodePath(teamId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "appId", appId },
                { "authorizationDetails", authorizationDetails }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AppInstallation Convert(Dictionary<string, object> it)
            {
                return Models.AppInstallation.From(map: it);
            }

            return _client.Call<Models.AppInstallation>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get an app installation on a team by its unique ID. Any team member can
        /// read installations.
        /// </para>
        /// </summary>
        public Task<Models.AppInstallation> GetInstallation(string teamId, string installationId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (installationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"installationId\"");
            }

            var apiPath = "/teams/{teamId}/installations/{installationId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{installationId}", Client.EncodePath(installationId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.AppInstallation Convert(Dictionary<string, object> it)
            {
                return Models.AppInstallation.From(map: it);
            }

            return _client.Call<Models.AppInstallation>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update an app installation on a team. Only team members with the owner role
        /// can update installations. The installation's granted scopes are refreshed
        /// to the scopes the app currently requests; previously issued installation
        /// access tokens are revoked.
        /// </para>
        /// </summary>
        public Task<Models.AppInstallation> UpdateInstallation(string teamId, string installationId, string? authorizationDetails = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (installationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"installationId\"");
            }

            var apiPath = "/teams/{teamId}/installations/{installationId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{installationId}", Client.EncodePath(installationId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "authorizationDetails", authorizationDetails }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.AppInstallation Convert(Dictionary<string, object> it)
            {
                return Models.AppInstallation.From(map: it);
            }

            return _client.Call<Models.AppInstallation>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Uninstall an app from a team by its installation ID. Only team members with
        /// the owner role can remove installations. Previously issued installation
        /// access tokens are revoked.
        /// </para>
        /// </summary>
        public Task<object> DeleteInstallation(string teamId, string installationId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (installationId == "")
            {
                throw new AppwriteException("Missing required parameter: \"installationId\"");
            }

            var apiPath = "/teams/{teamId}/installations/{installationId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{installationId}", Client.EncodePath(installationId));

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
        /// Use this endpoint to list a team's members using the team's ID. All team
        /// members have read access to this endpoint. Hide sensitive attributes from
        /// the response by toggling membership privacy in the Console.
        /// </para>
        /// </summary>
        public Task<Models.MembershipList> ListMemberships(string teamId, List<string>? queries = null, string? search = null, bool? total = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/memberships"
                .Replace("{teamId}", Client.EncodePath(teamId));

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


            static Models.MembershipList Convert(Dictionary<string, object> it)
            {
                return Models.MembershipList.From(map: it);
            }

            return _client.Call<Models.MembershipList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Invite a new member to join your team. Provide an ID for existing users, or
        /// invite unregistered users using an email or phone number. If initiated from
        /// a Client SDK, Appwrite will send an email or sms with a link to join the
        /// team to the invited user, and an account will be created for them if one
        /// doesn't exist. If initiated from a Server SDK, the new member will be added
        /// automatically to the team.
        /// 
        /// You only need to provide one of a user ID, email, or phone number. Appwrite
        /// will prioritize accepting the user ID > email > phone number if you provide
        /// more than one of these parameters.
        /// 
        /// Use the `url` parameter to redirect the user from the invitation email to
        /// your app. After the user is redirected, use the [Update Team Membership
        /// Status](https://appwrite.io/docs/references/cloud/client-web/teams#updateMembershipStatus)
        /// endpoint to allow the user to accept the invitation to the team. 
        /// 
        /// Please note that to avoid a [Redirect
        /// Attack](https://github.com/OWASP/CheatSheetSeries/blob/master/cheatsheets/Unvalidated_Redirects_and_Forwards_Cheat_Sheet.md)
        /// Appwrite will accept the only redirect URLs under the domains you have
        /// added as a platform on the Appwrite Console.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Membership> CreateMembership(string teamId, List<string> roles, string? email = null, string? userId = null, string? phone = null, string? url = null, string? name = null, string? membershipId = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/memberships"
                .Replace("{teamId}", Client.EncodePath(teamId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "email", email },
                { "userId", userId },
                { "phone", phone },
                { "roles", roles },
                { "url", url },
                { "name", name },
                { "membershipId", membershipId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Membership Convert(Dictionary<string, object> it)
            {
                return Models.Membership.From(map: it);
            }

            return _client.Call<Models.Membership>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a team member by the membership unique id. All team members have read
        /// access for this resource. Hide sensitive attributes from the response by
        /// toggling membership privacy in the Console.
        /// </para>
        /// </summary>
        public Task<Models.Membership> GetMembership(string teamId, string membershipId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (membershipId == "")
            {
                throw new AppwriteException("Missing required parameter: \"membershipId\"");
            }

            var apiPath = "/teams/{teamId}/memberships/{membershipId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{membershipId}", Client.EncodePath(membershipId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Membership Convert(Dictionary<string, object> it)
            {
                return Models.Membership.From(map: it);
            }

            return _client.Call<Models.Membership>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Modify the roles of a team member. Only team members with the owner role
        /// have access to this endpoint. Learn more about [roles and
        /// permissions](https://appwrite.io/docs/permissions).
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Membership> UpdateMembership(string teamId, string membershipId, List<string> roles)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (membershipId == "")
            {
                throw new AppwriteException("Missing required parameter: \"membershipId\"");
            }

            var apiPath = "/teams/{teamId}/memberships/{membershipId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{membershipId}", Client.EncodePath(membershipId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "roles", roles }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Membership Convert(Dictionary<string, object> it)
            {
                return Models.Membership.From(map: it);
            }

            return _client.Call<Models.Membership>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// This endpoint allows a user to leave a team or for a team owner to delete
        /// the membership of any other team member. You can also use this endpoint to
        /// delete a user membership even if it is not accepted.
        /// </para>
        /// </summary>
        public Task<object> DeleteMembership(string teamId, string membershipId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (membershipId == "")
            {
                throw new AppwriteException("Missing required parameter: \"membershipId\"");
            }

            var apiPath = "/teams/{teamId}/memberships/{membershipId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{membershipId}", Client.EncodePath(membershipId));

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
        /// Use this endpoint to allow a user to accept an invitation to join a team
        /// after being redirected back to your app from the invitation email received
        /// by the user.
        /// 
        /// If the request is successful, a session for the user is automatically
        /// created.
        /// 
        /// </para>
        /// </summary>
        public Task<Models.Membership> UpdateMembershipStatus(string teamId, string membershipId, string userId, string secret)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (membershipId == "")
            {
                throw new AppwriteException("Missing required parameter: \"membershipId\"");
            }

            var apiPath = "/teams/{teamId}/memberships/{membershipId}/status"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{membershipId}", Client.EncodePath(membershipId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId },
                { "secret", secret }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Membership Convert(Dictionary<string, object> it)
            {
                return Models.Membership.From(map: it);
            }

            return _client.Call<Models.Membership>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get the team's shared preferences by its unique ID. If a preference doesn't
        /// need to be shared by all team members, prefer storing them in [user
        /// preferences](https://appwrite.io/docs/references/cloud/client-web/account#getPrefs).
        /// </para>
        /// </summary>
        public Task<Models.Preferences> GetPrefs(string teamId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/prefs"
                .Replace("{teamId}", Client.EncodePath(teamId));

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
        /// Update the team's preferences by its unique ID. The object you pass is
        /// stored as is and replaces any previous value. The maximum allowed prefs
        /// size is 64kB and throws an error if exceeded.
        /// </para>
        /// </summary>
        public Task<Models.Preferences> UpdatePrefs(string teamId, object prefs)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/prefs"
                .Replace("{teamId}", Client.EncodePath(teamId));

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
        /// List the domains a team claimed for single sign-on, with their verification
        /// status and the TXT record that proves each one.
        /// </para>
        /// </summary>
        public Task<Models.SsoDomainList> ListSSODomains(string teamId, List<string>? queries = null, bool? total = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/sso/domains"
                .Replace("{teamId}", Client.EncodePath(teamId));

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


            static Models.SsoDomainList Convert(Dictionary<string, object> it)
            {
                return Models.SsoDomainList.From(map: it);
            }

            return _client.Call<Models.SsoDomainList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Claim a domain for the team's single sign-on. Prove the team owns it by
        /// adding the TXT record the response names (`recordName` holding
        /// `recordValue`), then verify it with `updateSSODomainStatus`. The team's
        /// identity providers sign in only emails on its verified domains.
        /// </para>
        /// </summary>
        public Task<Models.SsoDomain> CreateSSODomain(string teamId, string domain)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/sso/domains"
                .Replace("{teamId}", Client.EncodePath(teamId));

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


            static Models.SsoDomain Convert(Dictionary<string, object> it)
            {
                return Models.SsoDomain.From(map: it);
            }

            return _client.Call<Models.SsoDomain>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get one of a team's SSO domains, with its verification status and the TXT
        /// record that proves it.
        /// </para>
        /// </summary>
        public Task<Models.SsoDomain> GetSSODomain(string teamId, string domainId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (domainId == "")
            {
                throw new AppwriteException("Missing required parameter: \"domainId\"");
            }

            var apiPath = "/teams/{teamId}/sso/domains/{domainId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{domainId}", Client.EncodePath(domainId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SsoDomain Convert(Dictionary<string, object> it)
            {
                return Models.SsoDomain.From(map: it);
            }

            return _client.Call<Models.SsoDomain>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Release one of a team's SSO domains. The team's identity providers stop
        /// signing in emails on it; people who already joined stay members.
        /// </para>
        /// </summary>
        public Task<object> DeleteSSODomain(string teamId, string domainId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (domainId == "")
            {
                throw new AppwriteException("Missing required parameter: \"domainId\"");
            }

            var apiPath = "/teams/{teamId}/sso/domains/{domainId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{domainId}", Client.EncodePath(domainId));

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
        /// Verify a team's SSO domain: checks the TXT record the domain names
        /// (`recordName` holding `recordValue`), and marks the domain verified when it
        /// is there.
        /// </para>
        /// </summary>
        public Task<Models.SsoDomain> UpdateSSODomainStatus(string teamId, string domainId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (domainId == "")
            {
                throw new AppwriteException("Missing required parameter: \"domainId\"");
            }

            var apiPath = "/teams/{teamId}/sso/domains/{domainId}/status"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{domainId}", Client.EncodePath(domainId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.SsoDomain Convert(Dictionary<string, object> it)
            {
                return Models.SsoDomain.From(map: it);
            }

            return _client.Call<Models.SsoDomain>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List the team's identity providers for single sign-on. Client secrets are
        /// never returned.
        /// </para>
        /// </summary>
        public Task<Models.SsoProviderList> ListSSOProviders(string teamId, List<string>? queries = null, bool? total = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/sso/providers"
                .Replace("{teamId}", Client.EncodePath(teamId));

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


            static Models.SsoProviderList Convert(Dictionary<string, object> it)
            {
                return Models.SsoProviderList.From(map: it);
            }

            return _client.Call<Models.SsoProviderList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Connect an OpenID Connect identity provider to the team for single sign-on.
        /// People with an email on one of the team's verified SSO domains sign in
        /// through it and join the team with its roles. Pass the discovery URL; the
        /// authorization, token and user info URLs override what it publishes. Only
        /// team owners can connect identity providers.
        /// </para>
        /// </summary>
        public Task<Models.SsoProvider> CreateOidcSsoProvider(string teamId, string name, List<string> roles, string clientId, string clientSecret, string? wellKnownURL = null, string? authorizationURL = null, string? tokenURL = null, string? userInfoURL = null, bool? enabled = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/sso/providers/oidc"
                .Replace("{teamId}", Client.EncodePath(teamId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "roles", roles },
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "wellKnownURL", wellKnownURL },
                { "authorizationURL", authorizationURL },
                { "tokenURL", tokenURL },
                { "userInfoURL", userInfoURL },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.SsoProvider Convert(Dictionary<string, object> it)
            {
                return Models.SsoProvider.From(map: it);
            }

            return _client.Call<Models.SsoProvider>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Update one of the team's OpenID Connect identity providers. Omit the client
        /// secret to keep the stored one. Only team owners can change identity
        /// providers.
        /// </para>
        /// </summary>
        public Task<Models.SsoProvider> UpdateOidcSsoProvider(string teamId, string providerId, string name, List<string> roles, string clientId, string? clientSecret = null, string? wellKnownURL = null, string? authorizationURL = null, string? tokenURL = null, string? userInfoURL = null, bool? enabled = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/teams/{teamId}/sso/providers/oidc/{providerId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "roles", roles },
                { "clientId", clientId },
                { "clientSecret", clientSecret },
                { "wellKnownURL", wellKnownURL },
                { "authorizationURL", authorizationURL },
                { "tokenURL", tokenURL },
                { "userInfoURL", userInfoURL },
                { "enabled", enabled }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.SsoProvider Convert(Dictionary<string, object> it)
            {
                return Models.SsoProvider.From(map: it);
            }

            return _client.Call<Models.SsoProvider>(
                method: "PUT",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get one of the team's identity providers for single sign-on. The client
        /// secret is never returned.
        /// </para>
        /// </summary>
        public Task<Models.SsoProvider> GetSSOProvider(string teamId, string providerId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/teams/{teamId}/sso/providers/{providerId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
                .Replace("{providerId}", Client.EncodePath(providerId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SsoProvider Convert(Dictionary<string, object> it)
            {
                return Models.SsoProvider.From(map: it);
            }

            return _client.Call<Models.SsoProvider>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Disconnect one of the team's identity providers. People who joined through
        /// it stay members.
        /// </para>
        /// </summary>
        public Task<object> DeleteSSOProvider(string teamId, string providerId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            if (providerId == "")
            {
                throw new AppwriteException("Missing required parameter: \"providerId\"");
            }

            var apiPath = "/teams/{teamId}/sso/providers/{providerId}"
                .Replace("{teamId}", Client.EncodePath(teamId))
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
        /// Require single sign-on for a team, or stop requiring it. While required,
        /// members with an email on the team's verified domains can reach the team
        /// only on a session from single sign-on. Owners are never required: they can
        /// always sign in with any method, so a broken identity provider cannot lock
        /// the team out. Requiring it needs a verified domain and an enabled identity
        /// provider.
        /// </para>
        /// </summary>
        public Task<Models.Team> UpdateSSORequired(string teamId, bool required)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/teams/{teamId}/sso/required"
                .Replace("{teamId}", Client.EncodePath(teamId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "required", required }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Team Convert(Dictionary<string, object> it)
            {
                return Models.Team.From(map: it);
            }

            return _client.Call<Models.Team>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

    }
}
