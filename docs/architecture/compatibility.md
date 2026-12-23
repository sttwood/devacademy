# Compatibility and environment gates

สถานะ Phase 00-R1: runtime/daemon inventory บางส่วนผ่าน แต่ **application stack และ optional labs ยังไม่ถูก initialize/test** Master Prompt และ Final Environment Context เป็น target; R1 แก้ environment decisions โดยตรง: PowerShell 5.1 ใช้ได้, PowerShell 7 optional, native Web/API/SQLite เป็น early configuration และ RAM ต่ำเป็น resource risk ดู [environment audit](../environment/environment-audit.md) และ [R1 supplemental evidence](../environment/evidence/r1-supplemental-20261222T200800299Z.json)

## Observed vs target

| Area | Target / supplied context | Actual Phase 00 evidence / gate |
| --- | --- | --- |
| .NET | SDK 10.0.405 / net10.0 / ASP.NET Core 10 | พบ SDK 10.0.405 และ runtime 10.0.16; disposable Web SDK compile และ pipeline build/dispose smoke ผ่านโดยไม่ listen port; HTTP interoperability/API/EF ยังไม่ทดสอบ |
| Existing .NET | preserve SDK 8 and runtimes | inventory พบ SDK 8.0.403 และรุ่นเก่า; ไม่เปลี่ยน/ลบ |
| Node/npm | project Node 24.24.0; global default 20.12.0 unchanged | process-scoped FNM Node 24 smoke ผ่าน; พบ npm 11.21.3; ยังไม่ใช่หลักฐานว่า Next/React/Monaco build ผ่าน |
| Next.js / React / TypeScript | Next 16 App Router, strict TS | ยังไม่มี package manifest/dependencies; เลือก mutually compatible exact patches ใน Phase 01 |
| EF Core / SQLite | EF 10 matching provider packages | ยังไม่ restore provider/migrate/create DB; native SQLite load, migration, backup API และ FK tests ยังรอ |
| PowerShell | Windows PowerShell 5.1 accepted; PowerShell 7 optional | tool session 5.1.26100.10248 รัน compatible scripts ได้; R1 elevated tool session เรียก pwsh 7.7.1 ผ่าน WindowsApps alias ได้ ขณะที่ normal session ไม่พบ/เข้าไม่ถึง ไม่ต้อง install/change PATH และไม่เป็น Phase 01 blocker |
| Docker Compose | supplied 2.27.0-desktop.2 | CLI version และ disposable syntax/profile/network/volume/localhost/resource parse ผ่าน; ยังไม่พิสูจน์ runtime compatibility หรือ resource enforcement |
| Docker Engine/Desktop | user terminal: Desktop 4.30.0, Engine 26.1.1 Linux amd64 | R1 independent tool evidence ยืนยัน Desktop file 4.30.0.149282, client/server 26.1.1, API 1.45, Linux/amd64, active default context; available default/desktop-linux; 32 CPUs และ MemTotal 8,178,855,936 bytes (~7.62 GiB) ไม่ใช่หลักฐาน container isolation |
| SQL Server | existing 2022 image ID/digest | R1 local image inspect ยืนยัน full ID, Linux/amd64, size 1,682,367,450 bytes และ expected digest ตรง; SQL connectivity/permissions ยังไม่ทดสอบเพราะห้ามสร้าง/start container |
| CPU/RAM/disk | physical RAM 15.73 GiB; user snapshot free 2.13 GiB | tool R1 snapshot free 0.78 GiB และ D: free 163.85 GiB; host CPU 24 cores/32 logical ทุกค่าเป็น snapshot คนละเวลา; RAM ต่ำเป็น risk ไม่ใช่ automatic Phase 01 blocker |
| OS/platform | Windows x64 primary | พบ Windows 11 Home 64-bit; macOS/Apple Silicon ไม่มีเครื่องทดสอบใน session |

Historical audit รอบแรกเข้า Docker daemon ไม่ได้และ free RAM ประมาณ 0.40–0.71 GiB; เก็บ raw JSON เดิมไว้ R1 sandbox probe ก็ยังมี access failures แต่ per-call tool escalation อ่าน daemon/image ได้โดยไม่เปลี่ยน system permissions/config จึงไม่ใช่หลักฐาน machine-wide Docker failure ค่า Docker MemTotal ไม่ใช่ RAM ก้อนใหม่ที่นำไปบวกกับ physical RAM ของ host

Planning budget 4 GiB free เป็นตัวช่วยจัด resource ไม่ใช่ vendor minimum หรือ Phase 01 admission gate เริ่ม native work เป็นช่วงและวัด build/startup จริงหลังอนุมัติ หากมี OOM/หนักเครื่องให้หยุดเฉพาะงานของ DevAcademy และปรับแผนร่วมผู้ใช้ ไม่ปิดโปรแกรม/container อื่นหรือเปลี่ยน Docker allocation อัตโนมัติ SQL/runner/MQTT ยังคง disabled ตาม phase แม้ daemon พร้อมแล้ว

## Version selection policy — not package installation

เก็บ `.node-version` และ `global.json` เดิม; SDK roll-forward `latestPatch` ไม่ roll ไป major อื่น ใช้ npm จาก target Node เป็น package manager เดียว Frontend Next 16/React/ReactDOM/TypeScript/@types/ESLint/Tailwind/UI packages จะ pin exact versions ใน package manifest และ lockfile หลังอนุมัติ Phase 01 ไม่ตั้ง `latest` แบบ floating และไม่ใช้ canary เพียงเพราะมีในเอกสาร

