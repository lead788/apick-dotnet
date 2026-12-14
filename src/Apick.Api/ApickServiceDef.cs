namespace Apick.Api;

/// <summary>서비스 한 개의 호출 규격. / Call shape of one service.</summary>
public sealed class ApickServiceDef
{
    public ApickServiceDef(string endpoint, string output, string method, bool json, int timeoutMs)
    {
        Endpoint = endpoint;
        Output = output;
        Method = method;
        Json = json;
        TimeoutMs = timeoutMs;
    }

    public string Endpoint { get; }
    public string Output { get; }
    public string Method { get; }
    public bool Json { get; }
    public int TimeoutMs { get; }
}
