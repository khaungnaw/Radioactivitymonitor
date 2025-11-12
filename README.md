# RadioactivityMonitor

A layered .NET console application that monitors radioactivity levels and triggers alarms based on thresholds. Designed with clean architecture, testability, and deployment in mind.

---

## Architecture

This solution follows classic **N-Tier architecture**:

| Layer | Project | Responsibility |
|-------|---------|----------------|
| Presentation | `RadioactivityMonitor.Core` | Console app, orchestration |
| Business Logic | `RadioactivityMonitor.Core` | Alarm rules, interfaces |
| Data Access | `RadioactivityMonitor.Infrastructure` | Sensor integration |

---

## Testing Strategy

Unit tests are written using **xUnit** in `RadioactivityMonitor.Tests`.

- **Stubs** are used to simulate sensor readings.
- Tests cover all logical branches of `Alarm` Service.

## How to Run console application
- Run unit test by using `docker-compose up --build app`
OR
- Locate to the project location using: `cd RadioacitivityMonitor.Batch`
- Run unit test by using `dotnet run`


## How to Run test project
- Run unit test by using `docker-compose up --build tests`
OR
- Locate to the project location using `cd RadioacitivityMonitor.Tests`
- Run unit test by using `dotnet test`