Next 16 ต้องใช้ Node อย่างน้อย 20.9 และ TypeScript อย่างน้อย 5.1 ตาม [Next 16 upgrade guidance](https://nextjs.org/docs/app/guides/upgrading/version-16) target Node 24 ผ่าน minimum ด้านรุ่น แต่ยังต้องพิสูจน์ dependency install/build/runtime กับ exact pins ต้องแยก lint จาก build เพราะ Next 16 ไม่ใช้ `next lint` และ build ไม่รัน lint แทน ตาม [installation guidance](https://nextjs.org/docs/app/getting-started/installation)

React/ReactDOM/types เลือกคู่ที่ Next 16 patch ที่อนุมัติรองรับ ตรวจ TanStack Query/RHF/Zod/Monaco/React Flow/ECharts ตาม feature ที่กำลังพัฒนา ไม่ลงทุก library ตั้งแต่ Phase 01 ใช้ Zustand เมื่อมี global client state จริงเท่านั้น ไม่เพิ่ม library/runtime เพื่อ render Phase 00 diagrams

Backend EF Core 10/Sqlite/Design และ dotnet-ef local tool ต้อง major ตรงกันและ pin exact patch ร่วมกันเมื่อทำ migration ไม่ install global tool SQLite ไม่มี schemas/sequences/database-generated concurrency tokens และมีข้อจำกัด migration rebuild ตาม [EF SQLite limitations](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations) จึงใช้ UTC timestamps/integer scores/app-managed version และ upgrade fixture tests ไม่ออกแบบให้ T-SQL มีพฤติกรรมเหมือน SQLite

## Offline readiness

Phase 01+ ต้อง cache exact npm/NuGet packages, approved images, local fonts/editor workers/content assets และทดสอบ offline bootstrap จริง การมี Node/.NET หรือ SQL image อย่างเดียวไม่ทำให้แอป offline-ready Runtime job ไม่ restore จาก internet; Next font/analytics/telemetry และ external AI features ต้องไม่มี mandatory request ไม่มี npm/NuGet install/download ใน Phase 00

## Cross-platform and capability matrix

| Capability | Windows x64 | macOS x64 | Apple Silicon |
| --- | --- | --- | --- |
| Web/API/SQLite native | initial acceptance target; smoke บางส่วนผ่าน | planned; untested | planned; native packages ต้องทดสอบ |
| PowerShell validation | script compatible 5.1/7; actual tool 5.1 | PowerShell 7 optional; Bash plan รอ | same; ไม่อ้างว่ามี Bash bootstrap แล้ว |
| SQL 2022 Linux container | daemon/image metadata verified; SQL functional/privilege/reset tests pending | Linux x86-64 VM compatibility ต้องพิสูจน์ | emulation ไม่ใช่ supported SQL target; fallback code-reading |
| C#/JS/TS container jobs | image/kernel/limits/network/cleanup gate pending | approved arch digest และ Docker features pending | ต้องมี approved ARM64 runner images/limits gate; SQL image ใช้แทนไม่ได้ |
| ABAP/SAP | reading/simulation only | same | same |
| Real industrial devices | unsupported/prohibited | unsupported/prohibited | unsupported/prohibited |

Microsoft รองรับ SQL Server Linux images บน x86-64 และไม่ทดสอบ/รองรับ emulation ตาม [SQL deployment guidance](https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-docker-container-deployment?view=sql-server-ver17) จึงไม่รับรอง Apple Silicon T-SQL lab หรือใช้ cloud โดยปริยาย

## Required gates before implementation use

1. Phase 01 approval → เลือก exact pins/lockfiles, แก้ `.gitignore` เฉพาะหลังอนุมัติ, native app build/lint/typecheck/tests และ HTTP/SQLite persistence smoke
2. Native Phase 01 ใช้ Windows PowerShell 5.1 ได้; monitor RAM เป็น risk และวัดจริงแบบ incremental ไม่บังคับ Docker หรือ PowerShell 7 ถ้า sandbox อ่าน runtime/daemon ไม่ได้ให้ระบุ session limitation แยกจาก machine status ไม่เปลี่ยน global permissions/config เพื่อแก้เอง
3. Phase 03 runner images download approval และ security advisory review ของ Desktop/Engine/runtime chain; effective configuration, negative boundary และ cleanup acceptance tests ตาม [runner design](code-runner.md)
4. Phase 04 SQL lab start approval/EULA/credentials/connection/privilege/reset tests ตาม [SQL design](../database/sql-lab.md); optional MQTT image/license/resource approval ภายหลัง
5. macOS/native ARM64 matrix ต้องมี actual test ก่อนประกาศ supported; unavailable capability มี reason/fallback และไม่แสดงผลผ่านที่ไม่ได้รัน

ไม่อนุมานว่าระบบพร้อมเพียงเพราะ runtime smoke ผ่าน และไม่แก้ global settings, auth หรือ infrastructure configuration เพื่อผ่าน gate อัตโนมัติ

## Latest R1 context clarification

Latest observations supersede earlier numeric snapshots above: audit at2026-12-23T00:37:01Z shows1.26GiBfreeRAM,D:163.86GiBfree,DockerMemTotal8178860032bytes. Default sandbox probe usesPS5.1/systemNode20 and cannot readCIM/Dockerconfig; independent broader no-profile execution reportedPS7.7.1/systemNode20 with FNM1.39 and no multishell variable. Project-scoped fnm exec Node24/npm11.21.3 passes without changing default20. User terminal activeNode24 is separate evidence. See canonical audit for provenance; no readiness claim is inferred from installingPS7 or a cachedimage.
