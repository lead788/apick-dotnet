using System;

namespace Apick.Api;

/// <summary>에이픽 API 호출 실패. / Raised when an APICK call fails.</summary>
public class ApickApiException : Exception
{
    public ApickApiException(string message, int status = 0, string code = "APICK_API_ERROR",
        string? serviceCode = null, double? retryAfter = null, string? jobId = null)
        : base(message)
    {
        Status = status;
        Code = code;
        ServiceCode = serviceCode;
        RetryAfter = retryAfter;
        JobId = jobId;
    }

    /// <summary>HTTP 상태(네트워크 오류는 0). / HTTP status, 0 for network errors.</summary>
    public int Status { get; }

    /// <summary>APICK_API_ERROR, APICK_AUTH_ERROR, APICK_TIMEOUT, APICK_NETWORK_ERROR, APICK_INVALID_RESPONSE, APICK_PDF_PREPARING.</summary>
    public string Code { get; }

    /// <summary>서버가 준 기계 판독 코드(없으면 null). / Machine-readable code from the service, if any.</summary>
    public string? ServiceCode { get; }

    /// <summary>다시 시도하기까지 초(없으면 null). / Retry-After in seconds, if any.</summary>
    public double? RetryAfter { get; }

    /// <summary>접수된 작업 번호(없으면 null). / Job id when a job was accepted.</summary>
    public string? JobId { get; }
}
