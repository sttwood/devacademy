# DevAcademy Architecture — Phase 00

สถานะ: **Proposed / awaiting Phase 00 approval** เอกสารนี้ออกแบบระบบ ยังไม่มี application, migration, container หรือ runner ที่ใช้งานได้

## หลักการและขอบเขต

ผู้เรียนหนึ่งคนใช้ Windows เป็นหลัก เรียนและฝึกได้แบบ offline หลังเตรียม dependencies, content และ images ที่อนุมัติไว้แล้ว ออกแบบเป็น **modular monolith**: Next.js แสดงผลและ proxy HTTP, ASP.NET Core เป็นเจ้าของ use cases, SQLite เก็บความคืบหน้า ส่วน SQL Server และ code execution แยก trust boundary ไม่ใช้ฐานข้อมูลร่วมกัน

แหล่งข้อกำหนด: Master Prompt §4–5, §10–11, §14, §17–20 และ Final Environment Context; Phase 00-R1 ปรับ environment decisions ให้ Windows PowerShell 5.1 ใช้ได้, PowerShell 7 เป็น optional และ RAM ต่ำเป็น resource risk ไม่ใช่ automatic Phase 01 blocker ดู [requirements](REQUIREMENTS.md), [traceability](docs/requirements/traceability.csv) และ [actual audit](docs/environment/environment-audit.md)

## บริการและเจ้าของข้อมูล

| ส่วน | เทคโนโลยีเป้าหมาย | หน้าที่ / boundary |
| --- | --- | --- |
| Learning Web | Node.js 24.24.0, Next.js 16 App Router, React, strict TypeScript | SSR และ client workspace; ส่ง `/api/*` ไป API เท่านั้น ไม่เป็นเจ้าของ business rules |
| Learning API | SDK 10.0.405, net10.0, ASP.NET Core 10 | ตรวจ input/session/authorization, เรียก application services, สร้าง ProblemDetails |
| Application / Domain | C#, framework-free domain | mastery, scheduling, attempt lifecycle, curriculum publication, rubrics, backup orchestration |
| Infrastructure | EF Core 10 + SQLite | repositories, transactions, content/files, broker client, SQL lab connector |
| SQLite + local objects | resolved active generation ใต้ `data/generations/<generation-id>/` | `devacademy.db`, `objects/` และ content snapshots อยู่ generation เดียวกัน; progress/history ไม่ mount เข้า learner containers |
| Content repository | Markdown + JSON | Git เป็น source; publish immutable revisions ผ่าน schema/technical review |
| Runner broker | separate local .NET process | fixed execution contract; broker เท่านั้นที่เข้าถึง Docker daemon; browser/API ไม่มี Docker control |
| Disposable jobs | approved pinned images | compile/run C#, JS, TS ใน container แยกต่อ job ไม่มี network/host mounts |
| SQL lab | SQL Server 2022 Developer, optional | synthetic/resettable databases ผ่าน restricted accounts; ไม่เชื่อม SQLite |
| Workshop workspace | user-selected local folder | export starter/source และ evidence; เปิด VS Code ด้วยการกระทำผู้ใช้ ไม่ auto-run shell |
| Backup subsystem | application service + local files | consistent snapshots, validation และ rollback; ไม่สำรอง credentials โดยปริยาย |

## Dependency direction

`Web → HTTP API → Application → Domain`; `Infrastructure → Application + Domain` ผ่าน interfaces, API composition root เชื่อม implementation การแยก projects เป็นขอบเขต compile-time ไม่ใช่ microservices ไม่มี message bus, Kubernetes, Redis, cloud auth หรือแยก deploy ตาม feature ใน MVP

แบ่ง features ภายในเป็น `Curriculum`, `Learning`, `Practice`, `Assessment`, `Knowledge`, `Portfolio`, `Operations` แต่ใช้ SQLite database เดียวและ transaction เดียวเมื่อจำเป็น ไม่เพิ่ม CQRS framework หรือ generic repository; repositories มีชื่อสะท้อน use case

