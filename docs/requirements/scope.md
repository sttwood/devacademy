# Requirement Scope, Coverage and Risks

## Source register and precedence

| Source ID | Canonical source | Interpretation |
|---|---|---|
| MP-01…MP-25 | [master-prompt.md](master-prompt.md) | Primary product/learning source; attachment copied verbatim |
| FinalEnv-* | [final-environment-context.md](final-environment-context.md) | Original target context preserved; actual tests recorded separately; R1 amendments below take precedence for environment decisions |
| Phase00-R1-* | [phase00-r1-context.md](phase00-r1-context.md) | Authorizes re-audit/documentation review only; PS5.1 acceptable, PS7 optional, RAM risk not automatic blocker; user-terminal evidence is distinct from tool-session observations |
| ExecutePhase00-* | [phase00-execution.md](phase00-execution.md) | Authorizes discovery/docs/validation only; explicit stop before Phase 01 |
| User-AGENTS | [AGENTS.md](../../AGENTS.md) | Repository workflow, preservation, no push/shared writes, approval boundaries |
| Audit observation | [environment audit](../environment/environment-audit.md) | Actual dated evidence; denied/not tested stays distinct from user-supplied claims |

Master Prompt attachment SHA-256: `4F39024A0A9E496F09BB973BE94EF14F271B1FCC251A9F122DBB5141B6088AC3`.

Source tags ใน CSV ระบุ subsection หรือ named item เพื่อกลับไปตรวจต้นฉบับได้ `DA-*` เป็น requirement IDs, `Pxx-xx` เป็น task IDs, `T-DA-*` เป็น planned test IDs ทุก implementation row ยังเป็น `Planned`; CSV ครอบคลุมการออกแบบ ไม่อ้างว่าผ่าน application acceptance แล้ว

## Source coverage matrix

ตารางนี้เชื่อมทุก Master Prompt section กับ catalog รายการย่อยที่เป็น inventory มี 1 requirement ต่อ named item เพื่อไม่ซ่อนขอบเขตไว้ในคำว่า “ครบถ้วน”

