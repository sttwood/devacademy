# Curriculum Content Contracts

สถานะ: schema design specification สำหรับ Phase 01/02/03/06; ยังไม่ได้สร้าง validator หรือ lesson pack ไม่มี empty published page เป็นวิธีเติม coverage

## Storage / identity

Markdown เก็บคำอธิบายภาษาไทย; JSON เก็บ metadata/test/rubric references ใน version control ใช้ stable IDs เช่น `M02`, `L02-LOOPS`, `EX-CS-COUNTER`, `SK-CS-LOOP`; revision เป็น immutable positive integer และ curriculum version เป็น explicit release เช่น `2027.1` ตัวอย่าง version เป็นรูปแบบเสนอ ไม่ใช่ release ที่มีจริง

`ContentRevision` มี `contentId`, `revision`, `schemaVersion`, `kind`, `locale`, `status`, `sourcePath`, `sourceHash`, `createdAt`, `reviewedAt`, `publishedAt`, `reviewEvidence` โดย content hashes มีไว้ตรวจความสอดคล้องของไฟล์ ไม่ใช่รับรองว่าเนื้อหาจากบุคคลน่าเชื่อถือ ทุก attempt อ้าง immutable exercise revision + test-set revision + rubric version; curriculum update ห้ามย้ายผลเก่าไป revision ใหม่โดยอัตโนมัติ

Path เป็น relative allowlisted path ภายใต้ content root; ไม่รับ absolute path, `..`, symlink/reparse-point escape หรือ external include; Markdown ปิด raw HTML/script และ remote embeds ก่อน render ข้อมูล test/solution แยก server-only path และไม่รวม static frontend bundle

## Lesson contract — 17 mandatory authoring fields

| # | JSON field / reference | Validation / ความหมาย |
|---|---|---|
| 1 | `objectives[]` | observable verbs + linked skill IDs อย่างน้อย 1 |
| 2 | `prerequisites[]` | typed lesson/skill IDs; empty ได้เฉพาะ introductory lesson พร้อม rationale; dependency graph ต้องไม่มี cycle |
| 3 | `estimatedMinutes` | positive integer พร้อม activity budget |
| 4 | `whyItMatters` | business/engineering relevance ที่เฉพาะเจาะจง |
| 5 | `firstPrinciples` | Markdown section อธิบาย mental model และ assumptions |
| 6 | `terminology[]` | English term + Thai explanation |
| 7 | `examples[]` | input/output + explanation; code ต้องตรวจ compile/run หรือระบุ unsupported ชัด |
| 8 | `visualization` | `{visualizerId, scenarioId}` หรือ `{notApplicableReason}`; ห้าม decorative-only animation |
| 9 | `commonMistakes[]` | symptom + cause + correction/test |
| 10 | `codingExerciseIds[]` | อ้าง valid exercise revision ที่มี expected behavior |
| 11 | `debuggingChallengeId` | reproduce/expected/actual/regression plan; non-code lesson ใช้ faulty model/query/design analysis ได้โดยระบุชนิด |
| 12 | `businessScenario` | synthetic context, constraints, expected deliverable |
| 13 | `interviewQuestions[]` | prompt + reviewer-only answer guide/rubric |
| 14 | `assessmentId` | references objective/manual rubric ตามชนิด ไม่ใช้ read-completion เป็น proficiency |
| 15 | `acceptanceCriteria[]` | Given/When/Then หรือ testable artifact |
| 16 | `references[]` | title, URL, version/scope, checkedAt, offlineSummary; external link แสดง online-required |
| 17 | `reviewRecommendations` | typical gaps, next equivalent exercise, spaced-review policy |

Metadata เพิ่ม: `id`, `revision`, `moduleId`, `title`, `locale=th`, `status`, `skillIds`, `estimatedActivityMinutes`, `bodyPath`, `schemaVersion`, `reviewEvidence` ห้ามใช้ nonempty string อย่างเดียวผ่าน publication: reviewer ต้องตรวจ accuracy/depth และลอง exercise จริง

## Exercise contract

Kinds ต้องครอบคลุม: `multiple-choice`, `multiple-selection`, `true-false`, `fill-blank`, `predict-output`, `arrange-code`, `complete-code`, `write-code`, `sql-query`, `api-implementation`, `debug-code`, `refactor-code`, `security-identification`, `architecture-design`, `business-logic`, `explain-concept`, `task-ticket` เพิ่มภาษา runtime เป็น capability แยกจาก kind ไม่ทำ exercise ทุกชนิดให้เป็น run code

