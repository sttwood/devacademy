# Learning Experience Design

สถานะ: Phase 00 design specification; wireframes เป็นภาพ blueprint ไม่ใช่หน้าแอปหรือ interactive prototype ไม่มี demo progress ที่อ้างเป็นผลเรียนจริง

## Product frame

งานหลักของผู้เรียนคือ **เข้าใจโจทย์ → ลงมือ → เห็นผลจริง → investigate → อธิบาย → เก็บ evidence → ทบทวน** UI จึงนำด้วย “ฝึกต่อ” และ feedback มากกว่าเปอร์เซ็นต์อ่านจบ Dashboard แยก lesson completion, practical ability, debugging, independence และ retention ให้เห็นว่าทักษะใดมีหลักฐานแล้ว

ภาษาอธิบายไทย, English technical terms/code; branding DevAcademy ของผู้เรียนเอง ไม่ใช้โลโก้หรืออ้าง official Delta training ทั้ง course readiness และ career readiness แสดงเป็น personal preparation indicators

## Information architecture / route contracts

| Section / route | Meaningful actions และ data | Specific states / acceptance |
|---|---|---|
| Learning Dashboard `/` | Today's lesson/current module, schedule, attempts, knowledge gaps, due reviews, portfolio, continue action ไป last saved attempt | first use→Day00 CTA; ไม่มี evidence แสดง“ยังไม่มีข้อมูล”; mastery ไม่เพิ่มจาก page view; updated from persisted data หลัง restart |
| Interactive Roadmap `/roadmap` | 90day/week/list/skill graph, dependency/lock explanation, time estimates, optional paths, edit available hours→preview dates→save | locked node เปิด prerequisite/equivalent challenge ได้; calendar ไม่ปลด lock; schedule change ไม่ลบ attempt; list alternative แทน graph |
| Lesson Workspace `/lessons/:id` | lesson navigation, theory/examples, resizable editor/instructions/results, hints, notes/bookmark, completion checklist | draft saved status+version; dirty navigation warning; unavailable runner แสดง export/VSCode; read-complete แยก mastery |
| Coding Lab `/labs/code/:exerciseId` | language choices ตาม capability, starter/public tests, run/run-tests/submit, bounded output, compilation/runtime errors, history, reset/export/VSCode | queued/running/cancelling/finished/outdated; run ไม่ submit อัตโนมัติ; hidden bodies ไม่ส่ง browser; reset ยืนยันและเก็บ submission history |
| Debugging Lab `/labs/debug/:exerciseId` | broken code, reproduction, expected/actual, logs/stack trace/failed tests, root-cause form, patch+regression evidence | checklist ไม่ผ่านจากการติ๊กอย่างเดียว; require reproduction evidence; error output ไม่ตีความเป็น HTML; rubric pending เมื่อ explanation ยังไม่ review |
| SQL Playground `/labs/sql/:datasetId` | schema/table explorer, T-SQL editor, bounded result/grid, duration/rowcount, query history/challenge, transaction/index comparison, plan เมื่อรองรับ, reset | header `Real SQL Server` / `Simulation` / `Unavailable`; no actual server ไม่ fabricate rows; reset ระบุ disposable DB ชื่อและ confirm; permission error ชัดเจน |
| Backend/API Lab `/labs/api/:workshopId` | request builder method/allowlisted target/headers/body, response/status/duration/history, auth/validation workshop | target เป็น registered local workshop; redact tokens; timeout/cancel; unreachable service มี VS Code setup instructions |
| System Design Lab `/labs/design/:challengeId` | ERD/flowchart/sequence/architecture, Mermaid source, React Flow relationship editor, trade-off notes+ADR, save/export | syntax error ระบุตำแหน่งและเก็บ source; keyboard list editor alternative; source/graph round trip เฉพาะ supported subset พร้อม conversion limits; subjective ใช้ manual review |
| Workshop Center `/workshops` | business requirement/stories/tickets, existing code, reproduce/implement/test/explain, review/testing/delivery checklists | prerequisites+workspace export; malformed pack ปฏิเสธ; submitted artifact links+rubric; ผู้เรียนเขียน core business logic |
| Assessment Center `/assessments` | Day 00/module/coding/SQL/debug/timed/no-hint sessions, results domains/gaps, retake variant | capability/time policy preflight; explicit start; autosave/resume; infrastructure failure = not-observed; retake เก็บ history เดิม |
| Interview Simulator `/interviews` | technical/live/SQL/design/English/behavioral, question bank, text answer, self-review rubric/history | ไม่ต้องใช้ mic/cloud AI; optional timer; submit text+evidence; ไม่ตัดสินถูกจาก keyword; label personal readiness |
| Knowledge Center `/knowledge` | notes/snippets/bookmarks/flashcards, spaced review, mistake journal/gaps/references, local curriculum search | empty→create from lesson; review ratings ปรับ next date; safe Markdown; search filters/chips+clear; queries อยู่ local |
| Portfolio Tracker `/portfolio` | 20 FactoryPulse milestones, requirements/architecture/DB/features/security/tests/docs/demo checklists | prerequisite/evidence/manual review; checkboxes อย่างเดียวไม่ผ่าน readiness; external repo อยู่ผู้เรียนควบคุม; ไม่ implement MES อัตโนมัติ |
| Settings `/settings` | theme/language/hours/targets, local workspace, runner/SQL status, backup/restore/import/export/reset | ไม่ install/start container อัตโนมัติ; reset progress ต้อง confirm และเสนอ backup; restore preflight/schema/version+confirm; controls ตรงกับ implemented capabilities |

