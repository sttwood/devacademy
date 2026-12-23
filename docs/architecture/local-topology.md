# Local topology and optional Compose profiles

สถานะ **plan only** ไม่สร้าง Compose/auth/infrastructure config, ไม่เริ่ม service/container และไม่ดาวน์โหลด images ใน Phase 00 Source: Master Prompt §4–5, §20 และ Final Environment Context

## Native core

Web (`127.0.0.1:3000`) และ API (`127.0.0.1:5100`) รัน native ส่วน SQLite/content/local object store อยู่ใน workspace data root ไม่ต้องมี Docker เปิดเพื่ออ่านบทเรียน/บันทึก progress ใช้ explicit bind ไม่สืบ inherited wildcard configuration พอร์ตที่ชนให้ fail พร้อม reason ไม่ stop process เจ้าของเดิมหรือแอบเลื่อนไป public port

Phase 00-R1 กำหนด Windows PowerShell 5.1 เป็น shell ที่ยอมรับสำหรับ scripts ที่ compatible; PowerShell 7 เป็น optional ใช้ native core เป็น early-phase default โดยไม่ถือ low free RAM ว่าเป็น implementation blocker อัตโนมัติ ให้บันทึก risk และทำ build/startup measurement ทีละงาน SQL/runner/MQTT disabled จนถึง phase และ explicit approval ของแต่ละ lab; Docker Desktop ที่ผู้ใช้เปิดเองไม่ใช่การสั่งเปิด services เหล่านี้

## Profiles

| Profile | Services / purpose | Resource / filesystem / networking plan |
| --- | --- | --- |
| `sql-lab` | SQL Server 2022 Developer, reviewed fixed seed/reset operation | Existing approved local digest only; dedicated network/volume; loopback14333; starting budget 2 CPU/3 GiB; separate restricted users |
| `runner` | Local separate broker + dynamically created disposable jobs | Broker native OS process needs local daemon access, **not mounted in app**; jobs do not join any network or use persistent volumes; one job; C#1 GiB/JS512 MiB baseline |
| `mqtt-lab` | optional broker + synthetic machine simulator for advanced curriculum | Image/version/license approval required before download; dedicated internal network; host publish only `127.0.0.1:18883:1883` if VS Code client needed; no real devices; starting combined budget 1 CPU/256 MiB |

`runner` profile name refers to opt-in lab lifecycle/capability; broker is a separately supervised **native** process, not implicitly a Compose container that mounts daemon socket. Compose can later describe approved runner image preparation/associated lab lifecycle, but execution jobs are broker-managed per fixed contract. Native lifecycle script must require explicit runner opt-in and run the same safety gate; adding a dormant profile does not auto-start a high-trust service

Design choice: native broker avoids exposing Docker socket inside Learning API and avoids needing a privileged container to control host Docker. If implementation chooses containerized broker instead, it requires a new ADR and threat review; not silently equivalent to this design

MQTT host port unused unless the profile is explicitly selected; anonymous remote access disabled, finite synthetic topics/payload limits and generated local credentials; loopback alone is not authorization Simulator cannot receive commands to actual OPC UA/Modbus/PLC/SAP systems Persistence disabled for disposable telemetry unless a workshop explicitly requires a lab-owned volume; no app DB path mounts

## Compose compatibility gate

Target existing Compose v2.27.0-desktop.2 supports stable profile usage. Before implementation, author minimal config against that installed version, then run parse/normalize validation with **no secrets printed**, dry inspection of resolved binds/networks/volumes and health dependencies; no experimental Compose jobs/models, lifecycle hooks or new spec-only features assumed. Pin images by approved digest; fail if unavailable locally rather than auto-pull

Use explicit project identity/labels and dedicated resource names; consult [Compose profile documentation](https://docs.docker.com/compose/how-tos/profiles/) Profiles do not prevent a directly targeted service from starting, so scripts must not execute target services implicitly and must show selected profile before start No wildcard profile startup, automatic Docker Desktop setting change, global network change or broad cleanup

Resource settings must use fields actually honored by installed local Compose/Engine and be verified on running app-owned containers after approval; a `deploy.resources` block alone is not acceptance evidence Start/stop/reset commands will be documented and tested in their implementation phase, not advertised as existing commands now

## Startup and rollback plan

1. Future bootstrap verifies project SDK/Node, app schema and capability prerequisites; does not install globally, change profiles/PATH or FNM default
2. Restore/install packages only after Phase 01 approval with lockfiles and documented exact versions. Offline readiness requires testing from populated local package caches and local assets; online reference links are optional
3. Start core native services and verify health/persistence. Optional labs remain off and show clear unavailable state
4. User explicitly enables a profile after reviewing downloads/EULA/resource needs. Validate known ports and free host/Docker resources without stopping unrelated workloads
5. Failure disables only chosen capability and preserves app progress/source. Rollback uses previous code/content version + compatible snapshot and stops only verified app-owned processes/resources; keeps volume/data unless explicitly confirmed reset

Observed host and Docker VM resources are separate numbers; compare both to headroom before starting labs. Running SQL + compiler + browser/editor may need more memory than individual caps suggest. Exact feasibility depends on actual audit and measurement; no promise of all profiles together
