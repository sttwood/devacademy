# Phase 00-R1 — Environment Re-audit and Quality Gate

Source: คำสั่งผู้ใช้ใน review รอบ R1 ไม่ใช่การอนุมัติ Phase 01 เอกสารนี้เก็บ scope และ precedence ของคำสั่งล่าสุด; [user terminal evidence](../environment/evidence/r1-user-terminal-evidence.json) แยกจาก independent tool-session evidence

## Authorization and current baseline

- อนุมัติเฉพาะ rerun existing non-destructive environment audit และ independent review/correction ของเอกสาร Phase 00
- Windows PowerShell 5.1 ใช้กับ compatible scripts ได้; PowerShell 7 เป็น optional ไม่ใช่ Phase 01 blocker
- Native Next.js + ASP.NET Core + SQLite เป็น early-phase configuration ที่ต้องการ
- Docker เป็น optional service dependency; SQL Server, isolated runner และ MQTT ต้อง disabled จนถึง implementation phase ที่เกี่ยวข้องและได้รับ approval
- RAM ว่างต่ำเป็น resource risk ไม่ใช่ automatic implementation blocker; ต้องวัดจริง ไม่ยก planning budget เป็น hard prerequisite
- แยกหลักฐาน terminal ของผู้ใช้จาก sandbox/default/broader Codex tool sessions; access failure ใน session ไม่เท่ากับเครื่องไม่มี Docker
- ไม่เปลี่ยน OS permissions, global PATH/configuration หรือ environment อื่น
- ห้าม scaffold app, install dependencies, pull images, create/start/stop unrelated containers, commit/push หรือเริ่ม Phase 01

## Tasks and acceptance

1. Rerun script เดิมจาก current session; ตรวจ daemon/server/API/context/platform/CPU/memory, local SQL image ID/digest/size และ host resources พร้อม versioned raw evidence โดยไม่เริ่ม container
2. ปรับ environment decisions ตาม baseline ข้างต้น; ไม่เปลี่ยน scripts หรือ source archives เพื่อซ่อนผล raw ที่ไม่พร้อม
3. Independently review requirements/traceability, architecture/simplicity, SQLite persistence, SQL/runner boundaries, curriculum/workshops, UX, dependencies/tests, compatibility และ FactoryPulse แยก findings เป็น Critical/High/Medium/Low และแก้ documentation defects เท่านั้น
4. Update audit, status, project status, risk/blocker register, affected traceability และ approval checklist; เก็บ historical evidence และไม่ติ๊ก user approvals

## Required review output

PASS/WARN/BLOCKED/FAIL summary; previous/current comparison; resolved/remaining blockers; findings by severity; actual validation; GO/CONDITIONAL GO/NO-GO recommendation; exact approval decisions และ proposed Phase 01 scope

## Source precedence

Master Prompt ยังคงเป็น product source of truth Final Environment Context ยังคงเป็น runtime targets/constraints ส่วน R1 supersedes เฉพาะ environment observations/decision policy ที่ผู้ใช้ระบุใหม่ Historical audit snapshots เก็บไว้ตามเดิมและไม่ใช่ current readiness

เมื่อ review เสร็จให้หยุดและรอ explicit Phase 01 approval ไม่ตีความคำว่า GO ว่า user อนุมัติแล้ว

## Latest user environment update

User now verifies Windowsx64/PowerShell7.7.1/FNM1.39/activeNode24.24.0/npm11.21.3/defaultNode20/.NET10.0.405 with.NET8preserved and DockerDesktop4.30/client-server26.1.1/API1.45/default/linuxamd64/Compose2.27. SQL image ID/digest unchanged. RAM2.13GiB and Docker memory8178855936bytes are prior snapshots. Tool observations can differ by time/process; keep provenance separate. This update does not authorize Phase01 or global changes. Expected dependency installations and acceptance gates must be presented before approval.