## Request และงานเบื้องหลัง

1. Browser เข้า `http://127.0.0.1:3000`; launcher bind ทุก service เฉพาะ loopback และหยุดถ้าพอร์ตไม่ว่าง
2. `/api/v1/*` ใช้ same-origin proxy ไป `127.0.0.1:5100`; browser ไม่เรียก SQL หรือ broker โดยตรง
3. API ตรวจ local session, Host/Origin และ anti-CSRF token ก่อนเขียนข้อมูล; ไม่เชื่อ `learnerId` จาก request
4. Application service คำนวณผลจาก attempt/test/rubric evidence และบันทึกใน transaction; เปิดบทเรียนไม่ยกระดับ mastery
5. Execution request สร้าง `ExecutionJob` แบบ durable, API ส่งเพียง IDs และ source bundle ไป broker ผ่าน authenticated loopback `127.0.0.1:5101`
6. API BackgroundService ส่งงานและ reconcile job ที่ค้างหลัง restart; หนึ่ง execution พร้อมกันเป็นค่าเริ่มต้น Polling `GET /jobs/{id}` ก่อน ใช้ SignalR เฉพาะเมื่อมี requirement/measurement รองรับ
7. Dashboard ใช้ persisted facts; query ที่เป็น progress ใช้ `no-store` และ invalidate TanStack Query หลัง mutation ไม่แสดงค่าความสำเร็จจาก seed โดยไม่มีป้าย

## Lifecycle และ failure modes

แอปหลักเริ่มได้โดยไม่มี Docker; SQL/runner unavailable ต้องมี capability reason และ VS Code/export หรือ SQL code-reading fallback ไม่ปลอมผลการรัน `Ready` ต้องผ่าน smoke test ของ capability จริง ทุก job มี TTL/cancellation และสถานะ terminal ที่แยก `InfrastructureError` จาก `WrongAnswer` การล้มเหลวของ lab ไม่ทำให้ progress หาย

Phase 01 ใช้ native Web/API/SQLite เท่านั้น SQL Server, runner broker/jobs และ MQTT ต้อง disabled จนถึง phase และ approval ที่เกี่ยวข้อง แม้ Docker Desktop เปิดอยู่หรือ daemon audit ผ่านก็ไม่เริ่ม lab อัตโนมัติ Free RAM ต้องติดตามและปรับการทำงานเป็นช่วงตามผลวัด ไม่ใช้ planning budget ตัดสินว่าเริ่มพัฒนา native foundation ไม่ได้

ตาราง `ExecutionJob` เป็น local queue ไม่เพิ่ม broker middleware; client idempotency key ป้องกัน submit ซ้ำ retry ของ infrastructure ไม่เพิ่มคะแนนหรือ attempt ซ้ำ ถ้า API restart ระหว่างงาน ให้ค้น job จาก broker journal ก่อน mark interrupted ห้ามรันซ้ำอัตโนมัติจนตรวจสถานะไม่ได้แน่ชัด

## ข้อมูลและ content

[Data model](docs/database/data-model.md), [ERD](assets/erd/application.mmd), [content lifecycle](docs/architecture/content-lifecycle.md) และ [backup/restore](docs/architecture/backup-restore.md) อธิบาย keys, revisions, indexes, migration และ restore semantics ใช้ foreign keys ทุก connection, immutable historical attempts และ explicit re-evaluation ไม่ล้าง progress เมื่อ publish หลักสูตรใหม่

API startup resolve `data/active-generation.json` ครั้งเดียวก่อนเปิด SQLite/object services ทุก adapter ใช้ generation handle เดียวกัน ไม่มี code path ที่ hardcode `data/devacademy.db` แยกจาก resolver Restore เปลี่ยน generation ได้เฉพาะใน maintenance หลังปิด connections และ quiesce writers; crash journal สำหรับเลือก generation ที่ถูกต้องอยู่ `data/operations/` นอก DB ที่กำลังถูกแทน รายละเอียดและ planned fault tests อยู่ใน backup design ไม่ใช่ความสามารถที่มีแล้ว

