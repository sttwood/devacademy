# Implementation Roadmap

สถานะ: **Proposed; ทุก implementation task ยัง Planned และต้องอนุมัติ phase ก่อนทำ** Phase 00 ไม่อนุมัติการติดตั้งหรือการเปลี่ยน infrastructure/auth config โดยปริยาย

## Phase 00 task record

| Task ID | Deliverable | Acceptance / evidence | Status |
|---|---|---|---|
| P00-01 | repository/environment audit + non-destructive script | actual hardware/runtime/Compose observations with provenance, historical evidence preserved; deterministic audit tests | Delivered for review; optional lab connectivity/execution deferred |
| P00-02 | requirements/traceability/scope |219 unique IDs, source/dependency/AC/risk/design/task/test mapping | Delivered for review |
| P00-03 | architecture/data/API/security/ADRs | normalized ERD, trust boundaries, fixed runner contract, honest limitations | Delivered for review |
| P00-04 | curriculum/UX/assets |90-day adjustable plan, detailed Day00/Week01, 14sections, Mermaid/SVG blueprints | Delivered for review |
| P00-05 | roadmap/governance/quality/status/approval | structural validation and independent review, actual checks/blocked evidence, explicit Phase01 stop | Delivered for review |

## ลำดับและ release gates

| Phase | ผลลัพธ์ที่ตรวจรับ | Gate / dependency |
|---|---|---|
| 00 Discovery | requirements, designs, audit, curriculum, UX, risks, task/test mapping | ส่งตรวจรับตาม checklist; หยุดก่อน Phase 01 |
| 01 Foundation | native web/API/SQLite shell, migration/bootstrap/test baseline | explicit approval; mutual dependency compatibility; no labs required |
| 02 Learning MVP | lessons, roadmap, notes, schedule, diagnostic, durable progress | foundation + reviewed Day 00/Week 01 slice จาก P06-01 |
| 03 Practical engine | attempts/tests/hints/debug + safe runner หรือ explicit VS Code workflow | security capability gate; เริ่มเรียนได้ก่อนเนื้อหาทั้งหมดเสร็จ |
| 04 SQL/backend labs | real SQL permissions/seeds/reset, bounded API Lab | lab infra approval, Docker readiness, resources, pinned local images |
| 05 Interactive learning | meaningful visualizers + system design lab | validated concept models, keyboard controls, no decorative-only animations |
| 06 Content expansion | reviewed modules/workshops เพิ่มเป็นช่วง ไม่สร้าง 90 placeholders | content schema + executable/reference verification per publication |
| 07 Career/portfolio | interviews, retention, learner-owned FactoryPulse tracker | actual learning evidence, manual rubrics; no auto portfolio implementation |
| 08 Readiness | security/performance/a11y, recovery, cross-platform docs, full journey evidence | all required scope + J01–J17 real acceptance; known limitations explicit |

เลข phase ตรง Master Prompt แต่ P06-01 เป็น content workstream ที่เริ่ม alongside Phase 02 หลังอนุมัติ เพื่อให้ Day 00/สัปดาห์แรกพร้อมตั้งแต่เริ่มเรียน งาน backup ขั้นพื้นฐานของ P08-02 ต้องเข้ากับ Phase 02 ก่อนใช้ข้อมูลจริง ไม่เลื่อนความปลอดภัยของข้อมูลไปปลายโครงการ

**M0-Study**: หลัง Phase 02 + initial P06-01 + foundation slice ของ P03-01 และ minimal P03-03 VS Code export/evidence slice ผู้เรียนอ่าน ทำ diagnosis และฝึกใน workspace ที่ตัวเองเปิดได้ หลักฐาน external run เก็บ `executionEvidenceSource=manual-vscode` และแสดง **self-reported**; manual rubric review เป็นคนละ record ไม่เปลี่ยนผลเป็น trusted runner pass

**M1-Practice**: หลัง Phase 03 + initial content gate ผู้เรียนทำ coding/debug/test/retake และเห็น feedback จริงผ่าน runner ที่ผ่าน isolation gate หรือ VS Code fallback ที่ตรวจรับแล้ว นี่เป็น learner-ready release ไม่ใช่ full MVP acceptance

