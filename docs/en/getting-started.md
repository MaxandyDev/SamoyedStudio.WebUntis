# Getting started with the JSON-RPC API

[Deutsch](../de/erste-schritte.md)

This page describes `JsonRpcClient`. The other clients have their own guides: [OneRoster](oneroster.md) and
[Platform API](platform.md).

## 1. Find server and school

Open WebUntis in your browser and look at the address:

```text
https://school.webuntis.com/WebUntis/?school=my-school
        └── server ───────┘                  └school─┘
```

You also need the user name and password of a WebUntis account. Accounts that can only log in through single sign-on
(e.g. Microsoft or IServ) have no WebUntis password and usually cannot be used.

> **Two-factor authentication:** WebUntis blocks this API for accounts with activated 2FA. This is a restriction of the
> server that the library cannot change. Do not turn off 2FA on an account with extensive rights. Ask your school for a
> separate account that only has the rights your program needs.

## 2. Install the package

```bash
dotnet new console -o MyTimetable
cd MyTimetable
dotnet add package Maxandy.WebUntis.JsonRpcOldApi --prerelease
```

## 3. Read a timetable

This complete program shows the timetable of a class for the next seven days. It reads the credentials from environment
variables, so they do not end up in the source code.

```csharp
using System.Globalization;
using WebUntis.JsonRpc;
using WebUntis.JsonRpc.Domain.Enums;
using WebUntis.Common.Domain.Exceptions;

string user = Environment.GetEnvironmentVariable("WEBUNTIS_USER") ?? "";
string password = Environment.GetEnvironmentVariable("WEBUNTIS_PASSWORD") ?? "";

await using var client = new JsonRpcClient("school.webuntis.com", "my-school");

try
{
    await client.StartSessionAsync(user, password, "MyTimetable");

    var classes = await client.GetSchoolClassesAsync();
    var schoolClass = classes.First(c => c.Name == "1A");

    var periods = await client.GetTimetableAsync(schoolClass.Id, EElementType.Klasse,
        ToApiDate(DateTime.Today), ToApiDate(DateTime.Today.AddDays(7)));

    foreach (var period in periods.OrderBy(p => p.Date).ThenBy(p => p.StartTime))
        Console.WriteLine($"{period.Date:d} {period.StartTime:hh\\:mm} {period.Code}");
}
catch (WebUntisException ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    client.EnableLogging = true; // a failed logout should not hide the original error
    await client.LogoutSessionAsync();
}

// The API expects dates as numbers in the format YYYYMMDD.
static int ToApiDate(DateTime date) => int.Parse(date.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
```

## Common problems

| Message | Cause |
| --- | --- |
| `-8504 bad credentials` | User name or password is wrong, or the account uses single sign-on |
| Login fails although user name and password are correct | The account probably uses two-factor authentication, see [step 1](#1-find-server-and-school) |
| `-8509 no right for …` | Your account lacks the right for this method, see the [API reference](api-reference.md) |
| `-8520 not authenticated` | The session has expired; log in again |
| `WebUntisNotAuthenticatedException` | `StartSessionAsync` was not called or failed |
| `WebUntisHttpException` 404 | Wrong server name, or the school's server does not offer this API |

Next: [examples for every method](examples.md) or [error handling and logging](configuration.md).
