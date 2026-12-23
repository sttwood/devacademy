# Day 00 Diagnostic Plan

สถานะ: assessment blueprint; ยังไม่มี executable assessment pack ผลลัพธ์ไม่มีคะแนนสมมติและไม่อนุมาน mastery จากประสบการณ์ 3.5 ปี Day 00 อยู่นอก 90 วัน ใช้ **180 นาที** แบ่ง 2×90 นาทีได้ ใช้ synthetic data และ local tools เท่านั้น

## Protocol

เตรียม blank answer sheet, stopwatch ที่ pause ได้, VS Code, runtime ที่ audit ผ่าน และ tiny task repository ใน implementation phase ผู้เรียนทำโดยไม่ใช้ AI, hints, solution หรือ copy จาก tutorial; เปิด language reference ได้แต่บันทึกว่าใช้เรื่องอะไร ถ้า runtime ไม่พร้อมทำ written reasoning ต่อและตั้ง execution evidence = `not-observed` ไม่ให้ผ่าน coding จากการอ่านคำตอบ

ก่อนเริ่ม 15 นาที: บันทึก study availability, confidence 0–3 ต่อ C#/SQL/debug/HTTP/manufacturing, ตรวจ runtime, ให้ผู้เรียนเลือกภาษาเดิมสำหรับ algorithm task ได้ แต่ C# task แยกวัดใหม่ ไม่ใช้ความคุ้น JavaScript แทน C# proficiency เก็บ source, test output, reasoning, assistance, time spent และ blockers ใน attempt เดียวกัน

Timer policy คือ `ActiveBudget`: มี active budget 180 นาที, pause/resume ที่ผู้เรียนกดเองและบันทึกเหตุผล/เวลาบน server ไม่รวมเวลาพัก การ restart คืนเวลาคงเหลือจาก persisted elapsed time ไม่สร้าง budget ใหม่ ต่างจาก timed examination ที่ใช้ `ContinuousDeadline` และหยุดนาฬิกาไม่ได้ ถ้าหมด active budget ให้บันทึก unanswered items โดยไม่แอบเพิ่มเวลา การ reflection optional ไม่เปลี่ยนผล session เดิม

ตารางด้านล่างเป็น authoring blueprint ที่มี reviewer oracle; future learner payload แสดง task/spec และ public examples ที่ตั้งใจเปิดเผยเท่านั้น แยก expected answer, scoring guide และ retake variant ไว้ reviewer-only references ไม่ส่งทั้งเอกสารนี้เป็น examination response

## Tasks

