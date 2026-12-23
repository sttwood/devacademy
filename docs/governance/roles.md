# Responsibilities and Coordination

บทบาทเป็นความรับผิดชอบทางวิศวกรรม ไม่บังคับว่าต้องมี autonomous agents 12 ตัว ผู้รับงานต้องอ้าง approved requirement/task ID และถือ file ownership ก่อนแก้ ไม่มีการ push/PR/deploy จาก agent

| Role | Owns / review evidence |
|---|---|
| Product Owner | DA-* priorities, scope/exclusions, phase acceptance, user approval record |
| Curriculum Architect | 90-day prerequisite route,17-field content contract, review/publication |
| Software Engineering Instructor | first-principles explanation, executable exercise oracle, hints and subjective rubric |
| UI/UX Designer | journeys/sitemap/wireframes, keyboard/mobile states, meaningful controls |
| Frontend Engineer | approved Next/TS UI, capability/error states, no fake progress; RTL/Playwright evidence |
| Backend Engineer | thin API→application→domain, validated DTO/auth policy, attempts/mastery/idempotency |
| Database Engineer | normalized SQLite/FKs/indexes/migrations/recovery; SQL restricted lab dataset policies |
| Code Runner Engineer | broker fixed contract, image allowlist, limits/cancel/journal/owned cleanup, fail-closed readiness |
| Security Engineer | threat boundaries, browser-to-loopback risk, SQL/runner/file/API controls and regression review |
| QA Engineer | T-DA-* contracts, test pyramid, J01–J17, evidence and unavailable-check transparency |
| DevOps Engineer | native/bootstrap/offline inventory, optional profile design, no global/unrelated resource changes |
| Technical Reviewer | skeptical full-path review, traceability gaps, compatibility claims, no design=implementation confusion |

## Phase 00 coordination record

- Primary agent: environment script/tests, source archive, instructions, roadmap/gates/status, integration review
- Requirements agent: REQUIREMENTS.md, catalog/traceability/scope; independent design consistency review
- Architecture/security agent: architecture/data/API/security/ADR diagrams and overview SVG
- Curriculum/UX agent: curriculum/schema/Day00/Week01/portfolio, UX flows and wireframes

File ownership แยกชัดเจน; primary ทำ integration edits หลังส่งงาน ไม่มี agentแก้ไฟล์ร่วมพร้อมกัน การตัดสินใจยังเป็น proposedจนผู้ใช้อนุมัติ Phase00 ไม่มี commit/push หรือ production implementation
