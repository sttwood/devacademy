# Security — Phase 00

สถานะ: **Design only; no security control has been implemented or penetration-tested.**

ผู้เรียนหนึ่งคนและ OS account ที่ตนดูแลคือ trust assumption แอป bind loopback, ไม่มี telemetry/source upload/paid AI dependency และใช้ synthetic data เท่านั้น Loopback ไม่ได้ป้องกัน malicious browser origin หรือโปรแกรมอื่นในเครื่อง จึงต้องมี session, Host/Origin validation, anti-CSRF และ filesystem controls

- [Threat model and security regression plan](docs/security/threat-model.md)
- [Code runner boundaries and fail-closed gate](docs/architecture/code-runner.md)
- [SQL privilege design](docs/database/sql-lab.md)
- [API boundaries and local sessions](docs/api/api-boundaries.md)
- [Backup and safe restore](docs/architecture/backup-restore.md)

หลักสำคัญ: **API ไม่ execute learner code**, ไม่มี Docker socket ใน API, ไม่มี arbitrary image/path/command จาก browser และไม่มี app DB/secrets ใน job container Container isolation ไม่ใช่ hardened multi-tenant security sandbox; หากตรวจ limits, network isolation หรือ cleanup ไม่ผ่าน ให้ปิด in-browser execution และใช้ VS Code workshop ที่ผู้เรียนเลือกเปิดเองพร้อมแจ้งชัดว่ารันบน host

ห้ามใช้แอปนี้รับผู้ใช้ผ่าน LAN/public internet, รองรับ malware หรือเชื่อมโรงงานจริงโดยนำ localhost threat model ไปใช้ต่อ ต้องมี redesign และ approval แยก การติดตั้ง/อัปเกรด runtime, Docker หรือเปลี่ยน auth/infrastructure configuration ไม่เกิดขึ้นใน Phase 00

ก่อนเปิด labs ต้องทบทวน advisory ของ Docker Desktop/Engine/runtime และ dependency versions ที่ตรวจได้จริง การทราบเพียง Engine 26.1.1/Compose 2.27.0 ไม่เพียงพอรับรองว่าปลอดภัย ดู [Docker security model](https://docs.docker.com/engine/security/) ซึ่งระบุว่า daemon control ต้องอยู่กับ trusted users และมี host-level impact ได้
