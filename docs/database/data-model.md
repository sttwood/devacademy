# SQLite application data model

สถานะ logical schema สำหรับ review ไม่ใช่ migration/DDL Source: Master Prompt §12, §14, §17 ทุก entity ด้านล่างจะมี EF Core configuration และ integration tests ก่อนใช้จริง ดู [ERD](../../assets/erd/application.mmd)

## Keys and conventions

- PK ใช้ UUID TEXT ที่ server สร้างและ normalize; stable curriculum IDs มี unique English code แยกจาก immutable revision UUID
- ทุก FK ใช้ `RESTRICT` เมื่อเกี่ยวกับ progress/history; cascade เฉพาะ rows ลูกของ draft ที่ยังไม่มี evidence และผ่าน explicit delete use case
- เปิด `PRAGMA foreign_keys=ON` ทุก connection, WAL mode สำหรับ local disk เท่านั้น, bounded busy timeout และ writer transaction สั้น ไม่วาง DB บน network share/OneDrive live sync
- เวลาทั้งหมด UTC ISO-8601; timezone schedule ใช้ IANA ID `Asia/Bangkok` ซึ่ง application ตรวจบน Windows/macOS; duration เก็บ integer milliseconds/minutes, score เก็บ integer basis points 0–10000 ไม่มี floating-point mastery threshold
- enum ทุกตัวมี CHECK; count/duration ต้องไม่ติดลบ, row version เป็น integer optimistic concurrency token ที่ app เพิ่มเอง SQLite ไม่มี SQL Server `rowversion`
- ตรวจ invariant ทั้ง application service และ DB constraints ที่ทำได้: exactly-one subtype/evidence source, positive sort order, unique stable code/version, forbidden self-prerequisite, same-profile ownership

## Curriculum / content tables

| Table | Fields นอกเหนือ PK / FK สำคัญ | Constraint / purpose |
| --- | --- | --- |
| CurriculumVersion | Version, SchemaVersion, CreatedAtUtc | UNIQUE Version; frozen membership เมื่อ publish |
| ContentRevision | StableCode, RevisionNumber, Kind, SourceObjectId, Digest, CreatedAtUtc | UNIQUE StableCode+RevisionNumber; immutable body/metadata; Kind CHECK |
| CurriculumItem | CurriculumVersionId, ContentRevisionId | composite PK; version inventory |
| Publication | ContentRevisionId, State, ReviewedAtUtc, PublishedAtUtc | PK/FK revision; Draft/Reviewed/Published/Retired; timestamp invariant |
| PublicationEvent | ContentRevisionId, FromState, ToState, ReviewerLabel, EvidenceObjectId, AtUtc | append-only audit; evidence required before Published |
| Module | Code | stable module identity; UNIQUE Code |
| ModuleRevision | ContentRevisionId, ModuleId, Title, Position | PK/FK ContentRevision; one matching Kind=Module |
| Lesson | Code | stable lesson identity |
| LessonRevision | ContentRevisionId, LessonId, ModuleRevisionId, Minutes, Position | PK/FK ContentRevision; unique module revision+position |
| Exercise | Code | stable exercise identity |
| ExerciseRevision | ContentRevisionId, ExerciseId, LessonRevisionId, ExerciseType, Difficulty, Minutes, RubricObjectId | matching Kind=Exercise; no solution in client DTO |
| ContentPrerequisite | ContentRevisionId, RequiredRevisionId, MinimumMastery | composite PK, no self edge; DAG validation on publication |
| Skill | Code, Name | unique code; stable concept identity |
| ContentSkill | ContentRevisionId, SkillId, Weight | composite PK; weight > 0 |
| SkillPrerequisite | SkillId, RequiredSkillId | composite PK, DAG |
| ContentEquivalence | FromRevisionId, ToRevisionId, ReviewObjectId, Policy | unique pair; explicit reviewed mapping only |
| TestDefinition | ExerciseRevisionId, TestKey, ExecutorKind, Visibility, HarnessObjectId, ExpectedObjectId, ComparatorVersion, Weight | UNIQUE exercise revision+test key; Public/Hidden; ExecutorKind=isolated-runner/sql-lab/manual; definitions immutable within exercise revision |

