# OneRoster

[English](../en/oneroster.md)

`OneRosterClient` liest Schulen, Benutzer, Unterrichte, Schuljahre und Teilnahmen über die
[OneRoster-1.1-API von WebUntis](https://developer.untis.com/api-reference/oneroster-apis/). Die API erlaubt nur Lesezugriffe.

> Dieser Client gehört zu Version 2.0, die noch in Entwicklung ist. Er ist mit simulierten Antworten getestet, aber noch nicht
> mit einem echten Server.

## Zugangsdaten

OneRoster akzeptiert keine WebUntis-Benutzerkonten. Du brauchst eine **Platform-Anwendung**, und die Schule muss sie
aktivieren. Danach gibt es für jede Schule eigene Zugangsdaten:

| Wert | Bedeutung |
| --- | --- |
| Tenant-ID | Kennzeichnet die Schule |
| Client-ID | OIDC-Client-ID deiner Anwendung |
| Passwort | Wird von der Plattform erzeugt. Das ist **nicht** das OIDC-Client-Secret |

Es gibt zwei getrennte Umgebungen mit eigenen Zugangsdaten: `WebUntisEnvironment.Integration` zum Testen und
`WebUntisEnvironment.Production` für echte Daten.

## Erster Aufruf

```csharp
using WebUntis.Common.Domain.Connection;
using WebUntis.OneRoster;

var credentials = new ApiCredentials(
    Environment.GetEnvironmentVariable("UNTIS_TENANT_ID") ?? "",
    Environment.GetEnvironmentVariable("UNTIS_CLIENT_ID") ?? "",
    Environment.GetEnvironmentVariable("UNTIS_PASSWORD") ?? "");

using var roster = new OneRosterClient(WebUntisEnvironment.Integration, credentials);

foreach (var student in await roster.Students.GetAllAsync())
    Console.WriteLine($"{student.FamilyName}, {student.GivenName}");
```

An- und Abmelden ist nicht nötig. Der Client holt die Zugriffstoken selbst und erneuert sie. Erzeuge ihn einmal und verwende
ihn mehrfach.

## Was du wissen musst

- **Eine „Class“ ist ein Unterricht.** `RosterClass` ist zum Beispiel „Biologie bei Herrn Schmidt“ und nicht die Klasse „9A“.
- Es werden **nur Personen mit Benutzerkonto** geliefert.
- `Status` beschreibt die Person, `IsEnabled` das Benutzerkonto. Ausgetretene Personen haben den Status `ToBeDeleted`.
- `Enrollments.GetAllAsync` und `GetBySchoolAsync` liefern nur das **aktuelle Schuljahr**.
- Die Personen-ID ist nur zusammen mit der Rolle eindeutig. Ein Schüler und ein Lehrer können beide die ID 42 haben.

## Methoden

Jede Liste hat die Methoden `GetAllAsync` (alle Seiten), `GetPageAsync` (eine Seite) und `GetAsync` (ein Eintrag über seine
`SourcedId`).

| Eigenschaft | Inhalt | Zusätzliche Methoden |
| --- | --- | --- |
| `Organizations`, `Schools` | Schulen. Beide liefern dieselben Daten | |
| `Users` | Benutzer aller Rollen | |
| `Students`, `Teachers` | Schüler oder Lehrer | `GetBySchoolAsync`, `GetByClassAsync` |
| `Classes` | Unterrichte | |
| `AcademicSessions` | Schuljahre | |
| `Enrollments` | Wer an welchem Unterricht teilnimmt | `GetBySchoolAsync`, `GetByClassAsync` |

## Filter, Sortierung und Seiten

```csharp
using WebUntis.Common.Application.Queries;
using WebUntis.Common.Domain.Enums;

var users = await roster.Users.GetAllAsync(new ListQuery
{
    Filter = ApiFilter.Where("role", EFilterOperator.Equal, "student")
        .And("familyName", EFilterOperator.Contains, "mann"),
    SortBy = "familyName",
    Limit = 500 // Einträge pro Seite
});

// Nur Änderungen seit dem letzten Abgleich
var changes = await roster.Users.GetAllAsync(new ListQuery
{
    Filter = ApiFilter.ChangedAfter(DateTimeOffset.UtcNow.AddDays(-1))
});
```

Die Feldnamen stammen aus dem OneRoster-Standard, z. B. `familyName`. Ein Filter hat höchstens zwei Bedingungen. Das ist eine
Grenze der API.

## Lehrer und Schüler eines Unterrichts

```csharp
foreach (var lesson in await roster.Classes.GetPageAsync(new() { Limit = 10 }))
{
    var teachers = await roster.Teachers.GetByClassAsync(lesson.SourcedId);
    var students = await roster.Students.GetByClassAsync(lesson.SourcedId);
    Console.WriteLine($"{lesson.Title}: {teachers.Count} Lehrer, {students.Count} Schüler");
}
```

## IDs und Zusatzdaten

```csharp
using WebUntis.OneRoster.Domain.Entities;

var teacher = (await roster.Teachers.GetPageAsync(new() { Limit = 1 })).First();
Console.WriteLine(teacher.GetUserId(UserIdentifierTypes.ShortName));

foreach (var (name, value) in teacher.Metadata)
    Console.WriteLine($"{name}: {value}");
```

`Metadata` enthält die Ergänzungen von WebUntis, bei Benutzern z. B. Geschlecht, Geburtsdatum und Benutzergruppe, bei
Unterrichten z. B. die beteiligten Klassen und den Zeitraum.

## Fehler

Die beiden Fehlermodi und die Log-Datei funktionieren wie unter
[Fehler, Logging und Konfiguration](konfiguration.md) beschrieben. Diese Exceptions kommen hinzu:

| Exception | Bedeutung | Zusätzliche Eigenschaften |
| --- | --- | --- |
| `WebUntisAuthenticationException` | Zugangsdaten abgelehnt | `StatusCode`, `ResponseBody` |
| `WebUntisApiException` | Der Server hat die Anfrage mit Begründung abgelehnt | `StatusCode`, `ErrorCode`, `RequestId`, `ValidationErrors` |

Beide sind von `WebUntisHttpException` abgeleitet. Eine unbekannte ID führt zum Status 404.

Ist der Server überlastet (HTTP 429 oder 503), wartet der Client und versucht es bis zu zwei weitere Male.

## Einstellungen

```csharp
using System.Net;
using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Domain.Connection;
using WebUntis.OneRoster;

using var handler = new HttpClientHandler { Proxy = new WebProxy("http://proxy.example.com:8080") };

using var client = new OneRosterClient(WebUntisEnvironment.Integration, new ApiCredentials("tenant", "client", "password"),
    new ApiClientOptions
    {
        Timeout = TimeSpan.FromSeconds(10),
        MaxRequestsPerSecond = 20,
        MessageHandler = handler
    });
```

Untis erlaubt 40 Anfragen pro Sekunde und Anwendung. Das ist auch der Standardwert.
