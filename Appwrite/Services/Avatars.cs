using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Avatars : Service
    {
        public Avatars(Client client) : base(client)
        {
        }

        /// <para>
        /// You can use this endpoint to show different browser icons to your users.
        /// The code argument receives the browser code as it appears in your user [GET
        /// /account/sessions](https://appwrite.io/docs/references/cloud/client-web/account#getSessions)
        /// endpoint. Use width, height and quality arguments to change the output
        /// settings.
        /// 
        /// When one dimension is specified and the other is 0, the image is scaled
        /// with preserved aspect ratio. If both dimensions are 0, the API provides an
        /// image at source quality. If dimensions are not specified, the default size
        /// of image returned is 100x100px.
        /// </para>
        /// </summary>
        public Task<byte[]> GetBrowser(Appwrite.Enums.Browser code, long? width = null, long? height = null, long? quality = null)
        {
            var apiPath = "/avatars/browsers/{code}"
                .Replace("{code}", Client.EncodePath(code.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "width", width },
                { "height", height },
                { "quality", quality }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/png" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// The credit card endpoint will return you the icon of the credit card
        /// provider you need. Use width, height and quality arguments to change the
        /// output settings.
        /// 
        /// When one dimension is specified and the other is 0, the image is scaled
        /// with preserved aspect ratio. If both dimensions are 0, the API provides an
        /// image at source quality. If dimensions are not specified, the default size
        /// of image returned is 100x100px.
        /// 
        /// </para>
        /// </summary>
        public Task<byte[]> GetCreditCard(Appwrite.Enums.CreditCard code, long? width = null, long? height = null, long? quality = null)
        {
            var apiPath = "/avatars/credit-cards/{code}"
                .Replace("{code}", Client.EncodePath(code.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "width", width },
                { "height", height },
                { "quality", quality }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/png" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Use this endpoint to fetch the favorite icon (AKA favicon) of any remote
        /// website URL.
        /// 
        /// This endpoint does not follow HTTP redirects.
        /// </para>
        /// </summary>
        public Task<byte[]> GetFavicon(string url)
        {
            var apiPath = "/avatars/favicon";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "url", url }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/*" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// You can use this endpoint to show different country flags icons to your
        /// users. The code argument receives the 2 letter country code. Use width,
        /// height and quality arguments to change the output settings. Country codes
        /// follow the [ISO 3166-1](https://en.wikipedia.org/wiki/ISO_3166-1) standard.
        /// 
        /// When one dimension is specified and the other is 0, the image is scaled
        /// with preserved aspect ratio. If both dimensions are 0, the API provides an
        /// image at source quality. If dimensions are not specified, the default size
        /// of image returned is 100x100px.
        /// 
        /// </para>
        /// </summary>
        public Task<byte[]> GetFlag(Appwrite.Enums.Flag code, long? width = null, long? height = null, long? quality = null)
        {
            var apiPath = "/avatars/flags/{code}"
                .Replace("{code}", Client.EncodePath(code.Value));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "width", width },
                { "height", height },
                { "quality", quality }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/png" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Use this endpoint to fetch a remote image URL and crop it to any image size
        /// you want. This endpoint is very useful if you need to crop and display
        /// remote images in your app or in case you want to make sure a 3rd party
        /// image is properly served using a TLS protocol.
        /// 
        /// When one dimension is specified and the other is 0, the image is scaled
        /// with preserved aspect ratio. If both dimensions are 0, the API provides an
        /// image at source quality. If dimensions are not specified, the default size
        /// of image returned is 400x400px.
        /// 
        /// This endpoint does not follow HTTP redirects.
        /// </para>
        /// </summary>
        public Task<byte[]> GetImage(string url, long? width = null, long? height = null)
        {
            var apiPath = "/avatars/image";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "url", url },
                { "width", width },
                { "height", height }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/*" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Use this endpoint to show your user initials avatar icon on your website or
        /// app. By default, this route will try to print your logged-in user name or
        /// email initials. You can also overwrite the user name if you pass the 'name'
        /// parameter. If no name is given and no user is logged, an empty avatar will
        /// be returned.
        /// 
        /// You can use the color and background params to change the avatar colors. By
        /// default, a random theme will be selected. The random theme will persist for
        /// the user's initials when reloading the same theme will always return for
        /// the same initials.
        /// 
        /// When one dimension is specified and the other is 0, the image is scaled
        /// with preserved aspect ratio. If both dimensions are 0, the API provides an
        /// image at source quality. If dimensions are not specified, the default size
        /// of image returned is 100x100px.
        /// 
        /// </para>
        /// </summary>
        public Task<byte[]> GetInitials(string? name = null, long? width = null, long? height = null, string? background = null)
        {
            var apiPath = "/avatars/initials";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "name", name },
                { "width", width },
                { "height", height },
                { "background", background }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/png" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Returns the best available profile photo for a user. The endpoint tries
        /// each source in priority order and returns the first successful result: a
        /// custom uploaded photo (see avatars.updatePhoto), OAuth2 identity photo,
        /// Gravatar, Libravatar, Appwrite Initials, built-in static fallback.
        /// 
        /// Passing `userId` — `current()` for the authenticated user — resolves
        /// the photo from everything known about that user: identity photos, email,
        /// and name. An explicit `emailHash` or `name` then overrides just that value,
        /// and the user's remaining sources stay in the chain. Without `userId`,
        /// passing `emailHash` and/or `name` resolves the avatar from those values
        /// alone: the hash is looked up on Gravatar and Libravatar, the name is
        /// rendered as initials, and the session user stays out of the chain so their
        /// own photo never shadows the avatar being asked for. When nothing is passed,
        /// the photo resolves for the currently authenticated user. Emails are only
        /// ever accepted pre-hashed, so no address ends up in a URL.
        /// </para>
        /// </summary>
        public Task<byte[]> GetPhoto(long? width = null, long? height = null, long? quality = null, string? output = null, string? rating = null, string? userId = null, string? emailHash = null, string? name = null)
        {
            var apiPath = "/avatars/photo";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "width", width },
                { "height", height },
                { "quality", quality },
                { "output", output },
                { "rating", rating },
                { "userId", userId },
                { "emailHash", emailHash },
                { "name", name }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/*" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Update the profile photo of the currently authenticated user, or of the
        /// user passed as `userId`. Setting another user's photo needs the
        /// `users.write` scope, so only API keys and Console admins can pass `userId`.
        /// The uploaded image takes priority over every other photo source, including
        /// OAuth2 identity photos, Gravatar, and Libravatar. Updating an already
        /// customized photo replaces it. The image must be at most 5MB and is sent in
        /// a single request.
        /// </para>
        /// </summary>
        public Task<Models.Account> UpdatePhoto(InputFile file, string? userId = null, Action<UploadProgress>? onProgress = null)
        {
            var apiPath = "/avatars/photo";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "file", file },
                { "userId", userId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "multipart/form-data" },
                { "accept", "application/json" }
            };


            static Models.Account Convert(Dictionary<string, object> it)
            {
                return Models.Account.From(map: it);
            }

            string? idParamName = null;

            var paramName = "file";

            return _client.ChunkedUpload(
                apiPath,
                apiHeaders,
                apiParameters,
                Convert,
                paramName,
                idParamName,
                onProgress,
                method: "PUT");
        }

        /// <para>
        /// Delete the profile photo of the currently authenticated user, or of the
        /// user passed as `userId`, and store the built-in static placeholder in its
        /// place. The placeholder is the user's photo from then on, so it takes
        /// priority over every other photo source — OAuth2 identity photos,
        /// Gravatar, Libravatar, and initials — until a new photo is uploaded with
        /// avatars.updatePhoto.
        /// </para>
        /// </summary>
        public Task<object> DeletePhoto(string? userId = null)
        {
            var apiPath = "/avatars/photo";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "userId", userId }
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
        /// Converts a given plain text to a QR code image. You can use the query
        /// parameters to change the size and style of the resulting image.
        /// 
        /// </para>
        /// </summary>
        public Task<byte[]> GetQR(string text, long? size = null, long? margin = null, bool? download = null)
        {
            var apiPath = "/avatars/qr";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "text", text },
                { "size", size },
                { "margin", margin },
                { "download", download }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/png" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Use this endpoint to capture a screenshot of any website URL. This endpoint
        /// uses a headless browser to render the webpage and capture it as an image.
        /// 
        /// You can configure the browser viewport size, theme, user agent,
        /// geolocation, permissions, and more. Capture either just the viewport or the
        /// full page scroll.
        /// 
        /// When width and height are specified, the image is resized accordingly. If
        /// both dimensions are 0, the API provides an image at original size. If
        /// dimensions are not specified, the default viewport size is 1280x720px.
        /// 
        /// Set `output` to `auto` to receive avif or webp when the `Accept` header of
        /// your request supports it, falling back to png.
        /// </para>
        /// </summary>
        public Task<byte[]> GetScreenshot(string url, object? headers = null, long? viewportWidth = null, long? viewportHeight = null, double? scale = null, Appwrite.Enums.BrowserTheme? theme = null, string? userAgent = null, bool? fullpage = null, string? locale = null, Appwrite.Enums.Timezone? timezone = null, double? latitude = null, double? longitude = null, double? accuracy = null, bool? touch = null, List<Appwrite.Enums.BrowserPermission>? permissions = null, long? sleep = null, long? width = null, long? height = null, long? quality = null, Appwrite.Enums.ImageFormat? output = null)
        {
            var apiPath = "/avatars/screenshots";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "url", url },
                { "headers", headers },
                { "viewportWidth", viewportWidth },
                { "viewportHeight", viewportHeight },
                { "scale", scale },
                { "theme", theme?.Value },
                { "userAgent", userAgent },
                { "fullpage", fullpage },
                { "locale", locale },
                { "timezone", timezone?.Value },
                { "latitude", latitude },
                { "longitude", longitude },
                { "accuracy", accuracy },
                { "touch", touch },
                { "permissions", permissions?.Select(e => e.Value).ToList() },
                { "sleep", sleep },
                { "width", width },
                { "height", height },
                { "quality", quality },
                { "output", output?.Value }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/*" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Returns the photo of a team: the uploaded photo (see
        /// avatars.updateTeamPhoto), else the initials of the team name, else a
        /// built-in static placeholder.
        /// </para>
        /// </summary>
        public Task<byte[]> GetTeamPhoto(string teamId, long? width = null, long? height = null, long? quality = null, string? output = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/avatars/teams/{teamId}/photo"
                .Replace("{teamId}", Client.EncodePath(teamId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "width", width },
                { "height", height },
                { "quality", quality },
                { "output", output }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "image/*" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Update the photo of a team. Updating an already customized photo replaces
        /// it. The image must be at most 5MB and is sent in a single request.
        /// </para>
        /// </summary>
        public Task<Models.Team> UpdateTeamPhoto(string teamId, InputFile file, Action<UploadProgress>? onProgress = null)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/avatars/teams/{teamId}/photo"
                .Replace("{teamId}", Client.EncodePath(teamId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "file", file }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "multipart/form-data" },
                { "accept", "application/json" }
            };


            static Models.Team Convert(Dictionary<string, object> it)
            {
                return Models.Team.From(map: it);
            }

            string? idParamName = null;

            var paramName = "file";

            return _client.ChunkedUpload(
                apiPath,
                apiHeaders,
                apiParameters,
                Convert,
                paramName,
                idParamName,
                onProgress,
                method: "PUT");
        }

        /// <para>
        /// Delete the photo of a team and store the built-in static placeholder in its
        /// place. The placeholder is the team's photo from then on, so it takes
        /// priority over the initials of the team name until a new photo is uploaded
        /// with avatars.updateTeamPhoto.
        /// </para>
        /// </summary>
        public Task<object> DeleteTeamPhoto(string teamId)
        {
            if (teamId == "")
            {
                throw new AppwriteException("Missing required parameter: \"teamId\"");
            }

            var apiPath = "/avatars/teams/{teamId}/photo"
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

    }
}