`SourceObjectId` และ rubric/test object references ชี้ `StoredObject` ไม่เป็น browser-supplied host paths Metadata ที่ใช้ query เป็น columns/relations; structured source body/answer payload ใช้ validated versioned JSON/Markdown ไม่เก็บ prerequisite arrays หรือ foreign IDs เป็น JSON แทน FK Type/subtype consistency และ same-curriculum references ตรวจใน publish transaction พร้อม tests เพราะ ordinary FK อย่างเดียวไม่บังคับ Kind ได้ครบ

## Learner / attempts / assessments

| Table | Fields / relationships | Constraint / purpose |
| --- | --- | --- |
| LearnerProfile | DisplayName, TimeZone, ActiveCurriculumVersionId | MVP สร้าง profile เดียว; API derive owner จาก session |
| StoredObject | RelativeKey, Bytes, Digest, MediaType, CreatedAtUtc | immutable object catalogue; UNIQUE RelativeKey; approved-root resolution |
| ExerciseAttempt | LearnerProfileId, ExerciseRevisionId, SourceObjectId, DraftVersion, SubmittedSourceObjectId nullable, SubmittedSourceVersion nullable, SubmittedSourceDigest nullable, ExecutionProvenance nullable before submit, Mode, StartedAtUtc, SubmittedAtUtc, Status, ClientRequestId | UNIQUE learner+ClientRequestId; Draft CAS updates; Submitted source immutable; provenance CHECK isolated-runner/sql-lab/manual-vscode/paper |
| AttemptEvent | ExerciseAttemptId, EventType, HintLevel, AtUtc | hint/solution/manual-override/retry audit; append-only |
| ExecutionJob | ExerciseAttemptId, BrokerJobId, SourceObjectId, SourceVersion, SourceDigest, ExecutionProvenance, ContractVersion, ImageDigest, State, DeadlineUtc, OutputObjectId | UNIQUE BrokerJobId; jobs are actual isolated executions with provenance=isolated-runner; manual/paper evidence stays on attempt/review, not fabricated jobs; terminal status/limits snapshot |
| TestResult | ExecutionJobId, TestDefinitionId, Outcome, DurationMs, FeedbackObjectId | UNIQUE job+test; hidden feedback bounded/sanitized |
| SqlTestResult | SqlAttemptId, TestDefinitionId, Outcome, DurationMs, ObservedObjectId nullable, FeedbackObjectId nullable | UNIQUE SQL attempt+test; actual SQL Server observations only; missing observation cannot pass; matching sql-lab executor, parent exercise revision and immutable source |
| ManualReview | ExerciseAttemptId nullable, AssessmentAnswerId nullable, RubricObjectId, ReviewerType, Score, ExplanationObjectId | exactly one source; Self/Manual, rubric version pinned |
| AssessmentDefinition | ContentRevisionId, Mode, TimerPolicy, DurationMinutes, RubricObjectId | PK/FK content revision; TimerPolicy=ActiveBudget/ContinuousDeadline; policy pinned into session |
| AssessmentItem | AssessmentDefinitionId, ExerciseRevisionId, Position, Weight | UNIQUE assessment+position; schema-known objective/subjective type |
| AssessmentSession | LearnerProfileId, AssessmentDefinitionId, State, StartedAtUtc, TimerPolicy, DeadlineUtc nullable, ActiveElapsedMs, LastResumedAtUtc nullable, PausedAtUtc nullable, SubmittedAtUtc, RulesObjectId, RowVersion | rule snapshot fixed; continuous exam has immutable deadline; pauseable diagnostic persists active budget |
| AssessmentAnswer | AssessmentSessionId, AssessmentItemId, AnswerObjectId, ExerciseAttemptId nullable, Score, RowVersion | UNIQUE session+item; item belongs to definition; versioned answer autosave, score server-derived |
| MasteryEvidence | LearnerProfileId, SkillId, ExerciseAttemptId nullable, AssessmentAnswerId nullable, ManualReviewId nullable, EvidenceType, AtUtc | exactly one evidence source; immutable |
| SkillMastery | LearnerProfileId, SkillId, Level, EvidenceCursor, UpdatedAtUtc, RowVersion | composite PK; rebuildable projection, 6 levels from master |
| LearningProgress | LearnerProfileId, LessonRevisionId, State, CompletedAtUtc, RowVersion | UNIQUE learner+lesson revision; completion distinct from mastery |
| StudySession | LearnerProfileId, LessonRevisionId nullable, StartedAtUtc, EndedAtUtc, ActivityType, ActiveMinutes | validated duration; no inferred 100% mastery from time |
| LearningSchedule | LearnerProfileId, DayOfWeek, LocalStartTime, Minutes, EffectiveFrom | recurring weekly blocks; total weekly minutes checked |

