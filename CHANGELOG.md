# Changelog

All notable changes are documented in this file. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project follows
[Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.0.0]

First public release.

- Client for all methods of the WebUntis JSON-RPC API: session, master data, calendar, timetables,
  substitutions, exams, class register, absences, person search and import time.
- Typed results with converted dates and times.
- Specific exceptions for connection, timeout, HTTP, server and format errors.
- Optional error mode that writes errors to a log file instead of throwing them.
- Interfaces for client, transport, session and logger.
- Documentation in English and German.
