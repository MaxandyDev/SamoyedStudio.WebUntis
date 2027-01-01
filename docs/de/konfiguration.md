# Fehler, Logging und Konfiguration

[English](../en/configuration.md)

## Zwei Fehlermodi

| `EnableLogging` | Verhalten bei einem Fehler |
| --- | --- |
| `false` (Standard) | Der Fehler wird als Exception geworfen |
| `true` | Der Fehler landet in der Log-Datei, und die Methode liefert `null`, `0` oder `false`. Dein Programm läuft weiter |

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
    Console.WriteLine("Dieses Konto darf keine Schüler lesen.");
}
catch (WebUntisTimeoutException ex)
{
    Console.WriteLine($"Keine Antwort nach {ex.Timeout.TotalSeconds} s");
}
catch (WebUntisException ex)
{
    Console.WriteLine($"{ex.Method}: {ex.Message}");
}
```

| Exception | Bedeutung | Zusätzliche Eigenschaften |
| --- | --- | --- |
| `WebUntisException` | Basisklasse aller folgenden Fehler | `Method` |
| `WebUntisNotAuthenticatedException` | Keine aktive Session | |
| `WebUntisServerException` | Der Server hat einen Fehler gemeldet | `ErrorCode`, `ErrorData` |
| `WebUntisHttpException` | HTTP-Fehler, z. B. 404 oder 503 | `StatusCode`, `ReasonPhrase`, `ResponseBody` |
| `WebUntisConnectionException` | Server nicht erreichbar | `Server` |
| `WebUntisTimeoutException` | Keine rechtzeitige Antwort | `Timeout` |
| `WebUntisSerializationException` | Unlesbare oder unvollständige Antwort | |

Ungültige Argumente führen zu einer `ArgumentException`. Brichst du einen Aufruf über ein `CancellationToken` ab, bekommst du eine `OperationCanceledException`, auch mit `EnableLogging = true`.

### Logging statt Exceptions

```csharp
client.EnableLogging = true;
client.SetLogFilePath("logs/webuntis.log");

var teachers = await client.GetTeachersAsync();
if (teachers == null)
    Console.WriteLine("Fehlgeschlagen, siehe Log-Datei.");
```

Beachte: `GetPersonIdAsync` liefert `0` sowohl für „nicht gefunden“ als auch nach einem Fehler. `GetLatestImportDateTimeAsync` liefert nach einem Fehler `default(DateTime)`. Wenn du die Fälle unterscheiden musst, verwende Exceptions.

## Log-Datei

Ohne `EnableLogging = true` wird nichts geloggt.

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

| Option | Standard | Bedeutung |
| --- | --- | --- |
| `FilePath` | `webuntis_log.log` | Pfad der Datei. Fehlende Ordner werden angelegt |
| `MinimumLevel` | `Warning` | `Info` loggt jeden Aufruf, `Error` nur Fehler |
| `MaxFileSizeBytes` | 10 MB | Eine volle Datei wird in `<Name>.old` umbenannt. `0` bedeutet unbegrenzt |
| `AppendToExistingFile` | `true` | `false` überschreibt eine vorhandene Datei beim ersten Eintrag |

## Session

- Melde dich ab, sobald du fertig bist. `Dispose` übernimmt das nicht.
- Eine Session läuft nach einiger Zeit ab. Die Bibliothek verwirft sie dann, und weitere Aufrufe scheitern mit `WebUntisNotAuthenticatedException`, bis du dich neu anmeldest.
- Ein Client hält eine Session. Verwende für jedes Benutzerkonto eine eigene Instanz.

## Timeout und Proxy

```csharp
using System.Net;
using WebUntis.JsonRpc;
using WebUntis.JsonRpc.Application.Session;
using WebUntis.Common.Infrastructure.Logging;
using WebUntis.JsonRpc.Infrastructure.Transport;

var handler = new HttpClientHandler
{
    UseCookies = false, // die Bibliothek sendet den Session-Cookie selbst
    Proxy = new WebProxy("http://proxy.example.com:8080")
};

await using var client = new JsonRpcClient("school.webuntis.com", "my-school",
    new HttpJsonRpcTransport(handler, timeout: TimeSpan.FromSeconds(10)),
    new InMemorySession(),
    new Logger());
```

## Dependency Injection

```csharp
using Microsoft.Extensions.DependencyInjection;
using WebUntis.JsonRpc;

var services = new ServiceCollection();
services.AddScoped<IJsonRpcClient>(_ => new JsonRpcClient("school.webuntis.com", "my-school"));
```

## Eigenes Logging

Implementiere `ILogger` dieser Bibliothek, um Einträge weiterzuleiten, zum Beispiel an `Microsoft.Extensions.Logging`:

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

## Eigene Anwendung testen

Verwende in deinen Klassen `IJsonRpcClient` und ersetze es durch einen Mock. Willst du stattdessen mit echtem JSON testen, übergib einen eigenen `HttpMessageHandler`:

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