`MasteryEvidence` ที่อ้าง attempt ต้องเป็นงานของ learner เดียวกัน; answer และ review ต้องย้อน owner ได้ตรงกัน การบันทึกอยู่ใน use case เดียวและตรวจ mismatch แยก integration test DB ใช้ composite alternate keys/FKs สำหรับ ownership ที่ทำได้ใน EF schema review ไม่เชื่อ application-only filter สำหรับ object access

No-hint qualification คำนวณจาก events ของ session/attempt ทั้งหมดรวม early solution override ก่อนผู้เรียนลงมือ การ submit ผล imported VS Code test จัดเป็น `SelfReported` ไม่แปลงเป็น trusted auto-grade เว้นแต่ trusted runner rerun บน source revision เดิม Examination deadline ใช้ server clock; local machine owner เปลี่ยนเวลา/DB ได้จึงไม่ tamper-proof

Day 00 ที่แบ่งเป็นสองช่วงใช้ `TimerPolicy=ActiveBudget`: pause/resume ผ่าน server use case ที่อัปเดต accumulated active time และ RowVersion แบบ atomic; restart ขณะยัง Running นับเวลาจาก LastResumedAtUtc จนตรวจพบ timeout ไม่ reset งบเวลาเงียบ ๆ ส่วน `ContinuousDeadline` ใช้ DeadlineUtc ที่ตรึงตอนเริ่มและไม่อนุญาต pause/extend จาก client การ resume ไม่ออก deadline ใหม่ Answer autosave หลัง deadline/budget หมดหรือ stale version ต้องถูกปฏิเสธและคงคำตอบที่บันทึกสำเร็จก่อนหน้า

Early reveal ที่เริ่มโดยยังไม่มี attempt ต้องสร้าง persisted `ExerciseAttempt(Status=Draft, Mode=Guided, DraftVersion=1)` พร้อม starter/empty source ก่อน insert `AttemptEvent(EventType=SolutionViewed)` ใน use case เดียว จึงไม่มี orphan reveal event ทุกการดู hint/solution ผูก attempt และไม่ล้างประวัติเมื่อ autosave; independent/no-hint assessment สร้าง attempt ใหม่ Active examination ตรวจ overlap ตาม stable ExerciseId/equivalence ก่อน reveal รวมกรณีเปิดหลาย tab

Draft `SourceObjectId` เปลี่ยนได้ด้วย compare-and-swap ของ DraftVersion เท่านั้น; object เดิมไม่แก้ Run และ submit pin immutable source object/version/hash จาก transaction เดียว ไม่ใช้ pointer ล่าสุดขณะอ่านผล ถ้าแก้ draft ระหว่างรัน ผลเก่ายังคงอ่านได้พร้อม source version แต่ไม่ใช่คะแนนของ source ใหม่ `SubmittedSource*` เปลี่ยนไม่ได้หลัง submit และกรองผลด้วย exact snapshot + exercise/test revision ไม่รวม test results จากคนละ run/source เพื่อให้ผ่าน Subjective/manual evidence มี provenance แยกจาก isolated runner และ `paper` ไม่เคยอ้างว่าโค้ดถูก execute

## Knowledge / career / operations

