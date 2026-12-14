using System.Text.Json;

namespace Apick.Api;

/// <summary>성공 응답. JSON 응답은 <see cref="Data"/>, 파일 응답은 <see cref="Bytes"/>. / A successful response.</summary>
public sealed class ApickResult
{
    public ApickResult(int status, JsonElement? data, string? rawBody, byte[]? bytes, string? contentType,
        string? fileName, double? cost, long? durationMs, string? jobId)
    {
        Status = status;
        Data = data;
        RawBody = rawBody;
        Bytes = bytes;
        ContentType = contentType;
        FileName = fileName;
        Cost = cost;
        DurationMs = durationMs;
        JobId = jobId;
    }

    public int Status { get; }

    /// <summary>응답의 data 값(JSON 응답일 때). / The response "data" value for JSON responses.</summary>
    public JsonElement? Data { get; }

    /// <summary>응답 본문 원문(JSON 응답일 때). / Raw JSON body.</summary>
    public string? RawBody { get; }

    /// <summary>파일 응답 바이트(JSON 응답이면 null). / File bytes, null for JSON responses.</summary>
    public byte[]? Bytes { get; }

    public string? ContentType { get; }
    public string? FileName { get; }

    /// <summary>이 호출에 청구된 포인트(응답에 없으면 null). / Points charged, when reported.</summary>
    public double? Cost { get; }

    public long? DurationMs { get; }

    /// <summary>등기 작업 번호(없으면 null). / Registry job id, if any.</summary>
    public string? JobId { get; }

    public bool IsBinary => Bytes != null;

    /// <summary>data 값을 형식에 맞게 읽습니다. / Deserialize the data value.</summary>
    public T? GetData<T>() => Data.HasValue ? Data.Value.Deserialize<T>() : default;
}
