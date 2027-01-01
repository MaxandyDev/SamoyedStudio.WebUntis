# Changelog

All notable changes are documented in this file. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project follows
[Semantic Versioning](https://semver.org/).

## [2.0.0-beta.2]

Version 2.0 adds the OneRoster and Untis Platform APIs next to the JSON-RPC API.
The new clients are tested with simulated responses, not yet with a real server.

### Changed (breaking)

See [migration guide](docs/en/migration.md). Methods, parameters and results of the JSON-RPC API are unchanged.

- **New package name:** `SamoyedStudio.WebUntis` replaces `Maxandy.WebUntis.JsonRpcOldApi`.
- The library is divided into `WebUntis.JsonRpc` and `WebUntis.Common`. Namespaces have changed accordingly.
- Renamed types:

  | 1.0.0 | 2.0.0 |
  | --- | --- |
  | `WebUntisClient` | `JsonRpcClient` |
  | `IClient` | `IJsonRpcClient` |
  | `IWebUntisTransport` | `IJsonRpcTransport` |
  | `HttpWebUntisTransport` | `HttpJsonRpcTransport` |
  | `WebUntisRequest` | `JsonRpcRequest` |

### Added

- `OneRosterClient` for all 22 endpoints of the OneRoster 1.1 API: schools, users, students, teachers, lessons, school
  years and enrollments.
- `PlatformClient` for all 47 current endpoints of the Untis Platform APIs:
  - read, create and change students, teachers, legal guardians, school classes and users
  - read rooms, subjects, timetables, exams, lessons, student absences and reasons for teacher absences
  - read, create, change and delete absences of teachers
  - publish events in the timetable, send messages with attachments and push notifications
- `IWebUntisClient` contains the logging settings that all clients have in common.
- Foundation for the OneRoster and Platform APIs: environments, credentials, access tokens, paging, filters,
  request limit and detailed errors (`WebUntisApiException`, `WebUntisAuthenticationException`).

## [1.0.0]

First public release, published as `Maxandy.WebUntis.JsonRpcOldApi`. Covers the JSON-RPC API only.

- Client for all methods of the WebUntis JSON-RPC API: session, master data, calendar, timetables,
  substitutions, exams, class register, absences, person search and import time.
- Typed results with converted dates and times.
- Specific exceptions for connection, timeout, HTTP, server and format errors.
- Optional error mode that writes errors to a log file instead of throwing them.
- Interfaces for client, transport, session and logger.
- Documentation in English and German.