| Source | Requirement coverage | Notes |
|---|---|---|
| MP-01 Mission | DA-NFR-001,004,029; DA-FR-004,006,009 | Functional practice platform; no official Delta affiliation |
| MP-02 Learner | DA-FR-015–017,034 | Baseline จาก diagnosis; adjustable 10 h/week; no mastery assumptions |
| MP-03 Philosophy | DA-FR-017,023; DA-NFR-001,022 | 75% hands-on and evidence-based mastery |
| MP-04 Technology | DA-NFR-002,003,019,024,027; DA-FR-031–033 | Target stack preserved; exact mutually compatible packages gate Phase 01 |
| MP-05 Local-first | DA-NFR-001,004–006,026; DA-FR-026–033 | Eight components, offline after setup, SQLite/SQL separation |
| MP-06 Curriculum | DA-FR-015,016,083–105; DA-CON-012,013 | All 12 core modules and 11 optional tracks; 90 days adjustable |
| MP-07 Lessons | DA-FR-018,019; DA-NFR-018 | All 17 lesson sections and draft/reviewed/published distinction |
| MP-08 Pages | DA-FR-001–014,035 | All 14 screens including Settings; controls listed in individual AC |
| MP-09 Visualizers | DA-FR-058–082 | All 25; interaction/state inspection; model limits explicit |
| MP-10 Execution | DA-FR-026,027,106–108; DA-NFR-011–014 | C#/JS/TS real execution; optional languages; fail closed |
| MP-11 SQL security | DA-FR-005,028,029; DA-NFR-008,015,016 | Real lab separated; restricted roles; time/result caps |
| MP-12 Engine | DA-FR-020–022,024,041–057 | All 17 types, authoring contract, hints/solutions, hidden test boundary |
| MP-13 Scenarios | DA-FR-009,109–154; DA-CON-012 | All 46: frontend10/backend14/database10/manufacturing12 |
| MP-14 Mastery | DA-FR-023–025; DA-NFR-029 | 6 levels, default 80% gates, evidence dimensions, rubric |
| MP-15 Modes | DA-FR-036–040 | All 5 modes with server-enforced assessment policy |
| MP-16 MES | DA-FR-013,155–174 | All 20 milestones; separate portfolio; learner owns business logic |
| MP-17 Persistence | DA-FR-022,030–034; DA-NFR-028 | All 26 named data areas included in schema requirement/ERD |
| MP-18 UX | DA-NFR-020–022; DA-FR-035 | Light/dark, responsive, states, keyboard, real controls |
| MP-19 Security | DA-NFR-005–018,024,029; DA-CON-012 | Input/auth/privacy/SQL/runner/files/Markdown/regression boundaries |
| MP-20 Structure | DA-NFR-004,009; DA-CON-014 | Phase 00 docs dirs created; app/runtime dirs deferred, no empty feature scaffolds |
| MP-21 Workflow | DA-NFR-030; DA-CON-014 | Logical responsibilities, task ownership, traceability, review |
| MP-22 Roadmap | DA-NFR-030; DA-CON-001,015 | Phases 00–08 retained; content may advance in parallel after approval |
| MP-23 Testing | DA-NFR-024,025; J01–J17 below | Actual results separate from planned test IDs |
| MP-24 Application DoD | DA-NFR-001,029; DA-FR-026,031,032 | Full app acceptance later; no Phase 00 app-complete claim |
| MP-25 Initial execution | DA-CON-001–003,015 | All 15 blueprint deliverables and explicit approval stop |
| FinalEnv OS/tools/runtimes | DA-CON-003–007,011; DA-NFR-002,003,026 | Preserve installs/defaults; audit actual functional status |
| FinalEnv SQL/Docker | DA-CON-007–010; DA-NFR-015,016 | Image inspect only, no SQL container start/connectivity claim |
| FinalEnv constraints | DA-CON-001,006,007,010,012 | No global changes, extra images, public exposure or confidential data |
| ExecutePhase00 Steps01–08 | DA-CON-001,011,015; DA-NFR-030 | Audit→requirements→architecture→curriculum→UX→security→plan→docs |
| Phase00-R1 audit / decisions / quality review | DA-CON-001,002,005,010,011; DA-NFR-009,025,030 | Preserve raw history, native early baseline, environment provenance, documentation corrections and explicit approval stop |

## Scope decisions and exclusions

| Decision ID | Scope | Disposition and rationale | Linked requirements |
|---|---|---|---|
| EX-001 | Phase 01 code scaffolding/dependency install | Deferred until explicit approval, not part of Phase 00 | DA-CON-001 |
| EX-002 | SQL container creation/start/connectivity | Deferred; image availability alone is not DB smoke pass | DA-CON-008,009 |
| EX-003 | Runner/MQTT new images | Download/install deferred pending approval; no automatic pull | DA-CON-010 |
| EX-004 | Public/shared/production deployment | Excluded by default local-first scope; requires explicit approval and security review | DA-NFR-005,006 |
| EX-005 | Hardened multi-tenant sandbox | Unsupported claim; local Docker cannot provide equivalent assurance | DA-NFR-012; DA-FR-027 |
| EX-006 | Complete FactoryPulse implementation | Excluded; learner implements separate portfolio core logic | DA-FR-013,155–174 |
| EX-007 | Mandatory cloud/paid AI/telemetry | Rejected as a platform dependency; explicit user choice needed for any future opt-in | DA-NFR-001,010 |
| EX-008 | Official Delta training/hiring scores | Rejected; personal learning/preparation indicators only | DA-NFR-029 |
| EX-009 | Real plant/production/customer data/control | Rejected; synthetic data and simulated equipment only | DA-CON-012 |
| EX-010 | Unauthorized ABAP execution | Unsupported; code-reading/simulation until authorized tested runtime | DA-CON-013 |
| EX-011 | Advanced mastery of all optional tech within 90 days | Excluded; optional extra study hours, no core completion dependency | DA-FR-095–108 |
| EX-012 | Shallow 90-day placeholder lesson generation | Rejected; detailed planning now, publish reviewed units incrementally | DA-FR-018,019,083–094 |
| EX-013 | Replacing existing .gitignore/runtime files without approval | Excluded; inspect/report issue and preserve user files | DA-CON-003,014 |
| EX-014 | Container-level SQL permissions simulated by keyword filtering | Rejected; DB permissions/disposable datasets are security boundary | DA-NFR-008,015 |

