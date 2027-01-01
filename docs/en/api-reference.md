# API reference for the JSON-RPC API

[Deutsch](../de/api-referenz.md)

The methods of the other clients are listed in their guides: [OneRoster](oneroster.md#methods) and
[Platform API](platform.md#methods).

Parameters and properties are described in the code; your editor shows the description when you hover over a member.
This page gives an overview.

## Methods of JsonRpcClient

All methods accept a `CancellationToken`. The rights are assigned to your user account by the WebUntis administrator of your school.

### Session

| Method | API method | Required right | Result |
| --- | --- | --- | --- |
| `StartSessionAsync` | `authenticate` | – | `SessionInfo` |
| `LogoutSessionAsync` | `logout` | – | `bool` |

### Master data

| Method | API method | Required right | Result |
| --- | --- | --- | --- |
| `GetTeachersAsync` | `getTeachers` | read teachers | `List<Teacher>` |
| `GetStudentsAsync` | `getStudents` | read students | `List<Student>` |
| `GetSchoolClassesAsync` | `getKlassen` | read classes | `List<SchoolClass>` |
| `GetSubjectsAsync` | `getSubjects` | – | `List<Subject>` |
| `GetRoomsAsync` | `getRooms` | – | `List<Room>` |
| `GetDepartmentsAsync` | `getDepartments` | – | `List<Department>` |

### School calendar

| Method | API method | Required right | Result |
| --- | --- | --- | --- |
| `GetHolidaysAsync` | `getHolidays` | – | `List<Holiday>` |
| `GetTimegridAsync` | `getTimegridUnits` | – | `List<TimegridDay>` |
| `GetStatusDataAsync` | `getStatusData` | – | `StatusData` |
| `GetCurrentSchoolyearAsync` | `getCurrentSchoolyear` | – | `Schoolyear` |
| `GetSchoolyearsAsync` | `getSchoolyears` | – | `List<Schoolyear>` |

### Timetable, substitutions and exams

| Method | API method | Required right | Result |
| --- | --- | --- | --- |
| `GetTimetableAsync` | `getTimetable` | view the timetable of the element | `List<Period>` |
| `GetTimetableCustomizableAsync` | `getTimetable` | view the timetable of the element | `List<Period>` |
| `GetTimetableWithAbsencesAsync` | `getTimetableWithAbsences` | student absences | `List<PeriodWithAbsence>` |
| `GetSubstitutionsAsync` | `getSubstitutions` | any timetable view | `List<Substitution>` |
| `GetExamsAsync` | `getExams` | read examinations | `List<Exam>` |
| `GetExamTypesAsync` | `getExamTypes` | read exam types | `List<ExamType>` |

### Class register

| Method | API method | Required right | Result |
| --- | --- | --- | --- |
| `GetClassregEventsAsync` | `getClassregEvents` | read class register events | `List<ClassregEvent>` |
| `GetClassregEventsForElementAsync` | `getClassregEvents` | class register events | `List<ClassregEvent>` |
| `GetClassregCategoriesAsync` | `getClassregCategories` | class register | `List<ClassregCategory>` |
| `GetClassregCategoryGroupsAsync` | `getClassregCategoryGroups` | class register | `List<ClassregCategoryGroup>` |

### Persons and import

| Method | API method | Required right | Result |
| --- | --- | --- | --- |
| `GetPersonIdAsync` | `getPersonId` | – | `int` |
| `GetLatestImportTimeAsync` | `getLatestImportTime` | – | `long` |
| `GetLatestImportDateTimeAsync` | `getLatestImportTime` | – | `DateTime` |

## Data types

| WebUntis | C# | Example |
| --- | --- | --- |
| Date in results | `DateTime` | `20250113` → `2025-01-13` |
| Date in parameters | `int` | `20250113` |
| Time | `TimeSpan` | `855` → `08:55` |
| Color | `string` (RRGGBB) | `ee7f00` |
| Weekday in the time grid | `int` | 1 = Sunday, 2 = Monday, … 7 = Saturday |

Missing fields are `null` for text and nullable numbers. Lists are empty instead of `null`.

## Enums

| Enum | Values |
| --- | --- |
| `EElementType` | `Klasse`, `Teacher`, `Subject`, `Room`, `Student` |
| `EKeyType` | `Id`, `Name`, `ExternalKey` |
| `EPersonType` | `Teacher`, `Student` |
| `EPeriodCode` | `Regular`, `Cancelled`, `Irregular` |
| `ELessonType` | `Lesson`, `OfficeHour`, `Standby`, `BreakSupervision`, `Examination` |
| `ESubstitutionType` | `Cancel`, `Subst`, `Add`, `Shift`, `Rmchg`, `Rmlk`, `Bs`, `Oh`, `Sb`, `Other`, `Free`, `Exam`, `Ac`, `Holi`, `Stxt`, `Unknown` |
| `ELogLevel` | `Debug`, `Info`, `Warning`, `Error` |

## Extension points

| Interface | Default | Purpose |
| --- | --- | --- |
| `IJsonRpcClient` | `JsonRpcClient` | Dependency injection and mocking |
| `IJsonRpcTransport` | `HttpJsonRpcTransport` | Sending requests |
| `ISession` | `InMemorySession` | Storing the session |
| `ILogger` | `Logger` | Receiving log entries |

See [Errors, logging and configuration](configuration.md) for examples.
