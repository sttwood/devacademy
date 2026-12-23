# ADR-0002: Local session, separate broker and fail-closed labs

Status: Proposed — requires explicit approval before auth/infrastructure implementation

## Context

Loopback ไม่กัน malicious websites/local programs และ learner codeมีผลต่อ host ได้ Master Prompt §10–11, §19 ห้าม execute arbitrary code ใน API, เปิด Docker socket ให้ API หรืออ้าง hardened sandbox

## Decision

One-time local pairing และ opaque sessionพร้อม CSRF/Host/Origin checks เป็น proposed single-user mechanism เริ่ม HTTP loopbackภายใต้ trusted OS account API ไม่มี Docker privilege Runner broker process แยกรับ fixed contractและใช้ approved digest/policyเท่านั้น Jobs network-none/non-root/read-only root/resource-capped/ไม่มี sensitive mounts SQL connectorใช้ restricted principalsแยกจาก reset admin

Unverified/failed capability จะ disabled; VS Code fallback ต้องมี explicit user actionและป้าย native host execution ไม่ auto-run shellไม่รับ arbitrary URLs/paths ผู้ใช้ไม่ต้องยอมรับ fallback เพื่อเปิด lesson/notes

## Consequences

ต้องพัฒนาและทดสอบ broker/cleanup/sessionจริงก่อน Run ใช้งานได้ Docker daemon compromiseยังมี host-level impact; ไม่รับ hostile/public/multi-user workloads Local account ownerอ่าน/เปลี่ยน assessment materialได้ จึงไม่มี anti-cheat claim

Open: runtime/Desktop advisory review, effective cgroups/seccomp/network policy, compiler resource budget, optional future local HTTPS/password การตัดสินนี้เป็น design ไม่ใช่ permissionให้แก้ auth/infrastructure configใน Phase 00