**MVP acceptance**: ทุก P0 row ใน traceability ผ่านเกณฑ์ ตาม priority catalog; real SQL เป็น P1 lab gate แยก ส่วน backup/restore เป็น P0 ตาม requirement; M0/M1 ไม่เรียกว่าครบ P0 ส่วน P1/P2 ยังคงอยู่ใน full roadmap Optional เท่านั้นที่ตัดออกได้โดยไม่เปลี่ยน baseline

## Task catalog

Requirement IDs และ test IDs รายแถวอยู่ใน [traceability.csv](docs/requirements/traceability.csv) ตารางนี้เป็น task-level contract `T-DA-*` หมายถึง test ที่จะ implement ในอนาคต ไม่ใช่ evidence ที่ผ่านแล้ว ทุก task ใช้ resource profile R0–R3 ด้านล่าง

| Task ID | งาน / requirement group | Depends on | Acceptance criteria | Testing / gate | Resource |
|---|---|---|---|---|---|
| P01-01 | Pin compatible stack + native web/API contracts; DA-NFR-002,003,019,024 | Phase00 approval | target runtime exact, lockfile/pins, no mandatory cloud, health endpoints loopback | build/typecheck/lint + HTTP smoke + offline dependency inventory | R0 |
| P01-02 | SQLite repositories/migrations; DA-FR-030,031, DA-NFR-028 | P01-01 | FK/indexes, migration fresh DB, versioned content/history keys | xUnit + actual SQLite migration/restart tests | R0 |
| P01-03 | accessible shell, bootstrap/config/logging; DA-NFR-005,020,027 | P01-01 | every visible nav works or unavailable reason; secrets redacted; startup commands reproducible | RTL + Playwright shell + local bind/security checks | R0 |
| P02-01 | content import, lesson/roadmap; DA-FR-002,003,018,019 | P01-02,P01-03,P06-01(initial) | published revision immutable, prerequisites enforced, failed import atomic | schema fixtures + cycle detection + integration lesson load | R0 |
| P02-02 | dashboard, progress/mastery; DA-FR-001,023,024 | P02-01,P03-01(foundation) | reading never marks proficient, independent evidence separately, restart persists; no manufactured run results | mastery boundaries/hint provenance + J08–J10 | R0 |
| P02-03 | notes/bookmarks/schedule/search; DA-FR-012,033–035 | P02-01 | save/export Unicode, reschedule preserves history, bounded search | integration + XSS/path fixtures + keyboard flow | R0 |
| P02-04 | Day00 assessment; DA-FR-010,015 | P02-01,P06-01(initial),P03-01(foundation) | resumable, no-hint policy, rubric/manual answers and gap plan | assessment service tests + J02 + clock-injected timeout | R0 |
| P03-01 | exercise types, attempt lifecycle, hints/tests; DA-FR-020–022,036–057 | foundation: P01-02,P02-01; remaining engine: P02-02 | persisted versioned drafts/answers and assistance/provenance first; immutable submit and idempotent retry; hidden tests excluded; adapters delivered by supported kind | xUnit/Vitest + contract snapshots + retry/failure tests; foundation evidence roundtrip before P02-02/P02-04 | R0 |
| P03-02 | isolated C#/JS/TS broker/runners; DA-FR-026, DA-NFR-011–014 | P03-01; Docker readiness; explicit image/infra approval | fixed contract, all resource/filesystem/network controls verified; fail closed | actual isolation/cancellation/output/process/orphan tests; never shared host attack tests | R2 |
| P03-03 | debug/workshops + VS Code fallback; DA-FR-006,009,027 | export/evidence: P01-03,P02-01,P03-01(foundation); full debug flow: P03-01 | reproduce→fix→regression→explain; unavailable runner offers export with self-reported provenance; stored imports never become trusted execution automatically | fixture broken code first; J13; export/import validation; no fake pass | R0 or R2 |
| P04-01 | real SQL lab/seeds/roles/reset; DA-FR-005,028,029, DA-NFR-015,016 | P03-01; Docker/image/readiness; explicit infra approval | localhost14333, dedicated resources, no crossDB/admin ops, reset scoped/confirmed | J11–J12 + actual role denial tests + query/time/result/cancel tests | R1 |
| P04-02 | API Lab/backend workshops; DA-FR-007,050 | P03-03,P04-01 for SQL-backed workshops | allowlisted target ID, bounded requests/history, no arbitrary proxy or auth-header logs | SSRF redirect/DNS/IP bypass fixtures + actual local lab HTTP | R0/R1 |
| P05-01 | 25 educational visualizers; DA-FR-058–082 | P02-01 + related reviewed content | inputs/state/step/reset and explanation match concept; labels simulation | deterministic model tests, keyboard/a11y manual review, reference comparisons | R0 |
| P05-02 | System Design Lab; DA-FR-008,054 | P02-03 | diagrams persist/export; trade-off/rubric evidence; no auto subjective correctness | diagram roundtrip + sanitized content + keyboard alternatives | R0 |
| P06-01 | lesson/exercise schemas, Day00/Week01 publication | P01-01 for tooling; authored after approval in parallel | all17 lesson fields, tested exercise or labeled manual oracle, review/publish gate | content fixtures, reference runs, duplicate/ID/prerequisite/link checks | R0 |
| P06-02 | 12 module/46 workshop incremental content | P06-01 + related lab capability | each published unit meaningful, beginner explanation + investigation/tests/explain | content review + public/hidden test verification + manual rubric | R0–R2 |
| P07-01 | Interview simulator/career; DA-FR-011,094 | P02-04,P06-02(relevant) | text answers/history, timed/no-hint sessions, personal readiness label | deterministic timers + rubric persistence + accessibility | R0 |
| P07-02 | FactoryPulse20 milestone tracker; DA-FR-013,155–174 | P02-02,P06-02(relevant) | learner implements core logic; prerequisite/evidence/security/test checklist per milestone | tracker/history integration + manual portfolio evidence | R0; R3 optional |
| P07-03 | gaps, flashcards, spaced review; DA-FR-025,040 | P02-03,P03-01 | evidence-driven due dates, no duplicate schedules, misses mark review required | injected time + retention/reschedule tests | R0 |
| P08-01 | security/performance/a11y review; DA-NFR-005–025,029 | incremental each phase; final P01–P07 required scope | threat controls verified, performance baseline, keyboard/contrast, no critical unresolved security flaw | security suite + benchmark + J01–J17 + manual review | R0–R2 |
| P08-02 | backup/restore/export/cross-platform; DA-FR-032,033, DA-NFR-026,028 | P01-02; basic backup before P02 learner data | consistent SQLite/object snapshot, integrity/schema checks, rollback recoverable, platform limits honest | J16–J17 + crash/older-newer-schema/disk full/path import fixtures; platform smoke on available hardware only | R0 |