MVP staging does not delete Master Prompt scope. P1/P2 named requirements remain required for their planned release; Optional alone is optional. Day00/first week may be authored alongside early phases once approved so learner can start without waiting for full 90-day content.

## Risk register

Likelihood/impact เป็น qualitative design assessment ยังไม่ใช่ measured failure rate ค่า resource/performance ที่เสนอจะปรับหลัง functional evidence

| Risk ID | Risk | Likelihood / impact | Mitigation / residual |
|---|---|---|---|
| R-EXECUTION | learner code consumes host resources or escapes container | Medium / High | isolate process, no network, limits, no secrets/mounts, fail closed, VS Code fallback; host/Docker daemon remains trusted |
| R-SQL | query changes unrelated DB or overwhelms instance | Medium / High | least privilege, allowlisted disposable DB, bounded query/results, dedicated lab; administrator credentials outside learner path |
| R-SSRF | API Lab probes local services or uploads sensitive headers | Medium / High | fixed local lab origin/method policy and redaction; no unrestricted proxy |
| R-LOCALHOST | malicious web page attacks loopback service | Medium / High | Host/Origin/session/CSRF checks; localhost alone is insufficient |
| R-SECURITY | invalid input, XSS, file traversal | Medium / High | server schemas, sanitized Markdown, canonical paths, size limits, regression fixtures |
| R-PRIVACY | secrets/source/personal notes leaked to logs or Git | Medium / High | exclude runtime data, stage explicitly, redaction, no telemetry/upload, synthetic fixtures |
| R-DATA-LOSS | reset/restore/import corrupts progress | Medium / High | preview+confirmation, transactional/staged import, snapshot/recovery backup and schema checks |
| R-PERSISTENCE | curriculum updates orphan history or concurrent writes lose state | Medium / High | immutable revision IDs/FKs, transactions, content mappings, backup/restore tests |
| R-ASSESSMENT | inflated mastery from hints, subjective scoring or self-report | High / Medium | independent attempt policy, provenance, rubric, six levels, separate completion and mastery |
| R-CONTENT | broad catalog becomes shallow or inaccurate | High / Medium | review/publish gates, first-week depth, tested examples, incremental modules |
| R-SCHEDULE | 90-day timeline conflicts with 10 h/week and review needs | High / Medium | logical day units, mastery remediation, pause/reschedule; no fixed mastery promise |
| R-SCOPE | platform overbuild delays practical learning | High / Medium | native core first, early study slice, optional profiles, learner-owned portfolio |
| R-COMPATIBILITY | runtime/dependency/platform combination unverified | Medium / High | exact compatibility matrix, functional smoke tests, Apple Silicon limitations explicit |
| R-OFFLINE | restore/runtime dependency fetch occurs during exercise | Medium / Medium | pre-stage/pin packages/images and offline test; unsupported language disabled |
| R-UX | dense labs inaccessible on mobile or keyboard | Medium / Medium | responsive reading/review, desktop lab, bounded code panes, keyboard alternatives |
| R-PERFORMANCE | heavy editor/chart bundles or unbounded data queries | Medium / Medium | measure, lazy load, pagination/indexes, dataset-specific budgets |
| R-QUALITY | planned tests reported as passed or requirements missed | Medium / High | statuses, traceability validator, evidence with command/exit/date; no fake completion |
| R-ENVIRONMENT | session access differs from user terminal, or available RAM is low for the selected workload | Medium / Medium | preserve both evidence sources; compatible PS5.1 accepted, PS7 optional; low RAM is a measured resource risk rather than automatic Phase01 blocker; native core first, Docker labs disabled until relevant phase/actual capability gates |

## Critical journey coverage

`J01–J17` เป็น acceptance journey IDs จาก MP-23 และเชื่อมไป planned tests `T-DA-*` ใน traceability ทุก journey ยัง **Not executed: application not initialized in Phase 00**