| Table | Fields / relationships | Constraint / purpose |
| --- | --- | --- |
| Note | LearnerProfileId, ContentRevisionId nullable, BodyObjectId, UpdatedAtUtc, RowVersion | owner-scoped; Markdown sanitized on output |
| Bookmark | LearnerProfileId, ContentRevisionId, CreatedAtUtc | UNIQUE learner+revision |
| Flashcard | LearnerProfileId, SkillId nullable, FrontObjectId, BackObjectId, State | validated size; owner only |
| ReviewSchedule | LearnerProfileId, FlashcardId nullable, SkillId nullable, ExerciseRevisionId nullable, DueAtUtc, IntervalDays, Ease, LastResult, PolicyVersion, State, RowVersion | exactly one target; UNIQUE active owner+target through filtered indexes; supports flashcard, weak-skill review and failed-exercise retake |
| KnowledgeGap | LearnerProfileId, SkillId, SourceEvidenceId nullable, State, CreatedAtUtc | explicit gap separate from mastery projection |
| MistakeJournal | LearnerProfileId, ExerciseAttemptId nullable, SkillId nullable, RootCauseObjectId, PreventionObjectId | owner relationship validated |
| InterviewSession | LearnerProfileId, Mode, StartedAtUtc, EndedAtUtc, RubricRevisionId | text-only MVP; career score personal preparation indicator |
| InterviewAnswer | InterviewSessionId, QuestionRevisionId, AnswerObjectId, SelfScore, ReviewObjectId nullable | pinned question/rubric; no automatic subjective correctness |
| DesignArtifact | LearnerProfileId, ExerciseAttemptId nullable, ContentRevisionId nullable, Format, BodyObjectId, Title, UpdatedAtUtc, RowVersion | owner-scoped editable Mermaid/ReactFlow document; finite format schema; submitted attempt pins immutable object independently |
| PortfolioMilestone | ContentRevisionId, MilestoneNumber, RequirementObjectId | PK/FK revision, number 1–20; separate FactoryPulse codebase |
| PortfolioProgress | LearnerProfileId, PortfolioMilestoneId, State, EvidenceObjectId nullable, ReviewedAtUtc | UNIQUE learner+milestone; rubric evidence before ready |
| UserSetting | LearnerProfileId, Key, ValueJson, SchemaVersion | composite PK; finite typed keys/schema; no secrets |
| OperationJournal | OperationType, Stage, PreviousGeneration, TargetGeneration, AtUtc, Outcome | application audit mirror only; crash restore decision uses bounded filesystem journal outside replaced DB |
| LabSession | LearnerProfileId, DatasetVersion, DisposableDatabaseKey, Mode, State, ExpiresAtUtc | finite server-owned mapping, no connection string from client |
| SqlAttempt | LearnerProfileId, LabSessionId, ExerciseAttemptId nullable, ExerciseRevisionId nullable, QueryObjectId, SourceVersion, SourceDigest, ExecutionMode, Purpose, DatasetVersion, SeedDigest, SqlServerVersion nullable, ClientRequestId, Outcome, DurationMs, ReturnedRows | real vs simulated explicit; Purpose=Explore/Practice/Grade; parent required for scored challenge; UNIQUE learner+ClientRequestId; one Grade run per parent attempt |

### SQL challenge evidence integration

`SqlAttempt.ExerciseAttemptId` เป็น FK nullable สำหรับ exploration เท่านั้น; เมื่อเป็น scored challenge ต้องชี้ parent `ExerciseAttempt` ของ learner เดียวกันและ exercise revision เดียวกัน Query pin `QueryObjectId/SourceVersion/SourceDigest` จาก draft หรือ submitted snapshot แบบเดียวกับ code runs โดยไม่ใช้ `ExecutionJob` ปลอมสำหรับ SQL บันทึก `DatasetVersion`, `SeedDigest` และ actual SQL Server version เพื่ออธิบายผลย้อนหลัง

