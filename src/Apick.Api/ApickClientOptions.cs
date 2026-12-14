using System;
using System.Net.Http;

namespace Apick.Api;

/// <summary>클라이언트 설정. / Client options.</summary>
public sealed class ApickClientOptions
{
    /// <summary>API 키. 없으면 환경변수 APICK_API_KEY 를 읽습니다. / API key; falls back to APICK_API_KEY.</summary>
    public string? ApiKey { get; set; }

    /// <summary>기본 주소(HTTPS 만 허용). / Base URL, HTTPS only.</summary>
    public string? BaseUrl { get; set; }

    /// <summary>호출당 제한 시간. 없으면 서비스별 기본값. / Per-call timeout; defaults are per service.</summary>
    public TimeSpan? Timeout { get; set; }

    /// <summary>직접 만든 HttpClient(리다이렉트 비활성화를 권장). / Custom HttpClient (disable auto-redirect).</summary>
    public HttpClient? HttpClient { get; set; }
}