ทุก route มี loading/empty/error/success/disabled/confirmation/keyboard behavior ร่วมกันตามด้านล่าง เริ่มปล่อยเฉพาะ section ที่ functional แล้ว; route ที่ยังไม่ implemented อยู่ใน development plan ตัวเลือก unsupported ซ่อนหรือแสดง disabled พร้อมเหตุผลและ fallback ที่ใช้งานได้จริง

## Navigation

Desktop persistent sidebar กว้าง 240px: Learn (Dashboard/Roadmap/Lessons), Practice (Code/Debug/SQL/API/Design/Workshops/Assessments), Grow (Knowledge/Interview/Portfolio), Settings; current route มี text+aria-current Top bar มี breadcrumb, local search, command palette (`Ctrl/Cmd+K`) และ status ข้อมูล Docker/environment แสดงเมื่อช่วยตัดสินใจเรื่อง capability ของ lab

Global search ค้น lesson/exercise/note/reference ตาม type, ไม่ส่ง hidden solution/test text; command palette รองรับ navigate/resume/save/export ตาม context ทุก keyboard shortcut มี visible equivalent, remap/disable ได้ และไม่ override browser/OS shortcut โดยไม่จำเป็น

Mobile <768px เปลี่ยน sidebar เป็น drawer ที่ return focus กลับ button; overview/notes/review/assessment ใช้ single column ขณะ coding ใช้ tabs Instructions/Editor/Results แทนสาม panels พร้อม notice ว่าหน้าจอ desktop เหมาะกว่า การอ่าน/notes/export ยังใช้ได้ Tablet 768–1199px สอง panels, Desktop ≥1200px สาม panels; breakpoints เป็น design proposal ต้องทดสอบจริงและไม่ใช้ user-agent detection

## Primary journeys