เมื่อ submit SQL challenge ให้ freeze parent source และตั้ง `ExecutionProvenance=sql-lab` จากนั้นสร้าง `SqlAttempt(Purpose=Grade, ExecutionMode=RealSqlServer)` ใน controlled SQL service ผลจาก `SqlTestResult` ที่ครบ required definitions และตรง parent submitted hash/version/revision เท่านั้นจึงสร้าง `MasteryEvidence(ExerciseAttemptId=parent)` ผ่าน transaction ของ learning use case คะแนนอ้าง parent attempt แล้วตาม FK ไป actual SQL observations ได้ ไม่ส่งผลผ่าน SQL เข้า code-runner `TestResult` และไม่เชื่อ client-supplied passed flag

Practice runs ไม่เพิ่ม proficiency; Grade run มี unique filtered key ต่อ parent attempt เพื่อป้องกันนำคนละ run มารวมคะแนน; infrastructure retry ใช้ SQL attempt ID เดิมและ reconcile สถานะก่อนรันซ้ำ SQL execution ที่ยังไม่ทราบว่าคอมมิตไปหรือไม่ต้องเป็น Interrupted ไม่ auto-replay mutation หากผลไม่ครบ/timeout/cleanup failed ไม่สร้าง mastery success การทำใหม่เริ่ม parent attempt ใหม่

Simulation เก็บ `ExecutionMode=Simulation`, provenance ของ parent เป็น `paper`, ไม่มี actual SQL Server version และ **ห้ามสร้าง SqlTestResult หรือ Grade run สำหรับ real-SQL criterion** อนุญาต rubric/knowledge evidence ที่ติดป้าย simulated เท่านั้น จึงไม่ผ่าน practical acceptance ที่ต้อง execute T-SQL จริง Exploration ไม่มี parentและไม่เพิ่ม mastery แม้ queryสำเร็จ

### Review and design persistence

Revision Mode ต้องเก็บ due items ของ flashcard, skill และ exercise ได้จริง ไม่สร้าง flashcard ปลอมเพื่อแทน failed exercise `ReviewSchedule` มี FK target แบบ exactly-one และ owner ที่ตรวจจาก session; exercise target pin revision เดิมจนมี explicit equivalence/remediation decision Completed review เก็บ evidence/rating ก่อนคำนวณ next due date ด้วย versioned deterministic policy ไม่ใช้ page-open เป็นคำตอบผ่าน

`DesignArtifact.BodyObjectId` ชี้ validated immutable source object; autosave เปลี่ยน pointer ด้วย compare-and-swap RowVersion เท่านั้น หากผูก challenge ให้ตรวจ same learner/content ownership การ submit architecture answer pin source object ใน attempt/review ไม่ให้แก้ draft ภายหลังเปลี่ยนหลักฐานที่ส่งไปแล้ว Export โหลด object ที่ตรง saved version และไม่รัน Mermaid/HTML หรือ external include เป็น code

## Index plan

สร้าง explicit index ของ FK ที่ใช้ joins และเรียง query ตาม actual access; เริ่มที่:

- `ExerciseAttempt(LearnerProfileId, StartedAtUtc DESC, Id)` และ `(ExerciseRevisionId, LearnerProfileId)` สำหรับ history/retakes
- `TestResult(ExecutionJobId, TestDefinitionId)` และ `SqlTestResult(SqlAttemptId, TestDefinitionId)` unique; `ExecutionJob(State, DeadlineUtc)` สำหรับ reclaim/reconcile
- `AssessmentSession(LearnerProfileId, State, StartedAtUtc)` และ `AssessmentAnswer(AssessmentSessionId, AssessmentItemId)` unique
- `LearningProgress(LearnerProfileId, LessonRevisionId)` unique; `SkillMastery(LearnerProfileId, Level)` และ evidence `(LearnerProfileId, SkillId, AtUtc, Id)`
- `ReviewSchedule(LearnerProfileId, State, DueAtUtc, Id)` และ unique active owner+FlashcardId/SkillId/ExerciseRevisionId แบบ filtered; `Note(LearnerProfileId, UpdatedAtUtc, Id)`, `Bookmark(LearnerProfileId, ContentRevisionId)` unique
- `DesignArtifact(LearnerProfileId, UpdatedAtUtc, Id)` สำหรับ bounded history/list; current object และ optional attempt/content FKs มี referential/owner tests
- `LessonRevision(ModuleRevisionId, Position)`, `CurriculumItem(CurriculumVersionId, ContentRevisionId)` unique, reverse prerequisite edges เพื่อ dependency traversal
- `LabSession(State, ExpiresAtUtc)`, `SqlAttempt(LearnerProfileId, LabSessionId, Id)` และ `(ExerciseAttemptId, Purpose)`; filtered UNIQUE parent WHERE Purpose=Grade; list endpoints ใช้ cursor pagination ตาม indexed tuple