| ID / เวลา | โจทย์และข้อมูล | สิ่งที่ต้องส่ง / เกณฑ์ตรวจ | คะแนน |
|---|---|---|---:|
| D00-LOGIC / 20m | อธิบายขั้นตอนนับ good/reject จาก `["good","reject","good","unknown"]`; ห้ามแก้ข้อมูลต้นทาง; ระบุผลของ empty input และ invalid entry | pseudocode + trace: good=2, reject=1, invalid=1; อธิบาย O(n) time และ fixed-counter O(1) extra space; เปลี่ยน sample เพื่อแยกการจำคำตอบ | 15 |
| D00-CSHARP / 35m | เขียน `Summarize(IEnumerable<string?>? events)` จาก blank file; valid=`good/reject`, trim + ordinal case-insensitive ตาม spec, invalid แยกจำนวน; input null ต้องคืน validation error ไม่เปลี่ยนเป็น empty เงียบ ๆ | compilable function + tests: `[]→(0,0,0)`, `[" GOOD ","reject","bad"]→(1,1,1)`, null ถูกปฏิเสธ; ให้ผู้เรียนบอก value/reference/nullability assumptions | 20 |
| D00-DEBUG / 30m | ใช้ starter loop `for (var i = 0; i <= events.Length; i++)` กับ 1 item และ 0 item; มี bug สะสม count ข้ามการเรียกสองครั้งใน service อีกจุด | reproduce failing test ก่อน patch, breakpoint/stack trace, root cause สองข้อ, minimal fix, regression tests; ห้ามให้คะแนนเต็มจากแก้ `<=` อย่างเดียว | 20 |
| D00-SQL / 30m | Tables: Orders `(1,A),(2,B)`; Production `(10,1,8),(11,1,2)`; Quality `(100,10,1),(101,10,1)` โดยคอลัมน์สุดท้ายคือ Qty; query total produced ต่อ order รวม order ที่ยังไม่มี production | query + expected `(1,10),(2,0)`; อธิบายว่าการ JOIN quality ตรง ๆ ทำให้ 8 ถูกนับซ้ำอย่างไร; เสนอ PK/FK และ index; ถ้า SQL Server ไม่พร้อมใช้ paper reasoning และไม่อ้าง T-SQL execution | 15 |
| D00-HTTP / 25m | Ticket: `POST /work-orders/1/complete` ถูกเรียกซ้ำและงานถูก complete โดยไม่มี production; ให้ state=`planned/running/completed` และ API log ที่ไม่มี secrets | วาด request flow, กำหนด bad-input 400 / missing 404 / state-conflict 409, แยก authentication/authorization, เสนอ idempotency + test replay และ rejection | 10 |
| D00-DESIGN / 15m | Review pseudocode handler ที่ validate, write DB, calculate OEE และ format HTML ใน function เดียว | แยก boundary/application/domain/repository พร้อมเหตุผล; เลือก test seam, ระบุอย่างน้อยหนึ่ง trade-off ไม่ยกชื่อ pattern โดยไม่มีเหตุผล | 10 |
| D00-FRONTEND / 5m | Request A ค้น `A`, request B ค้น `AB`; B ตอบก่อน A | อธิบาย stale response overwrite; เสนอ cancellation + request identity guard และ behavioral test | 5 |
| D00-MFG / 5m | Planned time=60m, downtime=10m, ideal cycle=1m, total=40, good=36 | A=50/60, P=40/50, Q=36/40, OEE=60%; อธิบาย assumptions และห้ามหารศูนย์; ถ้าไม่เคยเรียนให้ตั้ง gap แทนสรุปว่าไม่เหมาะกับงาน | 5 |

รวม task 165 นาที + preparation 15 นาที = 180 นาที การสะท้อนผลและวางแผน 15–30 นาทีภายหลังเป็น optional ไม่ซ่อนในเวลานี้

## Scoring ที่ตรวจซ้ำได้

Objective tasks ให้คะแนนจาก behavior ตามกรณีข้างต้น ไม่ใช่ syntax ที่เหมือน solution: logic 5 correctness +5 edges +5 reasoning; C# 10 behavior +5 tests +5 explanation; debug 5 reproduce +5 root cause +5 fix +5 regression; SQL 5 result +5 double-count analysis +5 constraints; HTTP 4 statuses +3 state +3 replay/access tests; design 4 boundaries +3 tests +3 trade-off; frontend 2 cause +2 guard +1 test; manufacturing 3 calculation +2 assumptions

แต่ละข้อบันทึก `correct / partial / incorrect / not-observed` พร้อม evidence reference และ `self-reviewed` หรือ `reviewed-by-instructor`; manual explanation ใช้ rubric 0=ไม่มีหลักฐาน, 1=พูดได้แต่ไม่ผูกกับโจทย์, 2=ถูกพร้อมเหตุผลและกรณีขอบ, 3=ตรวจข้อจำกัด/alternatives ได้ การให้คะแนน subjective ต้องแสดงเหตุผล ไม่ให้ระบบเดา correct จาก keyword

แต่ละ scoring component แยก `earnedPoints`, `maximumPoints`, `observationStatus`, `evidenceSource` และเหตุผล ถ้าเป็น manual criterion ใช้ระดับ 0–3 คูณสัดส่วนกับ maximum ของ component นั้น เก็บความละเอียดก่อนปัดและปัดเฉพาะค่าที่แสดงเป็นทศนิยมหนึ่งตำแหน่ง Objective criterion ให้ตามพฤติกรรมที่ระบุ ไม่ใช้ความมั่นใจแทน actual output