1. **First session:** ตรวจ local capabilities → Day 00 preflight → ทำ tasks → save baseline → ดู gap breakdown → ปรับแผน 10h → Day 01 attempt → real feedback หรือ VS Code fallback ที่ติด label → reflection → persisted next action.
2. **Daily independent practice:** due item → prerequisites → write → run public tests → debug → submit รับ hidden summary → อธิบายและ review → mastery evidence → delayed retake การ reveal hint/solution บันทึก assistance; เปิด solution ก่อน attempt ได้เฉพาะ explicit request พร้อม label ว่าเป็น guided evidence.
3. **Debugging:** ticket → reproduce failing test → root cause → minimal patch → regression → explanation review → equivalent retake การอ่านครบไม่แทนหลักฐานการแก้ bug.
4. **SQL:** ตรวจ real database capability → เลือก read-only/mutation dataset → query → bounded results/errors → save attempt → confirm reset disposable DB → verify seed หาก SQL unavailable ให้เลือก concept simulation/code-reading พร้อม label.
5. **Resume:** restart → load last saved draft/attempt → reconcile queued/running/interrupted state → resume/export; ถ้า save ล้มเหลวคง dirty buffer พร้อม copy/export และแจ้งว่า “ยังไม่บันทึก”.
6. **Backup/restore:** settings → consistent backup → manifest → read-only restore preflight → compatibility report → explicit replace confirmation → pre-restore backup → restore → restart/verify counts; cancel ก่อน replace ไม่เปลี่ยน data.

Mermaid sources: [sitemap](../../assets/flows/sitemap.mmd), [learning flow](../../assets/flows/learning-workflow.mmd), [first-session journey](../../assets/journeys/first-session.mmd), [SQL fallback flow](../../assets/flows/sql-workflow.mmd)

## Workspace interaction contract

Editor changes autosave แบบ debounced ให้ API เก็บ draft พร้อม revision/optimistic concurrency; `Saved` แสดงเมื่อ ack แล้วเท่านั้น stale version ต้องแสดง conflict พร้อม copy/export ไม่ทับข้อมูลเงียบ `Run` ส่ง snapshot และ execution request ID Output ติด source version เพื่อเตือนเมื่อ editor เปลี่ยนหลัง run `Submit` finalize persisted draft เป็น immutable submitted attempt; double click ใช้ idempotency key ผลลัพธ์แยก compile/runtime/test/infrastructure error, cancellation, timeout และ output truncated; “ผ่าน” แสดงเมื่อ trusted test results ยืนยัน ไม่ parse learner stdout เป็น test protocol

Panel resize ใช้ pointer และ keyboard separator, persist layout เป็น preferences เท่านั้น; collapse/expand ต้องคืน focus ถูกต้อง Monaco มี documented escape command สำหรับออกจาก Tab capture และ textarea fallback; diagnostics มี click→line และ text list ไม่ใช้สีอย่างเดียว Terminal output เป็น bounded read-only text พร้อม copy; ไม่มี shell terminal ใน main API

Hint ระดับ 1 ชี้ mental model, ระดับ 2 ชี้กรณีขอบ, ระดับ 3 ชี้ approach; button แสดงว่าจะบันทึก assistance Solution ต้อง explicit confirmation และ disabled ใน examination Completion panel แสดงสิ่งที่ยังขาด เช่น “tests passed, explanation pending” แยกจาก full mastery

## Shared states / feedback

| State | Design / required check |
|---|---|
| Loading | skeleton ไม่ใส่ fake percent; aria-busy; delayed job มี elapsed/cancel ที่ทำงานจริง |
| Empty | บอกเหตุผลและ action เดียวที่เหมาะ เช่น Day 00/สร้าง note; ไม่ seed personal progress ปลอม |
| Error | สาเหตุภาษาไทย+retry/fallback, preserve input, correlation ID; ไม่เปิด stack trace/secrets; validation focus ไป field |
| Success | inline acknowledgement+timestamp/version; aria-live polite; feedback ไม่หายเร็วจนอ่านไม่ทัน |
| Disabled | visible reason+capability preflight; offline/unavailable แสดงตามจริง |
| Confirmation | reset/restore/destructive action บอกขอบเขตและชื่อ data; cancel default; focus lock/escape/return focus |
| Interrupted | restart recovery แสดง last persisted state; rerun เป็น attempt ใหม่ไม่ปลอมผล run เดิม |
| Demo | seeded example แสดง Demo/Synthetic ทุกพื้นที่ที่อาจสับสนและไม่รวมกับ personal mastery |

