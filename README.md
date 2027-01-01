# SamoyedStudio.WebUntis

[![CI](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/ci.yml/badge.svg)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/ci.yml)
[![Security](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/security.yml/badge.svg)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/security.yml)
[![NuGet](https://img.shields.io/nuget/vpre/SamoyedStudio.WebUntis)](https://www.nuget.org/packages/SamoyedStudio.WebUntis)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/LICENSE)

Unofficial .NET client for **all three APIs of WebUntis**: timetables, substitutions, exams, absences, master data, messages and more as typed C# objects.

[Deutsche Version](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/README.de.md)

> **Version 2.0 is a beta.** The stable version 1.0.0 was published as `Maxandy.WebUntis.JsonRpcOldApi`. It contains **only the JSON-RPC API** and uses other names, see its [documentation](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/tree/v1.0.0). `OneRosterClient` and `PlatformClient` are new in 2.0 and tested with simulated responses, not yet with a real server.

## Which client do I need?

| | `JsonRpcClient` | `OneRosterClient` | `PlatformClient` |
| --- | --- | --- | --- |
| **API** | Classic JSON-RPC API (`jsonrpc.do`) | OneRoster 1.1 | Untis Platform APIs |
| **Login** | WebUntis user account | Platform application | Platform application |
| **Access** | Read | Read | Read and write |
| **Content** | Timetables, substitutions, exams, class register, master data | Schools, users, lessons, school years, enrollments | Master data, timetables, exams, absences, events, messages |
| **Scope** | 23 methods | 22 endpoints | 47 endpoints |
| **Guide** | [Getting started](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/getting-started.md) | [OneRoster](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/oneroster.md) | [Platform API](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/platform.md) |

- **You have a normal WebUntis account:** use `JsonRpcClient`. Whether it works depends on your school's server and the rights of the account. Accounts with two-factor authentication (2FA) cannot use this API.
- **You develop software for several schools:** apply to Untis for a platform application and use `PlatformClient`. Choose `OneRosterClient` if your software already works with the OneRoster standard.

## Features

- Three independent clients with the same error handling, logging and configuration
- Typed results: dates and times are converted, abbreviations become enums
- Access tokens, paging, filters and request limits are handled automatically for OneRoster and Platform
- Protection for real data: writing requests are never repeated automatically, updates can take over all existing values
- Precise exceptions, or optionally an error mode that logs errors instead of throwing them
- Interfaces for dependency injection and tests
- IntelliSense documentation for every public member

## Installation

Requires .NET 10 or later.

```bash
# Version 2.0 (beta) with all three APIs
dotnet add package SamoyedStudio.WebUntis --prerelease

# Version 1.0.0 (stable), JSON-RPC API only
dotnet add package Maxandy.WebUntis.JsonRpcOldApi --version 1.0.0
```

In Visual Studio: **Manage NuGet Packages** → **Browse** → activate **Include prerelease** → search for `SamoyedStudio.WebUntis`.

## Quick start

### JSON-RPC

```csharp
using WebUntis.JsonRpc;

await using var client = new JsonRpcClient("school.webuntis.com", "my-school");
await client.StartSessionAsync("user", "password", "MyApp");

try
{
    foreach (var teacher in await client.GetTeachersAsync())
        Console.WriteLine($"{teacher.Name}: {teacher.ForeName} {teacher.LongName}");
}
finally
{
    await client.LogoutSessionAsync();
}
```

The host name and the school name are part of your WebUntis address:
`https://`**`school.webuntis.com`**`/WebUntis/?school=`**`my-school`**

### OneRoster and Platform

```csharp
using WebUntis.Common.Domain.Connection;
using WebUntis.OneRoster;
using WebUntis.Platform;
using WebUntis.Platform.Application.Queries;

var credentials = new ApiCredentials("tenant-id", "client-id", "password");

using var roster = new OneRosterClient(WebUntisEnvironment.Integration, credentials);
var students = await roster.Students.GetAllAsync();

using var platform = new PlatformClient(WebUntisEnvironment.Integration, credentials);
var timetable = await platform.Timetable.GetAsync(new TimetableQuery
{
    Start = DateTime.Today,
    End = DateTime.Today.AddDays(7),
    Classes = [123]
});
```

`Integration` is the test environment of Untis. `Production` contains the real data of schools.

## Documentation

| Topic | |
| --- | --- |
| **JSON-RPC** | |
| [Getting started](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/getting-started.md) | Login, first timetable, common mistakes |
| [Examples](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/examples.md) | Code snippets for every method |
| [API reference](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/api-reference.md) | Methods, required rights, result types |
| **OneRoster and Platform** | |
| [OneRoster](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/oneroster.md) | Credentials, filters, all methods |
| [Platform API](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/platform.md) | Timetable, master data, absences, events, messages |
| **All clients** | |
| [Errors, logging and configuration](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/configuration.md) | Exceptions, log file, dependency injection, tests |
| [Migration from 1.0.0](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/migration.md) | Changed names and namespaces |
| [Changelog](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/CHANGELOG.md) | Changes per version |

## Contributing and security

Bug reports and pull requests are welcome, see [CONTRIBUTING.md](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/CONTRIBUTING.md).
Please report vulnerabilities privately as described in [SECURITY.md](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/SECURITY.md).

## License

[MIT](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/LICENSE). You may use, change, fork and redistribute the library, also commercially.
In return, the copyright notice **including the link to this repository** has to be kept in all copies and
substantial portions of the code.

This project is not affiliated with Untis GmbH. "Untis" and "WebUntis" are names of their respective owner.
