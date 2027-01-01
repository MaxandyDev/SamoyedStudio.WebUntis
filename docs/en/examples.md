# Examples for the JSON-RPC API

[Deutsch](../de/beispiele.md)

Examples for the other clients are part of their guides: [OneRoster](oneroster.md) and [Platform API](platform.md).

All snippets assume a logged-in `client` as shown in [Getting started](getting-started.md) and these namespaces:

```csharp
using WebUntis.JsonRpc;
using WebUntis.JsonRpc.Application.Commands;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Domain.Enums;
```

Dates are passed as numbers in the format `YYYYMMDD`, e.g. `20250113` for 13 January 2025. Results contain `DateTime` and `TimeSpan`.

**Contents:** [Timetable](#timetable) · [Substitutions](#substitutions) · [Absences](#absences) · [Class register](#class-register) · [Exams](#exams) · [Master data](#master-data) · [School calendar](#school-calendar) · [Persons and import](#persons-and-import) · [Several requests at once](#several-requests-at-once)

## Timetable

### Simple timetable

Contains ids only. Without dates, the server returns today's timetable.

```csharp
List<Period> periods = await client.GetTimetableAsync(71, EElementType.Klasse, 20250113, 20250117);

foreach (Period period in periods)
{
    string teachers = string.Join(", ", period.TeacherIds);
    Console.WriteLine($"{period.Date:d} {period.StartTime:hh\\:mm}-{period.EndTime:hh\\:mm} {teachers}");
}

var cancelled = periods.Where(p => p.Code == EPeriodCode.Cancelled);
```

### Timetable with names and additional information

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

Only fields that you request are filled. All others are `null`.

## Substitutions

```csharp
foreach (Substitution substitution in await client.GetSubstitutionsAsync(20250113, 20250117))
{
    Console.WriteLine($"{substitution.Date:d} {substitution.StartTime:hh\\:mm} {substitution.Type} {substitution.Text}");

    foreach (SubstitutionElementRef teacher in substitution.Teachers.Where(t => t.OrgId != null))
        Console.WriteLine($"  teacher {teacher.Id} replaces {teacher.OrgId}");

    if (substitution.Reschedule != null)
        Console.WriteLine($"  moved, other date: {substitution.Reschedule.Date:d}");
}
```

Pass a third argument to limit the result to one department: `GetSubstitutionsAsync(20250113, 20250117, departmentId)`.

## Absences

Both dates must be in the same school year. Students are selected by their **external key**.

```csharp
List<PeriodWithAbsence> periods = await client.GetTimetableWithAbsencesAsync(20250113, 20250117,
    students: ["stud01", "stud02"], includeExtraProperties: true);

foreach (PeriodWithAbsence period in periods.Where(p => p.AbsentTime > 0))
    Console.WriteLine($"{period.StudentId} {period.Date:d}: {period.AbsentTime} min, excused: {period.Excused}");
```

If one of the keys does not exist, the server returns an empty result without an error.

## Class register

```csharp
// All students
List<ClassregEvent> all = await client.GetClassregEventsAsync(20250113, 20250117);

// One student by external key
List<ClassregEvent> student = await client.GetClassregEventsForElementAsync(20250113, 20250117,
    "stud01", EElementType.Student, EKeyType.ExternalKey);

// One class by internal id
List<ClassregEvent> schoolClass = await client.GetClassregEventsForElementAsync(20250113, 20250117,
    71, EElementType.Klasse);

// Names of the categories
Dictionary<int, string> categories = (await client.GetClassregCategoriesAsync()).ToDictionary(c => c.Id, c => c.LongName);
List<ClassregCategoryGroup> groups = await client.GetClassregCategoryGroupsAsync();

foreach (ClassregEvent entry in all)
{
    string category = entry.CategoryId is int id ? categories.GetValueOrDefault(id, "?") : "-";
    Console.WriteLine($"{entry.Date:d} {entry.Surname} {entry.ForeName}: {entry.Text} [{category}]");
}
```

## Exams

```csharp
foreach (ExamType type in await client.GetExamTypesAsync())
{
    foreach (Exam exam in await client.GetExamsAsync(type.Id, 20250113, 20250630))
        Console.WriteLine($"{type.LongName}: {exam.Date:d}, {exam.StudentIds.Count} students");
}
```

## Master data

```csharp
List<Teacher> teachers = await client.GetTeachersAsync();
List<Student> students = await client.GetStudentsAsync();
List<Subject> subjects = await client.GetSubjectsAsync();
List<Room> rooms = await client.GetRoomsAsync();
List<Department> departments = await client.GetDepartmentsAsync();

// Current school year
List<SchoolClass> classes = await client.GetSchoolClassesAsync();

// Certain school year
List<SchoolClass> earlier = await client.GetSchoolClassesAsync(schoolYearId: 10);
```

Load master data once and use dictionaries to turn the ids of a timetable into names:

```csharp
Dictionary<int, string> teacherNames = (await client.GetTeachersAsync()).ToDictionary(t => t.Id, t => t.LongName);

foreach (Period period in await client.GetTimetableAsync(71, EElementType.Klasse))
    Console.WriteLine(string.Join(", ", period.TeacherIds.Select(id => teacherNames.GetValueOrDefault(id, "?"))));
```

## School calendar

```csharp
Schoolyear current = await client.GetCurrentSchoolyearAsync();
List<Schoolyear> years = await client.GetSchoolyearsAsync();
List<Holiday> holidays = await client.GetHolidaysAsync();

Holiday next = holidays.Where(h => h.StartDate > DateTime.Today).MinBy(h => h.StartDate);
Console.WriteLine($"{current?.Name}: {next?.LongName} {next?.StartDate:d}");

// Lesson times; day 1 is Sunday, 2 is Monday
foreach (TimegridDay day in await client.GetTimegridAsync())
    Console.WriteLine($"{(DayOfWeek)(day.Day - 1)}: {day.TimeUnits.Count} lessons");

// Colors for displaying a timetable
StatusData status = await client.GetStatusDataAsync();
string cancelledColor = "#" + status.Codes.First(c => c.Key == "cancelled").BackColor;
```

## Persons and import

```csharp
int personId = await client.GetPersonIdAsync(EPersonType.Student, "Smith", "Anna", dateOfBirth: 20100315);

if (personId == 0)
    Console.WriteLine("Not found");

DateTime lastImport = await client.GetLatestImportDateTimeAsync();
Console.WriteLine(lastImport.ToLocalTime());
```

`GetLatestImportTimeAsync` returns the unchanged number from the server. Compare it with the last known value to find out whether you have to reload data.

## Several requests at once

```csharp
Task<List<Teacher>> teachers = client.GetTeachersAsync();
Task<List<Room>> rooms = client.GetRoomsAsync();
await Task.WhenAll(teachers, rooms);

Console.WriteLine($"{(await teachers).Count} / {(await rooms).Count}");
```

Be considerate and do not send many requests at once: it is your school's server.
