# Backup, restore and export design

สถานะ proposed; ยังไม่มี backup script หรือ database ให้ทดสอบ Source: Master Prompt §17, §19, §23–24

## Canonical data layout and recovery authority

เส้นทาง application data เป็น `data/generations/<server-generated-generation-id>/` ภายในมี `devacademy.db`, `objects/` และ content snapshots ที่ต้องใช้ร่วมกัน `data/active-generation.json` เป็น bounded versioned pointer ที่ resolve ตอน startup ก่อนเปิด connection ทุก repository/object/content adapter ใช้ generation handle เดียว ไม่มี fallback ไป hardcoded `data/devacademy.db` หรือ `data/objects/` เมื่อ pointer ไม่ valid ให้ maintenance error แทนเดา generation ล่าสุด

Recovery journal ที่ใช้ตัดสิน interrupted restore อยู่ `data/operations/restore-journal.json` **นอก active generation และนอก DB ที่จะถูกแทน** มีเฉพาะ operation/stage/previous/target IDs ไม่เก็บ secret หรือ user paths ใช้ write→flush→same-volume atomic replace ตาม behavior ที่ต้องทดสอบบน Windows DB OperationJournal เป็น audit mirror หลัง recovery ไม่ใช่ sole recovery authority บน crash ให้ตรวจ pointer, journal และ integrity ของ known generations ก่อนเปิด writes; คง previous generation จนผู้ใช้ตรวจรับ ห้ามเลือกจาก file timestamps อย่างเดียว

## Backup unit and consistency

หนึ่ง snapshot มี SQLite, immutable local objects ที่ DB อ้างถึง, published content revisions ที่จำเป็นต่อ historical attempts และ manifest: `backupFormatVersion`, `applicationVersion`, `schemaVersion`, `curriculumVersions`, `createdAtUtc`, relative file paths, sizes และ SHA-256 checksums ไม่รวม `.env`, sessions, runner credentials, SQL administrator credentials, cache, node_modules หรือ Docker volumes โดยปริยาย

ใช้ `Microsoft.Data.Sqlite.SqliteConnection.BackupDatabase` สร้าง DB snapshot ไม่ copy live `.db` เพียงไฟล์เดียว เพราะ WAL/transaction state อาจไม่อยู่ในไฟล์หลัก API นี้เป็น SQLite online backup wrapper และ writer อาจถูก block ระหว่างสำรองตาม [Microsoft.Data.Sqlite online backup](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/backup) จึงใช้ maintenance gate ระยะสั้น ไม่อ้างว่าเป็น background non-blocking backup

ลำดับ proposed:

1. Lock operations gate: reject mutations/new jobs ด้วย `503 Maintenance` และรอ SQLite writes ปัจจุบันจบ ไม่ฆ่า unrelated processes หยุด deletion/GC ของ objects ระหว่าง snapshot
2. บันทึก local maintenance status; บน crash ระหว่างนี้ให้ recovery ตรวจ staged files และไม่เผยไฟล์ที่ยังไม่ finalize
3. สร้าง DB snapshot ไป task-owned staging directory ด้วย backup API; enumerate object references จาก **snapshot DB** เท่านั้น คัดลอก immutable objects ที่ผ่าน size/hash validation
4. รวม curriculum manifests/published source ที่ snapshot ต้องใช้; content assets เป็น local approved files ไม่มี external fetch
5. ตรวจ `PRAGMA integrity_check`, `foreign_key_check`, manifest checksums และ reference completeness; เขียน manifest เป็นขั้นสุดท้าย
6. Rename staging ไป finalized backup บน filesystem เดียวกัน เขียน success เฉพาะเมื่อ finalize สำเร็จ ปล่อย gate ใน `finally` หากล้มเหลว snapshot เก่าไม่ถูกแตะ

Object write protocol: เขียน temp → flush/close → rename เป็น immutable object ก่อน transaction ใส่ reference; crash อาจเหลือ orphan ซึ่ง GC ลบได้ภายหลัง แต่ไม่ควรมี DB reference ถึง object ที่ไม่เคย finalize เก็บ active snapshot reference set ป้องกัน GC ระหว่าง backup

