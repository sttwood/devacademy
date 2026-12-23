# Phase 00 Approval Checklist

สถานะ: **Awaiting explicit user approval** รายการนี้ไม่ใช่การอนุมัติอัตโนมัติ ไม่มีการเริ่ม Phase 01

## Deliverable review

- [x] อ่าน Master Prompt ครบและเก็บสำเนา SHA-256 ตรงต้นฉบับ; แยก Final Environment Context จาก actual observations
- [x] Audit repo/tools/runtimes/hardware/ports พร้อม raw JSON และ non-destructive script
- [x] 219 requirements พร้อม AC, dependencies, risks, exclusions และ traceability
- [x] Architecture, normalized SQLite ERD, API/trust boundaries, SQL/runner/content/backup designs และ ADRs
- [x] 90-day adjustable curriculum, Day 00 นอกแผน, Week 01 ครบ 600 นาทีและ 75% practical
- [x] UX 14 sections, journeys/navigation/states, responsive/keyboard specifications และ SVG blueprints
- [x] Threat model ระบุ container limitations, restricted SQL, fail-closed execution และ VS Code host-execution risks
- [x] Task IDs, dependencies, AC, tests, gates, DoD, resources, rollback และ early study release
- [x] AGENTS/rules/roles, status และ actual validation evidence; ไม่มี app scaffold หรือ infrastructure implementation

## User decisions — unchecked intentionally

- [ ] อนุมัติ priorities และ architecture/data/security/UX baseline โดยเข้าใจว่ายังเป็น design
- [ ] ยอมรับว่า 90 วันประมาณ 128.6 ชั่วโมงมุ่ง foundations และ independent vertical slice ไม่ใช่ advanced mastery ทุกหัวข้อหรือ MES ครบ 20 milestones
- [ ] ยอมรับ runner fail-closed และ VS Code fallback ที่เป็น host execution/self-reported; real SQL criteria ยัง pending เมื่อไม่มี server
- [ ] ยืนยันหรือปรับ proposed session/pairing, loopback ports และ optional profiles ก่อน auth/infrastructure implementation โดยระบุ scope ที่อนุมัติชัดเจน
- [ ] อนุมัติแก้เฉพาะ .gitignore wrapper ที่ผิดและเพิ่ม project-local ignore patterns ใน Phase 01; ตอนนี้เก็บไฟล์เดิม
- [ ] ยอมรับ session-specific FNM selection และ measured RAM risk; PS5.1 accepted/PS7 optional; Docker/image verified แต่ labs disabled
- [ ] **อนุมัติเริ่ม Phase 01 โดยชัดแจ้ง** พร้อม dependency installation/configuration scope ที่ยอมรับ; ยังไม่รวม runner/MQTT image pull, SQL container start, shared/public deployment หรือ global changes

## Limits of approval

App acceptance J01–J17, SQL connectivity/permissions/reset, runner isolation/cleanup, macOS support, offline full stack, backup/restore และ Mermaid rendering ยังไม่ผ่าน functional tests การอนุมัติ blueprint ไม่ทำให้รายการเหล่านี้เป็น passed

ผู้ใช้อนุมัติเฉพาะ Phase 00 และขอปรับแบบก่อนได้ บันทึกวันที่และ scope จากคำตอบจริงเท่านั้น ห้าม agent ติ๊ก user approval แทนผู้ใช้

## R1 final approval details — still unchecked

- [ ] Approve native P01-01…03 scope, incremental SQLite schema and security-first traceability corrections.
- [ ] Approve project-local compatible exact dependencies/lockfiles and local dotnet-ef; approve Playwright browser download or require separate approval.
- [ ] Approve .gitignore correction and local pairing/session/Host/Origin/CSRF implementation as specified; no public exposure.
- [ ] Accept actual build/startup resource measurement and scoped Node24 selection preserving default20.

[Expected dependencies, exact decisions and Phase01 acceptance gates](../docs/environment/phase01-scope-proposal.md). CONDITIONAL GO is engineering advice, not approval. No user approval has been checked on their behalf.

## Actual conditional Phase 01 approval — 2026-12-23 Asia/Bangkok

The user explicitly accepted Phase00/R1 baseline, priorities, native modular monolith/SQLite, adjustable mastery curriculum/early releases, separate learner-built portfolio, fail-closed runner and honest VSCode evidence. Authorized P01-01…03 only after preflight, project-local dependencies/testing/browser tools, runtime configs, necessary .gitignore correction and documented local session/security foundations.

- [x] User approval of the baseline and native Phase01 scope was received.
- [x] Preflight reviewed QG-R02; mapping corrected, controls require actual Phase01 implementation/tests.
- [x] Project-local npm/NuGet/tool/browser install and .gitignore/session configuration are authorized within Phase01.
- [ ] Phase01 acceptance is not yet complete.
- [ ] Commit/push/merge/publish authorization has NOT been given.
- [ ] Phase02 and optional Docker labs authorization has NOT been given.

Earlier unchecked decisions above are historical review state, superseded only for the explicit scope recorded here. [Preflight](../docs/environment/phase01-preflight.md) records resource/runtime/worktree/dependency checks.
