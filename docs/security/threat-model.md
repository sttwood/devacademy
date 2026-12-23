# Local execution threat model

สถานะ **design reviewed only / controls unimplemented** Source: Master Prompt §10–12, §19 และ Final Environment Context ไม่มี security test results ในเอกสารนี้

## Assets / actors / assumptions

Assets: personal progress/notes, learner source, SQLite/history, host filesystem, OS credentials, Docker daemon/unrelated resources, SQL practice data, curriculum integrity และ CPU/RAM/disk availability ผู้ใช้หนึ่งคนควบคุม trusted OS account แต่ source, imported content, SQL และ browser inputs ถือว่า untrusted

Actors: ผู้เรียนที่ทำผิดโดยไม่ตั้งใจ, crafted content/workshop archive, malicious website ใน browser, untrusted local process และ compromised dependency/image ไม่ตั้งเป้าป้องกัน OS administrator หรือ malware ที่เข้าถึง Docker/OS account ได้อยู่แล้ว ห้ามใส่ employer/customer/production data หรือเชื่อม real industrial devices

Trust boundaries ดู [diagram](../../assets/diagrams/trust-boundaries.mmd): browser ↔ same-origin Web/API, trusted app data ↔ broker, broker ↔ Docker daemon, daemon ↔ disposable code, learning domain ↔ SQL lab, imported files ↔ approved object store/backups

## Threat register

คะแนน H/M/L เป็น **pre-control impact/likelihood** สำหรับ local user ไม่ใช่ผล penetration test

| ID / STRIDE | Scenario / impact | Planned controls | Planned test / residual |
| --- | --- | --- | --- |
| TH-01 Spoofing H/M | malicious page/DNS rebinding เรียก localhost reset/run | loopback + exact Host/Origin, session pairing, SameSite cookie, CSRF, content type | SEC-001/002; local OS process ยังต้องถือ trusted/compromised-host risk |
| TH-02 Elevation H/M | browser ส่ง image/command/bind path ทำให้ daemon อ่าน host | fixed DTO/catalogue, no API socket, broker revalidation, internal credential, local daemon only | SEC-005/RUN-001; broker compromise มี host-level impact |
| TH-03 Information H/M | learner code อ่าน SQLite, secrets, home หรือ socket | no host binds/socket, minimal env, readonly image, tmpfs work, network none | RUN-002; kernel/engine escape ยังเป็น residual |
| TH-04 DoS H/H | loop/threads/memory/output/disk exhausting host | hard CPU/memory/swap/pids, wall deadline, tmpfs/output caps, one job, admission headroom | RUN-003/004; shared Docker VM/host pressure ยังเกิดได้ |
| TH-05 Tampering H/M | cleanup target crafted ไป unrelated container/volume | journal + installation ID + job labels + container ID, bounded reaper, no global prune | RUN-005; broker state corruption → suspend execution/manual review |
| TH-06 Repudiation M/M | UI แสดง passed จาก client JSON/fake runner result | broker-observed outputs/exit, server scoring, terminal state evidence, mode labels | RUN-006/API-003; local owner tamper DB/tests ได้ ไม่ใช่ secure exam |
| TH-07 Tampering H/H | SQL exercise เปลี่ยน unrelated DB/host config | dedicated instance, per-DB schema grants, no sysadmin/db_owner, admin reset separated | SQL-002/003; SQL engine flaw and shared resource DoS residual |
| TH-08 DoS M/H | SQL timeout แล้ว transaction/locks ยังค้าง | command/lock timeout, result caps, leases, rollback/reaper, known session ownership | SQL-005/006/009; cancellation ไม่รับรอง immediate CPU recovery |
| TH-09 Information H/M | API lab request proxy เข้าถึง broker/host/cloud | finite lab target IDs, fixed authority, relative route validation, redirects off, no credentials | SEC-004; future target additions require threat review |
| TH-10 Elevation H/M | Markdown/Mermaid/import HTML executes browser script | sanitize Markdown, raw HTML disabled, safe URL schemes, Mermaid strict mode, CSP, React escaping | SEC-007; renderer/library bugs require advisory review |
| TH-11 Tampering H/M | archive/path traversal/symlink overwrites host/DB | opaque object IDs, approved roots, canonical path + reparse checks, bounded extraction, no execute import | SEC-008/BACKUP-003; Windows path edge cases need actual tests |
| TH-12 Information H/M | logs/export/backup reveal tokens/source/company data | no secrets in logs, minimal structured events, default excludes credentials, source local only | SEC-009/BACKUP-005; plaintext backup accessible to OS owner |
| TH-13 Tampering M/H | content update silently removes historical progress | immutable revisions/tests/rubrics, explicit equivalence, FK restrict, reviewed publication | CONTENT-002/003/DB-003; disk corruption mitigated by backup |
| TH-14 Tampering H/M | migration/restore failure loses progress | staged validate/migrate, pre-operation snapshot, generation pointer/journal, rollback drill | DB-005/BACKUP-002/004; host disk loss needs copy outside same disk |
| TH-15 Supply chain H/M | image/dependency compromised or runtime vulnerable | approved pinned versions/digests/lockfiles, vulnerability and license review, no job downloads | SEC-010; pinning alone ไม่เท่ากับปลอดภัย ต้อง revisit advisories |
| TH-16 Information M/M | solution/hidden tests shipped with normal lesson | server projection separate reveal endpoint, no bundle inclusion, mode enforcement/audit | SEC-006; local filesystem owner can inspect source |
| TH-17 Elevation H/L | synthetic telemetry workshop accidentally reaches PLC/SAP/company endpoint | no real-device connectors, fixed synthetic generators, no arbitrary network config | SEC-011; manual external tools outside app remain user responsibility |

