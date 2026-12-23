# Week 01 Learning Plan

สถานะ: detailed authoring and assessment plan ไม่ใช่ published lessons; ต้องสร้าง starter/test packs, review explanation และลองทำจริงก่อน publish เป้าหมายคือเริ่มคิดและเขียน C# ด้วยตัวเองผ่านปัญหานับผลผลิตที่ตรวจได้ Day 00 เสร็จก่อนเริ่มหรือบันทึก execution blocker ไว้ชัดเจน

## Schedule — 600 minutes

T=theory, C=coding, D=debug/problem-solving, W=workshop, A=assessment แต่ละนาทีอยู่ category เดียว งานทุกวันมี explain-back สั้น ๆ และบันทึก mistake journal

| วัน / เวลา | T/C/D/W/A | First principles / งาน | Output / acceptance |
|---|---|---|---|
| Day 01 / 60m | 15/25/10/0/10 | L01 state/input/output: trace counter จาก events; เขียน pseudocode ก่อน C#; แยก `good/reject/invalid`; bug counter reset ภายใน loop | trace `[good,reject,good]→2/1/0`, `[]→0/0/0`; function ไม่มี global state; อธิบาย input vs mutable state |
| Day 02 / 60m | 10/35/15/0/0 | L02 types/null/validation: ใช้ `int`, `string`, nullable, trim/case policy; แก้ null crash จาก ticket | null list ถูกปฏิเสธ; blank/null item นับ invalid; `" GOOD "` นับ good; ทำ test ก่อน fix |
| Day 03 / 75m | 10/35/20/0/10 | L03 branching/loops: implement one-pass summary; single/empty/boundary; debug `<= Length` | empty และ one-item ไม่ throw; ทุก item ถูกจัดกลุ่มครั้งเดียว; อธิบาย time O(n) extra space O(1) ภายใต้ counter-only model |
| Day 04 / 75m | 10/35/20/0/10 | L04 methods/value/reference: แยก parse/classify/summarize เท่าที่จำเป็น; bug shared counter ข้าม calls | เรียก 2 ครั้ง input ต่างกันแล้วไม่สะสม; source list ไม่เปลี่ยน; อธิบาย reference semantics โดยไม่อ้างว่า value type อยู่ stack เสมอ |
| Day 05 / 90m | 15/35/25/15/0 | L05 collection + debugger: synthetic lot records, grouping summary; เปรียบเทียบ loop กับ collection helper หลังเข้าใจ loop; reproduce invalid-item omission | กลุ่ม Lot-A 2good/1reject, Lot-B 1good/0reject จาก dataset ด้านล่าง; invalid แยกรวม; ใส่ breakpoint และอธิบาย root cause |
| Day 06 / 150m | 10/35/20/85/0 | W01 production-summary ticket: investigate → test → implement → review; เพิ่ม CSV-like line parsing โดยไม่ใช้ real file system ใน unit tests | malformed line ไม่หายเงียบ ๆ; report ถูกต้อง deterministic; ส่ง code/tests/bug report/decision note; core logic ผู้เรียนเขียนเอง |
| Day 07 / 90m | 20/10/10/20/30 | Review + A01 no-hint variant, explain-back และ workshop delivery; ทบทวน incorrect assumptions; เลือก review dates | knowledge/practical ≥80%, mandatory debug/workshop ครบ, no-hint test และ manual explanation rubric ผ่านก่อนปลด gate |

รวม T90/C210/D120/W120/A60 = 15/35/20/20/10% พักและเวลาติด setup ไม่นับเป็น coding สำเร็จ หากเกิน 10 ชั่วโมงให้เลื่อน ไม่ลดเกณฑ์เพื่อรักษาวัน

## Assessment blueprint and scoring

เวลา A รวม 60 นาทีมีสอง evidence dimensions ที่ไม่เฉลี่ยกลบกัน:

