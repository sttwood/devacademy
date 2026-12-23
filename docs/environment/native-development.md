# Native Development — Phase 01

## Runtime and install

Windows x64, SDK10.0.405/net10.0, Node24.24.0/npm11.21.3. Never use systemNode20. No Docker services are needed. From repository root:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/bootstrap.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/validate.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/start.ps1
```

Bootstrap installs only project dependencies/local EF tool and Chromium under data/playwright (use -SkipBrowser if browser tests are not needed). npm/NuGet sources are official registries. Existing defaultNode20/.NET8/globalPATH/profiles remain unchanged. Scripts do not parse .env files; .env.example is documentation only. No cloud or telemetry dependency.

Start requires already built frontend/backend and refuses occupied3000/5100 or an existing service record. It generates a fresh random one-time pairing code, displays it once in the terminal and passes it only to the API child environment. Never save/share the code. Open http://127.0.0.1:3000/settings and enter the code within5minutes. Browser cannot read the HttpOnly cookie; CSRF token stays in page memory. Logout/expiry/restart requires a new launch/code because pairing is single-use.

## URLs and commands

- UI: http://127.0.0.1:3000 /settings.
- API public liveness: http://127.0.0.1:5100/api/v1/health/live.
- Protected /api/v1/foundation, /health/ready, /session, /settings/theme. OpenAPI /api/v1/openapi/v1.json requires a local API session; no SQL/code-execution routes.
- Frontend alone: powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 dev (or start after production build).
- Backend alone: set a per-launch DEVACADEMY_PAIRING_CODE in process memory (16–128chars), then dotnet run --project src/DevAcademy.Api --no-build --no-launch-profile. Do not put code in command arguments/history/logs. Prefer start.ps1, which handles this safely.
- Full sequential gates: scripts/validate.ps1. Individual frontend gates: web.ps1 format/lint/typecheck/test/build/audit/test:e2e. Each verifies Node/npm before execution.

## Shutdown and data

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/stop.ps1
```

Stop verifies recorded PID/start-time ownership then terminates only project-owned process trees. It never deletes application data or touches Docker/unrelated services. If PID identity is inconsistent it refuses to stop. Stale records must be reviewed, not bypassed by killing arbitrary processes.

SQLite: data/application/devacademy.db. Migration InitialFoundation creates only LearnerProfiles/UserSettings with composite key, FK RESTRICT and theme CHECK plus EF migration metadata. No learning content/progress exists yet. Theme is persistent application data; session is memory-only. Startup applies known local migrations and refuses unknown/unversioned/newer schemas; it never deletes/recreates an existing DB. Back up existing data before future migrations; schema downgrade/reset is not an automatic operation.

DEVACADEMY_DATA_DIRECTORY may select another relative child under data/. Absolute/outside/reparse paths are refused. Never point application data to SQL practice datasets or confidential company data. API logs must contain metadata only and remain bounded; runtime service output is under data/runtime. User session/code/source are not logged.

## Limits

Shell settings and system health are functional. Roadmap/lessons/labs/portfolio are visibly Planned/Disabled; no fake progress or execution. No runner/MQTT/SQL containers, lesson engine, curriculum pack, backup/restore UI or Phase02 feature is implemented. macOS/Bash support is not yet tested. HTTP loopback protects only the documented trusted local OS account model; public/LAN exposure is unsupported.

SDK first restore emitted an automatic development HTTPS certificate installation message. No trust/delete action was performed. Subsequent commands set DOTNET_GENERATE_ASPNET_CERTIFICATE=false and disable telemetry/global-tool PATH changes. Existing certificate state was not altered manually.

## Reproduce browser validation

After bootstrap and validate, with application services stopped:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

This generates a fresh in-memory pairing code, uses separate synthetic data/phase01-browser-smoke, waits for loopback health, runs desktop/mobile tests sequentially and stops only recorded project services in finally. It refuses existing/occupied services. No credentials written to trace/files. Test database is retained under ignored data/; it is not the user's application database.
