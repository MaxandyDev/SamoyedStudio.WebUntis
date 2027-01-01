# Migration from 1.0.0 to 2.0

[Deutsch](../de/umstieg.md)

Version 2.0 contains three APIs instead of one. Therefore, classes and namespaces of the JSON-RPC API have new names. **The methods, parameters and results are unchanged.** Only names have to be replaced.

## 1. Replace the package

The package has a new name, because it no longer contains only the old JSON-RPC API.

```bash
dotnet remove package Maxandy.WebUntis.JsonRpcOldApi
dotnet add package SamoyedStudio.WebUntis --prerelease
```

## 2. Replace class names

| 1.0.0 | 2.0 |
| --- | --- |
| `WebUntisClient` | `JsonRpcClient` |
| `IClient` | `IJsonRpcClient` |
| `IWebUntisTransport` | `IJsonRpcTransport` |
| `HttpWebUntisTransport` | `HttpJsonRpcTransport` |
| `WebUntisRequest` | `JsonRpcRequest` |

Most programs only use the first one.

## 3. Replace namespaces

| Used for | 1.0.0 | 2.0 |
| --- | --- | --- |
| Client, `IJsonRpcClient` | `WebUntis.Application.Client`, `WebUntis.Application.Interfaces` | `WebUntis.JsonRpc` |
| Results, e.g. `Teacher` | `WebUntis.Domain.Entities` | `WebUntis.JsonRpc.Domain.Entities` |
| Enums, e.g. `EElementType` | `WebUntis.Domain.Enums` | `WebUntis.JsonRpc.Domain.Enums` |
| `ELogLevel` | `WebUntis.Domain.Enums` | `WebUntis.Common.Domain.Enums` |
| `WebUntisServerException`, `WebUntisNotAuthenticatedException` | `WebUntis.Domain.Exceptions` | `WebUntis.JsonRpc.Domain.Exceptions` |
| All other exceptions | `WebUntis.Domain.Exceptions` | `WebUntis.Common.Domain.Exceptions` |
| `GetTimetableCustomizableCommand` | `WebUntis.Application.Commands` | `WebUntis.JsonRpc.Application.Commands` |
| `LoggingOptions` | `WebUntis.Application.Configuration` | `WebUntis.Common.Application.Configuration` |
| `ILogger` | `WebUntis.Application.Interfaces` | `WebUntis.Common.Application.Interfaces` |
| `Logger` | `WebUntis.Infrastructure.Logging` | `WebUntis.Common.Infrastructure.Logging` |
| `ISession`, `IJsonRpcTransport` | `WebUntis.Application.Interfaces` | `WebUntis.JsonRpc.Application.Interfaces` |
| `InMemorySession` | `WebUntis.Application.Session` | `WebUntis.JsonRpc.Application.Session` |
| `HttpJsonRpcTransport` | `WebUntis.Infrastructure.Transport` | `WebUntis.JsonRpc.Infrastructure.Transport` |
| `JsonRpcRequest` | `WebUntis.Infrastructure.Protocol` | `WebUntis.JsonRpc.Infrastructure.Protocol` |

In Visual Studio, the light bulb (Ctrl + .) on a marked name suggests the correct `using`.

## Example

```diff
-using WebUntis.Application.Client;
-using WebUntis.Domain.Exceptions;
+using WebUntis.Common.Domain.Exceptions;
+using WebUntis.JsonRpc;

-await using var client = new WebUntisClient("school.webuntis.com", "my-school");
+await using var client = new JsonRpcClient("school.webuntis.com", "my-school");
```

## What is new

The [OneRoster client](oneroster.md) and the [Platform client](platform.md) are additional. They need other credentials and do not change anything for existing programs.
