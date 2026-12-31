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
| `WebUntisLib/Application` | Client, interfaces, request parameters, session |
| `WebUntisLib/Domain` | Entities, enums and exceptions |
| `WebUntisLib/Infrastructure` | HTTP transport, JSON classes, mapping, log file |
| `TestWebUntis` | Unit tests with a simulated server |

The tests need neither a WebUntis account nor an internet connection.

## Rules

- Open an issue first if you plan a larger change.
- Cover new behavior with tests. New API methods also have to be added to `TestWebUntis/Support/ApiCalls.cs`, so that all general error cases are tested for them.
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
3. Push a matching tag, e.g. `git tag v1.0.0` and `git push origin v1.0.0`.

The workflow tests and publishes the package and creates the GitHub release. A version on nuget.org cannot be replaced.
