# Testing Strategy and Quality Gates

สถานะ: design สำหรับ application; Phase 00 รันได้เฉพาะ audit/blueprint/script tests ไม่มี package.json/solution จึงไม่มี application lint/typecheck/test/build scripts ให้เรียก

## Test layers

| Layer | Planned tools / scope | Determinism and isolation |
|---|---|---|
| Domain/application unit | xUnit: mastery, schedule, state transitions, scoring, jobs | injected clock, repositories, no network/real time; boundary values, hints, retries, cancellation |
| Frontend unit/component | Vitest + RTL: forms, capabilities, loading/errors, editor adapters | controlled fetch fixtures, accessible selectors, no implementation-state assertions |
| API/database integration | ASP.NET Core WebApplicationFactory + real disposable SQLite | FK/unique/index behavior, migrations, auth objects, transactions, restart, immutable revisions |
| Runner/security integration | approved disposable DevAcademy containers only | resources/network/fs/process/output/time limits observed, cleanup journal, no secrets/DB access |
| SQL integration | approved dedicated SQL instance and deterministic disposable DB | real denial of crossDB/server roles/unsafe objects; timeout/cancel/reset; no keyword-filter security claims |
| Critical E2E | Playwright J01–J17 below | local services, seeded synthetic data, explicit failure states, no real external APIs |
| Content validation | schema/IDs/DAG/publication/reference exercise runs | duplicate IDs, missing17 sections, bad tests, hidden response leakage, manual subjective rubric |
| Manual | keyboard, resizable panes, screen reader, visualizers, interview/design rubric | record conditions and reviewer; never substitute subjective judgment for automatic correctness |

Framework versions are not pinned in Phase 00 because dependencies were not installed or proven interoperable. Select verified stable compatible pins at P01-01 and commit lockfiles only after approval

## Phase gates

| Phase | Required checks before acceptance | Not applicable until |
|---|---|---|
| 00 | PowerShell parse checks, audit logic tests, source hash/config preservation, CSV integrity/link/design/task mapping, XML SVG checks; actual runtime/Compose smoke results with blockers disclosed | app lint/typecheck/build/E2E, migrations, SQL/runner runtime tests |
| 01 | formatter/lint/TS strict/build, backend build/unit/integration, migration fresh/upgrade, local HTTP/session boundary, shell E2E | runner/SQL real execution |
| 02 | all baseline gates + diagnosis/mastery/notes/schedule/restart + initial reviewed content + initial safe backup | advanced visualizers/portfolio |
| 03 | all baseline gates + hints/hidden DTO/attempt state machine + actual runner controls or reviewed VS Code fallback | SQL lab actual permissions |
| 04 | SQL permissions/seeds/reset and bounded API Lab security + J11–J12 | MQTT optional |
| 05–07 | tests of new model/UI/content/rubrics + unchanged core journey regression | unsupported optional runtimes |
| 08 | complete J01–J17, offline mode, recovery/crash, a11y/performance/security review, applicable platform smoke | untested hardware labeled unsupported/unverified |

Phase 00-R1 re-audit ใช้ script เดิมและเก็บ raw evidence เพิ่มโดยไม่แก้ประวัติ `BLOCKED` ของ intentionally deferred SQL connectivity หรือ optional PowerShell 7 ไม่ใช่ native Phase 01 NO-GO; session-specific permission failure ต้องแยกจาก machine/runtime failure การอนุมัติ Phase 01 ยังต้องมาจากผู้ใช้ ไม่อนุมานจาก PASS count

Phase 01 ใช้ native Next.js/ASP.NET Core/SQLite และ PowerShell 5.1 ที่ compatible ได้ SQL/runner/MQTT ยัง disabled ค่า available RAM ต่ำบันทึก WARN และวัด actual workloads หลังอนุมัติ ไม่ใช้ proposed 4 GiB budget เป็น hard requirement โดยไม่มี evidence

`format`, `lint`, `typecheck`, `test`, `build`, `test:e2e` become repository scripts only after approved scaffold and are recorded in CLAUDE.local.md. Phase 00 must report these unavailable rather than run invented commands or call absence a pass. PowerShell syntax parsing is not equivalent to lint/typecheck

## Critical journey oracle

Source-to-requirement mapping is [scope.md](../requirements/scope.md). ทุกแถวยัง **Planned / not executed** เพราะไม่มี application