| กลุ่ม | Required fields / policy |
|---|---|
| Identity/context | `id`, `revision`, `moduleId`, `lessonId`, `skillIds[]`, `difficulty`, `prerequisites[]`, `estimatedMinutes` |
| Task | `kind`, `instructions`, `expectedBehavior`, `starterFiles[]`, `constraints`, `acceptanceCriteria[]`; non-code starter ใช้ worksheet/diagram template ได้พร้อม rationale |
| Verification | `publicTestSetId`, `hiddenTestSetId` เมื่อเหมาะสม หรือ `hiddenTestsNotApplicableReason`; `scoringRubricId`, objective/manual grading mode |
| Assistance | `hints[]` ordered levels + reveal policy, `solutionRef`, `explanationRef`; test/solution bodies ไม่ส่งใน normal load |
| Runtime | `runtimeCapability` เช่น `csharp-net10`, `node24-js`, `node24-ts`, `sqlserver2022`, `manual`; server resolves fixed execution template ห้าม content/browser ใส่ shell/image/host mount |
| Reproducibility | fixture refs + deterministic seed + test set version + time provider policy; ไม่มี real network/clock ใน test |
| Scenario | context/existing implementation/problem/repro steps/AC/test cases/constraints/deliverables ตาม Master §13 |

Hidden tests เป็น feedback supplement สำหรับ self-learning ไม่รับประกัน secrecy จากเจ้าของเครื่อง แสดง summary ที่ไม่รั่ว body/input ที่ตั้งใจซ่อน แต่ผู้เรียนยังเข้าถึง local files ได้ ไม่เรียก examination tamper-proof

Public verification ต้องสอดคล้องกับ kind: executable exercises อ้าง public test set ส่วน written/design/task-ticket ใช้ public acceptance cases + rubric ที่มี expected deliverables; ระบุ `verificationMode=objective|executable|manual|mixed` และเหตุผลเมื่อไม่มี executable tests ไม่สร้าง test ผ่านปลอมเพื่อเติม field Runtime capability เป็นคนละข้อมูลกับ verification mode: MCQ/manual review ใช้ native application ได้โดยไม่เปิด Docker และ SQL/code execution ยัง capability-gated

## Grading contracts for all 17 exercise kinds

ทุก definition pin `scoringPolicyId/revision`, answer/source snapshot และ acceptance/rubric revision ก่อน attempt เริ่ม ใช้ canonical kind ตามตาราง ไม่เพิ่ม aliases ใน pack ที่ published นโยบาย default ด้านล่างเป็น design ที่ต้องมี valid/invalid/edge fixtures ก่อนเผยแพร่ ไม่ใช่ assertion ว่า graders ถูก implement แล้ว

