# Proposed Phase 01 Scope and Approval Contract

สถานะ Proposed — ยังไม่อนุมัติ installation, auth/config changes หรือ implementation

## Scope

P01-01: native Next.js 16 App Router / React / TypeScript strict และ ASP.NET Core 10 skeleton, health contracts, exact dependency pins/lockfiles, project-only telemetry disabled.

P01-02: framework-free Domain/Application, Infrastructure EF Core 10 + SQLite, minimal schema สำหรับ profile/settings/schema-version และ synthetic persistence probe ไม่สร้าง logical ERD ทุก table ล่วงหน้า ทดสอบ migration บน local disposable DB และอ่านค่าหลัง restart.

P01-03: responsive application shell, theme/navigation เฉพาะหน้าที่ทำงานได้, accessible states, bounded structured logs, project-local PowerShell bootstrap ที่ compatible 5.1/7 พร้อม Bash plan/untested label, validated configuration และ loopback/session/CSRF/Host/Origin boundary ก่อน protected mutation.

ไม่รวม curriculum engine, Day 00 implementation, coding/SQL execution, runner broker, MQTT, complete portfolio หรือ production deployment Phase 02 ไม่ต้องใช้ Docker เช่นเดียวกัน.

## Expected project dependencies — not installed

| Area | Proposed installation after approval | Gate |
|---|---|---|
| Web | next@16.x, compatible react/react-dom, typescript/@types, ESLint, formatter, Tailwind; shadcn components เมื่อ shell ใช้งานจริง | resolve exact stable patches, peer compatibility, license/security review; npm lockfile |
| API | EF Core 10 Sqlite/Design, ASP.NET OpenAPI, project-local dotnet-ef; framework DI/logging/session primitives | matching EF/provider/tool patch, no global tool install; NuGet lock/restore policy |
| Tests | xUnit + SDK/runner, ASP.NET MVC.Testing; Vitest, RTL, jsdom, Playwright | exact compatible pins; approve project-local browser binaries for E2E separately in installation scope |
| Deferred | TanStack Query/RHF/Zod when real data/forms need them; Zustand only real global client state | no eager install of Monaco/Mermaid/React Flow/ECharts/SignalR/MQTT tooling in foundation |

ตัวเลข patch ยังไม่เลือกและยังไม่อ้าง verified interoperability ต้องตรวจ registry/upstream/security ณ approved implementation ก่อนติดตั้ง ไม่ใช้ floating latest/canary ไม่มี global installs, runtime/image downloads หรือ Docker services ใน scope นี้.

## Acceptance and quality gates

1. Project-scoped Node 24.24.0/npm 11.21.3 และ SDK 10.0.405 ใช้จริง; default Node20/.NET8 คงอยู่; fresh locked restore/build ทำซ้ำได้.
2. Web/API bind 127.0.0.1:3000/5100; Docker ปิดอยู่ก็เริ่ม core ได้; capabilities labs disabled พร้อมเหตุผล ไม่ fake success.
3. SQLite FK/migration/new DB/restart persistence ผ่าน integration tests; ไม่มี production/company data และไม่มี destructive auto-migration.
4. Protected mutations reject missing session, wrong Host/Origin/CSRF และ unowned objects; logs/config ไม่มี secrets/source/PII; no telemetry upload by default.
5. ทุก visible action ใช้งานจริงหรือ disabled พร้อมเหตุผล; keyboard/focus/mobile/light-dark checks ผ่าน ไม่มี fake learning progress.
6. Run project format, lint, TS typecheck, .NET/web build, unit/integration และ shell Playwright E2E; failing gate ไม่ถือว่า phase complete; บันทึก command/count/skipped reason.
7. Measure sequential native build/start/memory บนเครื่องจริง; RAM ต่ำเป็น risk ไม่ใช่ automatic NO-GO หาก OOM ให้หยุดเฉพาะงาน DevAcademy และปรับ scope โดยไม่แตะโปรแกรมอื่น.
8. Self-review, traceability/evidence/setup docs อัปเดต; ไม่มี commit/push โดยไม่ได้รับคำสั่ง; หยุดให้ตรวจรับก่อน Phase 02.

## Exact decisions required

- อนุมัติ Phase 00 baseline/corrections และเริ่ม P01-01…03 ตาม native scope นี้.
- อนุมัติ project dependency restore/install และ compatible exact patch selection หลัง review รวมการดาวน์โหลด Playwright browser binaries หรือระบุให้แยก approval ก่อน download.
- อนุมัติการแก้ .gitignore wrapper และ project-local ignore patterns โดยเก็บ runtime/secrets/CLAUDE.local/Codex setup ออกจาก Git.
- อนุมัติ local pairing/session + Host/Origin/CSRF design สำหรับ foundation และ environment-only secrets; ไม่อนุมัติ public/LAN exposure.
- ยืนยันว่า SQL/runner/MQTT, Docker config/volumes/networks/images, global settings และ Phase 02 features ไม่รวมใน approval นี้.

รายการทั้งหมดเป็นข้อเสนอ ไม่มีการเลือกแทนผู้ใช้ ดู [approval checklist](../../checklists/phase00-approval.md).