ไม่สร้าง chart ถ้าไม่มี measurements ข้อมูลน้อยใช้ table พร้อม counts/denominator/last updated เมื่อมี retention history จึงแสดง ECharts ที่ lazy-load และมี text/table alternative

## Visual specification

ใช้ system fonts เพื่อ offline: Thai `Tahoma, Leelawadee UI, sans-serif`, body 16px/line-height 1.7, headings 24/32px, monospace 14px/1.6 ใน editor; optional self-hosted font หลังตรวจ license และมี fallback ไม่โหลด CDN เลี่ยง Thai font weight บาง Body max-width 72ch; desktop card padding 24px; spacing 4/8/12/16/24/32; radius 8px; minimal shadow; dense table rows 44px พร้อม compact desktop option

| Token role | Light | Dark | Intended foreground/background ratio ที่คำนวณจริง |
|---|---|---|---|
| Main text / surface | `#0F172A / #FFFFFF` | `#E5EDF7 / #111B2C` | 17.85 / 14.62 |
| Secondary text / surface | `#475569 / #FFFFFF` | `#AAB8CC / #111B2C` | 7.58 / 8.58 |
| Primary button text / fill | `#FFFFFF / #1D4ED8` | `#0B1220 / #93C5FD` | 6.70 / 10.38 |
| Error text / surface | `#B91C1C / #FFFFFF` | `#FCA5A5 / #111B2C` | 6.47 / 9.09 |
| Success text / surface | `#166534 / #FFFFFF` | `#86EFAC / #111B2C` | 7.13 / 12.29 |

คำนวณด้วย sRGB relative luminance formula บนค่า hex ใน Phase 00 เป็น token check เท่านั้น ยังไม่ได้ทดสอบ contrast ทุก rendered state เป้าหมาย WCAG 2.2 AA: normal text ≥4.5:1 และ large text ≥3:1 ตาม [W3C contrast guidance](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html); interactive/non-text boundaries ตรวจ ≥3:1 ใน implementation ใช้ focus ring ชัดเจนและไม่ถูก sticky bar บัง

