# ADR-0001: Native local modular monolith with SQLite

Status: Proposed — awaiting Phase 00 approval

## Context

Master Prompt §4–5, §17 กำหนด single-user local/offline learning, Next.js, ASP.NET Core และ SQLite เครื่องหลัก Windows มี SDK/Node หลายรุ่น ต้องรักษา environment เดิมและไม่เปิด SQL Server ตั้งแต่เริ่ม

## Decision

Native Next.js 16 บน project Node 24.24.0 + ASP.NET Core net10.0 SDK 10.0.405 ให้ API เป็นเจ้าของ learning rules และ EF Core 10/SQLite เป็น progress store ใช้ compile-time inward dependency boundaries ไม่แยก microservices งาน `BackgroundService` และ durable SQLite queue พอสำหรับหนึ่งผู้เรียน Docker ใช้เฉพาะ optional labs

## Consequences

เริ่มเรียนได้โดยไม่เปิด Docker/SQL ลด RAM และ setup burden; runner และ SQL ยังต้องแยก process/data/security boundary ไม่ใช้ browser storage เป็นฐานข้อมูลหลัก ไม่เพิ่ม infrastructure cache/message broker ช่วง MVP Node/.NET dependency versions ที่ยังไม่ pin จะตัดสินใน Phase 01 compatibility gate ไม่สร้าง package manifest ตอนนี้

Rejected alternatives: SQLite-in-browser-only progress เสี่ยง data loss/ไม่ตอบ requirement; SQL Server primaryเพิ่มภาระและขัด source; microservices/Kubernetes เพิ่ม operations โดยไม่มี single-user benefit

Validation required: fresh/restart SQLite persistence, migrations, local/offline startup, immutable historical progress, measured host resources
