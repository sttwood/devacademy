# Testing rules

- Logic/bug fix ใช้ red → green → self-review; ชื่อ test ใช้ `should <result> when <condition>` หรือ equivalent ที่ชัดเจน
- Unit tests ไม่ใช้เครือข่าย/เวลาจริง/shared mutable state; inject clock/process/filesystem boundaries เมื่อเป็น application logic
- Audit scripts ทดสอบ decision logic ด้วย fixtures; functional smoke เป็น integration evidence แยกจาก unit tests
- ใช้ xUnit, ASP.NET Core integration tests, Vitest, React Testing Library, Playwright หลังติดตั้งที่อนุมัติแล้ว
- ตรวจ happy path, edge cases, errors, authorization และ persistence หลัง restart
- ทดสอบ runner/SQL isolation จริงเฉพาะ disposable DevAcademy-owned resources ที่อนุมัติแล้ว; ไม่แตะของโครงการอื่น
- การให้คะแนน subjective ใช้ rubric/manual review; ไม่อ้าง automated correctness โดยไม่มี oracle
- Quality gates ต่อ phase อยู่ที่ `docs/testing/strategy.md`; ความครบเชิง traceability ไม่เท่ากับ implementation coverage
- ไม่มี app scripts ใน Phase 00: รายงาน format/lint/typecheck/app tests/app build ว่า unavailable; ห้ามเรียก package commands สมมติ
- บันทึกคำสั่ง ผลจริง test count ข้อจำกัด และ report path; ห้ามรายงานผ่านสำหรับสิ่งที่ไม่ได้รัน
