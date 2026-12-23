# SQL Server practice environment

สถานะ **design only** Phase 00 ไม่สร้าง/เริ่ม container ไม่ตรวจ connection และไม่ดาวน์โหลด image Source: Final Environment Context, Master Prompt §5, §10–11

## Optional Compose profile

| Item | Proposed value |
| --- | --- |
| Project / profile | `devacademy` / `sql-lab` |
| Image | existing local `mcr.microsoft.com/mssql/server:2022-latest` pinned by repository digest |
| Digest expected | `sha256:aa8b3d8c1fcfbc2613c30c9f47df4cdb83cca7d1af3793809be23d9268dc8aff` |
| User-reported image ID | `99b1966006c4`; verify full ID/digest locally before approved start |
| Edition | Developer, development/learning only; EULA acceptance explicit during setup |
| Port | `127.0.0.1:14333` → container TCP 1433; fail on conflict, no fallback to all interfaces |
| Network / volume | `devacademy-sql-lab` isolated network, `devacademy-sql-data` dedicated persistent volume |
| Credentials | separate admin/reset vs per-database readonly/mutation/DDL users; generated local secrets only |
| Resources | starting budget 2 vCPU / 3 GiB hard cap; tune after health/workload measurement and host headroom |

Profile services start only when deliberately selected. Compose profile behavior is documented by [Docker profiles](https://docs.docker.com/compose/how-tos/profiles/) Existing unrelated containers/volumes/images remain untouched; reset targets one verified DevAcademy database, never a broad Docker cleanup or volume delete

SQL Server images require Linux x86-64; Microsoft does not support emulation/translation environments according to [deployment guidance](https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-docker-container-deployment?view=sql-server-ver17) Windows Docker Linux engine is the initial lab target and still requires functional test Apple Silicon uses labeled non-execution exercises unless an authorized supported SQL environment is available

## Principals and lifecycle

Setup/reset tool uses dedicated admin capability outside learner query service; credentials exist only in OS-protected local secret storage and are never returned to browser, copied into job image, logged or reused for SQLite

1. Admin seeds `DA_Practice_<server-generated-session-id>` from versioned synthetic dataset manifest; verifies exact prefix, ownership record, active session and database ID before destructive reset
2. `DA_Read_<id>` gets CONNECT + SELECT on explicit exercise schema/tables/views only; no server roles, no impersonation, no cross-database users
3. `DA_Mutate_<id>` additionally gets INSERT/UPDATE/DELETE only on specified disposable tables No `db_owner`, `sysadmin`, `CONTROL SERVER`, `CREATE ANY DATABASE` or global database role
4. Advanced schema exercises use a **separate disposable DB** and schema-scoped DDL rights (`CREATE TABLE` plus `ALTER` on lab schema only); stored procedure/trigger rights are granted only for that lab No normal learner principal can drop database
5. Reset is a distinct privileged operation requiring UI confirmation and an opaque lab-session ID Admin selects database from server-owned mapping; browser cannot supply identifiers/connection strings/scripts

Disable/unavailable capabilities include `xp_cmdshell`, external scripts, linked servers, CLR enablement, database trust (`TRUSTWORTHY` stays OFF), server-level config, filesystem/backup to arbitrary paths and cross-database ownership chaining These are server policy plus least privilege; SQL keyword filtering alone is not a security boundary Parameterize the app's own administrative metadata queries Learner SQL is intentionally executable T-SQL under restricted principal, not concatenated into admin statements

Readonly exercise mode is enforced by principal rights; do not rely on rejecting the word DELETE Mutation exercises cannot touch app data because app SQLite is neither attached nor mounted DDL/security-administration topics unsupported under restricted mode are code-reading/simulation with clear labels; any admin demo runs fixed reviewed script through explicit setup operation

## Query contract / limits

`POST /api/v1/sql/sessions/{id}/queries` รับ query text + client request ID สำหรับ exploration หรือรับ parent exerciseAttemptId + draftVersion + If-Match สำหรับ challenge โดย server โหลด query snapshot ที่บันทึกไว้เอง ไม่รับ query text อีกชุดที่ขัดกับ draft จากนั้น resolve dataset/database/principal/mode; ไม่มี host/server/database/user/password จาก client สร้าง durable SqlAttempt และตอบ 202 sqlAttemptId; `GET /api/v1/sql/attempts/{id}` ส่ง owner-scoped status, actual/simulated mode และ bounded results Starting caps: UTF-8 query 64 KiB, 5-second command timeout, 1,000 rows across all result sets, 1 MiB encoded results, one active query per session; advanced transaction labs may use an explicit 30-second reviewed policy

Use streaming reader and count bytes/rows across multiple result sets; cancel command on limit, report truncation clearly `SET LOCK_TIMEOUT` fixed per lab, connection timeout bounded, pooled connection reset/rollback after query Apply SQL Server workload/memory controls only after compatibility testing; command timeout and connection close do **not** prove immediate server CPU/memory reclamation. If cancellation cannot be verified, suspend session and let privileged app-owned controller resolve its known SQL session ID safely

Transaction/deadlock labs need two independently owned connections in the same disposable session, short lease TTL and explicit rollback/cancel Reaper handles abandoned transactions before returning connection to pool; failure disables transaction capability Unbounded queries can still affect lab instance/shared Docker VM, hence run only trusted self-written/synthetic exercises

Execution plan support is capability-gated: `SHOWPLAN` granted only on disposable DB for approved index labs; return actual plan only if supported and bounded Otherwise label plan unavailable or simulated; never fabricate SQL Server timings, isolation or execution plans

## Scored SQL challenge flow

1. ผู้เรียนเริ่ม challenge บน deterministic disposable dataset ที่ระบุ version; แสดงขอบเขต initialization/reset และยืนยันก่อนแทนข้อมูลเดิม Admin setup สร้าง/seed เฉพาะ attempt-owned DB ตาม known mapping ไม่ส่ง admin credential ไป query service
2. Parent `ExerciseAttempt` เก็บ versioned SQL draft; Practice query pin immutable object/version/hash ไป `SqlAttempt(Purpose=Practice)` การแก้ draft ต่อไม่ทำให้ผลเก่าเป็นของ source ใหม่
3. Submit endpoint ตรวจ If-Match และพร้อม provision Grade lab session ที่มี DB ใหม่ซึ่งผูก parent attempt และ seed baseline เดิม โดยอยู่ในขอบเขต setup ที่ผู้เรียนยืนยันเมื่อเริ่ม challenge ไม่ใช้ mutable practice DB ที่อาจถูกแก้ไปแล้วและไม่ reset ข้อมูล exploration เดิม จากนั้น freeze parent snapshot พร้อม `ExecutionProvenance=sql-lab`; dispatch `SqlAttempt(Purpose=Grade, ExecutionMode=RealSqlServer)` ไป SQL connector แทน code runner หาก SQL/provisioning unavailable ให้ 503 ก่อน freeze และคง draft
4. รัน learner SQL ภายใต้ restricted principal บน known seeded dataset จากนั้น trusted verifier ที่มี read-only สิทธิ์ใน practice DB เดียวกันเท่านั้นตรวจผล/สถานะด้วย fixed reviewed test definitions ไม่มี browser-supplied verifier SQL และไม่ใช้ reset-admin principal เพื่อ grading
5. บันทึก `SqlTestResult` ต่อ `SqlAttempt + TestDefinition` จาก observation จริง; comparator ระบุ column types, NULL semantics, ordered rows หรือ unordered multiset ที่รักษา duplicates ไม่เปรียบเทียบเวลา/plan แบบตายตัว ผล hidden ส่งเพียง bounded feedback ไม่ส่ง expected queries/answers
6. Aggregate ครบ required tests ของ exact source/revision/dataset แล้วบันทึก score และ mastery evidence ผ่าน **parent ExerciseAttempt** พร้อม assistance/mode policy การเลือก test evaluator ต้องเป็น `sql-lab`; ไม่สร้าง broker ExecutionJob ให้ SQL Exploration/Practice ไม่ยกระดับ proficiency

หาก command ขาดการยืนยันว่าจบ/rollback แล้ว ให้ Interrupted และระงับ session; ไม่ retry mutation อัตโนมัติจนรู้สถานะ ไม่รวม passing tests จาก SQL source คนละ version/run ข้อสอบ subjective SQL optimization/explanation ใช้ rubric review เพิ่ม ไม่อนุมานว่าถูกเพราะ query ไม่ error

Simulation ใช้ `ExecutionMode=Simulation` และ parent provenance `paper`; เก็บ predicted answer หรือ self-review แยก ไม่มี actual `SqlTestResult` และไม่มี real-SQL Grade success แม้หน้าจอจำลองแสดงผลครบ ต้อง retake บน SQL Server จริงจึงผ่าน execution criterion

## Fallback / acceptance

SQL lab unavailable: preserve query draft, show reason and permit schema inspection, answer prediction, T-SQL code-reading and export to VS Code UI must display **Simulation / not executed on SQL Server** Simulated result cannot satisfy criterion requiring real T-SQL execution; task stays pending for later retake

Planned tests `SQL-001` connect only loopback/known DB; `SQL-002` SELECT user cannot mutate; `SQL-003` mutation user cannot reach other DB/host ops; `SQL-004` reset requires confirmation+ownership and restores deterministic dataset; `SQL-005` timeout/row/byte caps across result sets; `SQL-006` orphan transaction cleanup; `SQL-007` two-connection transaction/deadlock experiment reproducible; `SQL-008` fallback clearly labeled; `SQL-009` query cancellation and resource recovery; `SQL-010` scored challenge requires owned parent/same revision/snapshot; `SQL-011` actual SqlTestResult feeds parent mastery without broker job; `SQL-012` simulation/exploration/stale source cannot pass real-SQL criterion; `SQL-013` mutation with unknown completion is not auto-replayed. All Not run in Phase 00
