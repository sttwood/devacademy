# DevAcademy

Local-first personal engineering learning platform. Current: **Phase01 foundation implemented and verified; awaiting useracceptance. Phase02 not started.**

## Run locally

Use projectNode24.24.0/npm11.21.3 via FNM and SDK10.0.405. ExistingNode20default/.NET8preserved. NoDocker required.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/bootstrap.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/validate.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/start.ps1
```

Open http://127.0.0.1:3000/settings and enter one-time code printedbylauncher. Stop onlyprojectownedservices with scripts/stop.ps1. [Fullnativeinstructions](docs/environment/native-development.md).

## Review

- [Phase01report](phases/phase-01-status.md), [acceptancechecklist](checklists/phase01-acceptance.md), [dependencies](docs/environment/phase01-dependencies.md), [preflight](docs/environment/phase01-preflight.md).
- [Desktop](assets/screenshots/phase01/desktop-light.png), [mobile](assets/screenshots/phase01/mobile-light.png), [source manifest](phases/phase-01-files.txt).
- [Requirements](REQUIREMENTS.md), [traceability](docs/requirements/traceability.csv), [architecture](ARCHITECTURE.md), [security](SECURITY.md), [roadmap](ROADMAP.md), [curriculum](CURRICULUM.md).
- [ArchivedMasterPrompt](docs/requirements/master-prompt.md), [FinalEnvironmentContext](docs/requirements/final-environment-context.md), [Phase00/R1evidence](phases/phase-00-status.md).

Functional: responsiveThai shell, themes, localpairing/session, health/status, persistentSQLite theme, safeAPI boundary. Roadmap/lessons/labs/portfolio clearlyPlanned/Disabled; nofakeprogress/codeexecution. SQL/runner/MQTT aredeferred.

Data/secrets/cache/browserbinaries stayignored underdata/. Neverstage CLAUDE.local.md orCodexsetup. NoCloud/paidAI/telemetry/uploaddependency. Windowsverified; Mac/Bashuntested. ESLint9maintenance risk andSDKfirst-runcertificate advisory documentedinreport.

HistoricalPhase00validation scripts remainunchanged and are notfoundationgates because they assert noapplicationexists. Use scripts/validate.ps1 for currentapplication.