| Kind | Trusted oracle / scoring policy | Evidence and error contract |
|---|---|---|
| `multiple-choice` | selected option ID ตรง answer key เดียว; reject unknown/multiple IDs | native objective verdict; distractor feedback ตาม reveal policy |
| `multiple-selection` | default exact-set match; ถ้าให้ partial credit ต้องระบุ formula/penalties/version และห้าม select-all ได้ full score | duplicate/unknown IDs reject; score ไม่ติดลบและไม่เกิน maximum |
| `true-false` | boolean answer เทียบ pinned key โดยตรง | reject string coercion เช่น arbitrary truthy text; native objective verdict |
| `fill-blank` | expected token/typed value และ comparator ที่ประกาศในโจทย์ | ไม่ normalize case/spacing/numeric format โดยเงียบ; locale-independent comparison |
| `predict-output` | expected output sequence/exception class ตาม runtime assumptions ที่กำหนด | ระบุ newline/ordering policy; ไม่อ้าง learner code ถูก execute จากการตอบ prediction ถูก |
| `arrange-code` | valid block IDs/order constraints ที่ reviewer ระบุ; multiple valid orders ต้องรองรับตาม spec | reject missing/duplicate blocks; ห้ามยึด original order เดียวถ้าโจทย์เปิดหลายคำตอบ |
| `complete-code` | trusted public/hidden behavior tests บน fixed isolated template หรือ explicit manual VS Code review | real compiler/runtime/test results; no runtime → unavailable/pending |
| `write-code` | behavior tests ของ spec และ constraints; ไม่บังคับ source เหมือน solution | snapshot-matched actual results; independent/no-hint evidence แยกจาก guided |
| `sql-query` | trusted typed result/row multiset หรือ required DB postconditions บน fresh Grade dataset | null/duplicate/order/precision policy explicit; SQL Server actual evidence เท่านั้นสำหรับ real SQL acceptance |
| `api-implementation` | approved local workshop integration tests ตรวจ status/body/access/state/retry | no arbitrary outbound targets; unsupported browser server execution → VS Code/manual evidence |
| `debug-code` | baseline reproduction fails, patched behavior passes และ added regression test | root-cause explanation/manual rubric แยกจาก test score |
| `refactor-code` | behavior regression suite ผ่านและ reviewer ตรวจ clarity/boundary justification | performance claim ต้องมี measured evidence เมื่อโจทย์กำหนด; prettier source ไม่ใช่ automated correctness |
| `security-identification` | pinned rubric ตรวจ finding, impact, affected boundary และ safe remediation/test idea | manual review สำหรับ judgment; synthetic code only; keyword matching ไม่ทำให้ผ่าน |
| `architecture-design` | requirements/boundaries/sequence/trade-offs rubric พร้อม evidence | manual/self reviewer+confidence; diagram syntax valid ไม่เท่ากับ design correct |
| `business-logic` | observable rules/state transitions/invariants จาก business specification | objective tests เมื่อมี oracle; domain trade-offs/manual explanation แยกต่างหาก |
| `explain-concept` | correctness/reasoning/examples/limitations rubric | manual review; no AI API หรือ keyword-based automatic pass |
| `task-ticket` | investigate→implement→test→explain พร้อม acceptance checklist และ linked artifacts | mixed verification; mandatory manual deliverables pending จน review ไม่ผ่านจาก checkbox อย่างเดียว |

Objective kinds บันทึก verdict/score/pinned policy ใน native application evaluation ของ immutable attempt โดยไม่สร้าง broker `ExecutionJob` เพื่อทำให้ดูเหมือนรันโค้ด Mixed/manual kinds บันทึก reviewer/rubric แยกจาก actual executable test outcomes คะแนน summary ต้องแสดงทุก required dimension ที่ยัง pending ไม่ตี missing tests เป็น passed

## Test / hint / submission contracts

`TestDefinition`: immutable `testId`, `revision`, `exerciseRevision`, `visibility=public|hidden`, `description`, `inputFixtureRef`, `expectedRef`, `comparatorId`, `weight`, `isMandatory`, `timeoutProfileId`; ไม่รับ executable comparator ใหม่จาก browser ให้ fixed trusted test harness แยก stdout learner ออกจาก trusted result protocol เพื่อไม่ให้พิมพ์ข้อความปลอมว่า test passed

Conceptual verification outcome มี `attemptId`, pinned answer/source version/digest, definition/policy revision, `outcome=passed|failed|compile-error|runtime-error|timeout|cancelled|infrastructure-error|not-observed`, bounded duration/output และ diagnostic summary การ persist ต้องตรง [data model](../database/data-model.md): code `TestResult` อ้าง actual `ExecutionJobId`; actual SQL `SqlTestResult` อ้าง `SqlAttemptId` ที่ผูก parent attempt และ fresh dataset/seed version; native objective verdict ใช้ application evaluation; subjective evidence ใช้ `ManualReview` ไม่สร้าง job/test result ปลอมสำหรับ paper/simulation/manual tasks Infrastructure error ไม่เป็น learner failure และไม่เพิ่ม mastery; `not-observed` ไม่ใช่ 0 หรือ passed

`Hint`: `level=1..n`, `bodyRef`, `prerequisiteAttemptPolicy`; reveal บันทึก append-only `AssistanceEvent(attemptId, kind, level, timestamp)` ก่อนส่ง body Solution ไม่แสดงก่อน attempt ยกเว้น explicit request ที่มี warning ว่าจะบันทึก assistance: server สร้าง persisted guided draft attempt ก่อนส่ง solution แล้วผูก event กับ attempt นี้ จึงไม่มี pre-attempt reveal ที่ไร้ provenance Examination ปฏิเสธ reveal แม้ยิง endpoint ตรง รวมถึง reveal revision ที่อยู่ใน active exam ผ่าน route อื่น Session resume ต้องคง policy เดิม; independent retake ต้องใช้ fresh attempt/variant และพิจารณา revision-level assistance history ไม่ลบเหตุการณ์เก่า

