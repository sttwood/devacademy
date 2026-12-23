# Phase 01 Foundation — Implementation and Evidence

สถานะ: Implemented and verified for Phase01 foundation; awaiting user acceptance. User approval date2026-12-23 Asia/Bangkok. Scope P01-01/P01-02/P01-03 only; no commit/push/Phase02 approval.

## 1. Preflight and High finding

[Preflight](../docs/environment/phase01-preflight.md) passed before application source. QG-R02 was the single High finding: security controls were mapped too late. Mapping is corrected and applicable controls now have actual security regression tests. It was not downgraded. No unresolved Critical/High design prerequisite blocked native foundation. Existing uncommitted/user files were inventoried and preserved; approved .gitignore wrapper corrected, runtime pins unchanged.

## 2. Implemented and verified scope

| Task | Actual implementation | Evidence |
|---|---|---|
| P01-01 | Next16/React/TSstrict/Tailwind, pinned dependencies/lockfiles; ASP.NET10 solution/inward project references; OpenAPI and health; telemetryoff | frontendformat/lint/typecheck/unit/build; backendrestore/build/format; installedpeergraph and audits |
| P01-02 | EF10/SQLite minimal profile/settings model, InitialFoundation migration, safe initializer and restricted data paths; theme persistence | FK/CHECK/unique tests, fresh/reinitialization/unknownschema/refusal, persistedtheme after app restart, actual UI reload |
| P01-03 | Thai responsive shell, persistent navigation, light/dark/system theme, shadcn-style BaseUI/CVA sharedButton, loading/empty/error/success/disabled states; finite fixed-origin API proxy; approved pairing/session/Host/Origin/CSRF; native lifecycle scripts |33backendtests,7frontendtests,6actualPlaywrightpasses with2intentionalviewportskips; desktop/mobile360px screenshots; loopback and clean shutdown |

No lesson engine, skillmastery calculation, code runner, SQL/MQTT, full curriculum/content schema runtime, backup/restore UI or FactoryPulse implementation. These are Deferred, not claimed passed.

## 3. Structure and changed files

[Source/tooling manifest](phase-01-files.txt). Approved blueprint docs remain available; new application structure:

```text
apps/web/src/{app,components/ui,features/foundation,lib}
src/{DevAcademy.Domain,DevAcademy.Application,DevAcademy.Infrastructure,DevAcademy.Api}
tests/backend/DevAcademy.Tests
apps/web/{tests,e2e}
.config/dotnet-tools.json
scripts/{web,bootstrap,validate,start,stop}.ps1
assets/screenshots/phase01
```

No source files existed before setup. Root docs/status/instructions/traceability updated only for approved scope. No files staged, committed or pushed. CLAUDE.local/Codexsetup/runtime data excluded.

## 4. Dependencies and database

[Exact dependency inventory](../docs/environment/phase01-dependencies.md); actual npm package-lock and NuGet packages.lock files pin graphs. Next16.5.3/React19.3.1/TS6.0.3; EF/provider/design/tool10.0.16; SDK10.0.405; Node24.24.0/npm11.21.3. Registry engines/peers/licenses inspected. React/ESLint/TS peer validation passes after compatibility fixes; no force/legacy-peer flag used.

Migration20261223012027_InitialFoundation creates LearnerProfiles and UserSettings only, compositePK(LearnerProfileId,Key), FKRESTRICT and themeCHECK(light/dark/system), plus EFhistory. Do not implement the complete logical ERD early. Curriculum revision/learning evidence entities are Deferred until required by the approved next feature. App data stays under data/application; browser smoke used separate synthetic data/phase01-browser-smoke. Initializer never deletes/recreates data, refuses unknown/unversioned/newer schemas, and preserves existing rows.

## 5. Security implementation

- Exact127.0.0.1:3000/5100; Host/Origin/remote-loopback checks, no wildcardCORS. Proxy resolves only fixed registered paths to5100, capsrequest4KiB, timeout5s, redirectsdisabled; no arbitraryURL proxy.
- One-time random pairing code via launcher,5minTTL/singleuse/ratelimit; environmentonlychildsecret. Opaque HttpOnly/SameSiteStrictcookie, idle30min/absolute8h, memoryonly sessions/CSRF; no source/body/token logging or browserstorage. HTTP trustedlocalOS threatmodel, not public/multi-user authentication.
- Server owner derived from session; forgedcookie/extraownerfields/missingCSRF/Origin/Host rejected. Server DTO parsing rejects unknown JSONfields. Theme rule belongs in domain; data access through application repository and parameterized EF.
- Approved-root filesystem/reparse validation. Readiness queries current profile/schema/theme/loghealth,503onfailure without recreating a disappearedDB; liveness remains minimalpublic.
- Bounded metadata-only JSON logs1MiB×2files; no state/formatter/message/scope/exceptiontext. Loggingfailure signals degradedreadiness and one fixed stderr notice. No SQL/code execution endpoints/Docker socket.
- No externalfonts/CDN/analytics/autoupload/cloud/AI dependency. Next/.NETtelemetry disabled per process. Playwrighttraces off to avoid recording sessioncredentials; screenshots contain no credentials.

## 6. Actual validation record

