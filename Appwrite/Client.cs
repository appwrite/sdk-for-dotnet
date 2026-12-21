using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Appwrite.Converters;
using Appwrite.Extensions;
using Appwrite.Models;

namespace Appwrite
{
    public class Client
    {
        /// <summary>The ActivitySource name used for SDK request tracing.</summary>
        public const string ActivitySourceName = "Appwrite";

        private static readonly ActivitySource RequestActivitySource = new ActivitySource(ActivitySourceName);

        /// <summary>Raised for each server warning. Warning text is not included in tracing activities.</summary>
        public event Action<string>? WarningReceived;

        public string Endpoint => _endpoint;
        public Dictionary<string, string> Config => _config;

        public string GetConfig(string key)
        {
            return _config.TryGetValue(key, out var value) ? value : "";
        }

        /// <summary>
        /// Encodes a value as one path segment. Everything but letters, digits
        /// and -_.!~*'() is escaped, as encodeURIComponent does, so a value
        /// fills exactly the segment it replaces.
        /// </summary>
        internal static string EncodePath(string? value)
        {
            if (value == "." || value == "..")
             throw new AppwriteException("Path parameter cannot be \".\" or \"..\"");   

            return Uri.EscapeDataString(value ?? string.Empty)
                .Replace("%21", "!")
                .Replace("%2A", "*")
                .Replace("%27", "'")
                .Replace("%28", "(")
                .Replace("%29", ")");
        }

        private HttpClient _http;
        private HttpClient _httpForRedirect;
        private readonly Dictionary<string, string> _headers;
        private readonly Dictionary<string, string> _config;
        private string _endpoint;

        private static readonly int ChunkSize = 5 * 1024 * 1024;
        private static readonly int MaxConcurrentUploads = 8;

        public static JsonSerializerOptions DeserializerOptions { get; set; } = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true,
            Converters =
            {
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                new ValueClassConverter(),
                new ObjectToInferredTypesConverter()
            }
        };