`Attempt`: learner + immutable revision IDs + mode + language + source snapshot + submittedAt + status + assistance events + executionEvidenceSource=`isolated-runner|sql-lab|manual-vscode|paper`; `manual-vscode` เก็บผู้เรียนรายงาน test output แยกจาก verified server result ชัดเจน `draft` ไม่เท่ากับ `submitted` การ retry request ใช้ idempotency key ไม่สร้าง attempt ซ้ำ

## Assessments / subjective rubric

`AssessmentDefinition`: `id/revision`, objectives/skills, exercise revision list, mode, `timerPolicy=ActiveBudget|ContinuousDeadline`, duration budget, thresholds, allowed resources, scoring rubric revision และ retake variant rules ไม่มี hints/solutions ใน no-hint form/response `ActiveBudget` diagnostic เก็บ elapsed/pause/resume ข้าม restart; `ContinuousDeadline` timed exam ใช้ persisted deadline ไม่ต่อเวลาเมื่อปิด tab/restart Mode/hints กับ timer policy ต้องประกาศแยกกัน ไม่ปลด hint เพราะ pause ได้

Score policy ต้องเก็บ observation status ต่อ component: unavailable execution เป็น null/not-observed และแสดง observed coverage คู่กับ score; incomplete coverage ไม่ทำให้ complete/proficient และไม่ใช้ routing threshold จาก partial percentage เป็นข้อสรุปสุดท้าย Manual/paper answer ที่ตรวจแล้วให้คะแนน knowledge ได้ แต่ไม่แทน actual C#/SQL execution criterion

`Rubric`: criterion IDs + explicit levels0–3 + examples + weights + pass policy; `Review`: reviewer type `self|instructor`, criterion scores, reason/evidence, confidence, reviewedAt; automated objective tests ไม่ตัดสิน architecture trade-off หรือ explanation แทน review เก็บ score dimensions แยกกันและแจ้งว่า personal readiness ไม่ใช่ employer score

`StudySession`: start/end/pause + activity category + explicit learner edits; category budget ต้องรวมเท่ากับ actual active minutes ไม่สร้างเวลาโดยอิง page-open อย่างเดียว

## Lifecycle / publication gate

Canonical publication states: `Draft → Reviewed → Published → Retired` เผยแพร่ revision ใหม่แทนแก้ immutable published revision หากพบ factual error ทำ corrective revision และแจ้ง affected learners; เก็บ prior evidence และ mapping ที่ reviewer ยืนยัน ไม่ auto-award mastery

1. Schema gate: required fields, ID uniqueness, valid references, acyclic prerequisites, no orphan tests, activity totals consistent, required review rationale.
2. Technical gate: reviewer รัน examples/public+hidden tests บน pinned runtime; SQL ผ่าน real SQL Server ถ้าอ้าง actual execution; unsupported ABAP/industrial execution ต้องใช้ `manual/simulation` label.
3. Educational gate: all17 fields มีสาระ, มีข้อผิดพลาดจริงให้ investigate, first principles ถูกต้อง, no duplicate filler, appropriate time estimate.
4. Security gate: no personal/company data, no secret/unsafe path/raw HTML, runtime template fixed, no network dependency, source/test package bounded.
5. UX gate: keyboard, error/disabled states, actual feedback, solution policy; export/open-in-VSCode workflow tested.

Validation tests ที่ต้องสร้างใน implementation: missing-field rejects; invalid IDs/cycles rejects; hidden payload excluded; attempt revision survives content upgrade; manual rubric remains pending; runtime unavailable yields unavailable ไม่ใช่ pass; all17-kind positive/negative/edge grading fixtures; objective grading ไม่มี fake broker job; actual SQL results ต้อง match fresh Grade/source/seed; partial observations ไม่เป็นคะแนนศูนย์หรือ proficiency; ActiveBudget/ContinuousDeadline resume ต่างกันตาม policy; publication blocks unreviewed draft ไม่มีการติดตั้ง schema library ใน Phase 00
