# Beispiele für die JSON-RPC-API

[English](../en/examples.md)

Beispiele für die anderen Clients stehen in deren Anleitungen: [OneRoster](oneroster.md) und [Platform-API](platform.md).

Alle Beispiele setzen einen angemeldeten `client` wie in [Erste Schritte](erste-schritte.md) und diese Namespaces voraus:

```csharp
using WebUntis.JsonRpc;
using WebUntis.JsonRpc.Application.Commands;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Domain.Enums;
```

Datumswerte übergibst du als Zahl im Format `JJJJMMTT`, z. B. `20250113` für den 13.01.2025. Ergebnisse enthalten `DateTime` und `TimeSpan`.

**Inhalt:** [Stundenplan](#stundenplan) · [Vertretungen](#vertretungen) · [Abwesenheiten](#abwesenheiten) · [Klassenbuch](#klassenbuch) · [Prüfungen](#prüfungen) · [Stammdaten](#stammdaten) · [Schulkalender](#schulkalender) · [Personen und Import](#personen-und-import) · [Mehrere Anfragen gleichzeitig](#mehrere-anfragen-gleichzeitig)

## Stundenplan

### Einfacher Stundenplan

Enthält nur Ids. Ohne Datum liefert der Server den heutigen Plan.

```csharp
List<Period> periods = await client.GetTimetableAsync(71, EElementType.Klasse, 20250113, 20250117);

foreach (Period period in periods)
{
    string teachers = string.Join(", ", period.TeacherIds);
    Console.WriteLine($"{period.Date:d} {period.StartTime:hh\\:mm}-{period.EndTime:hh\\:mm} {teachers}");
}

var cancelled = periods.Where(p => p.Code == EPeriodCode.Cancelled);
```

### Stundenplan mit Namen und Zusatzangaben

```csharp
var options = new GetTimetableCustomizableCommand.TimetableCustomizableOptions
{
    Element = new GetTimetableCustomizableCommand.TimetableElement("1A", EElementType.Klasse, EKeyType.Name),
    StartDate = 20250113,
    EndDate = 20250117,
    ShowInfo = true,
    ShowSubstText = true,
    TeacherFields = ["id", "name"],
    SubjectFields = ["id", "longname"],
    RoomFields = ["name"]
};

foreach (Period period in await client.GetTimetableCustomizableAsync(options))
{
    string subjects = string.Join(", ", period.Subjects.Select(s => s.LongName));
    string teachers = string.Join(", ", period.Teachers.Select(t => t.Name));
    Console.WriteLine($"{period.StartTime:hh\\:mm} {subjects} ({teachers}) {period.SubstitutionText} {period.Info}");
}
```

Nur angefragte Felder sind gefüllt. Alle anderen sind `null`.

## Vertretungen

```csharp
foreach (Substitution substitution in await client.GetSubstitutionsAsync(20250113, 20250117))
{
    Console.WriteLine($"{substitution.Date:d} {substitution.StartTime:hh\\:mm} {substitution.Type} {substitution.Text}");

    foreach (SubstitutionElementRef teacher in substitution.Teachers.Where(t => t.OrgId != null))
        Console.WriteLine($"  Lehrer {teacher.Id} vertritt {teacher.OrgId}");

    if (substitution.Reschedule != null)
        Console.WriteLine($"  verlegt, anderer Termin: {substitution.Reschedule.Date:d}");
}
```

Mit einem dritten Argument beschränkst du das Ergebnis auf eine Abteilung: `GetSubstitutionsAsync(20250113, 20250117, departmentId)`.

## Abwesenheiten

Beide Datumswerte müssen im selben Schuljahr liegen. Schüler wählst du über ihren **externen Schlüssel** aus.

```csharp
List<PeriodWithAbsence> periods = await client.GetTimetableWithAbsencesAsync(20250113, 20250117,
    students: ["stud01", "stud02"], includeExtraProperties: true);

foreach (PeriodWithAbsence period in periods.Where(p => p.AbsentTime > 0))
    Console.WriteLine($"{period.StudentId} {period.Date:d}: {period.AbsentTime} min, entschuldigt: {period.Excused}");
```

Existiert einer der Schlüssel nicht, liefert der Server ein leeres Ergebnis ohne Fehlermeldung.

## Klassenbuch

```csharp
// Alle Schüler
List<ClassregEvent> all = await client.GetClassregEventsAsync(20250113, 20250117);

// Ein Schüler über den externen Schlüssel
List<ClassregEvent> student = await client.GetClassregEventsForElementAsync(20250113, 20250117,
    "stud01", EElementType.Student, EKeyType.ExternalKey);

// Eine Klasse über die interne Id
List<ClassregEvent> schoolClass = await client.GetClassregEventsForElementAsync(20250113, 20250117,
    71, EElementType.Klasse);

// Namen der Kategorien
Dictionary<int, string> categories = (await client.GetClassregCategoriesAsync()).ToDictionary(c => c.Id, c => c.LongName);
List<ClassregCategoryGroup> groups = await client.GetClassregCategoryGroupsAsync();

foreach (ClassregEvent entry in all)
{
    string category = entry.CategoryId is int id ? categories.GetValueOrDefault(id, "?") : "-";
    Console.WriteLine($"{entry.Date:d} {entry.Surname} {entry.ForeName}: {entry.Text} [{category}]");
}
```

## Prüfungen

```csharp
foreach (ExamType type in await client.GetExamTypesAsync())
{
    foreach (Exam exam in await client.GetExamsAsync(type.Id, 20250113, 20250630))
        Console.WriteLine($"{type.LongName}: {exam.Date:d}, {exam.StudentIds.Count} Schüler");
}
```

## Stammdaten

```csharp
List<Teacher> teachers = await client.GetTeachersAsync();
List<Student> students = await client.GetStudentsAsync();
List<Subject> subjects = await client.GetSubjectsAsync();
List<Room> rooms = await client.GetRoomsAsync();
List<Department> departments = await client.GetDepartmentsAsync();

// Aktuelles Schuljahr
List<SchoolClass> classes = await client.GetSchoolClassesAsync();

// Bestimmtes Schuljahr
List<SchoolClass> earlier = await client.GetSchoolClassesAsync(schoolYearId: 10);
```

Lade Stammdaten einmal und mache aus den Ids eines Stundenplans mit Dictionaries Namen:

```csharp
Dictionary<int, string> teacherNames = (await client.GetTeachersAsync()).ToDictionary(t => t.Id, t => t.LongName);

foreach (Period period in await client.GetTimetableAsync(71, EElementType.Klasse))
    Console.WriteLine(string.Join(", ", period.TeacherIds.Select(id => teacherNames.GetValueOrDefault(id, "?"))));
```

## Schulkalender

```csharp
Schoolyear current = await client.GetCurrentSchoolyearAsync();
List<Schoolyear> years = await client.GetSchoolyearsAsync();
List<Holiday> holidays = await client.GetHolidaysAsync();

Holiday next = holidays.Where(h => h.StartDate > DateTime.Today).MinBy(h => h.StartDate);
Console.WriteLine($"{current?.Name}: {next?.LongName} {next?.StartDate:d}");

// Unterrichtszeiten; Tag 1 ist Sonntag, 2 ist Montag
foreach (TimegridDay day in await client.GetTimegridAsync())
    Console.WriteLine($"{(DayOfWeek)(day.Day - 1)}: {day.TimeUnits.Count} Stunden");

// Farben für die Anzeige eines Stundenplans
StatusData status = await client.GetStatusDataAsync();
string cancelledColor = "#" + status.Codes.First(c => c.Key == "cancelled").BackColor;
```

## Personen und Import

```csharp
int personId = await client.GetPersonIdAsync(EPersonType.Student, "Smith", "Anna", dateOfBirth: 20100315);

if (personId == 0)
    Console.WriteLine("Nicht gefunden");

DateTime lastImport = await client.GetLatestImportDateTimeAsync();
Console.WriteLine(lastImport.ToLocalTime());
```

`GetLatestImportTimeAsync` liefert die unveränderte Zahl vom Server. Vergleiche sie mit dem letzten bekannten Wert, um zu erkennen, ob du Daten neu laden musst.

## Mehrere Anfragen gleichzeitig

```csharp
Task<List<Teacher>> teachers = client.GetTeachersAsync();
Task<List<Room>> rooms = client.GetRoomsAsync();
await Task.WhenAll(teachers, rooms);

Console.WriteLine($"{(await teachers).Count} / {(await rooms).Count}");
```

Sende bitte nicht zu viele Anfragen gleichzeitig: Es ist der Server deiner Schule.