| Part | Budget / allocation | Observable scoring contract |
|---|---|---|
| Knowledge K01–K10 | Day 01: 3 items/10m; Day 03: 4 items/10m; Day 04: 3 items/10m | 10 objective items ด้าน input/state/output, branch/loop boundaries, null/value/reference และ complexity รวม 10 points; แต่ละข้อ 1 point; pass ≥8/10, record misconception ต่อข้อ |
| Practical A01 | Day 07: 30m no-hint equivalent task | 10 behavior checks น้ำหนักเท่ากัน ข้อละ 10 points; pass ≥80/100 และ mandatory checks ต้องผ่าน; compiler failure ไม่ถูกตีว่า test cases ที่ไม่ได้รันผ่าน |

Practical checks ที่ต้อง author/verify ก่อน publish: P01 empty input, P02 one pass event, P03 one fail event, P04 mixed case/trim, P05 null collection rejection, P06 null/blank items counted invalid, P07 unknown status counted invalid, P08 repeated calls remain independent, P09 input unchanged และ P10 total valid+invalid equals input length โดย **P05/P08/P09 เป็น mandatory** Mapping `pass/fail` ต้องระบุในโจทย์ ไม่ซ่อน business rule ใน hidden tests คำถาม/expected answers และ test packs ยังไม่ได้สร้างหรือรันใน Phase 00

Knowledge assessment แต่ละช่วงเป็น no-hint item set แยกจาก guided lesson; หาก reveal assistance ให้เก็บเป็น guided evidence และใช้ equivalent no-hint variant ก่อนเลื่อน mastery Mandatory debugging evidence และ W01 deliverables ยังต้องครบต่างหาก ไม่ถูกชดเชยด้วยคะแนน knowledge/practical ที่สูง Manual explanation ใช้ 0–3 rubric ทุกด้าน ≥2 ตามด้านล่าง

ถ้าไม่มี runtime ให้บันทึก practical `not-observed` แยกจาก knowledge score; ไม่ลด denominator แล้วเรียกผ่านทั้งสัปดาห์และไม่ให้ Proficient จาก self-reported code output อัตโนมัติ UI ต้องแสดง `SelfReported`/manual review pending ตาม evidence source การรันจาก VS Code ตรวจด้วย public tests และ manual review ได้โดยไม่อ้างว่า hidden server tests ผ่าน

## Data contract และ public examples

L01–L04 input เป็น collection ของ nullable event strings: `good`, `reject` เท่านั้นที่ valid หลัง trim และ ordinal case-insensitive; null collection เป็น validation error; null/empty/unknown item เป็น invalid ไม่ทิ้งโดยไม่รายงาน Return model มี `GoodCount`, `RejectCount`, `InvalidCount`; ไม่ mutate input และไม่เก็บ counter ระหว่าง calls

L05/W01 synthetic lines รูปแบบ `lot,status`:

```text
Lot-A,good
Lot-A,reject
Lot-A, GOOD
Lot-B,good
Lot-B,unknown
broken-line
```

Expected: Lot-A good=2/reject=1, Lot-B good=1/reject=0, invalid rows=2; total accepted rows=4 Reject คือผลผลิตที่ไม่ผ่านคุณภาพแต่ยังเป็น valid event, invalid คือ input ผิด format/status สองชนิดนี้ห้ามรวมกัน ไม่คิด OEE ในสัปดาห์แรกเพราะยังไม่มี planned time และ ideal cycle data

Parser policy สำหรับ pack นี้: trim ทั้งสอง fields, Lot ID ต้องไม่ว่างและรักษา case เป็น identity แบบ ordinal; status ใช้ ordinal case-insensitive แถวที่ field ไม่ครบ/เกินสอง, มี quoted comma, Lot ID ว่าง หรือ status ไม่รู้จักเป็น invalid row แต่ไม่หยุดสรุปแถวที่เหลือ null collection เป็น validation error; null/blank line เป็นหนึ่ง invalid row ลำดับรายงานเรียง Lot ID แบบ ordinal หากเกิน 1,000 rows ให้ validation error โดยไม่ publish partial summary ข้อนี้เป็น simplified line format ไม่อ้าง full CSV compatibility