`not-observed` เพราะ runtime/environment/timeout ของ infrastructure ต้องเก็บ earned points เป็น null ไม่เป็น 0 และไม่รวมใน observed denominator แสดงพร้อมกัน: earned/observed maximum, observed maximum/100 และส่วนที่ยังขาด เช่น 56/70 observed points, coverage 70/100, execution evidence pending ห้ามแสดง 80% เดี่ยว ๆ ราวกับผ่าน assessment ครบ Learner ที่ทำแล้วตอบผิดหรือเว้นคำตอบทั้งที่ทำได้ตามเงื่อนไขเป็น observed incorrect/0 พร้อมเหตุผล แยกจาก unavailable capability

SQL reasoning อาจตรวจด้วย paper rubric ได้แม้ SQL Server ยังไม่เปิด แต่ execution provenance ต้องเป็น `paper` ไม่ใช่ `sql-lab`; ไม่อ้าง T-SQL execution จากคำตอบถูก C# source/test design อาจ review ได้ แต่ compile/runtime components ยัง pending จนเห็นผลจริง จึงไม่มี practical proficiency จาก static review เพียงอย่างเดียว

ช่วงคะแนนสำหรับจัดเวลาใช้ได้เมื่อ required components ที่ใช้ตัดสินนั้น observed ครบเท่านั้น: ต่ำกว่า 50 ให้ทำ foundations ครบ; 50–79 คง route พร้อม targeted remediation; ≥80 อนุญาต challenge prerequisite บางส่วน แต่ต้องผ่าน no-hint equivalent task ของทักษะนั้นก่อน skip หาก coverage ไม่ครบ ให้ route เป็น provisional จากทักษะที่เห็นพร้อมงาน retake เฉพาะส่วน ไม่สรุปว่าผู้เรียนอ่อนเพราะ environment และไม่ให้ partial score ข้าม critical gaps เช่นไม่มี regression test หรือไม่เข้าใจ null

## Interpretation → next action

| Evidence gap | การปรับแผน |
|---|---|
| Logic/loops/edge cases ต่ำกว่า 80% | เพิ่ม trace table + empty/single-item practice ก่อน Day 04; ขยาย Week 01 |
| C# syntax ต่ำ แต่ logic ดี | ใช้ short typed translation exercise; ไม่ย้อนเรียน frontend ทั้งหมด |
| Debug แก้ได้แต่ไม่มี reproduce/regression | ให้ bug ticket ซ้ำบน equivalent dataset ก่อนเลื่อน mastery |
| SQL double-count หรือ null join พลาด | เสริม cardinality visualization และ hand-check rows ก่อน aggregation |
| HTTP/state/authorization สับสน | เติม request-lifecycle และ state-transition microtask ก่อน M05 |
| Manufacturing ใหม่ทั้งหมด | เก็บ baseline `Learning`; เริ่ม glossary + synthetic production flow ไม่ตัดสิทธิ์เรียน coding |
| Execution evidence ไม่มีเพราะ environment | ลง capability pending และ retake เฉพาะส่วน execution หลัง setup; native reading/reasoning ที่พร้อมทำต่อได้ ไม่มี fake pass และไม่เป็น Phase 01 blocker โดยอัตโนมัติ |

Retake ใช้ข้อมูลชุด B ที่โครงสร้างเทียบเท่า ไม่แสดง original answer ระหว่างทำ; เก็บทั้งสอง attempt ไม่ overwrite baseline ผู้เรียนเห็นผลแยก domain พร้อมงานถัดไป 1–3 ชิ้น

## Acceptance ของ diagnostic implementation ในอนาคต

ทดสอบ answer autosave + restart/resume, rubric breakdown, no-hint mode, ActiveBudget pause/resume เทียบ ContinuousDeadline, assistance events, unavailable components ไม่กลายเป็นคะแนน 0/ผ่าน, score+coverage ที่ incomplete ต้องเป็น provisional, retake independence และไม่มี solution/hidden-test body ใน normal response ผู้เรียน export baseline ได้ ไม่มีคะแนนที่ผู้พัฒนาสร้างไว้แทนการทำจริง
