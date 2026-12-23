# DevAcademy Curriculum Blueprint

สถานะ: Phase 00 / proposed design — ยังไม่ใช่บทเรียน published และยังไม่ได้ทดสอบ exercise จริง

## เวลาและหลักการ

90 วันเป็นกรอบวางแผนที่เลื่อนได้ ไม่ใช่กำหนดปลดล็อกอัตโนมัติ ผู้เรียนทำงาน 08:00–18:00 จึงตั้งค่าเริ่มต้น 10 ชั่วโมง/สัปดาห์: 12 สัปดาห์เต็มและ 6 วันสุดท้ายประมาณ **128.6 ชั่วโมง**; Day 00 อีก 3 ชั่วโมงอยู่นอกกรอบนี้ แบ่ง Day 00 เป็นสองช่วงได้

| กิจกรรม | สัดส่วน | ชั่วโมงโดยประมาณ |
|---|---:|---:|
| Theory | 15% | 19.3 |
| Hands-on coding | 35% | 45.0 |
| Debugging / problem-solving | 20% | 25.7 |
| Real-world workshops | 20% | 25.7 |
| Assessment / interview | 10% | 12.9 |

Coding + debugging + workshop รวม 75% วัดจาก study-session category ที่ผู้เรียนแก้ไขได้ ไม่ใช่เวลาที่เปิดหน้าเว็บ หยุด timer เมื่อพักและไม่นับเวลาทับซ้อนเป็นสองกิจกรรม

Baseline Phase 00-R1: เริ่มด้วย native Next.js / ASP.NET Core / SQLite และใช้ Windows PowerShell 5.1 กับ scripts ที่รองรับได้ PowerShell 7 เป็นทางเลือก; RAM ว่างต่ำเป็น resource risk ที่ต้องวัดระหว่างพัฒนา ไม่ใช่เกณฑ์หยุด Phase 01 โดยอัตโนมัติ SQL Server, isolated runner และ MQTT ยัง disabled จนถึง implementation phase และ capability gate ของตน การที่ Docker ใช้งานได้ไม่ปลดล็อก lab หรือสั่ง start service แทนผู้เรียน

แผน 90 วันทำให้ได้ foundations และผลงานขนาดเล็กที่อธิบายได้ ไม่รับรองว่าเชี่ยวชาญทุกหัวข้อใน Master Prompt; หัวข้อ concurrency, performance, SAP และ industrial protocols ที่ลึกเกินเวลาเริ่มจาก mental model และ bounded exercise แล้วต่อหลัง Day 90 ตาม evidence

## 90-day adjustable route

| ช่วง | ชั่วโมง | Module / เป้าหมาย | งานที่ต้องส่ง | Gate ก่อนต่อ |
|---|---:|---|---|---|
| Day 01–07 | 10 | M01 + M02: logic, state, types, branches, loops, methods, debugging | Production-counter console exercise, bug report, no-hint task | อินพุตขอบเขตผ่าน test; อธิบาย off-by-one และ state ได้ |
| Day 08–14 | 10 | M01 + M02: collections, nullable, exceptions, files, complexity | Lot-summary parser + search/queue exercise | ข้อมูลเสียไม่ถูกนับ; เลือก collection พร้อมเหตุผล |
| Day 15–21 | 10 | M03: encapsulation, composition, interfaces, LINQ, async/cancellation | Work-order state model + cancellable import | invalid transition ถูกปฏิเสธ; test cancellation deterministic |
| Day 22–28 | 10 | M04: relational model, constraints, normalization, CRUD, JOIN, aggregation | Production/Quality schema + reporting queries | ไม่ double-count เมื่อมี quality rows หลายรายการ |
| Day 29–35 | 10 | M04 + M08: transactions, indexes, plans, isolation | Rollback/duplicate-event/index-comparison workshop | แยก observed plan กับ predicted plan; rollback ไม่เหลือ partial rows |
| Day 36–42 | 10 | M05: HTTP, API lifecycle, DTO, validation, DI, ProblemDetails | Small work-order API workshop | bad input 400; missing entity 404; business conflict 409 |
| Day 43–49 | 10 | M05 + M08: EF, auth concepts, authorization, concurrency, integration tests | Idempotent production endpoint + authorization review | replay ไม่เพิ่ม record; unauthorized object access ถูกปฏิเสธ |
| Day 50–56 | 10 | M06: HTML/CSS/a11y, JS runtime, TS, React/Next boundaries | Accessible work-order form + stale-search bug fix | keyboard flow ผ่าน; response เก่าไม่ทับค่าล่าสุด |
| Day 57–63 | 10 | M07 + M08: modular monolith, review, refactor, tests, observability | Refactor service + ADR + incident report | behavior เดิมผ่าน regression; อธิบาย dependency direction |
| Day 64–70 | 10 | M09: production flow, traceability, shifts, OEE, root cause | Synthetic manufacturing report / OEE workshop | ระบุหน่วย เวลา planned/unplanned และ denominator ได้ |
| Day 71–77 | 10 | M10 + M09: ERP process map, SAP modules, ABAP reading, integration | PP/MM/QM process map + failed-interface ticket | แยก simulation จาก runtime จริง; retry ไม่สร้างรายการซ้ำ |
| Day 78–84 | 10 | M11 + M05: MQTT, duplicate/out-of-order events, synthetic machines | Telemetry replay + offline-detection design | clock-controlled tests; ไม่มี real equipment connection |
| Day 85–90 | 8.6 | M12 + portfolio rehearsal: mixed assessment, review, English/STAR | Small independently built slice + demo + improvement plan | no-hint retake, evidence-linked portfolio review |

