# ADR-0003: Immutable content revisions and recoverable snapshots

Status: Proposed — awaiting Phase 00 approval

## Context

Curriculumจะทยอยเผยแพร่ ไม่ควรเปลี่ยน tests/rubricsย้อนหลังหรือล้างความคืบหน้าเมื่ออัปเดต ผู้เรียนมี notes/sourceไฟล์ภายนอก SQLite จึงสำรองแค่ DB ไม่ครบ

## Decision

Stable concept IDแยก immutable revision; attempt/assessment pin revision/tests/rubric/image policy ใช้ reviewed equivalenceสำหรับย้าย curriculumไม่ re-gradeเงียบ ๆ Backup ใช้ SQLite backup APIพร้อม snapshot manifestของ immutable objectsและ contentที่จำเป็น Restore validate/migrate stagingก่อนใช้ generation pointer+journalและ safety snapshot

R1 clarification: SQLite, objects และ pinned content ใช้ generation resolver เดียว ไม่มี hardcoded DB path นอก active generation Crash journal อยู่ `data/operations/` นอก generation ที่เปลี่ยน DB OperationJournal เป็นเพียง audit mirror การเปลี่ยน pointer/เปิด generation ใหม่อยู่ภายใต้ maintenance gate และต้องมี fault-injection/restart proof ก่อนใช้จริง

## Consequences

มี historical dataเพิ่มแต่ตรวจที่มาของ scoreได้; ไม่ cascade-delete revisionsที่มี evidence Snapshotต้อง coordinated file GCและ operation gate ต้อง fault-testบน Windowsจริง Backupไม่รวม secretsหรือ SQL volumeโดยปริยาย Export JSON/Markdownไม่ถูกอ้างเป็น full backup

Rejected: copy live `.db`อย่างเดียว, replace DBโดยไม่ตรวจ schema, downgrade migrationบนข้อมูลจริง, hard reset progressเมื่อ contentเปลี่ยน

Validation required: FKs/history retained, concurrent write snapshot, missing object/corrupt archive rejection, failed restore rollback and restart recovery
