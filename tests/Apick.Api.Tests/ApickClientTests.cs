using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Apick.Api;
using Xunit;

namespace Apick.Api.Tests;

public class ApickClientTests
{
    private const string Key = "test-key-1234567890";

    private sealed class Captured
    {
        public string Method = "";
        public string Path = "";
        public string Query = "";
        public string? Authorization;
        public string? IdempotencyKey;
        public string? Accept;
        public string? ContentType;
        public string Body = "";
    }

    private sealed class FakeHandler : HttpMessageHandler
    {
        public Captured? Last;
        public Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Respond = null!;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var captured = new Captured
            {
                Method = request.Method.Method,
                Path = request.RequestUri!.AbsolutePath,
                Query = request.RequestUri.Query,
                Authorization = request.Headers.TryGetValues("Authorization", out var a) ? a.First() : null,
                IdempotencyKey = request.Headers.TryGetValues("X-Idempotency-Key", out var k) ? k.First() : null,
                Accept = request.Headers.TryGetValues("Accept", out var ac) ? ac.First() : null,
                ContentType = request.Content?.Headers.ContentType?.ToString() ?? (request.Content != null && request.Content.Headers.TryGetValues("Content-Type", out var ct) ? ct.First() : null),
                Body = request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken)
            };
            Last = captured;
            return await Respond(request, cancellationToken);
        }
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string body)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
    }

    private static (ApickClient client, FakeHandler handler) Make(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond, TimeSpan? timeout = null)
    {
        var handler = new FakeHandler { Respond = respond };
        var client = new ApickClient(new ApickClientOptions
        {
            ApiKey = Key,
            BaseUrl = "https://apick.test",
            Timeout = timeout,
            HttpClient = new HttpClient(handler)
        });
        return (client, handler);
    }

    private static (ApickClient client, FakeHandler handler) MakeJson(HttpStatusCode status, string body) =>
        Make((_, _) => Task.FromResult(Json(status, body)));

    [Fact]
    public void ServicesTableIsComplete()
    {
        Assert.Equal(756, ApickClient.Services.Count);
        Assert.Equal("/rest/biz_detail", ApickClient.Services["businessDetails"].Endpoint);
    }

    [Fact]
    public async Task SendsBearerKeyAndMultipartFields()
    {
        var (client, handler) = MakeJson(HttpStatusCode.OK, "{\"data\":{\"ok\":1,\"name\":\"한글\"},\"api\":{\"success\":true,\"cost\":5,\"ms\":12}}");
        var nested = new Dictionary<string, object?> { ["b"] = 3.0, ["c"] = new List<object?> { "x", "y" } };
        var result = await client.BusinessDetailsAsync(new Dictionary<string, object?>
        {
            ["b_no"] = "1234567890",
            ["a"] = nested,
            ["skip"] = null
        });
        var seen = handler.Last!;
        Assert.Equal("POST", seen.Method);
        Assert.Equal("/rest/biz_detail", seen.Path);
        Assert.Equal("Bearer " + Key, seen.Authorization);
        Assert.StartsWith("multipart/form-data; boundary=", seen.ContentType);
        Assert.Contains("name=\"b_no\"\r\n\r\n1234567890\r\n", seen.Body);
        Assert.Contains("name=\"a[b]\"\r\n\r\n3\r\n", seen.Body);
        Assert.Contains("name=\"a[c][0]\"\r\n\r\nx\r\n", seen.Body);
        Assert.Contains("name=\"a[c][1]\"\r\n\r\ny\r\n", seen.Body);
        Assert.DoesNotContain("name=\"skip\"", seen.Body);
        Assert.Equal(1, result.Data!.Value.GetProperty("ok").GetInt32());
        Assert.Equal("한글", result.Data!.Value.GetProperty("name").GetString());
        Assert.Equal(5.0, result.Cost);
        Assert.Equal(12L, result.DurationMs);
        Assert.False(result.IsBinary);
    }

    [Fact]
    public async Task BooleansAreSentAsText()
    {
        var (client, handler) = MakeJson(HttpStatusCode.OK, "{\"data\":{}}");
        await client.BusinessDetailsAsync(new Dictionary<string, object?> { ["flag"] = true, ["off"] = false });
        Assert.Contains("name=\"flag\"\r\n\r\ntrue\r\n", handler.Last!.Body);
        Assert.Contains("name=\"off\"\r\n\r\nfalse\r\n", handler.Last!.Body);
    }

    [Fact]
    public async Task FilesAreSentAsFileParts()
    {
        var (client, handler) = MakeJson(HttpStatusCode.OK, "{\"data\":{}}");
        var file = new ApickFile("a.png", Encoding.ASCII.GetBytes("PNGDATA"), "image/png");
        await client.BusinessDetailsAsync(new Dictionary<string, object?> { ["image"] = file });
        Assert.Contains("name=\"image\"; filename=\"a.png\"\r\nContent-Type: image/png\r\n\r\nPNGDATA\r\n", handler.Last!.Body);
    }

    [Fact]
    public async Task JsonServiceSendsJsonBody()
    {
        var (client, handler) = MakeJson(HttpStatusCode.OK, "{\"data\":[1,2,3],\"api\":{\"success\":true}}");
        var name = ApickClient.Services.First(p => p.Value.Json && p.Value.Method == "POST" && p.Value.Output == "json").Key;
        var result = await client.CallAsync(name, new Dictionary<string, object?> { ["url"] = "https://example.com", ["limit"] = 3 });
        var seen = handler.Last!;
        Assert.StartsWith("application/json", seen.ContentType);
        Assert.Contains("\"url\":\"https://example.com\"", seen.Body);
        Assert.Contains("\"limit\":3", seen.Body);
        Assert.Equal(3, result.Data!.Value.GetArrayLength());
    }

    [Fact]
    public async Task GetServiceUsesQueryString()
    {
        var (client, handler) = MakeJson(HttpStatusCode.OK, "{\"data\":{\"status\":\"done\"}}");
        await client.GetWebJobAsync(new Dictionary<string, object?> { ["job_id"] = "web_1 a" });
        Assert.Equal("GET", handler.Last!.Method);
        Assert.Equal("/rest/web_jobs/status", handler.Last.Path);
        Assert.Equal("?job_id=web_1%20a", handler.Last.Query);
    }

    [Fact]
    public async Task PathServiceInsertsJobIdAndRejectsBadId()
    {
        var (client, handler) = MakeJson(HttpStatusCode.OK, "{\"data\":{\"state\":\"ok\"}}");
        await client.CourtAuctionJobAsync(new Dictionary<string, object?> { ["jobId"] = "AB_12-x" });
        Assert.Equal("/rest/court_auction_jobs/AB_12-x", handler.Last!.Path);
        await Assert.ThrowsAsync<ArgumentException>(() => client.CourtAuctionJobAsync(new Dictionary<string, object?> { ["jobId"] = "../secret" }));
        await Assert.ThrowsAsync<ArgumentException>(() => client.CourtAuctionJobAsync());
    }

    [Fact]
    public async Task MapsAuthErrorWithoutLeakingKey()
    {
        var (client, _) = MakeJson(HttpStatusCode.Unauthorized, "{\"result\":{\"error\":\"invalid key " + Key + "\",\"error_code\":\"AUTH_FAIL\"}}");
        var e = await Assert.ThrowsAsync<ApickApiException>(() => client.BusinessDetailsAsync(new Dictionary<string, object?> { ["b_no"] = "1" }));
        Assert.Equal(401, e.Status);
        Assert.Equal("APICK_AUTH_ERROR", e.Code);
        Assert.Equal("AUTH_FAIL", e.ServiceCode);
        Assert.DoesNotContain(Key, e.Message);
    }

    [Fact]
    public async Task BodyLevelErrorIsRaisedEvenOnHttp200()
    {
        var (client, _) = MakeJson(HttpStatusCode.OK, "{\"data\":{\"error\":\"사업자 없음\",\"code\":\"NOT_FOUND\"},\"api\":{\"success\":false}}");
        var e = await Assert.ThrowsAsync<ApickApiException>(() => client.BusinessDetailsAsync(new Dictionary<string, object?> { ["b_no"] = "1" }));
        Assert.Equal("APICK_API_ERROR", e.Code);
        Assert.Equal("NOT_FOUND", e.ServiceCode);
        Assert.Equal("사업자 없음", e.Message);
    }

    [Fact]
    public async Task BinaryServiceReturnsBytesAndFileName()
    {
        var pdf = Encoding.ASCII.GetBytes("%PDF-1.4 test");
        var (client, handler) = Make((_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(pdf) };
            response.Content.Headers.TryAddWithoutValidation("Content-Type", "application/pdf");
            response.Content.Headers.TryAddWithoutValidation("Content-Disposition", "attachment; filename=\"out.pdf\"");
            response.Headers.TryAddWithoutValidation("cost", "30");
            return Task.FromResult(response);
        });
        var result = await client.HtmlToPdfAsync(new Dictionary<string, object?> { ["html"] = "<p>hi</p>" });
        Assert.True(result.IsBinary);
        Assert.Equal("application/pdf", result.ContentType);
        Assert.Equal("out.pdf", result.FileName);
        Assert.Equal(30.0, result.Cost);
        Assert.Equal(pdf, result.Bytes);
        Assert.Equal("*/*", handler.Last!.Accept);
    }

    [Fact]
    public async Task HttpErrorWithoutJsonBodyIsReported()
    {
        var (client, _) = Make((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Found)));
        var e = await Assert.ThrowsAsync<ApickApiException>(() => client.BusinessDetailsAsync(new Dictionary<string, object?> { ["b_no"] = "1" }));
        Assert.Equal(302, e.Status);
    }

    [Fact]
    public async Task InvalidJsonIsReported()
    {
        var (client, _) = MakeJson(HttpStatusCode.OK, "not json");
        var e = await Assert.ThrowsAsync<ApickApiException>(() => client.BusinessDetailsAsync(new Dictionary<string, object?> { ["b_no"] = "1" }));
        Assert.Equal("APICK_INVALID_RESPONSE", e.Code);
    }

    [Fact]
    public async Task IdempotencyKeyIsSent()
    {
        var (client, handler) = MakeJson(HttpStatusCode.OK, "{\"data\":{}}");
        await client.CallAsync("businessDetails", new Dictionary<string, object?> { ["b_no"] = "1" }, "job-123");
        Assert.Equal("job-123", handler.Last!.IdempotencyKey);
        await Assert.ThrowsAsync<ArgumentException>(() => client.CallAsync("businessDetails", null, ""));
    }

    [Fact]
    public async Task TimeoutIsMapped()
    {
        var (client, _) = Make(async (_, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
            return Json(HttpStatusCode.OK, "{\"data\":{}}");
        }, TimeSpan.FromMilliseconds(150));
        var e = await Assert.ThrowsAsync<ApickApiException>(() => client.BusinessDetailsAsync(new Dictionary<string, object?> { ["b_no"] = "1" }));
        Assert.Equal("APICK_TIMEOUT", e.Code);
    }

    [Fact]
    public async Task CallerCancellationIsNotReportedAsTimeout()
    {
        var (client, _) = Make(async (_, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
            return Json(HttpStatusCode.OK, "{\"data\":{}}");
        });
        using var source = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.BusinessDetailsAsync(new Dictionary<string, object?> { ["b_no"] = "1" }, null, source.Token));
    }

    [Fact]
    public async Task NetworkErrorDoesNotLeakKey()
    {
        var (client, _) = Make((_, _) => throw new HttpRequestException("connection failed for " + Key));
        var e = await Assert.ThrowsAsync<ApickApiException>(() => client.BusinessDetailsAsync(new Dictionary<string, object?> { ["b_no"] = "1" }));
        Assert.Equal("APICK_NETWORK_ERROR", e.Code);
        Assert.DoesNotContain(Key, e.Message);
    }

    [Fact]
    public async Task UnknownServiceIsRejected()
    {
        var (client, _) = MakeJson(HttpStatusCode.OK, "{}");
        await Assert.ThrowsAsync<ArgumentException>(() => client.CallAsync("noSuchService"));
    }

    [Fact]
    public void ValidatesOptions()
    {
        Assert.Throws<ArgumentException>(() => new ApickClient(new ApickClientOptions { ApiKey = Key, BaseUrl = "http://example.com" }));
        Assert.Throws<ArgumentException>(() => new ApickClient(new ApickClientOptions { ApiKey = Key, BaseUrl = "https://user:pw@apick.app" }));
        if (Environment.GetEnvironmentVariable("APICK_API_KEY") == null)
        {
            Assert.Throws<ArgumentException>(() => new ApickClient());
        }
        using var ok = new ApickClient(Key);
        Assert.NotNull(ok);
    }
}
