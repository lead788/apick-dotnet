using System;

namespace Apick.Api;

/// <summary>파일 업로드 값. 요청 값으로 넘기면 파일 파트로 전송됩니다. / A file value sent as a multipart file part.</summary>
public sealed class ApickFile
{
    public ApickFile(string fileName, byte[] bytes, string contentType = "application/octet-stream")
    {
        FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
        Bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
        ContentType = contentType;
    }

    public string FileName { get; }
    public byte[] Bytes { get; }
    public string ContentType { get; }
}
