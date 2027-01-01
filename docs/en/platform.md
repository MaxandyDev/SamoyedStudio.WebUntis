# Platform API

[Deutsch](../de/platform.md)

`PlatformClient` reads timetables, exams, lessons, absences, rooms and subjects through the
[Untis Platform APIs](https://developer.untis.com/api-reference/webuntis-apis/).

> This client is part of version 2.0, which is still under development. So far it contains the reading methods listed below.
> Master data of people and writing methods will follow. It is tested with simulated responses, not yet with a real server.

It uses the same [credentials and environments](oneroster.md#credentials) as the OneRoster client.

## First call

```csharp
using WebUntis.Common.Domain.Connection;
using WebUntis.Platform;

var credentials = new ApiCredentials(
    Environment.GetEnvironmentVariable("UNTIS_TENANT_ID") ?? "",
    Environment.GetEnvironmentVariable("UNTIS_CLIENT_ID") ?? "",
    Environment.GetEnvironmentVariable("UNTIS_PASSWORD") ?? "");

using var platform = new PlatformClient(WebUntisEnvironment.Integration, credentials);

foreach (var room in await platform.Rooms.GetAllAsync())
    Console.WriteLine($"{room.ShortName}: {room.Capacity} places");
```

Create the client once and reuse it. Access tokens are requested and renewed automatically.

## Methods

| Area | Methods |
| --- | --- |
| `Rooms`, `Subjects` | `GetAllAsync`, `GetPageAsync`, `GetAsync` (by external id) |
| `Timetable` | `GetAsync`, `GetPeriodsAsync`, `GetDeletedPeriodsAsync` |
| `Exams` | `GetAllAsync`, `GetTypesAsync` |
| `Lessons` | `GetAllAsync` |
| `StudentAbsences` | `GetAsync`, `GetReportByStudentAsync`, `GetReportByClassAsync`, `GetLessonReportAsync` |
| `TeacherAbsences` | `GetReasonsAsync` |

[Filter, order and pages](oneroster.md#filter-order-and-pages) work in the same way as for OneRoster. Properties have the same
names as in the Untis documentation.

## Timetable

```csharp
using WebUntis.Platform.Application.Queries;

var timetable = await platform.Timetable.GetAsync(new TimetableQuery
{
    Start = DateTime.Today,
    End = DateTime.Today.AddDays(7),
    Classes = [123] // internal WebUntis id
});

foreach (var period in timetable.Periods.Where(p => !p.IsCancelled).OrderBy(p => p.Start))
{
    var subjects = timetable.MasterData.GetSubjects(period).Select(s => s.DisplayName);
    var teachers = timetable.MasterData.GetTeachers(period).Select(t => t.DisplayName);
    Console.WriteLine($"{period.Start:g} {string.Join(", ", subjects)} ({string.Join(", ", teachers)})");
}
```

- A period of time alone is not enough. The API requires at least one class, teacher, student, room, lesson or period, or
  `ChangedAfter`.
- `GetTeachers`, `GetRooms` and the other methods of `MasterData` leave out removed elements, e.g. the absent teacher of a
  substitution. `period.Teachers` contains all of them with their `Status`.
- Students are only included with `IncludeStudents = true`.
- A double period consists of two periods, because each of them can be cancelled separately.

### Only load changes

```csharp
using WebUntis.Platform.Application.Queries;

DateTimeOffset lastSync = DateTimeOffset.UtcNow.AddHours(-1); // load the stored time here
DateTimeOffset now = DateTimeOffset.UtcNow;

var changed = await platform.Timetable.GetAsync(new TimetableQuery
{
    Start = new DateTime(2026, 9, 1),
    End = new DateTime(2027, 6, 30),
    ChangedAfter = lastSync
});
var deleted = await platform.Timetable.GetDeletedPeriodsAsync(lastSync);

// Only store 'now' as new time if both calls were successful.
```

## Exams and lessons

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

`Lessons` also contains students without a user account, unlike OneRoster.

## Absences

```csharp
var start = new DateTime(2026, 9, 1);
var end = new DateTime(2026, 10, 1);

// Totals and single absences of a class
var report = await platform.StudentAbsences.GetReportByClassAsync("1A", start, end);
foreach (var student in report.Students)
    Console.WriteLine($"{student.StudentId}: {student.Totals.Hours} h, {student.UnexcusedTotals.Hours} h unexcused");

// Absences as entered, for up to 1000 students
var absences = await platform.StudentAbsences.GetAsync([1, 2, 3], start, end);

// Absences in relation to the periods of each lesson
var lessons = await platform.StudentAbsences.GetLessonReportAsync(studentId: 1);

var reasons = await platform.TeacherAbsences.GetReasonsAsync();
```

If the school does not use the class register, these calls result in HTTP status 404.

## Time zones

`DateTime` values are times in the time zone of the school and are never converted. Use the same for `Start` and `End`.
`DateTimeOffset` values such as `ChangedAfter` are exact points in time.

## Errors and settings

See [Errors](oneroster.md#errors) and [Settings](oneroster.md#settings) of the OneRoster client. Both clients behave in the same
way. New values that Untis adds to the API appear as `Unknown` in enums and do not cause an error.
