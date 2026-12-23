# DevAcademy Requirements Baseline

สถานะ: **Phase 00 / Proposed baseline / Awaiting approval** — เอกสารนี้ออกแบบแอปฝึกทักษะที่ใช้งานได้จริง ขณะนี้ยังไม่มี production application หรือ feature ที่ implement แล้ว

แหล่งอ้างอิงหลักคือ [Master Prompt](docs/requirements/master-prompt.md) และ [Final Environment Context](docs/requirements/final-environment-context.md) โดยเอกสารหลังแทนข้อมูล environment ก่อนหน้า ขอบเขตเริ่มต้นอยู่ใน [Phase 00 execution](docs/requirements/phase00-execution.md) ส่วน Phase 00-R1 อนุญาต re-audit และแก้ documentation defects เท่านั้น ไม่อนุมัติ Phase 01

R1 environment decisions: Windows PowerShell 5.1 ใช้กับ scripts ที่รองรับได้; PowerShell 7 เป็น optional; native Next.js/ASP.NET Core/SQLite เป็น early-phase baseline Docker/SQL/runner/MQTT ไม่ใช่ dependency ที่ต้องเปิดใน Phase 01 ค่า free RAM ต่ำเป็น resource risk ที่ต้องวัดกับ workload จริง ไม่ใช่ automatic NO-GO ผล audit และ user-terminal evidence ต้องแยก provenance ตาม [audit](docs/environment/environment-audit.md)

## Catalog และวิธีตรวจสอบ

- [requirements.csv](docs/requirements/requirements.csv): ข้อกำหนด 219 รายการ มี ID, ประเภท, priority, source, behavior, acceptance criteria, dependencies, risk และ exclusion
- [traceability.csv](docs/requirements/traceability.csv): เชื่อม 219 IDs ไป design file, task ID, planned test ID และสถานะ
- [scope.md](docs/requirements/scope.md): source coverage, MVP/release boundaries, exclusions, risks และ critical journeys
- [ROADMAP.md](ROADMAP.md): ลำดับงาน, dependencies และ quality gates

`Planned` หมายถึงมีข้อกำหนดและแผนตรวจรับ ยังไม่ใช่ implementation หรือ test pass ผลตรวจ environment จริงแยกอยู่ใน [audit](docs/environment/environment-audit.md)

| ประเภท | จำนวน | ความหมาย |
|---|---:|---|
| FR | 174 | พฤติกรรมการเรียนรู้, labs, curriculum, workshops, portfolio |
| NFR | 30 | ขอบเขตระบบ, ความปลอดภัย, persistence, คุณภาพและ compatibility |
| CON | 15 | ข้อจำกัด environment และ Phase 00 |
| รวม | 219 | Design coverage 219/219; implementation acceptance ยังไม่ตรวจ |

| Priority | จำนวน | นโยบาย |
|---|---:|---|
| P0 | 79 | จำเป็นต่อ MVP ที่ฝึกจริงและปลอดภัย; บางข้อเป็น gate ก่อนเปิด capability |
| P1 | 118 | สำคัญต่อ core platform เต็มขอบเขต; เลื่อนได้ตาม dependency แต่ไม่ลบจากเป้าหมาย |
| P2 | 8 | Advanced interaction/learning depth หลัง core workflows |
| Optional | 14 | 11 advanced tracks + 3 optional runner languages; ไม่บังคับจบ core |

Priority ไม่ใช่ลำดับ phase และไม่ใช่หลักฐานว่า requirement ได้รับอนุมัติแล้ว Security P0 ของ runner ต้องผ่านก่อนเปิด runner แม้จะเริ่มอ่านและทำ VS Code workshops ได้ก่อน

## Functional areas

| IDs | Coverage | Design |
|---|---|---|
| DA-FR-001–014 | 14 application sections รวม Settings | [UX](docs/ux/experience-design.md) |
| DA-FR-015–019 | Day 00, 90 logical days, time mix, lesson contract, publication | [Curriculum](CURRICULUM.md) |
| DA-FR-020–025 | exercise schema, hints/solutions, history, mastery, manual rubric, retention | [Content schema](docs/curriculum/content-schema.md) |
| DA-FR-026–029 | real runner, VS Code fallback, SQL seeds/fallback | [Threat model](docs/security/threat-model.md) |
| DA-FR-030–035 | content revisions, SQLite, backups/export, schedule, search | [Data model](docs/database/data-model.md) |
| DA-FR-036–040 | Guided, Practice, Examination, Real-world, Revision modes | [UX](docs/ux/experience-design.md) |
| DA-FR-041–057 | 17 exercise types จาก Master Prompt §12 ครบ | [Content schema](docs/curriculum/content-schema.md) |
| DA-FR-058–082 | 25 meaningful visualizers จาก §9 ครบ | [UX](docs/ux/experience-design.md) |
| DA-FR-083–094 | 12 core modules พร้อม topic inventory ครบจาก §6 | [Curriculum](CURRICULUM.md) |
| DA-FR-095–108 | 11 advanced tracks และ Python/PHP/VB.NET runners | [Curriculum](CURRICULUM.md) |
| DA-FR-109–154 | 46 frontend/backend/database/manufacturing scenarios จาก §13 | [Curriculum](CURRICULUM.md) |
| DA-FR-155–174 | FactoryPulse MES 20 milestones จาก §16 | [Curriculum](CURRICULUM.md) |

