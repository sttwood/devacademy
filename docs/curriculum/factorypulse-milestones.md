# FactoryPulse MES Progressive Portfolio Plan

FactoryPulse MES เป็น repo/portfolio แยกจาก DevAcademy เอกสารนี้ให้ learning tickets และ tracking evidence ไม่ได้ implement ระบบ MES ให้ทั้งหมด M01–M12 อ้าง module ใน [curriculum](../../CURRICULUM.md); lesson IDs ที่ยังไม่ published แสดงเป็น topic prerequisites ไม่สร้างลิงก์ปลอม

## Common milestone contract

ทุกแถวต้องมี learner-owned requirements/implementation, evidence-linked acceptance, behavior tests, security/performance review, reference และ self-review ตามตาราง ใช้ synthetic data, ไม่มี employer branding/data, ไม่มี real machine/SAP credentials หลักฐานประกอบทุก milestone: code/diagram diff, test output หรือ manual review record, ADR เมื่อมี trade-off, README และ explanation ที่ผู้เรียนเขียนเอง

Milestones เป็น dependency graph ตาม table ไม่ใช่เลขเรียงตาม calendar: FP01→02→03→04, FP11 อาศัย FP03 และต้องเสร็จก่อน FP05; FP05 อาศัยทั้ง FP04/FP11 แล้วต่อ FP06→07→08; FP09 อาศัย FP08 และ FP10 อาศัยทั้ง FP08/FP09; FP12 อาศัย FP11; FP13 อาศัย FP08/11/12; FP14 อาศัย FP13+M11; FP15/16 ทำซ้ำทุก milestone และ final consolidation; FP17 อาศัย FP15/16 แล้ว FP18→19→20 ตาม prerequisites ใน table ลำดับที่เป็นไปได้ช่วงแรกคือ FP01→02→03→04→11→05 ไม่เปิด protected CRUD ก่อน foundational access control

`Deployment` หมายถึง localhost demo packaging ก่อน หากจะ publish/shared ต้องขออนุมัติต่างหาก Database/execution prerequisites ของ FactoryPulse แยกจาก readiness ของ DevAcademy native core: SQL Server และ MQTT ไม่ถูกเปิดเพียงเพราะเลือก milestone ใน tracker Capability ยัง disabled จน phase/setup ที่อนุมัติ; ผู้เรียนทำ domain/requirements/design ต่อได้และคง actual execution evidence เป็น pending

