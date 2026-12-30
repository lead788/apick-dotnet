# Apick.Api (.NET)

한국어 | [English](#english)

[에이픽(APICK)](https://apick.app) RESTful API를 .NET에서 호출하는 클라이언트입니다. 사업자 조회, 본인·신분증 확인, OCR, 택배 조회, 부동산·등기, 웹 페이지 읽기·검색·크롤링, AI 도구 등 730개 서비스를 한 클래스로 부릅니다. 외부 패키지 없이 `HttpClient` 만 씁니다(.NET 8 / .NET 6).

> API 키는 직접 발급받아 넣어야 합니다. 이 라이브러리는 키를 포함하지 않습니다. 키 발급: <https://apick.app>

## 설치

```bash
dotnet add package Apick.Api
```

NuGet 게시 전에는 저장소를 받아 프로젝트 참조로 쓸 수 있습니다.

```bash
git clone https://github.com/lead788/apick-dotnet.git
dotnet add reference apick-dotnet/src/Apick.Api/Apick.Api.csproj
```

## 사용법

```csharp
using Apick.Api;

using var client = new ApickClient(Environment.GetEnvironmentVariable("APICK_API_KEY"));
// 인자를 생략하면 환경변수 APICK_API_KEY 를 읽습니다.

ApickResult result = await client.BusinessDetailsAsync(new Dictionary<string, object?>
{
    ["b_no"] = "1234567890"
});

Console.WriteLine(result.Data);          // JsonElement? (응답의 data)
Console.WriteLine($"청구 포인트: {result.Cost}");
```

- 요청 값은 REST 필드 이름 그대로 `Dictionary<string, object?>` 로 넘깁니다. 중첩 사전·목록은 `a[b][0]` 형태로 펼쳐 보냅니다. 파일은 `ApickFile` 로 넘깁니다.
- 서비스 이름과 호출 규격은 `ApickClient.Services` 로 볼 수 있고, `client.CallAsync("서비스이름", params)` 로도 부를 수 있습니다.
- 파일을 돌려주는 서비스(PDF·이미지 등)는 `result.IsBinary` 가 참이며 `result.Bytes`, `FileName`, `ContentType` 을 씁니다.
- 같은 요청을 안전하게 다시 보내려면 두 번째 인자로 멱등 키를 넘깁니다: `client.CallAsync(서비스, params, "멱등키")`.
- 모든 메서드는 `CancellationToken` 을 받습니다.

```csharp
var client = new ApickClient(new ApickClientOptions
{
    ApiKey = "내_키",
    Timeout = TimeSpan.FromSeconds(60)
});
```

## 오류

모든 실패는 `ApickApiException` 입니다.

| 속성 | 뜻 |
| --- | --- |
| `Status` | HTTP 상태(네트워크 오류는 0) |
| `Code` | `APICK_API_ERROR`, `APICK_AUTH_ERROR`(401), `APICK_TIMEOUT`, `APICK_NETWORK_ERROR`, `APICK_INVALID_RESPONSE`, `APICK_PDF_PREPARING` |
| `ServiceCode` | 서버가 준 기계 판독 코드(있을 때) |
| `RetryAfter` | 다시 시도하기까지 초(있을 때) |
| `JobId` | 접수된 작업 번호(있을 때) |

오류 메시지에서 API 키는 `***` 로 가려집니다. 호출자가 `CancellationToken` 으로 취소한 경우에는 `OperationCanceledException` 이 그대로 전달됩니다.

## FAQ

- **키는 어디에 넣나요?** 생성자 인자나 환경변수 `APICK_API_KEY` 입니다. 코드·저장소에 키를 올리지 마세요.
- **HTTP 주소도 되나요?** 기본 주소는 HTTPS 만 허용합니다(시험용 `localhost` 만 `http` 허용). 직접 만든 `HttpClient` 를 넘길 때는 자동 리다이렉트를 끄는 것을 권장합니다.
- **요금은?** 서비스마다 다르며 응답의 `Cost` 로 확인합니다. 실패하면 차감되지 않습니다.
- **문제 제보:** [SECURITY.md](SECURITY.md) 와 저장소 이슈를 확인하세요.

## 개발

```bash
node tools/generate.js                  # tools/services.json 에서 ApickClient.g.cs·ApickServices.g.cs 를 다시 만듭니다
dotnet test tests/Apick.Api.Tests       # 시험
dotnet pack src/Apick.Api -c Release    # net8.0 + net6.0 패키지
```

라이선스: MIT

---

## English

A dependency-free .NET 8 / .NET 6 client for the [APICK](https://apick.app) RESTful API (730 services: Korean business lookup, identity checks, OCR, parcel tracking, real estate, web reading/search/crawl, AI tools). It uses only `HttpClient`.

> You need your own API key. The library ships none. Get one at <https://apick.app>.

### Install

```bash
dotnet add package Apick.Api
```

### Use

```csharp
using var client = new ApickClient(Environment.GetEnvironmentVariable("APICK_API_KEY"));
var result = await client.BusinessDetailsAsync(new Dictionary<string, object?> { ["b_no"] = "1234567890" });
Console.WriteLine(result.Data);
```

- Pass request values as a dictionary using the REST field names. Nested dictionaries/lists are flattened to `a[b][0]`. Use `ApickFile` for uploads.
- Services returning files (PDF, images) give `IsBinary` = true with `Bytes`.
- `client.CallAsync(name, params, idempotencyKey)` makes retries safe. Every method accepts a `CancellationToken`.

### Errors

Failures throw `ApickApiException` with `Status`, `Code` (`APICK_API_ERROR`, `APICK_AUTH_ERROR`, `APICK_TIMEOUT`, `APICK_NETWORK_ERROR`, `APICK_INVALID_RESPONSE`, `APICK_PDF_PREPARING`), `ServiceCode`, `RetryAfter` and `JobId`. The API key is redacted from messages. Caller cancellation surfaces as `OperationCanceledException`.

### FAQ

- Keys go in the constructor or `APICK_API_KEY`; never commit them.
- Only HTTPS base URLs are accepted (plain `http` only for loopback in tests). If you pass your own `HttpClient`, disable auto-redirect.
- The charge per call is reported as `Cost`; failed calls are not charged.

License: MIT