## Learning acceptance rules

1. อ่านบทเรียนไม่เท่ากับ proficient: แยก completion, knowledge, coding, debugging, independence, retention และ interview readiness
2. ค่าเริ่มต้น module completion: knowledge ≥80%, required practical ≥80%, mandatory debug/workshop ผ่าน, no-hint assessment ผ่าน และอธิบาย decisions ด้วย rubric ได้ ปรับ threshold ได้โดย version policy เดิมยังติดกับผลประเมินเก่า
3. ทุก published lesson ต้องมี 17 ส่วนตาม §7 และ meaningful exercises ไม่มี placeholder; Phase 00 วางแผนเต็ม 90 วัน แต่ลงรายละเอียด Day 00/สัปดาห์แรกก่อน
4. Theory/coding/debug/workshop/assessment เป้าหมาย 15/35/20/20/10%; 75% ของเวลาเป็น coding/debug/workshop แผน 10 h/week เท่ากับ 90/210/120/120/60 นาที
5. Subjective design/explanation ใช้ self/manual rubric และระบุ provenance ไม่มี fake auto-correct
6. Hidden tests/solutions ไม่อยู่ใน normal exercise response; view events ต้องบันทึก และ examination server policy ไม่เปิด hint/solution
7. Real, simulated และ self-reported evidence ต้องแยกกันเสมอ ไม่อ้างว่า local assessment tamper-proof

## MVP และ capability gates

**M0-Study:** หลัง Phase 02 + initial `P06-01` สำหรับ reviewed Day 00/สัปดาห์แรก + minimal `P03-03` slice สำหรับ VS Code export/evidence ผู้เรียนเริ่ม diagnosis, lesson, notes และ VS Code practice ได้โดยไม่ต้องรอ Docker งาน slice นี้จัดคู่กับ Phase 02 เมื่อได้รับ explicit approval เป็น release ฝึกขั้นต้นที่ยังไม่อ้าง full application DoD

**M1-Practice:** หลัง Phase 03 exercise engine, real attempts/results, debugging, mastery และ persistence ทำงาน; runner เปิดเฉพาะเมื่อ isolation tests ผ่าน หาก blocked ต้องใช้ manual VS Code fallback ที่ติดป้ายและคง runner requirement เป็น pending M1 เป็น learner-ready release ไม่ใช่ full P0 MVP acceptance

**M2-Core labs:** Phase 04 เปิด SQL Server จริง/Backend API lab หลัง approvals และ functional smoke tests การใช้ simulation ไม่ทำให้ real SQL requirement ผ่าน

Complete application ต้องผ่าน [Master Prompt §24](docs/requirements/master-prompt.md) รวม backup/restore, offline configured run, real isolated execution และ critical journeys การส่ง Phase 00 ไม่ถือว่าจบแอป

M0 dependency slices ต้องเตรียม draft/answer/evidence persistence จาก `P03-01` ก่อน diagnostic/mastery และเตรียม export/import evidence slice จาก `P03-03` ตาม [roadmap](ROADMAP.md) การเปิด solution หรือ import output ไม่ได้เพิ่ม trusted runner credit; VS Code evidence ใช้ `executionEvidenceSource=manual-vscode` และแสดง self-reported จนมี manual review record แยกต่างหาก

## Changes and unresolved decisions

การเปลี่ยน priority, acceptance criteria, execution trust boundary, auth, infra หรือ source requirement ต้องบันทึก ADR/traceability และขอ approval ตาม scope เดิม ห้ามใช้ปัญหา environment เป็นเหตุผลลด security หรือรายงาน capability ที่ยังไม่ได้พิสูจน์ ดู [scope risks](docs/requirements/scope.md) และ [Phase 00 status](phases/phase-00-status.md)
