# Platform API

[Deutsch](../de/platform.md)

`PlatformClient` gives access to master data, timetables, exams, lessons, absences, events and messages through
the [Untis Platform APIs](https://developer.untis.com/api-reference/webuntis-apis/).

> This client is part of version 2.0, which is still under development. It covers all 47 current endpoints of the
> Platform APIs. It is tested with simulated responses, not yet with a real server.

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
| `Students` | Read, create, change, `SetNationalIdsAsync` |
| `Teachers`, `LegalGuardians` | Read, create, change, `SetNationalIdsAsync` |
| `Classes`, `Users` | Read, create, change |
| `Rooms`, `Subjects` | `GetAllAsync`, `GetPageAsync`, `GetAsync` (by external id) |
| `Timetable` | `GetAsync`, `GetPeriodsAsync`, `GetDeletedPeriodsAsync` |
| `Exams` | `GetAllAsync`, `GetTypesAsync` |
| `Lessons` | `GetAllAsync` |
| `StudentAbsences` | `GetAsync`, `GetReportByStudentAsync`, `GetReportByClassAsync`, `GetLessonReportAsync` |
| `TeacherAbsences` | `GetAllAsync`, `GetAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `GetReasonsAsync` |
| `CalendarEvents` | `ApplyAsync`, `DeleteAllAsync` |
| `Messages` | `SendAsync` |
| `Notifications` | `SendAsync`, `SendEmergencyAsync` |

"Read" stands for `GetAllAsync`, `GetPageAsync` and `GetAsync`, "create" for `CreateAsync` and "change" for `UpdateAsync`.
The API cannot delete master data.

[Filter, order and pages](oneroster.md#filter-order-and-pages) work in the same way as for OneRoster. Properties have the same
names as in the Untis documentation.

## Create and change master data

> **Test writing methods in the integration environment first.** In `WebUntisEnvironment.Production` they change the real data
> of the school immediately.

```csharp
using WebUntis.Platform.Application.Inputs;

// Create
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

// Change: load, take over all values, change one of them
var student = await platform.Students.GetAsync("S-1001");
await platform.Students.UpdateAsync([StudentInput.FromExisting(student) with { Text = "New text" }]);

// Only change or delete the national id
await platform.Students.SetNationalIdsAsync(new Dictionary<long, string> { [student.Id] = "N-42" });
```

- **Always use `FromExisting` for changes.** Untis does not document whether values that are not sent remain or are deleted.
  `FromExisting` therefore takes over all current values. The exception are the school classes of students, because the API
  reads them as a list but only accepts a single one.
- Values that are `null` are not sent, so they cannot be used to clear a field.
- All entries of a call are sent in one request. If the server finds errors, `WebUntisApiException.ValidationErrors` lists them
  with the position of the entry.
- **Writing requests are never repeated automatically.** After a timeout, check whether the data was saved before you try again.
  Otherwise you could create duplicate entries.
- If a student or teacher has no user account yet and `User` is set, `UpdateAsync` creates one.
- `Users.CreateAsync(users, sendPasswords: false)` prevents the message with the passwords to the administrator.

### Classes and students of a school year

```csharp
using WebUntis.Common.Application.Queries;
using WebUntis.OneRoster;

// School years come from OneRoster. Their id is the same in both APIs.
static async Task<long> GetCurrentYearAsync(OneRosterClient roster)
{
    DateOnly today = DateOnly.FromDateTime(DateTime.Today);
    var years = await roster.AcademicSessions.GetAllAsync();
    return long.Parse(years.First(y => y.StartDate <= today && today <= y.EndDate).SourcedId);
}

long yearId = 20; // result of GetCurrentYearAsync
var classes = await platform.Classes.GetAllAsync(new ListQuery { Filter = ApiFilter.Raw($"schoolyearId={yearId}") });
var students = await platform.Students.GetAllAsync(yearId);
```

Without a school year, classes and class assignments of all school years are returned. Unlike in OneRoster, a class is a school
class such as "1A" here.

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

## Absences of students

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
```

If the school does not use the class register, these calls result in HTTP status 404.

## Absences of teachers

```csharp
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Application.Queries;

var created = await platform.TeacherAbsences.CreateAsync(teacherId: 42, new TeacherAbsenceInput
{
    Start = new DateTime(2026, 9, 7, 8, 0, 0),
    End = new DateTime(2026, 9, 8, 16, 0, 0),
    Note = "Training"
});

// Change: take over all values, change one of them
await platform.TeacherAbsences.UpdateAsync(created.Id,
    TeacherAbsenceInput.FromExisting(created) with { End = new DateTime(2026, 9, 9, 16, 0, 0) });

await platform.TeacherAbsences.DeleteAsync(created.Id);

var absences = await platform.TeacherAbsences.GetAllAsync(new TeacherAbsenceQuery { Start = new DateOnly(2026, 9, 1) });
```

`GetReasonsAsync` returns the possible reasons.

## Events in the timetable

```csharp
using WebUntis.Platform.Application.Inputs;
using WebUntis.Platform.Domain.Enums;

await platform.CalendarEvents.ApplyAsync(new CalendarEventChanges
{
    Add =
    [
        new CalendarEventInput
        {
            EventId = "sports-day-2026", // id in your application
            Summary = "Sports day",
            Time = EventTime.Local(new DateTime(2026, 9, 18, 9, 0, 0), new DateTime(2026, 9, 18, 13, 0, 0)),
            Audiences =
            [
                EventAudience.All(EEventAudience.Student),                // all students
                EventAudience.Only(EEventAudience.Teacher, [42, 43])      // only these teachers
            ]
        }
    ],
    Delete = ["old-event"]
});
```

- The API only accepts events of your own application. It cannot read them.
- **An event for a whole group needs `EventAudience.All`.** An empty list of ids is rejected, so that an event does not become visible
  to everybody by mistake.
- `EventTime` has three forms: `AllDay`, `Local` (time of day of the users) and `Exact` (point in time).
- `Update` replaces everything that is stored for the id, including the groups. Always send the complete event.
- `DeleteAllAsync` deletes **all** events of your application at this school.

## Messages and push notifications

```csharp
using WebUntis.Platform.Application.Inputs;

var result = await platform.Messages.SendAsync(new MessageInput
{
    Subject = "New timetable",
    Content = "The [new timetable](https://example.com) is online.",
    RecipientUserUuids = ["5c1732e9-6671-419a-bc95-aaaaaaaaaaaa"], // ExternUuid of the user
    Attachments = [new MessageAttachment { FileName = "plan.pdf", ContentType = "application/pdf", Content = File.ReadAllBytes("plan.pdf") }]
});

if (result.HasProblems)
    Console.WriteLine(string.Join(Environment.NewLine, result.Error.Details));

await platform.Notifications.SendAsync(new NotificationInput
{
    ExternalId = "news-42",
    Category = "news.published",
    Subject = "New timetable",
    Body = "The new timetable is online.",
    RecipientUserUuids = ["5c1732e9-6671-419a-bc95-aaaaaaaaaaaa"]
});
```

- **These methods reach real people.** Test them in the integration environment.
- Messages support Markdown. Your application appears as the sender.
- If only some recipients are valid, the call succeeds. `MessageResult.HasProblems` and `NotificationResult.RecipientFailures` show
  who was not reached. If there is no valid recipient, the call fails.
- A push notification can have up to 5000 recipients. Split larger groups and use the same `CorrelationId`.
- `SendEmergencyAsync` sends an emergency notification with high priority, e.g. for an evacuation. It requires a separate right.

## Time zones

`DateTime` values are times in the time zone of the school and are never converted. Use the same for `Start` and `End`.
`DateTimeOffset` values such as `ChangedAfter` are exact points in time.

## Errors and settings

See [Errors](oneroster.md#errors) and [Settings](oneroster.md#settings) of the OneRoster client. Both clients behave in the same
way. New values that Untis adds to the API appear as `Unknown` in enums and do not cause an error.
