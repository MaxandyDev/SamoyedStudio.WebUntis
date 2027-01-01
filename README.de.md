# Maxandy.WebUntis.JsonRpcOldApi

[![CI](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/ci.yml/badge.svg)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/ci.yml)
[![Security](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/security.yml/badge.svg)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/actions/workflows/security.yml)
[![NuGet](https://img.shields.io/nuget/v/Maxandy.WebUntis.JsonRpcOldApi)](https://www.nuget.org/packages/Maxandy.WebUntis.JsonRpcOldApi)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/LICENSE)

Inoffizieller .NET-Client für die klassische JSON-RPC-API von WebUntis (`jsonrpc.do`): Stundenpläne, Vertretungen,
Prüfungen, Klassenbucheinträge, Abwesenheiten und Stammdaten als typisierte C#-Objekte.

[English version](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/README.md)

> **Welche API ist das?** WebUntis bietet auch neuere Schnittstellen. Diese Bibliothek deckt die ältere JSON-RPC-API ab,
> wie sie in der API-Dokumentation vom 28.02.2020 beschrieben ist. Ob du sie nutzen kannst, hängt vom Server deiner Schule und
> den Rechten deines Benutzerkontos ab. Konten mit Zwei-Faktor-Anmeldung (2FA) können diese API nicht nutzen.

> **Version 2.0 ist in Entwicklung.** Dieser Stand enthält bereits die neue Struktur, in der die JSON-RPC-API eine von
> mehreren APIs ist, und den neuen [OneRoster-Client](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/oneroster.md).
> Der [Platform-Client](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/platform.md) kann bereits Stammdaten verwalten und
> Stundenpläne, Prüfungen und Abwesenheiten lesen. Weiteres folgt. Die veröffentlichte Version 1.0.0 enthält nur die
> JSON-RPC-API, ihre Dokumentation steht unter [Tag v1.0.0](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/tree/v1.0.0).

## Funktionen

- Alle 23 dokumentierten API-Methoden
- Typisierte Ergebnisse: Datum und Uhrzeit sind umgewandelt, Kürzel werden zu Enums
- Eigene Exceptions für Verbindungs-, Timeout-, HTTP-, Server- und Formatfehler
- Optionaler Fehlermodus, der Fehler loggt, statt sie zu werfen
- Interfaces für Dependency Injection und Tests
- IntelliSense-Dokumentation für jede öffentliche Klasse und Methode

## Installation

Voraussetzung ist .NET 10 oder neuer.

```bash
dotnet add package Maxandy.WebUntis.JsonRpcOldApi
```

In Visual Studio: **NuGet-Pakete verwalten** → **Durchsuchen** → nach `Maxandy.WebUntis.JsonRpcOldApi` suchen.

## Schnellstart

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

## Dokumentation

| Thema | |
| --- | --- |
| [Erste Schritte](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/erste-schritte.md) | Anmeldung, erster Stundenplan, häufige Fehler |
| [Beispiele](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/beispiele.md) | Codebeispiele für jede Methode |
| [Fehler, Logging und Konfiguration](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/konfiguration.md) | Exceptions, Log-Datei, Dependency Injection, Tests |
| [API-Referenz](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/api-referenz.md) | Methoden, benötigte Rechte, Ergebnistypen |
| [OneRoster](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/oneroster.md) | Client für die OneRoster-API (Version 2.0) |
| [Platform-API](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/docs/de/platform.md) | Client für die Platform-APIs von Untis (Version 2.0) |
| [Changelog](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/CHANGELOG.md) | Änderungen je Version (Englisch) |

## Mitmachen und Sicherheit

Fehlermeldungen und Pull Requests sind willkommen, siehe [CONTRIBUTING.md](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/CONTRIBUTING.md).
Sicherheitslücken bitte vertraulich melden, siehe [SECURITY.md](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/SECURITY.md).

## Lizenz

[MIT](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/blob/main/LICENSE). Du darfst die Bibliothek nutzen, ändern, forken und weitergeben, auch kommerziell.
Dafür muss der Copyright-Hinweis **einschließlich des Links zu diesem Repository** in allen Kopien und wesentlichen
Teilen des Codes erhalten bleiben.

Dieses Projekt steht in keiner Verbindung zur Untis GmbH. „Untis“ und „WebUntis“ sind Bezeichnungen des jeweiligen Inhabers.