ไม่ใส่ index ทุก column หรือเพิ่ม FTS/search engine โดยไม่วัด ค้น content/notes แบบ paginated query ใน MVP; FTS5 เป็น P1 feasibility gate ตรวจ provider build ก่อนเลือก

## Transactions / migrations

Use case transaction ครอบ submit attempt + evidence + projections; file objects finalize ก่อนใส่ FK และมี orphan GC ภายหลัง งาน execution ไม่ถือ SQLite transaction ค้างระหว่างรอ Docker/SQL Retry เฉพาะ transient busy แบบ bounded; unique request key ทำ idempotent replay

EF Core migrations version-control ใน phase ที่มี app; startup ตรวจ schema แล้วแจ้ง migration ที่รอ ไม่ auto-drop/recreate DB บน incompatibility Backup ก่อน migrate, ทดสอบ fresh DB และ upgrade fixture พร้อม row counts/FKs/history; หาก provider ต้อง rebuild table ให้ตรวจ indexes/triggers กลับครบ Rollback ใช้ compatible backup + previous app/content versions แทน downgrade migrations ที่เสี่ยง

Application data path ทั้ง SQLite และ objects resolve จาก active generation เดียวตาม [backup design](../architecture/backup-restore.md); OperationJournal ใน DB ไม่ใช่ recovery authority หาก DB กำลังถูกสลับ และ startup ไม่เดา generation จาก modification time

## Incremental persistence scope

นี่เป็น logical target schema ไม่ใช่คำสั่งให้สร้างทุก table ใน Phase 01 Foundation เริ่ม connection/provider validation, migration metadata, single learner/settings และ storage resolver ที่จำเป็นต่อ foundation checks เท่านั้น Phase 02 เพิ่ม published curriculum/progress/notes/schedule/diagnostic tables ตาม actual use cases; Phase 03 เพิ่ม full attempt/execution/test engine; Phase 04 เพิ่ม SQL entities; design/retention/career entitiesตาม feature phase ไม่สร้าง empty repositories, generic CRUD หรือ background services สำหรับตารางที่ยังไม่มีการใช้งาน

SQLite persistence ยัง **not implemented / not functionally tested** ใน Phase 00 ต้องผ่าน fresh migration, actual SQLite native load/FK checks, restart durability และ upgrade/restore fixtures หลังอนุมัติ จึงเปลี่ยน capability เป็น Ready ได้

## Coverage / planned validation

ครอบคลุม persistence areas ใน Master Prompt §17 โดย progress/bookmarks/reviews/assessment/interview/milestone มี owner และ revision references ชัดเจน Tests: `DB-001` FK reject orphan; `DB-002` duplicate idempotency replay; `DB-003` content upgrade preserves history; `DB-004` optimistic conflict 409; `DB-005` migration old fixture; `DB-006` owner mismatch reject; `DB-007` no mastery from open/read; `DB-008` Thai JSON/Markdown round-trip; `DB-009` timed session restart ยังใช้ persisted deadline ทั้งหมดยัง planned

R1 planned tests: `DB-010` review target exactly-one/FK/owner and duplicate-active rejection; `DB-011` saved design source/version survives restart and submitted snapshot is immutable; `DB-012` ActiveBudget pause/resume vs ContinuousDeadline timeout, stale autosave and restart do not reset timer; `DB-013` all adapters resolve the selected generation and do not open stale fixed paths. No test in this list has run against an application database yet
