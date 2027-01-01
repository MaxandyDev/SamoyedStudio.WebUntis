# Erste Schritte mit der JSON-RPC-API

[English](../en/getting-started.md)

Diese Seite beschreibt den `JsonRpcClient`. Die anderen Clients haben eigene Anleitungen: [OneRoster](oneroster.md) und
[Platform-API](platform.md).

## 1. Server und Schule finden

Öffne WebUntis im Browser und sieh dir die Adresse an:

```text
https://school.webuntis.com/WebUntis/?school=my-school
        └── Server ───────┘                  └Schule─┘
```

Außerdem brauchst du Benutzername und Passwort eines WebUntis-Kontos. Konten, die sich nur über Single Sign-on anmelden
(z. B. Microsoft oder IServ), haben kein WebUntis-Passwort und lassen sich meist nicht verwenden.

> **Zwei-Faktor-Anmeldung:** WebUntis sperrt diese API für Konten mit aktivierter 2FA. Das ist eine Einschränkung des
> Servers, die die Bibliothek nicht ändern kann. Schalte 2FA bei einem Konto mit umfangreichen Rechten nicht ab. Bitte
> deine Schule um ein eigenes Konto, das nur die Rechte hat, die dein Programm braucht.

## 2. Paket installieren

```bash
dotnet new console -o MyTimetable
cd MyTimetable
dotnet add package Maxandy.WebUntis.JsonRpcOldApi --prerelease
```

## 3. Stundenplan lesen

Dieses vollständige Programm zeigt den Stundenplan einer Klasse für die nächsten sieben Tage. Die Zugangsdaten liest es aus
Umgebungsvariablen, damit sie nicht im Quellcode landen.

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
    client.EnableLogging = true; // ein fehlgeschlagener Logout soll den eigentlichen Fehler nicht verdecken
    await client.LogoutSessionAsync();
}

// Die API erwartet Datumswerte als Zahl im Format JJJJMMTT.
static int ToApiDate(DateTime date) => int.Parse(date.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
```

## Häufige Probleme

| Meldung | Ursache |
| --- | --- |
| `-8504 bad credentials` | Benutzername oder Passwort falsch, oder das Konto nutzt Single Sign-on |
| Anmeldung scheitert trotz richtiger Zugangsdaten | Das Konto nutzt vermutlich die Zwei-Faktor-Anmeldung, siehe [Schritt 1](#1-server-und-schule-finden) |
| `-8509 no right for …` | Deinem Konto fehlt das Recht für diese Methode, siehe [API-Referenz](api-referenz.md) |
| `-8520 not authenticated` | Die Session ist abgelaufen, melde dich neu an |
| `WebUntisNotAuthenticatedException` | `StartSessionAsync` wurde nicht aufgerufen oder ist fehlgeschlagen |
| `WebUntisHttpException` 404 | Falscher Servername, oder der Server der Schule bietet diese API nicht an |

Weiter geht es mit [Beispielen für jede Methode](beispiele.md) oder [Fehlerbehandlung und Logging](konfiguration.md).