## W01 ticket

**Business context:** หัวหน้ากะต้องการสรุปจำนวนผลผลิตจากข้อมูลสังเคราะห์ก่อนเปลี่ยนกะ โปรแกรมเดิมใช้ static counter ทำให้ยอดวันถัดไปสะสม และทิ้งข้อมูลเสียโดยไม่แจ้ง

**Reproduction:** run report กับ valid 3 rows แล้วรันอีกครั้งกับ 1 row; พบยอดครั้งที่สองรวมครั้งแรก; เพิ่ม `broken-line` แล้ว total ไม่ตรงจำนวนรายการที่รับเข้า

**Constraints:** pure parsing/summary logic; ใช้ local file adapter ภายหลังเท่านั้น; ไม่อ่าน network/employer data; input ≤1,000 rows สำหรับโจทย์นี้; null/blank/error policy explicit; ไม่มี library เพิ่มเพื่อ parse comma สอง field ที่ห้าม quoted commas โดย spec; หาก spec เปลี่ยนเป็น full CSV ให้ทบทวน parser แยกต่างหาก

**Acceptance / tests:** empty data, single valid item, mixed casing/space, invalid format, unknown status, repeated independent calls, two lots, input unchanged, total valid + invalid เท่าจำนวน rows; deterministic ordering ตาม Lot ID; error message ไม่พิมพ์ secret/path ผู้เรียนเพิ่ม regression ก่อนเปลี่ยน implementation และส่ง expected/actual evidence

**Deliverables:** source, test output จาก runtime จริงหรือ `not-observed`, root-cause note, `README` ระบุ run steps, decision note ว่าทำไมเก็บ reject ต่างจาก invalid และ self-review ตาม rubric ไม่แจก implementation สำเร็จทั้ง workshop

## A01 retake variant

ใช้สถานะ `pass/fail` ใน dataset ชุดใหม่พร้อม mapping policy ที่แจ้งครบ เพื่อวัดการเข้าใจ ไม่ใช่จำ string; ถ้าให้ implementation เดิมรองรับ mapping เกินความรู้ตอนนั้นให้เปลี่ยนเฉพาะโจทย์และเขียน function ใหม่ ไม่บังคับ abstraction ประเมิน empty/null/multiple calls และอธิบาย complexity/edge cases ระหว่าง no-hint 30 นาที ห้ามใช้ solution แม้เคยเปิดใน Guided mode; solution usage เดิมยังเก็บใน history

เกณฑ์ manual explanation 4 ด้าน correctness/reasoning/tests/trade-offs ด้านละ 0–3, ทุกด้าน≥2; หากไม่ผ่านให้ฝึก task เทียบเท่าและ retake วันถัดไป ไม่ทำเครื่องหมาย Proficient จากการอ่านครบ

## Authoring template ต่อ lesson

แต่ละ L01–L05 ต้องมี objectives, prerequisites, estimated time, why, first-principles explanation, terms, practical example, appropriate visualization หรือเหตุผลที่ไม่ใช้, common mistakes, coding exercise, debug challenge, business context, interview question, assessment, acceptance criteria, references และ review recommendation ตาม [content schema](content-schema.md) จึงนำเข้าเป็น published ได้

## Reference plan

ใช้ C# language reference, .NET collections/nullability/debugging docs และ xUnit documentation ที่ reviewer ตรวจ version ใน implementation phase เนื้อหาจำเป็นต้องอยู่ใน local lesson pack; reference links เป็นส่วนเสริมและต้องแสดงว่าอาจต้อง online ไม่มี mandatory AI API

## Execution fallback

ถ้า isolated runner ไม่ผ่าน security gate ให้ editor เป็น draft/export เท่านั้น พร้อมข้อความว่า execution unavailable และเปิดคำแนะนำ VS Code workspace ผู้เรียนรัน test ภายนอกแล้ว attach evidence เป็น `self-reported` ห้ามแสดงว่า hidden server tests ผ่านหรือใช้หลักฐานนี้แทน automated verification โดยเงียบ ๆ
