# Maxandy.WebUntis.JsonRpcOldApi

[![CI](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/ci.yml/badge.svg)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/ci.yml)
[![Security](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/security.yml/badge.svg)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/security.yml)
[![NuGet](https://img.shields.io/nuget/v/Maxandy.WebUntis.JsonRpcOldApi)](https://www.nuget.org/packages/Maxandy.WebUntis.JsonRpcOldApi)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/LICENSE)

Unofficial .NET client for the classic WebUntis JSON-RPC API (`jsonrpc.do`): timetables, substitutions, exams,
class register events, absences and master data as typed C# objects.

[Deutsche Version](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/README.de.md)

> **Which API is this?** WebUntis also offers newer interfaces. This library covers the older JSON-RPC API,
> as described in the API documentation of 28 February 2020. Whether you can use it depends on your school's server and
> the rights of your user account. Accounts with two-factor authentication (2FA) cannot use this API.

> **Version 2.0 is under development.** This branch already contains the new structure, in which the JSON-RPC API is one of
> several APIs, and the new [OneRoster client](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/oneroster.md).
> The [Platform client](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/platform.md) can already manage master data and read
> timetables, exams and absences. More will follow. The published version 1.0.0 covers the JSON-RPC API only;
> its documentation is available under [tag v1.0.0](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/tree/v1.0.0).

## Features

- All 23 documented API methods
- Typed results: dates and times are converted, abbreviations become enums
- Precise exceptions for connection, timeout, HTTP, server and format errors
- Optional error mode that logs errors instead of throwing them
- Interfaces for dependency injection and tests
- IntelliSense documentation for every public member

## Installation

Requires .NET 10 or later.

```bash
dotnet add package Maxandy.WebUntis.JsonRpcOldApi
```

In Visual Studio: **Manage NuGet Packages** → **Browse** → search for `Maxandy.WebUntis.JsonRpcOldApi`.

## Quick start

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

## Documentation

| Topic | |
| --- | --- |
| [Getting started](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/getting-started.md) | Login, first timetable, common mistakes |
| [Examples](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/examples.md) | Code snippets for every method |
| [Errors, logging and configuration](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/configuration.md) | Exceptions, log file, dependency injection, tests |
| [API reference](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/api-reference.md) | Methods, required rights, result types |
| [OneRoster](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/oneroster.md) | Client for the OneRoster API (version 2.0) |
| [Platform API](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/en/platform.md) | Client for the Untis Platform APIs (version 2.0) |
| [Changelog](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/CHANGELOG.md) | Changes per version |

## Contributing and security

Bug reports and pull requests are welcome, see [CONTRIBUTING.md](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/CONTRIBUTING.md).
Please report vulnerabilities privately as described in [SECURITY.md](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/SECURITY.md).

## License

[MIT](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/LICENSE). You may use, change, fork and redistribute the library, also commercially.
In return, the copyright notice **including the link to this repository** has to be kept in all copies and
substantial portions of the code.

This project is not affiliated with Untis GmbH. "Untis" and "WebUntis" are names of their respective owner.