Commands executed sequentially with project-scopedruntime validation:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 install
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 format
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 lint
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 typecheck
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 test
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 build
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 browser:install
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/web.ps1 test:e2e
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/validate.ps1
```

Backend: dotnetrestore locked/disableparallel; dotnetformat verify; dotnetbuild --no-restore --disable-build-servers -m:1 -p:UseSharedCompilation=false; dotnettest --no-build --no-restore -m:1; localEF migrations has-pending-model-changes; NuGet vulnerable/transitive inventory. See final gate result appended below.

| Check | Observed result |
|---|---|
|Frontendformat/lint/typecheck|exit0, no warnings permitted in lint|
|Frontendunit/component/policy|7passed,0failed|
|Frontendproductionbuild|exit0, Nextcompiled with1worker; /,/settings,/api/v1/[...path] and proxy|
|Backendformat/build|exit0,0warnings/errors|
|Backendunit/integration/security/database/logging|33passed,0failed/0skipped|
|Migration/modelconsistency|exit0,no pending model changes|
|npm audit/NuGet vulnerabilities|0known vulnerabilities reported for installed/transitive graphs|
|ActualbrowserE2E|6passed,2skipped,exit0;8instances acrossdesktop/mobile; skips applydesktop-onlypair/mobile-onlydrawer onotherproject|
|Actualnetwork|only127.0.0.1:3000/5100 listeners; no listeners/serviceownershiprecord afterstop|
|Screenshots|desktop/mobile360px,light/dark; visually inspected desktoplight/mobilelight|

Total46executed application test passes =33backend+7frontend+6E2E, with2intentionalviewportskips. They are not46requirements completed. Unit tests use synthetic fixtures; sessions use controlledTimeProvider; actual network/browser integration checks are deliberately separate from deterministic unit tests.

Observed red→green: missingentry/imports beforeimplementation; strictJSON400regression; database/profile/log disappearance503; boundedlog redaction/retention; mobilefocus failure; E2Einitialselectors/hydration timing; PS5arraydecode shutdown failure. Failures were fixed and rerun, not deleted/weakened. EarlyfailedEFtest run used staleDLL aftermigration, then rebuilt. E2Eerrorassertions now scope the actual app alert rather than Next's separate route announcer; mobile opensnav before checkingdisabled controls. Keyboard waitsactualAPI/hydrationready rather than using sleeps.

## 7. Startup, URLs and screenshots

[Native development instructions](../docs/environment/native-development.md): bootstrap → validate → start; startdisplays fresh code; open http://127.0.0.1:3000/settings. API http://127.0.0.1:5100/api/v1/health/live. To stop: scripts/stop.ps1 verifies PID/starttime and kills only recorded process trees. Data retained. No service leftrunning afterverification.

[Desktoplight](../assets/screenshots/phase01/desktop-light.png), [desktopdark](../assets/screenshots/phase01/desktop-dark.png), [mobilelight](../assets/screenshots/phase01/mobile-light.png), [mobiledark](../assets/screenshots/phase01/mobile-dark.png).

## 8. Risks, unverified and deferred

- RAMpreflight~1.82GiBfree; later~1.03GiB undersequentialvalidation. Actualbuild/test/start succeeded; no resourcefailure observed, no promise of concurrent labs. No unrelated program stopped.
- ESLint9.39.5 registrydeprecated/EOL; needed for actualpluginpeergraph. No known vulnerability reported; maintenance risk must be revisited with compatible upstream tooling before laterrelease. ESLint10peer failure was not force-ignored.
- SDKfirstrestore reportedautomaticdevelopmentHTTPScertificate creation. No explicit trust/delete/globalcertificatecommand performed; subsequent commands prevent generation. Do not claim zero SDKcertificate side effects.
- Windows-only verification. Bash/macOS/AppleSilicon and native screenreader audits not performed. No broadoffline-network-disconnect drill; no mandatoryexternalruntime service/remoteasset introduced.
- Pairing expires/singleuse; restart createsnewcode afterlogout/expiry. No public/LANexposure support. Futurebackup/content/migrationupgrade matrices remain Deferred.
- HistoricalPhase00validator intentionally forbids application scaffolds and allnonPlannedstatuses; it remainsunchanged/historical, not a Phase01 quality gate. Use scripts/validate.ps1 now.

## 9. Acceptance and Phase02 readiness

[Phase01checklist](../checklists/phase01-acceptance.md). Recommend ready to plan approvedPhase02 learningmanagement work afteruserreview; do not start it automatically. Requirements with foundation evidence are Partial atfullproductlevel rather than declaringall219complete. Commit/push/merge/publish remains explicitly unapproved.

## Final combined gate result

scripts/validate.ps1 executed successfully (exit0): frontendformat/lint/typecheck/7tests/productionbuild, backendlockedrestore/formatverify/build0warnings0errors/33tests. E2E separately6passed2intentionalviewportskips exit0. Application source remained unchanged after combined gates; scripts/test-e2e.ps1 was added and verified separately with actual browser tests and owned-service cleanup. No remaining mandatory Phase01 acceptance failure. User acceptance/commit/Phase02 remains pending.

Reproducible browser command: powershell -NoProfile -ExecutionPolicy Bypass -File scripts/test-e2e.ps1. Actual entrypoint rerun exit0,6passed/2conditional skips and cleanup succeeded.
