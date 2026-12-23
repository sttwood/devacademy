# API and local service boundaries

สถานะ design contracts ไม่ใช่ implemented OpenAPI Source: Master Prompt §4, §8, §10–12, §19

## Local browser session

Initial single-user design ไม่ต้อง account/cloud login แต่ไม่ใช้ unauthenticated localhost mutations Launcher แสดง one-time local pairing code อายุ 5 นาทีให้ผู้ใช้ป้อนบนหน้าเริ่มต้น; code ไม่อยู่ใน URL/log/history และไม่เก็บใน frontend build Rate-limit pairing และ consume ครั้งเดียว จากนั้น issue random opaque session ผ่าน HttpOnly + SameSite=Strict cookie, idle timeout 30 นาที/absolute 8 ชั่วโมง Server-side state เก็บใน protected process/local storage; rotate เมื่อ restart ห้ามใช้ static secret ที่ commit

HTTP loopback เป็น initial design สำหรับ trusted local OS account; ไม่มี transport confidentiality ต่อ local privileged processes ใช้ `Secure` cookie เมื่อเปิด local HTTPS ที่กำหนดไว้ ไม่มีการอ้างว่า `Secure` บน HTTP จะป้องกันได้ หากมีคนอื่นใช้ OS account เดียวกันหรือ shared/LAN access ต้องออกแบบ local password/Identity + HTTPS เพิ่มและขอ approval ก่อนเปลี่ยน auth configuration

Web/API bind `127.0.0.1` เท่านั้น; exact canonical Host + allowed Origin ตรวจที่ Next proxy และ ASP.NET middleware, reject DNS rebinding host aliases ทุก write ใช้ anti-CSRF token ที่ผูก session และ JSON content type; no permissive CORS Browser ไม่เห็น broker token/SQL secrets Next proxy เขียน upstream Host เป็น fixed API authority และยอมรับ forwarded headers เฉพาะ local known proxy ไม่มี arbitrary proxy destination

`localhost` alias/IPv6 ไม่ enable โดยปริยาย ถ้าต้องใช้ต้องเพิ่ม explicit binding/allowlist พร้อม test Direct API ที่ไม่มี valid session ไม่อ่าน/แก้ learner objects ทุก object lookup derive learner owner จาก session ไม่เชื่อ profile ID ใน JSON

## Public API `/api/v1`

