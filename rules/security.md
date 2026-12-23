# Security rules

เอกสารนี้กำหนดข้อบังคับสำหรับการพัฒนาหลังอนุมัติ phase; Phase 00 ยังไม่เปลี่ยน auth หรือ infrastructure config

- ตรวจ schema ที่ boundary และตรวจสิทธิ์ของแต่ละ object; localhost ไม่ใช่ authentication
- ตรวจ `Host`, `Origin`, CSRF, session expiry และ DNS rebinding ตาม threat model; ห้ามเปิด CORS wildcard พร้อม credentials
- ไม่อ่าน `.env*`; ไม่บันทึก secrets, raw auth headers, SQL credentials หรือข้อมูลบริษัท
- ใช้ parameterized queries; SQL ที่ผู้เรียนเขียนส่งได้เฉพาะ lab connection ซึ่งไม่มีสิทธิ์เข้าถึง SQLite/ฐานข้อมูลอื่น
- Markdown ปิด raw HTML; sanitize output, Mermaid security mode และ URL scheme allowlist; ไม่รัน diagram scripts
- จำกัด upload/import bytes, จำนวนไฟล์, archive expansion, path traversal, symlinks/reparse points และรูปแบบไฟล์
- API Lab ใช้ target ID ที่ server อนุญาตเท่านั้น; ไม่เป็น arbitrary URL proxy
- Runner ต้องแยก process, ใช้ fixed contract, ไม่มี browser-defined executable/image/path/arguments และไม่มี API Docker socket
- ทดสอบ limits, network disabled, capability drop, non-root, read-only root, filesystem boundary, cancellation และ orphan cleanup ก่อนเปิด Run
- ถ้าตรวจ isolation ไม่สำเร็จ ให้ disabled พร้อมเหตุผลและ VS Code workshop fallback; ไม่สร้างผลผ่านจำลอง
- Containers แชร์ kernel/daemon trust; ห้ามโฆษณาว่าปลอดภัยระดับ hostile multi-tenant sandbox
- Dependency vulnerability review ใช้แหล่งข้อมูลที่อัปเดต ก่อนใช้งานจริง; offline scan ต้องแสดงอายุฐานข้อมูล
- อ่านรายละเอียดที่ `docs/security/threat-model.md` และ `SECURITY.md`