Default touch/primary controls 44×44 CSS px; compact desktop controls อย่างน้อย 24×24px หรือมี spacing/alternative ตาม [W3C target-size guidance](https://www.w3.org/WAI/WCAG22/Understanding/target-size-minimum.html) ภาพ wireframe ไม่พิสูจน์ accessibility ครบ ต้องทดสอบ keyboard/screen reader, 200% zoom, reduced motion, contrast ทุก state, mobile 320px wide และ Thai wrapping

Color ไม่เป็นตัวสื่อเดียว: state มี icon+text, charts มี label/pattern, lock มี reason; motion optional/reduced-motion, visualizer มี step mode แทน autoplay Enter activate buttons, Escape close dialogs, Tab order ตรง DOM, มี skip link, landmarks และ screen-reader announcements ที่ต้องทดสอบจริง

## Visualizers — teaching interaction inventory

ทุก visualizer มี adjustable input, reset, state inspection, operation explanation; ถ้าเป็น algorithm/time flow มี play/pause/step forward/back/speed แบบ deterministic snapshot ไม่ใช้ animation แทน explanation Static concept ที่ไม่มี time flow ใช้ before/after+controls พร้อม not-applicable rationale

| ID | Concept | Input / interaction / observable insight |
|---|---|---|
| V01 | Stack and heap | เปลี่ยน locals/object references → inspect frame/object graph; อธิบาย JIT caveat ไม่สรุป value type = stack เสมอ |
| V02 | Value vs reference | copy value/reference แล้ว mutate → เห็น distinct values/shared object; เปรียบเทียบ immutable case |
| V03 | Array operations | insert/remove/read index → step moved cells + operation counts |
| V04 | Stack and queue | push/pop/enqueue/dequeue → inspect order + empty error |
| V05 | Hash map | ปรับ key/hash bucket/collision → trace collision resolution ไม่รับประกัน O(1) ทุกกรณี |
| V06 | Binary search | sorted input/target → low/mid/high + comparisons; แจ้ง sorted-input assumption |
| V07 | Sorting | input/algorithm → step comparisons/swaps/array state; เปรียบเทียบ stable ordering |
| V08 | Recursion call stack | small n/base case → push/pop frames + return value; depth limit |
| V09 | Big O | input size → measured operation count เทียบ model; ไม่แสดง predicted wall-clock เป็น benchmark |
| V10 | OOP relationships | compose/inherit/use interface → inspect dependencies และ invalid relationships |
| V11 | Dependency injection | transient/scoped/singleton → new request แสดง instance identity และ lifetime capture warning |
| V12 | Async/await | delay/cancel → step continuation/task state; อธิบายว่า async ไม่จำเป็นต้องสร้าง thread ใหม่ |
| V13 | JavaScript event loop | sync/promise/timer queue → step tasks/microtasks และ output order |
| V14 | HTTP lifecycle | valid/invalid request → routing/validation/use case/response path + status |
| V15 | Authentication/authorization | identity/object owner/role → allowed/denied steps พร้อมเหตุผล |
| V16 | SQL JOIN | left/right rows + join type → highlight matched/unmatched rows และ cardinality |
| V17 | Normalization | duplicate attributes → dependency/decomposition + update anomalies |
| V18 | Transactions | writes/failure → step begin/commit/rollback และ visible data |
| V19 | Isolation levels | scheduled reads/writes ของสอง sessions → anomaly trace; label Simulation สำหรับ modeled behavior |
| V20 | Deadlocks | resource acquisition order → wait graph/cycle + victim discussion; actual SQL lab แยกต่างหาก |
| V21 | Index lookup | small index/key → inspect tree path เทียบ row scan + logical operation counts |
| V22 | React rendering | state/props/key changes → render/commit trace และ identity; ระบุ framework-version caveat |
| V23 | MQTT pub/sub | topic/QoS/duplicate/order → route messages ไป subscribers และเห็น deduplication effect |
| V24 | OEE | planned/run/cycle/total/good → component formulas + units + zero/error state |
| V25 | Manufacturing flow | route/lot/inspection event → trace SMT/AOI/ICT/FCT และ inventory changes |

ให้ V02/V03/V06 มากับ early lessons ก่อน; SQL/industrial visualizers ตาม content readiness ไม่สร้าง placeholder ให้ดูเหมือน functional page การ verify ต้องมี expected state ทุก step, forward/back/reset consistency, input validation, pause/stable clock และ accessible text state

## Wireframe assets / scope

- [Dashboard SVG](../../assets/wireframes/dashboard.svg): desktop information hierarchy ที่นำด้วย evidence.
- [Lesson workspace SVG](../../assets/wireframes/lesson-workspace.svg): instructions/editor/results + capability fallback.
- [Mobile SVG](../../assets/wireframes/mobile-learning.svg): resume/review และ tabbed workspace.

ไฟล์ SVG เป็น standalone vector blueprints พร้อม title/desc และ label ว่า Phase 00 ไม่ได้ render จากแอปจริง Mermaid เป็น source สำหรับ flows ยังไม่มี interactive prototype หรือ product functionality

## UX acceptance tests planned

First session/attempt/restart persistence/SQL reset/export/backup restore ต้องมี Playwright critical paths; React Testing Library ตรวจ states/focus/reveal policy และ manual accessibility review สำหรับ Monaco/diagrams; Vitest ตรวจ schedule/mastery display จาก domain results โดยไม่ทำ business rules ซ้ำใน UI เมื่อ runner disabled ต้องมี export fallback ที่ทำงานจริง และ released navigation ต้องไม่มี controls ที่ใช้งานไม่ได้

R1 correction: generic learning flow dispatches objective grading natively, subjective answers to rubric review, SQL to its own lifecycle and code only to validated runner/explicit VS Code fallback. SQL flow persists query/parent snapshot before execution and uses fresh seeded Grade state; Explore/Practice cannot grant actual Grade credit. Every one of46scenarios is routed in the planning-only workshop coverage index; it is not executable content.