| Area / endpoint | Input / output และ policy |
| --- | --- |
| `POST /session/pair`, `DELETE /session` | one-time code → session; revoke logout; pairing error generic |
| `GET /health/live`, `/health/ready`, `/capabilities` | liveness minimal unauth; ready/capabilities session-only sanitized states/reasons, no connection strings |
| `GET /curricula`, `/curricula/{version}/roadmap` | published revision projection, prerequisite graph; no draft/hidden source |
| `GET /lessons/{revision}`, `/exercises/{revision}` | safe Markdown/public test projection, mode rules; solutions/hidden tests excluded |
| `POST /attempts` | exerciseRevisionId, mode, finite initial source/answer payload, clientRequestId → persisted Draft attempt ID + draftVersion + ETag; 201 or idempotent replay |
| `GET /attempts/{id}/draft`, `PATCH /attempts/{id}/draft` | owned draft load/autosave; PATCH ต้อง If-Match ETag และ bounded sourceFiles; atomic version increment; stale token → 412 ไม่ทับการแก้ในอีก tab |
| `POST /attempts/{id}/runs` | action finite enum + draftVersion, If-Match; transaction pin immutable source object/version/hash; capability/policy resolve server-side → 202 job ID |
| `GET /jobs/{id}`, `POST /jobs/{id}/cancel` | owner-scoped bounded output/state; cancel idempotent |
| `POST /attempts/{id}/submit` | If-Match + current draftVersion; freeze immutable submitted source/version/hash; dispatch by executor kind → 202 execution job / SQL attempt / manual-review pending; cannot client-set pass/mastery |
| `POST /attempts/{id}/hints`, `POST /exercises/{revision}/solution-reveals` | level, attempt/session context, explicit early-reveal reason; หากยังไม่มี attempt สร้าง persisted Guided Draft ก่อน reveal + audit event; block reveal ของ canonical exercise/equivalent content ที่อยู่ใน active examination |
| `GET /progress`, `/skills`, `/reviews` | persisted completion and separate mastery/evidence; timestamps/curriculum version |
| `PUT /notes/{id}`, `POST /bookmarks`, `PUT /schedule` | validated schema, ownership, version token; no arbitrary filename/path |
| `POST /assessments/{revision}/sessions`, `/sessions/{id}/answers`, `/sessions/{id}/submit` | server deadlines, pinned rules, no hints/reveal in active examination; subjective work rubric/self-review |
| `POST /sql/sessions`, `/sql/sessions/{id}/queries`, `/sql/sessions/{id}/reset` | known dataset/version; exploration รับ query text; challenge รับ owned parent attemptId + draftVersion/If-Match แล้ว pin stored query; 202 sqlAttemptId; confirmed reset token; no connection strings/admin credentials |
| `GET /sql/attempts/{id}` | owned SqlAttempt status/sourceVersion/hash/executionMode/provenance + bounded actual results/test feedback; exploration ไม่มี mastery; simulation ไม่มี real SqlTestResult |
| `POST /api-lab/requests` | known target ID + relative route + method/body; bounded result, server allowlist and redirects disabled |
| `POST /design-artifacts`, `/interviews`, `/portfolio/{id}/evidence` | versioned Mermaid/React Flow/text/rubric payloads; schemas and ownership |
| `GET /search` | local published content/owned notes, query length bounded, cursor pagination |
| `POST /operations/exports`, `/operations/backups`, `/operations/restores/preview`, `/operations/restores/confirm` | opaque destination/snapshot IDs from approved roots, maintenance/confirmation; future operations capability-gated |
| `POST /operations/progress-reset/preview`, `/operations/progress-reset/confirm` | exact selected scope and one-time confirmation token; safety backup before mutation |

List responses `{ items, nextCursor }`, default 20 max 100; query/search/body caps server-side; large histories use cursor sorted tuple API docs specify every request/response DTO and validation in Phase 01+ rather than serializing EF entities `409` on concurrency conflict via version/ETag and on stale revision/mode state

## Error / status contract

ASP.NET ProblemDetails fields `type`, `title`, `status`, `code`, `traceId`, optional field errors Server logs contain correlation ID/event codes/duration/outcome, never source, answers, queries, tokens, personal note bodies or connection strings by default

| Status | Meaning |
| --- | --- |
| 400 / 413 / 415 | schema / size / media type invalid |
| 401 / 403 | missing session / authenticated policy or CSRF violation |
| 404 | unknown or unowned object, no owner enumeration |
| 409 | stale revision/concurrent update/invalid state transition |
| 412 / 428 | stale draft If-Match / required draft precondition missing |
| 422 | valid syntax but exercise/domain rule invalid |
| 429 | local queue/session/rate limit; retry hint bounded |
| 503 | capability unavailable/maintenance; preserve learner source |
| 500 | sanitized infrastructure failure; no fake grade |

Compilation failure is a successfully completed job with `CompileError`, not HTTP 500; learner error and infrastructure failure stay distinct Exports are streamed attachments with safe server-generated filenames; no `file://` or arbitrary URL navigation from content

## Draft, run, submission and reveal provenance

แก้ draft source ผ่าน versioned autosave เท่านั้น `GET` ส่ง strong ETag ที่ผูก attempt ID/draft version; PATCH/run/submit ตรวจ `If-Match` แบบ atomic และตอบ `412 Precondition Failed` เมื่อเก่า หรือ 428 เมื่อไม่มี precondition ส่วน `409` ใช้เมื่อ state/mode/revision ไม่ถูกต้อง เช่น แก้ attempt ที่ submit แล้ว การ retry PATCH ใช้ client request ID เพื่อคืน saved version เดิม ไม่เพิ่ม version ซ้ำ

