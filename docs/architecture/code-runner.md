# Local code runner architecture and feasibility

สถานะ **proposed / execution disabled until capability gates pass** Source: Master Prompt §10, §12, §19

## Smallest useful execution scope

เริ่ม C# console/function exercises บน approved .NET 10 SDK image ต่อด้วย JS/TS console tasks บน approved Node.js 24 image TypeScript compiler/dependencies ต้องอยู่ใน pinned prebuilt image ไม่ restore package จาก internet ระหว่าง job ไม่รับ user `.csproj`, MSBuild targets, `package.json` lifecycle scripts, arbitrary dependencies หรือ Dockerfile; learner ส่งเฉพาะ finite source filenames ที่ exercise อนุญาต

ASP.NET multi-process workshops, interactive debugger, native GUI, arbitrary NuGet/npm packages, outbound HTTP, long-lived server, Python/PHP/VB.NET เป็น deferred capability งานเหล่านี้มี VS Code export path จนมี threat review/resource evidence ไม่ใช้ SQL Server image เป็น code runner และไม่ download runner image ใน Phase 00

## Trust separation

- Browser → API: owner/session, CSRF, source schema/size validation
- API → broker: fixed versioned DTO + per-launch local service credential, no Docker args/images/host paths; broker ตรวจ request เองอีกครั้ง
- Broker → Docker daemon: **local-only daemon** ผ่าน OS-local endpoint, fixed allowlisted image digest/policy; ถ้า context ชี้ remote engine ให้ปิด execution เพื่อไม่ส่ง source ออกเครื่องโดยอัตโนมัติ
- Broker → untrusted job: source ผ่าน bounded stdin framing ที่ fixed entrypoint อ่านเข้า tmpfs; reject archive traversal/symlinks หากภายหลังใช้ archive transport ไม่ mount repo/home/app data/secrets/socket
- Job → broker: bounded raw output/exit status, broker คุมเวลา/limitsและจับผลเอง ไม่เชื่อ learner-supplied `passed=true` JSON