## Security และ execution

[Threat model](docs/security/threat-model.md), [runner design](docs/architecture/code-runner.md), [SQL lab](docs/database/sql-lab.md) และ [API contracts](docs/api/api-boundaries.md) เป็นเงื่อนไขก่อนเปิด execution Docker ลดผลกระทบจากโค้ดผิดพลาดแต่ **ไม่เทียบเท่า hardened multi-tenant sandbox** ไม่รองรับ hostile third-party workloads, public hosting, production/company data หรือ industrial device control

## Diagrams

- [System context](assets/diagrams/system-context.mmd)
- [Containers](assets/diagrams/containers.mmd)
- [Components](assets/diagrams/components.mmd)
- [Trust boundaries](assets/diagrams/trust-boundaries.mmd)
- [Execution sequence](assets/diagrams/execution-sequence.mmd)
- [SQLite ERD](assets/erd/application.mmd)

`.mmd` เป็น source; การ render/export และข้อจำกัดเครื่องมือดูรายงาน validation Phase 00 ไม่มีการติดตั้ง renderer เพื่องานนี้

## Runtime / compatibility decisions

รายละเอียด native services, profiles `sql-lab`/`runner`/`mqtt-lab`, resource budget และ Compose v2.27 compatibility gate อยู่ที่ [local topology](docs/architecture/local-topology.md)

เก็บ `.node-version=24.24.0` และ `global.json` SDK `10.0.405` + `latestPatch` เดิม ใช้ npm แบบ project-scoped หลังอนุมัติ Phase 01 เท่านั้น ไม่เปลี่ยน FNM default, PATH, PowerShell profile หรือ SDK อื่น Version ของ React/EF provider/test tooling ต้องตรวจ mutual compatibility และ pin พร้อม lockfile ใน Phase 01 ก่อน restore ครั้งแรก ไม่ถือว่ารุ่นติดตั้งแล้วผ่าน smoke test จนมี evidence

Windows x64 เป็น acceptance platform แรก; macOS x64/Apple Silicon สำหรับ Web/API/SQLite เป็น planned portability ยังไม่ทดสอบ SQL Server container รองรับ Linux x86-64; emulator บน Apple Silicon ไม่ใช่ supported SQL lab target ตาม [Microsoft deployment guidance](https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-docker-container-deployment?view=sql-server-ver17) ทางเลือกคือทำ SQL lab บน Windows เครื่องนี้หรือใช้ labeled reading/simulation mode ไม่เพิ่ม cloud requirement

## Deferred repository structure

Phase 00 สร้างเฉพาะ docs, planning assets และ validation scripts ไม่สร้าง `apps/web`, `src/*`, migrations, bootstrap/backup implementations, Compose config หรือ `.env.example` ที่สื่อว่าระบบพร้อมใช้งาน เส้นทางใน Master Prompt §20 จะทยอยเกิดพร้อม feature ที่ใช้งานได้ใน phase ของตน เหตุผลคือไม่ทำ empty scaffolding หรือเริ่ม Phase 01 โดยปริยาย

## Decisions และ open gates

ดู [ADR-0001](docs/adr/0001-local-modular-monolith.md), [ADR-0002](docs/adr/0002-local-session-and-execution.md), [ADR-0003](docs/adr/0003-immutable-content-and-backup.md) ค่า resource limits เป็น baseline ที่ต้องวัดกับเครื่องจริง ไม่ใช่การรับรอง performance; ต้องอนุมัติ infrastructure/auth configuration ตาม repository safety rules ก่อน implementation และขออนุมัติดาวน์โหลด runner/MQTT images แยกต่างหาก
