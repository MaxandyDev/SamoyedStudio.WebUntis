# Security policy

## Supported versions

Security fixes are released for the latest version only.

## Reporting a vulnerability

Please do **not** open a public issue. Use
[private vulnerability reporting](https://github.com/MaxandyDev/SamoyedStudio.WebUntis/security/advisories/new)
instead and describe:

- the affected version,
- how the problem can be reproduced,
- the possible impact.

Remove passwords, session ids, access tokens and personal data from your report. Reports in English and German are welcome.

Vulnerabilities in WebUntis itself have to be reported to Untis GmbH; this project is not affiliated with it.

## Using the library safely

- Test writing methods of `PlatformClient` with `WebUntisEnvironment.Integration`. In `Production` they change real data and reach
  real people.
- Credentials of a platform application give access to the data of a whole school. Protect them accordingly.
- Use HTTPS. The library adds `https://` if you only pass a host name.
- Do not store credentials in source code. Use environment variables, user secrets or a secret store.
- Log files can contain server messages. Restrict access to them.
- Responses contain personal data of students and teachers. Only request and store what you need.