| ID / milestone | Required knowledge / prerequisite lesson topics | Learner implementation / acceptance / test | Security / performance | Reference / self-review |
|---|---|---|---|---|
| FP01 Domain analysis | M09 production flow, lot/serial, MES/ERP | glossary + process map + scope; trace one synthetic lot through SMT/AOI/FCT; manual check ไม่มีขั้นตอนที่อ้างเชื่อมเครื่องจริง | synthetic data only; จำกัด map ต่อ 1 line | R-SAP; MES รับผิดชอบอะไรต่างจาก ERP? |
| FP02 Requirements/stories | FP01; M07 AC/user stories | 5 core stories + failure paths + IDs; review ทุก story มี observable AC และ linked test idea | object access/privacy AC; list pagination AC ตั้งแต่ต้น | R-API; อะไรอยู่นอก scope? |
| FP03 Architecture | FP02; M07 modular monolith/API boundaries | context/container/sequence + ADR; trace create production flow ผ่าน layers; boundary review | no production secrets; justify component/resource count | R-API; เหตุใดไม่ใช้ microservices? |
| FP04 Database schema | FP03; M04 PK/FK/normalization/transactions | ERD + migrations + synthetic seed; migration up/restore test ใน disposable DB, FK reject orphan | least privilege; indexes justified by queries | R-SQL; cardinality ทำให้ยอดซ้ำได้อย่างไร? |
| FP05 Machine management | FP04+FP11 foundational access control; M02/03 validation/state | machine CRUD/status; duplicate code/invalid state tests; paging returns bounded data | object authorization; unique index + paginated list | R-CS/R-API; machine ถูกใช้งานแล้วลบอย่างไร? |
| FP06 Production lines | FP05; M03 relationships | line membership constraints; machine cannot join incompatible active lines; reassignment conflict test | authorize reassignment; bounded membership queries | R-CS/R-SQL; constraint อยู่ชั้นใด? |
| FP07 Work orders | FP06; M03 state machine/M05 conflicts | planned→running→completed ticket; invalid transition rejected; no-hint state tests | RBAC + input validation; optimistic concurrency | R-API; replay complete request เกิดอะไร? |
| FP08 Production recording | FP07; M04 transactions/M05 idempotency | append production event with lot/serial; duplicate event not counted; rollback partial write test | restricted mutation + audit; unique event key | R-SQL/R-API; duplicate ต่างจาก retry อย่างไร? |
| FP09 Quality management | FP08; M09 AOI/ICT/FCT/FPY | pass/fail inspection tied to production; aggregation no double-count; multi-inspection test | authorize corrections, preserve history; aggregate cardinality | R-SAP/R-SQL; FPY ต่างจาก final yield อย่างไร? |
| FP10 OEE | FP08/09; M09 units/shifts/OEE | pure A/P/Q calculator; fixed example and zero-denominator tests; assumptions visible | no sensitive data; deterministic batched aggregation | R-MFG; planned downtime อยู่ denominator ใด? |
| FP11 Authentication/RBAC | FP03 before protected CRUD; M08 session/authz | role matrix + established auth library; unauthenticated/forbidden/cross-object tests | no DIY hashing/tokens; permission checks every route; measure only if bottleneck | R-API; authentication ไม่พอป้องกัน IDOR เพราะอะไร? |
| FP12 Audit logging | FP11; M08 secure logs | action/actor/entity/time/result records; change linked to audit; secret-redaction test | no password/token/body logs; bounded indexed history | R-API; log ใดจำเป็นเพื่อ investigate? |
| FP13 Real-time monitoring | FP08/11/12; M05 SignalR | snapshot + delta + reconnect; missed/duplicate delta tests; stale state shown | authorize subscription; rate/batch updates | R-API; reconnect แล้วไม่ lost state อย่างไร? |
| FP14 Machine simulator | FP13; M11 telemetry/QoS | synthetic worker generates duplicate/out-of-order/offline events; fake-clock tests | isolated lab profile only; bounded event rate/retention | R-MQTT; ordering guarantee คืออะไร? |
| FP15 Testing | all previous incrementally; M08 pyramid | unit/integration/critical E2E suite + real bug regression; coverage tied to risk not only percentage | security regressions; deterministic resource-bounded tests | R-API/R-SQL; test ใดจับ bug จริงที่เคยพบ? |
| FP16 Security review | FP11/12/15; M08 trust boundaries | threat model + fixes + residual risk; IDOR/injection/XSS/path/network checks on own synthetic app | least privilege/secrets/redaction; timeout/result caps | R-API; ขอบเขตใดยังเชื่อถือมากเกินไป? |
| FP17 Local deployment | FP15/16; M08 Compose/environment | reproducible localhost package + health/reset/rollback instructions; clean local start test | no shared/public deploy without approval; document RAM/disk budget | R-API; rollback รักษาข้อมูลอย่างไร? |
| FP18 Documentation | FP03–17; M07 ADRs | README, setup, limitations, domain/API diagrams, synthetic fixtures; peer/self follow-run review | redact secrets; no external runtime requirement after setup | R-CS/R-API; ผู้อ่านใหม่เริ่มได้โดยไม่ถามอะไร? |
| FP19 Demo | FP18; M12 communication | 5–8 minute scripted manufacturing problem→solution→tests→trade-off; rehearse failed-network path | synthetic screens; bounded demo dataset; no hardcoded readiness | R-SAP; demo แสดง skill หลักฐานใด? |
| FP20 Interview | FP19; M12 STAR/English/live code | explain 3 decisions + live small change + SQL/debug task; rubric + improvement actions | no confidential work story; discuss measured limits honestly | R-CS/R-SQL; ถ้าทำใหม่จะเปลี่ยนอะไรและทำไม? |

FP11 มีเลขตาม Master Prompt แต่จัดทำ foundational access-control ก่อน FP05 ได้ เลข milestone ไม่บังคับลำดับ calendar และไม่ทำให้ protected workshop ถูกพัฒนาหรือเปิดใช้โดยไม่มี authorization

## References

เป็น suggested references ที่ใช้ authoring/review ไม่ใช่บริการ runtime ที่บังคับ online; ต้องเขียน local lesson summary เอง ไม่คัดลอก course ทั้งหมด

- R-CS: [C# object-oriented tutorial](https://learn.microsoft.com/dotnet/csharp/fundamentals/tutorials/oop) สำหรับ object boundaries/composition discussion.
- R-SQL: [SQL Server SELECT reference](https://learn.microsoft.com/en-us/sql/t-sql/queries/select-transact-sql?view=sql-server-ver16) สำหรับ query clauses/cardinality investigation.
- R-API: [ASP.NET Core 10 fundamentals](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/?view=aspnetcore-10.0) สำหรับ middleware/DI/configuration; auth-specific implementation ต้องตรวจ relevant official guide เพิ่มเมื่อเริ่ม phase.
- R-SAP: [SAP manufacturing basics](https://learning.sap.com/courses/discovering-the-basics-of-s-4hana-manufacturing) สำหรับ process relationships; ไม่ถือว่ามี SAP runtime/license.
- R-MFG: locally authored M09 reference pack ต้องยืนยัน OEE definitions/units จาก authoritative manufacturing references ใน content review; ยังไม่อ้างว่าตรวจ formula ทุกกรณีแล้ว.
- R-MQTT: locally authored M11 protocol reference pack ต้องตรวจ selected broker/protocol version ใน Phase 05/06; ไม่มี broker download ใน Phase 00.

ข้อจำกัด: 20 milestones ไม่จำเป็นต้อง implement ครบใน 128.6 ชั่วโมง แผน 90 วันเน้น domain/schema และ independent vertical slice ก่อน milestone ที่ลึกต่อหลัง Day90 ตาม mastery ไม่สร้าง portfolio readiness ผ่านจากการติ๊ก checkbox เปล่า