| ID | Observable assertion | Test phase |
|---|---|---|
| J01 | documented local start; actual loopback listeners; no external service mandatory | P01-01/03, P08-01 |
| J02 | submit/resume diagnosis; result points to gaps, not assumed experience | P02-04 |
| J03 | reviewed first lesson loads objectives/prerequisites/exercises; draft hidden | P02-01, P06-01 |
| J04 | C# actual compiler/runtime produces expected output; unavailable mode explicit | P03-02 |
| J05 | broken code returns real diagnostics and exit state, not expected canned output | P03-01/02 |
| J06 | submission snapshot saved once; retry same idempotency key does not duplicate | P03-01 |
| J07 | test IDs/results correlate to immutable attempt/revision; infra error gives no pass | P03-01 |
| J08 | save learning evidence and note; reading alone never proficient | P02-02/03 |
| J09 | stop/restart only DevAcademy services, no unrelated processes | P01-03, P08-01 |
| J10 | SQLite progress/attempt/note/revision references survive restart unchanged | P01-02, P02-02 |
| J11 | real T-SQL goes to isolated SQL Server lab only, restricted learner principal | P04-01 |
| J12 | confirmed reset affects only registered disposable dataset and restores expected seed | P04-01 |
| J13 | reproduce failing case, fix, add regression, submit root-cause explanation | P03-03 |
| J14 | timed/no-hint assessment enforces endpoints/policy; rubric manual where subjective | P02-04, P03-01 |
| J15 | weak skill creates review item; retake updates evidence and preserves past levels | P07-03 |
| J16 | JSON progress/Markdown notes export/import roundtrip Unicode without traversal | P02-03, P08-02 |
| J17 | consistent backup restored to staging, integrity/schema validated, rollback retained | P08-02 |

ก่อน M0 ต้องทดสอบ P03-01 foundation slice กับ persisted draft/answer/source version, hint/solution events, idempotency และ `manual-vscode|paper` evidence แล้วจึงรับ P02 diagnosis/mastery; full runner adapters ยังไม่จำเป็น Exported VS Code output แสดง self-reported และ pending manual review ไม่มี trusted test results ที่ระบบสร้างจากข้อความ import

Acceptance distinctions: retry submission ด้วย request key เดิมคืน attempt เดิม; new attempt ID จึงเพิ่ม history Snapshot backup เทียบ committed data ณ capture barrier; progress/notes import เทียบเฉพาะ fields ที่ declared export schema รวมไว้ ไม่ใช้ partial export เป็น full backup/restore oracle งาน P08-02 basic slice ต้องผ่าน restore/restart จริงก่อนเก็บข้อมูลผู้เรียนระยะยาว

## Security acceptance cases

- Browser attack: cross-origin mutation, wrong Host/Origin, missing CSRF/session, IDOR, revoked/expired session → denied; raw Markdown HTML/unsafe URLs → sanitized/rejected
- Runner: infinite loop, child-process loop, stdout flood, excessive allocation, file traversal/symlink, outbound network, restart mid-job → bounded terminal result and owned-resource cleanup; no testing real escape exploits
- SQL: denied server role/crossDB/admin/host operations; DML cannot DDL; DDL exercises isolated and explicit; long query cancellation produces honest unknown-commit state until reconciled
- API Lab: unregistered target, redirect, encoded IP/DNS bypass, metadata/other localhost service → denied; method/body/time limits enforced
- Backup/import: ZIP slip, symlink, oversized archive, missing objects, altered manifest/checksum, newer incompatible schema, disk full/interrupted swap → safe refusal/recovery

## Phase 00 actual evidence

Deterministic audit helper tests are in [validate-environment.tests.ps1](../../tests/phase00/validate-environment.tests.ps1). They cover exact runtime checks, inaccessible observations, resource boundaries, occupied ports, exact digest identity, direct `-File` entry on Windows PowerShell 5.1, and Docker `info` returning zero while `ServerErrors` is populated

Red runs were observed before the audit implementation, before the PowerShell 5.1 parameter fix, and before Docker readiness validation. Final command and counts are in [Phase 00 status](../../phases/phase-00-status.md); machine observations are [audit evidence](../environment/environment-audit.md)

Blueprint validator checks catalog uniqueness/coverage/dependencies, trace/task/design links, expected source inventory counts, document local links, SVG XML, .mmd source presence, PowerShell syntax, AGENTS length, runtime config values and absence of production scaffold. It is a structural consistency check, not a proof of semantic completeness or rendered Mermaid correctness

Record command, UTC time, relevant versions, counts, failure/skip/block reason and artifact path. Never replace actual evidence with the planned `T-DA-*` IDs in traceability