P03-01 ส่ง exercise types เป็น adapter ทีละชนิดตาม content ที่เผยแพร่ก่อน; traceability ยังครอบคลุมทุกชนิดจน full release ห้ามแสดง UI ของชนิดที่ยังไม่มี functional workflow ให้เหมือนพร้อมใช้งาน

**Foundation slice ไม่สร้าง dependency cycle:** ลำดับหลังได้รับ phase approval คือ P01-02 → P02-01 → P03-01(foundation) → P02-02/P02-04 และ P03-03(export/evidence) → M0 ส่วน P03-01 remaining engine ตามหลัง P02-02 ชื่อ slice เป็น deliverable ภายใต้ task ID เดิม ไม่ใช่การอ้างว่า Phase 03 เสร็จหรือได้รับอนุมัติแล้ว Foundation จำกัดที่ draft/answer/source version, assistance events, idempotency และ `manual-vscode|paper` evidence; ไม่รวม runner process, Docker, hidden-test execution หรือ SQL Server

`P08-02` basic slice ก่อน M0 ต้อง export/restore SQLite snapshot + referenced objects ใน staging ได้จริงและรักษา evidence/notes หลัง restart; final slice เพิ่ม crash/migration/import compatibility matrix ตาม acceptance เดิม M0 gate ไม่รับเพียงมีไฟล์ backup ที่ยังไม่เคย restore

## Resources and dependencies

| Profile | Planning budget, not a measured promise | Gate |
|---|---|---|
| R0 native | preferred headroom 4 GiB free RAM / 10 GiB workspace free, 2+ logical CPUs; native web/API/SQLite | free RAM ต่ำเป็น WARN/resource risk ไม่ใช่ implementation blocker อัตโนมัติ; เริ่ม workload ที่อนุมัติทีละส่วน วัด actual build/start/response/OOM ก่อนตัดสิน readiness; ผู้ใช้จัดการโปรแกรมอื่นเอง |
| R1 SQL | R0 + roughly 2–3 GiB Docker headroom; cached exact SQL digest, volume growth budget | SQL vendor minimum + measured startup/seed limits; no SQL on Apple Silicon emulation acceptance |
| R2 runner | R0 + one bounded job: proposed C# 1 GiB / JS-TS 512 MiB, with Docker/compile overhead and ≤1 concurrent job | approval + actual isolation/headroom tests ก่อนเปิด; no Docker requirement สำหรับ reading/VS Code; ไม่เปิด runner ใน Phase 01 |
| R3 IIoT | R0 + broker/synthetic worker budget to measure | optional images/MQTT profile approval; no real plant/device connection |