| Journey ID | Behavior | Requirement IDs |
|---|---|---|
| J01 | Start locally | DA-NFR-001,005,027; DA-CON-004,005 |
| J02 | Complete diagnosis | DA-FR-010,015 |
| J03 | Open first lesson | DA-FR-003,018,019 |
| J04 | Write/execute C# | DA-FR-004,026; DA-NFR-011–014 |
| J05 | View real compile errors | DA-FR-004,022,026 |
| J06 | Submit exercise | DA-FR-020–022 |
| J07 | View test results | DA-FR-004,022 |
| J08 | Save progress | DA-FR-022,023,031 |
| J09 | Restart application | DA-NFR-028; DA-FR-031 |
| J10 | Verify persistence | DA-FR-030,031,034 |
| J11 | Execute real SQL Server exercise | DA-FR-005,028; DA-NFR-015,016 |
| J12 | Reset practice data | DA-FR-028; DA-NFR-015 |
| J13 | Complete debugging challenge | DA-FR-006,051 |
| J14 | Complete assessment | DA-FR-010,023,024,038 |
| J15 | Review gaps | DA-FR-012,023,025,040 |
| J16 | Export notes/progress | DA-FR-033 |
| J17 | Backup/restore | DA-FR-032; DA-NFR-028 |

## Decisions awaiting approval or evidence

- Phase 01 scope/architecture and proposed local session policy require the user's phase approval; no auth/infrastructure configuration is changed in Phase 00
- Exact frontend/EF/test dependency versions must pass registry/compatibility/build review before pinning in Phase 01; no invented verified versions
- Runner image digests, language toolchains, resource budgets and transport authentication are design decisions until capability tests pass; Docker unavailable means fallback, not reduced isolation
- SQL Server readiness is deferred by instruction; restricted roles/seed/reset acceptance occurs in Phase 04
- macOS/Apple Silicon remains documentation-only until hardware test evidence exists
- Existing .gitignore defect needs explicit approval before correction; available RAM is an operational risk measured per workload, not automatic Phase01 NO-GO; no permission/global PATH changes or stopping unrelated applications

## R1 documentation corrections and acceptance limits

Phase00-R1 review found documentation defects in sequencing/provenance, canonical exercise kinds and proposed acceptance criteria; corrections keep all 219 IDs, priorities and `Planned` implementation/test statuses. They do not approve requirements or Phase01 work. The complete severity findings and disposition are in [R1 review](../../phases/phase-00-r1-review.md); current operational risks/blockers are in [risk and blocker register](risk-blocker-register.md).

- M0 requires P03-01 foundation persistence/evidence and P03-03 export/import slices before P02 diagnostic/mastery acceptance; full execution remains later. M1 is an early practice release, not full P0 MVP.
- Exercise definitions use canonical `kind` values from content-schema; legacy aliases `mcq`, `multi-select`, `architecture`, `explain`, `tickets` are not alternate published contract values.
- Source/attempt version plus idempotency governs retries. Partial progress/notes export promises only declared fields, while complete SQLite/object recovery belongs to backup. Snapshot completeness is measured at the capture barrier.
- Configured secrets come from process environment variables; generated pairing/session material remains memory-only. Native core uses compatible PS5.1; optional labs stay disabled until approved capability tests pass.

Requirement inventory coverage is complete against the named Master Prompt sections, but scenario packs, per-module lessons and actual feature tests remain future work. Generic workshop/milestone contract fields are publication gates, not evidence that all 46 workshops or 20 portfolio milestone implementations exist. Each published pack must supply its own concrete data, expected outcomes, edge/error cases and defensible rubric before receiving completion credit.

Phase 00 review can approve the design with documented blockers, but application acceptance and environment readiness cannot be inferred from that approval.

## Phase01 implementation evidence — 2026-12-23

Baseline accepted by user; P01-01…03 authorized. Rows mapped toPhase01 now use Partial to distinguish verifiedfoundation slices fromfullproductacceptance. Actualtest/implementation evidence is [Phase01status](../../phases/phase-01-status.md); futurefeature requirements remainPlanned. No claim that46test passes mean46requirementscomplete. TestsT-DA-* remainplannedfullacceptancecontracts; concreteframeworktests recorded separately.
