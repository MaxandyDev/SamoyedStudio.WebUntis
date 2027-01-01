# API-Referenz für die JSON-RPC-API

[English](../en/api-reference.md)

Die Methoden der anderen Clients stehen in deren Anleitungen: [OneRoster](oneroster.md#methoden) und
[Platform-API](platform.md#methoden).

Parameter und Eigenschaften sind im Code beschrieben (auf Englisch). Dein Editor zeigt die Beschreibung an, wenn du mit der Maus darüberfährst.
Diese Seite gibt einen Überblick.

## Methoden von JsonRpcClient

Alle Methoden akzeptieren ein `CancellationToken`. Die Rechte vergibt die WebUntis-Administration deiner Schule an dein Benutzerkonto.

### Session

| Methode | API-Methode | Benötigtes Recht | Ergebnis |
| --- | --- | --- | --- |
| `StartSessionAsync` | `authenticate` | – | `SessionInfo` |
| `LogoutSessionAsync` | `logout` | – | `bool` |

### Stammdaten

| Methode | API-Methode | Benötigtes Recht | Ergebnis |
| --- | --- | --- | --- |
| `GetTeachersAsync` | `getTeachers` | Lehrer lesen | `List<Teacher>` |
| `GetStudentsAsync` | `getStudents` | Schüler lesen | `List<Student>` |
| `GetSchoolClassesAsync` | `getKlassen` | Klassen lesen | `List<SchoolClass>` |
| `GetSubjectsAsync` | `getSubjects` | – | `List<Subject>` |
| `GetRoomsAsync` | `getRooms` | – | `List<Room>` |
| `GetDepartmentsAsync` | `getDepartments` | – | `List<Department>` |

### Schulkalender

| Methode | API-Methode | Benötigtes Recht | Ergebnis |
| --- | --- | --- | --- |
| `GetHolidaysAsync` | `getHolidays` | – | `List<Holiday>` |
| `GetTimegridAsync` | `getTimegridUnits` | – | `List<TimegridDay>` |
| `GetStatusDataAsync` | `getStatusData` | – | `StatusData` |
| `GetCurrentSchoolyearAsync` | `getCurrentSchoolyear` | – | `Schoolyear` |
| `GetSchoolyearsAsync` | `getSchoolyears` | – | `List<Schoolyear>` |

### Stundenplan, Vertretungen und Prüfungen

| Methode | API-Methode | Benötigtes Recht | Ergebnis |
| --- | --- | --- | --- |
| `GetTimetableAsync` | `getTimetable` | Stundenplan des Elements sehen | `List<Period>` |
| `GetTimetableCustomizableAsync` | `getTimetable` | Stundenplan des Elements sehen | `List<Period>` |
| `GetTimetableWithAbsencesAsync` | `getTimetableWithAbsences` | Abwesenheiten von Schülern | `List<PeriodWithAbsence>` |
| `GetSubstitutionsAsync` | `getSubstitutions` | beliebige Stundenplanansicht | `List<Substitution>` |
| `GetExamsAsync` | `getExams` | Prüfungen lesen | `List<Exam>` |
| `GetExamTypesAsync` | `getExamTypes` | Prüfungsarten lesen | `List<ExamType>` |

### Klassenbuch

| Methode | API-Methode | Benötigtes Recht | Ergebnis |
| --- | --- | --- | --- |
| `GetClassregEventsAsync` | `getClassregEvents` | Klassenbucheinträge lesen | `List<ClassregEvent>` |
| `GetClassregEventsForElementAsync` | `getClassregEvents` | Klassenbucheinträge | `List<ClassregEvent>` |
| `GetClassregCategoriesAsync` | `getClassregCategories` | Klassenbuch | `List<ClassregCategory>` |
| `GetClassregCategoryGroupsAsync` | `getClassregCategoryGroups` | Klassenbuch | `List<ClassregCategoryGroup>` |

### Personen und Import

| Methode | API-Methode | Benötigtes Recht | Ergebnis |
| --- | --- | --- | --- |
| `GetPersonIdAsync` | `getPersonId` | – | `int` |
| `GetLatestImportTimeAsync` | `getLatestImportTime` | – | `long` |
| `GetLatestImportDateTimeAsync` | `getLatestImportTime` | – | `DateTime` |

## Datentypen

| WebUntis | C# | Beispiel |
| --- | --- | --- |
| Datum in Ergebnissen | `DateTime` | `20250113` → `2025-01-13` |
| Datum in Parametern | `int` | `20250113` |
| Uhrzeit | `TimeSpan` | `855` → `08:55` |
| Farbe | `string` (RRGGBB) | `ee7f00` |
| Wochentag im Stundenraster | `int` | 1 = Sonntag, 2 = Montag, … 7 = Samstag |

Fehlende Felder sind bei Texten und optionalen Zahlen `null`. Listen sind leer statt `null`.

## Enums

| Enum | Werte |
| --- | --- |
| `EElementType` | `Klasse`, `Teacher`, `Subject`, `Room`, `Student` |
| `EKeyType` | `Id`, `Name`, `ExternalKey` |
| `EPersonType` | `Teacher`, `Student` |
| `EPeriodCode` | `Regular`, `Cancelled`, `Irregular` |
| `ELessonType` | `Lesson`, `OfficeHour`, `Standby`, `BreakSupervision`, `Examination` |
| `ESubstitutionType` | `Cancel`, `Subst`, `Add`, `Shift`, `Rmchg`, `Rmlk`, `Bs`, `Oh`, `Sb`, `Other`, `Free`, `Exam`, `Ac`, `Holi`, `Stxt`, `Unknown` |
| `ELogLevel` | `Debug`, `Info`, `Warning`, `Error` |

## Erweiterungspunkte

| Interface | Standard | Zweck |
| --- | --- | --- |
| `IJsonRpcClient` | `JsonRpcClient` | Dependency Injection und Mocking |
| `IJsonRpcTransport` | `HttpJsonRpcTransport` | Senden der Anfragen |
| `ISession` | `InMemorySession` | Speichern der Session |
| `ILogger` | `Logger` | Empfang der Log-Einträge |

Beispiele stehen in [Fehler, Logging und Konfiguration](konfiguration.md).