Autosave finalize immutable `StoredObject` ใหม่ก่อนสลับ draft source pointer และเพิ่ม `DraftVersion` ใน transaction เมื่อสั่ง Run จะ pin `SourceObjectId`, `SourceVersion`, `SourceDigest`, exercise/test revision และ policy/image version แยกจากการแก้ครั้งต่อไป `GET /jobs/{id}` ส่ง identifiers เหล่านี้พร้อม `executionProvenance=isolated-runner`; attempt/submission responses แยก `isolated-runner`, `sql-lab`, `manual-vscode` หรือ `paper` SQL ใช้ SqlAttempt/SqlTestResult โดยเฉพาะ ส่วน manual/paper ไม่สร้าง execution job ปลอม UI ติดป้ายผลของ draft เก่าและไม่นำมาเป็นหลักฐานของ source ปัจจุบัน

Submit freeze source pointer/version/hash ปัจจุบันก่อน grading ใช้ผลที่ตรง snapshot/revision/test set เท่านั้น ไม่รวม passing tests จาก source คนละ version ถ้า isolated submit capability ใช้ไม่ได้ ให้ตอบ 503 ก่อน freeze เพื่อคง draft ที่แก้ได้และให้ผู้เรียนเลือก fallback เอง การ submit แบบ VS Code หรือ paper บันทึก self-reported evidence/rubric review ไม่อ้างว่าเป็น trusted isolated run หรือ proficiency อัตโนมัติ Submitted source/events แก้ไม่ได้; การทำใหม่เริ่ม Draft attempt ใหม่ที่อ้าง exercise revision เดิม

การขอ solution ก่อนมี attempt ต้องยืนยัน explicit override; server สร้าง Guided Draft พร้อม starter/empty source แล้ว append `SolutionViewed` และคืน solution ใน use case ที่สำเร็จเดียวกัน Reveal endpoint ส่ง persisted attempt ID เสมอ การแก้/รัน guided attempt ต่อไปยังเก็บประวัติ reveal; independent assessment ต้องมี no-hint attempt ใหม่ ไม่เปลี่ยน guided attempt นี้ให้เป็น independent ก่อน reveal ให้ตรวจ active examination ตาม stable `ExerciseId` และ reviewed equivalence รวมกรณีอีก tab; ถ้าซ้อนกันตอบ 409 จน session จบ Local filesystem owner ยังอ่าน source ได้ จึงไม่อ้างว่าเป็น tamper-proof examination security

## Broker protocol — internal only

`GET /internal/v1/capabilities`, `POST /internal/v1/jobs`, `GET /internal/v1/jobs/{id}`, `POST /internal/v1/jobs/{id}/cancel` require per-launch service credential and bounded timeout Authentication key lives in OS-protected local runtime config/process channel, not container env/browser source Jobs carry `contractVersion`, server job/revision IDs, finite `policyId`, pinned sourceVersion/sourceDigest, allowed source files and action; see [runner contract](../architecture/code-runner.md) Broker verifies source digest, rechecks all fields and rejects unknown policy, image/path/args fields Idempotency is job ID, results include actual image digest/policy limits and `cleanupOutcome`

No browser websocket to Docker, no runner shell endpoint, no arbitrary terminal command execution Initial polling avoids permanent unauthenticated stream; future SignalR uses same session/origin policy and bounded output channel

## SQL and API Lab target restrictions

SQL connector is infrastructure adapter resolving opaque lab-session IDs; never accepts DSN/DB names from browser Normal app queries use EF/parameterized commands Learner SQL runs only under mapped restricted principal as an explicit lab feature

