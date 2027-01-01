# SamoyedStudio.WebUntis

[![CI](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/ci.yml/badge.svg)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/ci.yml)
[![Security](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/security.yml/badge.svg)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/security.yml)
[![NuGet](https://img.shields.io/nuget/vpre/SamoyedStudio.WebUntis)](https://www.nuget.org/packages/SamoyedStudio.WebUntis)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/LICENSE)

Inoffizieller .NET-Client für **alle drei APIs von WebUntis**: Stundenpläne, Vertretungen, Prüfungen, Abwesenheiten, Stammdaten, Nachrichten und mehr als typisierte C#-Objekte.

[English version](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/README.md)

> **Version 2.0 ist eine Beta.** Die stabile Version 1.0.0 ist unter dem Namen `Maxandy.WebUntis.JsonRpcOldApi` erschienen. Sie enthält **nur die JSON-RPC-API** und verwendet andere Namen, siehe ihre [Dokumentation](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/tree/v1.0.0). `OneRosterClient` und `PlatformClient` sind neu in 2.0 und mit simulierten Antworten getestet, aber noch nicht mit einem echten Server.

## Welchen Client brauche ich?

| | `JsonRpcClient` | `OneRosterClient` | `PlatformClient` |
| --- | --- | --- | --- |
| **API** | Klassische JSON-RPC-API (`jsonrpc.do`) | OneRoster 1.1 | Untis Platform APIs |
| **Anmeldung** | WebUntis-Benutzerkonto | Platform-Anwendung | Platform-Anwendung |
| **Zugriff** | Lesen | Lesen | Lesen und schreiben |
| **Inhalt** | Stundenpläne, Vertretungen, Prüfungen, Klassenbuch, Stammdaten | Schulen, Benutzer, Unterrichte, Schuljahre, Teilnahmen | Stammdaten, Stundenpläne, Prüfungen, Abwesenheiten, Veranstaltungen, Nachrichten |
| **Umfang** | 23 Methoden | 22 Endpunkte | 47 Endpunkte |
| **Anleitung** | [Erste Schritte](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/erste-schritte.md) | [OneRoster](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/oneroster.md) | [Platform API](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/platform.md) |

- **Du hast ein normales WebUntis-Konto:** nimm den `JsonRpcClient`. Ob er funktioniert, hängt vom Server deiner Schule und den Rechten des Kontos ab. Konten mit Zwei-Faktor-Anmeldung (2FA) können diese API nicht nutzen.
- **Du entwickelst Software für mehrere Schulen:** beantrage bei Untis eine Platform-Anwendung und nimm den `PlatformClient`. Der `OneRosterClient` passt, wenn deine Software bereits den Standard OneRoster verwendet.

## Funktionen

- Drei unabhängige Clients mit gleicher Fehlerbehandlung, gleichem Logging und gleicher Konfiguration
- Typisierte Ergebnisse: Datum und Uhrzeit sind umgewandelt, Kürzel werden zu Enums
- Zugriffstoken, Seiten, Filter und Anfragelimits werden bei OneRoster und Platform automatisch behandelt
- Schutz für echte Daten: Schreibende Anfragen werden nie automatisch wiederholt, Änderungen können alle vorhandenen Werte übernehmen
- Genaue Exceptions oder auf Wunsch ein Fehlermodus, der Fehler loggt, statt sie zu werfen
- Interfaces für Dependency Injection und Tests
- IntelliSense-Dokumentation für jede öffentliche Klasse und Methode

## Installation

Voraussetzung ist .NET 10 oder neuer.

```bash
# Version 2.0 (Beta) mit allen drei APIs
dotnet add package SamoyedStudio.WebUntis --prerelease

# Version 1.0.0 (stabil), nur JSON-RPC-API
dotnet add package Maxandy.WebUntis.JsonRpcOldApi --version 1.0.0
```

In Visual Studio: **NuGet-Pakete verwalten** → **Durchsuchen** → **Vorabversion einbeziehen** aktivieren → nach `SamoyedStudio.WebUntis` suchen.

## Schnellstart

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

Servername und Schulname stehen in der WebUntis-Adresse deiner Schule:
`https://`**`school.webuntis.com`**`/WebUntis/?school=`**`my-school`**

### OneRoster und Platform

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

`Integration` ist die Testumgebung von Untis. `Production` enthält die echten Daten der Schulen.

## Dokumentation

| Thema | |
| --- | --- |
| **JSON-RPC** | |
| [Erste Schritte](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/erste-schritte.md) | Anmeldung, erster Stundenplan, häufige Fehler |
| [Beispiele](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/beispiele.md) | Codebeispiele für jede Methode |
| [API-Referenz](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/api-referenz.md) | Methoden, benötigte Rechte, Ergebnistypen |
| **OneRoster und Platform** | |
| [OneRoster](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/oneroster.md) | Zugangsdaten, Filter, alle Methoden |
| [Platform API](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/platform.md) | Stundenplan, Stammdaten, Abwesenheiten, Veranstaltungen, Nachrichten |
| **Alle Clients** | |
| [Fehler, Logging und Konfiguration](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/konfiguration.md) | Exceptions, Log-Datei, Dependency Injection, Tests |
| [Umstieg von 1.0.0](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/umstieg.md) | Geänderte Namen und Namespaces |
| [Changelog](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/CHANGELOG.md) | Änderungen je Version (Englisch) |

## Mitmachen und Sicherheit

Fehlermeldungen und Pull Requests sind willkommen, siehe [CONTRIBUTING.md](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/CONTRIBUTING.md).
Sicherheitslücken bitte vertraulich melden, siehe [SECURITY.md](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/SECURITY.md).

## Lizenz

[MIT](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/LICENSE). Du darfst die Bibliothek nutzen, ändern, forken und weitergeben, auch kommerziell.
Dafür muss der Copyright-Hinweis **einschließlich des Links zu diesem Repository** in allen Kopien und wesentlichen
Teilen des Codes erhalten bleiben.

Dieses Projekt steht in keiner Verbindung zur Untis GmbH. „Untis“ und „WebUntis“ sind Bezeichnungen des jeweiligen Inhabers.