        public static JsonSerializerOptions SerializerOptions { get; set; } = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters =
            {
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                new ValueClassConverter(),
                new ObjectToInferredTypesConverter()
            }
        };

        public Client(
            string endpoint = "https://cloud.appwrite.io/v1",
            bool selfSigned = false,
            HttpClient? http = null,
            HttpClient? httpForRedirect = null)
        {
            _endpoint = endpoint;
            _http = http ?? new HttpClient(CreateHandler());

            _httpForRedirect = httpForRedirect ?? new HttpClient(CreateHandler());

            _headers = new Dictionary<string, string>()
            {
                { "content-type", "application/json" },
                { "user-agent", $"AppwriteDotNetSDK/12.1.0 ({System.Environment.OSVersion.Platform}; {System.Environment.OSVersion.VersionString})"},
                { "x-sdk-name", ".NET" },
                { "x-sdk-platform", "server" },
                { "x-sdk-language", "dotnet" },
                { "x-sdk-version", "12.1.0"},
                { "X-Appwrite-Response-Format", "2.7.2" }
            };

            _config = new Dictionary<string, string>();

            if (selfSigned) SetSelfSigned(true);
        }

        public Client SetSelfSigned(bool selfSigned)
        {
            var handler = CreateHandler();
            if (selfSigned) handler.ServerCertificateCustomValidationCallback = (request, cert, chain, errors) => true;

            _http = new HttpClient(handler);

            return this;
        }

        /// <summary>
        /// Calls follow no redirects, which would carry the API key to wherever
        /// they point, and keep no cookies, which would carry one caller's
        /// session into the next call made on this client.
        /// </summary>
        private static HttpClientHandler CreateHandler()
        {
            return new HttpClientHandler()
            {
                AllowAutoRedirect = false,
                UseCookies = false
            };
        }

        private static Activity? StartRequestActivity(string operationName, string method)
        {
            var parent = Activity.Current;
            if (parent != null && parent.IdFormat != ActivityIdFormat.W3C) return null;

            var parentContext = parent == null
                ? default
                : new ActivityContext(parent.TraceId, parent.SpanId, parent.ActivityTraceFlags);
            var activity = RequestActivitySource.StartActivity(operationName, ActivityKind.Client, parentContext);
            if (activity != null) activity.SetTag("http.request.method", GetSafeMethod(method));

            return activity;
        }

        private static string GetSafeMethod(string method)
        {
            switch (method.ToUpperInvariant())
            {
                case "GET":
                case "POST":
                case "PUT":
                case "PATCH":
                case "DELETE":
                case "HEAD":
                case "OPTIONS":
                    return method.ToUpperInvariant();
                default:
                    return "OTHER";
            }
        }

        private static void SetRequestOutcome(Activity? activity, string outcome)
        {
            if (activity == null) return;

            activity.SetTag("appwrite.outcome", outcome);
        }

        public Client SetEndpoint(string endpoint)
        {
            if (endpoint == null) throw new ArgumentNullException(nameof(endpoint));
            if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                || string.IsNullOrWhiteSpace(uri.Host))
                throw new ArgumentException("Endpoint must be a valid absolute HTTP or HTTPS URL.", nameof(endpoint));

            _endpoint = endpoint;
            return this;
        }

        /// <summary>Your project ID</summary>
        public Client SetProject(string value)
        {
            _config["project"] = value;

            return this;
        }

        /// <summary>Your secret API key</summary>
        public Client SetKey(string value)
        {
            _config["key"] = value;
            AddHeader("X-Appwrite-Key", value);

            return this;
        }

        /// <summary>Your organization ID</summary>
        public Client SetOrganization(string value)
        {
            _config["organization"] = value;
            AddHeader("X-Appwrite-Organization", value);

            return this;
        }

        /// <summary>Your secret JSON Web Token</summary>
        public Client SetJWT(string value)
        {
            _config["jWT"] = value;
            AddHeader("X-Appwrite-JWT", value);

            return this;
        }

        /// <summary>The OAuth access token to authenticate with</summary>
        public Client SetBearer(string value)
        {
            _config["bearer"] = value;
            AddHeader("Authorization", "Bearer " + value);

            return this;
        }

        public Client SetLocale(string value)
        {
            _config["locale"] = value;
            AddHeader("X-Appwrite-Locale", value);

            return this;
        }

        /// <summary>The ID of the project environment to act in, alongside the project ID. Used with Appwrite Cloud projects that have environments.</summary>
        public Client SetEnvironment(string value)
        {
            _config["environment"] = value;
            AddHeader("X-Appwrite-Environment", value);

            return this;
        }

        /// <summary>The user session to authenticate with</summary>
        public Client SetSession(string value)
        {
            _config["session"] = value;
            AddHeader("X-Appwrite-Session", value);

            return this;
        }

        /// <summary>The user agent string of the client that made the request</summary>
        public Client SetForwardedUserAgent(string value)
        {
            _config["forwardedUserAgent"] = value;
            AddHeader("X-Forwarded-User-Agent", value);

            return this;
        }

        /// <summary>The user cookie to authenticate with. Used by SDKs that forward an incoming Cookie header in server-side runtimes.</summary>
        public Client SetCookie(string value)
        {
            _config["cookie"] = value;
            AddHeader("Cookie", value);

            return this;
        }

        /// <summary>Impersonate a user by ID</summary>
        public Client SetImpersonateUserId(string value)
        {
            _config["impersonateUserId"] = value;
            AddHeader("X-Appwrite-Impersonate-User-Id", value);

            return this;
        }

        /// <summary>Impersonate a user by email</summary>
        public Client SetImpersonateUserEmail(string value)
        {
            _config["impersonateUserEmail"] = value;
            AddHeader("X-Appwrite-Impersonate-User-Email", value);

            return this;
        }

        /// <summary>Impersonate a user by phone</summary>
        public Client SetImpersonateUserPhone(string value)
        {
            _config["impersonateUserPhone"] = value;
            AddHeader("X-Appwrite-Impersonate-User-Phone", value);

            return this;
        }

        public Client AddHeader(string key, string value)
        {
            _headers.Add(key, value);

            return this;
        }

        public Dictionary<string, string> GetHeaders()
        {
            return new Dictionary<string, string>(_headers);
        }

        private HttpRequestMessage PrepareRequest(
            string method,
            string path,
            Dictionary<string, string> headers,
            Dictionary<string, object?> parameters)
        {
            foreach (var key in parameters.Keys.ToList())
            {
                parameters[key] = Query.Flatten(parameters[key]);
            }

            var methodGet = "GET".Equals(method, StringComparison.OrdinalIgnoreCase);

            var queryString = methodGet && parameters.Count > 0 ?
                (path.Contains("?") ? "&" : "?") + parameters.ToQueryString() :
                string.Empty;

            var request = new HttpRequestMessage(
                new HttpMethod(method),
                _endpoint + path + queryString);

            if (headers.TryGetValue("content-type", out var contentType) &&
                "multipart/form-data".Equals(contentType, StringComparison.OrdinalIgnoreCase))
            {
                var form = new MultipartFormDataContent();

                foreach (var parameter in parameters)
                {
                    if (parameter.Value == null) continue;
                    if (parameter.Value is MultipartFormDataContent fileContent) form.Add(fileContent.First()!);
                    else if (parameter.Value is System.Collections.IDictionary)
                    {
                        form.Add(new StringContent(JsonSerializer.Serialize(parameter.Value, SerializerOptions)), parameter.Key);
                    }
                    else if (parameter.Value is IEnumerable<object> enumerable)
                    {
                        var list = new List<object>(enumerable);
                        for (int index = 0; index < list.Count; index++)
                        {
                            form.Add(new StringContent(list[index]?.ToString() ?? string.Empty), $"{parameter.Key}[{index}]");
                        }
                    }
                    else
                    {
                        form.Add(new StringContent(parameter.Value?.ToString() ?? string.Empty), parameter.Key);
                    }
                }
                request.Content = form;

            }
            else if (!methodGet)
            {
                string body = parameters.ToJson();

                request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            }

            foreach (var header in _headers)
            {
                if (header.Key.Equals("content-type", StringComparison.OrdinalIgnoreCase))
                {
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(header.Value));
                }
                else
                {
                    if (request.Headers.Contains(header.Key)) request.Headers.Remove(header.Key);
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            foreach (var header in headers)
            {
                if (header.Key.Equals("content-type", StringComparison.OrdinalIgnoreCase))
                {
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(header.Value));
                }
                else if (header.Key.Equals("content-range", StringComparison.OrdinalIgnoreCase))
                {
                    request.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
                else
                {
                    if (request.Headers.Contains(header.Key)) request.Headers.Remove(header.Key);
                    request.Headers.Add(header.Key, header.Value);
                }
            }

            return request;
        }

        public async Task<String> Redirect(
            string method,
            string path,
            Dictionary<string, string> headers,
            Dictionary<string, object?> parameters)
        {
            var activity = StartRequestActivity("appwrite.redirect", method);

            try
            {
                var request = this.PrepareRequest(method, path, headers, parameters);
                HttpResponseMessage? httpResponse = null;
                try
                {
                    httpResponse = await _httpForRedirect.SendAsync(request);
                    var statusCode = (int)httpResponse.StatusCode;
                    activity?.SetTag("http.response.status_code", statusCode);

                    if (httpResponse.Headers.TryGetValues("x-appwrite-warning", out var warnings))
                    {
                        activity?.SetTag("appwrite.response.warning", true);
                        foreach (var warning in warnings)
                        {
                            WarningReceived?.Invoke(warning);
                        }
                    }

                    if (statusCode >= 400)
                    {
                        activity?.SetTag("appwrite.outcome", "http_error");
                        activity?.SetStatus(ActivityStatusCode.Error);

                        var text = await httpResponse.Content.ReadAsStringAsync();
                        var message = "";
                        var type = "";

                        string contentType = string.Empty;
                        if (httpResponse.Content.Headers.TryGetValues("Content-Type", out var contentTypes))
                            contentType = contentTypes.FirstOrDefault() ?? string.Empty;

                        if (contentType.Contains("application/json"))
                        {
                            try
                            {
                                using var errorDoc = JsonDocument.Parse(text);
                                message = errorDoc.RootElement.GetProperty("message").GetString() ?? "";
                                if (errorDoc.RootElement.TryGetProperty("type", out var typeElement))
                                    type = typeElement.GetString() ?? "";
                            }
                            catch
                            {
                                message = text;
                            }
                        }
                        else
                        {
                            message = text;
                        }

                        throw new AppwriteException(message, statusCode, type, text);
                    }

                    SetRequestOutcome(activity, "success");
                    return httpResponse.Headers.Location?.OriginalString ?? string.Empty;
                }
                finally
                {
                    try
                    {
                        httpResponse?.Dispose();
                    }
                    finally
                    {
                        request.Dispose();
                    }
                }
            }
            catch (HttpRequestException)
            {
                SetRequestOutcome(activity, "transport_error");
                activity?.SetStatus(ActivityStatusCode.Error);
                throw;
            }
            catch (OperationCanceledException)
            {
                SetRequestOutcome(activity, "transport_error");
                activity?.SetStatus(ActivityStatusCode.Error);
                throw;
            }
            catch
            {
                if (activity?.GetTagItem("appwrite.outcome") == null) SetRequestOutcome(activity, "error");
                activity?.SetStatus(ActivityStatusCode.Error);

                throw;
            }
            finally
            {
                activity?.Stop();
            }
        }

        public Task<Dictionary<string, object?>> Call(
            string method,
            string path,
            Dictionary<string, string> headers,
            Dictionary<string, object?> parameters)
        {
            return Call<Dictionary<string, object?>>(method, path, headers, parameters);
        }

        public async Task<T> Call<T>(
            string method,
            string path,
            Dictionary<string, string> headers,
            Dictionary<string, object?> parameters,
            Func<Dictionary<string, object>, T>? convert = null) where T : class
        {
            var activity = StartRequestActivity("appwrite.request", method);

            try
            {
                var request = this.PrepareRequest(method, path, headers, parameters);
                HttpResponseMessage? response = null;
                try
                {
                    response = await _http.SendAsync(request);
                    var statusCode = (int)response.StatusCode;
                    activity?.SetTag("http.response.status_code", statusCode);

                    if (response.Headers.TryGetValues("x-appwrite-warning", out var warnings))
                    {
                        activity?.SetTag("appwrite.response.warning", true);
                        foreach (var warning in warnings)
                        {
                            WarningReceived?.Invoke(warning);
                        }
                    }

                    string contentType = string.Empty;
                    if (response.Content.Headers.TryGetValues("Content-Type", out var contentTypes))
                        contentType = contentTypes.FirstOrDefault() ?? string.Empty;

                    var isJson = contentType.Contains("application/json");

                    if (statusCode >= 300 && statusCode < 400)
                    {
                        SetRequestOutcome(activity, "http_error");
                        activity?.SetStatus(ActivityStatusCode.Error);
                        var location = response.Headers.Location?.OriginalString ?? "";
                        var body = await response.Content.ReadAsStringAsync();

                        throw new AppwriteException($"Redirect to {location} not followed", statusCode, "", body);
                    }

                    if (statusCode >= 400)
                    {
                        SetRequestOutcome(activity, "http_error");
                        activity?.SetStatus(ActivityStatusCode.Error);
                        var text = await response.Content.ReadAsStringAsync();
                        var message = "";
                        var type = "";

                        if (isJson)
                        {
                            try
                            {
                                using var errorDoc = JsonDocument.Parse(text);
                                message = errorDoc.RootElement.GetProperty("message").GetString() ?? "";
                                if (errorDoc.RootElement.TryGetProperty("type", out var typeElement))
                                    type = typeElement.GetString() ?? "";
                            }
                            catch
                            {
                                message = text;
                            }
                        }
                        else
                        {
                            message = text;
                        }

                        throw new AppwriteException(message, statusCode, type, text);
                    }

                    if (isJson)
                    {
                        var responseString = await response.Content.ReadAsStringAsync();

                        var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(
                            responseString,
                            DeserializerOptions);

                        if (convert != null && dict != null)
                        {
                            var converted = convert(dict);
                            SetRequestOutcome(activity, "success");
                            return converted;
                        }

                        SetRequestOutcome(activity, "success");
                        return (dict as T)!;
                    }
                    else if (typeof(T) == typeof(string))
                    {
                        var responseString = await response.Content.ReadAsStringAsync();
                        SetRequestOutcome(activity, "success");
                        return (responseString as T)!;
                    }
                    else
                    {
                        var responseBytes = await response.Content.ReadAsByteArrayAsync();
                        SetRequestOutcome(activity, "success");
                        return (responseBytes as T)!;
                    }
                }
                finally
                {
                    try
                    {
                        response?.Dispose();
                    }
                    finally
                    {
                        request.Dispose();
                    }
                }
            }
            catch (HttpRequestException)
            {
                SetRequestOutcome(activity, "transport_error");
                activity?.SetStatus(ActivityStatusCode.Error);
                throw;
            }
            catch (OperationCanceledException)
            {
                SetRequestOutcome(activity, "transport_error");
                activity?.SetStatus(ActivityStatusCode.Error);
                throw;
            }
            catch
            {
                if (activity?.GetTagItem("appwrite.outcome") == null) SetRequestOutcome(activity, "error");
                activity?.SetStatus(ActivityStatusCode.Error);

                throw;
            }
            finally
            {
                activity?.Stop();
            }
        }

        public async Task<T> ChunkedUpload<T>(
            string path,
            Dictionary<string, string> headers,
            Dictionary<string, object?> parameters,
            Func<Dictionary<string, object>, T>? converter,
            string paramName,
            string? idParamName = null,
            Action<UploadProgress>? onProgress = null,
            string method = "POST") where T : class
        {
            if (string.IsNullOrEmpty(paramName))
                throw new ArgumentException("Parameter name cannot be null or empty", nameof(paramName));

            if (!parameters.TryGetValue(paramName, out var value) || value == null)
            {
                return await Call(
                    method: method,
                    path,
                    headers,
                    parameters,
                    converter
                );
            }

            var input = value as InputFile;
            if (input == null) throw new ArgumentException($"Parameter {paramName} must be an InputFile", nameof(paramName));

            var size = 0L;
            switch (input.SourceType)
            {
                case "path":
                    var info = new FileInfo(input.Path);
                    size = info.Length;
                    break;
                case "stream":
                    var stream = input.Data as Stream;
                    if (stream == null) throw new InvalidOperationException("Stream data is null");
                    size = stream.Length;
                    break;
                case "bytes":
                    var bytes = input.Data as byte[];
                    if (bytes == null) throw new InvalidOperationException("Byte array data is null");
                    size = bytes.Length;
                    break;
            }

            var offset = 0L;
            var result = new Dictionary<string, object?>();

            if (size <= ChunkSize || typeof(T) == typeof(string))
            {
                byte[] buffer;
                switch (input.SourceType)
                {
                    case "path":
                        buffer = System.IO.File.ReadAllBytes(input.Path);
                        break;
                    case "stream":
                        var dataStream = input.Data as Stream;
                        if (dataStream == null) throw new InvalidOperationException("Stream data is null");
                        buffer = new byte[size];
                        var bytesRead = 0;
                        while (bytesRead < size)
                        {
                            var count = await dataStream.ReadAsync(buffer, bytesRead, (int)size - bytesRead);
                            if (count == 0) break;
                            bytesRead += count;
                        }
                        break;
                    case "bytes":
                        var dataBytes = input.Data as byte[];
                        if (dataBytes == null) throw new InvalidOperationException("Byte array data is null");
                        buffer = dataBytes;
                        break;
                    default:
                        throw new InvalidOperationException($"Unsupported source type: {input.SourceType}");
                }

                var content = new MultipartFormDataContent {
                    { new ByteArrayContent(buffer), paramName, input.Filename }
                };

                parameters[paramName] = content;

                return await Call(
                    method: method,
                    path,
                    headers,
                    parameters,
                    converter
                );
            }

            var uploadId = string.Empty;

            if (idParamName is not null
                && idParamName.Length > 0
                && parameters.TryGetValue(idParamName, out var uploadIdValue)
                && uploadIdValue != null)
            {
                uploadId = uploadIdValue.ToString() ?? string.Empty;
                var uploadPath = EncodePath(uploadId);
                try
                {
                    // Make a request to check if a file already exists
                    var current = await Call<Dictionary<string, object?>>(
                        method: "GET",
                        path: $"{path}/{uploadPath}",
                        new Dictionary<string, string> { { "content-type", "application/json" } },
                        parameters: new Dictionary<string, object?>()
                    );
                    if (current.TryGetValue("chunksUploaded", out var chunksUploadedValue) && chunksUploadedValue != null) offset = Convert.ToInt64(chunksUploadedValue) * ChunkSize;
                    result = current;
                }
                catch
                {
                    // ignored as it mostly means file not found
                }
            }

            var readLock = new object();

            async Task<byte[]> ReadChunkAsync(long start, long end)
            {
                var length = (int)(end - start);
                var chunk = new byte[length];

                switch (input.SourceType)
                {
                    case "path":
                        using (var chunkStream = System.IO.File.OpenRead(input.Path))
                        {
                            chunkStream.Seek(start, SeekOrigin.Begin);
                            var read = 0;
                            while (read < length)
                            {
                                var count = await chunkStream.ReadAsync(chunk, read, length - read);
                                if (count == 0) break;
                                read += count;
                            }
                        }
                        break;
                    case "stream":
                        var stream = input.Data as Stream;
                        if (stream == null) throw new InvalidOperationException("Stream data is null");
                        lock (readLock)
                        {
                            stream.Seek(start, SeekOrigin.Begin);
                            var read = 0;
                            while (read < length)
                            {
                                var count = stream.Read(chunk, read, length - read);
                                if (count == 0) break;
                                read += count;
                            }
                        }
                        break;
                    case "bytes":
                        Buffer.BlockCopy((byte[])input.Data, (int)start, chunk, 0, length);
                        break;
                }

                return chunk;
            }

            async Task<Dictionary<string, object?>> UploadChunkAsync(int index, long start, long end, bool includeUploadId)
            {
                var chunkHeaders = new Dictionary<string, string>(headers)
                {
                    ["Content-Range"] = $"bytes {start}-{end - 1}/{size}"
                };

                if (includeUploadId && !string.IsNullOrEmpty(uploadId)) chunkHeaders["x-appwrite-id"] = uploadId;

                var content = new MultipartFormDataContent {
                    { new ByteArrayContent(await ReadChunkAsync(start, end)), paramName, input.Filename }
                };

                var chunkParameters = new Dictionary<string, object?>(parameters)
                {
                    [paramName] = content
                };

                var chunkResult = await Call<Dictionary<string, object?>>(
                    method: method,
                    path,
                    chunkHeaders,
                    chunkParameters
                );

                if (index == 0)
                {
                    uploadId = chunkResult.ContainsKey("$id")
                        ? chunkResult["$id"]?.ToString() ?? string.Empty
                        : string.Empty;
                }

                return chunkResult;
            }

            if (offset == 0)
            {
                var firstChunkEnd = Math.Min(ChunkSize, size);
                result = await UploadChunkAsync(0, 0, firstChunkEnd, false);
                offset = firstChunkEnd;

                var chunksTotal = result.TryGetValue("chunksTotal", out var chunksTotalValue) && chunksTotalValue != null
                    ? Convert.ToInt64(chunksTotalValue)
                    : (long)Math.Ceiling(size / (double)ChunkSize);
                var chunksUploaded = result.TryGetValue("chunksUploaded", out var chunksUploadedValue) && chunksUploadedValue != null
                    ? Convert.ToInt64(chunksUploadedValue)
                    : 0L;

                onProgress?.Invoke(
                    new UploadProgress(
                        id: uploadId,
                        progress: Math.Min(offset, size) / (double)size * 100,
                        sizeUploaded: Math.Min(offset, size),
                        chunksTotal: chunksTotal,
                        chunksUploaded: chunksUploaded));
            }

            var chunks = new List<(int Index, long Start, long End)>();
            var chunkOffset = offset;
            var totalChunks = (long)Math.Ceiling(size / (double)ChunkSize);
            while (chunkOffset < size)
            {
                var end = Math.Min(chunkOffset + ChunkSize, size);
                chunks.Add(((int)(chunkOffset / ChunkSize), chunkOffset, end));
                chunkOffset = end;
            }

            if (chunks.Count > 0)
            {
                var nextChunk = -1;
                var completedChunks = (long)(offset / ChunkSize);
                var uploadedBytes = offset;
                var resultLock = new object();
                var lastResult = result;
                Dictionary<string, object?>? completedResult = null;

                bool IsUploadComplete(Dictionary<string, object?> chunkResult)
                {
                    if (!chunkResult.TryGetValue("chunksUploaded", out var chunksUploadedValue) || chunksUploadedValue == null) return false;

                    var chunksUploaded = Convert.ToInt64(chunksUploadedValue);
                    var chunksTotal = chunkResult.TryGetValue("chunksTotal", out var chunksTotalValue) && chunksTotalValue != null
                        ? Convert.ToInt64(chunksTotalValue)
                        : totalChunks;

                    return chunksUploaded >= chunksTotal;
                }

                var workers = Enumerable.Range(0, Math.Min(MaxConcurrentUploads, chunks.Count))
                    .Select(async _ =>
                    {
                        while (true)
                        {
                            var chunkIndex = Interlocked.Increment(ref nextChunk);
                            if (chunkIndex >= chunks.Count) break;

                            var chunk = chunks[chunkIndex];
                            var chunkResult = await UploadChunkAsync(chunk.Index, chunk.Start, chunk.End, true);

                            lock (resultLock)
                            {
                                lastResult = chunkResult;
                                if (IsUploadComplete(chunkResult))
                                {
                                    completedResult = chunkResult;
                                }
                            }

                            var chunksUploaded = Interlocked.Increment(ref completedChunks);
                            var sizeUploaded = Interlocked.Add(ref uploadedBytes, chunk.End - chunk.Start);
                            var chunksTotal = chunkResult.TryGetValue("chunksTotal", out var chunksTotalValue) && chunksTotalValue != null
                                ? Convert.ToInt64(chunksTotalValue)
                                : totalChunks;

                            onProgress?.Invoke(
                                new UploadProgress(
                                    id: uploadId,
                                    progress: Math.Min(sizeUploaded, size) / (double)size * 100,
                                    sizeUploaded: Math.Min(sizeUploaded, size),
                                    chunksTotal: chunksTotal,
                                    chunksUploaded: chunksUploaded));
                        }
                    });

                await Task.WhenAll(workers);
                result = completedResult ?? lastResult;
            }

            // Convert to non-nullable dictionary for converter
            var nonNullableResult = result.Where(kvp => kvp.Value != null)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value!);

            return converter != null ? converter(nonNullableResult) : (nonNullableResult as T)!;
        }
    }
}