การใช้เวลา 5 ชั่วโมง/สัปดาห์ขยายเป็นประมาณ 180 วัน; 15 ชั่วโมง/สัปดาห์ประมาณ 60 วัน เฉพาะเมื่อ gate ผ่าน ไม่เร่งตามสูตรจนข้าม prerequisite หากไม่ผ่านให้เพิ่ม focused practice 60–120 นาที เลื่อนงานถัดไป และแสดงวันที่ใหม่โดยไม่ลบ history; เนื้อหาที่เคยทำได้อาจทำ diagnostic challenge เพื่อ skip guided practice แต่ยังต้องส่ง independent evidence

## Module inventory และระดับความลึก

**Core** = ทำ/แก้/ทดสอบ/อธิบาย; **survey** = อธิบาย mental model และตรวจตัวอย่างเล็กได้; **extension** = เรียนต่อเมื่อ core gate ผ่าน รายการต่อไปนี้เป็น coverage backlog ไม่ใช่หน้า lesson เปล่า

| Module | Core ใน 90 วัน | Survey / extension ที่ต้องจัดบทเรียนตามความพร้อม |
|---|---|---|
| M01 Computer Science | logic, pseudocode, binary/hex, CPU/memory, stack/heap caveats, value/reference, arrays/lists/maps/sets, stack/queue, searching/sorting, Big O | recursion, trees/graphs, OS process/thread/task, networking; advanced algorithms เป็น extension |
| M02 C# | variables/types/nullable, operators, conditions/loops, methods/parameters, collections/strings, exceptions, file I/O, date/time, debugger | pattern matching, records/structs, generics แบบมีตัวอย่างและแบบฝึกสั้น |
| M03 OOP | class/object, constructor, encapsulation, interface, abstraction, composition, SOLID/DI, LINQ | inheritance/polymorphism/abstract class เปรียบเทียบกับ composition; delegates/events, async/await, cancellation, GC, IDisposable, design patterns แบบ bounded workshop |
| M04 SQL Server | relations, PK/FK/constraints, normalization/ERD, CRUD, JOIN, GROUP BY/HAVING, subquery/CTE, indexes/actual plans, ACID/transactions, injection prevention | windows, views/procedures/triggers, isolation/locking/deadlocks, optimistic concurrency, backup/restore; execution-plan features แสดงเฉพาะเมื่อ permission รองรับ |
| M05 ASP.NET Core | HTTP/HTTPS/DNS/TCP/TLS model, REST, headers/cookies, lifecycle, routing/middleware/controllers/model binding/DTO, validation, DI lifetimes, config/env, ProblemDetails, repository/service, EF, pagination, logs/OpenAPI | ADO.NET/Dapper fundamentals, auth/RBAC, cache, BackgroundService, SignalR, idempotency/concurrency; ไม่มี production auth system ให้ผู้เรียนใช้แทนของจริง |
| M06 Frontend | semantic HTML, box model/Flex/Grid/responsive/a11y, JS scope/closure/hoisting/prototype/runtime/event loop/promises, DOM/network/storage, TS/generics, React rendering/hooks/state/server state, forms/errors/security | Next rendering/server-client/cache, browser rendering/profiling และ large table performance ผ่าน investigation |
| M07 Architecture | separation/clean code/SOLID, layered/modular monolith/clean principles, domain model/state machine, API/DB design, sequence/system diagrams, Git/review/refactor/debt/docs/ADR | patterns/dependency management และ larger system trade-offs หลังมี evidence จากโค้ดจริง |
| M08 Security/Testing/DevOps | OWASP risk recognition, XSS/CSRF/injection/access control/IDOR, validation/secrets/logs, unit/integration/E2E/TDD/regression, Docker/Compose boundaries | auth/password-hashing/session/token concepts ใช้ established libraries, rate limit, dependency review, CI/CD/environment separation/monitoring/incident; ใช้ established libraries สำหรับ authentication และ password handling |
| M09 Manufacturing | electronics flow SMT/reflow/AOI/ICT/FCT, lines/work orders/planning/BOM/routing/shifts/inventory/lot/serial/traceability; OEE A/P/Q, cycle/takt/throughput/yield/FPY/defect/scrap/downtime | MTBF/MTTR/PM, MES/ERP/SCADA/HMI/PLC/IIoT/ISA-95, Lean/Kaizen/5 Whys/fishbone ผ่าน synthetic process map |
| M10 SAP/ABAP | ecosystem, PP/MM/SD/FI-CO/QM/PM process relationships; ABAP syntax/internal tables/Open SQL/DDIC/report reading | ABAP Objects/BAPI/integration concepts แบบ code-reading + simulation; execution ต้องมี authorized functional runtime ที่ไม่ได้รวมในแผนนี้ |
| M11 IIoT/Realtime | synthetic sensors/telemetry, MQTT pub-sub/QoS/duplicates/order/offline, SignalR/WebSocket, time-series | OPC UA/Modbus TCP concepts, IT/OT separation และ dashboard design; ไม่ต่อหรือควบคุมเครื่องจริง |
| M12 Career | C#/SQL/frontend/backend/debug/live coding/system design/technical interview, question bank, STAR, English, resume/portfolio/job mapping | mock panel และปรับคำตอบจาก rubric; readiness เป็น personal indicator ไม่ใช่คะแนนรับสมัครของนายจ้าง |