Broker เป็น trusted high-impact process เพราะเข้าถึง daemon ได้ ต้องเป็น process แยกจาก API, ไม่มี plugin shell, endpoint เพียง capabilities/create/get/cancel และไม่ expose Docker API proxy ใช้ loopback + service authentication; ไม่ใช้ CORS, ปฏิเสธ requests จาก browser origin และ reject unknown fields/type/policy IDs Docker แนะนำให้ daemon control อยู่กับ trusted users เพราะมี host-level impact ตาม [Docker Engine security](https://docs.docker.com/engine/security/)

## Fixed job contract

```json
{
  "contractVersion": "1",
  "jobId": "server-generated-uuid",
  "exerciseRevisionId": "published-revision-uuid",
  "sourceVersion": 3,
  "sourceDigest": "server-computed-sha256-of-source-bundle",
  "sourceFiles": [{ "name": "Program.cs", "content": "..." }],
  "action": "run-public-tests",
  "policyId": "csharp-console-v1"
}
```

`action` enum: `run`, `run-public-tests`, `submit-tests`; template/image/entrypoint/command/time/memory/filesystem/network are selected from broker-owned reviewed catalogue ค่าจาก browser ไม่ override ได้ API resolve trusted exercise/test revision และ pin immutable source snapshot จาก versioned draft; broker verifies source digest/expected revision and source filename allowlist Maximum 8 source files, 128 KiB total UTF-8, no absolute paths/`..`/alternate data stream/reparse points

Public API returns `202 { jobId, state }`; poll state includes pinned source version/hash and `executionProvenance=isolated-runner`, phase, bounded stdout/stderr, observed exit code, duration, memory-limit reason where supported, compile/runtime diagnostics and truncation flags Raw stack traces only from learner job; broker infrastructure messages sanitized and no host paths/tokens Source edits during a run create newer draft versions without altering job snapshot; only matching submitted snapshot/test revisions can contribute to final score

## Baseline policies to measure, not verified guarantees

| Control | C# console initial target | JS/TS initial target |
| --- | --- | --- |
| Concurrency | one app-owned job across languages | same queue |
| CPU | 1 vCPU hard quota | 1 vCPU hard quota |
| Memory / swap | 1 GiB / no additional swap | 512 MiB / no additional swap |
| Compile / run wall time | 60 s / 5 s plus 5 s cleanup budget | 15 s / 5 s plus cleanup budget |
| Process limit | 128, then measure compiler/thread need | 64 |
| Output | 256 KiB combined; terminate/report limit | same |
| Root FS | read-only; non-root fixed UID | same |
| Writable space | tmpfs `/work` 128 MiB, `/tmp` 64 MiB; no host binds | tmpfs `/work` 64 MiB, `/tmp` 32 MiB |
| Network | `none`, no published ports, no added networks | same |
| Privileges | no privileged mode, drop all capabilities, no-new-privileges, default seccomp retained | same |

Limits must be explicit; Docker containers otherwise have no CPU/memory limit and some controls depend on kernel support per [Docker resource constraints](https://docs.docker.com/engine/containers/resource_constraints/) Preflight checks effective cgroup/host capabilities, not only accepted CLI options. Source input and outputs capped by broker as well as client; log-driver storage must be bounded/disabled appropriately so output cannot fill host disk Use broker output stream with early termination; inspect actual Docker config in acceptance tests

Compilation and execution both occur inside disposable container; fixed build template uses preseeded references and offline restore with no fallback sources SDK telemetry and build-server persistence disabled per job; local SDK availability alone proves nothing about container image readiness No secrets supplied to container env; job gets only synthetic exercise input

## Result integrity / hidden tests

สำหรับ console exercise broker เก็บ expected outputs นอก container ส่ง input ทีละ bounded test และเปรียบเทียบ observed output หลังจบ trusted comparison ไม่มี expected hidden answer ใน learner source bundle Unit-test exercise ที่ต้องใส่ trusted harness เข้า container อาจถูก local learner ตรวจ/แก้/tamper ได้ จึงเป็น self-learning feedback ไม่ใช้รับรองสอบแบบ anti-cheat Local disk owner อ่าน repository/DB ได้อยู่แล้ว

API คำนวณ score จาก test outcomes ที่ broker บันทึก ไม่รับคะแนนจาก client แยก `CompileError`, `RuntimeError`, `TimedOut`, `MemoryLimit`, `OutputLimit`, `Cancelled`, `InfrastructureError`, `WrongAnswer`, `Passed`; `Passed` ได้ต่อเมื่อ required tests ที่กำหนดมีผลจริงครบ ไม่ตี missing tests เป็นผ่าน

## Cleanup and recovery

Broker สร้าง container พร้อม labels `devacademy.owner=<installation-id>`, `devacademy.job=<job-id>` และบันทึก journal ก่อนเริ่ม ไม่ใช้ user-controlled namesเป็น ownership proof

State: `Queued → Preparing → Compiling → Running → Finalizing → Succeeded/Failed/Cancelled/Interrupted` Cancellation ส่ง stop แล้ว kill เมื่อเลย grace period; remove เฉพาะ container ID ที่ journal+labels+known image ตรงกัน Cleanup อยู่ใน `finally` ทั้ง success, compiler error, timeout, cancellation, output overflow และ broker failure/restart reaper

ใช้ `auto-remove` เป็น defense เพิ่มได้ แต่ไม่แทน startup reconciliation ถ้าลบไม่สำเร็จ mark `CleanupFailed`, suspend further execution และแสดง operator action รายการเป้าหมาย app-owned ที่ชัดเจน ห้าม `docker system prune`, blanket `rm`, ลบ volume/network/unrelated resource โดยอัตโนมัติ Reaper จำกัดจำนวน object/time และไม่ถือว่า container ที่ชื่อขึ้นต้น `devacademy` เป็นของตน

## Fail-closed capability gate

ก่อนเปิดปุ่ม Run ต้องผ่านทั้งหมด:

1. Local daemon Linux x86-64 พร้อม approved exact image digest ที่มีอยู่แล้ว; inspect non-root/template/references และ advisory review
2. Positive real compile/run test + negative compile test ให้ error จริง
3. Timeout, memory/process/output/fs limit tests ทำงานตามคาดและคืน resource
4. Network-disabled test ไม่เข้าถึง internet, host services, Docker daemon, SQLite หรือ SQL lab
5. App secrets/home/repo/Docker socket absent; traversal/invalid filenames/unknown policy rejected
6. Cancel, API restart, broker restart และ host interruption ไม่มี orphan app-owned jobs; unrelated Docker resourcesไม่เปลี่ยน
7. Recorded resource headroom พอพร้อม Web/API/SQLite; Docker VM/security capability ที่ไม่พิสูจน์ให้สถานะ `Unavailable` พร้อม reason

All tests are planned, **not run** in Phase 00 Gate failure disables execution, stores draft and shows VS Code fallback; never silently execute learner code on host in API/broker

## VS Code fallback

Export reviewed starter, public tests, instructions และ source ไป approved local workshop folder ผู้เรียนเห็นคำสั่งที่ต้องรันและเลือกเปิด VS Code เอง `Open workshop` ต้องเป็น user action จาก configured workspace, ไม่รับ shell command URI และไม่ auto-trust folder

การรัน native VS Code workshop **ไม่ได้ isolated** ผู้เรียนต้อง review code, ใช้ synthetic data และหลีกเลี่ยง admin shell แสดง `Execution mode: VS Code / host, self-reported results` Upload/import evidence เป็น local file import มี size/schema checks ไม่รับ arbitrary executable launch ถ้าผู้เรียนไม่ยอมรับ host execution ให้ทำ code-reading/planning tasks ไปก่อนและคง practical criteria เป็น pending

## Unsupported security claims

ไม่มี multi-user anti-cheat, hardened sandbox, malware detonation, real industrial access, secure networked service hosting หรือการป้องกัน OS administrator Docker Desktop ใช้ shared engine/VM และมี kernel/daemon risk; หากต้องรันโค้ด hostile ต้องแยก disposable VM/เครื่องและออกแบบใหม่ ซึ่งอยู่นอก MVP

## R1 public feedback policy

Broker observations are internal. API job/history/export/stream projections must apply test visibility before returning output. Public tests/run show bounded raw learner output; hidden-test execution returns sanitized summaries without raw stdout/stderr or input/expected values. A learner echoing hidden input must not cause feedback leakage. SEC-R1-01 is a planned regression gate before submit-tests is enabled, not an executed test in Phase00.
