using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Apick.Api;

/// <summary>
/// 에이픽 RESTful API 클라이언트. 요청 값은 REST 필드 이름 그대로 넘깁니다.
/// APICK RESTful API client. Pass request values using the REST field names.
/// </summary>
public sealed partial class ApickClient : IDisposable
{
    public const string DefaultBaseUrl = "https://apick.app";

    private static readonly Regex PathVar = new(@"\{([A-Za-z0-9_]+)\}", RegexOptions.Compiled);
    private static readonly Regex SafeId = new(@"^[A-Za-z0-9_-]{1,128}$", RegexOptions.Compiled);
    private static readonly Regex NameStar = new(@"filename\*=UTF-8''([^;]+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex NamePlain = new("filename=\"?([^\";]+)\"?", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly TimeSpan? _timeout;
    private readonly HttpClient _http;
    private readonly bool _ownsHttp;

    /// <summary>API 키로 만듭니다(없으면 환경변수 APICK_API_KEY). / Create with an API key, or APICK_API_KEY.</summary>
    public ApickClient(string? apiKey = null) : this(new ApickClientOptions { ApiKey = apiKey })
    {
    }

    public ApickClient(ApickClientOptions options)
    {
        if (options == null) throw new ArgumentNullException(nameof(options));
        var key = string.IsNullOrWhiteSpace(options.ApiKey) ? Environment.GetEnvironmentVariable("APICK_API_KEY") : options.ApiKey;
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("API key is required: pass ApiKey or set APICK_API_KEY.");
        _apiKey = key!.Trim();

        var baseText = string.IsNullOrWhiteSpace(options.BaseUrl) ? DefaultBaseUrl : options.BaseUrl!.Trim();
        if (!Uri.TryCreate(baseText, UriKind.Absolute, out var uri)) throw new ArgumentException("BaseUrl must be a valid HTTPS URL.");
        var loopback = uri.IsLoopback;
        var https = uri.Scheme == Uri.UriSchemeHttps;
        if ((!https && !(loopback && uri.Scheme == Uri.UriSchemeHttp)) || !string.IsNullOrEmpty(uri.UserInfo))
        {
            throw new ArgumentException("BaseUrl must be an HTTPS URL without embedded credentials.");
        }
        _baseUrl = baseText.TrimEnd('/');
        _timeout = options.Timeout;
        if (options.HttpClient != null)
        {
            _http = options.HttpClient;
        }
        else
        {
            _http = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, ConnectTimeout = TimeSpan.FromSeconds(15) })
            {
                Timeout = System.Threading.Timeout.InfiniteTimeSpan
            };
            _ownsHttp = true;
        }
    }

    /// <summary>서비스 이름 목록과 호출 규격. / Service names and their call shapes.</summary>
    public static IReadOnlyDictionary<string, ApickServiceDef> Services => ApickServices.All;

    public void Dispose()
    {
        if (_ownsHttp) _http.Dispose();
    }

    /// <summary>서비스 이름으로 호출합니다. / Call a service by name.</summary>
    public async Task<ApickResult> CallAsync(string service, IDictionary<string, object?>? parameters = null,
        string? idempotencyKey = null, CancellationToken cancellationToken = default)
    {
        if (service == null || !ApickServices.All.TryGetValue(service, out var def))
        {
            throw new ArgumentException("Unknown APICK service: " + service, nameof(service));
        }

        var rest = new Dictionary<string, object?>(StringComparer.Ordinal);
        if (parameters != null)
        {
            foreach (var pair in parameters) rest[pair.Key] = pair.Value;
        }

        var endpoint = PathVar.Replace(def.Endpoint, match =>
        {
            var name = match.Groups[1].Value;
            rest.TryGetValue(name, out var raw);
            rest.Remove(name);
            var id = raw == null ? "" : FormBuilder.Text(raw);
            if (!SafeId.IsMatch(id)) throw new ArgumentException(name + " has an invalid format.");
            return Uri.EscapeDataString(id);
        });

        var binaryLike = def.Output == "binary" || def.Output == "registry" || def.Output == "auto";
        var limit = _timeout ?? TimeSpan.FromMilliseconds(def.TimeoutMs);
        var url = _baseUrl + endpoint;

        using var request = new HttpRequestMessage(new HttpMethod(def.Method), "http://placeholder.invalid/");
        request.Headers.TryAddWithoutValidation("Accept", binaryLike ? "*/*" : "application/json");
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
        if (idempotencyKey != null)
        {
            if (idempotencyKey.Length == 0 || idempotencyKey.Length > 128) throw new ArgumentException("idempotencyKey must be 1-128 characters.");
            request.Headers.TryAddWithoutValidation("X-Idempotency-Key", idempotencyKey);
        }

        if (def.Method == "GET")
        {
            var flat = FormBuilder.Flatten(rest);
            if (flat.Count > 0)
            {
                var query = new StringBuilder(url).Append(url.IndexOf('?') >= 0 ? '&' : '?');
                for (var i = 0; i < flat.Count; i++)
                {
                    if (i > 0) query.Append('&');
                    query.Append(Uri.EscapeDataString(flat[i].Key)).Append('=').Append(Uri.EscapeDataString(flat[i].Value));
                }
                url = query.ToString();
            }
        }
        else if (def.Json)
        {
            request.Content = new StringContent(JsonSerializer.Serialize(rest, JsonOptions), Encoding.UTF8, "application/json");
        }
        else
        {
            request.Content = FormBuilder.Create(rest, def.Endpoint).ToContent();
        }
        request.RequestUri = new Uri(url);

        HttpResponseMessage response;
        byte[] bytes;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(limit);
        try
        {
            response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token).ConfigureAwait(false);
            using (response)
            {
                bytes = await response.Content.ReadAsByteArrayAsync(cts.Token).ConfigureAwait(false);
                return Interpret(service, def, response, bytes);
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApickApiException("APICK request timed out after " + (long)limit.TotalMilliseconds + " ms.", 0, "APICK_TIMEOUT");
        }
        catch (IOException e)
        {
            throw new ApickApiException(Redact(string.IsNullOrEmpty(e.Message) ? "APICK network request failed." : e.Message), 0, "APICK_NETWORK_ERROR");
        }
        catch (HttpRequestException e)
        {
            throw new ApickApiException(Redact(string.IsNullOrEmpty(e.Message) ? "APICK network request failed." : e.Message), 0, "APICK_NETWORK_ERROR");
        }
    }

    private string Redact(string text)
    {
        var t = text.Replace(_apiKey, "***");
        return Regex.Replace(t, @"(Authorization\s*:\s*Bearer\s*)\S+", "$1***", RegexOptions.IgnoreCase);
    }

    private ApickResult Interpret(string name, ApickServiceDef def, HttpResponseMessage response, byte[] bytes)
    {
        var status = (int)response.StatusCode;
        var ok = status >= 200 && status < 300;
        var mediaType = (response.Content.Headers.ContentType?.MediaType ?? "").ToLowerInvariant();
        var isJson = mediaType.Contains("application/json") || mediaType.Contains("+json");
        var jobHeader = Header(response, "x-apick-job-id");
        var registry = def.Output == "registry";
        var binary = def.Output == "binary";

        if ((registry || binary || def.Output == "auto") && !isJson && ok)
        {
            var registryIssue = name == "createRegistryRealestateJob" || name == "createRegistryCorporateJob";
            return new ApickResult(status, null, null, bytes, mediaType.Length == 0 ? "application/octet-stream" : mediaType,
                FileNameOf(Header(response, "content-disposition")), NumberOf(Header(response, "cost")),
                LongOf(Header(response, "ms")), registry || registryIssue ? jobHeader : null);
        }

        var raw = Encoding.UTF8.GetString(bytes).TrimStart('﻿');
        JsonElement? body = null;
        if (raw.Trim().Length > 0)
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                body = doc.RootElement.Clone();
            }
            catch (JsonException)
            {
                throw new ApickApiException("APICK returned an unexpected response (HTTP " + status + ").", status, "APICK_INVALID_RESPONSE");
            }
        }

        var data = Prop(body, "data");
        var result = Prop(body, "result");
        var api = Prop(body, "api");
        var bodyFailed = Truthy(Prop(data, "error")) || Truthy(Prop(result, "error"))
            || Prop(api, "success") is { ValueKind: JsonValueKind.False };
        var message = FirstText("APICK request failed.", Prop(data, "error"), Prop(result, "error"),
            Prop(body, "error"), Prop(body, "message"), Prop(body, "msg"));
        var serviceCode = TextOf(Prop(data, "code")) ?? TextOf(Prop(data, "error_code")) ?? TextOf(Prop(result, "error_code"))
            ?? (registry ? TextOf(Prop(Prop(data, "error"), "code")) : null);
        var dataJob = TextOf(Prop(data, "job_id"));
        var jobId = dataJob ?? jobHeader;

        if (binary && ok && !bodyFailed && TextOf(Prop(data, "pdf")) == "preparing")
        {
            throw new ApickApiException("APICK has accepted the job but the PDF is not ready yet.", status,
                "APICK_PDF_PREPARING", "REGISTRY_PDF_PREPARING", null, dataJob);
        }
        var failed = !ok || bodyFailed || (registry && TextOf(Prop(data, "status")) == "failed");
        if (failed || binary)
        {
            var retry = NumberOf(Header(response, "retry-after"));
            throw new ApickApiException(Redact(message), status, status == 401 ? "APICK_AUTH_ERROR" : "APICK_API_ERROR",
                serviceCode, retry is > 0 ? retry : null, registry ? jobId : null);
        }

        JsonElement? value = data ?? body;
        var cost = Number(Prop(api, "cost")) ?? NumberOf(Header(response, "cost"));
        var ms = Number(Prop(api, "ms")) is { } m ? (long)m : LongOf(Header(response, "ms"));
        return new ApickResult(status, value, raw, null, mediaType.Length == 0 ? null : mediaType, null, cost, ms, registry ? jobId : null);
    }

    private static JsonElement? Prop(JsonElement? element, string name)
    {
        if (element is { ValueKind: JsonValueKind.Object } o && o.TryGetProperty(name, out var value)) return value;
        return null;
    }

    private static string? TextOf(JsonElement? element)
    {
        if (element is { ValueKind: JsonValueKind.String } s)
        {
            var text = s.GetString();
            if (!string.IsNullOrWhiteSpace(text)) return text!.Trim();
        }
        return null;
    }

    private static string FirstText(string fallback, params JsonElement?[] candidates)
    {
        foreach (var candidate in candidates)
        {
            var text = TextOf(candidate);
            if (text != null) return text;
        }
        return fallback;
    }

    private static bool Truthy(JsonElement? element)
    {
        if (element is not { } e) return false;
        switch (e.ValueKind)
        {
            case JsonValueKind.String: return (e.GetString() ?? "").Length > 0;
            case JsonValueKind.True: return true;
            case JsonValueKind.Number: return e.TryGetDouble(out var d) && d != 0;
            case JsonValueKind.Object:
            case JsonValueKind.Array: return true;
            default: return false;
        }
    }

    private static double? Number(JsonElement? element) =>
        element is { ValueKind: JsonValueKind.Number } n && n.TryGetDouble(out var d) ? d : null;

    private static double? NumberOf(string? text) =>
        double.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : null;

    private static long? LongOf(string? text) => NumberOf(text) is { } d ? (long)d : null;

    private static string? Header(HttpResponseMessage response, string name)
    {
        if (response.Headers.TryGetValues(name, out var values) || response.Content.Headers.TryGetValues(name, out values))
        {
            foreach (var value in values) return value;
        }
        return null;
    }

    private static string? FileNameOf(string? header)
    {
        if (header == null) return null;
        var star = NameStar.Match(header);
        if (star.Success)
        {
            try
            {
                return Regex.Replace(Uri.UnescapeDataString(star.Groups[1].Value), @"[\\/]", "_");
            }
            catch (UriFormatException)
            {
                // 아래 일반 형식으로 다시 시도합니다. / fall back to the plain form
            }
        }
        var plain = NamePlain.Match(header);
        return plain.Success ? Regex.Replace(plain.Groups[1].Value.Trim(), @"[\\/]", "_") : null;
    }
}