Optional หลัง Day 90: VB.NET legacy, PHP legacy, Python automation, C/C++ embedded fundamentals, Razor Pages, ASP.NET MVC, Blazor, Power BI, advanced ABAP, advanced system design และ industrial integration เลือกทีละ track จาก job-gap ไม่กระจายเวลาใน core

## Mastery และการประเมิน

แยก `lessonCompletion`, `knowledgeScore`, `practicalScore`, `debuggingEvidence`, `independence`, `hintUsage`, `solutionUsage`, `retention`, `interviewReadiness` ไม่รวมเป็นเปอร์เซ็นต์เดียว

| ระดับ | Evidence ที่ต้องมี |
|---|---|
| Not started | ยังไม่มี attempt |
| Learning | เริ่ม lesson/attempt; อ่านอย่างเดียวไม่เลื่อนเกินนี้ |
| Guided practice | ผ่านงานเมื่อมี hints/solution assistance; เก็บการใช้งานไว้ |
| Independent practice | ผ่าน equivalent task โดยไม่ใช้ hint/solution พร้อมอธิบายแนวทาง |
| Proficient | knowledge ≥80%, practical ≥80%, mandatory debug/workshop ครบ, no-hint assessment ผ่าน และ explanation rubric ผ่าน |
| Review required | delayed retake ต่ำกว่า threshold หรือพบ repeated gap; เก็บ proficiency history เดิม |

Threshold เปลี่ยนได้และ versioned ต่อ assessment; ค่าเริ่มต้น explanation rubric แต่ละด้าน ≥2 จาก 3: correctness, reasoning, tests/edge cases, trade-offs รวม ≥8/12 อาจมีผู้เรียน self-review อย่างซื่อสัตย์พร้อม confidence; ไม่เรียกคำตอบ subjective ว่าตรวจถูกอัตโนมัติ ไม่อ้าง assessment tamper-proof ในเครื่องผู้เรียน

Modes: Guided มี progressive hints; Practice จำกัด hints; Examination lock hint/solution endpoints และใช้เวลาที่เซิร์ฟเวอร์บันทึก; Real-world ใช้ ticket + deliverables; Revision เลือก missed/weak items และ spaced repetition เริ่ม 1/3/7/14 วัน ปรับจาก retake ไม่ใช้เวลาที่ผ่านไปเป็นหลักฐาน mastery

Day 00 เป็น `ActiveBudget` diagnostic ที่หยุดพักได้และเก็บเวลาที่ใช้จริง ส่วน timed no-hint examination ใช้ `ContinuousDeadline` ซึ่ง restart/ปิด tab ไม่ต่อเวลา ทั้งสอง policy ถูก pin ต่อ assessment session; timer กับการใช้ hints เป็นคนละนโยบาย ภาวะ environment ทำให้ไม่เห็น execution ต้องเป็น `not-observed` พร้อม coverage ที่ขาด ไม่ให้ 0 แทนความสามารถหรือใช้ partial score ยก proficiency ตาม [diagnostic scoring](docs/curriculum/day-00.md)

## Deliverables ที่อ่านต่อ

- [Day 00 diagnostic](docs/curriculum/day-00.md)
- [Week 01 detailed plan](docs/curriculum/week-01.md)
- [Content contracts and publication gates](docs/curriculum/content-schema.md)
- [FactoryPulse milestone plan](docs/curriculum/factorypulse-milestones.md)
- [Real-world workshop coverage and publication order](docs/curriculum/workshop-coverage.md)
- [Learning experience design](docs/ux/experience-design.md)

ปล่อย learner-ready slice ทันทีที่ Day 00 + Week 01 ผ่าน review และ exercise workflow พร้อม (in-browser runner ที่ผ่าน security gate หรือ VS Code fallback ที่ระบุวิธีตรวจหลักฐาน) ไม่รอเขียนเนื้อหา 90 วันครบ โดยไม่ข้าม approval ของแต่ละ implementation phase
