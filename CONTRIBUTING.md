# Contributing

Contributions are welcome, in English or German.

## Development

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/MaxandyDev/SamoyedStudio.WebUntis.git
cd SamoyedStudio.WebUntis
dotnet test
```

| Folder | Content |
| --- | --- |
| `WebUntisLib/Common` | Everything the APIs share: exceptions, logging, error mode |
| `WebUntisLib/JsonRpc` | JSON-RPC API |
| `WebUntisLib/OneRoster` | OneRoster API |
| `WebUntisLib/Platform` | Untis Platform APIs |
| `TestWebUntis` | Unit tests with a simulated server, same structure |

The folders of the library have the same layers:

| Layer | Content |
| --- | --- |
| `Domain` | Entities, enums and exceptions. Knows no other layer |
| `Application` | Clients, interfaces, request parameters |
| `Infrastructure` | HTTP, JSON classes, mapping, log file |

The APIs must not depend on each other, only on `Common`. `TestWebUntis/Architecture` enforces these rules.

The tests need neither a WebUntis account nor an internet connection.

## Rules

- Open an issue first if you plan a larger change.
- Cover new behavior with tests. New API methods also have to be added to the list of calls of their API in `TestWebUntis` (`ApiCalls.cs`, `OneRosterCalls.cs` or `PlatformCalls.cs`), so that all general error cases are tested for them.
- Document public members. Missing comments fail the build.
- Update `docs/en` and `docs/de` as well as `CHANGELOG.md` if users are affected.
- Never commit credentials or real data of students and teachers.
- Do not add the official API documentation of Untis GmbH to the repository.

By contributing, you agree that your contribution is licensed under the [MIT license](LICENSE).

## Releases (maintainers)

One-time setup:

1. On nuget.org, open **Trusted Publishing** and add a policy for this repository with the workflow file `release.yml` and the environment `nuget`.
2. On GitHub, create the environment `nuget` and the repository variable `NUGET_USER` with your nuget.org user name.

For each release:

1. Change `<Version>` in `WebUntisLib/Maxandy.WebUntis.JsonRpcOldApi.csproj` and update `CHANGELOG.md`.
2. Merge the change into `main` and wait for the checks.
3. Push a matching tag, e.g. `git tag v2.0.0` and `git push origin v2.0.0`.

Versions with a suffix such as `2.0.0-beta.1` are published as prerelease. NuGet only installs them on request.

The workflow tests and publishes the package and creates the GitHub release. A version on nuget.org cannot be replaced.
