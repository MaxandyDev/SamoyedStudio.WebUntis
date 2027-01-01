# Errors, logging and configuration

[Deutsch](../de/konfiguration.md)

The error modes, the log file and your own logging work in the same way for all three clients. The examples use `JsonRpcClient`.

## Two error modes

| `EnableLogging` | Behavior if a call fails |
| --- | --- |
| `false` (default) | The error is thrown as an exception |
| `true` | The error is written to the log file and the method returns `null`, `0` or `false`. Your program keeps running |

### Exceptions

```csharp
using WebUntis.Common.Domain.Exceptions;
using WebUntis.JsonRpc.Domain.Exceptions;

try
{
    var students = await client.GetStudentsAsync();
}
catch (WebUntisServerException ex) when (ex.ErrorCode == -8509)
{
    Console.WriteLine("This account may not read students.");
}
catch (WebUntisTimeoutException ex)
{
    Console.WriteLine($"No answer after {ex.Timeout.TotalSeconds} s");
}
catch (WebUntisException ex)
{
    Console.WriteLine($"{ex.Method}: {ex.Message}");
}
```

| Exception | Meaning | Additional properties |
| --- | --- | --- |
| `WebUntisException` | Base class of all following errors | `Method` |
| `WebUntisNotAuthenticatedException` | JSON-RPC: no active session | |
| `WebUntisServerException` | JSON-RPC: the server reported an error | `ErrorCode`, `ErrorData` |
| `WebUntisHttpException` | HTTP error, e.g. 404 or 503 | `StatusCode`, `ReasonPhrase`, `ResponseBody` |
| `WebUntisAuthenticationException` | OneRoster, Platform: credentials rejected. Is a `WebUntisHttpException` | same |
| `WebUntisApiException` | OneRoster, Platform: request rejected with a reason. Is a `WebUntisHttpException` | `ErrorCode`, `RequestId`, `TraceId`, `ValidationErrors` |
| `WebUntisConnectionException` | Server not reachable | `Server` |
| `WebUntisTimeoutException` | No answer in time | `Timeout` |
| `WebUntisSerializationException` | Unreadable or incomplete response | |

Invalid arguments cause an `ArgumentException`. If you cancel a call through a `CancellationToken`, you get an `OperationCanceledException`, even with `EnableLogging = true`.

### Logging instead of exceptions

```csharp
client.EnableLogging = true;
client.SetLogFilePath("logs/webuntis.log");

var teachers = await client.GetTeachersAsync();
if (teachers == null)
    Console.WriteLine("Failed, see log file.");
```

Note: `GetPersonIdAsync` returns `0` both for "not found" and after an error. `GetLatestImportDateTimeAsync` returns `default(DateTime)` after an error. If you need to tell these cases apart, use exceptions.

## Log file

Nothing is logged unless `EnableLogging` is `true`.

```csharp
using WebUntis.Common.Domain.Enums;

client.ConfigureLogging(options =>
{
    options.FilePath = "logs/webuntis.log";
    options.MinimumLevel = ELogLevel.Info;
    options.MaxFileSizeBytes = 5 * 1024 * 1024;
    options.AppendToExistingFile = true;
});
```

| Option | Default | Meaning |
| --- | --- | --- |
| `FilePath` | `webuntis_log.log` | Path of the file. Missing directories are created |
| `MinimumLevel` | `Warning` | `Info` logs every call, `Error` only failures |
| `MaxFileSizeBytes` | 10 MB | A full file is renamed to `<name>.old`. `0` means no limit |
| `AppendToExistingFile` | `true` | `false` overwrites an existing file at the first entry |

## Session (JSON-RPC)

- Log out as soon as you are done. `Dispose` does not do that for you.
- A session expires after a while. The library then discards it, and the next call fails with `WebUntisNotAuthenticatedException` until you log in again.
- One client holds one session. Use a separate instance for every user account.

`OneRosterClient` and `PlatformClient` have no session. They renew their access tokens automatically.

## Timeout and proxy

For OneRoster and Platform, see [Settings](oneroster.md#settings). For JSON-RPC:

```csharp
using System.Net;
using WebUntis.JsonRpc;
using WebUntis.JsonRpc.Application.Session;
using WebUntis.Common.Infrastructure.Logging;
using WebUntis.JsonRpc.Infrastructure.Transport;

var handler = new HttpClientHandler
{
    UseCookies = false, // the library sends the session cookie itself
    Proxy = new WebProxy("http://proxy.example.com:8080")
};

await using var client = new JsonRpcClient("school.webuntis.com", "my-school",
    new HttpJsonRpcTransport(handler, timeout: TimeSpan.FromSeconds(10)),
    new InMemorySession(),
    new Logger());
```

## Dependency injection

```csharp
using Microsoft.Extensions.DependencyInjection;
using WebUntis.JsonRpc;

var services = new ServiceCollection();
services.AddScoped<IJsonRpcClient>(_ => new JsonRpcClient("school.webuntis.com", "my-school"));
```

`OneRosterClient` and `PlatformClient` belong to one school and are reused, so register them as singletons:

```csharp
using Microsoft.Extensions.DependencyInjection;
using WebUntis.Common.Domain.Connection;
using WebUntis.OneRoster;
using WebUntis.Platform;

var services = new ServiceCollection();
var credentials = new ApiCredentials("tenant-id", "client-id", "password");
services.AddSingleton<IOneRosterClient>(_ => new OneRosterClient(WebUntisEnvironment.Integration, credentials));
services.AddSingleton<IPlatformClient>(_ => new PlatformClient(WebUntisEnvironment.Integration, credentials));
```

## Your own logging

Implement `ILogger` of this library to forward entries, for example to `Microsoft.Extensions.Logging`:

```csharp
using Microsoft.Extensions.Logging;
using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Domain.Enums;

public sealed class ForwardingLogger(ILogger<ForwardingLogger> target) : WebUntis.Common.Application.Interfaces.ILogger
{
    public void Configure(LoggingOptions options) { }

    public void Log(ELogLevel level, string message, Exception exception = null)
        => target.Log(level switch
        {
            ELogLevel.Error => LogLevel.Error,
            ELogLevel.Warning => LogLevel.Warning,
            ELogLevel.Info => LogLevel.Information,
            _ => LogLevel.Debug
        }, exception, "{Message}", message);
}
```

## Testing your application

Use `IJsonRpcClient`, `IOneRosterClient` or `IPlatformClient` in your classes and replace it with a mock. To test with real JSON instead, pass your own `HttpMessageHandler`, for OneRoster and Platform through `ApiClientOptions.MessageHandler`. Example for JSON-RPC:

```csharp
using System.Net;

public sealed class FakeServer : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string body = await request.Content.ReadAsStringAsync(cancellationToken);
        string result = body.Contains("\"authenticate\"")
            ? """{"result":{"sessionId":"ABC","personType":2,"personId":1}}"""
            : """{"result":[{"id":1,"name":"Bach"}]}""";

        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(result) };
    }
}
```