Dependency pin selection requires fresh authoritative compatibility/security review immediately before approved install: Next16/React/TS, ASP.NET10/EF10/SQLite provider, UI/editor/chart/test packages. Audit proves installed runtimes, not framework package interoperability. Docker CLI/Compose versions are old baselines; do not upgrade automatically or assume their isolation behavior is secure

Windows PowerShell 5.1 เป็น supported baseline สำหรับ existing compatible scripts; PowerShell 7 เป็น optional และไม่ใช่ Phase 01 blocker SQL Server/isolated runner/MQTT คง disabled จนถึง implementation phase และ capability approval ของตน แม้ Docker daemon/image inspection ผ่านแล้วก็ตาม ดู [latest audit](docs/environment/environment-audit.md) เพื่อแยก user-terminal evidence, tool-session restrictions และ observations ที่ตรวจเองได้จริง

## Quality gates / Definition of done

แต่ละ task ต้องมี approved requirements, reproduced failing test สำหรับ logic/bug, behavior implementation, applicable format/lint/typecheck/build/test gates, reviewer diff check, updated traceability และ evidence ทุก check ที่ unavailable ต้องระบุ ห้ามแก้ config เพื่อลดมาตรฐาน

Published content ต้องผ่าน accuracy review, runnable expected/edge/error cases หรือ manual rubric ที่เปิดเผย, no placeholders, prerequisites/IDs valid, hidden solution boundary, Thai/English conventions และ synthetic data

Full application DoD ตาม MP-24: local documented startup, durable SQLite, real isolated SQL/code execution เมื่อ configured, meaningful lessons/tests/mastery, no AI/cloud requirement, offline setup verification, functional controls, recovery และ J01–J17 ผ่านจริง ไม่ใช้ Phase00 document coverage แทน acceptance

## Rollback strategy

| Phase / tasks | Rollback unit and procedure |
|---|---|
| P01-* | task-sized local commits; rollback code/config เฉพาะไฟล์ของงาน เก็บ SDK/Node/global settings; migration ต้อง snapshot ก่อน และ restore snapshot แทน destructive automatic downgrade |
| P02-* / P03-01,03 | snapshot SQLite + immutable submissions ก่อน schema/content changes; disable failed capability, retain attempts/history; content revision rollback เปลี่ยน active revision ไม่ลบ historical FK |
| P03-02 | disable runner capability, cancel owned jobs, reconcile journal and remove only labeled DevAcademy job containers; no Docker prune; switch explicit VS Code mode |
| P04-01 | disable SQL lab; retain dedicated volume/seed manifest; reset only named disposable lab DB after confirmation; never delete shared resources |
| P04-02 / P05-* | disable affected lab/visualizer, retain drafts/history; no fake success UI; code rollback per task |
| P06-* | unpublish revision from new assignments, retain original attempts/tests references; corrected revision new ID; no history rewrite |
| P07-* | keep interview/milestone evidence; revert derived score algorithm by policy version and recompute explicitly |
| P08-* | preserve last known-good backup; restore staged snapshot only after integrity/schema/path checks; keep recovery snapshot until user verifies success |

การ revert/downgrade/cleanup ที่อาจลบข้อมูลหรือแตะ shared/production ต้องขออนุมัติก่อนตาม AGENTS.md ทุก phase ปิดด้วย report และรออนุมัติ phase ถัดไป; Phase00 หยุดที่ reviewable blueprint เท่านั้น

## Actual Phase01 progress

Useracceptedbaselineandapproved P01-01…03 on2026-12-23. Foundationimplementation is verified accordingto [Phase01report](phases/phase-01-status.md); taskdefinition/dependenciesabove remainauthoritative. Fullrequirementstatus is Partial whereonlyfoundation sliceexists. AllfuturephasesremainPlanned andrequireexplicitapproval. NoPhase02 workorcommit/push authorized.
