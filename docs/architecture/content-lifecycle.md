# Content lifecycle and versioning

สถานะ design; source: Master Prompt §7, §12, §14, §17

## Source → published revision

`content/` เก็บ Markdown และ JSON manifest ภาษาไทย อ้าง stable English IDs ตาม [content schema](../curriculum/content-schema.md) โดยไม่เชื่อ HTML, paths หรือ URL schemes จาก content

1. Author สร้าง `Draft` ใน Git พร้อม objective, prerequisites, exercise/tests, hints, solution และ rubric ครบ schema
2. Validator ตรวจ IDs ไม่ซ้ำ, prerequisite DAG, references มีอยู่, type compatibility, source hash, no empty/filler, lesson 17 fields และ exercise 16 fields; ข้อกำหนดที่ไม่ใช้ต้องมีเหตุผลเฉพาะ
3. Instructor/Technical Reviewer ทดลอง public/hidden tests และ debug reproduction ด้วย runner หรือ VS Code ที่ระบุ mode; หลักฐาน actual run จึงย้ายเป็น `Reviewed`
4. Publish สร้าง immutable `ContentRevision` และ membership ใน `CurriculumVersion` แบบ transaction PublicationEvent บันทึกเวลา/reviewer/evidence; client รับเฉพาะ published safe projection
5. เปลี่ยน published content ต้องออก revision ใหม่ ไม่แก้ test/rubric เก่าใต้ ID เดิม; draft แก้ได้ก่อน freeze ส่วน DB เก็บ snapshot reference และ digest

ใช้ stable `ModuleId/LessonId/ExerciseId` และ immutable `RevisionId` แยกกัน Attempt pin `ExerciseRevisionId`, TestDefinition และ runner image digest/contract version; assessment pin rubric และ curriculum version เพื่ออ่านผลเก่าได้แม้เพิ่มเกณฑ์ใหม่

Exercise/test definition ต้องระบุ `ExecutorKind` ที่ตรงกัน: `isolated-runner`, `sql-lab` หรือ `manual` SQL challenge pin query snapshot/version/hash และ dataset version/seed digest; actual result ใช้ `SqlTestResult` ที่อ้าง `SqlAttempt` และ parent `ExerciseAttempt` ตาม [SQL challenge flow](../database/sql-lab.md) ไม่สร้าง code-runner job ให้ SQL Source metadata `executionEvidenceSource=sql-lab` ใช้เฉพาะ actual SQL Server; simulated SQL เป็น `paper`/Simulation และไม่ผ่าน real-SQL acceptance เก็บ knowledge/rubric evidence แยกอย่างชัดเจน

## Upgrade / retirement

ผู้เรียนเลือกย้าย active curriculum version ได้ก่อนเริ่ม session ใหม่ โดยแสดง mapping ว่าบทไหน unchanged, equivalent หรือ requires reassessment ไม่มีการแปลง mastery อัตโนมัติจากชื่อบทเหมือนกัน `ContentEquivalence` ต้อง reviewed และบันทึกเหตุผล/evidence; read-only historical content ยังเปิดได้จาก attempt

Retired revision ไม่ปรากฏใน recommended path แต่ไม่ cascade-delete attempts/notes ที่อ้างอิง ถ้า reference link ภายนอกเสีย แสดง unavailable และเก็บ source title/access date ห้ามดาวน์โหลด copyrighted content อัตโนมัติ External docs เป็น optional references ไม่ใช่ dependency ของบทเรียน offline

## Hidden material and honesty

Normal exercise DTO ไม่รวม solution, hidden test inputs/expected outputs หรือ hidden filenames API ส่ง public tests, sanitized feedback และจำนวน tests เท่านั้น Reveal ผ่าน dedicated endpoint ตาม learning mode พร้อม `AttemptEvent`; ถ้าผู้เรียนขอก่อน attempt ให้ยืนยัน explicit override แล้วสร้าง persisted Guided Draft attempt ก่อนบันทึก event/ส่ง solution ไม่เปลี่ยน attempt นั้นเป็น no-hint ภายหลัง Examination mode ห้าม reveal จนจบ session และป้องกัน reveal ใน tab/mode อื่นของ stable exercise หรือ equivalent revision ที่อยู่ใน active exam

Local owner อ่าน repository/disk และแก้ DB ได้ จึง **ไม่อ้างว่า hidden tests หรือ assessment tamper-proof** Content Git history ไม่ถูกส่งเข้า browser bundle และ runner ไม่ได้ trust code supplied by learner ให้คำนวณคะแนนเอง; trusted harness ตรวจ bounded artifacts และ API บันทึก observed result

## Acceptance / tests planned

- `CONTENT-001`: publish draft ที่ขาด prerequisite/test/rubric ถูกปฏิเสธและไม่มี partial DB writes
- `CONTENT-002`: publish revision ใหม่แล้วผลเก่ายังอ้าง tests/rubric เดิม
- `CONTENT-003`: upgrade active curriculum ไม่ล้าง attempts, mastery evidence หรือ notes
- `SEC-006`: exercise response/examination bundle ไม่มี hidden material; reveal ถูก audit และ mode policy บังคับจาก server
- `CONTENT-004`: cycle, duplicate ID, traversal path และ unsafe Markdown ถูก reject