Scored SQL request ต้องผูก parent `ExerciseAttempt` ของ owner/revision เดียวกันและ pin query object/version/hash; exploration ปล่อย parent ว่างได้ แต่ไม่เพิ่ม mastery `POST /attempts/{id}/submit` เลือก `sql-lab` executor จาก published definition แล้วสร้าง `SqlAttempt(Purpose=Grade, ExecutionMode=RealSqlServer)` แทน `ExecutionJob` บันทึก actual SQL observations เป็น `SqlTestResult(SqlAttemptId, TestDefinitionId)` เมื่อครบ required tests ของ submitted snapshot และ known dataset จึงสร้าง mastery evidence ผ่าน parent attempt รายละเอียด comparator/privilege/dataset lifecycle ดู [SQL challenge flow](../database/sql-lab.md)

Simulated SQL ต้องใช้ executionMode `Simulation` และ parent provenance `paper`, ไม่มี actual SqlTestResult/real-SQL Grade success ผล simulation ไม่เปลี่ยนเป็น `sql-lab` เพียงเพราะผู้เรียนกด submit หาก capability unavailable ต้องแสดง reason/retake pending ไม่ auto-pass

API Lab permits only finite registered **lab API** targets with fixed loopback port or isolated lab service identity; it cannot target Learning API operations, broker, Docker, SQL management, cloud metadata, arbitrary IP/domain or host services Parse relative paths, reject schemes/userinfo/control characters, forbid credential forwarding and redirects; cap request 64 KiB/response 1 MiB/time 5 s This is a request workshop, not an unrestricted SSRF proxy Auth exercises use synthetic lab identities distinct from DevAcademy session

## Planned contract/security tests

`API-001` field validation and ProblemDetails; `API-002` cursor bounds; `API-003` idempotent retry; `API-004` concurrent note update 409; `API-005` stale/missing draft ETag 412/428; `API-006` edit during run cannot grade newer source; `API-007` submit snapshot/provenance immutable; `API-008` SQL executor dispatch/owner/snapshot and simulated feedback distinct; `SEC-001` Host/Origin/rebinding rejection; `SEC-002` CSRF/same-site pairing/session expiry; `SEC-003` object ownership; `SEC-004` API Lab target/redirect rejection; `SEC-005` internal broker auth/unknown fields; `SEC-006` hidden payload exclusion, persisted early reveal and cross-tab active-exam denial. All planned, not executed

## R1 assessment resume and output visibility contracts

`GET /sessions/{id}` returns owned assessment state, pinned policy, remainingActiveMinutes/deadline, answers and strong ETag. `PATCH /sessions/{id}/answers/{itemId}` autosaves bounded answer/source refs using If-Match and clientRequestId; stale 412, missing precondition 428, wrong owner 404. Submitted/expired sessions reject changes with409. Answer must belong to pinned assessment definition.

`POST /sessions/{id}/pause` and `/resume` are idempotent state transitions with If-Match. Only ActiveBudget policy permits pause; persist consumed active time and new resume anchor atomically, and count interrupted active interval until persisted pause/recovery policy. ContinuousDeadline examination never extends deadline on pause/restart; pause request rejected409. Server-derived time is authoritative; client cannot submit elapsed time. Planned API-R1-01 covers resume after restart, stale autosave, repeated pause, expired deadline and policy violations.

Public `GET /jobs/{id}` projects output by action/test visibility. `run`/public tests may expose bounded learner stdout/stderr. `submit-tests` hidden runs expose only safe test IDs/counts, outcome, sanitized diagnostics and truncation flags; no raw stdout/stderr/input/expected values, including export/stream/history/error paths. Trusted local broker may retain bounded internal artifacts outside public DTO; server scoring remains separate. Planned SEC-R1-01 uses hidden fixtures echoed by learner to prove projection excludes them. This is feedback separation, not tamper-proof assessment against local file owner.
