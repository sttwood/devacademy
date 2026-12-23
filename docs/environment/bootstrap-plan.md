# Local Bootstrap Plan — Design Only

ไม่มี `bootstrap.ps1`/`.sh` implementation ใน Phase 00; ขั้นตอนนี้เป็นแผน review ไม่ใช่คำสั่งติดตั้งที่ให้รันตอนนี้

## หลังอนุมัติ Phase 01

1. ตรวจ working tree/feature branch และไฟล์เดิมอีกครั้ง เก็บ snapshot/hash ก่อนเปลี่ยน file ที่จำเป็น; ขออนุมัติแก้ `.gitignore` ที่มี PowerShell wrapper
2. ใช้ Node 24.24.0 ด้วย `fnm exec` หรือ session-local selection; ไม่เปลี่ยน FNM default20.12, global PATH, profile หรือ system Node ตรวจ npm11.21.3 ซึ่ง audit รันได้แล้ว
3. ใช้ SDK10.0.405 จาก `global.json`, target net10.0. ตรวจ ASP runtime; ไม่ถอน SDK8/runtime อื่น หรือ run workload update อัตโนมัติ
4. ตรวจ dependency versions กับ upstream แล้วเลือก exact pins ที่ mutually compatible: Next16/React/TS/UI/data/forms/editor/charts, EF10/SQLite/xUnit และ frontend test tooling สร้าง lockfiles หลังได้รับอนุมัติ installation scope
5. Scaffold เฉพาะ foundation ที่อนุมัติ `apps/web`, domain/application/infrastructure/API และ tests; no runner/SQL startup เป็น default
6. เพิ่ม project-local configuration validation หลังอนุมัติ auth configuration; configured secrets รับจาก process environment เท่านั้น ส่วน generated pairing/session values เก็บใน memory ห้ามอ่าน `.env*`, log หรือ commit secrets
7. Bind web3000/API5100 loopback; broker5101 จะเกิดภายหลังและเป็น authenticated machine-local endpoint ไม่ให้ browser ใช้; ตรวจ Host/Origin/session ตาม design ก่อนเปิด application ให้ใช้จริง
8. SQLite migration เฉพาะ local DevAcademy DB, synthetic seed ที่มีป้าย demo; ทดสอบ persist/restart/backup ก่อนข้อมูลจริง
9. PowerShell/Bash bootstrap ต้อง idempotent, validate-before-mutate, มี dry-run และออก error พร้อมวิธีแก้; network step แยกจาก offline startup ไม่ติดตั้ง global tools
10. ทดสอบ native startup + documented tests; export offline dependency/content inventory ไม่อ้าง offline-capable จนทดสอบโดยปิด network จริง

## Optional profiles — ต้องอนุมัติก่อน implementation/start

| Profile | Native app requirement | Provisioning plan | Validation pending |
|---|---|---|---|
| `sql-lab` | ไม่จำเป็นต่อ native Phase 01 | SQL2022 local image/digest ตรวจยืนยันใน R1 แล้ว; dedicated network/volume; 127.0.0.1:14333; Developer EULA/edition explicitly configured after approval | Phase 04: SQL ready, restricted roles/read-only/DML/DDL separation, deterministic seeded reset |
| `runner` | VS Code fallback ได้ | narrow local broker and disposable pinned language containers; no API socket, default no network; approved images staged once | kernel/runtime security review, actual controls, time/memory/CPU/PIDs/output/fs/cleanup, offline build |
| `mqtt-lab` | optional later | synthetic-only broker/workers; 127.0.0.1:18883→1883 if host access needed; no public WebSocket | image approval/pin, duplicate/order/offline tests, IT/OT boundary, measured headroom |

ไม่สร้าง production Compose หรือ start service ใน Phase 00 มีเพียง fixture ชั่วคราวเพื่อ `docker compose config --quiet` ตรวจ parser compatibility; parsing ไม่ยืนยัน runtime limit, networking behavior หรือ SQL readiness

## Resource/readiness gates

- Audit timestamp คือ snapshot; Phase 00-R1 กำหนดให้ free RAM ต่ำเป็น resource risk ไม่ใช่ automatic Phase 01 blocker เริ่ม native web/API/SQLite ตาม scope ที่อนุมัติและวัด workload จริง ไม่ปิดโปรแกรมอื่นแทนผู้ใช้
- Native planning guideline 4 GiB free/10 GiB disk ไม่ใช่ vendor minimum หรือ hard gate; SQL/runner/MQTT ยังคง disabled ใน Phase 01 และต้องมี resource/security evidence ใน phase ของตน
- R1 broad tool-session audit ยืนยัน Docker 32 logical CPUs / 8,178,855,936 bytes และ SQL image/digest แล้ว Default sandbox access ยังจำกัด; ไม่สรุปเป็น machine-wide failure ดู [current audit](environment-audit.md)
- พอร์ตที่ audit ไม่พบ listener ยังอาจถูกจับก่อน startup; bootstrap ต้อง bind อย่างปลอดภัยและ fail with useful error ไม่ kill เจ้าของพอร์ต
- SDK smoke มีข้อความ workload verification advisory แต่ build0warnings/0errors; ไม่รันการซ่อมหรือดาวน์โหลด workload โดยไม่อนุมัติ
- PowerShell 5.1 เป็น supported baseline ของ scripts เดิม PowerShell 7 เป็น optional; R1 พบ WindowsApps alias 7.7.1 ใน broader tool session แต่ไม่ใช่ installation/support prerequisite และไม่ได้เปลี่ยน PATH

## Offline / portability

Offline-ready หมายถึง packages/Node/.NET targeting packs/runtime images/content/reference exercises ถูกเตรียมไว้แล้วและ normal startup/run ไม่ไป restore/pull โดยปริยาย External reference links อาจต้อง internet และต้องมี label

Windows x64 เป็น platformตรวจรับแรก Mac native web/API/SQLite เป็น planned; Bash bootstrap ต้องทดสอบบน hardwareจริง SQL Server Linux container x86-64 และ Apple Silicon emulation ไม่ใช่ supported execution target ไม่มีการเพิ่ม cloudหรือremoteDBที่บังคับ

## Recovery

Bootstrap failure ต้องออกพร้อม completed-step list และไม่ลบ user data Restore จาก last known-good SQLite+object snapshot ก่อน schema change; cleanup ได้เฉพาะไฟล์/resourceที่สร้างและติด labelของDevAcademy มี explicit confirmationสำหรับreset/drop ห้ามDocker pruneหรือหยุดcontainerโครงการอื่น