## Restore / rollback

Restore เป็น destructive **user-confirmed** operation ระบุชื่อ snapshot, วันเวลา, profile และข้อมูลที่จะถูกแทนที่ แสดง preview ก่อนยืนยัน:

1. อ่าน manifest อย่าง bounded; reject unsupported/newer format/schema, missing files, symlink/reparse-point, absolute/traversal paths, archive bombs, duplicate destinations และ mismatch hashes
2. Extract ไป staging ใต้ approved app data root เท่านั้น ไม่ overwrite current files; เปิด DB read-only ตรวจ integrity, FK และ curriculum/object dependencies
3. ถ้า schema เก่ารองรับ ให้ migrate **staged copy** ด้วย tested migration path; ห้าม downgrade DB หรือทดลอง migration บนฐานข้อมูลจริง
4. Enter maintenance gate, cancel/settle app-owned jobs และปิด SQLite connections ทำ safety snapshot ของ current state ก่อน swap
5. Finalize staged generation บน data volume เดียวกัน เขียน external recovery journal พร้อม previous/target IDs แล้วเปลี่ยน active-generation pointer ผ่าน atomic replace ที่ทดสอบแล้ว เลี่ยงการ atomic-swap DB/object folders หลายรายการ ทุก adapter ต้องหยุดใช้ generation handle เก่าก่อนเปิด restored generation
6. เปิด restored generation, health check, ตรวจ profile/progress; ถ้าล้มเหลวเปลี่ยน pointer กลับ previous generation และรายงาน failure ไม่ลบ generation เก่าจนผู้ใช้ตรวจรับ

ตรวจ crash ระหว่างทุก stage ด้วย injected faults ก่อน release; atomic replace behavior และ antivirus/file locks บน Windows ต้องพิสูจน์จริง ไม่อ้าง cross-filesystem atomicity

## Export vs backup

Export progress เป็น UTF-8 JSON พร้อม schema/content revision และ notes เป็น Markdown ที่ escape metadata; ไม่อ้างว่า export ทั้งสองเป็น full restore image เลือก destination ผ่าน controlled picker และตรวจ approved root ไม่รับ arbitrary browser host path Import ใช้ schema/size validation และ explicit duplicate policy `skip` หรือ `create-copy` ไม่ silent merge/overwrite

Retention เป็น user-configurable **manual cleanup** แสดง files/bytes ที่จะลบและยืนยันก่อนลบ backup นอก task scope; MVP ไม่ลบ backup อัตโนมัติ Backup ยังเป็น plaintext personal learning data: อยู่ภายใต้ OS ACL/full-disk protection และผู้ใช้เลือกจัดเก็บเอง ไม่เพิ่ม custom cryptography

SQL lab data เป็น disposable; backup หลักเก็บ dataset version + user SQL submissions ไม่รวม SQL Server volume Lab ฝึก SQL BACKUP/RESTORE แยกเฉพาะ practice DB กับ approved local lab path

## Planned acceptance evidence

`BACKUP-001` concurrent write snapshot ไม่มี dangling references; `BACKUP-002` restore หลัง restart ได้ attempts/notes/mastery เดิม; `BACKUP-003` future schema/hash mismatch/traversal/oversize ถูก reject; `BACKUP-004` fault injection ก่อน/หลัง pointer switch rollback ได้; `BACKUP-005` export/import preserves Thai text and revision IDs ไม่มี credentials ใน archive ทั้งหมดยัง **Not run** ใน Phase 00

R1 acceptance เพิ่ม: `BACKUP-006` crash ก่อน/หลัง journal write และ pointer replace รวมกรณี DB OperationJournal ยังไม่ถูก mirror ต้องเลือก known consistent generation หรือ fail safely; `BACKUP-007` note/source writes และ SQLite queries หลัง restore resolve generation ใหม่ตรงกัน ไม่มี stale fixed-path adapter; `BACKUP-008` missing/corrupt pointer หรือ journal ไม่ทำ auto-reset/drop/recreate และไม่เปิด writes จน recovery ตรวจผ่าน ทั้งหมดเป็น planned tests ไม่ใช่ evidence ว่า backup/restore ใช้งานได้แล้ว