## Security acceptance gates

ก่อน practical execution: RUN-001 contract rejects arbitrary args/images/paths; RUN-002 no sensitive mount/env/network; RUN-003 actual timeout/CPU/memory/pids; RUN-004 stdout flood/filesystem limit; RUN-005 cleanup after cancel/failure/restart leaves unrelated Docker inventory unchanged; RUN-006 true compiler/runtime failures and missing tests never pass Tests use bounded synthetic workloads on app-owned resources only ไม่รัน exploit/malware และไม่รับ hostile third-party code

ก่อน SQL capability: privilege matrix test ด้วย restricted logins, cross-database/host operations denied, deterministic seed/reset, query limits และ abandoned transaction cleanup ก่อน backup/restore: injected failure matrix + real recovery drill และ safe archive rejection ก่อน local release: browser security/session/Markdown/path/access-control regressions, dependency review, a11y and offline smoke

## Docker feasibility and unsupported assurances

Docker namespaces/cgroups ลด accidental side effects แต่ shared kernel/daemon และ Docker Desktop VM ยังเป็น boundary ที่ต้องเชื่อถือ การเข้าถึง daemon เป็น powerful privilege ตาม [Docker security guidance](https://docs.docker.com/engine/security/) ไม่กล่าวว่า default container limits มีอยู่แล้ว; [Docker resource controls](https://docs.docker.com/engine/containers/resource_constraints/) ระบุว่าต้องตั้งค่าเองและขึ้นกับ kernel support

Engine/Compose version และ successful `docker info` ไม่พิสูจน์ network denial, process limits, seccomp, no-new-privileges หรือ cleanup ต้องทดสอบจริงใน Phase 03 พร้อม pin image ที่อนุมัติแล้ว Docker Desktop/kernel/container-runtime advisory review ยังเป็น blocker จนรู้ versions ทั้ง chain; ไม่มีการอัปเกรดใน Phase 00

ไม่รองรับ hardened multi-tenant isolation, public runner, root/privileged job, arbitrary packages, real machine/PLC controls, unrestricted network, tamper-proof exam, anti-cheat หรือ secure storage against OS administrator ถ้าความต้องการเปลี่ยน ต้องออกแบบ disposable VM/แยกเครื่องและ threat model ใหม่

## Safe fallback and incident behavior

ถ้า preflight/security check ไม่ผ่าน: `capability.state=Unavailable`, reason ชัด, Run/Submit execution disabled, source draft ยังอยู่ มี Export/Open VS Code ตาม [fallback design](../architecture/code-runner.md) ผู้เรียนเลือก native execution เองและเห็นป้ายว่าไม่มี container isolation Imported local test output เป็น `SelfReported` ไม่ปลอมว่า isolated runner verified

ถ้าพบ orphan job, cleanup error, unexpected mount/network หรือ broker auth violation: หยุดรับงานใหม่ เก็บ sanitized event/known job IDs, ปิด lab capability และแสดง app-owned recovery targets ให้ผู้ใช้ review ห้ามหยุด unrelated containers/prune resources หรือ auto-reset credentials ระบบหลักยังใช้ lesson/notes/review ได้

## Open decisions / honest limits

1. ยังไม่มีการพิสูจน์ Docker security features/resources ใน job container เพราะ Phase 00 ไม่สร้าง container
2. Resource caps เป็น baseline: .NET compilerอาจต้องปรับโดยวัด memory/process usage; หากเพิ่มเกิน headroom ให้ใช้ VS Code แทน
3. Local HTTP pairing ป้องกันเว็บต่าง origin ตาม controls ที่ออกแบบ แต่ไม่ป้องกัน local OS compromise; future shared use ต้อง auth/HTTPS redesign
4. SQL DDL/SHOWPLAN/transaction experimentsต้องพิสูจน์สิทธิ์และ cancellation จริง ไม่ถือว่าทุก SQL Server topic execute ได้ใน restricted role
5. Backup บน disk เดียวไม่ป้องกัน disk failure; ผู้ใช้ควรเลือกสำเนาไปสื่อส่วนตัวอื่นเองโดยไม่เพิ่ม mandatory cloud
