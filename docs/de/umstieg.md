# Umstieg von 1.0.0 auf 2.0

[English](../en/migration.md)

Version 2.0 enthält drei APIs statt einer. Deshalb heißen Klassen und Namespaces der JSON-RPC-API jetzt anders. **Methoden, Parameter und Ergebnisse sind unverändert.** Du musst nur Namen ersetzen.

## 1. Paket ersetzen

Das Paket hat einen neuen Namen, weil es nicht mehr nur die alte JSON-RPC-API enthält.

```bash
dotnet remove package Maxandy.WebUntis.JsonRpcOldApi
dotnet add package SamoyedStudio.WebUntis --prerelease
```

## 2. Klassennamen ersetzen

| 1.0.0 | 2.0 |
| --- | --- |
| `WebUntisClient` | `JsonRpcClient` |
| `IClient` | `IJsonRpcClient` |
| `IWebUntisTransport` | `IJsonRpcTransport` |
| `HttpWebUntisTransport` | `HttpJsonRpcTransport` |
| `WebUntisRequest` | `JsonRpcRequest` |

Die meisten Programme verwenden nur den ersten.

## 3. Namespaces ersetzen

| Verwendet für | 1.0.0 | 2.0 |
| --- | --- | --- |
| Client, `IJsonRpcClient` | `WebUntis.Application.Client`, `WebUntis.Application.Interfaces` | `WebUntis.JsonRpc` |
| Ergebnisse, z. B. `Teacher` | `WebUntis.Domain.Entities` | `WebUntis.JsonRpc.Domain.Entities` |
| Enums, z. B. `EElementType` | `WebUntis.Domain.Enums` | `WebUntis.JsonRpc.Domain.Enums` |
| `ELogLevel` | `WebUntis.Domain.Enums` | `WebUntis.Common.Domain.Enums` |
| `WebUntisServerException`, `WebUntisNotAuthenticatedException` | `WebUntis.Domain.Exceptions` | `WebUntis.JsonRpc.Domain.Exceptions` |
| Alle anderen Exceptions | `WebUntis.Domain.Exceptions` | `WebUntis.Common.Domain.Exceptions` |
| `GetTimetableCustomizableCommand` | `WebUntis.Application.Commands` | `WebUntis.JsonRpc.Application.Commands` |
| `LoggingOptions` | `WebUntis.Application.Configuration` | `WebUntis.Common.Application.Configuration` |
| `ILogger` | `WebUntis.Application.Interfaces` | `WebUntis.Common.Application.Interfaces` |
| `Logger` | `WebUntis.Infrastructure.Logging` | `WebUntis.Common.Infrastructure.Logging` |
| `ISession`, `IJsonRpcTransport` | `WebUntis.Application.Interfaces` | `WebUntis.JsonRpc.Application.Interfaces` |
| `InMemorySession` | `WebUntis.Application.Session` | `WebUntis.JsonRpc.Application.Session` |
| `HttpJsonRpcTransport` | `WebUntis.Infrastructure.Transport` | `WebUntis.JsonRpc.Infrastructure.Transport` |
| `JsonRpcRequest` | `WebUntis.Infrastructure.Protocol` | `WebUntis.JsonRpc.Infrastructure.Protocol` |

In Visual Studio schlägt die Glühbirne (Strg + .) bei einem markierten Namen das passende `using` vor.

## Beispiel

```diff
-using WebUntis.Application.Client;
-using WebUntis.Domain.Exceptions;
+using WebUntis.Common.Domain.Exceptions;
+using WebUntis.JsonRpc;

-await using var client = new WebUntisClient("school.webuntis.com", "my-school");
+await using var client = new JsonRpcClient("school.webuntis.com", "my-school");
```

## Was neu ist

Der [OneRoster-Client](oneroster.md) und der [Platform-Client](platform.md) kommen zusätzlich dazu. Sie brauchen andere Zugangsdaten und ändern für vorhandene Programme nichts.
