# Platform-API

[English](../en/platform.md)

`PlatformClient` bietet Zugriff auf Stammdaten, Stundenpläne, Prüfungen, Unterrichte und Abwesenheiten über die
[Platform-APIs von Untis](https://developer.untis.com/api-reference/webuntis-apis/).

> Dieser Client gehört zu Version 2.0, die noch in Entwicklung ist. Bisher enthält er die unten aufgeführten Methoden. Das
> Schreiben von Abwesenheiten, Veranstaltungen und Nachrichten folgt. Er ist mit simulierten Antworten getestet, aber noch nicht
> mit einem echten Server.

Er verwendet dieselben [Zugangsdaten und Umgebungen](oneroster.md#zugangsdaten) wie der OneRoster-Client.

## Erster Aufruf

```csharp
using WebUntis.Common.Domain.Connection;
using WebUntis.Platform;

var credentials = new ApiCredentials(
    Environment.GetEnvironmentVariable("UNTIS_TENANT_ID") ?? "",
    Environment.GetEnvironmentVariable("UNTIS_CLIENT_ID") ?? "",
    Environment.GetEnvironmentVariable("UNTIS_PASSWORD") ?? "");

using var platform = new PlatformClient(WebUntisEnvironment.Integration, credentials);

foreach (var room in await platform.Rooms.GetAllAsync())
    Console.WriteLine($"{room.ShortName}: {room.Capacity} Plätze");
```

Erzeuge den Client einmal und verwende ihn mehrfach. Zugriffstoken werden automatisch geholt und erneuert.

## Methoden

| Bereich | Methoden |
| --- | --- |
| `Students` | Lesen, anlegen, ändern, `SetNationalIdsAsync` |
| `Teachers`, `LegalGuardians` | Lesen, anlegen, ändern, `SetNationalIdsAsync` |
| `Classes`, `Users` | Lesen, anlegen, ändern |
| `Rooms`, `Subjects` | `GetAllAsync`, `GetPageAsync`, `GetAsync` (über die externe ID) |
| `Timetable` | `GetAsync`, `GetPeriodsAsync`, `GetDeletedPeriodsAsync` |
| `Exams` | `GetAllAsync`, `GetTypesAsync` |
| `Lessons` | `GetAllAsync` |
| `StudentAbsences` | `GetAsync`, `GetReportByStudentAsync`, `GetReportByClassAsync`, `GetLessonReportAsync` |
| `TeacherAbsences` | `GetReasonsAsync` |

„Lesen“ steht für `GetAllAsync`, `GetPageAsync` und `GetAsync`, „anlegen“ für `CreateAsync` und „ändern“ für `UpdateAsync`.
Stammdaten löschen kann die API nicht.

[Filter, Sortierung und Seiten](oneroster.md#filter-sortierung-und-seiten) funktionieren wie bei OneRoster. Die Eigenschaften
heißen so wie in der Dokumentation von Untis.

## Stammdaten anlegen und ändern

> **Teste schreibende Methoden zuerst in der Testumgebung.** Mit `WebUntisEnvironment.Production` ändern sie sofort die echten
> Daten der Schule.

```csharp
using WebUntis.Platform.Application.Inputs;

// Anlegen
await platform.Students.CreateAsync([
    new StudentInput
    {
        LastName = "Mustermann",
        Forename = "Erika",
        ShortName = "MustermannE",
        ExternKey = "S-1001",
        ClassAssignment = new() { ClassName = "1A", StartDate = new DateOnly(2026, 9, 1) }
    }
]);

// Ändern: laden, alle Werte übernehmen, einen davon ändern
var student = await platform.Students.GetAsync("S-1001");
await platform.Students.UpdateAsync([StudentInput.FromExisting(student) with { Text = "Neuer Text" }]);

// Nur die nationale ID ändern oder löschen
await platform.Students.SetNationalIdsAsync(new Dictionary<long, string> { [student.Id] = "N-42" });
```

- **Verwende zum Ändern immer `FromExisting`.** Untis dokumentiert nicht, ob nicht gesendete Werte erhalten bleiben oder gelöscht
  werden. `FromExisting` übernimmt deshalb alle aktuellen Werte. Ausgenommen sind die Klassen von Schülern, weil die API sie als
  Liste liefert, aber nur eine einzelne annimmt.
- Werte mit `null` werden nicht gesendet. Ein Feld lässt sich damit also nicht leeren.
- Alle Einträge eines Aufrufs gehen in einer Anfrage an den Server. Findet er Fehler, listet `WebUntisApiException.ValidationErrors`
  sie mit der Position des Eintrags auf.
- **Schreibende Anfragen werden nie automatisch wiederholt.** Prüfe nach einem Timeout, ob die Daten gespeichert wurden, bevor du es
  noch einmal versuchst. Sonst könnten doppelte Einträge entstehen.
- Hat ein Schüler oder Lehrer noch kein Benutzerkonto und ist `User` gesetzt, legt `UpdateAsync` eines an.
- `Users.CreateAsync(users, sendPasswords: false)` verhindert die Nachricht mit den Passwörtern an den Administrator.

### Klassen und Schüler eines Schuljahres

```csharp
using WebUntis.Common.Application.Queries;
using WebUntis.OneRoster;

// Die Schuljahre liefert OneRoster. Ihre ID ist in beiden APIs gleich.
static async Task<long> GetCurrentYearAsync(OneRosterClient roster)
{
    DateOnly today = DateOnly.FromDateTime(DateTime.Today);
    var years = await roster.AcademicSessions.GetAllAsync();
    return long.Parse(years.First(y => y.StartDate <= today && today <= y.EndDate).SourcedId);
}

long yearId = 20; // Ergebnis von GetCurrentYearAsync
var classes = await platform.Classes.GetAllAsync(new ListQuery { Filter = ApiFilter.Raw($"schoolyearId={yearId}") });
var students = await platform.Students.GetAllAsync(yearId);
```

Ohne Schuljahr werden Klassen und Klassenzuordnungen aller Schuljahre geliefert. Anders als bei OneRoster ist eine Klasse hier eine
Schulklasse wie „1A“.

## Stundenplan

```csharp
using WebUntis.Platform.Application.Queries;

var timetable = await platform.Timetable.GetAsync(new TimetableQuery
{
    Start = DateTime.Today,
    End = DateTime.Today.AddDays(7),
    Classes = [123] // interne WebUntis-ID
});

foreach (var period in timetable.Periods.Where(p => !p.IsCancelled).OrderBy(p => p.Start))
{
    var subjects = timetable.MasterData.GetSubjects(period).Select(s => s.DisplayName);
    var teachers = timetable.MasterData.GetTeachers(period).Select(t => t.DisplayName);
    Console.WriteLine($"{period.Start:g} {string.Join(", ", subjects)} ({string.Join(", ", teachers)})");
}
```

- Ein Zeitraum allein reicht nicht. Die API verlangt mindestens eine Klasse, einen Lehrer, Schüler, Raum, Unterricht oder eine
  Stunde, oder `ChangedAfter`.
- `GetTeachers`, `GetRooms` und die übrigen Methoden von `MasterData` lassen entfernte Elemente weg, z. B. den fehlenden Lehrer
  bei einer Vertretung. `period.Teachers` enthält alle mit ihrem `Status`.
- Schüler sind nur mit `IncludeStudents = true` enthalten.
- Eine Doppelstunde besteht aus zwei Stunden, weil jede einzeln entfallen kann.

### Nur Änderungen laden

```csharp
using WebUntis.Platform.Application.Queries;

DateTimeOffset lastSync = DateTimeOffset.UtcNow.AddHours(-1); // hier den gespeicherten Zeitpunkt laden
DateTimeOffset now = DateTimeOffset.UtcNow;

var changed = await platform.Timetable.GetAsync(new TimetableQuery
{
    Start = new DateTime(2026, 9, 1),
    End = new DateTime(2027, 6, 30),
    ChangedAfter = lastSync
});
var deleted = await platform.Timetable.GetDeletedPeriodsAsync(lastSync);

// „now“ erst als neuen Zeitpunkt speichern, wenn beide Aufrufe erfolgreich waren.
```

## Prüfungen und Unterrichte

```csharp
var types = (await platform.Exams.GetTypesAsync()).ToDictionary(t => t.Id);

foreach (var exam in await platform.Exams.GetAllAsync(new DateOnly(2026, 9, 1), new DateOnly(2026, 9, 30)))
{
    string type = exam.ExamType is { } id && types.TryGetValue(id, out var examType) ? examType.Name : "-";
    Console.WriteLine($"{exam.Start:g} {exam.ExamName} ({type})");
}

foreach (var lesson in await platform.Lessons.GetAllAsync(start: new DateOnly(2026, 9, 1), end: new DateOnly(2026, 9, 30)))
    Console.WriteLine($"{lesson.DisplayName}: {lesson.Students.Count}");
```

`Lessons` enthält im Gegensatz zu OneRoster auch Schüler ohne Benutzerkonto.

## Abwesenheiten

```csharp
var start = new DateTime(2026, 9, 1);
var end = new DateTime(2026, 10, 1);

// Summen und einzelne Fehlzeiten einer Klasse
var report = await platform.StudentAbsences.GetReportByClassAsync("1A", start, end);
foreach (var student in report.Students)
    Console.WriteLine($"{student.StudentId}: {student.Totals.Hours} h, {student.UnexcusedTotals.Hours} h unentschuldigt");

// Abwesenheiten wie eingetragen, für bis zu 1000 Schüler
var absences = await platform.StudentAbsences.GetAsync([1, 2, 3], start, end);

// Fehlzeiten im Verhältnis zu den Stunden jedes Unterrichts
var lessons = await platform.StudentAbsences.GetLessonReportAsync(studentId: 1);

var reasons = await platform.TeacherAbsences.GetReasonsAsync();
```

Nutzt die Schule das Klassenbuch nicht, führen diese Aufrufe zum HTTP-Status 404.

## Zeitzonen

`DateTime`-Werte sind Zeiten in der Zeitzone der Schule und werden nie umgerechnet. Das gilt auch für `Start` und `End`.
`DateTimeOffset`-Werte wie `ChangedAfter` sind genaue Zeitpunkte.

## Fehler und Einstellungen

Siehe [Fehler](oneroster.md#fehler) und [Einstellungen](oneroster.md#einstellungen) des OneRoster-Clients. Beide Clients verhalten
sich gleich. Neue Werte, die Untis in der API ergänzt, erscheinen in Enums als `Unknown` und führen nicht zu einem Fehler.
